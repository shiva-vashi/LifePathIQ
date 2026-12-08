using LiPi.Dto.Portfolio;

namespace LiPi.Sa.Portfolio;

public interface IPortfolioChartingService
{
    Task<PortfolioChartingViewModel> GetChartDataAsync(
        List<string> tickers,
        List<decimal> weights,
        List<string> comparisonSymbols,
        int years = 5);
}
