using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using LiPi.Config.Configs;
using LiPi.Config.Configs.Appsettings;
using Shouldly;

namespace LiPi.Web.Tests;

/// <summary>
/// Integration tests verifying the <see cref="IAppSettings"/> configuration:
/// - AppSettings binds correctly from the underlying configuration keys.
/// - AppSettings falls back to sensible defaults when keys are missing.
/// </summary>
public sealed class AppSettingsOptionsTests : IClassFixture<LiPiWebApplicationFactory>
{
    private readonly LiPiWebApplicationFactory _factory;

    public AppSettingsOptionsTests(LiPiWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public void AppSettings_Is_Bound_From_Configuration()
    {
        // Arrange: configuration populated with the real LiPi keys.
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                [AppConstants.AppEnvironment] = "dev",
                [AppConstants.ApiKey] = "test-api-key",
                [AppConstants.FinnhubApiKey] = "test-finnhub-key"
            })
            .Build();

        // Act
        var appSettings = new AppSettings(configuration);

        // Assert
        appSettings.ShouldNotBeNull();
        appSettings.AppEnvironment.ShouldBe("dev");
        appSettings.ApiKey.ShouldBe("test-api-key");
        appSettings.FinnhubApiKey.ShouldBe("test-finnhub-key");
    }

    [Fact]
    public void IAppSettings_Is_Resolvable_Via_DI()
    {
        using var scope = _factory.Services.CreateScope();
        var appSettings = scope.ServiceProvider.GetRequiredService<IAppSettings>();

        appSettings.ShouldNotBeNull();
        appSettings.AppEnvironment.ShouldBe("dev");
    }

    [Fact]
    public void Missing_AppEnvironment_Falls_Back_To_Development_Default()
    {
        // Arrange: an empty configuration with no LiPi keys set.
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>())
            .Build();

        // Act
        var appSettings = new AppSettings(configuration);

        // Assert: AppEnvironment defaults to the development environment,
        // and unset API keys default to empty strings.
        appSettings.AppEnvironment.ShouldBe(AppConstants.DevelopmentEnvironment);
        appSettings.ApiKey.ShouldBe(string.Empty);
        appSettings.FinnhubApiKey.ShouldBe(string.Empty);
    }
}
