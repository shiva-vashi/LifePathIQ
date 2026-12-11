
using Moq;
using Shouldly;

namespace LiPi.Logging.Tests.Integration;
/// <summary>
/// Integration tests that exercise the full LoggingService pipeline
/// (enrich → strip → offload → serialize → write) end-to-end.
/// </summary>
public sealed class LoggingServiceIntegrationTests
{
    [Fact]
    public async Task FullPipeline_InfoWithPayloads_EnrichesAndSerializesSuccessfully()
    {
        var sut = new BaseLoggingService(new LoggingServiceOptions());
        var request = new LoggingRequest
        {
            MethodName = "IntegrationTest",
            TrackingId = "integ-001",
            Request = """{"key":"value"}""",
            Response = """{"result":"ok"}""",
            HttpStatusCode = 200
        };

        var result = await sut.LogAsync<LoggingServiceIntegrationTests>(request, LoggingLevel.Information);

        result.Success.ShouldBe(true);
        result.LoggingLevel.ShouldBe(LoggingLevel.Information);
        request.RequestSizeBytes.ShouldNotBeNull();
        request.ResponseSizeBytes.ShouldNotBeNull();
        request.EndTime.ShouldBeGreaterThan(default);
    }

    [Fact]
    public async Task FullPipeline_ErrorWithException_CapturesSnapshotAndMarksOk()
    {
        var sut = new BaseLoggingService(new LoggingServiceOptions());
        Exception captured;
        try { throw new InvalidOperationException("integration error"); }
        catch (InvalidOperationException ex) { captured = ex; }

        var request = new LoggingRequest
        {
            MethodName = "ErrorIntegration",
            TrackingId = "integ-err",
            Exception = captured
        };

        var result = await sut.LogAsync<LoggingServiceIntegrationTests>(request, LoggingLevel.Error);

        result.Success.ShouldBe(true);
        request.ExceptionSnapshot.ShouldNotBeNull();
        request.ExceptionSnapshot!.StackTrace.ShouldNotBeNullOrWhiteSpace();
        request.ExceptionSnapshot.ExceptionType.ShouldBe(typeof(InvalidOperationException).FullName);
    }

    [Fact]
    public async Task FullPipeline_WithStorageClient_OffloadsAndReplacesPayload()
    {
        var mockStorage = new Mock<IPayloadStorageClient>();
        mockStorage
            .Setup(s => s.UploadPayloadAsync(It.IsAny<string>(), It.IsAny<string>()))
            .ReturnsAsync("blob://container/payload.json");

        var options = new LoggingServiceOptions { SkipExternalPayloadStorage = false };
        var sut = new BaseLoggingService(options, mockStorage.Object);

        var request = new LoggingRequest
        {
            MethodName = "OffloadIntegration",
            TrackingId = "integ-offload",
            Request = "large request body",
            Response = "large response body"
        };

        var result = await sut.LogAsync<LoggingServiceIntegrationTests>(request, LoggingLevel.Information);

        result.Success.ShouldBe(true);
        request.Request.ShouldBe("blob://container/payload.json");
        request.Response.ShouldBe("blob://container/payload.json");
    }

    [Fact]
    public async Task FullPipeline_WarningStripsThenErrorKeeps_PayloadBehavesCorrectly()
    {
        var options = new LoggingServiceOptions
        {
            StripPayloadsAtWarning = true,
            PayloadStripLevel = LoggingLevel.Error
        };
        var sut = new BaseLoggingService(options);

        // Warning strips payloads
        var warnReq = new LoggingRequest
        {
            MethodName = "WarnStrip",
            TrackingId = "w-1",
            Request = "req",
            Response = "resp"
        };
        await sut.LogAsync<LoggingServiceIntegrationTests>(warnReq, LoggingLevel.Warning);
        warnReq.Request.ShouldBeNull();
        warnReq.Response.ShouldBeNull();

        // Error with 500 keeps payloads
        var errReq = new LoggingRequest
        {
            MethodName = "ErrKeep",
            TrackingId = "e-1",
            Request = "req",
            Response = "resp",
            HttpStatusCode = 500
        };
        await sut.LogAsync<LoggingServiceIntegrationTests>(errReq, LoggingLevel.Error);
        errReq.Request.ShouldBe("req");
        errReq.Response.ShouldBe("resp");
    }
}
