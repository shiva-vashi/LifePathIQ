using System.Text.Json.Serialization;

namespace LiPi.Logging;

/// <summary>
/// Severity level for structured log entries.
/// Aligned with the standard six-tier model used by
/// <c>Microsoft.Extensions.Logging</c> and Serilog.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum LoggingLevel
{
    /// <summary>Finest-grained diagnostic information.</summary>
    Trace = 0,

    /// <summary>Internal system events useful during development.</summary>
    Debug = 1,

    /// <summary>Normal operational messages — no action required.</summary>
    Information = 2,

    /// <summary>Unexpected behaviour that does not prevent the operation from completing.</summary>
    Warning = 3,

    /// <summary>A failure in the current operation (not a system-wide failure).</summary>
    Error = 4,

    /// <summary>A critical failure that demands immediate attention.</summary>
    Critical = 5
}