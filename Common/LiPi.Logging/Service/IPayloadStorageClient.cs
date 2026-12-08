using System.Threading.Tasks;

namespace LiPi.Logging;

/// <summary>
/// Abstraction for offloading large request/response payloads to external storage (S3, Blob, etc.).
/// </summary>
public interface IPayloadStorageClient
{
    /// <summary>
    /// Uploads the payload and returns a reference link (e.g. S3 key or URL).
    /// </summary>
    Task<string> UploadPayloadAsync(string payload, string trackingId);
}