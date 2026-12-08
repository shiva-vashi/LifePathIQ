using LiPi.Config.Configs;
using Microsoft.AspNetCore.Http;

namespace LiPi.FuncHelper.Middleware;

/// <summary>
/// Middleware that ensures every HTTP request has a correlation/session ID.
/// Reads "X-Correlation-Id" from request headers (if present) or generates a new one.
/// The ID is stored in HttpContext.Items for downstream consumption
/// and added to the response headers.
/// </summary>
public sealed class SessionTrackingMiddleware : IMiddleware
{
    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        var correlationId = context.Request.Headers.TryGetValue(AppConstants.CorrelationHeaderName, out var values)
            ? values.FirstOrDefault() ?? AppConstants.GetGuid()
            : AppConstants.GetGuid();

        context.Items[AppConstants.CorrelationHeaderName] = correlationId;

        context.Response.OnStarting(() =>
        {
            context.Response.Headers[AppConstants.CorrelationHeaderName] = correlationId;
            return Task.CompletedTask;
        });

        await next(context);
    }
}
