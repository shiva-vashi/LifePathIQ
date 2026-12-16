using LiPi.Dto.Finance;

namespace LiPi.BL.Finance;

public sealed class CompoundGrowthCalculator : ICompoundGrowthCalculator
{
    private readonly CompoundGrowthEngine _engine = new();

    public CompoundGrowthViewModel Calculate(CompoundGrowthViewModel model)
    {
        var result = _engine.Calculate(new CompoundGrowthInput
        {
            InitialInvestment = model.InitialInvestmentDisplay * model.InitialInvestmentMultiplier,
            TargetAmount = model.TargetAmountDisplay * model.TargetAmountMultiplier,
            MonthlyContribution = model.MonthlyContributionDisplay * model.MonthlyContributionMultiplier,
            AnnualReturnPercent = model.AnnualReturnPercent,
            ProjectionYears = model.ProjectionYears
        });

        model.InitialInvestment = result.InitialInvestment;
        model.TargetAmount = result.TargetAmount;
        model.MonthlyContribution = result.MonthlyContribution;
        model.AnnualReturnPercent = result.AnnualReturnPercent;
        model.ProjectionYears = result.ProjectionYears;
        model.BeforeAfter = new BeforeAfterComparison
        {
            Rows = result.BeforeAfter.Rows.Select(row => new BeforeAfterRow
            {
                FromLabel = row.FromLabel,
                ToLabel = row.ToLabel,
                Years = row.Years,
                CumulativeYears = row.CumulativeYears,
                Insight = row.Insight,
                IsAfterInitial = row.IsAfterInitial
            }).ToList()
        };
        model.FreeMoneyTable = result.FreeMoneyTable.Select(row => new FreeMoneyRow
        {
            Year = row.Year,
            Balance = row.Balance,
            AnnualInterest = row.AnnualInterest,
            MonthlyEquivalent = row.MonthlyEquivalent
        }).ToList();
        model.ProjectionNoContributions = MapProjectionRows(result.ProjectionNoContributions);
        model.ProjectionUserContributions = MapProjectionRows(result.ProjectionUserContributions);
        model.Projection1kContributions = MapProjectionRows(result.Projection1kContributions);
        model.Projection2kContributions = MapProjectionRows(result.Projection2kContributions);
        model.MilestoneTimeline = result.MilestoneTimeline.Select(row => new MilestoneRow
        {
            Label = row.Label,
            Amount = row.Amount,
            YearsFromStart = row.YearsFromStart,
            YearsFromPrevious = row.YearsFromPrevious
        }).ToList();
        model.DoublingTimeline = result.DoublingTimeline.Select(row => new DoublingRow
        {
            DoublingNumber = row.DoublingNumber,
            Amount = row.Amount,
            Year = row.Year,
            YearsToDouble = row.YearsToDouble
        }).ToList();
        model.CrossoverTable = result.CrossoverTable.Select(row => new CrossoverRow
        {
            Year = row.Year,
            AnnualContributions = row.AnnualContributions,
            AnnualGrowth = row.AnnualGrowth,
            GrowthExceedsContributions = row.GrowthExceedsContributions
        }).ToList();
        model.CrossoverYear = result.CrossoverYear;
        model.FinalBalance = result.FinalBalance;
        model.TotalContributions = result.TotalContributions;
        model.TotalGrowth = result.TotalGrowth;
        model.RuleOf72Years = result.RuleOf72Years;
        model.AnnualContributions = result.AnnualContributions;

        return model;
    }

    private static List<ProjectionYearRow> MapProjectionRows(IEnumerable<ProjectionYearResult> rows)
    {
        return rows.Select(row => new ProjectionYearRow
        {
            Year = row.Year,
            Balance = row.Balance,
            TotalGrowth = row.TotalGrowth,
            TotalContributions = row.TotalContributions
        }).ToList();
    }
}
