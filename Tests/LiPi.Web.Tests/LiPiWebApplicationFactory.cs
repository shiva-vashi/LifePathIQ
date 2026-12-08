using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

namespace LiPi.Web.Tests;

/// <summary>
/// Custom <see cref="WebApplicationFactory{TEntryPoint}"/> that configures
/// the test host with an in-memory configuration override so integration tests
/// can run without external dependencies (Azure Storage, Finnhub, etc.).
/// </summary>
public sealed class LiPiWebApplicationFactory : WebApplicationFactory<Program>
{
    public LiPiWebApplicationFactory()
    {
        // The test host's content root is the web project folder, where a developer's real
        // secrets.json lives. Point the app at a file that doesn't exist so tests never load it.
        Environment.SetEnvironmentVariable(
            "LIPI_SECRETS_PATH",
            Path.Combine(Path.GetTempPath(), "lipi-tests-no-secrets", "secrets.json"));

        // Without blob storage the app keeps Data Protection keys in /app/keys, which a CI
        // runner can't create (Linux) and which lands outside the repo on Windows (D:\app\keys).
        // Use a throwaway folder per factory so tests never touch the real key location.
        Environment.SetEnvironmentVariable(
            "DP_KEYS_PATH",
            Path.Combine(Path.GetTempPath(), "lipi-tests-dp-keys", Guid.NewGuid().ToString("N")));
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("dev");

        builder.ConfigureAppConfiguration((_, config) =>
        {
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["LIPI_APP_ENV"] = "dev",
                ["LIPI_API_KEY"] = "test-api-key",
                ["LIPI_FINNHUB_API_KEY"] = "test-finnhub-key",
                ["LIPI_AUTH_ENABLED"] = "false",
                ["LIPI_AUTH_MODE"] = "Cookie"
            });
        });
    }
}
