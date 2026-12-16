namespace LiPi.BL.Finance;

public sealed class CompoundGrowthEngine : ICompoundGrowthEngine
{
    public CompoundGrowthResult Calculate(CompoundGrowthInput input)
    {
        // Guard against invalid inputs
        var initialInvestment = input.InitialInvestment < 0 ? 0 : input.InitialInvestment;
        var targetAmount = input.TargetAmount <= 0 ? 1_000_000m : input.TargetAmount;
        var monthlyContribution = input.MonthlyContribution < 0 ? 0 : input.MonthlyContribution;
        var annualReturnPercent = input.AnnualReturnPercent < 0 ? 0 : input.AnnualReturnPercent;
        var projectionYears = input.ProjectionYears <= 0 ? 30 : input.ProjectionYears;

        var rate = annualReturnPercent / 100m;
        var monthlyRate = rate / 12m;

        // Before vs After
        var beforeAfter = CalculateBeforeAfter(initialInvestment, targetAmount, monthlyContribution, monthlyRate);

        // Monthly "Free Money" table
        var freeMoneyTable = CalculateFreeMoney(initialInvestment, rate);

        // Projections: 4 scenarios
        var projectionNoContributions = CalculateProjection(initialInvestment, 0m, monthlyRate, projectionYears);
        var projectionUserContributions = CalculateProjection(initialInvestment, monthlyContribution, monthlyRate, projectionYears);
        var projection1kContributions = CalculateProjection(initialInvestment, 1_000m, monthlyRate, projectionYears);
        var projection2kContributions = CalculateProjection(initialInvestment, 2_000m, monthlyRate, projectionYears);

        // Time Between Milestones (using user's target)
        var milestoneTimeline = CalculateMilestoneTimeline(initialInvestment, targetAmount, monthlyContribution, monthlyRate, projectionYears);

        // Rule of 72: Doubling Timeline
        var doublingTimeline = CalculateDoublingTimeline(initialInvestment, monthlyContribution, monthlyRate, projectionYears);

        // Crossover Analysis
        var crossoverTable = CalculateCrossover(initialInvestment, monthlyContribution, monthlyRate, projectionYears);
        var crossoverYear = crossoverTable.FirstOrDefault(r => r.GrowthExceedsContributions)?.Year;

        // Summary from the 1k contribution projection
        var lastRow = projection1kContributions.LastOrDefault();

        return new CompoundGrowthResult
        {
            InitialInvestment = initialInvestment,
            TargetAmount = targetAmount,
            MonthlyContribution = monthlyContribution,
            AnnualReturnPercent = annualReturnPercent,
            ProjectionYears = projectionYears,
            BeforeAfter = beforeAfter,
            FreeMoneyTable = freeMoneyTable,
            ProjectionNoContributions = projectionNoContributions,
            ProjectionUserContributions = projectionUserContributions,
            Projection1kContributions = projection1kContributions,
            Projection2kContributions = projection2kContributions,
            MilestoneTimeline = milestoneTimeline,
            DoublingTimeline = doublingTimeline,
            CrossoverTable = crossoverTable,
            CrossoverYear = crossoverYear,
            FinalBalance = lastRow?.Balance ?? 0,
            TotalContributions = lastRow is null ? 0 : lastRow.TotalContributions + initialInvestment,
            TotalGrowth = lastRow?.TotalGrowth ?? 0,
            RuleOf72Years = annualReturnPercent > 0 ? Math.Round(72m / annualReturnPercent, 1) : 0,
            AnnualContributions = monthlyContribution * 12
        };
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

    private static BeforeAfterComparisonResult CalculateBeforeAfter(decimal initialInvestment, decimal targetAmount, decimal monthlyContribution, decimal monthlyRate)
    {
        var relevantTargets = GenerateMilestoneTargets(initialInvestment, targetAmount);

        var rows = new List<BeforeAfterRowResult>();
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

            rows.Add(new BeforeAfterRowResult(
                FormatCurrency(previousAmount),
                FormatCurrency(target),
                years,
                cumulativeYears,
                insight,
                !isFirst));

            previousAmount = target;
            isFirst = false;
        }

        return new BeforeAfterComparisonResult(rows);
    }

    private static List<FreeMoneyRowResult> CalculateFreeMoney(decimal initial, decimal annualRate)
    {
        var rows = new List<FreeMoneyRowResult>();

        foreach (var year in new[] { 1, 3, 5, 10, 15, 20, 25, 30 })
        {
            var balance = initial * (decimal)Math.Pow((double)(1 + annualRate), year);
            var annualInterest = balance * annualRate;
            rows.Add(new FreeMoneyRowResult(
                year,
                Math.Round(balance, 0),
                Math.Round(annualInterest, 0),
                Math.Round(annualInterest / 12, 0)));
        }

        return rows;
    }

    private static List<ProjectionYearResult> CalculateProjection(decimal initial, decimal monthlyContribution, decimal monthlyRate, int years)
    {
        var rows = new List<ProjectionYearResult>();
        var balance = initial;
        var totalContributions = 0m;

        for (var year = 1; year <= years; year++)
        {
            for (var month = 1; month <= 12; month++)
            {
                balance += balance * monthlyRate + monthlyContribution;
                totalContributions += monthlyContribution;
            }

            rows.Add(new ProjectionYearResult(
                year,
                Math.Round(balance, 0),
                Math.Round(balance - initial - totalContributions, 0),
                Math.Round(totalContributions, 0)));
        }

        return rows;
    }

    private static List<MilestoneResult> CalculateMilestoneTimeline(decimal initial, decimal target, decimal monthlyContribution, decimal monthlyRate, int maxYears)
    {
        var milestoneAmounts = GenerateMilestoneTargets(initial, target);
        var rows = new List<MilestoneResult>();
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
                rows.Add(new MilestoneResult(
                    FormatCurrency(milestoneAmounts[milestoneIndex]),
                    milestoneAmounts[milestoneIndex],
                    year,
                    year - previousYear));
                previousYear = year;
                milestoneIndex++;
            }
        }

        return rows;
    }

    private static List<DoublingResult> CalculateDoublingTimeline(decimal initial, decimal monthlyContribution, decimal monthlyRate, int maxYears)
    {
        var rows = new List<DoublingResult>();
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
                rows.Add(new DoublingResult(
                    doublingNumber,
                    Math.Round(target, 0),
                    year,
                    year - previousYear));
                previousYear = year;
                target *= 2;
                doublingNumber++;
            }
        }

        return rows;
    }

    private static List<CrossoverResult> CalculateCrossover(decimal initial, decimal monthlyContribution, decimal monthlyRate, int maxYears)
    {
        var rows = new List<CrossoverResult>();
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

            rows.Add(new CrossoverResult(
                year,
                Math.Round(annualContributions, 0),
                Math.Round(yearGrowth, 0),
                yearGrowth > annualContributions));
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
