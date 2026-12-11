using System.Text.Json;
using LiPi.Logging;
using Shouldly;

namespace LiPi.Logging.Tests;

public sealed class LoggingDtoTests
{
    [Fact]
    public void LoggingContext_CreateRequest_Copies_Fields_And_Defaults_TrackingId()
    {
        var context = new LoggingContext
        {
            AppName = "LiPi",
            Environment = "Test",
            SessionId = "s1",
            CloudProvider = CloudProvider.Azure,
            RequestType = RequestType.RestService
        };

        var request = context.CreateRequest("MyMethod");

        request.MethodName.ShouldBe("MyMethod");
        request.AppName.ShouldBe("LiPi");
        request.SessionId.ShouldBe("s1");
        request.TrackingId.ShouldNotBeNullOrWhiteSpace();
    }

    [Fact]
    public void LoggingRequest_MarkOk_And_MarkFail_Set_Outcome()
    {
        var request = new LoggingContext().CreateRequest("m");

        request.MarkOk(LoggingLevel.Information).Success.ShouldBe(true);

        var failed = request.MarkFail(LoggingLevel.Error, "bad");
        failed.Success.ShouldBe(false);
        failed.ErrorDetails.ShouldBe("bad");
    }

    [Fact]
    public void ExceptionData_FromException_Includes_Or_Strips_Stack()
    {
        Exception ex;
        try { throw new InvalidOperationException("boom"); }
        catch (InvalidOperationException caught) { ex = caught; }

        var withStack = ExceptionData.FromException(ex, includeStackTrace: true);
        withStack.Message.ShouldBe("boom");
        withStack.ExceptionType.ShouldBe(typeof(InvalidOperationException).FullName);
        withStack.StackTrace.ShouldNotBeNull();

        var noStack = ExceptionData.FromException(ex, includeStackTrace: false);
        noStack.StackTrace.ShouldBeNull();
    }

    [Fact]
    public void LoggingResponse_Ok_And_Fail_Factories()
    {
        var request = new LoggingContext().CreateRequest("m");

        var ok = LoggingResponse.Ok(request, LoggingLevel.Information);
        ok.Success.ShouldBeTrue();

        var fail = LoggingResponse.Fail(request, LoggingLevel.Error, "err");
        fail.Success.ShouldBeFalse();
        fail.ErrorMessage.ShouldBe("err");
    }

    [Fact]
    public void DateTimeExtensions_ToUtcRoundTrip_Formats_And_Handles_Null()
    {
        var dt = new DateTime(2026, 5, 17, 10, 20, 46, DateTimeKind.Utc);

        dt.ToUtcRoundTrip().ShouldContain("2026-05-17T10:20:46");
        DateTime? missing = null;
        DateTime? present = dt;
        missing.ToUtcRoundTrip().ShouldBeNull();
        present.ToUtcRoundTrip().ShouldNotBeNull();
    }

    [Fact]
    public void UtcRoundTripDateTimeConverter_Round_Trips()
    {
        var options = new JsonSerializerOptions { Converters = { new UtcRoundTripDateTimeConverter() } };
        var original = new DateTime(2026, 5, 17, 10, 20, 46, DateTimeKind.Utc);

        var json = JsonSerializer.Serialize(original, options);
        var back = JsonSerializer.Deserialize<DateTime>(json, options);

        back.ToUniversalTime().ShouldBe(original);
    }
}
