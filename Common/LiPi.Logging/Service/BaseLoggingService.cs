using System.Text.Json;
using Microsoft.Extensions.Logging;

namespace LiPi.Logging;

/// <summary>
/// Base logging service that handles every <see cref="LoggingLevel"/>, every <see cref="RequestType"/>,
/// and any combination of request / response / exception data through a single
/// unified pipeline. Consumed by <see cref="LoggingService"/> via inheritance.
/// </summary>
public class BaseLoggingService
{
    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        WriteIndented = false,
        //DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Converters = { new UtcRoundTripDateTimeConverter() }
    };

    private readonly ILogger<BaseLoggingService> _logger;
    private readonly LoggingServiceOptions _options;
    private readonly IPayloadStorageClient? _payloadStorageClient;

    public BaseLoggingService(LoggingServiceOptions options, IPayloadStorageClient? payloadStorageClient = null,
        ILogger<BaseLoggingService>? logger = null)
    {
        _options = options ?? new LoggingServiceOptions();
        _payloadStorageClient = payloadStorageClient;
        _logger = logger!;
    }

    public virtual async Task<LoggingRequest> LogAsync<T>(LoggingRequest request, LoggingLevel level)
    {
        ArgumentNullException.ThrowIfNull(request);

        try
        {
            request.SourceContext = typeof(T).FullName;
            EnrichRequest(request, level);

            ApplyPayloadStripping(request, level);

            await OffloadPayloadsAsync(request).ConfigureAwait(false);

            var json = SerializeEntry(request, level);

            await WriteLogEntryAsync(json, level, request.RequestType).ConfigureAwait(false);

            return request.MarkOk(level);
        }
        catch (Exception ex) when (!ex.IsFatal())
        {
            return request.MarkFail(level, ex.Message);
        }
    }

    // ── Private helpers ──────────────────────────────────────────────

    private static void EnrichRequest(LoggingRequest request, LoggingLevel level)
    {
        request.LoggingLevel ??= level;

        if (request.EndTime == default)
        {
            request.EndTime = DateTime.UtcNow;
        }

        if (string.IsNullOrWhiteSpace(request.TrackingId))
        {
            request.TrackingId = Guid.NewGuid().ToString();
        }

        if (request.RequestSizeBytes is null && request.Request is not null)
        {
            request.RequestSizeBytes = System.Text.Encoding.UTF8.GetByteCount(request.Request);
        }

        if (request.ResponseSizeBytes is null && request.Response is not null)
        {
            request.ResponseSizeBytes = System.Text.Encoding.UTF8.GetByteCount(request.Response);
        }

        if (request.Exception is not null && request.ExceptionSnapshot is null)
        {
            bool includeStack = level >= LoggingLevel.Error;
            request.ExceptionSnapshot = ExceptionData.FromException(request.Exception, includeStack);
        }
    }

    private static string SerializeEntry(LoggingRequest request, LoggingLevel level)
    {
        var wrapper = new
        {
            level = level.ToString(),
            timestamp = DateTime.UtcNow,
            loggingV1 = request,
            environment = request.Environment
        };

        return JsonSerializer.Serialize(wrapper, _jsonOptions);
    }

    private void ApplyPayloadStripping(LoggingRequest request, LoggingLevel level)
    {
        if (_options.StripPayloadsAtWarning && level == LoggingLevel.Warning)
        {
            request.Request = null;
            request.Response = null;
            return;
        }

        if (level >= _options.PayloadStripLevel && ShouldStripAtErrorLevel(request))
        {
            request.Request = null;
            request.Response = null;
        }
    }

    private static bool ShouldStripAtErrorLevel(LoggingRequest request)
    {
        if (request.HttpStatusCode is null)
        {
            return true;
        }

        return request.HttpStatusCode < 400 || request.HttpStatusCode > 600;
    }

    private async Task OffloadPayloadsAsync(LoggingRequest request)
    {
        if (_options.SkipExternalPayloadStorage || _payloadStorageClient is null)
        {
            return;
        }

        if (!string.IsNullOrWhiteSpace(request.Request) || !string.IsNullOrWhiteSpace(request.Response))
        {
            var payload = JsonSerializer.Serialize(new
            {
                request.Request,
                request.Response
            }, _jsonOptions);

            var link = await _payloadStorageClient.UploadPayloadAsync(payload, request.TrackingId ?? string.Empty).ConfigureAwait(false);

            request.Request = link;
            request.Response = link;
        }
    }

    protected virtual Task WriteLogEntryAsync(
        string serializedEntry,
        LoggingLevel level,
        RequestType? requestType)
    {
        var logLevel = level switch
        {
            LoggingLevel.Trace => Microsoft.Extensions.Logging.LogLevel.Trace,
            LoggingLevel.Debug => Microsoft.Extensions.Logging.LogLevel.Debug,
            LoggingLevel.Information => Microsoft.Extensions.Logging.LogLevel.Information,
            LoggingLevel.Warning => Microsoft.Extensions.Logging.LogLevel.Warning,
            LoggingLevel.Error => Microsoft.Extensions.Logging.LogLevel.Error,
            LoggingLevel.Critical => Microsoft.Extensions.Logging.LogLevel.Critical,
            _ => Microsoft.Extensions.Logging.LogLevel.Information
        };

        if (_logger is not null && _logger.IsEnabled(logLevel))
        {
#pragma warning disable CA1848 // Use LoggerMessage delegates — entry is pre-serialized, no additional formatting needed
            _logger.Log(logLevel, "{@Entry}", serializedEntry);
#pragma warning restore CA1848
        }

        Console.WriteLine(serializedEntry);

        return Task.CompletedTask;
    }
}
