using LiPi.Dto.Weather;

namespace LiPi.Sa.Weather;

public interface IWeatherService
{
    Task<WeatherViewModel> GetWeatherByZipCodeAsync(string zipCode);
}