using LiPi.Dto.Portfolio;

namespace LiPi.BL.Portfolio;

public interface IPortfolioInputProcessor
{
    (List<StockHolding> Holdings, string? ErrorMessage) ProcessInput(List<string>? tickers, List<decimal>? weights);
}