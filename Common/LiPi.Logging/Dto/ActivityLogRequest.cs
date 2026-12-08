using System.Text.Json.Serialization;

namespace LiPi.Logging;

/// <summary>
/// Specialized log request for custom method-level activity logging.
/// Provides a structured container instead of loose string parameters.
/// </summary>
public sealed class ActivityLogRequest : BaseLogRequest
{
    /// <summary>
    /// The serialized request body or input data for the method being logged.
    /// </summary>
    [JsonPropertyName("request")]
    public string? Request { get; set; }

    /// <summary>
    /// The serialized response or output data from the method being logged.
    /// </summary>
    [JsonPropertyName("response")]
    public string? Response { get; set; }

    /// <summary>
    /// Generic reporting key-value pair slot 1 for dashboard/BI grouping dimensions.
    /// </summary>
    [JsonPropertyName("pair1")]
    public ReportingPair? Pair1 { get; set; }

    /// <summary>
    /// Generic reporting key-value pair slot 2.
    /// </summary>
    [JsonPropertyName("pair2")]
    public ReportingPair? Pair2 { get; set; }

    /// <summary>
    /// Generic reporting key-value pair slot 3.
    /// </summary>
    [JsonPropertyName("pair3")]
    public ReportingPair? Pair3 { get; set; }

    /// <summary>
    /// Generic reporting key-value pair slot 4.
    /// </summary>
    [JsonPropertyName("pair4")]
    public ReportingPair? Pair4 { get; set; }

    /// <summary>
    /// Generic reporting key-value pair slot 5.
    /// </summary>
    [JsonPropertyName("pair5")]
    public ReportingPair? Pair5 { get; set; }

    /// <summary>
    /// Optional application name override for the log entry.
    /// </summary>
    [JsonPropertyName("appName")]
    public string? AppName { get; set; }

    /// <summary>
    /// Optional metadata to attach to the log entry.
    /// </summary>
    [JsonPropertyName("metaData")]
    public MetaData? MetaData { get; set; }
}