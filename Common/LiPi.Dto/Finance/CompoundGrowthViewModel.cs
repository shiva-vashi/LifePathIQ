namespace LiPi.Dto.Finance;

public sealed class CompoundGrowthViewModel
{
    // Display values (what the user types)
    public decimal InitialInvestmentDisplay { get; set; } = 10m;
    public int InitialInvestmentMultiplier { get; set; } = 1000;

    public decimal TargetAmountDisplay { get; set; } = 1m;
    public int TargetAmountMultiplier { get; set; } = 1000000;

    public decimal MonthlyContributionDisplay { get; set; } = 1m;
    public int MonthlyContributionMultiplier { get; set; } = 1000;

    public decimal AnnualReturnPercent { get; set; } = 8m;
    public int ProjectionYears { get; set; } = 30;

    // Computed actual values (set by BL)
    public decimal InitialInvestment { get; set; }
    public decimal TargetAmount { get; set; }
    public decimal MonthlyContribution { get; set; }

    // Section: Before vs After $100K
    public BeforeAfterComparison BeforeAfter { get; set; } = new();

    // Section: Monthly "Free Money" Equivalent
    public List<FreeMoneyRow> FreeMoneyTable { get; set; } = [];

    // Section: Projections (4 scenarios)
    public List<ProjectionYearRow> ProjectionNoContributions { get; set; } = [];
    public List<ProjectionYearRow> ProjectionUserContributions { get; set; } = [];
    public List<ProjectionYearRow> Projection1kContributions { get; set; } = [];
    public List<ProjectionYearRow> Projection2kContributions { get; set; } = [];

    // Section: Time Between Milestones
    public List<MilestoneRow> MilestoneTimeline { get; set; } = [];

    // Section: Rule of 72 - Doubling Timeline
    public List<DoublingRow> DoublingTimeline { get; set; } = [];

    // Section: Crossover Analysis
    public List<CrossoverRow> CrossoverTable { get; set; } = [];

    public int? CrossoverYear { get; set; }

    // Summary
    public decimal FinalBalance { get; set; }

    public decimal TotalContributions { get; set; }
    public decimal TotalGrowth { get; set; }

    // Pre-computed display values
    public decimal RuleOf72Years { get; set; }
    public decimal AnnualContributions { get; set; }
}

public sealed class BeforeAfterComparison
{
    public List<BeforeAfterRow> Rows { get; set; } = [];
}

public sealed class BeforeAfterRow
{
    public string FromLabel { get; set; } = string.Empty;
    public string ToLabel { get; set; } = string.Empty;
    public decimal Years { get; set; }
    public decimal CumulativeYears { get; set; }
    public string Insight { get; set; } = string.Empty;
    public bool IsAfterInitial { get; set; }
}

public sealed class FreeMoneyRow
{
    public int Year { get; set; }
    public decimal Balance { get; set; }
    public decimal AnnualInterest { get; set; }
    public decimal MonthlyEquivalent { get; set; }
}

public sealed class ProjectionYearRow
{
    public int Year { get; set; }
    public decimal Balance { get; set; }
    public decimal TotalGrowth { get; set; }
    public decimal TotalContributions { get; set; }
}

public sealed class MilestoneRow
{
    public string Label { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public int YearsFromStart { get; set; }
    public int YearsFromPrevious { get; set; }
}

public sealed class DoublingRow
{
    public int DoublingNumber { get; set; }
    public decimal Amount { get; set; }
    public int Year { get; set; }
    public decimal YearsToDouble { get; set; }
}

public sealed class CrossoverRow
{
    public int Year { get; set; }
    public decimal AnnualContributions { get; set; }
    public decimal AnnualGrowth { get; set; }
    public bool GrowthExceedsContributions { get; set; }
}
