namespace LiPi.Sa.BlobStorage;

/// <summary>
/// Generic abstraction for Azure Blob Storage CRUD operations.
/// </summary>
public interface IBlobStorageService
{
    /// <summary>
    /// Downloads a blob as a string.
    /// </summary>
    Task<string> GetBlobContentAsync(string containerName, string blobPath);

    /// <summary>
    /// Downloads a blob as a stream.
    /// </summary>
    Task<Stream> GetBlobStreamAsync(string containerName, string blobPath);

    /// <summary>
    /// Uploads content to a blob (creates or overwrites).
    /// </summary>
    Task UploadBlobAsync(string containerName, string blobPath, string content, string contentType = "application/octet-stream");

    /// <summary>
    /// Uploads a stream to a blob (creates or overwrites).
    /// </summary>
    Task UploadBlobAsync(string containerName, string blobPath, Stream stream, string contentType = "application/octet-stream");

    /// <summary>
    /// Deletes a blob if it exists.
    /// </summary>
    Task<bool> DeleteBlobAsync(string containerName, string blobPath);

    /// <summary>
    /// Checks whether a blob exists.
    /// </summary>
    Task<bool> BlobExistsAsync(string containerName, string blobPath);
}
