using System;
using System.Text.Json.Serialization;

namespace LiPi.Logging;

/// <summary>
/// Unified logging request DTO — serves as both the caller-facing input and the serialized log entry.
/// </summary>
public sealed class LoggingRequest
{
    #region Identity

    /// <summary>
    /// A unique identifier used to track a single request across the system.
    /// Example: "TRK-20250601-abc123"
    /// </summary>
    [JsonPropertyName("trackingId")]
    public string? TrackingId { get; set; }

    /// <summary>
    /// A unique identifier for an individual operation within a batch request.
    /// When processing batch items, set this per item while TrackingId stays constant for the whole request.
    /// Example: "op-a1b2c3d4-e5f6-7890-abcd-ef1234567890"
    /// </summary>
    [JsonPropertyName("operationId")]
    public string? OperationId { get; set; }

    /// <summary>
    /// The user's session identifier, useful for grouping all actions within one login session.
    /// Example: "sess_7f3a9b2e-4c61-4d8a-b5f0-1a2b3c4d5e6f"
    /// </summary>
    [JsonPropertyName("sessionId")]
    public string? SessionId { get; set; }

    /// <summary>
    /// The primary identity of the user or service principal performing the action.
    /// Example: "user@example.com" or "sp-backend-worker"
    /// </summary>
    [JsonPropertyName("identityId")]
    public string? IdentityId { get; set; }

    /// <summary>
    /// An optional secondary identity, such as a delegated or impersonated user.
    /// Example: "admin@example.com" (when acting on behalf of another user) or same user could be phone number
    /// </summary>
    [JsonPropertyName("secondaryIdentityId")]
    public string? SecondaryIdentityId { get; set; }

    /// <summary>
    /// The tenant identifier in a multi-tenant application.
    /// Example: "tenant-contoso" or "org_12345"
    /// </summary>
    [JsonPropertyName("tenantId")]
    public string? TenantId { get; set; }

    /// <summary>
    /// The identifier of the specific resource being acted upon.
    /// Example: "/subscriptions/.../resourceGroups/myRg/providers/Microsoft.Storage/storageAccounts/myAccount"
    ///
    /// </summary>
    [JsonPropertyName("resourceId")]
    public string? ResourceId { get; set; }

    #endregion Identity

    #region Distributed tracing

    /// <summary>
    /// The span identifier of the parent operation that initiated this span.
    /// Example: "span-000f1e2d" (the calling service's span) mostly for orchestrator and subscriber
    /// </summary>
    [JsonPropertyName("parentSpanId")]
    public string? ParentSpanId { get; set; }

    #endregion Distributed tracing

    #region Application context

    /// <summary>
    /// A unique identifier for the application emitting the log. Current APP ID
    /// Example: "app-lifePathIQ-api" or "d4e5f6a7-b8c9-0d1e-2f3a-4b5c6d7e8f9a"
    /// </summary>
    [JsonPropertyName("appId")]
    public string? AppId { get; set; }

    /// <summary>
    /// A human-readable name for the application.Current APP Name
    /// Example: "LifePathIQ.WebApp" or "NotificationService"
    /// </summary>
    [JsonPropertyName("appName")]
    public string? AppName { get; set; }

    /// <summary>
    /// The name of the OAuth/registered application when the request originates from an OAuth flow.
    /// Example: "LifePathIQ-MobileClient"
    /// </summary>
    [JsonPropertyName("oauthAppName")]
    public string? OauthAppName { get; set; }

    /// <summary>
    /// The name of the method or function where the log entry originates.
    /// Example: "UserService.GetUserByIdAsync"
    /// </summary>
    [JsonPropertyName("methodName")]
    public string MethodName { get; init; }

    /// <summary>
    /// A logical operation name that groups related log entries (e.g., a use-case or feature name).
    /// Example: "CreateOrder" or "ProcessPayment"
    /// </summary>
    [JsonPropertyName("operationName")]
    public string? OperationName { get; set; }

    /// <summary>
    /// The fully qualified type name of the class emitting the log, typically set automatically.
    /// Example: "LiPi.Services.UserService" like namespace to the class
    /// </summary>
    [JsonPropertyName("sourceContext")]
    public string? SourceContext { get; set; }

    /// <summary>
    /// The deployment environment the application is running in.
    /// Example: "dev", "ape", or "prod"
    /// </summary>
    [JsonPropertyName("environment")]
    public string? Environment { get; set; }

    /// <summary>
    /// The version of the deployed service, useful for correlating logs with specific releases.
    /// Example: "2.4.1" or "2025.06.01-rc1"
    /// </summary>
    [JsonPropertyName("serviceVersion")]
    public string? ServiceVersion { get; set; }

    /// <summary>
    /// The cloud provider where the application is hosted.
    /// Example: CloudProvider.Azure, CloudProvider.AWS
    /// </summary>
    [JsonPropertyName("cloudProvider")]
    public CloudProvider? CloudProvider { get; set; }

    #endregion Application context

    #region Severity & message

    /// <summary>
    /// The severity level of the log entry.
    /// Example: LoggingLevel.Info, LoggingLevel.Error
    /// </summary>
    [JsonPropertyName("loggingLevel")]
    public LoggingLevel? LoggingLevel { get; set; }

    /// <summary>
    /// Indicates how sensitive the logged data is, driving masking or redaction policies.
    /// Example: SensitivityLevel.PII, SensitivityLevel.Public
    /// </summary>
    [JsonPropertyName("sensitivityLevel")]
    public SensitivityLevel? SensitivityLevel { get; set; }

    /// <summary>
    /// A human-readable log message describing what happened.
    /// Example: "User 'jdoe' successfully created order #9876."
    /// </summary>
    [JsonPropertyName("message")]
    public string? Message { get; set; }

    #endregion Severity & message

    #region Request / Response payload

    /// <summary>
    /// The serialized request body or summary, useful for debugging API calls.
    /// Example: "{\"userId\":42,\"action\":\"deactivate\"}"
    /// </summary>
    [JsonPropertyName("request")]
    public string? Request { get; set; }

    /// <summary>
    /// The type/protocol of the request being logged.
    /// Example: RequestType.Http, RequestType.Grpc, RequestType.ServiceBus
    /// </summary>
    [JsonPropertyName("requestType")]
    public RequestType? RequestType { get; set; }

    /// <summary>
    /// The serialized response body or summary returned by the operation.
    /// Example: "{\"status\":\"ok\",\"orderId\":9876}"
    /// </summary>
    [JsonPropertyName("response")]
    public string? Response { get; set; }

    /// <summary>
    /// The HTTP method used for the request (when applicable).
    /// Example: "GET", "POST", "PUT", "DELETE"
    /// </summary>
    [JsonPropertyName("httpMethod")]
    public string? HttpMethod { get; set; }

    /// <summary>
    /// The HTTP status code returned by the operation.
    /// Example: 200 (OK), 404 (Not Found), 500 (Internal Server Error)
    /// </summary>
    [JsonPropertyName("httpStatusCode")]
    public int? HttpStatusCode { get; set; }

    /// <summary>
    /// Indicates whether the logged operation completed successfully.
    /// Example: true (request succeeded), false (request failed)
    /// </summary>
    [JsonPropertyName("isSuccess")]
    public bool? IsSuccess { get; set; }

    /// <summary>
    /// The size of the outgoing request payload in bytes.
    /// Example: 2048 (a 2 KB request body)
    /// </summary>
    [JsonPropertyName("requestSizeBytes")]
    public long? RequestSizeBytes { get; set; }

    /// <summary>
    /// The size of the incoming response payload in bytes.
    /// Example: 10240 (a 10 KB response body)
    /// </summary>
    [JsonPropertyName("responseSizeBytes")]
    public long? ResponseSizeBytes { get; set; }

    /// <summary>
    /// The number of retry attempts made before the operation succeeded or ultimately failed.
    /// Example: 0 (no retries), 3 (retried three times)
    /// </summary>
    [JsonPropertyName("retryCount")]
    public int? RetryCount { get; set; }

    #endregion Request / Response payload

    #region Batch / delivery metrics

    /// <summary>
    /// The total number of items received in a batch operation.
    /// Example: 500 (500 messages pulled from a queue)
    /// </summary>
    [JsonPropertyName("incomingCount")]
    public int? IncomingCount { get; set; }

    /// <summary>
    /// The number of items in the batch that were processed successfully.
    /// Example: 495
    /// </summary>
    [JsonPropertyName("successCount")]
    public int? SuccessCount { get; set; }

    /// <summary>
    /// The number of items in the batch that failed processing.
    /// Example: 5
    /// </summary>
    [JsonPropertyName("failedCount")]
    public int? FailedCount { get; set; }

    #endregion Batch / delivery metrics

    #region Routing / targeting

    /// <summary>
    /// The original route or URL path of the incoming request.
    /// Example: "/api/v2/users/42/orders"
    /// </summary>
    [JsonPropertyName("incomingRoute")]
    public string? IncomingRoute { get; set; }

    /// <summary>
    /// The type of the source system that initiated the request.
    /// Example: TargetType.Api, TargetType.Queue, TargetType.EventGrid
    /// </summary>
    [JsonPropertyName("sourceType")]
    public TargetType? SourceType { get; set; }

    /// <summary>
    /// The address or endpoint of the source system.
    /// Example: "https://partner-api.example.com/webhook" or "sb://mybus.servicebus.windows.net/orders"
    /// </summary>
    [JsonPropertyName("sourceAddress")]
    public string? SourceAddress { get; set; }

    /// <summary>
    /// The detected NLP intent when the request originates from a conversational/AI interface.
    /// Example: "BookFlight", "CheckBalance"
    /// </summary>
    [JsonPropertyName("nlpIntent")]
    public string? NlpIntent { get; set; }

    /// <summary>
    /// The address or endpoint of the downstream target system being called.
    /// Example: "https://internal-service.example.com/api/process"
    /// </summary>
    [JsonPropertyName("targetAddress")]
    public string? TargetAddress { get; set; }

    /// <summary>
    /// The type of the downstream target system.
    /// Example: TargetType.Database, TargetType.Api, TargetType.BlobStorage
    /// </summary>
    [JsonPropertyName("targetType")]
    public TargetType? TargetType { get; set; }

    #endregion Routing / targeting

    #region Journey

    /// <summary>
    /// The high-level journey or workflow the user is going through.
    /// Example: "Onboarding", "Checkout", "AccountRecovery"
    /// </summary>
    [JsonPropertyName("journeyType")]
    public string? JourneyType { get; set; }

    /// <summary>
    /// A more specific step or phase within the journey.
    /// Example: "EmailVerification", "PaymentConfirmation", "ShippingSelection"
    /// </summary>
    [JsonPropertyName("journeySubType")]
    public string? JourneySubType { get; set; }

    #endregion Journey

    #region Timing

    /// <summary>
    /// The UTC timestamp when the operation started. Defaults to <see cref="DateTime.UtcNow"/> at construction.
    /// Example: 2025-06-01T14:30:00.000Z
    /// </summary>
    [JsonPropertyName("startTime")]
    public DateTime StartTime { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// The UTC timestamp when the operation completed. Set this before logging to capture duration.
    /// Example: 2025-06-01T14:30:02.350Z
    /// </summary>
    [JsonPropertyName("endTime")]
    public DateTime EndTime { get; set; }

    /// <summary>
    /// The computed elapsed duration in milliseconds between <see cref="StartTime"/> and <see cref="EndTime"/>.
    /// Example: 2350.0 (2.35 seconds)
    /// </summary>
    [JsonPropertyName("responseTimeInMilliseconds")]
    public double ResponseTimeInMilliseconds => Math.Abs((EndTime - StartTime).TotalMilliseconds);

    #endregion Timing

    #region Error

    /// <summary>
    /// An application-defined error code for categorizing failures.
    /// Example: "ERR_USER_NOT_FOUND", "TIMEOUT_DOWNSTREAM", "VALIDATION_001"
    /// </summary>
    [JsonPropertyName("errorCode")]
    public string? ErrorCode { get; set; }

    /// <summary>
    /// The raw exception object. Ignored during JSON serialization; use <see cref="ExceptionSnapshot"/> for persistence.
    /// Example: catch (HttpRequestException ex) { request.Exception = ex; }
    /// </summary>
    [JsonIgnore]
    public Exception? Exception { get; set; }

    /// <summary>
    /// A serializable snapshot of the exception data (type, message, stack trace).
    /// Populated from <see cref="Exception"/> before the log entry is written.
    /// Example: { Type = "System.Net.Http.HttpRequestException", Message = "Connection refused", StackTrace = "..." }
    /// </summary>
    [JsonPropertyName("exception")]
    public ExceptionData? ExceptionSnapshot { get; set; }

    #endregion Error

    #region Metadata & reporting

    /// <summary>
    /// A flexible metadata container for additional key-value data that doesn't fit other fields.
    /// Example: MetaData with entries like { "featureFlag": "dark-mode-v2", "abTestGroup": "B" }
    /// </summary>
    [JsonPropertyName("metaData")]
    public MetaData? MetaData { get; set; }

    /// <summary>
    /// Generic reporting key-value pair slot 1 for dashboard/BI grouping dimensions.
    /// Example: { Key = "Region", Value = "US-West" }
    /// </summary>
    [JsonPropertyName("pair1")]
    public ReportingPair? Pair1 { get; set; }

    /// <summary>
    /// Generic reporting key-value pair slot 2.
    /// Example: { Key = "Department", Value = "Finance" }
    /// </summary>
    [JsonPropertyName("pair2")]
    public ReportingPair? Pair2 { get; set; }

    /// <summary>
    /// Generic reporting key-value pair slot 3.
    /// Example: { Key = "Priority", Value = "High" }
    /// </summary>
    [JsonPropertyName("pair3")]
    public ReportingPair? Pair3 { get; set; }

    /// <summary>
    /// Generic reporting key-value pair slot 4.
    /// Example: { Key = "Channel", Value = "Mobile" }
    /// </summary>
    [JsonPropertyName("pair4")]
    public ReportingPair? Pair4 { get; set; }

    /// <summary>
    /// Generic reporting key-value pair slot 5.
    /// Example: { Key = "Campaign", Value = "Summer2025" }
    /// </summary>
    [JsonPropertyName("pair5")]
    public ReportingPair? Pair5 { get; set; }

    #endregion Metadata & reporting

    #region Caller identity

    /// <summary>
    /// The IP address of the client making the request.
    /// Example: "203.0.113.42" or "::1" (localhost IPv6)
    /// </summary>
    [JsonPropertyName("clientIp")]
    public string? ClientIp { get; set; }

    /// <summary>
    /// The User-Agent header from the client's HTTP request.
    /// Example: "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36"
    /// </summary>
    [JsonPropertyName("userAgent")]
    public string? UserAgent { get; set; }

    #endregion Caller identity

    #region Logging outcome

    /// <summary>
    /// Indicates whether the logging operation itself succeeded. Set by <see cref="MarkOk"/> or <see cref="MarkFail"/>.
    /// Example: true (log was written successfully)
    /// </summary>
    [JsonPropertyName("success")]
    public bool? Success { get; set; }

    /// <summary>
    /// A summary message describing the logging outcome.
    /// Example: "Log entry recorded at Info level." or "Logging operation failed."
    /// </summary>
    [JsonPropertyName("outcomeMessage")]
    public string? OutcomeMessage { get; set; }

    /// <summary>
    /// Detailed error information when the logging operation itself fails.
    /// Example: "Failed to write to Azure Log Analytics: 403 Forbidden"
    /// </summary>
    [JsonPropertyName("errorDetails")]
    public string? ErrorDetails { get; set; }

    #endregion Logging outcome

    // ── Factory helpers ───────────────────────────────────────────

    public LoggingRequest MarkOk(LoggingLevel level)
    {
        Success = true;
        OutcomeMessage = $"Log entry recorded at {level} level.";
        LoggingLevel ??= level;
        return this;
    }

    public LoggingRequest MarkFail(LoggingLevel level, string error)
    {
        Success = false;
        OutcomeMessage = "Logging operation failed.";
        ErrorDetails = error;
        LoggingLevel ??= level;
        return this;
    }
}