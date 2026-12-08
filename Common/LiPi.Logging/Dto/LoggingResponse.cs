namespace LiPi.Logging;

/// <summary>
/// Represents the outcome of a logging operation performed by <see cref="BaseLoggingService"/>.
/// </summary>
public sealed record LoggingResponse
{
    public bool Success { get; init; }
    public LoggingLevel Level { get; init; }
    public LoggingRequest? Request { get; init; }
    public string? ErrorMessage { get; init; }

    public static LoggingResponse Ok(LoggingRequest request, LoggingLevel level) => new()
    {
        Success = true,
        Level = level,
        Request = request
    };

    public static LoggingResponse Fail(LoggingRequest request, LoggingLevel level, string errorMessage) => new()
    {
        Success = false,
        Level = level,
        Request = request,
        ErrorMessage = errorMessage
    };
}