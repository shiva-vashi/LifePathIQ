using LiPi.BL.Mortgage;
using LiPi.Dto.Mortgage;
using Microsoft.AspNetCore.Mvc;

namespace LiPi.Web.Controllers;

public sealed class MortgageController : Controller
{
    private readonly IAmortizationCalculator _calculator;

    public MortgageController(IAmortizationCalculator calculator)
    {
        _calculator = calculator;
    }

    public IActionResult Index()
    {
        return View(new MortgageViewModel());
    }

    [HttpPost]
    public IActionResult Index(MortgageViewModel model)
    {
        var result = _calculator.Calculate(model);
        return View(result);
    }
}
