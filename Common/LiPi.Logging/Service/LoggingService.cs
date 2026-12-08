using System;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace LiPi.Logging;

/// <summary>
/// High-level logging helper that builds <see cref="LoggingRequest"/> instances
/// from specialised DTOs and delegates to the base <see cref="BaseLoggingService"/> pipeline.
/// Follows the convenience-method pattern from Mmcr.Logger's LoggingHelper.
/// </summary>
public sealed class LoggingService : BaseLoggingService, ILoggingService
{
    private readonly ILoggingContext _loggingContext;

    public LoggingService(
        ILoggingContext loggingContext,
        LoggingServiceOptions options,
        IPayloadStorageClient? payloadStorageClient = null,
        ILogger<BaseLoggingService>? logger = null)
        : base(options, payloadStorageClient, logger)
    {
        _loggingContext = loggingContext ?? throw new ArgumentNullException(nameof(loggingContext));
    }

    #region Private helpers

    private static LoggingLevel ResolveLevel(BaseLogRequest request, Exception? exception)
        => request.Level ?? (exception is null ? LoggingLevel.Information : LoggingLevel.Error);

    private static void ApplyTiming(LoggingRequest logReq, BaseLogRequest source)
    {
        logReq.StartTime = source.StartTime;
        logReq.EndTime = source.EndTime ?? DateTime.UtcNow;
    }

    #endregion Private helpers

    #region Database

    // ── Database ─────────────────────────────────────────────────

    public Task<LoggingRequest> LogDbSuccessAsync<T>(string methodName, DbLogRequest dbLogRequest)
        => LogDbFailureAsync<T>(methodName, dbLogRequest, null!);

    public Task<LoggingRequest> LogDbFailureAsync<T>(string methodName, DbLogRequest dbLogRequest, Exception exception)
    {
        var logReq = _loggingContext.CreateRequest(methodName);
        ApplyTiming(logReq, dbLogRequest);
        logReq.RequestType = dbLogRequest.RequestType;
        logReq.TargetAddress = dbLogRequest.TargetAddress;
        logReq.HttpStatusCode = dbLogRequest.StatusCode;
        logReq.Request = CreateDbLogRequestString(dbLogRequest);
        logReq.Response = dbLogRequest.IsSuccess == true ? "db call success" : "db call failure";
        logReq.IsSuccess = dbLogRequest.IsSuccess ?? (exception is null);
        logReq.Exception = exception;
        logReq.RetryCount = dbLogRequest.AttemptCount;

        return LogAsync<T>(logReq, ResolveLevel(dbLogRequest, exception));
    }

    private static string CreateDbLogRequestString(DbLogRequest dbLogRequest)
    {
        return dbLogRequest.RequestType switch
        {
            RequestType.Database => JsonSerializer.Serialize(new { dbLogRequest.Query }),
            RequestType.DynamoDb or RequestType.MongoDb or RequestType.CosmosDb => JsonSerializer.Serialize(new
            {
                dbLogRequest.TableName,
                dbLogRequest.Query,
                dbLogRequest.RegionEndpoint
            }),
            RequestType.S3 => JsonSerializer.Serialize(new
            {
                dbLogRequest.BucketName,
                dbLogRequest.Query,
                dbLogRequest.RegionEndpoint
            }),
            _ => JsonSerializer.Serialize(new { dbLogRequest.Query })
        };
    }

    #endregion Database

    #region HTTP calls

    // ── REST / HTTP calls ────────────────────────────────────────

    public Task<LoggingRequest> LogRestSuccessAsync<T>(string methodName, RestCallLogRequest restLogRequest)
        => LogRestFailureAsync<T>(methodName, restLogRequest, null!);

    public Task<LoggingRequest> LogRestFailureAsync<T>(string methodName, RestCallLogRequest restLogRequest, Exception exception)
    {
        var logReq = _loggingContext.CreateRequest(methodName);
        ApplyTiming(logReq, restLogRequest);
        logReq.RequestType = RequestType.RestService;
        logReq.IncomingRoute = restLogRequest.RequestUrl;
        logReq.Response = restLogRequest.ResponseContent;
        logReq.HttpStatusCode = restLogRequest.StatusCode;
        logReq.TargetAddress = restLogRequest.TargetAddress;
        logReq.IsSuccess = restLogRequest.IsSuccess ?? (exception is null);
        logReq.Exception = exception;
        logReq.RetryCount = restLogRequest.AttemptCount;
        logReq.Request = JsonSerializer.Serialize(new
        {
            restLogRequest.HttpMethod,
            restLogRequest.RequestBody,
            restLogRequest.RequestHeaders,
            restLogRequest.RequestParameters,
            restLogRequest.Resource
        });

        return LogAsync<T>(logReq, ResolveLevel(restLogRequest, exception));
    }

    #endregion HTTP calls

    #region Message broker

    // ── Message broker ───────────────────────────────────────────

    public Task<LoggingRequest> LogBrokerSuccessAsync<T>(string methodName, MessageBrokerLogRequest brokerLogRequest)
        => LogBrokerFailureAsync<T>(methodName, brokerLogRequest, null!);

    public Task<LoggingRequest> LogBrokerFailureAsync<T>(string methodName, MessageBrokerLogRequest brokerLogRequest, Exception exception)
    {
        var logReq = _loggingContext.CreateRequest(methodName);
        ApplyTiming(logReq, brokerLogRequest);
        logReq.RequestType = brokerLogRequest.RequestType;
        logReq.TargetAddress = brokerLogRequest.TargetAddress ?? brokerLogRequest.Destination;
        logReq.HttpStatusCode = brokerLogRequest.StatusCode;
        logReq.Request = JsonSerializer.Serialize(new
        {
            brokerLogRequest.Destination,
            brokerLogRequest.MessageBody,
            brokerLogRequest.RegionEndpoint,
            brokerLogRequest.MessageId
        });
        logReq.Response = brokerLogRequest.ResponseContent
            ?? (brokerLogRequest.IsSuccess == true ? "broker call success" : "broker call failure");
        logReq.IsSuccess = brokerLogRequest.IsSuccess ?? (exception is null);
        logReq.Exception = exception;
        logReq.RetryCount = brokerLogRequest.AttemptCount;

        return LogAsync<T>(logReq, ResolveLevel(brokerLogRequest, exception));
    }

    #endregion Message broker

    #region Custom method logging

    // ── Custom method logging ────────────────────────────────────

    public Task<LoggingRequest> LogMethodSuccessAsync<T>(string methodName, ActivityLogRequest activityLogRequest)
        => LogMethodAsync<T>(methodName, activityLogRequest, null);

    public Task<LoggingRequest> LogMethodFailureAsync<T>(string methodName, ActivityLogRequest activityLogRequest, Exception exception)
        => LogMethodAsync<T>(methodName, activityLogRequest, exception);

    public Task<LoggingRequest> LogMethodAsync<T>(string methodName, ActivityLogRequest activityLogRequest, Exception? exception, Action<LoggingRequest>? inflateCallback = null)
    {
        var logReq = _loggingContext.CreateRequest(methodName);
        ApplyTiming(logReq, activityLogRequest);
        logReq.Request = activityLogRequest.Request;
        logReq.Response = activityLogRequest.Response;
        logReq.RequestType = activityLogRequest.RequestType;
        logReq.HttpStatusCode = activityLogRequest.StatusCode != 0
            ? activityLogRequest.StatusCode
            : (exception is null ? 200 : 500);
        logReq.IsSuccess = activityLogRequest.IsSuccess ?? (exception is null);
        logReq.Exception = exception;
        logReq.RetryCount = activityLogRequest.AttemptCount;
        logReq.AppName = activityLogRequest.AppName;
        logReq.MetaData = activityLogRequest.MetaData;
        logReq.Pair1 = activityLogRequest.Pair1;
        logReq.Pair2 = activityLogRequest.Pair2;
        logReq.Pair3 = activityLogRequest.Pair3;
        logReq.Pair4 = activityLogRequest.Pair4;
        logReq.Pair5 = activityLogRequest.Pair5;

        // See docs/LoggingServiceV2-Usage.md at solution root for usage examples.
        inflateCallback?.Invoke(logReq);

        return LogAsync<T>(logReq, ResolveLevel(activityLogRequest, exception));
    }

    #endregion Custom method logging
}