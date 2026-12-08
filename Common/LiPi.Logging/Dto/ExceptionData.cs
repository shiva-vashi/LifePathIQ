using System;
using System.Text.Json.Serialization;

namespace LiPi.Logging;

/// <summary>
/// Serialization-safe snapshot of an <see cref="System.Exception"/>.
/// Captures only the data needed for structured logging — avoids serialising
/// the full exception object graph (inner exceptions, targets, HResult, etc.).
/// </summary>
/// <remarks>
/// Defined as a <c>record</c> for built-in value-equality, concise syntax,
/// and natural immutability — ideal for small data carriers.
/// </remarks>
public sealed record ExceptionData
{
    [JsonPropertyName("message")]
    public required string Message { get; init; }

    [JsonPropertyName("stackTrace")]
    public string? StackTrace { get; init; }

    /// <summary>
    /// Fully-qualified exception type name (e.g. System.TimeoutException).
    /// Enables grouping errors by exception class on dashboards.
    /// </summary>
    [JsonPropertyName("exceptionType")]
    public string? ExceptionType { get; init; }

    /// <summary>
    /// Creates an <see cref="ExceptionData"/> from a <see cref="System.Exception"/>,
    /// optionally stripping the stack trace (e.g. at <c>Warn</c> log level).
    /// </summary>
    public static ExceptionData FromException(System.Exception exception, bool includeStackTrace = true)
    {
        ArgumentNullException.ThrowIfNull(exception);

        return new ExceptionData
        {
            Message = exception.Message,
            StackTrace = includeStackTrace ? exception.StackTrace : null,
            ExceptionType = exception.GetType().FullName
        };
    }
}