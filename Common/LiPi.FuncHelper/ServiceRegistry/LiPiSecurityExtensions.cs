using System.Threading.RateLimiting;
using Azure.Storage.Blobs;
using LiPi.Config.Configs;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace LiPi.FuncHelper.ServiceRegistry;

/// <summary>
/// Reusable extension methods for security, DataProtection, forwarded headers,
/// and hardened HTTP pipeline configuration. Call from any ASP.NET Core Program.cs.
/// </summary>
public static class LiPiSecurityExtensions
{
    /// <summary>
    /// Configures ASP.NET Core Data Protection to persist encryption keys outside the container
    /// and sets a stable application name for key isolation.
    /// <para>
    /// <b>Why this is needed:</b>
    /// ASP.NET Core uses Data Protection keys to encrypt/decrypt:
    /// <list type="bullet">
    ///   <item>Authentication cookies (from <c>AddCookie()</c>)</item>
    ///   <item>Anti-forgery (CSRF) tokens in forms</item>
    ///   <item>TempData when stored in cookies</item>
    ///   <item>Session ID cookies</item>
    /// </list>
    /// </para>
    /// <para>
    /// <b>Without this configuration (container default):</b>
    /// <list type="bullet">
    ///   <item>Keys are stored at <c>~/.aspnet/DataProtection-Keys</c> inside the container</item>
    ///   <item>When the container restarts/redeploys, keys are lost</item>
    ///   <item>All users are logged out (auth cookies can no longer be decrypted)</item>
    ///   <item>Anti-forgery tokens fail → form submissions return 400 errors</item>
    ///   <item>Startup produces warnings: "Protected data will be unavailable when container is destroyed"</item>
    /// </list>
    /// </para>
    /// <para>
    /// <b>What this method does:</b>
    /// <list type="bullet">
    ///   <item><c>PersistKeysToFileSystem</c> — stores keys on a Docker volume that survives container restarts</item>
    ///   <item><c>PersistKeysToAzureBlobStorage</c> — stores keys in Azure Blob Storage (used when <c>LIPI_BLOB_STORAGE_URI</c> is configured)</item>
    ///   <item><c>SetApplicationName</c> — ensures multiple apps don't share/corrupt each other's key rings</item>
    ///   <item><c>SetDefaultKeyLifetime(90 days)</c> — rotates keys every 90 days; old keys are retained for decryption only</item>
    /// </list>
    /// </para>
    /// <para>
    /// <b>Worst-case if keys are lost:</b> users are logged out and must re-authenticate.
    /// No data loss, no corruption, no security breach — just a UX inconvenience.
    /// </para>
    /// <para>
    /// <b>Production alternatives (multi-replica / cloud):</b>
    /// <list type="bullet">
    ///   <item>Azure Blob Storage: <c>PersistKeysToAzureBlobStorage(blobClient)</c></item>
    ///   <item>Azure Key Vault (encryption-at-rest): <c>ProtectKeysWithAzureKeyVault(keyId, credential)</c></item>
    ///   <item>Redis (shared across instances): <c>PersistKeysToStackExchangeRedis(connection)</c></item>
    /// </list>
    /// </para>
    /// <para>
    /// <b>Configuration:</b> Set the <c>DP_KEYS_PATH</c> environment variable to override the default
    /// path (<c>/app/keys</c>). In <c>docker-compose.yml</c>, mount a named volume to this path.
    /// </para>
    /// </summary>
    /// <param name="services">The service collection to configure.</param>
    /// <param name="applicationName">
    /// A stable application name used to isolate the key ring. Each app should have a unique name
    /// so keys are not shared across unrelated services.
    /// </param>
    /// <returns>The same <see cref="IServiceCollection"/> for chaining.</returns>
    public static IServiceCollection AddLiPiDataProtection(this IServiceCollection services, IConfiguration configuration, string applicationName = "LiPi.Web")
    {
        var environment = Environment.GetEnvironmentVariable(AppConstants.AppEnvironment) ?? "";
        var blobStorageUri = Environment.GetEnvironmentVariable(AppConstants.BlobStorageUri)
                             ?? configuration[AppConstants.BlobStorageUri]
                             ?? string.Empty;
        var blobContainerName = Environment.GetEnvironmentVariable(AppConstants.BlobContainerName)
                                ?? configuration[AppConstants.BlobContainerName]
                                ?? "app-logs";

        if (!string.IsNullOrWhiteSpace(blobStorageUri) &&
            !string.Equals(environment, AppConstants.DevelopmentEnvironment, StringComparison.OrdinalIgnoreCase))
        {
            // Store DataProtection keys in Azure Blob Storage under data-protection-keys/ folder.
            // Keys persist across container restarts and are shared across app instances.
            var blobServiceClient = new BlobServiceClient(new Uri(blobStorageUri), new Azure.Identity.DefaultAzureCredential());
            var containerClient = blobServiceClient.GetBlobContainerClient(blobContainerName);
            var blobClient = containerClient.GetBlobClient("data-protection-keys/keys.xml");

            services.AddDataProtection()
                .PersistKeysToAzureBlobStorage(blobClient)
                .SetApplicationName(applicationName)
                .SetDefaultKeyLifetime(TimeSpan.FromDays(90));
        }
        else
        {
            // Fallback: persist to local file system (for local dev / Docker volume)
            var dpKeysPath = Environment.GetEnvironmentVariable("DP_KEYS_PATH") ?? "/app/keys";

            services.AddDataProtection()
                .PersistKeysToFileSystem(new DirectoryInfo(dpKeysPath))
                .SetApplicationName(applicationName)
                .SetDefaultKeyLifetime(TimeSpan.FromDays(90));
        }

        return services;
    }

    /// <summary>
    /// Configures the application to trust reverse-proxy <c>X-Forwarded-For</c> and
    /// <c>X-Forwarded-Proto</c> headers from proxies in trusted networks.
    /// <para>
    /// <b>Why this is needed:</b>
    /// When running behind a reverse proxy (Nginx, Azure App Service, AWS ALB, Traefik, etc.)
    /// that terminates TLS, the app only sees HTTP on port 8080. Without forwarded headers:
    /// <list type="bullet">
    ///   <item><c>HttpsRedirectionMiddleware</c> can't determine the HTTPS port → logs
    ///         "Failed to determine the https port for redirect"</item>
    ///   <item><c>Request.IsHttps</c> is always <c>false</c> → cookies marked <c>Secure</c> are never sent</item>
    ///   <item><c>Request.Scheme</c> is "http" → generated URLs/redirects use wrong scheme</item>
    ///   <item><c>HttpContext.Connection.RemoteIpAddress</c> shows the proxy IP, not the client</item>
    /// </list>
    /// </para>
    /// <para>
    /// <b>What this method does:</b>
    /// <list type="bullet">
    ///   <item><c>XForwardedFor</c> — restores the real client IP from the header</item>
    ///   <item><c>XForwardedProto</c> — sets <c>Request.Scheme</c> to "https" when the proxy says so,
    ///         eliminating the HTTPS redirect warning</item>
    ///   <item>Trusts these headers only from proxies inside the networks in
    ///         <c>LIPI_TRUSTED_PROXY_NETWORKS</c> (comma/semicolon-separated CIDRs). When unset, it trusts
    ///         loopback and private ranges (<see cref="DefaultTrustedProxyNetworks"/>), which covers
    ///         Docker bridge networks and most hosting front ends while ignoring headers sent
    ///         directly by public clients.</item>
    /// </list>
    /// </para>
    /// <para>
    /// Without a trusted network, ASP.NET Core only trusts loopback, so a proxy on a Docker
    /// network is ignored: every user shares the proxy's IP (one rate-limit bucket for the whole
    /// site) and the scheme stays "http" (OAuth redirect URIs come out as <c>http://</c>).
    /// </para>
    /// </summary>
    /// <param name="services">The service collection to configure.</param>
    /// <param name="configuration">Configuration holding <c>LIPI_TRUSTED_PROXY_NETWORKS</c>.</param>
    /// <returns>The same <see cref="IServiceCollection"/> for chaining.</returns>
    /// <exception cref="FormatException">An entry in <c>LIPI_TRUSTED_PROXY_NETWORKS</c> isn't valid CIDR.</exception>
    public static IServiceCollection AddLiPiForwardedHeaders(this IServiceCollection services, IConfiguration configuration)
    {
        // Parse now so a typo fails at startup rather than silently trusting nothing.
        var trustedNetworks = ParseTrustedProxyNetworks(configuration[AppConstants.TrustedProxyNetworks]);

        services.Configure<ForwardedHeadersOptions>(options =>
        {
            options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
            options.KnownProxies.Clear();
            options.KnownIPNetworks.Clear();
            foreach (var network in trustedNetworks)
            {
                options.KnownIPNetworks.Add(network);
            }
        });

        return services;
    }

    /// <summary>
    /// Networks trusted when <c>LIPI_TRUSTED_PROXY_NETWORKS</c> is unset: loopback, RFC 1918
    /// private IPv4 ranges, and IPv6 unique-local addresses.
    /// </summary>
    public static readonly IReadOnlyList<string> DefaultTrustedProxyNetworks =
        ["127.0.0.0/8", "::1/128", "10.0.0.0/8", "172.16.0.0/12", "192.168.0.0/16", "fc00::/7"];

    /// <summary>
    /// Parses a comma- or semicolon-separated CIDR list. Null or blank input returns
    /// <see cref="DefaultTrustedProxyNetworks"/>.
    /// </summary>
    /// <exception cref="FormatException">An entry isn't valid CIDR notation.</exception>
    public static IReadOnlyList<System.Net.IPNetwork> ParseTrustedProxyNetworks(string? value)
    {
        IEnumerable<string> entries = string.IsNullOrWhiteSpace(value)
            ? DefaultTrustedProxyNetworks
            : value.Split([',', ';'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        return [.. entries.Select(entry => System.Net.IPNetwork.TryParse(entry, out var network)
            ? network
            : throw new FormatException($"'{entry}' in {AppConstants.TrustedProxyNetworks} is not valid CIDR notation (e.g. 10.0.0.0/8)."))];
    }

    /// <summary>
    /// Adds response compression with HTTPS support enabled.
    /// <para>
    /// <b>Why:</b> Reduces response sizes (HTML, JSON, CSS, JS) by 60-80%, improving page load times.
    /// <c>EnableForHttps = true</c> is required because compression is disabled over HTTPS by default
    /// due to BREACH/CRIME attacks — acceptable here because we don't reflect user secrets in responses.
    /// </para>
    /// <para>
    /// <b>Note:</b> Only register in non-development environments to avoid interfering with debugging.
    /// </para>
    /// </summary>
    /// <returns>The same <see cref="IServiceCollection"/> for chaining.</returns>
    public static IServiceCollection AddLiPiResponseCompression(this IServiceCollection services)
    {
        services.AddResponseCompression(options =>
        {
            options.EnableForHttps = true;
        });

        return services;
    }

    /// <summary>
    /// Marks every request as HTTPS when <c>LIPI_FORCE_HTTPS_SCHEME</c> is <c>true</c>.
    /// <para>
    /// Behind a platform whose entry point accepts only HTTPS (Azure Container Apps with
    /// insecure connections off, here behind Cloudflare), every request that reaches the app
    /// was HTTPS, even though the last hop is plain HTTP. Setting the scheme directly makes
    /// generated URLs (such as the Google sign-in redirect URI) use <c>https</c> without
    /// trusting any proxy network's <c>X-Forwarded-Proto</c> header.
    /// </para>
    /// </summary>
    /// <exception cref="FormatException">The setting is not <c>true</c> or <c>false</c>.</exception>
    public static IApplicationBuilder UseLiPiForceHttpsScheme(this IApplicationBuilder app, IConfiguration configuration)
    {
        if (ParseForceHttpsScheme(configuration[AppConstants.ForceHttpsScheme]))
        {
            app.Use((context, next) =>
            {
                context.Request.Scheme = Uri.UriSchemeHttps;
                return next(context);
            });
        }

        return app;
    }

    /// <summary>
    /// Parses <c>LIPI_FORCE_HTTPS_SCHEME</c>. Unset or blank means <c>false</c>.
    /// </summary>
    /// <exception cref="FormatException">The value is not <c>true</c> or <c>false</c>.</exception>
    public static bool ParseForceHttpsScheme(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        return bool.TryParse(value.Trim(), out var result)
            ? result
            : throw new FormatException($"{AppConstants.ForceHttpsScheme} must be 'true' or 'false', but was '{value}'.");
    }

    /// <summary>
    /// Applies the standard LiPi security pipeline to the HTTP request processing.
    /// Call before <c>UseRouting()</c>.
    /// <para>
    /// <b>Pipeline order:</b>
    /// <list type="number">
    ///   <item><c>UseForwardedHeaders()</c> — rewrites scheme/IP from proxy headers (must be first)</item>
    ///   <item><c>UseLiPiForceHttpsScheme()</c> — marks every request HTTPS when <c>LIPI_FORCE_HTTPS_SCHEME</c> is true</item>
    ///   <item><c>UseHttpsRedirection()</c> — redirects HTTP → HTTPS (works correctly now that scheme is set)</item>
    ///   <item>Security headers middleware — adds defense-in-depth response headers:</item>
    /// </list>
    /// </para>
    /// <para>
    /// <b>Security headers applied:</b>
    /// <list type="bullet">
    ///   <item><c>X-Content-Type-Options: nosniff</c> — prevents MIME-type sniffing attacks</item>
    ///   <item><c>X-Frame-Options: DENY</c> — prevents clickjacking by blocking iframe embedding</item>
    ///   <item><c>Referrer-Policy: strict-origin-when-cross-origin</c> — limits referrer data leakage to other origins</item>
    ///   <item><c>Permissions-Policy: accelerometer=(), camera=(), microphone=()</c> — disables unused browser APIs</item>
    /// </list>
    /// </para>
    /// </summary>
    /// <returns>The same <see cref="WebApplication"/> for chaining.</returns>
    public static WebApplication UseLiPiSecurityPipeline(this WebApplication app)
    {
        // Step 1: Rewrite Request.Scheme and RemoteIpAddress from proxy headers.
        // Must run before any middleware that checks scheme (like HTTPS redirect).
        app.UseForwardedHeaders();

        // Step 1b: On HTTPS-only platforms, treat every request as HTTPS without trusting proxy headers.
        app.UseLiPiForceHttpsScheme(app.Configuration);

        // Step 2: Redirect HTTP requests to HTTPS.
        // Now works correctly because UseForwardedHeaders set the scheme to "https"
        // when the proxy sent X-Forwarded-Proto: https.
        app.UseHttpsRedirection();

        // Step 3: Add security response headers to every response.
        app.Use(async (context, next) =>
        {
            // Prevent browsers from MIME-sniffing a response away from the declared content-type
            context.Response.Headers["X-Content-Type-Options"] = "nosniff";

            // Block the page from being rendered in an iframe (clickjacking protection)
            context.Response.Headers["X-Frame-Options"] = "DENY";

            // Control how much referrer information is sent with navigations
            context.Response.Headers["Referrer-Policy"] = "strict-origin-when-cross-origin";

            // Restrict access to browser features/APIs that this app does not use
            context.Response.Headers["Permissions-Policy"] = "accelerometer=(), camera=(), geolocation=(), gyroscope=(), magnetometer=(), microphone=(), usb=()";

            // Content-Security-Policy: restrict resource loading to same origin + trusted CDNs
            context.Response.Headers["Content-Security-Policy"] =
                "default-src 'self'; " +
                "script-src 'self' 'unsafe-inline' https://cdn.jsdelivr.net; " +
                "style-src 'self' 'unsafe-inline' https://cdn.jsdelivr.net https://fonts.googleapis.com; " +
                "font-src 'self' https://fonts.gstatic.com; " +
                "img-src 'self' data: https:; " +
                "connect-src 'self'; " +
                "frame-ancestors 'none'; " +
                "base-uri 'self'; " +
                // accounts.google.com: the "Sign in with Google" form posts to /Account/ExternalLogin,
                // which redirects to Google. Browsers apply form-action to that redirect too, so
                // without this entry the click silently does nothing.
                "form-action 'self' https://accounts.google.com;";

            // Tell AI crawlers not to use content for training
            context.Response.Headers["X-Robots-Tag"] = "noai, noimageai";

            await next();
        });

        return app;
    }

    /// <summary>
    /// Registers rate limiting policies to protect against abusive traffic.
    /// <para>
    /// <b>Policies configured:</b>
    /// <list type="bullet">
    ///   <item><c>fixed</c> — Global fixed-window limiter: 60 requests per 1 minute per IP address.
    ///         Returns HTTP 429 (Too Many Requests) with a Retry-After header when exceeded.</item>
    ///   <item><c>sliding</c> — Sliding-window limiter for sensitive endpoints (e.g., login, API):
    ///         30 requests per 1 minute per IP, with 3 segments for smooth distribution.</item>
    /// </list>
    /// </para>
    /// </summary>
    /// <returns>The same <see cref="IServiceCollection"/> for chaining.</returns>
    public static IServiceCollection AddLiPiRateLimiting(this IServiceCollection services)
    {
        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

            // Global fixed-window policy: 60 requests/min per IP
            options.AddPolicy("fixed", httpContext =>
                RateLimitPartition.GetFixedWindowLimiter(
                    partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    factory: _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = 60,
                        Window = TimeSpan.FromMinutes(1),
                        QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                        QueueLimit = 0
                    }));

            // Stricter sliding-window policy for sensitive endpoints
            options.AddPolicy("sliding", httpContext =>
                RateLimitPartition.GetSlidingWindowLimiter(
                    partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    factory: _ => new SlidingWindowRateLimiterOptions
                    {
                        PermitLimit = 30,
                        Window = TimeSpan.FromMinutes(1),
                        SegmentsPerWindow = 3,
                        QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                        QueueLimit = 0
                    }));

            // Global fallback limiter for any request not covered by a named policy
            options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
                RateLimitPartition.GetFixedWindowLimiter(
                    partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    factory: _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = 100,
                        Window = TimeSpan.FromMinutes(1),
                        QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                        QueueLimit = 0
                    }));
        });

        return services;
    }
}