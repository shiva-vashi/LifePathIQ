using LiPi.Dto.Finance;

namespace LiPi.BL.Finance;

public sealed class CompoundGrowthGuideCalculator : ICompoundGrowthGuideCalculator
{
    private static readonly (string Name, decimal Monthly)[] _scenarios =
    [
        ("Coast (no contributions)", 0m),
        ("Moderate ($500/mo)", 500m),
        ("Aggressive ($1,000/mo)", 1_000m),
        ("Very Aggressive ($2,000/mo)", 2_000m),
        ("Maxed Out ($3,000/mo)", 3_000m)
    ];

    private static readonly (decimal Value, string Label)[] _portfolioLevels =
    [
        (100_000m, "$100K"),
        (250_000m, "$250K"),
        (500_000m, "$500K"),
        (750_000m, "$750K"),
        (1_000_000m, "$1M"),
        (2_000_000m, "$2M")
    ];

    public CompoundGrowthGuideViewModel Calculate(CompoundGrowthGuideViewModel model)
    {
        var monthlyRate = model.AnnualReturnPercent / 100m / 12m;

        // Scenarios
        model.Scenarios = _scenarios.Select(s => new ScenarioRow
        {
            Scenario = s.Name,
            MonthlyContribution = s.Monthly,
            Year5Balance = ProjectBalance(model.PortfolioValue, s.Monthly, monthlyRate, 5),
            Year10Balance = ProjectBalance(model.PortfolioValue, s.Monthly, monthlyRate, 10),
            Year20Balance = ProjectBalance(model.PortfolioValue, s.Monthly, monthlyRate, 20),
            Year30Balance = ProjectBalance(model.PortfolioValue, s.Monthly, monthlyRate, 30)
        }).ToList();

        // Daily swings at various portfolio sizes
        model.DailySwings = _portfolioLevels.Select(p => new SwingRow
        {
            PortfolioValue = p.Value,
            Label = p.Label,
            DailySwing1Pct = Math.Round(p.Value * 0.01m, 0),
            DailySwing2Pct = Math.Round(p.Value * 0.02m, 0),
            DailySwing5Pct = Math.Round(p.Value * 0.05m, 0)
        }).ToList();

        // Pre-computed: missed growth if $500/mo spent instead of invested over 20 years
        model.MissedGrowth20Years = ProjectBalance(0, 500m, monthlyRate, 20).ToString("N0", System.Globalization.CultureInfo.InvariantCulture);
        model.Drop10Percent = Math.Round(model.PortfolioValue * 0.10m, 0);
        model.Drop5Percent = Math.Round(model.PortfolioValue * 0.05m, 0);

        return model;
    }

    private static decimal ProjectBalance(decimal initial, decimal monthly, decimal monthlyRate, int years)
    {
        var balance = initial;
        for (var month = 1; month <= years * 12; month++)
        {
            balance += balance * monthlyRate + monthly;
        }

        return Math.Round(balance, 0);
    }
}
