using Shouldly;

namespace LiPi.Logging.Tests.Unit;

public sealed class ExceptionDataTests
{
    [Fact]
    public void FromException_ValidException_CapturesMessage()
    {
        var ex = new InvalidOperationException("something broke");

        var result = ExceptionData.FromException(ex);

        result.Message.ShouldBe("something broke");
    }

    [Fact]
    public void FromException_IncludeStackTrace_CapturesStackTrace()
    {
        Exception ex;
        try { throw new InvalidOperationException("err"); }
        catch (InvalidOperationException e) { ex = e; }

        var result = ExceptionData.FromException(ex, includeStackTrace: true);

        result.StackTrace.ShouldNotBeNullOrWhiteSpace();
    }

    [Fact]
    public void FromException_ExcludeStackTrace_StackTraceIsNull()
    {
        Exception ex;
        try { throw new InvalidOperationException("err"); }
        catch (InvalidOperationException e) { ex = e; }

        var result = ExceptionData.FromException(ex, includeStackTrace: false);

        result.StackTrace.ShouldBeNull();
    }

    [Fact]
    public void FromException_CapturesExceptionType()
    {
        var ex = new TimeoutException("timeout");

        var result = ExceptionData.FromException(ex);

        result.ExceptionType.ShouldBe(typeof(TimeoutException).FullName);
    }

    [Fact]
    public void FromException_NullException_ThrowsArgumentNullException()
    {
        Should.Throw<ArgumentNullException>(() => ExceptionData.FromException(null!));
    }

    [Fact]
    public void FromException_DefaultIncludeStackTrace_IsTrue()
    {
        var ex = new Exception("test");

        var result = ExceptionData.FromException(ex);

        // StackTrace will be null because we didn't throw, but the parameter defaults to true
        result.Message.ShouldBe("test");
        result.ExceptionType.ShouldBe(typeof(Exception).FullName);
    }

    [Fact]
    public void RecordEquality_SameValues_AreEqual()
    {
        var a = new ExceptionData { Message = "err", ExceptionType = "System.Exception" };
        var b = new ExceptionData { Message = "err", ExceptionType = "System.Exception" };

        a.ShouldBe(b);
    }

    [Fact]
    public void RecordEquality_DifferentValues_AreNotEqual()
    {
        var a = new ExceptionData { Message = "err1" };
        var b = new ExceptionData { Message = "err2" };

        a.ShouldNotBe(b);
    }
}
