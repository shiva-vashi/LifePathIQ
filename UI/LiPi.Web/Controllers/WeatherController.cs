using LiPi.Dto.Weather;
using LiPi.Sa.Weather;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace LiPi.Web.Controllers;

public sealed class WeatherController : Controller
{
    private readonly IWeatherService _weatherService;

    public WeatherController(IWeatherService weatherService)
    {
        _weatherService = weatherService;
    }

    public IActionResult Index()
    {
        return View(new WeatherViewModel());
    }

    [HttpPost]
    [EnableRateLimiting("sliding")]
    public async Task<IActionResult> Index(string zipCode)
    {
        if (string.IsNullOrWhiteSpace(zipCode))
        {
            var model = new WeatherViewModel { ErrorMessage = "Please enter a zip code." };
            return View(model);
        }

        var result = await _weatherService.GetWeatherByZipCodeAsync(zipCode);
        return View(result);
    }
}
