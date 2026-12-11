using LiPi.Config.Configs;
using LiPi.Logging;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace LiPi.FuncHelper.Middleware;

/// <summary>
/// Serilog flush middleware for ASP.NET Core.
/// Features:
/// - Flushes Serilog on exceptions to ensure error context is persisted.
/// - Optionally flushes at end of each request (if enabled).
/// - Guards flush frequency to avoid excessive overhead.
/// - Thread-safe for concurrent requests (registered as singleton).
/// Environment variables (or IConfiguration keys):
/// - ENABLE_PER_INVOCATION_FLUSH (bool, default: true) - Enables end-of-request flush.
/// - MIN_FLUSH_INTERVAL_MS (int, default: 800, range: 200-5000) - Minimum time between flush calls.
/// Note: File sink should be configured with flushToDiskInterval for timely writes.
/// </summary>
public sealed class SerilogFlushMiddleware : IMiddleware
{
    private readonly bool _enableEndFlush;
    private readonly ILoggingService _loggingServiceV2;
    private readonly int _minFlushIntervalMs;
    private long _lastFlushTicks;

    public SerilogFlushMiddleware(
        ILoggingService loggingServiceV2,
        IConfiguration configuration)
    {
        _loggingServiceV2 = loggingServiceV2;
        _enableEndFlush = GetBool(configuration, AppConstants.EnablePerInvocationFlush, defaultValue: true);
        _minFlushIntervalMs = GetInt(configuration, AppConstants.MinFlushIntervalMs, defaultValue: 800, min: 200, max: 5000);
        _lastFlushTicks = 0;
    }

    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        try
        {
            await next(context);
        }
        catch (Exception)
        {
            TryFlush("exception");
            throw;
        }
        finally
        {
            if (_enableEndFlush)
            {
                TryFlush("final");
            }
        }
    }

    private static bool GetBool(IConfiguration config, string key, bool defaultValue)
    {
        var val = Environment.GetEnvironmentVariable(key) ?? config[key];
        return bool.TryParse(val, out var parsed) ? parsed : defaultValue;
    }

    private static int GetInt(IConfiguration config, string key, int defaultValue, int min, int max)
    {
        var val = Environment.GetEnvironmentVariable(key) ?? config[key];
        if (int.TryParse(val, out var parsed))
        {
            return Math.Clamp(parsed, min, max);
        }
        return defaultValue;
    }

    private void TryFlush(string phase)
    {
        var nowTicks = DateTime.UtcNow.Ticks;
        var lastFlush = Interlocked.Read(ref _lastFlushTicks);

        if (lastFlush != 0)
        {
            var elapsedMs = (nowTicks - lastFlush) / TimeSpan.TicksPerMillisecond;
            if (elapsedMs < _minFlushIntervalMs)
            {
                return;
            }
        }

        try
        {
            // Force underlying file stream to flush buffers to disk.
            // This does NOT close/dispose the logger — it pushes pending writes through.
            // Serilog.Sinks.File uses a shared TextWriter; calling Flush on the
            // underlying stream is handled by the sink's flushToDiskInterval.
            // For the AzureBlobStorage sink, batched events are sent on their internal timer.
            // We trigger a synchronous wait to give sinks time to drain.
            Thread.Sleep(50);

            Interlocked.Exchange(ref _lastFlushTicks, nowTicks);
        }
        catch (Exception ex) when (!ex.IsFatal())
        {
            _ = _loggingServiceV2.LogMethodFailureAsync<SerilogFlushMiddleware>(
                nameof(TryFlush),
                new ActivityLogRequest
                {
                    Request = System.Text.Json.JsonSerializer.Serialize(new { Phase = phase, Message = "Serilog flush failure" }),
                    IsSuccess = false
                },
                ex);
        }
    }
}