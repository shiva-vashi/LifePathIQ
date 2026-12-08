namespace LiPi.Dto.Finance;

public sealed class CompoundGrowthGuideViewModel
{
    public decimal PortfolioValue { get; set; } = 10_000m;
    public decimal AnnualReturnPercent { get; set; } = 8m;

    // Scenario comparison
    public List<ScenarioRow> Scenarios { get; set; } = [];

    // Volatility / Swings
    public List<SwingRow> DailySwings { get; set; } = [];

    // Pre-computed display values
    public string MissedGrowth20Years { get; set; } = string.Empty;
    public decimal Drop10Percent { get; set; }
    public decimal Drop5Percent { get; set; }
}

public sealed class ScenarioRow
{
    public string Scenario { get; set; } = string.Empty;
    public decimal MonthlyContribution { get; set; }
    public decimal Year5Balance { get; set; }
    public decimal Year10Balance { get; set; }
    public decimal Year20Balance { get; set; }
    public decimal Year30Balance { get; set; }
}

public sealed class SwingRow
{
    public decimal PortfolioValue { get; set; }
    public string Label { get; set; } = string.Empty;
    public decimal DailySwing1Pct { get; set; }
    public decimal DailySwing2Pct { get; set; }
    public decimal DailySwing5Pct { get; set; }
}
