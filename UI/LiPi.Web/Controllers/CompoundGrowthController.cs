using LiPi.BL.Finance;
using LiPi.Dto.Finance;
using Microsoft.AspNetCore.Mvc;

namespace LiPi.Web.Controllers;

public sealed class CompoundGrowthController : Controller
{
    private readonly ICompoundGrowthCalculator _calculator;

    public CompoundGrowthController(ICompoundGrowthCalculator calculator)
    {
        _calculator = calculator;
    }

    public IActionResult Index()
    {
        return View(new CompoundGrowthViewModel());
    }

    [HttpPost]
    public IActionResult Index(CompoundGrowthViewModel model)
    {
        var result = _calculator.Calculate(model);
        return View(result);
    }
}
