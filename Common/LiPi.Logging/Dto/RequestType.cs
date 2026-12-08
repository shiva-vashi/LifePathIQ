using System.Text.Json.Serialization;

namespace LiPi.Logging;

/// <summary>
/// Type of upstream service or data store that the logged request targets.
/// Covers both AWS and Azure service equivalents plus cloud-agnostic targets.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum RequestType
{
    // ── Cloud-agnostic ──────────────────────────────────────────────

    /// <summary>RESTful HTTP service.</summary>
    RestService = 0,

    /// <summary>Relational database (SQL Server, PostgreSQL, etc.).</summary>
    Database = 1,

    /// <summary>SOAP/XML web service.</summary>
    SoapService = 5,

    /// <summary>MongoDB document store.</summary>
    MongoDb = 8,

    /// <summary>gRPC service.</summary>
    GrpcService = 20,

    /// <summary>GraphQL endpoint.</summary>
    GraphQl = 21,

    // ── AWS ─────────────────────────────────────────────────────────

    /// <summary>Amazon DynamoDB.</summary>
    DynamoDb = 2,

    /// <summary>Amazon Kinesis Data Stream.</summary>
    KinesisStream = 3,

    /// <summary>Amazon SNS event/notification.</summary>
    SnsEvent = 4,

    /// <summary>AWS Lambda invocation.</summary>
    Lambda = 6,

    /// <summary>Amazon S3 object store.</summary>
    S3 = 7,

    /// <summary>Amazon SQS message queue.</summary>
    SqsQueue = 9,

    // ── Azure ───────────────────────────────────────────────────────

    /// <summary>Azure Cosmos DB (NoSQL / multi-model).</summary>
    CosmosDb = 100,

    /// <summary>Azure Event Hub (streaming ingestion).</summary>
    EventHub = 101,

    /// <summary>Azure Service Bus (message broker — queues &amp; topics).</summary>
    ServiceBus = 102,

    /// <summary>Azure Event Grid (event routing).</summary>
    EventGrid = 103,

    /// <summary>Azure Functions invocation.</summary>
    AzureFunction = 104,

    /// <summary>Azure Blob Storage.</summary>
    BlobStorage = 105,

    /// <summary>Azure Queue Storage.</summary>
    AzureQueue = 106,

    /// <summary>Azure Cache for Redis.</summary>
    RedisCache = 107,

    /// <summary>Azure Key Vault (secrets / keys / certificates).</summary>
    KeyVault = 108,

    /// <summary>Azure SignalR Service (real-time messaging).</summary>
    SignalR = 109,

    /// <summary>Azure SQL Database.</summary>
    AzureSql = 110,

    /// <summary>Azure Notification Hub (push notifications).</summary>
    NotificationHub = 111
}