using System.Net;
using LiPi.FuncHelper.ServiceRegistry;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Shouldly;

namespace LiPi.FuncHelper.Tests;

/// <summary>
/// Runs ASP.NET Core's real <see cref="ForwardedHeadersMiddleware"/> with the options that
/// <see cref="LiPiSecurityExtensions.AddLiPiForwardedHeaders"/> registers, to prove which
/// proxies are trusted.
/// </summary>
public sealed class ForwardedHeadersTests
{
    [Theory]
    [InlineData("172.17.0.1")]   // Docker default bridge gateway
    [InlineData("10.1.2.3")]
    [InlineData("192.168.1.10")]
    [InlineData("127.0.0.1")]
    public async Task DefaultConfig_RequestFromPrivateProxy_AppliesForwardedSchemeAndClientIp(string proxyIp)
    {
        // Arrange
        var context = RequestFrom(proxyIp, forwardedFor: "203.0.113.7", forwardedProto: "https");

        // Act
        await RunForwardedHeadersAsync(context, trustedNetworksSetting: null);

        // Assert
        context.Request.Scheme.ShouldBe("https");
        context.Connection.RemoteIpAddress.ShouldBe(IPAddress.Parse("203.0.113.7"));
    }

    [Fact]
    public async Task DefaultConfig_RequestFromPublicAddress_IgnoresSpoofedHeaders()
    {
        // Arrange: a client hitting the app directly tries to claim another IP and HTTPS
        var context = RequestFrom("198.51.100.20", forwardedFor: "1.2.3.4", forwardedProto: "https");

        // Act
        await RunForwardedHeadersAsync(context, trustedNetworksSetting: null);

        // Assert
        context.Request.Scheme.ShouldBe("http");
        context.Connection.RemoteIpAddress.ShouldBe(IPAddress.Parse("198.51.100.20"));
    }

    [Fact]
    public async Task ConfiguredNetworks_ReplaceDefaults()
    {
        // Arrange: only 100.64.0.0/10 is trusted, so a private Docker address no longer is
        var trusted = RequestFrom("100.64.5.5", forwardedFor: "203.0.113.7", forwardedProto: "https");
        var untrusted = RequestFrom("172.17.0.1", forwardedFor: "203.0.113.7", forwardedProto: "https");

        // Act
        await RunForwardedHeadersAsync(trusted, trustedNetworksSetting: "100.64.0.0/10");
        await RunForwardedHeadersAsync(untrusted, trustedNetworksSetting: "100.64.0.0/10");

        // Assert
        trusted.Request.Scheme.ShouldBe("https");
        untrusted.Request.Scheme.ShouldBe("http");
    }

    [Fact]
    public void ParseTrustedProxyNetworks_MixedSeparatorsAndWhitespace_ReturnsEachNetwork()
    {
        // Act
        var result = LiPiSecurityExtensions.ParseTrustedProxyNetworks(" 10.0.0.0/8 ; 2001:db8::/32 ,, ");

        // Assert
        result.Select(n => n.ToString()).ShouldBe(["10.0.0.0/8", "2001:db8::/32"]);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void ParseTrustedProxyNetworks_NullOrBlank_ReturnsDefaults(string? value)
    {
        LiPiSecurityExtensions.ParseTrustedProxyNetworks(value).Select(n => n.ToString())
            .ShouldBe(LiPiSecurityExtensions.DefaultTrustedProxyNetworks);
    }

    [Theory]
    [InlineData("10.0.0.0")]
    [InlineData("not-a-network")]
    [InlineData("10.0.0.0/33")]
    public void AddLiPiForwardedHeaders_InvalidCidr_ThrowsAtRegistration(string value)
    {
        // Arrange
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["LIPI_TRUSTED_PROXY_NETWORKS"] = value })
            .Build();

        // Act + Assert
        var ex = Should.Throw<FormatException>(() => new ServiceCollection().AddLiPiForwardedHeaders(config));
        ex.Message.ShouldContain("LIPI_TRUSTED_PROXY_NETWORKS");
    }

    private static DefaultHttpContext RequestFrom(string remoteIp, string forwardedFor, string forwardedProto)
    {
        var context = new DefaultHttpContext();
        context.Request.Scheme = "http";
        context.Connection.RemoteIpAddress = IPAddress.Parse(remoteIp);
        context.Request.Headers["X-Forwarded-For"] = forwardedFor;
        context.Request.Headers["X-Forwarded-Proto"] = forwardedProto;
        return context;
    }

    private static async Task RunForwardedHeadersAsync(HttpContext context, string? trustedNetworksSetting)
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["LIPI_TRUSTED_PROXY_NETWORKS"] = trustedNetworksSetting })
            .Build();
        using var provider = new ServiceCollection()
            .AddLiPiForwardedHeaders(config)
            .BuildServiceProvider();

        var middleware = new ForwardedHeadersMiddleware(
            _ => Task.CompletedTask,
            NullLoggerFactory.Instance,
            provider.GetRequiredService<IOptions<ForwardedHeadersOptions>>());

        await middleware.Invoke(context);
    }
}
