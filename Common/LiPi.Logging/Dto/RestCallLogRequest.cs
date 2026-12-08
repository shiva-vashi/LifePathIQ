using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace LiPi.Logging;

/// <summary>
/// Specialized log request for outbound REST/HTTP service calls.
/// Captures the full request/response lifecycle for structured logging and diagnostics.
/// </summary>
public sealed class RestCallLogRequest : BaseLogRequest
{
    /// <summary>
    /// The logical resource or API endpoint name being called (e.g., "WeatherApi", "UserService").
    /// </summary>
    [JsonPropertyName("resource")]
    public string? Resource { get; set; }

    /// <summary>
    /// The full URL of the outbound HTTP request.
    /// </summary>
    [JsonPropertyName("requestUrl")]
    public string? RequestUrl { get; set; }

    /// <summary>
    /// The HTTP method used for the request (e.g., GET, POST, PUT, DELETE).
    /// </summary>
    [JsonPropertyName("httpMethod")]
    public string? HttpMethod { get; set; }

    /// <summary>
    /// The HTTP headers sent with the request. Sensitive headers should be redacted before logging.
    /// </summary>
    [JsonPropertyName("requestHeaders")]
    public Dictionary<string, string>? RequestHeaders { get; set; }

    /// <summary>
    /// Optional query string or route parameters passed with the request.
    /// </summary>
    [JsonPropertyName("requestParameters")]
    public object? RequestParameters { get; set; }

    /// <summary>
    /// The serialized request body sent to the remote service. Sensitive data should be redacted before logging.
    /// </summary>
    [JsonPropertyName("requestBody")]
    public string? RequestBody { get; set; }

    /// <summary>
    /// The response body returned by the remote service. May be truncated for large payloads.
    /// </summary>
    [JsonPropertyName("responseContent")]
    public string? ResponseContent { get; set; }

    /// <summary>
    /// The name of the calling application, used to identify the source of the outbound call.
    /// </summary>
    [JsonPropertyName("appName")]
    public string? AppName { get; set; }
}