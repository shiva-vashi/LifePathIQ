using System.Text.Json.Serialization;

namespace LiPi.Logging;

/// <summary>
/// A single key-value reporting dimension attached to a log entry.
/// </summary>
public sealed record ReportingPair
{
    [JsonPropertyName("key")]
    public string? Key { get; init; }

    [JsonPropertyName("value")]
    public string? Value { get; init; }
}