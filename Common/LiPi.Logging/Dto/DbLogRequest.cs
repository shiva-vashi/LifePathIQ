using System.Text.Json.Serialization;

namespace LiPi.Logging;

/// <summary>
/// Specialized log request for database operations (SQL, NoSQL, blob storage, etc.).
/// Captures query details, target information, and operation outcome for structured logging.
/// </summary>
public sealed class DbLogRequest : BaseLogRequest
{
    /// <summary>
    /// Initializes a new instance of <see cref="DbLogRequest"/> with the required operation details.
    /// </summary>
    /// <param name="query">The database query or command that was executed.</param>
    /// <param name="requestType">The type of database request (e.g., Read, Write, Delete).</param>
    /// <param name="isSuccess">Whether the database operation completed successfully.</param>
    public DbLogRequest(string query, RequestType requestType, bool isSuccess)
    {
        Query = query;
        RequestType = requestType;
        IsSuccess = isSuccess;
    }

    /// <summary>
    /// The database query or command that was executed (e.g., SQL statement, filter expression).
    /// </summary>
    [JsonPropertyName("query")]
    public string Query { get; set; }

    /// <summary>
    /// The name of the database table or collection targeted by the operation.
    /// </summary>
    [JsonPropertyName("tableName")]
    public string? TableName { get; set; }

    /// <summary>
    /// The name of the storage bucket or container (e.g., Azure Blob container, S3 bucket).
    /// </summary>
    [JsonPropertyName("bucketName")]
    public string? BucketName { get; set; }

    /// <summary>
    /// The cloud region endpoint where the database is hosted (e.g., "eastus", "us-east-1").
    /// </summary>
    [JsonPropertyName("regionEndpoint")]
    public string? RegionEndpoint { get; set; }

    /// <summary>
    /// Optional parameters passed with the query (e.g., stored procedure parameters, filter values).
    /// </summary>
    [JsonPropertyName("queryParams")]
    public object? QueryParams { get; set; }
}