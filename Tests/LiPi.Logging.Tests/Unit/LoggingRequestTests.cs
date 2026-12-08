
using Shouldly;

namespace LiPi.Logging.Tests.Unit;
public sealed class LoggingRequestTests
{
    private static LoggingRequest CreateRequest(string method = "Test") => new()
    {
        MethodName = method,
        TrackingId = "tid-001"
    };

    // ── MarkOk ──────────────────────────────────────────────────────

    [Fact]
    public void MarkOk_SetsSuccessToTrue()
    {
        var request = CreateRequest();

        request.MarkOk(LoggingLevel.Information);

        request.Success.ShouldBe(true);
    }

    [Fact]
    public void MarkOk_SetsOutcomeMessage()
    {
        var request = CreateRequest();

        request.MarkOk(LoggingLevel.Warning);

        request.OutcomeMessage.ShouldNotBeNull();
        request.OutcomeMessage.ShouldContain("Warning");
    }

    [Fact]
    public void MarkOk_SetsLoggingLevelWhenNull()
    {
        var request = CreateRequest();
        request.LoggingLevel = null;

        request.MarkOk(LoggingLevel.Debug);

        request.LoggingLevel.ShouldBe(LoggingLevel.Debug);
    }

    [Fact]
    public void MarkOk_DoesNotOverrideExistingLoggingLevel()
    {
        var request = CreateRequest();
        request.LoggingLevel = LoggingLevel.Error;

        request.MarkOk(LoggingLevel.Debug);

        request.LoggingLevel.ShouldBe(LoggingLevel.Error);
    }

    [Fact]
    public void MarkOk_ReturnsSameInstance()
    {
        var request = CreateRequest();

        var result = request.MarkOk(LoggingLevel.Information);

        result.ShouldBeSameAs(request);
    }

    // ── MarkFail ────────────────────────────────────────────────────

    [Fact]
    public void MarkFail_SetsSuccessToFalse()
    {
        var request = CreateRequest();

        request.MarkFail(LoggingLevel.Error, "oops");

        request.Success.ShouldBe(false);
    }

    [Fact]
    public void MarkFail_SetsErrorDetails()
    {
        var request = CreateRequest();

        request.MarkFail(LoggingLevel.Error, "something bad");

        request.ErrorDetails.ShouldBe("something bad");
    }

    [Fact]
    public void MarkFail_SetsOutcomeMessage()
    {
        var request = CreateRequest();

        request.MarkFail(LoggingLevel.Error, "err");

        request.OutcomeMessage.ShouldBe("Logging operation failed.");
    }

    [Fact]
    public void MarkFail_ReturnsSameInstance()
    {
        var request = CreateRequest();

        var result = request.MarkFail(LoggingLevel.Error, "err");

        result.ShouldBeSameAs(request);
    }

    // ── ResponseTimeInMilliseconds ──────────────────────────────────

    [Fact]
    public void ResponseTimeInMilliseconds_ReturnsAbsoluteDifference()
    {
        var request = new LoggingRequest
        {
            MethodName = "Test",
            EndTime = DateTime.UtcNow.AddSeconds(2)
        };

        request.ResponseTimeInMilliseconds.ShouldBeGreaterThan(0);
    }

    [Fact]
    public void ResponseTimeInMilliseconds_DefaultEndTime_ReturnsNonNegative()
    {
        var request = CreateRequest();

        request.ResponseTimeInMilliseconds.ShouldBeGreaterThanOrEqualTo(0);
    }

    // ── Default values ──────────────────────────────────────────────

    [Fact]
    public void StartTime_DefaultsToUtcNow()
    {
        var before = DateTime.UtcNow;
        var request = CreateRequest();
        var after = DateTime.UtcNow;

        request.StartTime.ShouldBeGreaterThanOrEqualTo(before);
        request.StartTime.ShouldBeLessThanOrEqualTo(after);
    }

    [Fact]
    public void NewRequest_NullablePropertiesAreNull()
    {
        var request = CreateRequest();

        request.SessionId.ShouldBeNull();
        request.IdentityId.ShouldBeNull();
        request.Exception.ShouldBeNull();
        request.ExceptionSnapshot.ShouldBeNull();
        request.Request.ShouldBeNull();
        request.Response.ShouldBeNull();
    }
}
