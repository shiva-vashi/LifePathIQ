using LiPi.Dto.Portfolio;

namespace LiPi.Sa.Portfolio;

public interface IPortfolioAnalyserService
{
    Task<PortfolioAnalyserViewModel> AnalysePortfolioAsync(List<StockHolding> holdings, int years = 10, bool dripEnabled = true);
}