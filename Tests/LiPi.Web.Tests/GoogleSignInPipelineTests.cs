using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Shouldly;

namespace LiPi.Web.Tests;

/// <summary>
/// End-to-end checks of the sign-in flow with Google credentials configured.
/// Google itself is never called: the tests stop at the redirect the app issues.
/// </summary>
public sealed partial class GoogleSignInPipelineTests : IClassFixture<LiPiWebApplicationFactory>
{
    private readonly HttpClient _client;

    public GoogleSignInPipelineTests(LiPiWebApplicationFactory factory)
    {
        // UseSetting (not ConfigureAppConfiguration) so the values are visible while
        // Program.cs registers services, the same as real environment variables are.
        var configured = factory.WithWebHostBuilder(builder => builder
            .UseSetting("LIPI_GOOGLE_CLIENT_ID", "test-client-id")
            .UseSetting("LIPI_GOOGLE_CLIENT_SECRET", "test-client-secret"));

        _client = configured.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false,
            BaseAddress = new Uri("https://localhost")
        });
    }

    [Fact]
    public async Task Login_Page_With_Google_Config_Shows_Google_Button()
    {
        var html = await _client.GetStringAsync("/Account/Login");

        html.ShouldContain("Sign in with Google");
    }

    [Fact]
    public async Task ExternalLogin_Redirects_To_Google_With_Callback_And_ReturnUrl_Kept()
    {
        // Arrange: get the antiforgery token the login form carries
        var loginHtml = await _client.GetStringAsync("/Account/Login?returnUrl=%2FPortfolioAnalyser");
        var token = AntiforgeryTokenRegex().Match(loginHtml).Groups[1].Value;
        token.ShouldNotBeNullOrEmpty();

        // Act
        using var form = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["returnUrl"] = "/PortfolioAnalyser",
            ["__RequestVerificationToken"] = token
        });
        var response = await _client.PostAsync("/Account/ExternalLogin", form);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.Redirect);
        var location = response.Headers.Location!.ToString();
        location.ShouldStartWith("https://accounts.google.com/");
        location.ShouldContain("client_id=test-client-id");
        location.ShouldContain(Uri.EscapeDataString("https://localhost/signin-google"));
    }

    [Fact]
    public async Task Login_Page_Csp_Allows_Form_Redirect_To_Google()
    {
        // Browsers apply CSP form-action to the redirect that follows a form POST.
        // Without Google in form-action, clicking "Sign in with Google" silently does nothing.
        var response = await _client.GetAsync("/Account/Login");

        var csp = response.Headers.GetValues("Content-Security-Policy").Single();
        var formAction = csp.Split(';').Select(d => d.Trim()).Single(d => d.StartsWith("form-action", StringComparison.Ordinal));
        formAction.ShouldContain("'self'");
        formAction.ShouldContain("https://accounts.google.com");
    }

    [GeneratedRegex("name=\"__RequestVerificationToken\" type=\"hidden\" value=\"([^\"]+)\"")]
    private static partial Regex AntiforgeryTokenRegex();
}
