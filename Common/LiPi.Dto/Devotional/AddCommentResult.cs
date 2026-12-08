namespace LiPi.Dto.Devotional;

public sealed class AddCommentResult
{
    public bool Success { get; init; }
    public string UserName { get; init; } = string.Empty;
    public string Comment { get; init; } = string.Empty;
    public string FormattedDate { get; init; } = string.Empty;

    /// <summary>User-facing reason when <see cref="Success"/> is false; null for invalid input.</summary>
    public string? ErrorMessage { get; init; }
}
