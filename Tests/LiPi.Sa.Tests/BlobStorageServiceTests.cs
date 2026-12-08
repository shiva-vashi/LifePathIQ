using Azure;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using LiPi.Logging;
using LiPi.Sa.BlobStorage;
using Moq;
using Shouldly;

namespace LiPi.Sa.Tests;

[Collection("BlobEnv")]
public sealed class BlobStorageServiceTests : IDisposable
{
    private const string EnvKey = "LIPI_APP_ENV";
    private readonly string? _originalEnv;

    public BlobStorageServiceTests()
    {
        _originalEnv = Environment.GetEnvironmentVariable(EnvKey);
    }

    public void Dispose() => Environment.SetEnvironmentVariable(EnvKey, _originalEnv);

    private static BlobStorageService CreateService(BlobServiceClient client)
    {
        var logging = new Mock<ILoggingService>();
        return new BlobStorageService(client, logging.Object);
    }

    // ---- Dev-mode (local file system) branches -------------------------------

    [Fact]
    public async Task Upload_Then_Get_And_Exists_Use_Local_File_In_Dev()
    {
        Environment.SetEnvironmentVariable(EnvKey, "dev");
        var service = CreateService(Mock.Of<BlobServiceClient>());
        var blobPath = $"dev-{Guid.NewGuid():N}.json";

        await service.UploadBlobAsync("container", blobPath, """{"k":1}""", "application/json");

        (await service.BlobExistsAsync("container", blobPath)).ShouldBeTrue();
        (await service.GetBlobContentAsync("container", blobPath)).ShouldBe("""{"k":1}""");

        File.Delete(Path.Combine(AppContext.BaseDirectory, blobPath));
    }

    [Fact]
    public async Task Exists_Returns_False_For_Missing_Local_File_In_Dev()
    {
        Environment.SetEnvironmentVariable(EnvKey, "dev");
        var service = CreateService(Mock.Of<BlobServiceClient>());

        (await service.BlobExistsAsync("container", $"missing-{Guid.NewGuid():N}.json")).ShouldBeFalse();
    }

    // ---- Azure SDK branches (non-dev) ----------------------------------------

    private static BlobServiceClient MockBlobService(Mock<BlobClient> blobClient)
    {
        var container = new Mock<BlobContainerClient>();
        container.Setup(c => c.GetBlobClient(It.IsAny<string>())).Returns(blobClient.Object);

        var service = new Mock<BlobServiceClient>();
        service.Setup(s => s.GetBlobContainerClient(It.IsAny<string>())).Returns(container.Object);
        return service.Object;
    }

    [Fact]
    public async Task GetBlobStreamAsync_Returns_Stream_From_Azure()
    {
        Environment.SetEnvironmentVariable(EnvKey, "prod");
        var blob = new Mock<BlobClient>();
        blob.Setup(b => b.DownloadToAsync(It.IsAny<Stream>())).ReturnsAsync(Mock.Of<Response>());
        var service = CreateService(MockBlobService(blob));

        var stream = await service.GetBlobStreamAsync("container", "path.json");

        stream.ShouldNotBeNull();
    }

    [Fact]
    public async Task DeleteBlobAsync_Returns_True_When_Deleted()
    {
        Environment.SetEnvironmentVariable(EnvKey, "prod");
        var blob = new Mock<BlobClient>();
        blob.Setup(b => b.DeleteIfExistsAsync(
                It.IsAny<DeleteSnapshotsOption>(), It.IsAny<BlobRequestConditions>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Response.FromValue(true, Mock.Of<Response>()));
        var service = CreateService(MockBlobService(blob));

        (await service.DeleteBlobAsync("container", "path.json")).ShouldBeTrue();
    }

    [Fact]
    public async Task BlobExistsAsync_Uses_Azure_When_Not_Dev()
    {
        Environment.SetEnvironmentVariable(EnvKey, "prod");
        var blob = new Mock<BlobClient>();
        blob.Setup(b => b.ExistsAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(Response.FromValue(true, Mock.Of<Response>()));
        var service = CreateService(MockBlobService(blob));

        (await service.BlobExistsAsync("container", "path.json")).ShouldBeTrue();
    }

    [Fact]
    public async Task UploadBlobAsync_Stream_Uploads_Via_Azure_When_Not_Dev()
    {
        Environment.SetEnvironmentVariable(EnvKey, "prod");
        var blob = new Mock<BlobClient>();
        var info = BlobsModelFactory.BlobContentInfo(default, default, default, default, default, default, default);
        blob.Setup(b => b.UploadAsync(It.IsAny<Stream>(), It.IsAny<BlobUploadOptions>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Response.FromValue(info, Mock.Of<Response>()));
        var service = CreateService(MockBlobService(blob));

        await service.UploadBlobAsync("container", "path.json", "{}", "application/json");

        blob.Verify(b => b.UploadAsync(It.IsAny<Stream>(), It.IsAny<BlobUploadOptions>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetBlobContentAsync_Returns_Empty_On_404()
    {
        Environment.SetEnvironmentVariable(EnvKey, "prod");
        var blob = new Mock<BlobClient>();
        blob.Setup(b => b.DownloadToAsync(It.IsAny<Stream>()))
            .ThrowsAsync(new RequestFailedException(404, "not found"));
        var service = CreateService(MockBlobService(blob));

        (await service.GetBlobContentAsync("container", "path.json")).ShouldBe(string.Empty);
    }

    [Fact]
    public async Task GetBlobContentAsync_Rethrows_On_Other_Failure()
    {
        Environment.SetEnvironmentVariable(EnvKey, "prod");
        var blob = new Mock<BlobClient>();
        blob.Setup(b => b.DownloadToAsync(It.IsAny<Stream>()))
            .ThrowsAsync(new RequestFailedException(500, "server error"));
        var service = CreateService(MockBlobService(blob));

        await Should.ThrowAsync<RequestFailedException>(() => service.GetBlobContentAsync("container", "path.json"));
    }
}
