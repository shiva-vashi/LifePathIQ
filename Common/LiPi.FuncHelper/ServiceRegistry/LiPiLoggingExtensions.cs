using Azure.Storage.Blobs;
using LiPi.Config.Configs;
using LiPi.Logging;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Console;
using Serilog;
using Serilog.Events;

namespace LiPi.FuncHelper.ServiceRegistry;

/// <summary>
/// Extension methods for registering the LiPi logging infrastructure:
/// Serilog configuration (Azure Blob + local file sinks), ILoggingService, ILoggingContext,
/// and the Serilog flush hosted service.
/// </summary>
public static class LiPiLoggingExtensions
{
    /// <summary>
    /// Logger category of the host's startup and shutdown messages ("Now listening on: ...").
    /// </summary>
    internal const string HostLifetimeCategory = "Microsoft.Hosting.Lifetime";

    /// <summary>
    /// Configures Serilog with Azure Blob Storage and/or local file sinks, registers
    /// <see cref="BaseLoggingService"/>, <see cref="ILoggingContext"/>, and the flush hosted service.
    /// <para>
    /// <b>Sinks configured:</b>
    /// <list type="bullet">
    ///   <item><b>Azure Blob Storage</b> — when <c>LIPI_BLOB_STORAGE_URI</c> is set.
    ///         Blob path: <c>{container}/{yyyy}/{MM}/{dd}/{yyyyMMdd}_{HHmm}.txt</c></item>
    ///   <item><b>Local rolling file</b> — in development (or when <c>LIPI_APP_ENV</c> is unset).
    ///         Written to <c>{repoRoot}/.artifacts/logs/lipi-{date}.txt</c></item>
    ///   <item><b>Console</b> — locally only, and only the host's startup and shutdown messages
    ///         (<c>Microsoft.Hosting.Lifetime</c>), such as <c>Now listening on: ...</c></item>
    /// </list>
    /// </para>
    /// <para>
    /// <b>Services registered:</b>
    /// <list type="bullet">
    ///   <item><see cref="BaseLoggingService"/> (singleton) — unified logging pipeline</item>
    ///   <item><see cref="LoggingServiceOptions"/> (singleton) — payload handling configuration</item>
    ///   <item><see cref="ILoggingContext"/> (scoped) — per-request context seeded by middleware</item>
    ///   <item><c>SerilogFlushHostedService</c> — flushes Serilog on graceful shutdown</item>
    /// </list>
    /// </para>
    /// <para>
    /// <b>Configuration keys:</b>
    /// <list type="bullet">
    ///   <item><c>LIPI_BLOB_STORAGE_URI</c> — Azure Blob Storage account URI (env var or appsettings)</item>
    ///   <item><c>LIPI_BLOB_CONTAINER_NAME</c> — Container name (default: "app-logs")</item>
    /// </list>
    /// </para>
    /// </summary>
    /// <param name="services">The service collection to configure.</param>
    /// <param name="configuration">Application configuration for fallback settings.</param>
    /// <returns>The same <see cref="IServiceCollection"/> for chaining.</returns>
    public static IServiceCollection AddLiPiLogging(this IServiceCollection services, IConfiguration configuration)
    {
        var blobStorageUri = Environment.GetEnvironmentVariable(AppConstants.BlobStorageUri)
                             ?? configuration[AppConstants.BlobStorageUri]
                             ?? string.Empty;
        var blobContainerName = Environment.GetEnvironmentVariable(AppConstants.BlobContainerName)
                                ?? configuration[AppConstants.BlobContainerName]
                                ?? "app-logs";

        var isLocal = string.IsNullOrWhiteSpace(
            Environment.GetEnvironmentVariable(AppConstants.AppEnvironment))
            || string.Equals(
                Environment.GetEnvironmentVariable(AppConstants.AppEnvironment),
                AppConstants.DevelopmentEnvironment, StringComparison.OrdinalIgnoreCase);

        var logConfig = new LoggerConfiguration()
            .MinimumLevel.Information()
            .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
            .MinimumLevel.Override("System", LogEventLevel.Warning)
            .MinimumLevel.Override("Polly", LogEventLevel.Warning)
            .Enrich.FromLogContext();

        if (!string.IsNullOrWhiteSpace(blobStorageUri))
        {
            var blobServiceClient = new BlobServiceClient(new Uri(blobStorageUri), new Azure.Identity.DefaultAzureCredential());
            logConfig.WriteTo.AzureBlobStorage(
                blobServiceClient: blobServiceClient,
                storageContainerName: blobContainerName,
                storageFileName: "logs/{yyyy}/{MM}/{dd}/{yyyy}{MM}{dd}_{HH}.txt",
                outputTemplate: "{Entry:lj}{NewLine}",
                //outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj}{NewLine}{Exception}",

                formatProvider: System.Globalization.CultureInfo.InvariantCulture,
                blobSizeLimitBytes: 50_000_000);
        }

        if (isLocal)
        {
            var logDir = Path.Combine(FindRepoRoot(AppContext.BaseDirectory), ".artifacts", "logs");
            Directory.CreateDirectory(logDir);
            logConfig.WriteTo.File(
                path: Path.Combine(logDir, "lipi-.txt"),
                rollingInterval: RollingInterval.Day,
                flushToDiskInterval: TimeSpan.FromSeconds(1),
                outputTemplate: "{Entry:lj}{NewLine}",
                formatProvider: System.Globalization.CultureInfo.InvariantCulture);
        }

        Log.Logger = logConfig.CreateLogger();

        services.AddLogging(builder =>
        {
            builder.ClearProviders();
            builder.AddSerilog(Log.Logger, dispose: false);

            if (isLocal)
            {
                // Serilog has no console sink and drops Microsoft.* below Warning, so the host's
                // "Now listening on: ..." line never reached the console. VS Code's serverReadyAction
                // waits for that line to open the browser. Send only the host lifetime messages to the console.
                builder.AddSimpleConsole();
                builder.AddFilter<ConsoleLoggerProvider>(category: null, LogLevel.None);
                builder.AddFilter<ConsoleLoggerProvider>(HostLifetimeCategory, LogLevel.Information);
            }
        });

        // Hosted service flushes Serilog on graceful shutdown.
        services.AddHostedService<SerilogFlushHostedService>();

        // Logging service and per-request context
        services.AddSingleton(new LoggingServiceOptions());
        services.AddScoped<ILoggingContext, LoggingContext>();
        services.AddScoped<ILoggingService, LoggingService>();

        return services;
    }

    private static string FindRepoRoot(string startDir)
    {
        var dir = new DirectoryInfo(startDir);
        while (dir is not null)
        {
            if (File.Exists(Path.Combine(dir.FullName, "Directory.Build.props")))
            {
                return dir.FullName;
            }

            dir = dir.Parent;
        }

        return startDir;
    }
}
