namespace LiPi.Dto.Weather;

public readonly record struct WeatherData
{
    public string? LocalTime { get; init; }
    public double TemperatureFahrenheit { get; init; }
    public int WeatherCode { get; init; }
    public string Description { get; init; }
    public double Humidity { get; init; }
    public double WindSpeedMph { get; init; }
    public double WindGustMph { get; init; }
    public double ApparentTemperatureFahrenheit { get; init; }
    public double Precipitation { get; init; }
    public double DewPointFahrenheit { get; init; }
    public double SurfacePressure { get; init; }
    public double Visibility { get; init; }
    public int WindDirection { get; init; }
    public List<DailyForecast> DailyForecasts { get; init; }
}
