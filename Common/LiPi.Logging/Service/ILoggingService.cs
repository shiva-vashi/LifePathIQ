using System;
using System.Threading.Tasks;

namespace LiPi.Logging;

/// <summary>
/// High-level logging helper that builds <see cref="LoggingRequest"/> instances
/// from specialized DTOs (DB, REST, method-level) and delegates to <see cref="BaseLoggingService"/>.
/// Mirrors the convenience pattern from Mmcr.Logger's ILoggingHelper.
/// </summary>
public interface ILoggingService
{
    // ── Database ─────────────────────────────────────────────────

    Task<LoggingRequest> LogDbSuccessAsync<T>(string methodName, DbLogRequest dbLogRequest);

    Task<LoggingRequest> LogDbFailureAsync<T>(string methodName, DbLogRequest dbLogRequest, Exception exception);

    // ── REST / HTTP calls ────────────────────────────────────────

    Task<LoggingRequest> LogRestSuccessAsync<T>(string methodName, RestCallLogRequest restLogRequest);

    Task<LoggingRequest> LogRestFailureAsync<T>(string methodName, RestCallLogRequest restLogRequest, Exception exception);

    // ── Message broker ───────────────────────────────────────────────

    Task<LoggingRequest> LogBrokerSuccessAsync<T>(string methodName, MessageBrokerLogRequest brokerLogRequest);

    Task<LoggingRequest> LogBrokerFailureAsync<T>(string methodName, MessageBrokerLogRequest brokerLogRequest, Exception exception);

    // ── Custom method logging ────────────────────────────────────────

    Task<LoggingRequest> LogMethodSuccessAsync<T>(string methodName, ActivityLogRequest activityLogRequest);

    Task<LoggingRequest> LogMethodFailureAsync<T>(string methodName, ActivityLogRequest activityLogRequest, Exception exception);

    /// <summary>
    /// Full method-level log with an optional inflate callback for caller customisation.
    /// </summary>
    Task<LoggingRequest> LogMethodAsync<T>(string methodName, ActivityLogRequest activityLogRequest, Exception? exception, Action<LoggingRequest>? inflateCallback = null);
}