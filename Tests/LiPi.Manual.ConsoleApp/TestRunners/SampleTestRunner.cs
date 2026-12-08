using LiPi.Sa.BlobStorage;

namespace LiPi.Manual.ConsoleApp.TestRunners
{
    public sealed class SampleTestRunner
    {
        #region Fields

        private readonly IBlobStorageService _blobStorageService;

        #endregion Fields

        #region Constructors

        public SampleTestRunner(IBlobStorageService blobStorageService)
        {
            this._blobStorageService = blobStorageService;
        }

        #endregion Constructors

        #region Public Methods

        public async Task TestUploadBlob()
        {
            var containerName = "lipi-samples";
            var blobPath = "sample.json";
            var payload = "{}";

            await this._blobStorageService.UploadBlobAsync(containerName, blobPath, payload, "application/json");

            Console.WriteLine($"Blob uploaded: {containerName}/{blobPath}");
        }

        #endregion Public Methods
    }
}
