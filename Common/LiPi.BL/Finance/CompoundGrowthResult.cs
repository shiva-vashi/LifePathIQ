namespace LiPi.BL.Finance;

public sealed record CompoundGrowthResult
{
    public decimal InitialInvestment { get; init; }
    public decimal TargetAmount { get; init; }
    public decimal MonthlyContribution { get; init; }
    public decimal AnnualReturnPercent { get; init; }
    public int ProjectionYears { get; init; }
    public BeforeAfterComparisonResult BeforeAfter { get; init; } = new([]);
    public IReadOnlyList<FreeMoneyRowResult> FreeMoneyTable { get; init; } = [];
    public IReadOnlyList<ProjectionYearResult> ProjectionNoContributions { get; init; } = [];
    public IReadOnlyList<ProjectionYearResult> ProjectionUserContributions { get; init; } = [];
    public IReadOnlyList<ProjectionYearResult> Projection1kContributions { get; init; } = [];
    public IReadOnlyList<ProjectionYearResult> Projection2kContributions { get; init; } = [];
    public IReadOnlyList<MilestoneResult> MilestoneTimeline { get; init; } = [];
    public IReadOnlyList<DoublingResult> DoublingTimeline { get; init; } = [];
    public IReadOnlyList<CrossoverResult> CrossoverTable { get; init; } = [];
    public int? CrossoverYear { get; init; }
    public decimal FinalBalance { get; init; }
    public decimal TotalContributions { get; init; }
    public decimal TotalGrowth { get; init; }
    public decimal RuleOf72Years { get; init; }
    public decimal AnnualContributions { get; init; }
}

public sealed record BeforeAfterComparisonResult(IReadOnlyList<BeforeAfterRowResult> Rows);

public sealed record BeforeAfterRowResult(
    string FromLabel,
    string ToLabel,
    decimal Years,
    decimal CumulativeYears,
    string Insight,
    bool IsAfterInitial);

public sealed record FreeMoneyRowResult(
    int Year,
    decimal Balance,
    decimal AnnualInterest,
    decimal MonthlyEquivalent);

public sealed record ProjectionYearResult(
    int Year,
    decimal Balance,
    decimal TotalGrowth,
    decimal TotalContributions);

public sealed record MilestoneResult(
    string Label,
    decimal Amount,
    int YearsFromStart,
    int YearsFromPrevious);

public sealed record DoublingResult(
    int DoublingNumber,
    decimal Amount,
    int Year,
    decimal YearsToDouble);

public sealed record CrossoverResult(
    int Year,
    decimal AnnualContributions,
    decimal AnnualGrowth,
    bool GrowthExceedsContributions);
