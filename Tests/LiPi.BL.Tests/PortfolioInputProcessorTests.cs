using LiPi.Dto.Portfolio;
using LiPi.BL.Portfolio;
using Shouldly;

namespace LiPi.BL.Tests;

public sealed class PortfolioInputProcessorTests
{
    private static readonly PortfolioInputProcessor _processor = new();

    [Fact]
    public void ProcessInput_Returns_Error_When_No_Tickers()
    {
        var (holdings, error) = _processor.ProcessInput(null, null);

        holdings.ShouldBeEmpty();
        error.ShouldBe("Please add at least one stock.");
    }

    [Fact]
    public void ProcessInput_Normalizes_Tickers_And_Accepts_Valid_Weights()
    {
        var (holdings, error) = _processor.ProcessInput(
            ["aapl", " msft "],
            [60m, 40m]);

        error.ShouldBeNull();
        holdings.Count.ShouldBe(2);
        holdings[0].Ticker.ShouldBe("AAPL");
        holdings[1].Ticker.ShouldBe("MSFT");
    }

    [Fact]
    public void ProcessInput_Returns_Error_When_Weights_Do_Not_Sum_To_100()
    {
        var (holdings, error) = _processor.ProcessInput(["AAPL", "MSFT"], [50m, 40m]);

        holdings.Count.ShouldBe(2);
        error.ShouldNotBeNull();
        error!.ShouldContain("100%");
    }

    [Fact]
    public void ProcessInput_Skips_Blank_Tickers_And_Defaults_Missing_Weight()
    {
        var (holdings, error) = _processor.ProcessInput(["AAPL", "  "], [100m]);

        holdings.Count.ShouldBe(1);
        holdings[0].WeightPercent.ShouldBe(100m);
        error.ShouldBeNull();
    }
}
