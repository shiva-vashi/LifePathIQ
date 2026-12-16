using Azure.Data.Tables;
using Azure.Identity;
using Azure.Storage.Blobs;
using LiPi.BL.Devotional;
using LiPi.BL.Finance;
using LiPi.BL.Mortgage;
using LiPi.BL.Portfolio;
using LiPi.Config.Configs;
using LiPi.Config.Configs.Appsettings;
using LiPi.FuncHelper.Middleware;
using LiPi.Logging;
using LiPi.Sa.BlobStorage;
using LiPi.Sa.Portfolio;
using LiPi.Sa.TableStorage;
using LiPi.Sa.Weather;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Serilog;

namespace LiPi.FuncHelper.ServiceRegistry;

public static class LiPiServiceExtensions
{
    /// <summary>
    /// Registers all LiPi services for Azure Functions isolated-process apps:
    /// logging (Serilog + sinks) and AppSettings. Does not register ASP.NET Core middleware.
    /// <para>
    /// The <see cref="FuncLoggingMiddleware"/> is registered via
    /// <c>IFunctionsWorkerMiddleware</c> and should be added to the Functions worker pipeline
    /// using <c>app.UseMiddleware&lt;FuncLoggingMiddleware&gt;()</c> in Program.cs.
    /// </para>
    /// </summary>
    public static void AddLiPiFuncAppServices(this IServiceCollection services, IConfiguration configuration)
    {
        // Logging: Serilog, ILoggingService, ILoggingContext, flush hosted service
        services.AddLiPiLogging(configuration);

        IAppSettings appSettings = new AppSettings(configuration);
        services.AddSingleton(appSettings);
    }

    /// <summary>
    /// Registers all LiPi services: logging (Serilog + sinks), middleware DI, and AppSettings.
    /// Delegates logging setup to <see cref="LiPiLoggingExtensions.AddLiPiLogging"/>.
    /// </summary>
    public static void AddLiPiServices(this IServiceCollection services, IConfiguration configuration)
    {
        // Logging: Serilog, ILoggingService, ILoggingContext, flush hosted service
        services.AddLiPiLogging(configuration);

        // Middleware (registered for IMiddleware DI pattern)
        services.AddSingleton<SessionTrackingMiddleware>();
        services.AddScoped<WebLoggingMiddleware>();
        services.AddScoped<AuthMiddleware>();
        services.AddScoped<SerilogFlushMiddleware>();

        IAppSettings appSettings = new AppSettings(configuration);
        services.AddSingleton(appSettings);

        // Azure Blob Storage
        var blobStorageUri = Environment.GetEnvironmentVariable(AppConstants.BlobStorageUri)
                             ?? configuration[AppConstants.BlobStorageUri]
                             ?? string.Empty;
        if (!string.IsNullOrWhiteSpace(blobStorageUri))
        {
            services.AddSingleton(new BlobServiceClient(new Uri(blobStorageUri), new DefaultAzureCredential()));
        }
        services.AddScoped<IBlobStorageService, BlobStorageService>();

        // Azure Table Storage (same storage account)
        if (!string.IsNullOrWhiteSpace(blobStorageUri))
        {
            var tableUri = new Uri(blobStorageUri.Replace(".blob.", ".table.", StringComparison.OrdinalIgnoreCase));
            services.AddSingleton(new TableServiceClient(tableUri, new DefaultAzureCredential()));
        }
        services.AddScoped<IGitaCommentRepository, GitaCommentRepository>();

        // Business Logic
        services.AddScoped<IGitaService, GitaService>();
        services.AddScoped<IAmortizationCalculator, AmortizationCalculator>();
        services.AddScoped<ICompoundGrowthCalculator, CompoundGrowthCalculator>();
        services.AddScoped<ICompoundGrowthEngine, CompoundGrowthEngine>();
        services.AddScoped<ICompoundGrowthGuideCalculator, CompoundGrowthGuideCalculator>();
        services.AddScoped<IPortfolioInputProcessor, PortfolioInputProcessor>();

        // Service Access (HTTP clients with resilience)
        services.AddHttpClient<IWeatherService, WeatherService>()
                .AddLiPiResilienceHandler();
        services.AddHttpClient<IPortfolioAnalyserService, PortfolioAnalyserService>()
                .AddLiPiResilienceHandler();
        services.AddHttpClient<IPortfolioChartingService, PortfolioChartingService>()
                .AddLiPiResilienceHandler();
    }

    /// <summary>
    /// Adds LiPi middleware to the ASP.NET Core request pipeline.
    /// Call this after UseRouting() and before MapControllers/MapEndpoints.
    /// Order: SessionTracking → Logging → Auth → SerilogFlush.
    /// </summary>
    public static WebApplication UseLiPiMiddleware(this WebApplication app)
    {
        app.UseMiddleware<SessionTrackingMiddleware>();
        app.UseMiddleware<WebLoggingMiddleware>();
        app.UseMiddleware<AuthMiddleware>();
        app.UseMiddleware<SerilogFlushMiddleware>();
        return app;
    }

    /// <summary>
    /// Loads configuration from appsettings JSON file based on LIPI_APP_ENV environment variable.
    /// </summary>
    public static IConfigurationBuilder GetIConfigurationForIsolatedProcess(this IConfigurationBuilder configurationBuilder)
    {
        var baseDirectory = AppContext.BaseDirectory;

        var envName = Environment.GetEnvironmentVariable(AppConstants.AppEnvironment);
        var appsettingsFile = !string.IsNullOrWhiteSpace(envName)
            ? $"appsettings.{envName}.json"
            : "appsettings.json";

        appsettingsFile = !string.IsNullOrWhiteSpace(baseDirectory)
            ? Path.Join(baseDirectory, appsettingsFile)
            : appsettingsFile;

        configurationBuilder
            .AddJsonFile(appsettingsFile, false, true)
            .AddEnvironmentVariables();

        return configurationBuilder;
    }

    /// <summary>
    /// Adds the optional JSON secrets file (API keys, OAuth client secrets) to configuration,
    /// then re-adds environment variables so they still override values from the file.
    /// <para>
    /// Keys in the file use the same names as the environment variables, e.g.
    /// <c>LIPI_FINNHUB_API_KEY</c>. See <c>secrets.template.json</c> for the full list.
    /// A missing file is not an error.
    /// </para>
    /// </summary>
    /// <param name="configurationBuilder">The configuration builder.</param>
    /// <param name="contentRootPath">Directory used for the default location and for relative paths.</param>
    /// <param name="secretsPath">
    /// Value of <c>LIPI_SECRETS_PATH</c>, or null to use <c>secrets.json</c> in <paramref name="contentRootPath"/>.
    /// </param>
    /// <returns>The same builder for chaining.</returns>
    public static IConfigurationBuilder AddLiPiSecretsFile(this IConfigurationBuilder configurationBuilder, string contentRootPath, string? secretsPath)
    {
        configurationBuilder
            .AddJsonFile(ResolveSecretsPath(contentRootPath, secretsPath), optional: true, reloadOnChange: false)
            .AddEnvironmentVariables();

        return configurationBuilder;
    }

    /// <summary>
    /// Returns the absolute secrets file path: <paramref name="secretsPath"/> resolved against
    /// <paramref name="contentRootPath"/>, or <c>secrets.json</c> there when it's null or blank.
    /// </summary>
    public static string ResolveSecretsPath(string contentRootPath, string? secretsPath)
    {
        return string.IsNullOrWhiteSpace(secretsPath)
            ? Path.Join(contentRootPath, AppConstants.DefaultSecretsFileName)
            : Path.GetFullPath(secretsPath, contentRootPath);
    }
}

/// <summary>
/// Hosted service that flushes Serilog during host shutdown.
/// - StartAsync: no-op.
/// - StopAsync: calls Log.CloseAndFlush() then delays for 3 seconds to allow blob writes to complete.
/// - Exceptions are logged but never re-thrown to avoid blocking shutdown.
/// </summary>
internal sealed class SerilogFlushHostedService : IHostedService
{
    private readonly IServiceScopeFactory _scopeFactory;

    public SerilogFlushHostedService(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

#pragma warning disable CA1822

    public Task StartAsync(CancellationToken cancellationToken) => Task.CompletedTask;

#pragma warning restore CA1822

    public Task StopAsync(CancellationToken cancellationToken)
    {
        try
        {
            Log.CloseAndFlush();
            return Task.Delay(TimeSpan.FromSeconds(3), cancellationToken);
        }
        catch (Exception ex) when (!ex.IsFatal())
        {
            using var scope = _scopeFactory.CreateScope();
            var loggingService = scope.ServiceProvider.GetRequiredService<ILoggingService>();
            _ = loggingService.LogMethodFailureAsync<SerilogFlushHostedService>(
                nameof(StopAsync),
                new ActivityLogRequest
                {
                    Request = System.Text.Json.JsonSerializer.Serialize(new { Message = "Failed flushing Serilog to blob storage" }),
                    IsSuccess = false
                },
                ex);
            return Task.CompletedTask;
        }
    }
}
