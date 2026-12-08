using System.Text.Json;
using LiPi.Logging;
using Shouldly;

namespace LiPi.Logging.Tests;

public sealed class LoggingServiceTests
{
    private static LoggingService CreateSut(LoggingServiceOptions? options = null)
        => new(new LoggingContext { AppName = "LiPi", Environment = "Test" }, options ?? new LoggingServiceOptions());

    [Fact]
    public async Task LogDbSuccessAsync_Marks_Success()
    {
        var sut = CreateSut();
        var req = new DbLogRequest("SELECT 1", RequestType.Database, isSuccess: true)
        {
            TargetAddress = "db",
            StatusCode = 200
        };

        var result = await sut.LogDbSuccessAsync<LoggingServiceTests>("GetData", req);

        result.IsSuccess.ShouldBe(true);
        result.MethodName.ShouldBe("GetData");
        result.SourceContext.ShouldBe(typeof(LoggingServiceTests).FullName);
    }

    [Fact]
    public async Task LogDbFailureAsync_Sets_Error_Level_And_Exception()
    {
        var sut = CreateSut();
        var req = new DbLogRequest("SELECT 1", RequestType.CosmosDb, isSuccess: false)
        {
            TableName = "items",
            RegionEndpoint = "eastus"
        };

        var result = await sut.LogDbFailureAsync<LoggingServiceTests>("GetData", req, new InvalidOperationException("boom"));

        result.IsSuccess.ShouldBe(false);
        result.LoggingLevel.ShouldBe(LoggingLevel.Error);
        result.ExceptionSnapshot.ShouldNotBeNull();
        result.ExceptionSnapshot!.Message.ShouldBe("boom");
    }

    [Fact]
    public async Task LogRestSuccessAsync_Populates_Request_Fields()
    {
        var sut = CreateSut();
        var req = new RestCallLogRequest
        {
            RequestUrl = "https://api.test/data",
            HttpMethod = "GET",
            TargetAddress = "api.test",
            StatusCode = 200,
            ResponseContent = "{}"
        };

        var result = await sut.LogRestSuccessAsync<LoggingServiceTests>("CallApi", req);

        result.IncomingRoute.ShouldBe("https://api.test/data");
        result.RequestType.ShouldBe(RequestType.RestService);
        result.IsSuccess.ShouldBe(true);
    }

    [Fact]
    public async Task LogBrokerFailureAsync_Uses_Destination_When_No_TargetAddress()
    {
        var sut = CreateSut();
        var req = new MessageBrokerLogRequest(RequestType.ServiceBus, isSuccess: false)
        {
            Destination = "orders-queue",
            MessageBody = "{}",
            MessageId = "m1"
        };

        var result = await sut.LogBrokerFailureAsync<LoggingServiceTests>("Publish", req, new Exception("nope"));

        result.TargetAddress.ShouldBe("orders-queue");
        result.IsSuccess.ShouldBe(false);
    }

    [Fact]
    public async Task LogMethodSuccessAsync_Sets_200_Status()
    {
        var sut = CreateSut();
        var req = new ActivityLogRequest { Request = "in", Response = "out" };

        var result = await sut.LogMethodSuccessAsync<LoggingServiceTests>("DoWork", req);

        result.HttpStatusCode.ShouldBe(200);
        result.IsSuccess.ShouldBe(true);
    }

    [Fact]
    public async Task LogMethodFailureAsync_Sets_500_And_Error()
    {
        var sut = CreateSut();
        var req = new ActivityLogRequest { Request = "in" };

        var result = await sut.LogMethodFailureAsync<LoggingServiceTests>("DoWork", req, new Exception("fail"));

        result.HttpStatusCode.ShouldBe(500);
        result.LoggingLevel.ShouldBe(LoggingLevel.Error);
    }

    [Fact]
    public async Task LogMethodAsync_Invokes_Inflate_Callback()
    {
        var sut = CreateSut();
        var req = new ActivityLogRequest { Request = "in" };
        var invoked = false;

        await sut.LogMethodAsync<LoggingServiceTests>("DoWork", req, null, r =>
        {
            invoked = true;
            r.Message = "custom";
        });

        invoked.ShouldBeTrue();
    }

    [Fact]
    public void Constructor_Throws_When_Context_Null()
    {
        Should.Throw<ArgumentNullException>(() =>
            new LoggingService(null!, new LoggingServiceOptions()));
    }
}
