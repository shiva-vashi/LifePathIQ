namespace LiPi.Logging;

/// <summary>
/// Extension methods for classifying exceptions in catch-all handlers.
/// </summary>
public static class ExceptionExtensions
{
    /// <summary>
    /// Returns <c>true</c> for exceptions that leave the process in an unknown state and must never be
    /// swallowed. Use as a filter on broad handlers: <c>catch (Exception ex) when (!ex.IsFatal())</c>.
    /// </summary>
    public static bool IsFatal(this Exception exception) =>
        exception is (OutOfMemoryException and not InsufficientMemoryException)
            or StackOverflowException
            or AccessViolationException;
}
