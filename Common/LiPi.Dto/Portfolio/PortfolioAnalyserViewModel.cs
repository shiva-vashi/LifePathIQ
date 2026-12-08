namespace LiPi.Dto.Portfolio;

public class PortfolioAnalyserViewModel
{
    public List<StockHolding> Holdings { get; set; } = [];
    public int Years { get; set; } = 10;
    public bool DripEnabled { get; set; } = true;
    public List<PerformanceDataPoint> PortfolioPerformance { get; set; } = [];
    public List<PerformanceDataPoint> SP500Performance { get; set; } = [];
    public List<PerformanceDataPoint> NasdaqPerformance { get; set; } = [];
    public List<DripYearProjection> DripProjections { get; set; } = [];
    public decimal DripTotalValue { get; set; }
    public decimal NoDripTotalValue { get; set; }
    public decimal TotalDividendsEarned { get; set; }
    public decimal DripAdvantage => DripTotalValue - NoDripTotalValue;
    public string? ErrorMessage { get; set; }
}

public class StockHolding
{
    public string Ticker { get; set; } = string.Empty;
    public decimal WeightPercent { get; set; }
    public decimal CurrentPrice { get; set; }
    public decimal PerformancePercent { get; set; }
    public decimal DividendYield { get; set; }
}

public class DripYearProjection
{
    public int Year { get; set; }
    public decimal ValueWithDrip { get; set; }
    public decimal ValueWithoutDrip { get; set; }
    public decimal DividendsEarned { get; set; }
    public decimal TotalDividendsToDate { get; set; }
}

public class PerformanceDataPoint
{
    public string Label { get; set; } = string.Empty;
    public decimal Value { get; set; }
}