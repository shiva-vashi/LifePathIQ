using LiPi.BL.Finance;
using LiPi.Dto.Finance;
using Microsoft.AspNetCore.Mvc;

namespace LiPi.Web.Controllers;

public sealed class CompoundGrowthGuideController : Controller
{
    private readonly ICompoundGrowthGuideCalculator _calculator;

    public CompoundGrowthGuideController(ICompoundGrowthGuideCalculator calculator)
    {
        _calculator = calculator;
    }

    public IActionResult Index()
    {
        var model = _calculator.Calculate(new CompoundGrowthGuideViewModel());
        return View(model);
    }

    [HttpPost]
    public IActionResult Index(CompoundGrowthGuideViewModel model)
    {
        var result = _calculator.Calculate(model);
        return View(result);
    }
}
