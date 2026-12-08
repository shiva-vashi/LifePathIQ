# Logging Service — Usage Guide

> **Last Updated:** 2026-12-06

`ILoggingService` (implemented by `LoggingService` in `LiPi.Logging`) builds `LoggingRequest`
instances from typed request DTOs and writes them through Serilog. Serilog sends them to Azure
Blob Storage when `LIPI_BLOB_STORAGE_URI` is set, and to `.artifacts/logs/` when `LIPI_APP_ENV` is `dev` or unset.

> Inject `ILoggingService` into your service, middleware or controller to use the methods below.
> `AddLiPiLogging` registers it as scoped, together with `ILoggingContext`.

Every method is generic in the calling type (`LogDbSuccessAsync<T>`) and takes the method name
(`nameof(...)`) as its first argument. Each returns the `LoggingRequest` that was written.

| Method | Request DTO |
|--------|-------------|
| `LogDbSuccessAsync<T>` / `LogDbFailureAsync<T>` | `DbLogRequest` |
| `LogRestSuccessAsync<T>` / `LogRestFailureAsync<T>` | `RestCallLogRequest` |
| `LogBrokerSuccessAsync<T>` / `LogBrokerFailureAsync<T>` | `MessageBrokerLogRequest` |
| `LogMethodSuccessAsync<T>` / `LogMethodFailureAsync<T>` / `LogMethodAsync<T>` | `ActivityLogRequest` |

The examples below show the shape of each call. Most examples use placeholder
services; in this repository, see `GitaCommentRepository` (database) and
`PortfolioAnalyserService` (REST) for real calls.

---

## Table of Contents

- [Database Logging](#database-logging)
- [REST / HTTP Logging](#rest--http-logging)
- [Message Broker Logging](#message-broker-logging)
- [Custom Method Logging](#custom-method-logging)
- [Using the Inflate Callback](#using-the-inflate-callback)

---

## Database Logging

Log database operations (SQL, DynamoDB, CosmosDB, S3, MongoDB, etc.).

### Success

```csharp
var dbLogRequest = new DbLogRequest("SELECT * FROM Users WHERE Id = @id", RequestType.Database, isSuccess: true)
{
    TargetAddress = "my-sql-server.database.windows.net",
    StatusCode = 200,
    TableName = "Users"
};

await _loggingService.LogDbSuccessAsync<UserRepository>(nameof(GetUserByIdAsync), dbLogRequest);
```

### Failure

```csharp
try
{
    // ... db call
}
catch (Exception ex)
{
    var dbLogRequest = new DbLogRequest("SELECT * FROM Users WHERE Id = @id", RequestType.Database, isSuccess: false)
    {
        TargetAddress = "my-sql-server.database.windows.net",
        StatusCode = 500
    };

    await _loggingService.LogDbFailureAsync<UserRepository>(nameof(GetUserByIdAsync), dbLogRequest, ex);
}
```

### DynamoDB / CosmosDB / MongoDB

```csharp
var dbLogRequest = new DbLogRequest("{ 'pk': 'USER#123' }", RequestType.DynamoDb, isSuccess: true)
{
    TableName = "UsersTable",
    RegionEndpoint = "us-east-1",
    TargetAddress = "dynamodb.us-east-1.amazonaws.com",
    StatusCode = 200
};

await _loggingService.LogDbSuccessAsync<UserRepository>(nameof(GetItemAsync), dbLogRequest);
```

### Blob Storage

```csharp
var dbLogRequest = new DbLogRequest("GetObject profile-pic.png", RequestType.BlobStorage, isSuccess: true)
{
    BucketName = "user-avatars",
    RegionEndpoint = "us-west-2",
    StatusCode = 200
};

await _loggingService.LogDbSuccessAsync<StorageService>(nameof(DownloadFileAsync), dbLogRequest);
```

---

## REST / HTTP Logging

Log outbound REST API calls to downstream services.

### Success

```csharp
var restLogRequest = new RestCallLogRequest
{
    HttpMethod = "POST",
    RequestUrl = "https://api.payment-gateway.com/v1/charges",
    Resource = "/v1/charges",
    RequestBody = "{ \"amount\": 1999, \"currency\": \"usd\" }",
    RequestHeaders = new Dictionary<string, string> { ["Authorization"] = "Bearer ***" },
    ResponseContent = "{ \"id\": \"ch_abc123\", \"status\": \"succeeded\" }",
    StatusCode = 200,
    TargetAddress = "api.payment-gateway.com"
};

await _loggingService.LogRestSuccessAsync<PaymentService>(nameof(ChargeAsync), restLogRequest);
```

### Failure

```csharp
try
{
    // ... HTTP call
}
catch (Exception ex)
{
    var restLogRequest = new RestCallLogRequest
    {
        HttpMethod = "POST",
        RequestUrl = "https://api.payment-gateway.com/v1/charges",
        Resource = "/v1/charges",
        RequestBody = "{ \"amount\": 1999 }",
        ResponseContent = "{ \"error\": \"card_declined\" }",
        StatusCode = 402,
        TargetAddress = "api.payment-gateway.com"
    };

    await _loggingService.LogRestFailureAsync<PaymentService>(nameof(ChargeAsync), restLogRequest, ex);
}
```

---

## Message Broker Logging

Log message broker operations (Service Bus, SQS, SNS, Kinesis, Event Hub, etc.).

### Success — Azure Service Bus

```csharp
var brokerLogRequest = new MessageBrokerLogRequest(RequestType.ServiceBus, isSuccess: true)
{
    Destination = "orders-topic",
    MessageBody = "{ \"orderId\": 9876, \"action\": \"process\" }",
    ResponseContent = "{ \"sequenceNumber\": 42 }",
    TargetAddress = "sb://my-namespace.servicebus.windows.net",
    MessageId = "msg-abc-123",
    StatusCode = 200
};

await _loggingService.LogBrokerSuccessAsync<OrderPublisher>(nameof(PublishOrderAsync), brokerLogRequest);
```

### Failure — AWS SQS

```csharp
try
{
    // ... send message
}
catch (Exception ex)
{
    var brokerLogRequest = new MessageBrokerLogRequest(RequestType.SqsQueue, isSuccess: false)
    {
        Destination = "payment-processing-queue",
        MessageBody = "{ \"paymentId\": \"pay_xyz\" }",
        RegionEndpoint = "us-east-1",
        StatusCode = 500
    };

    await _loggingService.LogBrokerFailureAsync<PaymentPublisher>(nameof(EnqueuePaymentAsync), brokerLogRequest, ex);
}
```

### AWS Kinesis

```csharp
var brokerLogRequest = new MessageBrokerLogRequest(RequestType.KinesisStream, isSuccess: true)
{
    Destination = "clickstream-events",
    MessageBody = "{ \"userId\": 42, \"event\": \"page_view\" }",
    ResponseContent = "{ \"shardId\": \"shard-0\", \"sequenceNumber\": \"123456\" }",
    RegionEndpoint = "us-west-2",
    StatusCode = 200
};

await _loggingService.LogBrokerSuccessAsync<EventPublisher>(nameof(PutRecordAsync), brokerLogRequest);
```

---

## Custom Method Logging

Log any method-level activity that doesn't fit the DB, REST, or broker categories.

### Success

```csharp
var activityLogRequest = new ActivityLogRequest
{
    Request = "{ \"userId\": 42 }",
    Response = "{ \"status\": \"activated\" }",
    Pair1 = new ReportingPair { Key = "Feature", Value = "UserActivation" }
};

await _loggingService.LogMethodSuccessAsync<AccountService>(nameof(ActivateUserAsync), activityLogRequest);
```

### Failure

```csharp
try
{
    // ... business logic
}
catch (Exception ex)
{
    var activityLogRequest = new ActivityLogRequest
    {
        Request = "{ \"userId\": 42 }",
        Response = "{ \"error\": \"validation failed\" }",
        AppName = "LiPi.Web",
        MetaData = new MetaData { Originator = "batch-job" },
        Pair1 = new ReportingPair { Key = "Feature", Value = "UserActivation" },
        Pair2 = new ReportingPair { Key = "Region", Value = "US-West" }
    };

    await _loggingService.LogMethodFailureAsync<AccountService>(nameof(ActivateUserAsync), activityLogRequest, ex);
}
```

### With Multiple Reporting Pairs

```csharp
var activityLogRequest = new ActivityLogRequest
{
    Request = "{ \"campaignId\": \"camp_001\" }",
    Response = "{ \"sent\": 1500, \"failed\": 3 }",
    RequestType = RequestType.RestService,
    Pair1 = new ReportingPair { Key = "Campaign", Value = "Summer2025" },
    Pair2 = new ReportingPair { Key = "Channel", Value = "Email" },
    Pair3 = new ReportingPair { Key = "Priority", Value = "High" }
};

await _loggingService.LogMethodSuccessAsync<CampaignService>(nameof(SendCampaignAsync), activityLogRequest);
```

---

## Using the Inflate Callback

The `inflateCallback` parameter on `LogMethodAsync` lets callers set additional
`LoggingRequest` properties that are not covered by `ActivityLogRequest`,
without changing the method signature.

```csharp
var activityLogRequest = new ActivityLogRequest
{
    Request = "{ \"orderId\": 9876 }",
    Response = "{ \"status\": \"confirmed\" }"
};

await _loggingService.LogMethodAsync<OrderService>(
    nameof(ProcessOrder),
    activityLogRequest,
    exception: null,
    inflateCallback: logReq =>
    {
        logReq.JourneyType = "Checkout";
        logReq.JourneySubType = "PaymentConfirmation";
        logReq.TargetAddress = "https://payment-gateway.example.com";
        logReq.OperationName = "ProcessOrder";
        logReq.SourceType = TargetType.Api;
    });
```

### Inflate Callback with Error

```csharp
try
{
    // ... process order
}
catch (Exception ex)
{
    var activityLogRequest = new ActivityLogRequest
    {
        Request = "{ \"orderId\": 9876 }",
        Response = "{ \"error\": \"insufficient inventory\" }"
    };

    await _loggingService.LogMethodAsync<OrderService>(
        nameof(ProcessOrder),
        activityLogRequest,
        exception: ex,
        inflateCallback: logReq =>
        {
            logReq.JourneyType = "Checkout";
            logReq.ErrorCode = "ERR_INVENTORY";
        });
}
```
