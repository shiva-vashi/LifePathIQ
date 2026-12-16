using System.Security.Claims;
using LiPi.BL.Devotional;
using LiPi.BL.Finance;
using LiPi.BL.Mortgage;
using LiPi.BL.Portfolio;
using LiPi.Dto.Devotional;
using LiPi.Dto.Finance;
using LiPi.Dto.Mortgage;
using LiPi.Dto.Portfolio;
using LiPi.Dto.Weather;
using LiPi.Sa.Portfolio;
using LiPi.Sa.Weather;
using LiPi.Web.Controllers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Moq;
using Shouldly;

namespace LiPi.Web.Tests;

public sealed class ControllerTests
{
    [Fact]
    public void CompoundGrowth_Get_Returns_Empty_Model()
    {
        var calc = new Mock<ICompoundGrowthEngine>();
        var controller = new CompoundGrowthController(calc.Object);

        var view = controller.Index().ShouldBeOfType<ViewResult>();

        view.Model.ShouldBeOfType<CompoundGrowthViewModel>();
    }

    [Fact]
    public void CompoundGrowth_Post_Returns_Calculated_Result()
    {
        var calc = new Mock<ICompoundGrowthEngine>();
        var expected = new CompoundGrowthResult
        {
            InitialInvestment = 12_000m,
            TargetAmount = 2_000_000m,
            MonthlyContribution = 2_500m
        };
        calc.Setup(c => c.Calculate(It.IsAny<CompoundGrowthInput>())).Returns(expected);
        var controller = new CompoundGrowthController(calc.Object);
        var input = new CompoundGrowthViewModel
        {
            InitialInvestmentDisplay = 12m,
            InitialInvestmentMultiplier = 1_000,
            TargetAmountDisplay = 2m,
            TargetAmountMultiplier = 1_000_000,
            MonthlyContributionDisplay = 2_500m,
            MonthlyContributionMultiplier = 1
        };

        var view = controller.Index(input).ShouldBeOfType<ViewResult>();

        var model = view.Model.ShouldBeOfType<CompoundGrowthViewModel>();
        model.InitialInvestment.ShouldBe(expected.InitialInvestment);
        model.TargetAmount.ShouldBe(expected.TargetAmount);
        model.MonthlyContribution.ShouldBe(expected.MonthlyContribution);
        model.InitialInvestmentDisplay.ShouldBe(input.InitialInvestmentDisplay);
        model.InitialInvestmentMultiplier.ShouldBe(input.InitialInvestmentMultiplier);
        model.TargetAmountDisplay.ShouldBe(input.TargetAmountDisplay);
        model.TargetAmountMultiplier.ShouldBe(input.TargetAmountMultiplier);
        model.MonthlyContributionDisplay.ShouldBe(input.MonthlyContributionDisplay);
        model.MonthlyContributionMultiplier.ShouldBe(input.MonthlyContributionMultiplier);
        calc.Verify(c => c.Calculate(It.Is<CompoundGrowthInput>(value =>
            value.InitialInvestment == expected.InitialInvestment &&
            value.TargetAmount == expected.TargetAmount &&
            value.MonthlyContribution == expected.MonthlyContribution)), Times.Once);
    }

    [Fact]
    public void CompoundGrowthGuide_Get_And_Post()
    {
        var calc = new Mock<ICompoundGrowthGuideCalculator>();
        var expected = new CompoundGrowthGuideViewModel();
        calc.Setup(c => c.Calculate(It.IsAny<CompoundGrowthGuideViewModel>())).Returns(expected);
        var controller = new CompoundGrowthGuideController(calc.Object);

        controller.Index().ShouldBeOfType<ViewResult>().Model.ShouldBeOfType<CompoundGrowthGuideViewModel>();
        controller.Index(new CompoundGrowthGuideViewModel()).ShouldBeOfType<ViewResult>().Model.ShouldBeSameAs(expected);
    }

    [Fact]
    public void Mortgage_Get_And_Post()
    {
        var calc = new Mock<IAmortizationCalculator>();
        var expected = new MortgageViewModel();
        calc.Setup(c => c.Calculate(It.IsAny<MortgageViewModel>())).Returns(expected);
        var controller = new MortgageController(calc.Object);

        controller.Index().ShouldBeOfType<ViewResult>().Model.ShouldBeOfType<MortgageViewModel>();
        controller.Index(new MortgageViewModel()).ShouldBeOfType<ViewResult>().Model.ShouldBeSameAs(expected);
    }

    [Fact]
    public async Task Weather_Get_And_Post_Paths()
    {
        var service = new Mock<IWeatherService>();
        var expected = new WeatherViewModel();
        service.Setup(s => s.GetWeatherByZipCodeAsync("12345")).ReturnsAsync(expected);
        var controller = new WeatherController(service.Object);

        controller.Index().ShouldBeOfType<ViewResult>().Model.ShouldBeOfType<WeatherViewModel>();

        // Blank zip -> validation error, no service call
        var blank = (await controller.Index("")).ShouldBeOfType<ViewResult>();
        ((WeatherViewModel)blank.Model!).ErrorMessage.ShouldNotBeNullOrEmpty();

        var ok = (await controller.Index("12345")).ShouldBeOfType<ViewResult>();
        ok.Model.ShouldBeSameAs(expected);
    }

    [Fact]
    public async Task PortfolioAnalyser_Handles_Error_And_Success()
    {
        var service = new Mock<IPortfolioAnalyserService>();
        var processor = new Mock<IPortfolioInputProcessor>();
        var controller = new PortfolioAnalyserController(service.Object, processor.Object);

        controller.Index().ShouldBeOfType<ViewResult>().Model.ShouldBeOfType<PortfolioAnalyserViewModel>();

        // Error path
        processor.Setup(p => p.ProcessInput(It.IsAny<List<string>>(), It.IsAny<List<decimal>>()))
                 .Returns(([], "bad input"));
        var errView = (await controller.Index(["AAPL"], [100m])).ShouldBeOfType<ViewResult>();
        ((PortfolioAnalyserViewModel)errView.Model!).ErrorMessage.ShouldBe("bad input");

        // Success path
        var holdings = new List<StockHolding> { new() { Ticker = "AAPL", WeightPercent = 100m } };
        processor.Setup(p => p.ProcessInput(It.IsAny<List<string>>(), It.IsAny<List<decimal>>()))
                 .Returns((holdings, null));
        var expected = new PortfolioAnalyserViewModel();
        service.Setup(s => s.AnalysePortfolioAsync(holdings, 10, true)).ReturnsAsync(expected);
        var okView = (await controller.Index(["AAPL"], [100m])).ShouldBeOfType<ViewResult>();
        okView.Model.ShouldBeSameAs(expected);
    }

    [Fact]
    public async Task PortfolioCharting_Validation_And_Success()
    {
        var service = new Mock<IPortfolioChartingService>();
        var controller = new PortfolioChartingController(service.Object);

        controller.Index().ShouldBeOfType<ViewResult>().Model.ShouldBeOfType<PortfolioChartingViewModel>();

        // Empty tickers -> error
        var err1 = (await controller.Index([], [], ["SPY"], 5)).ShouldBeOfType<ViewResult>();
        ((PortfolioChartingViewModel)err1.Model!).ErrorMessage.ShouldNotBeNullOrEmpty();

        // Mismatched counts -> error
        var err2 = (await controller.Index(["AAPL", "MSFT"], [100m], ["SPY"], 5)).ShouldBeOfType<ViewResult>();
        ((PortfolioChartingViewModel)err2.Model!).ErrorMessage.ShouldNotBeNullOrEmpty();

        // Success
        var expected = new PortfolioChartingViewModel();
        service.Setup(s => s.GetChartDataAsync(It.IsAny<List<string>>(), It.IsAny<List<decimal>>(), It.IsAny<List<string>>(), It.IsAny<int>()))
               .ReturnsAsync(expected);
        var ok = (await controller.Index(["AAPL"], [100m], ["SPY"], 5)).ShouldBeOfType<ViewResult>();
        ok.Model.ShouldBeSameAs(expected);
    }

    [Fact]
    public async Task Devotional_BhagavadGita_And_AddComment_Redirect()
    {
        var gita = new Mock<IGitaService>();
        gita.Setup(g => g.GetChapterAsync(1)).ReturnsAsync(new GitaChapterViewModel());
        gita.Setup(g => g.AddCommentAsync("v1", "Signed In User", "c")).ReturnsAsync(new AddCommentResult { Success = true });
        var controller = new DevotionalController(gita.Object)
        {
            ControllerContext = ControllerTestHelper.EmptyContext(SignedInContext("Signed In User"))
        };

        (await controller.BhagavadGita(1)).ShouldBeOfType<ViewResult>().Model.ShouldBeOfType<GitaChapterViewModel>();

        // Non-AJAX -> redirect back to BhagavadGita
        var redirect = (await controller.AddComment("v1", "c", 1)).ShouldBeOfType<RedirectToActionResult>();
        redirect.ActionName.ShouldBe("BhagavadGita");
    }

    [Fact]
    public async Task Devotional_AddComment_SignedInUser_UsesAccountNameAsAuthor()
    {
        // Arrange
        var gita = new Mock<IGitaService>();
        gita.Setup(g => g.AddCommentAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
            .ReturnsAsync(new AddCommentResult { Success = true });
        var controller = new DevotionalController(gita.Object)
        {
            ControllerContext = ControllerTestHelper.EmptyContext(SignedInContext("Priya Sharma"))
        };

        // Act
        await controller.AddComment("2.47", "Nice verse", 2);

        // Assert
        gita.Verify(g => g.AddCommentAsync("2.47", "Priya Sharma", "Nice verse"), Times.Once);
    }

    [Fact]
    public async Task Devotional_AddComment_UserWithoutName_PassesEmptyAuthorSoServiceRejectsIt()
    {
        // Arrange
        var gita = new Mock<IGitaService>();
        gita.Setup(g => g.AddCommentAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
            .ReturnsAsync(new AddCommentResult { Success = false });
        var controller = new DevotionalController(gita.Object)
        {
            ControllerContext = ControllerTestHelper.EmptyContext()
        };

        // Act
        var result = await controller.AddComment("2.47", "Nice verse", 2);

        // Assert
        gita.Verify(g => g.AddCommentAsync("2.47", string.Empty, "Nice verse"), Times.Once);
        result.ShouldBeOfType<RedirectToActionResult>().ActionName.ShouldBe("BhagavadGita");
    }

    [Fact]
    public async Task Devotional_AddComment_AjaxFailure_ReturnsJsonErrorInsteadOfRedirect()
    {
        // Arrange
        var gita = new Mock<IGitaService>();
        gita.Setup(g => g.AddCommentAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
            .ReturnsAsync(new AddCommentResult { Success = false, ErrorMessage = "Comments are unavailable right now." });
        var httpContext = SignedInContext("Priya Sharma");
        httpContext.Request.Headers.XRequestedWith = "XMLHttpRequest";
        var controller = new DevotionalController(gita.Object)
        {
            ControllerContext = ControllerTestHelper.EmptyContext(httpContext)
        };

        // Act
        var result = await controller.AddComment("2.47", "Nice verse", 2);

        // Assert
        var json = result.ShouldBeOfType<JsonResult>();
        var payload = System.Text.Json.JsonSerializer.Serialize(json.Value);
        payload.ShouldContain("\"success\":false");
        payload.ShouldContain("Comments are unavailable right now.");
    }

    private static DefaultHttpContext SignedInContext(string name)
    {
        var identity = new ClaimsIdentity([new Claim(ClaimTypes.Name, name)], "Test");
        return new DefaultHttpContext { User = new ClaimsPrincipal(identity) };
    }
}
