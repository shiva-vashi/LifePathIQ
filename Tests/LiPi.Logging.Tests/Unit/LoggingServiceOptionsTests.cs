
using Shouldly;

namespace LiPi.Logging.Tests.Unit;
public sealed class LoggingServiceOptionsTests
{
    [Fact]
    public void Defaults_PayloadStripLevel_IsError()
    {
        var options = new LoggingServiceOptions();

        options.PayloadStripLevel.ShouldBe(LoggingLevel.Error);
    }

    [Fact]
    public void Defaults_StripPayloadsAtWarning_IsTrue()
    {
        var options = new LoggingServiceOptions();

        options.StripPayloadsAtWarning.ShouldBeTrue();
    }

    [Fact]
    public void Defaults_SkipExternalPayloadStorage_IsFalse()
    {
        var options = new LoggingServiceOptions();

        options.SkipExternalPayloadStorage.ShouldBeFalse();
    }
}
