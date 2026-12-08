using LiPi.Dto.Finance;

namespace LiPi.BL.Finance;

public sealed class CompoundGrowthCalculator : ICompoundGrowthCalculator
{
    public CompoundGrowthViewModel Calculate(CompoundGrowthViewModel model)
    {
        // Resolve display values into actual values
        model.InitialInvestment = model.InitialInvestmentDisplay * model.InitialInvestmentMultiplier;
        model.TargetAmount = model.TargetAmountDisplay * model.TargetAmountMultiplier;
        model.MonthlyContribution = model.MonthlyContributionDisplay * model.MonthlyContributionMultiplier;

        // Guard against invalid inputs
        if (model.InitialInvestment < 0) { model.InitialInvestment = 0; }
        if (model.TargetAmount <= 0) { model.TargetAmount = 1_000_000m; }
        if (model.MonthlyContribution < 0) { model.MonthlyContribution = 0; }
        if (model.AnnualReturnPercent < 0) { model.AnnualReturnPercent = 0; }
        if (model.ProjectionYears <= 0) { model.ProjectionYears = 30; }

        var rate = model.AnnualReturnPercent / 100m;
        var monthlyRate = rate / 12m;

        // Before vs After
        model.BeforeAfter = CalculateBeforeAfter(model.InitialInvestment, model.TargetAmount, model.MonthlyContribution, monthlyRate);

        // Monthly "Free Money" table
        model.FreeMoneyTable = CalculateFreeMoney(model.InitialInvestment, rate);

        // Projections: 4 scenarios
        model.ProjectionNoContributions = CalculateProjection(model.InitialInvestment, 0m, monthlyRate, model.ProjectionYears);
        model.ProjectionUserContributions = CalculateProjection(model.InitialInvestment, model.MonthlyContribution, monthlyRate, model.ProjectionYears);
        model.Projection1kContributions = CalculateProjection(model.InitialInvestment, 1_000m, monthlyRate, model.ProjectionYears);
        model.Projection2kContributions = CalculateProjection(model.InitialInvestment, 2_000m, monthlyRate, model.ProjectionYears);

        // Time Between Milestones (using user's target)
        model.MilestoneTimeline = CalculateMilestoneTimeline(model.InitialInvestment, model.TargetAmount, model.MonthlyContribution, monthlyRate, model.ProjectionYears);

        // Rule of 72: Doubling Timeline
        model.DoublingTimeline = CalculateDoublingTimeline(model.InitialInvestment, model.MonthlyContribution, monthlyRate, model.ProjectionYears);

        // Crossover Analysis
        model.CrossoverTable = CalculateCrossover(model.InitialInvestment, model.MonthlyContribution, monthlyRate, model.ProjectionYears);
        model.CrossoverYear = model.CrossoverTable.FirstOrDefault(r => r.GrowthExceedsContributions)?.Year;

        // Summary from the 1k contribution projection
        var lastRow = model.Projection1kContributions.LastOrDefault();
        if (lastRow != null)
        {
            model.FinalBalance = lastRow.Balance;
            model.TotalContributions = lastRow.TotalContributions + model.InitialInvestment;
            model.TotalGrowth = lastRow.TotalGrowth;
        }

        // Pre-computed display values
        model.RuleOf72Years = model.AnnualReturnPercent > 0
            ? Math.Round(72m / model.AnnualReturnPercent, 1)
            : 0;
        model.AnnualContributions = model.MonthlyContribution * 12;

        return model;
    }

    private static List<decimal> GenerateMilestoneTargets(decimal initial, decimal target)
    {
        var targets = new List<decimal>();

        if (target <= initial)
        {
            return targets;
        }

        // If starting below $100K, first milestone is always $100K
        if (initial < 100_000m && target >= 100_000m)
        {
            targets.Add(100_000m);
        }

        // After $100K: step size = target / 10, milestones at each multiple of step
        var rangeStart = Math.Max(initial, 100_000m);
        if (rangeStart < target)
        {
            var stepSize = RoundToNiceNumber(target / 10m);
            if (stepSize <= 0)
            {
                stepSize = target / 10m;
            }

            // Generate milestones at multiples of stepSize
            var current = stepSize;
            while (current <= target)
            {
                if (current > rangeStart && (targets.Count == 0 || current > targets.Last()))
                {
                    targets.Add(current);
                }

                current += stepSize;
            }
        }

        // Ensure final target is included
        var roundedTarget = RoundToNiceNumber(target);
        if (targets.Count == 0 || targets.Last() != roundedTarget)
        {
            targets.Add(roundedTarget);
        }

        return targets;
    }

    private static decimal RoundToNiceNumber(decimal value)
    {
        return value switch
        {
            < 10_000m => Math.Round(value / 1_000m) * 1_000m,
            < 100_000m => Math.Round(value / 10_000m) * 10_000m,
            < 1_000_000m => Math.Round(value / 50_000m) * 50_000m,
            < 10_000_000m => Math.Round(value / 500_000m) * 500_000m,
            _ => Math.Round(value / 1_000_000m) * 1_000_000m
        };
    }

    private static BeforeAfterComparison CalculateBeforeAfter(decimal initialInvestment, decimal targetAmount, decimal monthlyContribution, decimal monthlyRate)
    {
        var relevantTargets = GenerateMilestoneTargets(initialInvestment, targetAmount);

        var rows = new List<BeforeAfterRow>();
        var previousAmount = initialInvestment;
        var isFirst = true;
        var cumulativeYears = 0m;

        foreach (var target in relevantTargets)
        {
            var years = YearsToTarget(previousAmount, monthlyContribution, monthlyRate, target, 80);
            cumulativeYears += years;
            var insight = isFirst
                ? "First milestone — compounding is building"
                : years < rows.Last().Years
                    ? "Faster than the previous stretch!"
                    : "Larger gap but compounding helps";

            rows.Add(new BeforeAfterRow
            {
                FromLabel = FormatCurrency(previousAmount),
                ToLabel = FormatCurrency(target),
                Years = years,
                CumulativeYears = cumulativeYears,
                Insight = insight,
                IsAfterInitial = !isFirst
            });

            previousAmount = target;
            isFirst = false;
        }

        return new BeforeAfterComparison { Rows = rows };
    }

    private static List<FreeMoneyRow> CalculateFreeMoney(decimal initial, decimal annualRate)
    {
        var rows = new List<FreeMoneyRow>();
        var balance = initial;

        foreach (var year in new[] { 1, 3, 5, 10, 15, 20, 25, 30 })
        {
            balance = initial * (decimal)Math.Pow((double)(1 + annualRate), year);
            var annualInterest = balance * annualRate;
            rows.Add(new FreeMoneyRow
            {
                Year = year,
                Balance = Math.Round(balance, 0),
                AnnualInterest = Math.Round(annualInterest, 0),
                MonthlyEquivalent = Math.Round(annualInterest / 12, 0)
            });
        }

        return rows;
    }

    private static List<ProjectionYearRow> CalculateProjection(decimal initial, decimal monthlyContribution, decimal monthlyRate, int years)
    {
        var rows = new List<ProjectionYearRow>();
        var balance = initial;
        var totalContributions = 0m;

        for (var year = 1; year <= years; year++)
        {
            for (var month = 1; month <= 12; month++)
            {
                balance += balance * monthlyRate + monthlyContribution;
                totalContributions += monthlyContribution;
            }

            rows.Add(new ProjectionYearRow
            {
                Year = year,
                Balance = Math.Round(balance, 0),
                TotalContributions = Math.Round(totalContributions, 0),
                TotalGrowth = Math.Round(balance - initial - totalContributions, 0)
            });
        }

        return rows;
    }

    private static List<MilestoneRow> CalculateMilestoneTimeline(decimal initial, decimal target, decimal monthlyContribution, decimal monthlyRate, int maxYears)
    {
        var milestoneAmounts = GenerateMilestoneTargets(initial, target);
        var rows = new List<MilestoneRow>();
        var balance = initial;
        var milestoneIndex = 0;
        var previousYear = 0;

        for (var year = 1; year <= maxYears; year++)
        {
            for (var month = 1; month <= 12; month++)
            {
                balance += balance * monthlyRate + monthlyContribution;
            }

            while (milestoneIndex < milestoneAmounts.Count && balance >= milestoneAmounts[milestoneIndex])
            {
                rows.Add(new MilestoneRow
                {
                    Label = FormatCurrency(milestoneAmounts[milestoneIndex]),
                    Amount = milestoneAmounts[milestoneIndex],
                    YearsFromStart = year,
                    YearsFromPrevious = year - previousYear
                });
                previousYear = year;
                milestoneIndex++;
            }
        }

        return rows;
    }

    private static List<DoublingRow> CalculateDoublingTimeline(decimal initial, decimal monthlyContribution, decimal monthlyRate, int maxYears)
    {
        var rows = new List<DoublingRow>();
        if (initial <= 0)
        {
            return rows;
        }

        var balance = initial;
        var target = initial * 2;
        var doublingNumber = 1;
        var previousYear = 0;

        for (var year = 1; year <= maxYears; year++)
        {
            for (var month = 1; month <= 12; month++)
            {
                balance += balance * monthlyRate + monthlyContribution;
            }

            while (balance >= target && doublingNumber <= 5)
            {
                rows.Add(new DoublingRow
                {
                    DoublingNumber = doublingNumber,
                    Amount = Math.Round(target, 0),
                    Year = year,
                    YearsToDouble = year - previousYear
                });
                previousYear = year;
                target *= 2;
                doublingNumber++;
            }
        }

        return rows;
    }

    private static List<CrossoverRow> CalculateCrossover(decimal initial, decimal monthlyContribution, decimal monthlyRate, int maxYears)
    {
        var rows = new List<CrossoverRow>();
        var balance = initial;
        var annualContributions = monthlyContribution * 12;

        for (var year = 1; year <= maxYears; year++)
        {
            var yearGrowth = 0m;

            for (var month = 1; month <= 12; month++)
            {
                var interest = balance * monthlyRate;
                yearGrowth += interest;
                balance += interest + monthlyContribution;
            }

            rows.Add(new CrossoverRow
            {
                Year = year,
                AnnualContributions = Math.Round(annualContributions, 0),
                AnnualGrowth = Math.Round(yearGrowth, 0),
                GrowthExceedsContributions = yearGrowth > annualContributions
            });
        }

        return rows;
    }

    private static decimal YearsToTarget(decimal start, decimal monthlyContribution, decimal monthlyRate, decimal target, int maxYears)
    {
        var balance = start;
        for (var month = 1; month <= maxYears * 12; month++)
        {
            balance += balance * monthlyRate + monthlyContribution;
            if (balance >= target)
            {
                return Math.Round(month / 12m, 1);
            }
        }

        return maxYears;
    }

    private static string FormatCurrency(decimal amount)
    {
        return amount switch
        {
            >= 1_000_000m => $"${amount / 1_000_000m:0.#}M",
            >= 1_000m => $"${amount / 1_000m:0.#}K",
            _ => $"${amount:N0}"
        };
    }
}
