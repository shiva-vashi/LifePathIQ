using LiPi.BL.Finance;
using LiPi.Dto.Finance;
using Microsoft.AspNetCore.Mvc;

namespace LiPi.Web.Controllers;

public sealed class CompoundGrowthController : Controller
{
    private readonly ICompoundGrowthEngine _calculator;

    public CompoundGrowthController(ICompoundGrowthEngine calculator)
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
        var input = CompoundGrowthViewModelMapper.ToInput(model);
        var result = _calculator.Calculate(input);
        return View(CompoundGrowthViewModelMapper.ToViewModel(result, model));
    }
}
