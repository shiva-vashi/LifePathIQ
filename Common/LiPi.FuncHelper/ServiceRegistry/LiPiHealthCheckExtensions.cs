using Azure.Storage.Blobs;
using LiPi.Config.Configs;
using LiPi.Logging;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace LiPi.FuncHelper.ServiceRegistry;

/// <summary>
/// Extension methods for registering health checks that verify operational
/// dependencies: Azure Blob Storage, Azure Table Storage, and external HTTP services.
/// <para>
/// Endpoints:
/// <list type="bullet">
///   <item><c>/health</c> — Liveness check (app is running and responding).</item>
///   <item><c>/health/ready</c> — Readiness check (all dependencies are reachable).</item>
/// </list>
/// </para>
/// </summary>
public static class LiPiHealthCheckExtensions
{
    /// <summary>
    /// Registers health check services with checks for Azure Blob Storage and Azure Table Storage.
    /// Checks are tagged to support separate liveness and readiness endpoints.
    /// </summary>
    public static IServiceCollection AddLiPiHealthChecks(this IServiceCollection services, IConfiguration configuration)
    {
        var blobStorageUri = Environment.GetEnvironmentVariable(AppConstants.BlobStorageUri)
                             ?? configuration[AppConstants.BlobStorageUri]
                             ?? string.Empty;

        var healthChecksBuilder = services.AddHealthChecks()
            .AddCheck("self", () => HealthCheckResult.Healthy(), tags: ["live"]);

        if (!string.IsNullOrWhiteSpace(blobStorageUri))
        {
            healthChecksBuilder.AddCheck<AzureBlobStorageHealthCheck>(
                "azure-blob-storage",
                failureStatus: HealthStatus.Degraded,
                tags: ["ready", "azure", "storage"]);

            healthChecksBuilder.AddCheck<AzureTableStorageHealthCheck>(
                "azure-table-storage",
                failureStatus: HealthStatus.Degraded,
                tags: ["ready", "azure", "storage"]);
        }

        return services;
    }

    /// <summary>
    /// Maps health check endpoints:
    /// <list type="bullet">
    ///   <item><c>/health</c> — Liveness (always healthy if the app can respond).</item>
    ///   <item><c>/health/ready</c> — Readiness (checks all dependencies tagged "ready").</item>
    /// </list>
    /// Health endpoints are excluded from authorization to allow load balancer probes.
    /// </summary>
    public static WebApplication MapLiPiHealthChecks(this WebApplication app)
    {
        app.MapHealthChecks("/health", new HealthCheckOptions
        {
            Predicate = check => check.Tags.Contains("live"),
            ResponseWriter = WriteMinimalResponse
        }).AllowAnonymous();

        app.MapHealthChecks("/health/ready", new HealthCheckOptions
        {
            Predicate = check => check.Tags.Contains("ready"),
            ResponseWriter = WriteDetailedResponse
        }).AllowAnonymous();

        return app;
    }

    private static Task WriteMinimalResponse(HttpContext context, HealthReport report)
    {
        context.Response.ContentType = "application/json";
        var json = System.Text.Json.JsonSerializer.Serialize(new
        {
            status = report.Status.ToString(),
            totalDuration = report.TotalDuration.TotalMilliseconds
        });
        return context.Response.WriteAsync(json);
    }

    /// <summary>
    /// Writes each check's name, status, duration and description. Exception details are left out
    /// because the endpoint is anonymous; the health check service logs them instead.
    /// </summary>
    private static Task WriteDetailedResponse(HttpContext context, HealthReport report)
    {
        context.Response.ContentType = "application/json";
        var entries = report.Entries.Select(e => new
        {
            name = e.Key,
            status = e.Value.Status.ToString(),
            duration = e.Value.Duration.TotalMilliseconds,
            description = e.Value.Description
        });

        var json = System.Text.Json.JsonSerializer.Serialize(new
        {
            status = report.Status.ToString(),
            totalDuration = report.TotalDuration.TotalMilliseconds,
            checks = entries
        });
        return context.Response.WriteAsync(json);
    }
}

/// <summary>
/// Health check that verifies connectivity to Azure Blob Storage
/// by checking if the configured container exists.
/// </summary>
internal sealed class AzureBlobStorageHealthCheck : IHealthCheck
{
    private readonly BlobServiceClient? _blobServiceClient;
    private readonly string _containerName;

    public AzureBlobStorageHealthCheck(IServiceProvider serviceProvider, IConfiguration configuration)
    {
        _blobServiceClient = serviceProvider.GetService<BlobServiceClient>();
        _containerName = Environment.GetEnvironmentVariable(AppConstants.BlobContainerName)
                         ?? configuration[AppConstants.BlobContainerName]
                         ?? "app-logs";
    }

    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        if (_blobServiceClient is null)
        {
            return HealthCheckResult.Degraded("BlobServiceClient is not registered.");
        }

        try
        {
            var containerClient = _blobServiceClient.GetBlobContainerClient(_containerName);
            var response = await containerClient.ExistsAsync(cancellationToken);
            return response.Value
                ? HealthCheckResult.Healthy($"Container '{_containerName}' is accessible.")
                : HealthCheckResult.Degraded($"Container '{_containerName}' does not exist.");
        }
        catch (Exception ex) when (!ex.IsFatal())
        {
            return HealthCheckResult.Unhealthy("Azure Blob Storage is unreachable.", ex);
        }
    }
}

/// <summary>
/// Health check that verifies the app can read Azure Table Storage
/// by reading at most one row from the Gita comments table.
/// <para>
/// It uses a data-level read, the same kind the app performs, so it passes with the
/// <i>Storage Table Data Reader</i> or <i>Contributor</i> role. Account-level calls such as
/// reading service properties need more than that role and would report a false failure.
/// </para>
/// </summary>
internal sealed class AzureTableStorageHealthCheck : IHealthCheck
{
    private readonly Azure.Data.Tables.TableServiceClient? _tableServiceClient;

    public AzureTableStorageHealthCheck(IServiceProvider serviceProvider)
    {
        _tableServiceClient = serviceProvider.GetService<Azure.Data.Tables.TableServiceClient>();
    }

    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        if (_tableServiceClient is null)
        {
            return HealthCheckResult.Degraded("TableServiceClient is not registered.");
        }

        try
        {
            var tableClient = _tableServiceClient.GetTableClient(AppConstants.GitaCommentTableName);
            var pages = tableClient
                .QueryAsync<Azure.Data.Tables.TableEntity>(filter: (string?)null, maxPerPage: 1, select: ["PartitionKey"], cancellationToken: cancellationToken)
                .AsPages();

            await foreach (var _ in pages.WithCancellation(cancellationToken))
            {
                break; // One page proves the table can be read.
            }

            return HealthCheckResult.Healthy("Azure Table Storage is accessible.");
        }
        catch (Azure.RequestFailedException ex) when (ex.Status == 404)
        {
            // The table is created on the first comment. Storage answered and access was allowed.
            return HealthCheckResult.Healthy("Azure Table Storage is accessible; the comments table doesn't exist yet.");
        }
        catch (Exception ex) when (!ex.IsFatal())
        {
            return HealthCheckResult.Unhealthy("Azure Table Storage is unreachable.", ex);
        }
    }
}
