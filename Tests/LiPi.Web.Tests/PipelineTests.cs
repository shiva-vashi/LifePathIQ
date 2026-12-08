using System.Net;
using Shouldly;

namespace LiPi.Web.Tests;

/// <summary>
/// Integration tests verifying the middleware pipeline and routing behavior.
/// </summary>
public sealed class PipelineTests : IClassFixture<LiPiWebApplicationFactory>
{
    private readonly HttpClient _client;

    public PipelineTests(LiPiWebApplicationFactory factory)
    {
        _client = factory.CreateClient(new Microsoft.AspNetCore.Mvc.Testing.WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });
    }

    [Fact]
    public async Task Unauthenticated_Request_To_Protected_Route_Redirects_To_Login()
    {
        var response = await _client.GetAsync("/Devotional/BhagavadGita");

        response.StatusCode.ShouldBe(HttpStatusCode.Redirect);
        response.Headers.Location?.PathAndQuery.ShouldStartWith("/Account/Login");
    }

    [Theory]
    [InlineData("/PortfolioAnalyser")]
    [InlineData("/PortfolioCharting")]
    public async Task Unauthenticated_Request_To_Portfolio_Redirects_To_Login(string path)
    {
        var response = await _client.GetAsync(path);

        response.StatusCode.ShouldBe(HttpStatusCode.Redirect);
        response.Headers.Location?.PathAndQuery.ShouldStartWith("/Account/Login");
    }

    [Fact]
    public async Task Login_Page_Without_Google_Config_Shows_Not_Configured_Message()
    {
        var response = await _client.GetAsync("/Account/Login");
        var html = await response.Content.ReadAsStringAsync();

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        html.ShouldContain("Sign-in isn't configured");
    }

    [Fact]
    public async Task NonExistent_Route_Returns_PageNotFound_StatusCode()
    {
        var response = await _client.GetAsync("/this-route-does-not-exist");

        // UseStatusCodePagesWithReExecute re-executes to /Home/PageNotFound
        // but the original status code should be 404.
        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Home_Index_Returns_Ok_Without_Authentication()
    {
        var response = await _client.GetAsync("/");

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
    }
}
