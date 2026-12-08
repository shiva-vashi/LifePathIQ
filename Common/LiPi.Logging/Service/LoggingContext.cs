namespace LiPi.Logging;

/// <summary>
/// Default scoped implementation of <see cref="ILoggingContext"/>.
/// Seeded once per request by <c>LoggingMiddleware</c>;
/// consumed by any service that needs a pre-filled in logging middleware <see cref="LoggingRequest"/>.
/// </summary>
public sealed class LoggingContext : ILoggingContext
{
    public string? TrackingId { get; set; }
    public string? OperationId { get; set; }
    public string? SessionId { get; set; }
    public string? ClientIp { get; set; }
    public string? UserAgent { get; set; }
    public string? IncomingRoute { get; set; }
    public string? HttpMethod { get; set; }
    public string? Environment { get; set; }
    public string? AppName { get; set; }
    public string? ParentSpanId { get; set; }
    public string? IdentityId { get; set; }
    public string? TenantId { get; set; }
    public string? SourceAddress { get; set; }
    public long? RequestSizeBytes { get; set; }
    public string? SecondaryIdentityId { get; set; }
    public string? OperationName { get; set; }
    public string? ServiceVersion { get; set; }
    public string? SourceContext { get; set; }
    public CloudProvider? CloudProvider { get; set; }
    public RequestType? RequestType { get; set; }
    public string? QueryString { get; set; }
    public string? Referer { get; set; }
    public string? ContentType { get; set; }
    public string? Scheme { get; set; }
    public string? Host { get; set; }

    /// <inheritdoc />
    public LoggingRequest CreateRequest(string methodName) => new()
    {
        MethodName = methodName,
        TrackingId = TrackingId ?? Guid.NewGuid().ToString(),
        OperationId = OperationId,
        SessionId = SessionId,
        ClientIp = ClientIp,
        UserAgent = UserAgent,
        IncomingRoute = IncomingRoute,
        HttpMethod = HttpMethod,
        Environment = Environment,
        AppName = AppName,
        ParentSpanId = ParentSpanId,
        IdentityId = IdentityId,
        TenantId = TenantId,
        SourceAddress = SourceAddress,
        RequestSizeBytes = RequestSizeBytes,
        SecondaryIdentityId = SecondaryIdentityId,
        OperationName = OperationName,
        ServiceVersion = ServiceVersion,
        SourceContext = SourceContext,
        CloudProvider = CloudProvider,
        RequestType = RequestType
    };
}