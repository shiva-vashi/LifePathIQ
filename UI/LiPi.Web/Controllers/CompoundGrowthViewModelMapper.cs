using LiPi.BL.Finance;
using LiPi.Dto.Finance;

namespace LiPi.Web.Controllers;

internal static class CompoundGrowthViewModelMapper
{
    public static CompoundGrowthInput ToInput(CompoundGrowthViewModel model)
    {
        return new CompoundGrowthInput
        {
            InitialInvestment = model.InitialInvestmentDisplay * model.InitialInvestmentMultiplier,
            TargetAmount = model.TargetAmountDisplay * model.TargetAmountMultiplier,
            MonthlyContribution = model.MonthlyContributionDisplay * model.MonthlyContributionMultiplier,
            AnnualReturnPercent = model.AnnualReturnPercent,
            ProjectionYears = model.ProjectionYears
        };
    }

    public static CompoundGrowthViewModel ToViewModel(CompoundGrowthResult result, CompoundGrowthViewModel input)
    {
        return new CompoundGrowthViewModel
        {
            InitialInvestmentDisplay = input.InitialInvestmentDisplay,
            InitialInvestmentMultiplier = input.InitialInvestmentMultiplier,
            TargetAmountDisplay = input.TargetAmountDisplay,
            TargetAmountMultiplier = input.TargetAmountMultiplier,
            MonthlyContributionDisplay = input.MonthlyContributionDisplay,
            MonthlyContributionMultiplier = input.MonthlyContributionMultiplier,
            InitialInvestment = result.InitialInvestment,
            TargetAmount = result.TargetAmount,
            MonthlyContribution = result.MonthlyContribution,
            AnnualReturnPercent = result.AnnualReturnPercent,
            ProjectionYears = result.ProjectionYears,
            BeforeAfter = new BeforeAfterComparison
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
            },
            FreeMoneyTable = result.FreeMoneyTable.Select(row => new FreeMoneyRow
            {
                Year = row.Year,
                Balance = row.Balance,
                AnnualInterest = row.AnnualInterest,
                MonthlyEquivalent = row.MonthlyEquivalent
            }).ToList(),
            ProjectionNoContributions = MapProjectionRows(result.ProjectionNoContributions),
            ProjectionUserContributions = MapProjectionRows(result.ProjectionUserContributions),
            Projection1kContributions = MapProjectionRows(result.Projection1kContributions),
            Projection2kContributions = MapProjectionRows(result.Projection2kContributions),
            MilestoneTimeline = result.MilestoneTimeline.Select(row => new MilestoneRow
            {
                Label = row.Label,
                Amount = row.Amount,
                YearsFromStart = row.YearsFromStart,
                YearsFromPrevious = row.YearsFromPrevious
            }).ToList(),
            DoublingTimeline = result.DoublingTimeline.Select(row => new DoublingRow
            {
                DoublingNumber = row.DoublingNumber,
                Amount = row.Amount,
                Year = row.Year,
                YearsToDouble = row.YearsToDouble
            }).ToList(),
            CrossoverTable = result.CrossoverTable.Select(row => new CrossoverRow
            {
                Year = row.Year,
                AnnualContributions = row.AnnualContributions,
                AnnualGrowth = row.AnnualGrowth,
                GrowthExceedsContributions = row.GrowthExceedsContributions
            }).ToList(),
            CrossoverYear = result.CrossoverYear,
            FinalBalance = result.FinalBalance,
            TotalContributions = result.TotalContributions,
            TotalGrowth = result.TotalGrowth,
            RuleOf72Years = result.RuleOf72Years,
            AnnualContributions = result.AnnualContributions
        };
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
