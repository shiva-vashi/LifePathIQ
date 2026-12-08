using LiPi.BL.Finance;
using LiPi.Dto.Finance;
using Shouldly;

namespace LiPi.BL.Tests;

public sealed class CompoundGrowthCalculatorTests
{
    private static readonly CompoundGrowthCalculator _calculator = new();

    [Fact]
    public void Calculate_Produces_Full_Result_For_Default_Inputs()
    {
        var model = new CompoundGrowthViewModel();

        var result = _calculator.Calculate(model);

        result.InitialInvestment.ShouldBe(10_000m);
        result.TargetAmount.ShouldBe(1_000_000m);
        result.BeforeAfter.Rows.ShouldNotBeEmpty();
        result.FreeMoneyTable.ShouldNotBeEmpty();
        result.ProjectionUserContributions.ShouldNotBeEmpty();
        result.Projection1kContributions.ShouldNotBeEmpty();
        result.DoublingTimeline.ShouldNotBeNull();
        result.CrossoverTable.ShouldNotBeEmpty();
        result.RuleOf72Years.ShouldBe(9m); // 72 / 8
        result.AnnualContributions.ShouldBe(result.MonthlyContribution * 12);
    }

    [Fact]
    public void Calculate_Clamps_Invalid_Inputs_To_Safe_Defaults()
    {
        var model = new CompoundGrowthViewModel
        {
            InitialInvestmentDisplay = -5m,
            InitialInvestmentMultiplier = 1,
            TargetAmountDisplay = 0m,
            TargetAmountMultiplier = 1,
            MonthlyContributionDisplay = -1m,
            MonthlyContributionMultiplier = 1,
            AnnualReturnPercent = -3m,
            ProjectionYears = -10
        };

        var result = _calculator.Calculate(model);

        result.InitialInvestment.ShouldBe(0m);
        result.TargetAmount.ShouldBe(1_000_000m);
        result.MonthlyContribution.ShouldBe(0m);
        result.AnnualReturnPercent.ShouldBe(0m);
        result.ProjectionYears.ShouldBe(30);
        result.RuleOf72Years.ShouldBe(0m); // return percent is 0 -> else branch
    }
}
