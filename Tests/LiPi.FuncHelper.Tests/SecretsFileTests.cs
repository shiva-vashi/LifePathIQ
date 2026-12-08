using LiPi.FuncHelper.ServiceRegistry;
using Microsoft.Extensions.Configuration;
using Shouldly;

namespace LiPi.FuncHelper.Tests;

/// <summary>
/// Tests for <see cref="LiPiServiceExtensions.AddLiPiSecretsFile"/>: where the secrets file is
/// looked up, and that it sits between appsettings and environment variables in precedence.
/// </summary>
public sealed class SecretsFileTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "lipi-secrets-tests", Guid.NewGuid().ToString("N"));

    public SecretsFileTests()
    {
        Directory.CreateDirectory(_root);
    }

    public void Dispose()
    {
        Directory.Delete(_root, recursive: true);
    }

    [Fact]
    public void AddLiPiSecretsFile_DefaultLocation_OverridesAppsettingsValue()
    {
        // Arrange
        File.WriteAllText(Path.Combine(_root, "secrets.json"), """{ "LIPI_FINNHUB_API_KEY": "from-secrets" }""");
        var builder = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["LIPI_FINNHUB_API_KEY"] = "from-appsettings" });

        // Act
        var config = builder.AddLiPiSecretsFile(_root, secretsPath: null).Build();

        // Assert
        config["LIPI_FINNHUB_API_KEY"].ShouldBe("from-secrets");
    }

    [Fact]
    public void AddLiPiSecretsFile_FileWithComments_IsParsed()
    {
        // Arrange: the template uses // comments, so a copy of it must load
        File.WriteAllText(Path.Combine(_root, "secrets.json"), "// note\n{\n  // key\n  \"LIPI_GOOGLE_CLIENT_ID\": \"abc\"\n}");

        // Act
        var config = new ConfigurationBuilder().AddLiPiSecretsFile(_root, secretsPath: null).Build();

        // Assert
        config["LIPI_GOOGLE_CLIENT_ID"].ShouldBe("abc");
    }

    [Fact]
    public void AddLiPiSecretsFile_EnvironmentVariable_OverridesFile()
    {
        // Arrange: a unique key so no other test or process value interferes
        var key = $"LIPI_TEST_SECRET_{Guid.NewGuid():N}";
        File.WriteAllText(Path.Combine(_root, "secrets.json"), $$"""{ "{{key}}": "from-file" }""");
        Environment.SetEnvironmentVariable(key, "from-env");

        try
        {
            // Act
            var config = new ConfigurationBuilder().AddLiPiSecretsFile(_root, secretsPath: null).Build();

            // Assert
            config[key].ShouldBe("from-env");
        }
        finally
        {
            Environment.SetEnvironmentVariable(key, null);
        }
    }

    [Fact]
    public void AddLiPiSecretsFile_MissingFile_DoesNotThrow()
    {
        // Act
        var config = new ConfigurationBuilder().AddLiPiSecretsFile(_root, secretsPath: "does-not-exist.json").Build();

        // Assert
        config["LIPI_FINNHUB_API_KEY"].ShouldBeNull();
    }

    [Fact]
    public void AddLiPiSecretsFile_ExplicitAbsolutePath_IsUsedInsteadOfDefault()
    {
        // Arrange
        var mounted = Path.Combine(_root, "mounted", "lipi_secrets");
        Directory.CreateDirectory(Path.GetDirectoryName(mounted)!);
        File.WriteAllText(mounted, """{ "LIPI_FINNHUB_API_KEY": "from-mount" }""");
        File.WriteAllText(Path.Combine(_root, "secrets.json"), """{ "LIPI_FINNHUB_API_KEY": "from-default" }""");

        // Act
        var config = new ConfigurationBuilder().AddLiPiSecretsFile(_root, mounted).Build();

        // Assert
        config["LIPI_FINNHUB_API_KEY"].ShouldBe("from-mount");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void ResolveSecretsPath_NoOverride_ReturnsSecretsJsonInContentRoot(string? secretsPath)
    {
        LiPiServiceExtensions.ResolveSecretsPath(_root, secretsPath).ShouldBe(Path.Combine(_root, "secrets.json"));
    }

    [Fact]
    public void ResolveSecretsPath_RelativeOverride_IsResolvedAgainstContentRoot()
    {
        LiPiServiceExtensions.ResolveSecretsPath(_root, Path.Combine("config", "my-secrets.json"))
            .ShouldBe(Path.Combine(_root, "config", "my-secrets.json"));
    }
}
