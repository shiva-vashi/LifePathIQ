using LiPi.Logging;
using LiPi.FuncHelper.Middleware;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Moq;
using Shouldly;

namespace LiPi.FuncHelper.Tests;

public sealed class AuthMiddlewareTests
{
    private static readonly string[] EnvKeys =
        ["LIPI_API_KEY", "LIPI_AUTH_ENABLED", "LIPI_AUTH_MODE"];

    private static IConfiguration Config(Dictionary<string, string?> values) =>
        new ConfigurationBuilder().AddInMemoryCollection(values).Build();

    private static void ClearEnv()
    {
        foreach (var key in EnvKeys)
        {
            Environment.SetEnvironmentVariable(key, null);
        }
    }

    private static Mock<ILoggingService> Logger()
    {
        var mock = new Mock<ILoggingService>();
        mock.Setup(l => l.LogMethodSuccessAsync<It.IsAnyType>(It.IsAny<string>(), It.IsAny<ActivityLogRequest>()))
            .ReturnsAsync(new LoggingContext().CreateRequest("m"));
        mock.Setup(l => l.LogMethodFailureAsync<It.IsAnyType>(It.IsAny<string>(), It.IsAny<ActivityLogRequest>(), It.IsAny<Exception>()))
            .ReturnsAsync(new LoggingContext().CreateRequest("m"));
        return mock;
    }

    [Fact]
    public async Task Disabled_Auth_Calls_Next()
    {
        ClearEnv();
        var config = Config(new() { ["LIPI_AUTH_ENABLED"] = "false" });
        var middleware = new AuthMiddleware(config, Logger().Object);
        var context = new DefaultHttpContext();
        var nextCalled = false;

        await middleware.InvokeAsync(context, _ => { nextCalled = true; return Task.CompletedTask; });

        nextCalled.ShouldBeTrue();
    }

    [Fact]
    public async Task ApiKey_Missing_Config_Returns_401()
    {
        ClearEnv();
        var config = Config(new() { ["LIPI_AUTH_ENABLED"] = "true", ["LIPI_AUTH_MODE"] = "ApiKey" });
        var middleware = new AuthMiddleware(config, Logger().Object);
        var context = new DefaultHttpContext();
        context.Response.Body = new MemoryStream();

        await middleware.InvokeAsync(context, _ => Task.CompletedTask);

        context.Response.StatusCode.ShouldBe(401);
    }

    [Fact]
    public async Task ApiKey_Invalid_Returns_401()
    {
        ClearEnv();
        var config = Config(new() { ["LIPI_API_KEY"] = "secret", ["LIPI_AUTH_MODE"] = "ApiKey" });
        var middleware = new AuthMiddleware(config, Logger().Object);
        var context = new DefaultHttpContext();
        context.Request.Headers["X-Api-Key"] = "wrong";
        context.Response.Body = new MemoryStream();

        await middleware.InvokeAsync(context, _ => Task.CompletedTask);

        context.Response.StatusCode.ShouldBe(401);
    }

    [Fact]
    public async Task ApiKey_Valid_Calls_Next()
    {
        ClearEnv();
        var config = Config(new() { ["LIPI_API_KEY"] = "secret", ["LIPI_AUTH_MODE"] = "ApiKey" });
        var middleware = new AuthMiddleware(config, Logger().Object);
        var context = new DefaultHttpContext();
        context.Request.Headers["X-Api-Key"] = "secret";
        var nextCalled = false;

        await middleware.InvokeAsync(context, _ => { nextCalled = true; return Task.CompletedTask; });

        nextCalled.ShouldBeTrue();
    }

    [Fact]
    public async Task Cookie_Mode_Unauthenticated_Still_Calls_Next()
    {
        ClearEnv();
        var config = Config(new() { ["LIPI_AUTH_MODE"] = "Cookie" });
        var middleware = new AuthMiddleware(config, Logger().Object);
        var context = new DefaultHttpContext();
        context.Request.Path = "/Home/Index";
        var nextCalled = false;

        await middleware.InvokeAsync(context, _ => { nextCalled = true; return Task.CompletedTask; });

        nextCalled.ShouldBeTrue();
    }
}
