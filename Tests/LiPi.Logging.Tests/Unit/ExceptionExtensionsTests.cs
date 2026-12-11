using Shouldly;

namespace LiPi.Logging.Tests.Unit;

public sealed class ExceptionExtensionsTests
{
    public static TheoryData<Exception> FatalExceptions =>
    [
        new OutOfMemoryException(),
        new StackOverflowException(),
        new AccessViolationException()
    ];

    public static TheoryData<Exception> RecoverableExceptions =>
    [
        new InvalidOperationException(),
        new HttpRequestException(),
        new TaskCanceledException(),
        new InsufficientMemoryException()
    ];

    [Theory]
    [MemberData(nameof(FatalExceptions))]
    public void IsFatal_ProcessCorruptingException_ReturnsTrue(Exception ex)
    {
        ex.IsFatal().ShouldBeTrue();
    }

    [Theory]
    [MemberData(nameof(RecoverableExceptions))]
    public void IsFatal_RecoverableException_ReturnsFalse(Exception ex)
    {
        ex.IsFatal().ShouldBeFalse();
    }
}
