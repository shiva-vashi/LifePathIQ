using System.Net;
using LiPi.Logging;
using LiPi.Sa.Tests.TestSupport;
using LiPi.Sa.Weather;
using Moq;
using Shouldly;

namespace LiPi.Sa.Tests;

public sealed class WeatherServiceTests
{
    private static WeatherService CreateService(StubHttpMessageHandler handler)
    {
        var logging = new Mock<ILoggingService>();
        var httpClient = new HttpClient(handler);
        return new WeatherService(logging.Object, httpClient);
    }

    private const string GeoJson = """
    { "results": [ { "latitude": 40.0, "longitude": -75.0, "name": "Test City", "country": "USA", "admin1": "PA", "admin2": "Test County", "timezone": "America/New_York" } ] }
    """;

    private const string WeatherJson = """
    {
      "current": {
        "time": "2024-01-01T12:00",
        "temperature_2m": 70.5, "weather_code": 2, "relative_humidity_2m": 55,
        "wind_speed_10m": 5, "wind_gusts_10m": 8, "apparent_temperature": 69,
        "precipitation": 0, "dew_point_2m": 50, "surface_pressure": 1013,
        "visibility": 10000, "wind_direction_10m": 180
      },
      "daily": {
        "time": ["2024-01-01"], "weather_code": [2], "temperature_2m_max": [72],
        "temperature_2m_min": [60], "wind_speed_10m_max": [10], "precipitation_sum": [0],
        "sunrise": ["2024-01-01T07:00"], "sunset": ["2024-01-01T17:00"], "uv_index_max": [4]
      }
    }
    """;

    [Fact]
    public async Task GetWeatherByZipCodeAsync_Returns_Populated_Model_On_Success()
    {
        var handler = StubHttpMessageHandler.ForUrls(new[]
        {
            ("geocoding-api", HttpStatusCode.OK, GeoJson),
            ("api.open-meteo.com/v1/forecast", HttpStatusCode.OK, WeatherJson)
        });
        var service = CreateService(handler);

        var result = await service.GetWeatherByZipCodeAsync("19001");

        result.ErrorMessage.ShouldBeNull();
        result.ZipCode.ShouldBe("19001");
        result.Location.ShouldBe("Test City");
        result.Description.ShouldBe("Partly cloudy");
        result.TemperatureFahrenheit.ShouldBe(70.5);
        result.WeeklyForecast.Count.ShouldBe(1);
    }

    [Fact]
    public async Task GetWeatherByZipCodeAsync_Returns_Error_When_No_Location_Found()
    {
        var handler = StubHttpMessageHandler.ForUrls(new[]
        {
            ("geocoding-api", HttpStatusCode.OK, """{ "results": [] }""")
        });
        var service = CreateService(handler);

        var result = await service.GetWeatherByZipCodeAsync("00000");

        result.ErrorMessage.ShouldNotBeNull();
        result.Location.ShouldBeNull();
    }

    [Fact]
    public async Task GetWeatherByZipCodeAsync_Returns_Error_When_Geocode_Http_Fails()
    {
        var handler = StubHttpMessageHandler.ForUrls(new[]
        {
            ("geocoding-api", HttpStatusCode.InternalServerError, "{}")
        });
        var service = CreateService(handler);

        var result = await service.GetWeatherByZipCodeAsync("19001");

        result.ErrorMessage.ShouldNotBeNull();
    }

    [Fact]
    public async Task GetWeatherByZipCodeAsync_Returns_Error_When_Weather_Http_Fails()
    {
        var handler = StubHttpMessageHandler.ForUrls(new[]
        {
            ("geocoding-api", HttpStatusCode.OK, GeoJson),
            ("api.open-meteo.com/v1/forecast", HttpStatusCode.BadGateway, "{}")
        });
        var service = CreateService(handler);

        var result = await service.GetWeatherByZipCodeAsync("19001");

        result.ErrorMessage.ShouldBe("Unable to retrieve weather data.");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task GetWeatherByZipCodeAsync_Throws_On_Empty_ZipCode(string zip)
    {
        var handler = StubHttpMessageHandler.ForUrls(Array.Empty<(string, HttpStatusCode, string)>());
        var service = CreateService(handler);

        await Should.ThrowAsync<ArgumentException>(() => service.GetWeatherByZipCodeAsync(zip));
    }

    [Fact]
    public async Task GetWeatherByZipCodeAsync_Handles_Unexpected_Exception()
    {
        // Handler throws to exercise the outer catch block.
        var handler = new StubHttpMessageHandler(_ => throw new InvalidOperationException("boom"));
        var service = CreateService(handler);

        var result = await service.GetWeatherByZipCodeAsync("19001");

        result.ErrorMessage.ShouldNotBeNull();
        result.ErrorMessage!.ShouldContain("error");
    }
}
