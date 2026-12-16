namespace LiPi.BL.Finance;

public sealed record CompoundGrowthInput
{
    public decimal InitialInvestment { get; init; } = 10_000m;
    public decimal TargetAmount { get; init; } = 1_000_000m;
    public decimal MonthlyContribution { get; init; } = 1_000m;
    public decimal AnnualReturnPercent { get; init; } = 8m;
    public int ProjectionYears { get; init; } = 30;
}
