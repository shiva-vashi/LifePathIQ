namespace LiPi.Logging;

/// <summary>
/// Configuration options for <see cref="BaseLoggingService"/> payload handling.
/// </summary>
public sealed class LoggingServiceOptions
{
    /// <summary>
    /// When true, payloads are kept inline and external storage upload is skipped.
    /// Equivalent to the legacy "SkipElkS3Log" environment variable.
    /// </summary>
    public bool SkipExternalPayloadStorage { get; set; }

    /// <summary>
    /// The minimum logging level at which request/response payloads should be
    /// stripped (cleared) when the HTTP status does not indicate a client/server error (4xx/5xx).
    /// Defaults to <see cref="LoggingLevel.Error"/>.
    /// </summary>
    public LoggingLevel PayloadStripLevel { get; set; } = LoggingLevel.Error;

    /// <summary>
    /// When true, payloads are always stripped at Warning level regardless of HTTP status.
    /// </summary>
    public bool StripPayloadsAtWarning { get; set; } = true;
}