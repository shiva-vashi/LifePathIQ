using System.Text;
using Azure;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using LiPi.Config.Configs;
using LiPi.Logging;

namespace LiPi.Sa.BlobStorage;

/// <summary>
/// Generic Azure Blob Storage service for CRUD operations with structured logging.
/// </summary>
public sealed class BlobStorageService : IBlobStorageService
{
    private readonly BlobServiceClient _blobServiceClient;
    private readonly ILoggingService _loggingService;

    public BlobStorageService(BlobServiceClient blobServiceClient, ILoggingService loggingService)
    {
        _blobServiceClient = blobServiceClient;
        _loggingService = loggingService;
    }

    /// <inheritdoc />
    public async Task<string> GetBlobContentAsync(string containerName, string blobPath)
    {
        // In dev, serve from local file system (file copied to output alongside appsettings)
        if (string.Equals(Environment.GetEnvironmentVariable(AppConstants.AppEnvironment),
            AppConstants.DevelopmentEnvironment, StringComparison.OrdinalIgnoreCase))
        {
            var fileName = Path.GetFileName(blobPath);
            var localPath = Path.Combine(AppContext.BaseDirectory, fileName);
            if (File.Exists(localPath))
            {
                return await File.ReadAllTextAsync(localPath);
            }
        }

        var startTime = DateTime.UtcNow;
        var logRequest = new RestCallLogRequest
        {
            StartTime = startTime,
            Resource = "AzureBlobStorage",
            RequestUrl = $"{containerName}/{blobPath}",
            HttpMethod = "GET"
        };
        try
        {
            var blobClient = GetBlobClient(containerName, blobPath);

            using var stream = new MemoryStream();
            await blobClient.DownloadToAsync(stream);
            stream.Position = 0;

            using var reader = new StreamReader(stream);
            var content = await reader.ReadToEndAsync();

            logRequest.StatusCode = 200;

            await _loggingService.LogRestSuccessAsync<BlobStorageService>(nameof(GetBlobContentAsync), logRequest);

            return content;
        }
        catch (RequestFailedException ex) when (ex.Status == 404)
        {
            logRequest.StatusCode = 404;

            await _loggingService.LogRestFailureAsync<BlobStorageService>(nameof(GetBlobContentAsync), logRequest, ex);

            return string.Empty;
        }
        catch (Exception ex)
        {
            logRequest.StatusCode = 500;
            await _loggingService.LogRestFailureAsync<BlobStorageService>(nameof(GetBlobContentAsync), logRequest, ex);

            throw;
        }
    }

    /// <inheritdoc />
    public async Task<Stream> GetBlobStreamAsync(string containerName, string blobPath)
    {
        var startTime = DateTime.UtcNow;
        var logRequest = new RestCallLogRequest
        {
            StartTime = startTime,
            Resource = "AzureBlobStorage",
            RequestUrl = $"{containerName}/{blobPath}",
            HttpMethod = "GET"
        };
        try
        {
            var blobClient = GetBlobClient(containerName, blobPath);

            var memoryStream = new MemoryStream();
            await blobClient.DownloadToAsync(memoryStream);
            memoryStream.Position = 0;

            logRequest.StatusCode = 200;
            await _loggingService.LogRestSuccessAsync<BlobStorageService>(nameof(GetBlobStreamAsync), logRequest);

            return memoryStream;
        }
        catch (Exception ex)
        {
            logRequest.StatusCode = 500;
            await _loggingService.LogRestFailureAsync<BlobStorageService>(nameof(GetBlobStreamAsync), logRequest, ex);

            throw;
        }
    }

    /// <inheritdoc />
    public async Task UploadBlobAsync(string containerName, string blobPath, string content, string contentType = "application/octet-stream")
    {
        // In dev, write to local file system
        if (string.Equals(Environment.GetEnvironmentVariable(AppConstants.AppEnvironment),
            AppConstants.DevelopmentEnvironment, StringComparison.OrdinalIgnoreCase))
        {
            var fileName = Path.GetFileName(blobPath);
            var localPath = Path.Combine(AppContext.BaseDirectory, fileName);
            await File.WriteAllTextAsync(localPath, content);
            return;
        }

        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(content));
        await UploadBlobAsync(containerName, blobPath, stream, contentType);
    }

    /// <inheritdoc />
    public async Task UploadBlobAsync(string containerName, string blobPath, Stream stream, string contentType = "application/octet-stream")
    {
        var startTime = DateTime.UtcNow;
        var logRequest = new RestCallLogRequest
        {
            StartTime = startTime,
            Resource = "AzureBlobStorage",
            RequestUrl = $"{containerName}/{blobPath}",
            HttpMethod = "PUT"
        };
        try
        {
            var blobClient = GetBlobClient(containerName, blobPath);

            await blobClient.UploadAsync(stream, new BlobUploadOptions
            {
                HttpHeaders = new BlobHttpHeaders { ContentType = contentType }
            });

            logRequest.StatusCode = 201;
            await _loggingService.LogRestSuccessAsync<BlobStorageService>(nameof(UploadBlobAsync), logRequest);
        }
        catch (Exception ex)
        {
            logRequest.StatusCode = 500;
            await _loggingService.LogRestFailureAsync<BlobStorageService>(nameof(UploadBlobAsync), logRequest, ex);

            throw;
        }
    }

    /// <inheritdoc />
    public async Task<bool> DeleteBlobAsync(string containerName, string blobPath)
    {
        var startTime = DateTime.UtcNow;
        var logRequest = new RestCallLogRequest
        {
            StartTime = startTime,
            Resource = "AzureBlobStorage",
            RequestUrl = $"{containerName}/{blobPath}",
            HttpMethod = "DELETE"
        };
        try
        {
            var blobClient = GetBlobClient(containerName, blobPath);
            var response = await blobClient.DeleteIfExistsAsync();

            logRequest.StatusCode = response.Value ? 200 : 404;
            await _loggingService.LogRestSuccessAsync<BlobStorageService>(nameof(DeleteBlobAsync), logRequest);

            return response.Value;
        }
        catch (Exception ex)
        {
            logRequest.StatusCode = 500;
            await _loggingService.LogRestFailureAsync<BlobStorageService>(nameof(DeleteBlobAsync), logRequest, ex);

            throw;
        }
    }

    /// <inheritdoc />
    public async Task<bool> BlobExistsAsync(string containerName, string blobPath)
    {
        // In dev, check local file system
        if (string.Equals(Environment.GetEnvironmentVariable(AppConstants.AppEnvironment),
            AppConstants.DevelopmentEnvironment, StringComparison.OrdinalIgnoreCase))
        {
            var fileName = Path.GetFileName(blobPath);
            var localPath = Path.Combine(AppContext.BaseDirectory, fileName);
            return await Task.FromResult(File.Exists(localPath));
        }

        var startTime = DateTime.UtcNow;
        var logRequest = new RestCallLogRequest
        {
            StartTime = startTime,
            Resource = "AzureBlobStorage",
            RequestUrl = $"{containerName}/{blobPath}",
            HttpMethod = "HEAD"
        };
        try
        {
            var blobClient = GetBlobClient(containerName, blobPath);
            var response = await blobClient.ExistsAsync();

            logRequest.StatusCode = response.Value ? 200 : 404;
            await _loggingService.LogRestSuccessAsync<BlobStorageService>(nameof(BlobExistsAsync), logRequest);

            return response.Value;
        }
        catch (Exception ex)
        {
            logRequest.StatusCode = 500;
            await _loggingService.LogRestFailureAsync<BlobStorageService>(nameof(BlobExistsAsync), logRequest, ex);

            throw;
        }
    }

    private BlobClient GetBlobClient(string containerName, string blobPath)
    {
        var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
        return containerClient.GetBlobClient(blobPath);
    }
}
