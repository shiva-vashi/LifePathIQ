using LiPi.FuncHelper.Middleware;
using Shouldly;

namespace LiPi.FuncHelper.Tests;

public sealed class StaticFileFilterTests
{
    [Theory]
    [InlineData("/lib/jquery/jquery.min.js", true)]
    [InlineData("/css/site.css", true)]
    [InlineData("/js/app.js", true)]
    [InlineData("/Home/Index", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void IsStaticFilePath_Classifies_Paths(string? path, bool expected)
    {
        StaticFileFilter.IsStaticFilePath(path).ShouldBe(expected);
    }
}
