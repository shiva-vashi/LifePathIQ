using LiPi.BL.Finance;
using LiPi.Dto.Finance;
using Shouldly;

namespace LiPi.BL.Tests;

public sealed class CompoundGrowthCalculatorTests
{
    private static readonly CompoundGrowthEngine _calculator = new();

    [Fact]
    public void Calculate_Produces_Full_Result_For_Default_Inputs()
    {
        var result = _calculator.Calculate(new CompoundGrowthInput());

        result.InitialInvestment.ShouldBe(10_000m);
        result.TargetAmount.ShouldBe(1_000_000m);
        result.BeforeAfter.Rows.ShouldNotBeEmpty();
        result.FreeMoneyTable.ShouldNotBeEmpty();
        result.ProjectionUserContributions.ShouldNotBeEmpty();
        result.Projection1kContributions.ShouldNotBeEmpty();
        result.DoublingTimeline.ShouldNotBeNull();
        result.CrossoverTable.ShouldNotBeEmpty();
        result.RuleOf72Years.ShouldBe(9m);
        result.AnnualContributions.ShouldBe(result.MonthlyContribution * 12);
    }

    [Fact]
    public void Calculate_Clamps_Invalid_Inputs_To_Safe_Defaults()
    {
        var result = _calculator.Calculate(new CompoundGrowthInput
        {
            InitialInvestment = -5m,
            TargetAmount = 0m,
            MonthlyContribution = -1m,
            AnnualReturnPercent = -3m,
            ProjectionYears = -10
        });

        result.InitialInvestment.ShouldBe(0m);
        result.TargetAmount.ShouldBe(1_000_000m);
        result.MonthlyContribution.ShouldBe(0m);
        result.AnnualReturnPercent.ShouldBe(0m);
        result.ProjectionYears.ShouldBe(30);
        result.RuleOf72Years.ShouldBe(0m);
    }

    [Fact]
    public void Calculate_Does_Not_Mutate_Input()
    {
        var input = new CompoundGrowthInput();

        _calculator.Calculate(input);

        input.InitialInvestment.ShouldBe(10_000m);
        input.TargetAmount.ShouldBe(1_000_000m);
        input.MonthlyContribution.ShouldBe(1_000m);
    }

    [Fact]
    public void Legacy_Calculator_Preserves_ViewModel_Contract()
    {
        var model = new CompoundGrowthViewModel();

        var result = new CompoundGrowthCalculator().Calculate(model);

        result.ShouldBeSameAs(model);
        result.InitialInvestment.ShouldBe(10_000m);
        result.TargetAmount.ShouldBe(1_000_000m);
        result.BeforeAfter.Rows.ShouldNotBeEmpty();
        result.Projection1kContributions.ShouldNotBeEmpty();
    }
}
