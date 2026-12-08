using LiPi.FuncHelper.ServiceRegistry;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Console;
using Shouldly;

namespace LiPi.FuncHelper.Tests;

/// <summary>
/// Covers the console output of <see cref="LiPiLoggingExtensions.AddLiPiLogging"/>: locally, the host's
/// "Now listening on" message must reach the console (VS Code opens the browser on it), and nothing else.
/// </summary>
[Collection(nameof(LoggingConsoleTests))]
public sealed class LoggingConsoleTests
{
    private const string _appEnvKey = "LIPI_APP_ENV";
    private const string _blobUriKey = "LIPI_BLOB_STORAGE_URI";

    private static readonly Action<ILogger, string, Exception?> _logMessage =
        LoggerMessage.Define<string>(LogLevel.Information, new EventId(1), "{Message}");

    [Theory]
    [InlineData("dev")]
    [InlineData(null)]
    public void Local_HostLifetimeMessage_IsWrittenToConsole(string? appEnv)
    {
        // Act
        var output = LogAndCaptureConsole(appEnv, LiPiLoggingExtensions.HostLifetimeCategory, "Now listening on: http://localhost:5145");

        // Assert
        output.ShouldContain("Now listening on: http://localhost:5145");
    }

    [Fact]
    public void Local_OtherCategories_AreNotWrittenToConsole()
    {
        // Act
        var output = LogAndCaptureConsole("dev", "LiPi.Web.Controllers.HomeController", "home page requested");

        // Assert
        output.ShouldNotContain("home page requested");
    }

    [Fact]
    public void NotLocal_NoConsoleLoggerIsRegistered()
    {
        // Arrange
        using var provider = BuildProvider("prod");

        // Act
        var providers = provider.GetServices<ILoggerProvider>();

        // Assert
        providers.OfType<ConsoleLoggerProvider>().ShouldBeEmpty();
    }

    private static string LogAndCaptureConsole(string? appEnv, string category, string message)
    {
        var originalOut = Console.Out;
        using var writer = new StringWriter();
        Console.SetOut(writer);
        try
        {
            // Disposing the provider flushes the console logger's background queue.
            using (var provider = BuildProvider(appEnv))
            {
                _logMessage(provider.GetRequiredService<ILoggerFactory>().CreateLogger(category), message, null);
            }

            return writer.ToString();
        }
        finally
        {
            Console.SetOut(originalOut);
        }
    }

    private static ServiceProvider BuildProvider(string? appEnv)
    {
        var originalEnv = Environment.GetEnvironmentVariable(_appEnvKey);
        var originalBlobUri = Environment.GetEnvironmentVariable(_blobUriKey);
        Environment.SetEnvironmentVariable(_appEnvKey, appEnv);
        Environment.SetEnvironmentVariable(_blobUriKey, null);
        try
        {
            var config = new ConfigurationBuilder().Build();
            return new ServiceCollection().AddLiPiLogging(config).BuildServiceProvider();
        }
        finally
        {
            Environment.SetEnvironmentVariable(_appEnvKey, originalEnv);
            Environment.SetEnvironmentVariable(_blobUriKey, originalBlobUri);
        }
    }
}
