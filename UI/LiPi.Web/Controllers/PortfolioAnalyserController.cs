using LiPi.BL.Portfolio;
using LiPi.Dto.Portfolio;
using LiPi.Sa.Portfolio;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using LiPi.Web.Auth;

namespace LiPi.Web.Controllers;

[Authorize(Policy = SocialAuthenticationExtensions.PortfolioAccessPolicy)]
public sealed class PortfolioAnalyserController : Controller
{
    private readonly IPortfolioAnalyserService _portfolioService;
    private readonly IPortfolioInputProcessor _inputProcessor;

    public PortfolioAnalyserController(IPortfolioAnalyserService portfolioService, IPortfolioInputProcessor inputProcessor)
    {
        _portfolioService = portfolioService;
        _inputProcessor = inputProcessor;
    }

    public IActionResult Index()
    {
        return View(new PortfolioAnalyserViewModel());
    }

    [HttpPost]
    [EnableRateLimiting("sliding")]
    public async Task<IActionResult> Index(List<string> tickers, List<decimal> weights, int years = 10, bool dripEnabled = true)
    {
        var (holdings, errorMessage) = _inputProcessor.ProcessInput(tickers, weights);

        if (errorMessage != null)
        {
            var model = new PortfolioAnalyserViewModel
            {
                Holdings = holdings,
                ErrorMessage = errorMessage
            };
            return View(model);
        }

        var result = await _portfolioService.AnalysePortfolioAsync(holdings, years, dripEnabled);
        return View(result);
    }
}
