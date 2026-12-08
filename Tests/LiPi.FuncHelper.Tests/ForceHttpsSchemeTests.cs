using LiPi.FuncHelper.ServiceRegistry;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;

namespace LiPi.FuncHelper.Tests;

/// <summary>
/// Covers <see cref="LiPiSecurityExtensions.UseLiPiForceHttpsScheme"/>, which marks requests as
/// HTTPS on platforms that accept only HTTPS, without trusting proxy headers.
/// </summary>
public sealed class ForceHttpsSchemeTests
{
    [Theory]
    [InlineData("true")]
    [InlineData("True")]
    [InlineData(" TRUE ")]
    public async Task Enabled_PlainHttpRequest_SchemeBecomesHttps(string setting)
    {
        // Act
        var scheme = await RunPipelineAsync(setting, incomingScheme: "http");

        // Assert
        scheme.ShouldBe("https");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("false")]
    public async Task DisabledOrUnset_PlainHttpRequest_SchemeUnchanged(string? setting)
    {
        // Act
        var scheme = await RunPipelineAsync(setting, incomingScheme: "http");

        // Assert
        scheme.ShouldBe("http");
    }

    [Fact]
    public async Task Enabled_IgnoresForwardedProtoHeader()
    {
        // Arrange: a spoofed header must not matter; the setting alone decides
        var config = BuildConfig("true");
        var context = new DefaultHttpContext();
        context.Request.Scheme = "http";
        context.Request.Headers["X-Forwarded-Proto"] = "http";
        string? seen = null;

        var app = new ApplicationBuilder(new ServiceCollection().BuildServiceProvider());
        app.UseLiPiForceHttpsScheme(config);
        app.Run(ctx => { seen = ctx.Request.Scheme; return Task.CompletedTask; });

        // Act
        await app.Build()(context);

        // Assert
        seen.ShouldBe("https");
    }

    [Theory]
    [InlineData("yes")]
    [InlineData("1")]
    [InlineData("https")]
    public void InvalidValue_ThrowsAtStartup(string setting)
    {
        // Arrange
        var app = new ApplicationBuilder(new ServiceCollection().BuildServiceProvider());

        // Act + Assert
        var ex = Should.Throw<FormatException>(() => app.UseLiPiForceHttpsScheme(BuildConfig(setting)));
        ex.Message.ShouldContain("LIPI_FORCE_HTTPS_SCHEME");
    }

    private static async Task<string?> RunPipelineAsync(string? setting, string incomingScheme)
    {
        var context = new DefaultHttpContext();
        context.Request.Scheme = incomingScheme;
        string? seen = null;

        var app = new ApplicationBuilder(new ServiceCollection().BuildServiceProvider());
        app.UseLiPiForceHttpsScheme(BuildConfig(setting));
        app.Run(ctx => { seen = ctx.Request.Scheme; return Task.CompletedTask; });

        await app.Build()(context);
        return seen;
    }

    private static IConfiguration BuildConfig(string? setting)
    {
        return new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["LIPI_FORCE_HTTPS_SCHEME"] = setting })
            .Build();
    }
}
