using LiPi.Dto.Errors;
using LiPi.Web.Controllers;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using Moq;
using Shouldly;

namespace LiPi.Web.Tests;

public sealed class HomeAndAccountControllerTests
{
    [Fact]
    public void Home_Index_Privacy_Return_Views()
    {
        var controller = new HomeController
        {
            ControllerContext = ControllerTestHelper.EmptyContext()
        };

        controller.Index().ShouldBeOfType<ViewResult>();
        controller.Privacy().ShouldBeOfType<ViewResult>();
    }

    [Fact]
    public void Home_Error_Sets_RequestId()
    {
        var controller = new HomeController
        {
            ControllerContext = ControllerTestHelper.EmptyContext()
        };

        var view = controller.Error().ShouldBeOfType<ViewResult>();
        view.Model.ShouldBeOfType<ErrorViewModel>().RequestId.ShouldNotBeNull();
    }

    [Fact]
    public void Home_PageNotFound_Sets_404()
    {
        var httpContext = new DefaultHttpContext();
        var controller = new HomeController
        {
            ControllerContext = ControllerTestHelper.EmptyContext(httpContext)
        };

        controller.PageNotFound().ShouldBeOfType<ViewResult>();
        httpContext.Response.StatusCode.ShouldBe(404);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Account_Login_Get_SetsReturnUrlAndGoogleEnabledFlag(bool googleConfigured)
    {
        // Arrange
        var controller = CreateAccountController(googleConfigured);

        // Act
        var result = await controller.Login("/back");

        // Assert
        result.ShouldBeOfType<ViewResult>();
        controller.ViewData["ReturnUrl"].ShouldBe("/back");
        controller.ViewData["GoogleEnabled"].ShouldBe(googleConfigured);
    }

    [Fact]
    public async Task Account_ExternalLogin_LocalReturnUrl_ChallengesGoogleWithThatUrl()
    {
        // Arrange
        var controller = CreateAccountController(googleConfigured: true);

        // Act
        var result = await controller.ExternalLogin("/PortfolioAnalyser");

        // Assert
        var challenge = result.ShouldBeOfType<ChallengeResult>();
        challenge.AuthenticationSchemes.ShouldBe([GoogleDefaults.AuthenticationScheme]);
        challenge.Properties!.RedirectUri.ShouldBe("/PortfolioAnalyser");
    }

    [Theory]
    [InlineData("https://evil.example.com/steal")]
    [InlineData("//evil.example.com")]
    [InlineData(null)]
    [InlineData("")]
    public async Task Account_ExternalLogin_NonLocalOrMissingReturnUrl_RedirectsToSiteRoot(string? returnUrl)
    {
        // Arrange
        var controller = CreateAccountController(googleConfigured: true);

        // Act
        var result = await controller.ExternalLogin(returnUrl);

        // Assert
        result.ShouldBeOfType<ChallengeResult>().Properties!.RedirectUri.ShouldBe("/");
    }

    [Fact]
    public async Task Account_ExternalLogin_GoogleNotConfigured_RedirectsBackToLogin()
    {
        // Arrange
        var controller = CreateAccountController(googleConfigured: false);

        // Act
        var result = await controller.ExternalLogin("/x");

        // Assert
        var redirect = result.ShouldBeOfType<RedirectToActionResult>();
        redirect.ActionName.ShouldBe(nameof(AccountController.Login));
        redirect.RouteValues!["returnUrl"].ShouldBe("/x");
    }

    [Fact]
    public void Account_AccessDenied_ReturnsView()
    {
        // Arrange
        var controller = CreateAccountController(googleConfigured: true);

        // Act + Assert
        controller.AccessDenied().ShouldBeOfType<ViewResult>();
    }

    private static AccountController CreateAccountController(bool googleConfigured)
    {
        var schemes = new Mock<IAuthenticationSchemeProvider>();
        schemes.Setup(s => s.GetSchemeAsync(GoogleDefaults.AuthenticationScheme))
            .ReturnsAsync(googleConfigured
                ? new AuthenticationScheme(GoogleDefaults.AuthenticationScheme, "Google", typeof(GoogleHandler))
                : null);

        var context = ControllerTestHelper.EmptyContext();
        return new AccountController(schemes.Object)
        {
            ControllerContext = context,
            Url = new UrlHelper(context)
        };
    }
}
