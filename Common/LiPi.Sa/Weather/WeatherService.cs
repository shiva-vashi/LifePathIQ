using System.Text.Json;
using LiPi.Dto.Weather;
using LiPi.Logging;

namespace LiPi.Sa.Weather;

/// <summary>
/// Weather Service - fetches weather data from Open-Meteo APIs
/// </summary>
public sealed class WeatherService : IWeatherService
{
    private readonly HttpClient _httpClient;
    private readonly ILoggingService _loggingServiceV2;

    /// <summary>
    /// Designated constructor
    /// </summary>
    /// <param name="loggingServiceV2">V2 logging service instance</param>
    /// <param name="httpClient">Typed HttpClient injected by the DI container</param>
    public WeatherService(ILoggingService loggingServiceV2, HttpClient httpClient)
    {
        _loggingServiceV2 = loggingServiceV2;
        _httpClient = httpClient;
    }

    /// <summary>
    /// Gets weather data for a given zip code
    /// </summary>
    /// <param name="zipCode">Zip code to look up</param>
    /// <returns>Weather view model with results or error</returns>
    public async Task<WeatherViewModel> GetWeatherByZipCodeAsync(string zipCode)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(zipCode);

        var logRequest = new RestCallLogRequest
        {
            Resource = "WeatherApi",
            HttpMethod = "GET"
        };

        try
        {
            var (geoResult, geoError) = await GeocodeZipCodeAsync(zipCode);
            if (geoResult is null)
            {
                return new WeatherViewModel
                {
                    ZipCode = zipCode,
                    ErrorMessage = geoError ?? $"No location found for zip code '{zipCode}'. Please verify the zip code."
                };
            }

            var weatherData = await FetchWeatherDataAsync(geoResult.Value.Latitude, geoResult.Value.Longitude);
            if (weatherData is null)
            {
                return new WeatherViewModel
                {
                    ZipCode = zipCode,
                    ErrorMessage = "Unable to retrieve weather data."
                };
            }

            return BuildWeatherViewModel(zipCode, geoResult.Value, weatherData.Value);
        }
        catch (Exception ex) when (!ex.IsFatal())
        {
            logRequest.IsSuccess = false;
            await _loggingServiceV2.LogRestFailureAsync<WeatherService>(nameof(GetWeatherByZipCodeAsync), logRequest, ex);

            return new WeatherViewModel
            {
                ZipCode = zipCode,
                ErrorMessage = $"An error occurred: {ex.Message}"
            };
        }
    }

    private async Task<(GeoResult? Result, string? Error)> GeocodeZipCodeAsync(string zipCode)
    {
        var url = $"https://geocoding-api.open-meteo.com/v1/search?name={zipCode}&count=1&language=en&format=json";
        var startTime = DateTime.UtcNow;
        var logRequest = new RestCallLogRequest
        {
            StartTime = startTime,
            Resource = "GeocodingApi",
            RequestUrl = url,
            HttpMethod = "GET",
            RequestParameters = new { zipCode }
        };

        var response = await _httpClient.GetAsync(url);
        var responseBody = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            logRequest.ResponseContent = responseBody;
            logRequest.StatusCode = (int)response.StatusCode;
            logRequest.IsSuccess = false;
            logRequest.Level = LoggingLevel.Warning;
            await _loggingServiceV2.LogRestFailureAsync<WeatherService>(nameof(GeocodeZipCodeAsync), logRequest, null!);
            return (null, $"Unable to geocode zip code '{zipCode}'.");
        }

        using var doc = JsonDocument.Parse(responseBody);
        if (!doc.RootElement.TryGetProperty("results", out var results) || results.GetArrayLength() == 0)
        {
            return (null, null);
        }

        var place = results[0];

        logRequest.StatusCode = 200;
        logRequest.IsSuccess = true;
        await _loggingServiceV2.LogRestSuccessAsync<WeatherService>(nameof(GeocodeZipCodeAsync), logRequest);

        return (new GeoResult
        {
            Latitude = place.GetProperty("latitude").GetDouble(),
            Longitude = place.GetProperty("longitude").GetDouble(),
            Location = place.GetProperty("name").GetString(),
            Country = place.TryGetProperty("country", out var c) ? c.GetString() : null,
            State = place.TryGetProperty("admin1", out var a1) ? a1.GetString() : null,
            County = place.TryGetProperty("admin2", out var a2) ? a2.GetString() : null,
            Timezone = place.TryGetProperty("timezone", out var tz) ? tz.GetString() : null
        }, null);
    }

    private async Task<WeatherData?> FetchWeatherDataAsync(double latitude, double longitude)
    {
        var url = $"https://api.open-meteo.com/v1/forecast?latitude={latitude}&longitude={longitude}&current=temperature_2m,weather_code,relative_humidity_2m,wind_speed_10m,wind_gusts_10m,apparent_temperature,precipitation,dew_point_2m,surface_pressure,visibility,wind_direction_10m&daily=weather_code,temperature_2m_max,temperature_2m_min,wind_speed_10m_max,precipitation_sum,sunrise,sunset,uv_index_max&temperature_unit=fahrenheit&wind_speed_unit=mph&timezone=auto&forecast_days=7";
        var startTime = DateTime.UtcNow;
        var logRequest = new RestCallLogRequest
        {
            StartTime = startTime,
            Resource = "WeatherApi",
            RequestUrl = url,
            HttpMethod = "GET",
            RequestParameters = new { latitude, longitude }
        };

        var response = await _httpClient.GetAsync(url);
        var responseBody = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            logRequest.ResponseContent = responseBody;
            logRequest.StatusCode = (int)response.StatusCode;
            logRequest.IsSuccess = false;
            logRequest.Level = LoggingLevel.Warning;
            await _loggingServiceV2.LogRestFailureAsync<WeatherService>(nameof(FetchWeatherDataAsync), logRequest, null!);
            return null;
        }

        using var weatherDoc = JsonDocument.Parse(responseBody);
        var current = weatherDoc.RootElement.GetProperty("current");

        var temp = current.GetProperty("temperature_2m").GetDouble();
        var weatherCode = current.GetProperty("weather_code").GetInt32();
        var description = MapWeatherCode(weatherCode);

        var dailyForecasts = new List<DailyForecast>();
        if (weatherDoc.RootElement.TryGetProperty("daily", out var daily))
        {
            var dates = daily.GetProperty("time");
            var maxTemps = daily.GetProperty("temperature_2m_max");
            var minTemps = daily.GetProperty("temperature_2m_min");
            var maxWinds = daily.GetProperty("wind_speed_10m_max");
            var precipSums = daily.GetProperty("precipitation_sum");
            var dailyCodes = daily.GetProperty("weather_code");
            var sunrises = daily.GetProperty("sunrise");
            var sunsets = daily.GetProperty("sunset");
            var uvMaxes = daily.GetProperty("uv_index_max");

            for (int i = 0; i < dates.GetArrayLength(); i++)
            {
                dailyForecasts.Add(new DailyForecast
                {
                    Date = DateOnly.Parse(dates[i].GetString()!, System.Globalization.CultureInfo.InvariantCulture),
                    MaxTemperatureFahrenheit = maxTemps[i].GetDouble(),
                    MinTemperatureFahrenheit = minTemps[i].GetDouble(),
                    MaxWindSpeedMph = maxWinds[i].GetDouble(),
                    PrecipitationSum = precipSums[i].GetDouble(),
                    WeatherCode = dailyCodes[i].GetInt32(),
                    Description = MapWeatherCode(dailyCodes[i].GetInt32()),
                    Sunrise = sunrises[i].GetString(),
                    Sunset = sunsets[i].GetString(),
                    UvIndexMax = uvMaxes[i].GetDouble()
                });
            }
        }

        logRequest.ResponseContent = JsonSerializer.Serialize(new { temp, description });
        logRequest.StatusCode = 200;
        logRequest.IsSuccess = true;
        await _loggingServiceV2.LogRestSuccessAsync<WeatherService>(nameof(FetchWeatherDataAsync), logRequest);

        return new WeatherData
        {
            LocalTime = current.GetProperty("time").GetString(),
            TemperatureFahrenheit = temp,
            WeatherCode = weatherCode,
            Description = description,
            Humidity = current.GetProperty("relative_humidity_2m").GetDouble(),
            WindSpeedMph = current.GetProperty("wind_speed_10m").GetDouble(),
            WindGustMph = current.GetProperty("wind_gusts_10m").GetDouble(),
            ApparentTemperatureFahrenheit = current.GetProperty("apparent_temperature").GetDouble(),
            Precipitation = current.GetProperty("precipitation").GetDouble(),
            DewPointFahrenheit = current.GetProperty("dew_point_2m").GetDouble(),
            SurfacePressure = current.GetProperty("surface_pressure").GetDouble(),
            Visibility = current.GetProperty("visibility").GetDouble(),
            WindDirection = current.GetProperty("wind_direction_10m").GetInt32(),
            DailyForecasts = dailyForecasts
        };
    }

    private static WeatherViewModel BuildWeatherViewModel(string zipCode, GeoResult geo, WeatherData weather)
    {
        return new WeatherViewModel
        {
            ZipCode = zipCode,
            Location = geo.Location,
            Country = geo.Country,
            State = geo.State,
            County = geo.County,
            Latitude = geo.Latitude,
            Longitude = geo.Longitude,
            Timezone = geo.Timezone,
            LocalTime = weather.LocalTime,
            TemperatureFahrenheit = weather.TemperatureFahrenheit,
            WeatherCode = weather.WeatherCode,
            Description = weather.Description,
            Humidity = weather.Humidity,
            WindSpeedMph = weather.WindSpeedMph,
            WindGustMph = weather.WindGustMph,
            ApparentTemperatureFahrenheit = weather.ApparentTemperatureFahrenheit,
            Precipitation = weather.Precipitation,
            DewPointFahrenheit = weather.DewPointFahrenheit,
            SurfacePressure = weather.SurfacePressure,
            Visibility = weather.Visibility,
            WindDirection = weather.WindDirection,
            UvIndex = weather.DailyForecasts.FirstOrDefault()?.UvIndexMax,
            Sunrise = weather.DailyForecasts.FirstOrDefault()?.Sunrise,
            Sunset = weather.DailyForecasts.FirstOrDefault()?.Sunset,
            WeeklyForecast = weather.DailyForecasts
        };
    }

    private static string MapWeatherCode(int code) => code switch
    {
        0 => "Clear sky",
        1 => "Mainly clear",
        2 => "Partly cloudy",
        3 => "Overcast",
        45 or 48 => "Fog",
        51 or 53 or 55 => "Drizzle",
        61 or 63 or 65 => "Rain",
        66 or 67 => "Freezing rain",
        71 or 73 or 75 => "Snowfall",
        77 => "Snow grains",
        80 or 81 or 82 => "Rain showers",
        85 or 86 => "Snow showers",
        95 => "Thunderstorm",
        96 or 99 => "Thunderstorm with hail",
        _ => "Unknown"
    };
}
