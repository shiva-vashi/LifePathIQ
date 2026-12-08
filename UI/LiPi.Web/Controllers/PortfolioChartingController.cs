using LiPi.Dto.Portfolio;
using LiPi.Sa.Portfolio;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using LiPi.Web.Auth;

namespace LiPi.Web.Controllers;

[Authorize(Policy = SocialAuthenticationExtensions.PortfolioAccessPolicy)]
public sealed class PortfolioChartingController : Controller
{
    private readonly IPortfolioChartingService _chartingService;

    public PortfolioChartingController(IPortfolioChartingService chartingService)
    {
        _chartingService = chartingService;
    }

    public IActionResult Index()
    {
        var model = new PortfolioChartingViewModel
        {
            ComparisonSymbols = ["SPY", "QQQ"]
        };
        return View(model);
    }

    [HttpPost]
    [EnableRateLimiting("sliding")]
    public async Task<IActionResult> Index(
        List<string> tickers,
        List<decimal> weights,
        List<string> comparisonSymbols,
        int years = 5)
    {
        // Basic validation
        if (tickers.Count == 0 || tickers.All(string.IsNullOrWhiteSpace))
        {
            var errorModel = new PortfolioChartingViewModel
            {
                Tickers = tickers,
                Weights = weights,
                ComparisonSymbols = comparisonSymbols,
                Years = years,
                ErrorMessage = "Please enter at least one portfolio ticker."
            };
            return View(errorModel);
        }

        if (tickers.Count != weights.Count)
        {
            var errorModel = new PortfolioChartingViewModel
            {
                Tickers = tickers,
                Weights = weights,
                ComparisonSymbols = comparisonSymbols,
                Years = years,
                ErrorMessage = "Each ticker must have a corresponding weight."
            };
            return View(errorModel);
        }

        var result = await _chartingService.GetChartDataAsync(tickers, weights, comparisonSymbols, years);
        return View(result);
    }
}
