using System.Text.Json.Serialization;

namespace LiPi.Logging;

/// <summary>
/// Specialized log request for message broker operations (Kinesis, SQS, SNS, Service Bus, Event Hub, etc.).
/// Captures message details, target information, and operation outcome for structured logging.
/// </summary>
public sealed class MessageBrokerLogRequest : BaseLogRequest
{
    /// <summary>
    /// Initializes a new instance of <see cref="MessageBrokerLogRequest"/> with the required operation details.
    /// </summary>
    /// <param name="requestType">The type of message broker (e.g., ServiceBus, SqsQueue, KinesisStream).</param>
    /// <param name="isSuccess">Whether the message broker operation completed successfully.</param>
    public MessageBrokerLogRequest(RequestType requestType, bool isSuccess)
    {
        RequestType = requestType;
        IsSuccess = isSuccess;
    }

    /// <summary>
    /// The name of the queue, topic, stream, or event hub targeted by the operation.
    /// </summary>
    [JsonPropertyName("destination")]
    public string? Destination { get; set; }

    /// <summary>
    /// The message body or payload sent to or received from the broker.
    /// </summary>
    [JsonPropertyName("messageBody")]
    public string? MessageBody { get; set; }

    /// <summary>
    /// The serialized response from the broker (e.g., send receipt, sequence number).
    /// </summary>
    [JsonPropertyName("responseContent")]
    public string? ResponseContent { get; set; }

    /// <summary>
    /// The cloud region endpoint where the broker is hosted (e.g., "eastus", "us-east-1").
    /// </summary>
    [JsonPropertyName("regionEndpoint")]
    public string? RegionEndpoint { get; set; }

    /// <summary>
    /// Optional message identifier assigned by the broker or caller.
    /// </summary>
    [JsonPropertyName("messageId")]
    public string? MessageId { get; set; }
}