using System.Diagnostics;
using System.Text;
using LiPi.Config.Configs;
using LiPi.Logging;
using Microsoft.AspNetCore.Http;

namespace LiPi.FuncHelper.Middleware;

/// <summary>
/// ASP.NET Core middleware that seeds <see cref="ILoggingContext"/> with per-request fields
/// and logs HTTP request entry, exit, duration, and any unhandled exceptions.
/// Registered as a scoped service via IMiddleware.
/// For Azure Functions, use <see cref="FuncLoggingMiddleware"/> instead.
/// </summary>
public sealed class WebLoggingMiddleware : IMiddleware
{
    private readonly ILoggingContext _loggingContext;
    private readonly ILoggingService _loggingServiceV2;

    public WebLoggingMiddleware(ILoggingService loggingServiceV2, ILoggingContext loggingContext)
    {
        _loggingServiceV2 = loggingServiceV2;
        _loggingContext = loggingContext;
    }

    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        // Skip logging for static file requests (lib, css, js)
        if (StaticFileFilter.IsStaticFilePath(context.Request.Path.Value))
        {
            await next(context);
            return;
        }

        this.EnrichLoggingContext(context);

        var requestStartTime = DateTime.UtcNow;

        // Capture request body
        var requestBody = await ReadRequestBodyAsync(context.Request);

        var logRequest = new ActivityLogRequest
        {
            StartTime = requestStartTime
        };

        // Swap response stream to capture response body
        var originalResponseBody = context.Response.Body;
        using var responseBodyStream = new MemoryStream();
        context.Response.Body = responseBodyStream;

        try
        {
            await next(context);

            var responseBody = IsHtmlResponse(context.Response) ? "Skipped html response logging" : await ReadResponseBodyAsync(responseBodyStream);
            responseBodyStream.Seek(0, SeekOrigin.Begin);
            await responseBodyStream.CopyToAsync(originalResponseBody);

            logRequest.Request = System.Text.Json.JsonSerializer.Serialize(new { Method = context.Request.Method, Path = context.Request.Path.Value, Status = "Completed", StatusCode = context.Response.StatusCode, RequestBody = requestBody });
            logRequest.Response = responseBody;
            _ = _loggingServiceV2.LogMethodSuccessAsync<WebLoggingMiddleware>(nameof(InvokeAsync), logRequest);
        }
        catch (Exception ex)
        {
            var responseBody = IsHtmlResponse(context.Response) ? "Skipped html response logging" : await ReadResponseBodyAsync(responseBodyStream);
            responseBodyStream.Seek(0, SeekOrigin.Begin);
            await responseBodyStream.CopyToAsync(originalResponseBody);

            logRequest.Request = System.Text.Json.JsonSerializer.Serialize(new { Method = context.Request.Method, Path = context.Request.Path.Value, Status = "Failed", StatusCode = context.Response.StatusCode, RequestBody = requestBody });
            logRequest.Response = responseBody;
            logRequest.IsSuccess = false;
            _ = _loggingServiceV2.LogMethodFailureAsync<WebLoggingMiddleware>(nameof(InvokeAsync), logRequest, ex);
            throw;
        }
        finally
        {
            context.Response.Body = originalResponseBody;
        }
    }

    private void EnrichLoggingContext(HttpContext context)
    {
        // Seed the scoped logging context from the HTTP request
        _loggingContext.TrackingId = AppConstants.GetGuid();

        //_loggingContext.SessionId = context.Request.Cookies[".AspNetCore.Session"]
        //    ?? context.Session?.Id ?? context.Items[AppConstants.CorrelationHeaderName] as string;

        // UseForwardedHeaders has already replaced RemoteIpAddress with the client IP when the
        // request came through a trusted proxy. Reading X-Forwarded-For here would log whatever
        // the client chose to send.
        _loggingContext.ClientIp = context.Connection.RemoteIpAddress?.ToString();

        _loggingContext.UserAgent = context.Request.Headers.UserAgent.FirstOrDefault();
        _loggingContext.IncomingRoute = context.Request.Path.Value;
        _loggingContext.HttpMethod = context.Request.Method;
        _loggingContext.Environment = Environment.GetEnvironmentVariable(AppConstants.AspNetCoreEnvironment);
        _loggingContext.AppName = Environment.GetEnvironmentVariable("WEBSITE_SITE_NAME")
            ?? System.Reflection.Assembly.GetEntryAssembly()?.GetName().Name;
        _loggingContext.ParentSpanId = Activity.Current?.ParentSpanId.ToString();
        _loggingContext.IdentityId = context.User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
            ?? context.User?.FindFirst("sub")?.Value;
        _loggingContext.TenantId = context.Request.Headers["X-Tenant-ID"].FirstOrDefault()
            ?? context.User?.FindFirst("tenant_id")?.Value;
        _loggingContext.SourceAddress = $"{context.Request.Scheme}://{context.Request.Host}{context.Request.Path}";
        _loggingContext.RequestSizeBytes = context.Request.ContentLength;
        _loggingContext.SecondaryIdentityId = context.User?.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value
            ?? context.User?.FindFirst("preferred_username")?.Value;
        _loggingContext.OperationName = Activity.Current?.OperationName
            ?? context.GetEndpoint()?.DisplayName;
        _loggingContext.ServiceVersion = System.Reflection.Assembly.GetEntryAssembly()?.GetName().Version?.ToString();
        _loggingContext.SourceContext = nameof(WebLoggingMiddleware);
        _loggingContext.CloudProvider = !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("WEBSITE_SITE_NAME"))
            ? Logging.CloudProvider.Azure
            : !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("AWS_LAMBDA_FUNCTION_NAME"))
                ? Logging.CloudProvider.Aws
                : Logging.CloudProvider.OnPremises;
        _loggingContext.RequestType = Logging.RequestType.RestService;
        _loggingContext.QueryString = context.Request.QueryString.HasValue
            ? context.Request.QueryString.Value
            : null;
        _loggingContext.Referer = context.Request.Headers.Referer.FirstOrDefault();
        _loggingContext.ContentType = context.Request.ContentType;
        _loggingContext.Scheme = context.Request.Scheme;
        _loggingContext.Host = context.Request.Host.Value;
    }

    private static bool IsHtmlResponse(HttpResponse response)
    {
        var contentType = response.ContentType;
        return contentType is not null && contentType.Contains("text/html", StringComparison.OrdinalIgnoreCase);
    }

    private static async Task<string?> ReadRequestBodyAsync(HttpRequest request)
    {
        if (request.ContentLength is null or 0)
        {
            return null;
        }

        request.EnableBuffering();
        request.Body.Seek(0, SeekOrigin.Begin);
        using var reader = new StreamReader(request.Body, Encoding.UTF8, leaveOpen: true);
        var body = await reader.ReadToEndAsync();
        request.Body.Seek(0, SeekOrigin.Begin);
        return body;
    }

    private static async Task<string?> ReadResponseBodyAsync(MemoryStream responseBodyStream)
    {
        if (responseBodyStream.Length == 0)
        {
            return null;
        }

        responseBodyStream.Seek(0, SeekOrigin.Begin);
        using var reader = new StreamReader(responseBodyStream, Encoding.UTF8, leaveOpen: true);
        return await reader.ReadToEndAsync();
    }
}
