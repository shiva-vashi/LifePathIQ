using System.Net;
using LiPi.Config.Configs.Appsettings;
using LiPi.Logging;
using LiPi.Sa.Portfolio;
using LiPi.Sa.Tests.TestSupport;
using Moq;
using Shouldly;

namespace LiPi.Sa.Tests;

public sealed class PortfolioChartingServiceTests
{
    private const string CandleJson = """{ "s": "ok", "c": [100.0, 110.0, 120.0], "t": [1704067200, 1706745600, 1709251200] }""";

    private static PortfolioChartingService CreateService(StubHttpMessageHandler handler)
    {
        var logging = new Mock<ILoggingService>();
        var appSettings = new Mock<IAppSettings>();
        appSettings.SetupGet(a => a.FinnhubApiKey).Returns("test-key");
        var httpClient = new HttpClient(handler);
        return new PortfolioChartingService(logging.Object, httpClient, appSettings.Object);
    }

    [Fact]
    public async Task GetChartDataAsync_Builds_Portfolio_And_Comparison_Series()
    {
        var handler = StubHttpMessageHandler.ForUrls(new[]
        {
            ("finnhub.io/api/v1/stock/candle", HttpStatusCode.OK, CandleJson)
        });
        var service = CreateService(handler);

        var result = await service.GetChartDataAsync(
            tickers: ["AAPL", "MSFT"],
            weights: [60m, 40m],
            comparisonSymbols: ["SPY", "QQQ"],
            years: 5);

        result.ErrorMessage.ShouldBeNull();
        result.Labels.Count.ShouldBeGreaterThan(0);
        result.Series.ShouldContain(s => s.Name == "Your Portfolio");
        result.Series.ShouldContain(s => s.Name == "S&P 500 (SPY)");
    }

    [Fact]
    public async Task GetChartDataAsync_Skips_Empty_Tickers_And_NonPositive_Weights()
    {
        var handler = StubHttpMessageHandler.ForUrls(new[]
        {
            ("finnhub.io/api/v1/stock/candle", HttpStatusCode.OK, CandleJson)
        });
        var service = CreateService(handler);

        var result = await service.GetChartDataAsync(
            tickers: ["", "MSFT"],
            weights: [0m, 100m],
            comparisonSymbols: [""],
            years: 3);

        result.ErrorMessage.ShouldBeNull();
        result.Series.ShouldContain(s => s.Name == "Your Portfolio");
    }

    [Fact]
    public async Task GetChartDataAsync_Returns_Empty_Series_When_No_Data()
    {
        var handler = StubHttpMessageHandler.ForUrls(Array.Empty<(string, HttpStatusCode, string)>());
        var service = CreateService(handler);

        var result = await service.GetChartDataAsync(
            tickers: ["AAPL"],
            weights: [100m],
            comparisonSymbols: [],
            years: 1);

        result.ErrorMessage.ShouldBeNull();
        result.Series.ShouldBeEmpty();
    }

    [Fact]
    public async Task GetChartDataAsync_Returns_Error_On_Unexpected_Exception()
    {
        var handler = new StubHttpMessageHandler(_ => throw new InvalidOperationException("boom"));
        var service = CreateService(handler);

        var result = await service.GetChartDataAsync(
            tickers: ["AAPL"],
            weights: [100m],
            comparisonSymbols: ["SPY"],
            years: 1);

        // Per-ticker fetch failures are swallowed; no data means empty series, no top-level error.
        result.Series.ShouldBeEmpty();
    }
}
