using LiPi.Dto.Portfolio;

namespace LiPi.BL.Portfolio;

public sealed class PortfolioInputProcessor : IPortfolioInputProcessor
{
    public (List<StockHolding> Holdings, string? ErrorMessage) ProcessInput(List<string>? tickers, List<decimal>? weights)
    {
        if (tickers == null || tickers.Count == 0)
        {
            return ([], "Please add at least one stock.");
        }

        weights ??= [];

        var holdings = new List<StockHolding>();
        for (int i = 0; i < tickers.Count; i++)
        {
            if (!string.IsNullOrWhiteSpace(tickers[i]))
            {
                holdings.Add(new StockHolding
                {
                    Ticker = tickers[i].Trim().ToUpperInvariant(),
                    WeightPercent = i < weights.Count ? weights[i] : 0
                });
            }
        }

        var totalWeight = holdings.Sum(h => h.WeightPercent);
        if (totalWeight is < 99 or > 101)
        {
            return (holdings, $"Weights must sum to 100%. Current total: {totalWeight:N1}%");
        }

        return (holdings, null);
    }
}