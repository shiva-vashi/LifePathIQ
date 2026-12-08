using System.Net;
using LiPi.Config.Configs;
using LiPi.Logging;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace LiPi.FuncHelper.Middleware;

/// <summary>
/// Middleware that validates authentication for HTTP requests.
/// Supports two modes controlled by <c>LIPI_AUTH_MODE</c>:
/// <list type="bullet">
///   <item><c>ApiKey</c> (default) – validates the <c>X-Api-Key</c> header.</item>
///   <item><c>Cookie</c> – delegates to ASP.NET Core's built-in authentication;
///         rejects unauthenticated requests with 401.</item>
/// </list>
/// Configuration:
/// - LIPI_AUTH_MODE: "ApiKey" or "Cookie" (default: "ApiKey").
/// - LIPI_API_KEY: Expected API key (required when mode is ApiKey).
/// - LIPI_AUTH_ENABLED: Toggle auth on/off (default: true).
/// </summary>
public sealed class AuthMiddleware : IMiddleware
{
    private const string _apiKeyHeaderName = "X-Api-Key";

    private readonly bool _authEnabled;
    private readonly string _authMode;
    private readonly string? _expectedApiKey;
    private readonly ILoggingService _loggingServiceV2;

    public AuthMiddleware(IConfiguration configuration, ILoggingService loggingServiceV2)
    {
        _loggingServiceV2 = loggingServiceV2;
        _expectedApiKey = Environment.GetEnvironmentVariable(AppConstants.ApiKey)
                          ?? configuration[AppConstants.ApiKey];
        var enabledVal = Environment.GetEnvironmentVariable(AppConstants.AuthEnabled)
                         ?? configuration[AppConstants.AuthEnabled];
        _authEnabled = !bool.TryParse(enabledVal, out var parsed) || parsed;

        _authMode = Environment.GetEnvironmentVariable(AppConstants.AuthMode)
                    ?? configuration[AppConstants.AuthMode]
                    ?? AppConstants.AuthModeApiKey;
    }

    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        if (!_authEnabled)
        {
            await next(context);
            return;
        }

        if (string.Equals(_authMode, AppConstants.AuthModeCookie, StringComparison.OrdinalIgnoreCase))
        {
            await HandleCookieAuthAsync(context, next);
        }
        else
        {
            await HandleApiKeyAuthAsync(context, next);
        }
    }

    private async Task HandleApiKeyAuthAsync(HttpContext context, RequestDelegate next)
    {
        var logRequest = new ActivityLogRequest();

        if (string.IsNullOrWhiteSpace(_expectedApiKey))
        {
            logRequest.Request = System.Text.Json.JsonSerializer.Serialize(new { ConfigKey = AppConstants.ApiKey, Message = "Auth middleware enabled but API key is not configured. Rejecting request." });
            logRequest.IsSuccess = false;
            _ = _loggingServiceV2.LogMethodFailureAsync<AuthMiddleware>(
                nameof(HandleApiKeyAuthAsync),
                logRequest,
                new InvalidOperationException("API key not configured"));
            context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
            await context.Response.WriteAsync("Server auth misconfigured.");
            return;
        }

        var providedKey = context.Request.Headers.TryGetValue(_apiKeyHeaderName, out var values)
            ? values.FirstOrDefault()
            : null;

        if (!string.Equals(providedKey, _expectedApiKey, StringComparison.Ordinal))
        {
            logRequest.Request = System.Text.Json.JsonSerializer.Serialize(new { Path = context.Request.Path.Value, Message = "Unauthorized request. Missing or invalid API key." });
            logRequest.IsSuccess = false;
            logRequest.Level = LoggingLevel.Warning;
            _ = _loggingServiceV2.LogMethodSuccessAsync<AuthMiddleware>(nameof(HandleApiKeyAuthAsync), logRequest);
            context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
            await context.Response.WriteAsync("Unauthorized.");
            return;
        }

        await next(context);
    }

    private async Task HandleCookieAuthAsync(HttpContext context, RequestDelegate next)
    {
        // Cookie mode delegates enforcement to ASP.NET Core's [Authorize] attribute
        // and the built-in authentication/authorization middleware.
        // This middleware only logs unauthenticated requests for observability.
        if (context.User?.Identity?.IsAuthenticated != true
            && !StaticFileFilter.IsStaticFilePath(context.Request.Path.Value))
        {
            var logRequest = new ActivityLogRequest
            {
                Request = System.Text.Json.JsonSerializer.Serialize(new { Path = context.Request.Path.Value, Message = "Unauthenticated request." }),
                Level = LoggingLevel.Warning
            };
            _ = _loggingServiceV2.LogMethodSuccessAsync<AuthMiddleware>(nameof(HandleCookieAuthAsync), logRequest);
        }

        await next(context);
    }
}
