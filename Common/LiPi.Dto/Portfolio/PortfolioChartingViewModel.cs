namespace LiPi.Dto.Portfolio;

public class PortfolioChartingViewModel
{
    public List<ChartSeries> Series { get; set; } = [];
    public List<string> Labels { get; set; } = [];
    public int Years { get; set; } = 5;
    public List<string> Tickers { get; set; } = [];
    public List<decimal> Weights { get; set; } = [];
    public List<string> ComparisonSymbols { get; set; } = [];
    public string? ErrorMessage { get; set; }
}

public class ChartSeries
{
    public string Name { get; set; } = string.Empty;
    public List<decimal> Data { get; set; } = [];
    public string Color { get; set; } = string.Empty;
    public bool IsDashed { get; set; }
}
