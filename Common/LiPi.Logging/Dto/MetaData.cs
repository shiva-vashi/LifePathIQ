using System.Text.Json.Serialization;

namespace LiPi.Logging;

/// <summary>
/// Cloud execution context and file-processing metadata attached to each log entry.
/// Supports both AWS Lambda and Azure Functions execution models.
/// </summary>
public sealed class MetaData
{
    // ── File processing ─────────────────────────────────────────────

    [JsonPropertyName("fileName")]
    public string? FileName { get; set; }

    [JsonPropertyName("fileCount")]
    public int FileCount { get; set; }

    [JsonPropertyName("fileCountProcessed")]
    public int FileCountProcessed { get; set; }

    // ── Message routing ─────────────────────────────────────────────

    [JsonPropertyName("originator")]
    public string? Originator { get; set; }

    [JsonPropertyName("messageRoute")]
    public string? MessageRoute { get; set; }

    [JsonPropertyName("batcherId")]
    public string? BatcherId { get; set; }

    // ── AWS context ─────────────────────────────────────────────────

    [JsonPropertyName("invokedFunctionArn")]
    public string? InvokedFunctionArn { get; set; }

    [JsonPropertyName("awsRequestId")]
    public string? AwsRequestId { get; set; }

    // ── Azure context ───────────────────────────────────────────────

    [JsonPropertyName("azureInvocationId")]
    public string? AzureInvocationId { get; set; }

    [JsonPropertyName("azureFunctionName")]
    public string? AzureFunctionName { get; set; }

    [JsonPropertyName("azureResourceId")]
    public string? AzureResourceId { get; set; }

    [JsonPropertyName("azureSubscriptionId")]
    public string? AzureSubscriptionId { get; set; }

    [JsonPropertyName("azureResourceGroup")]
    public string? AzureResourceGroup { get; set; }

    // ── Cloud-agnostic ──────────────────────────────────────────────

    [JsonPropertyName("region")]
    public string? Region { get; set; }

    // ── Channel ─────────────────────────────────────────────────────

    [JsonPropertyName("isTwoWay")]
    public bool? IsTwoWay { get; set; }
}