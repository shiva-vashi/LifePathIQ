using LiPi.Config.Configs;
using LiPi.FuncHelper.Middleware;
using LiPi.FuncHelper.ServiceRegistry;
using LiPi.Web.Auth;

namespace LiPi.Web;

public class Program
{
    public static void Main(string[] args)
    {
        var envName = Environment.GetEnvironmentVariable(AppConstants.AspNetCoreEnvironment);
        Environment.SetEnvironmentVariable(AppConstants.AppEnvironment, envName);

        var builder = WebApplication.CreateBuilder(args);

        // Enable static web assets for non-standard environment names (e.g., "dev")
        builder.WebHost.UseStaticWebAssets();

        // Load environment-specific appsettings
        builder.Configuration.GetIConfigurationForIsolatedProcess();

        // Secrets (API keys, OAuth client secret) from the git-ignored secrets.json, or LIPI_SECRETS_PATH.
        // Environment variables still override the file.
        builder.Configuration.AddLiPiSecretsFile(
            builder.Environment.ContentRootPath,
            Environment.GetEnvironmentVariable(AppConstants.SecretsPath));

        // Add LiPi services (Serilog blob logging, middleware DI, AppSettings)
        builder.Services.AddLiPiServices(builder.Configuration);

        // Security: DataProtection key persistence + forwarded headers for reverse-proxy.
        // Keep the application name stable: changing it makes existing sign-in cookies and
        // form tokens unreadable, so everyone has to sign in again.
        builder.Services.AddLiPiDataProtection(builder.Configuration, "LiPi.Web");
        builder.Services.AddLiPiForwardedHeaders(builder.Configuration);

        // Cookie authentication via "Sign in with Google" + Portfolio email allowlist policy
        builder.Services.AddLiPiSocialAuthentication(builder.Configuration);

        // Add services to the container.
        builder.Services.AddMemoryCache();
        builder.Services.AddControllersWithViews(options =>
        {
            // Global CSRF protection: validates antiforgery tokens on all POST/PUT/DELETE actions.
            // Individual actions can opt out with [IgnoreAntiforgeryToken] if needed (e.g., external webhooks).
            options.Filters.Add(new Microsoft.AspNetCore.Mvc.AutoValidateAntiforgeryTokenAttribute());
        });
        if (!string.Equals(Environment.GetEnvironmentVariable(AppConstants.AppEnvironment), AppConstants.DevelopmentEnvironment, StringComparison.OrdinalIgnoreCase))
        {
            builder.Services.AddLiPiResponseCompression();
        }

        // Rate limiting: protects against abusive traffic (bots, DDoS, brute-force)
        builder.Services.AddLiPiRateLimiting();

        // Health checks: liveness + readiness for Azure dependencies
        builder.Services.AddLiPiHealthChecks(builder.Configuration);

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (!string.Equals(app.Environment.EnvironmentName, AppConstants.DevelopmentEnvironment, StringComparison.OrdinalIgnoreCase))
        {
            app.UseExceptionHandler("/Home/Error");
            app.UseHsts();
        }

        app.UseStatusCodePagesWithReExecute("/Home/PageNotFound");

        // ForwardedHeaders → HTTPS Redirect → Security Headers
        app.UseLiPiSecurityPipeline();

        if (!string.Equals(Environment.GetEnvironmentVariable(AppConstants.AppEnvironment), AppConstants.DevelopmentEnvironment, StringComparison.OrdinalIgnoreCase))
        {
            app.UseResponseCompression();
        }

        app.UseRouting();

        app.UseRateLimiter();

        app.UseAuthentication();
        app.UseAuthorization();

        // LiPi middleware (session tracking, logging, auth, serilog flush)
        app.UseLiPiMiddleware();

        app.MapStaticAssets();
        app.MapControllerRoute(
            name: "default",
            pattern: "{controller=Home}/{action=Index}/{id?}")
            .WithStaticAssets();

        // Health check endpoints: /health (liveness) and /health/ready (readiness)
        app.MapLiPiHealthChecks();

        app.Run();
    }
}
