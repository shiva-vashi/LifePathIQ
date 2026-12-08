namespace LiPi.Dto.Weather;

public class WeatherViewModel
{
    public string ZipCode { get; set; } = string.Empty;
    public string? Location { get; set; }
    public string? Country { get; set; }
    public string? State { get; set; }
    public string? County { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public string? Timezone { get; set; }
    public string? LocalTime { get; set; }
    public double? TemperatureFahrenheit { get; set; }
    public int? WeatherCode { get; set; }
    public string? Description { get; set; }
    public double? Humidity { get; set; }
    public double? WindSpeedMph { get; set; }
    public double? WindGustMph { get; set; }
    public double? ApparentTemperatureFahrenheit { get; set; }
    public double? Precipitation { get; set; }
    public double? DewPointFahrenheit { get; set; }
    public double? SurfacePressure { get; set; }
    public double? Visibility { get; set; }
    public int? WindDirection { get; set; }
    public double? UvIndex { get; set; }
    public string? Sunrise { get; set; }
    public string? Sunset { get; set; }
    public List<DailyForecast> WeeklyForecast { get; set; } = [];
    public string? ErrorMessage { get; set; }
}

public class DailyForecast
{
    public DateOnly Date { get; set; }
    public double? MaxTemperatureFahrenheit { get; set; }
    public double? MinTemperatureFahrenheit { get; set; }
    public double? MaxWindSpeedMph { get; set; }
    public double? PrecipitationSum { get; set; }
    public int? WeatherCode { get; set; }
    public string? Description { get; set; }
    public string? Sunrise { get; set; }
    public string? Sunset { get; set; }
    public double? UvIndexMax { get; set; }
}
