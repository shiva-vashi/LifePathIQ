using System;
using System.Text.Json.Serialization;

namespace LiPi.Logging;

/// <summary>
/// Base class for all logging request DTOs. Provides common timing and log-level properties
/// shared across database, REST, message broker, and custom activity log requests.
/// </summary>
public abstract class BaseLogRequest
{
    /// <summary>
    /// The UTC timestamp when the operation started. Defaults to <see cref="DateTime.UtcNow"/> at construction.
    /// </summary>
    [JsonPropertyName("startTime")]
    public DateTime StartTime { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// The UTC timestamp when the operation completed. Set this before logging to capture duration.
    /// </summary>
    [JsonPropertyName("endTime")]
    public DateTime? EndTime { get; set; }

    /// <summary>
    /// Optional log level override. When set, this takes precedence over the default
    /// level resolution (Information for success, Error for exceptions).
    /// </summary>
    [JsonPropertyName("level")]
    public LoggingLevel? Level { get; set; }

    /// <summary>
    /// Indicates whether the operation completed successfully.
    /// When not set, the logging service infers success from the absence of an exception.
    /// </summary>
    [JsonPropertyName("isSuccess")]
    public bool? IsSuccess { get; set; }

    /// <summary>
    /// The number of attempts made before the operation succeeded or ultimately failed.
    /// Example: 1 (first attempt), 3 (succeeded after 2 retries).
    /// </summary>
    [JsonPropertyName("attemptCount")]
    public int? AttemptCount { get; set; }

    /// <summary>
    /// The type/protocol of the request being logged (e.g., Database, RestService, ServiceBus).
    /// </summary>
    [JsonPropertyName("requestType")]
    public RequestType? RequestType { get; set; }

    /// <summary>
    /// The connection string, hostname, or URI of the target system.
    /// </summary>
    [JsonPropertyName("targetAddress")]
    public string? TargetAddress { get; set; }

    /// <summary>
    /// The HTTP or operation status code returned (e.g., 200, 404, 500).
    /// </summary>
    [JsonPropertyName("statusCode")]
    public int StatusCode { get; set; }
}