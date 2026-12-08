namespace LiPi.Config.Configs;

/// <summary>
/// Single source of truth for all environment variable and configuration key names
/// used across the LiPi solution.
/// </summary>
public static class AppConstants
{
    #region Env Vars

    // ── Application ──────────────────────────────────────────────────
    public const string AspNetCoreEnvironment = "ASPNETCORE_ENVIRONMENT";

    public const string AppEnvironment = "LIPI_APP_ENV";

    public const string DevelopmentEnvironment = "dev";

    // ── Authentication ───────────────────────────────────────────────
    public const string ApiKey = "LIPI_API_KEY";

    public const string AuthEnabled = "LIPI_AUTH_ENABLED";

    /// <summary>
    /// Determines the authentication strategy: "ApiKey" or "Cookie".
    /// Default is "ApiKey" when not configured.
    /// </summary>
    public const string AuthMode = "LIPI_AUTH_MODE";

    public const string AuthModeApiKey = "ApiKey";
    public const string AuthModeCookie = "Cookie";

    /// <summary>OAuth client ID of the Google Cloud app used for "Sign in with Google".</summary>
    public const string GoogleClientId = "LIPI_GOOGLE_CLIENT_ID";

    /// <summary>OAuth client secret of the Google Cloud app. Set on the host only; never commit it.</summary>
    public const string GoogleClientSecret = "LIPI_GOOGLE_CLIENT_SECRET";

    /// <summary>
    /// Comma- or semicolon-separated email addresses allowed into the Portfolio pages.
    /// Empty means nobody is allowed (fail closed).
    /// </summary>
    public const string PortfolioAllowedEmails = "LIPI_PORTFOLIO_ALLOWED_EMAILS";

    /// <summary>
    /// Comma- or semicolon-separated email addresses allowed into the Bhagavad Gita pages.
    /// Independent of <see cref="PortfolioAllowedEmails"/>. Empty means nobody is allowed (fail closed).
    /// </summary>
    public const string GitaAllowedEmails = "LIPI_GITA_ALLOWED_EMAILS";

    // ── Secrets file ─────────────────────────────────────────────────

    /// <summary>
    /// Path of the JSON secrets file. Unset means <c>secrets.json</c> in the content root.
    /// Relative paths are resolved against the content root.
    /// </summary>
    public const string SecretsPath = "LIPI_SECRETS_PATH";

    /// <summary>Default secrets file name, looked up in the content root. Git-ignored.</summary>
    public const string DefaultSecretsFileName = "secrets.json";

    // ── Reverse proxy ────────────────────────────────────────────────

    /// <summary>
    /// Comma- or semicolon-separated CIDR networks whose <c>X-Forwarded-*</c> headers are trusted.
    /// Unset means loopback and private ranges.
    /// </summary>
    public const string TrustedProxyNetworks = "LIPI_TRUSTED_PROXY_NETWORKS";

    /// <summary>
    /// When <c>true</c>, every request is treated as HTTPS without trusting any proxy headers.
    /// Use only where the platform's entry point accepts HTTPS alone (for example Azure Container
    /// Apps with insecure connections off). Unset or <c>false</c> leaves the scheme as received.
    /// </summary>
    public const string ForceHttpsScheme = "LIPI_FORCE_HTTPS_SCHEME";

    // ── Azure Blob Storage (Serilog sink) ────────────────────────────
    public const string BlobConnectionString = "LIPI_BLOB_CONNECTION_STRING";

    /// <summary>
    /// Azure Blob Storage account URI for Managed Identity authentication.
    /// Example: https://mystorageaccount.blob.core.windows.net
    /// When set, Managed Identity (DefaultAzureCredential) is used instead of a connection string.
    /// </summary>
    public const string BlobStorageUri = "LIPI_BLOB_STORAGE_URI";

    public const string BlobContainerName = "LIPI_BLOB_CONTAINER_NAME";

    // ── Azure Table Storage ─────────────────────────────────────────
    public const string GitaCommentTableName = "GitaCommentTracker";

    public const string FinnhubApiKey = "LIPI_FINNHUB_API_KEY";

    // ── Telemetry / Flush middleware ─────────────────────────────────
    public const string EnablePerInvocationFlush = "ENABLE_PER_INVOCATION_FLUSH";

    public const string EndFlushDelayMs = "END_FLUSH_DELAY_MS";
    public const string MinFlushIntervalMs = "MIN_FLUSH_INTERVAL_MS";

    #endregion Env Vars

    public const string CorrelationHeaderName = "X-Correlation-Id";

    public static string GetGuid()
    {
        return Guid.NewGuid().ToString();
    }
}
