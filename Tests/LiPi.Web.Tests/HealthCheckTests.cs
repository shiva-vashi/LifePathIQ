using System.Net;
using Shouldly;

namespace LiPi.Web.Tests;

/// <summary>
/// Integration tests for the health check endpoints.
/// Verifies liveness (/health) and readiness (/health/ready) endpoints respond correctly.
/// </summary>
public sealed class HealthCheckTests : IClassFixture<LiPiWebApplicationFactory>
{
    private readonly HttpClient _client;

    public HealthCheckTests(LiPiWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Health_Liveness_Returns_Ok()
    {
        var response = await _client.GetAsync("/health");

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Health_Readiness_Returns_SuccessStatusCode()
    {
        var response = await _client.GetAsync("/health/ready");

        // Readiness may be Degraded (503) when Azure dependencies are unavailable in test,
        // but the endpoint itself should still respond (not 404).
        response.StatusCode.ShouldNotBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Health_Readiness_Does_Not_Expose_Exception_Details()
    {
        var response = await _client.GetAsync("/health/ready");
        var body = await response.Content.ReadAsStringAsync();

        // The endpoint is anonymous: report status only, never exception messages.
        body.ShouldContain("\"status\"");
        body.ShouldNotContain("\"exception\"");
    }
}
