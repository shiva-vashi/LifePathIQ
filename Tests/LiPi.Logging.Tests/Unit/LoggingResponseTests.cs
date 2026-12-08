
using Shouldly;

namespace LiPi.Logging.Tests.Unit;
public sealed class LoggingResponseTests
{
    [Fact]
    public void Ok_ReturnsSuccessTrue()
    {
        var request = new LoggingRequest { MethodName = "Test" };

        var result = LoggingResponse.Ok(request, LoggingLevel.Information);

        result.Success.ShouldBeTrue();
        result.Level.ShouldBe(LoggingLevel.Information);
        result.Request.ShouldBeSameAs(request);
        result.ErrorMessage.ShouldBeNull();
    }

    [Fact]
    public void Fail_ReturnsSuccessFalse()
    {
        var request = new LoggingRequest { MethodName = "Test" };

        var result = LoggingResponse.Fail(request, LoggingLevel.Error, "err msg");

        result.Success.ShouldBeFalse();
        result.Level.ShouldBe(LoggingLevel.Error);
        result.Request.ShouldBeSameAs(request);
        result.ErrorMessage.ShouldBe("err msg");
    }

    [Theory]
    [InlineData(LoggingLevel.Trace)]
    [InlineData(LoggingLevel.Debug)]
    [InlineData(LoggingLevel.Information)]
    [InlineData(LoggingLevel.Warning)]
    [InlineData(LoggingLevel.Error)]
    [InlineData(LoggingLevel.Critical)]
    public void Ok_PreservesLevel(LoggingLevel level)
    {
        var request = new LoggingRequest { MethodName = "Test" };

        var result = LoggingResponse.Ok(request, level);

        result.Level.ShouldBe(level);
    }
}
