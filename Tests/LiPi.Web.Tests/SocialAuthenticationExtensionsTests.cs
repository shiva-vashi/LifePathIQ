using System.Security.Claims;
using LiPi.Web.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;

namespace LiPi.Web.Tests;

public sealed class SocialAuthenticationExtensionsTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void ParseAllowedEmails_NullOrBlank_ReturnsEmptySet(string? value)
    {
        SocialAuthenticationExtensions.ParseAllowedEmails(value).ShouldBeEmpty();
    }

    [Fact]
    public void ParseAllowedEmails_MixedSeparatorsAndWhitespace_ReturnsTrimmedEntries()
    {
        // Act
        var result = SocialAuthenticationExtensions.ParseAllowedEmails(" a@x.com ,b@y.com; c@z.com,, ");

        // Assert
        result.Count.ShouldBe(3);
        result.ShouldContain("a@x.com");
        result.ShouldContain("b@y.com");
        result.ShouldContain("c@z.com");
    }

    [Fact]
    public void IsAllowedEmail_EmailOnList_DifferentCase_ReturnsTrue()
    {
        // Arrange
        var allowed = SocialAuthenticationExtensions.ParseAllowedEmails("owner@example.com");
        var user = UserWithEmail("Owner@Example.COM");

        // Act + Assert
        SocialAuthenticationExtensions.IsAllowedEmail(user, allowed).ShouldBeTrue();
    }

    [Fact]
    public void IsAllowedEmail_EmailNotOnList_ReturnsFalse()
    {
        // Arrange
        var allowed = SocialAuthenticationExtensions.ParseAllowedEmails("owner@example.com");
        var user = UserWithEmail("stranger@example.com");

        // Act + Assert
        SocialAuthenticationExtensions.IsAllowedEmail(user, allowed).ShouldBeFalse();
    }

    [Fact]
    public void IsAllowedEmail_EmptyAllowlist_ReturnsFalse()
    {
        // Arrange
        var allowed = SocialAuthenticationExtensions.ParseAllowedEmails(null);
        var user = UserWithEmail("owner@example.com");

        // Act + Assert
        SocialAuthenticationExtensions.IsAllowedEmail(user, allowed).ShouldBeFalse();
    }

    [Fact]
    public void IsAllowedEmail_UserWithoutEmailClaim_ReturnsFalse()
    {
        // Arrange
        var allowed = SocialAuthenticationExtensions.ParseAllowedEmails("owner@example.com");
        var user = new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.Name, "No Email")], "Test"));

        // Act + Assert
        SocialAuthenticationExtensions.IsAllowedEmail(user, allowed).ShouldBeFalse();
    }

    [Theory]
    [InlineData("gita.only@example.com", true, false)]
    [InlineData("portfolio.only@example.com", false, true)]
    [InlineData("both@example.com", true, true)]
    [InlineData("stranger@example.com", false, false)]
    public async Task Policies_UseSeparateAllowlists(string email, bool expectGita, bool expectPortfolio)
    {
        // Arrange: real authorization service with the registered policies
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["LIPI_GITA_ALLOWED_EMAILS"] = "gita.only@example.com, both@example.com",
                ["LIPI_PORTFOLIO_ALLOWED_EMAILS"] = "portfolio.only@example.com; both@example.com"
            })
            .Build();
        using var provider = new ServiceCollection()
            .AddLogging()
            .AddLiPiSocialAuthentication(config)
            .BuildServiceProvider();
        var authorization = provider.GetRequiredService<IAuthorizationService>();
        var user = UserWithEmail(email);

        // Act
        var gita = await authorization.AuthorizeAsync(user, SocialAuthenticationExtensions.GitaAccessPolicy);
        var portfolio = await authorization.AuthorizeAsync(user, SocialAuthenticationExtensions.PortfolioAccessPolicy);

        // Assert
        gita.Succeeded.ShouldBe(expectGita);
        portfolio.Succeeded.ShouldBe(expectPortfolio);
    }

    [Fact]
    public async Task GitaPolicy_EmptyAllowlist_DeniesEveryone()
    {
        // Arrange
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["LIPI_PORTFOLIO_ALLOWED_EMAILS"] = "owner@example.com" })
            .Build();
        using var provider = new ServiceCollection()
            .AddLogging()
            .AddLiPiSocialAuthentication(config)
            .BuildServiceProvider();
        var authorization = provider.GetRequiredService<IAuthorizationService>();

        // Act
        var result = await authorization.AuthorizeAsync(UserWithEmail("owner@example.com"), SocialAuthenticationExtensions.GitaAccessPolicy);

        // Assert
        result.Succeeded.ShouldBeFalse();
    }

    private static ClaimsPrincipal UserWithEmail(string email)
    {
        return new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.Email, email)], "Test"));
    }
}
