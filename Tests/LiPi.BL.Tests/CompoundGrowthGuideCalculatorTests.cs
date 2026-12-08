using LiPi.BL.Finance;
using LiPi.Dto.Finance;
using Shouldly;

namespace LiPi.BL.Tests;

public sealed class CompoundGrowthGuideCalculatorTests
{
    private static readonly CompoundGrowthGuideCalculator _calculator = new();

    [Fact]
    public void Calculate_Produces_Scenarios_And_Swings()
    {
        var model = new CompoundGrowthGuideViewModel
        {
            PortfolioValue = 100_000m,
            AnnualReturnPercent = 8m
        };

        var result = _calculator.Calculate(model);

        result.Scenarios.Count.ShouldBe(5);
        result.DailySwings.Count.ShouldBe(6);
        result.Scenarios[0].Year30Balance.ShouldBeGreaterThan(result.Scenarios[0].Year5Balance);
        result.DailySwings[0].DailySwing1Pct.ShouldBe(1_000m); // 1% of 100K
        result.Drop10Percent.ShouldBe(10_000m);
        result.Drop5Percent.ShouldBe(5_000m);
        result.MissedGrowth20Years.ShouldNotBeNullOrWhiteSpace();
    }

    [Fact]
    public void Calculate_Handles_Zero_Return()
    {
        var model = new CompoundGrowthGuideViewModel
        {
            PortfolioValue = 50_000m,
            AnnualReturnPercent = 0m
        };

        var result = _calculator.Calculate(model);

        // With no growth, coast scenario stays flat.
        result.Scenarios[0].Year30Balance.ShouldBe(50_000m);
    }
}
