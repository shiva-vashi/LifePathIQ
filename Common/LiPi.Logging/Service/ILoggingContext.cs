namespace LiPi.Logging;

/// <summary>
/// Scoped per-request logging context seeded by middleware.
/// Downstream services call <see cref="CreateRequest"/> to get a new
/// <see cref="LoggingRequest"/> pre-filled with request-level fields
/// (trackingId, sessionId, clientIp, userAgent, route, httpMethod, environment, etc.).
/// </summary>
public interface ILoggingContext
{
    string? TrackingId { get; set; }
    string? OperationId { get; set; }
    string? SessionId { get; set; }
    string? ClientIp { get; set; }
    string? UserAgent { get; set; }
    string? IncomingRoute { get; set; }
    string? HttpMethod { get; set; }
    string? Environment { get; set; }
    string? AppName { get; set; }
    string? ParentSpanId { get; set; }
    string? IdentityId { get; set; }
    string? TenantId { get; set; }
    string? SourceAddress { get; set; }
    long? RequestSizeBytes { get; set; }
    string? SecondaryIdentityId { get; set; }
    string? OperationName { get; set; }
    string? ServiceVersion { get; set; }
    string? SourceContext { get; set; }
    CloudProvider? CloudProvider { get; set; }
    RequestType? RequestType { get; set; }
    string? QueryString { get; set; }
    string? Referer { get; set; }
    string? ContentType { get; set; }
    string? Scheme { get; set; }
    string? Host { get; set; }

    /// <summary>
    /// Creates a new <see cref="LoggingRequest"/> pre-filled from this context.
    /// Caller only needs to set <c>MethodName</c> and any operation-specific fields.
    /// </summary>
    LoggingRequest CreateRequest(string methodName);
}