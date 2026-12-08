using System.Diagnostics;
using System.Text;
using LiPi.Config.Configs;
using LiPi.Logging;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Azure.Functions.Worker.Middleware;

namespace LiPi.FuncHelper.Middleware;

/// <summary>
/// Azure Functions isolated-process middleware that seeds <see cref="ILoggingContext"/> with
/// per-invocation fields and logs function entry, exit, duration, and any unhandled exceptions.
/// <para>
/// This is the Azure Functions counterpart of <see cref="WebLoggingMiddleware"/> (ASP.NET Core).
/// Key differences:
/// <list type="bullet">
///   <item>Uses <see cref="IFunctionsWorkerMiddleware"/> instead of <c>IMiddleware</c>.</item>
///   <item>Extracts HTTP details from <see cref="HttpRequestData"/> (when available).</item>
///   <item>Enriches context with Functions-specific data (InvocationId, FunctionName, trigger type).</item>
///   <item>Supports non-HTTP triggers (timer, queue, Service Bus, etc.) gracefully.</item>
/// </list>
/// </para>
/// </summary>
public sealed class FuncLoggingMiddleware : IFunctionsWorkerMiddleware
{
    public async Task Invoke(FunctionContext context, FunctionExecutionDelegate next)
    {
        if (context.InstanceServices.GetService(typeof(ILoggingContext)) is not ILoggingContext loggingContext || context.InstanceServices.GetService(typeof(ILoggingService)) is not ILoggingService loggingServiceV2)
        {
            await next(context);
            return;
        }

        var httpRequestData = await GetHttpRequestDataAsync(context);

        EnrichLoggingContext(context, httpRequestData, loggingContext);

        var requestStartTime = DateTime.UtcNow;

        var requestBody = httpRequestData is not null
            ? await ReadRequestBodyAsync(httpRequestData)
            : null;

        var logRequest = new ActivityLogRequest
        {
            StartTime = requestStartTime
        };

        try
        {
            await next(context);

            var httpResponseData = context.GetHttpResponseData();
            var statusCode = httpResponseData?.StatusCode;

            logRequest.Request = System.Text.Json.JsonSerializer.Serialize(new
            {
                Function = context.FunctionDefinition.Name,
                Method = httpRequestData?.Method,
                Path = loggingContext.IncomingRoute,
                Status = "Completed",
                StatusCode = statusCode?.ToString(),
                InvocationId = context.InvocationId,
                RequestBody = requestBody
            });
            _ = loggingServiceV2.LogMethodSuccessAsync<FuncLoggingMiddleware>(nameof(Invoke), logRequest);
        }
        catch (Exception ex)
        {
            logRequest.Request = System.Text.Json.JsonSerializer.Serialize(new
            {
                Function = context.FunctionDefinition.Name,
                Method = httpRequestData?.Method,
                Path = loggingContext.IncomingRoute,
                Status = "Failed",
                InvocationId = context.InvocationId,
                RequestBody = requestBody
            });
            logRequest.IsSuccess = false;
            _ = loggingServiceV2.LogMethodFailureAsync<FuncLoggingMiddleware>(nameof(Invoke), logRequest, ex);
            throw;
        }
    }

    private static void EnrichLoggingContext(FunctionContext context, HttpRequestData? httpRequestData, ILoggingContext loggingContext)
    {
        loggingContext.TrackingId = AppConstants.GetGuid();
        loggingContext.OperationId = context.InvocationId;
        loggingContext.Environment = Environment.GetEnvironmentVariable(AppConstants.AspNetCoreEnvironment)
            ?? Environment.GetEnvironmentVariable("AZURE_FUNCTIONS_ENVIRONMENT");
        loggingContext.AppName = Environment.GetEnvironmentVariable("WEBSITE_SITE_NAME")
            ?? System.Reflection.Assembly.GetEntryAssembly()?.GetName().Name;
        loggingContext.ParentSpanId = Activity.Current?.ParentSpanId.ToString();
        loggingContext.ServiceVersion = System.Reflection.Assembly.GetEntryAssembly()?.GetName().Version?.ToString();
        loggingContext.SourceContext = nameof(FuncLoggingMiddleware);
        loggingContext.CloudProvider = CloudProvider.Azure;
        loggingContext.OperationName = context.FunctionDefinition.Name;

        if (httpRequestData is not null)
        {
            EnrichFromHttpRequest(httpRequestData, loggingContext);
        }
        else
        {
            loggingContext.RequestType = RequestType.AzureFunction;
            loggingContext.IncomingRoute = context.FunctionDefinition.Name;
        }
    }

    private static void EnrichFromHttpRequest(HttpRequestData httpRequestData, ILoggingContext loggingContext)
    {
        loggingContext.HttpMethod = httpRequestData.Method;
        loggingContext.IncomingRoute = httpRequestData.Url.AbsolutePath;
        loggingContext.SourceAddress = httpRequestData.Url.ToString();
        loggingContext.RequestType = RequestType.RestService;
        loggingContext.QueryString = httpRequestData.Url.Query;
        loggingContext.Scheme = httpRequestData.Url.Scheme;
        loggingContext.Host = httpRequestData.Url.Host;

        if (httpRequestData.Headers.TryGetValues("X-Forwarded-For", out var forwardedFor))
        {
            loggingContext.ClientIp = forwardedFor.FirstOrDefault();
        }

        if (httpRequestData.Headers.TryGetValues("User-Agent", out var userAgent))
        {
            loggingContext.UserAgent = userAgent.FirstOrDefault();
        }

        if (httpRequestData.Headers.TryGetValues("X-Tenant-ID", out var tenantId))
        {
            loggingContext.TenantId = tenantId.FirstOrDefault();
        }

        if (httpRequestData.Headers.TryGetValues("Referer", out var referer))
        {
            loggingContext.Referer = referer.FirstOrDefault();
        }

        if (httpRequestData.Headers.TryGetValues("Content-Type", out var contentType))
        {
            loggingContext.ContentType = contentType.FirstOrDefault();
        }

        loggingContext.RequestSizeBytes = httpRequestData.Body.CanSeek
            ? httpRequestData.Body.Length
            : null;

        loggingContext.IdentityId = httpRequestData.Identities?
            .FirstOrDefault()?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
            ?? httpRequestData.Identities?.FirstOrDefault()?.FindFirst("sub")?.Value;

        loggingContext.SecondaryIdentityId = httpRequestData.Identities?
            .FirstOrDefault()?.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value
            ?? httpRequestData.Identities?.FirstOrDefault()?.FindFirst("preferred_username")?.Value;
    }

    private static async Task<HttpRequestData?> GetHttpRequestDataAsync(FunctionContext context)
    {
        return await context.GetHttpRequestDataAsync();
    }

    private static async Task<string?> ReadRequestBodyAsync(HttpRequestData request)
    {
        if (!request.Body.CanRead || (request.Body.CanSeek && request.Body.Length == 0))
        {
            return null;
        }

        if (request.Body.CanSeek)
        {
            request.Body.Seek(0, SeekOrigin.Begin);
        }

        using var reader = new StreamReader(request.Body, Encoding.UTF8, leaveOpen: true);
        var body = await reader.ReadToEndAsync();

        if (request.Body.CanSeek)
        {
            request.Body.Seek(0, SeekOrigin.Begin);
        }

        return string.IsNullOrWhiteSpace(body) ? null : body;
    }
}
