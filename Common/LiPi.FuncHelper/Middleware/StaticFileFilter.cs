namespace LiPi.FuncHelper.Middleware;

/// <summary>
/// Shared helper for identifying static file requests that should bypass
/// custom middleware logging, auth logging, and session tracking.
/// </summary>
internal static class StaticFileFilter
{
    internal static bool IsStaticFilePath(string? path)
    {
        if (string.IsNullOrEmpty(path))
        {
            return false;
        }

        return path.StartsWith("/lib/", StringComparison.OrdinalIgnoreCase)
            || path.EndsWith(".css", StringComparison.OrdinalIgnoreCase)
            || path.EndsWith(".js", StringComparison.OrdinalIgnoreCase);
    }
}