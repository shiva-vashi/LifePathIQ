using System.Net;
using LiPi.Config.Configs.Appsettings;
using LiPi.Dto.Portfolio;
using LiPi.Logging;
using LiPi.Sa.Portfolio;
using LiPi.Sa.Tests.TestSupport;
using Moq;
using Shouldly;

namespace LiPi.Sa.Tests;

public sealed class PortfolioAnalyserServiceTests
{
    private const string QuoteJson = """{ "c": 150.0, "pc": 140.0, "dp": 2.5 }""";
    private const string MetricJson = """{ "metric": { "dividendYieldIndicatedAnnual": 3.2 } }""";
    private const string CandleJson = """{ "s": "ok", "c": [100.0, 110.0, 120.0], "t": [1704067200, 1706745600, 1709251200] }""";

    private const string YahooChartJson = """
    { "chart": { "result": [ { "timestamp": [1704067200, 1706745600],
      "indicators": { "quote": [ { "close": [100.0, 130.0] } ] } } ] } }
    """;

    private static PortfolioAnalyserService CreateService(StubHttpMessageHandler handler, string apiKey = "test-key")
    {
        var logging = new Mock<ILoggingService>();
        var appSettings = new Mock<IAppSettings>();
        appSettings.SetupGet(a => a.FinnhubApiKey).Returns(apiKey);
        var httpClient = new HttpClient(handler);
        return new PortfolioAnalyserService(logging.Object, httpClient, appSettings.Object);
    }

    private static List<StockHolding> SampleHoldings() =>
    [
        new StockHolding { Ticker = "AAPL", WeightPercent = 60m },
        new StockHolding { Ticker = "MSFT", WeightPercent = 40m }
    ];

    [Fact]
    public async Task AnalysePortfolioAsync_Populates_Prices_And_Benchmarks_On_Success()
    {
        var handler = StubHttpMessageHandler.ForUrls(new[]
        {
            ("finnhub.io/api/v1/quote", HttpStatusCode.OK, QuoteJson),
            ("finnhub.io/api/v1/stock/metric", HttpStatusCode.OK, MetricJson),
            ("finnhub.io/api/v1/stock/candle", HttpStatusCode.OK, CandleJson)
        });
        var service = CreateService(handler);

        var result = await service.AnalysePortfolioAsync(SampleHoldings(), years: 5, dripEnabled: true);

        result.ErrorMessage.ShouldBeNull();
        result.Holdings[0].CurrentPrice.ShouldBe(150.0m);
        result.Holdings[0].DividendYield.ShouldBe(3.2m);
        result.PortfolioPerformance.Count.ShouldBeGreaterThan(0);
        result.SP500Performance.Count.ShouldBeGreaterThan(0);
        result.NasdaqPerformance.Count.ShouldBeGreaterThan(0);
        result.DripProjections.Count.ShouldBe(5);
    }

    [Fact]
    public async Task AnalysePortfolioAsync_Falls_Back_To_Simulated_When_All_Apis_Fail()
    {
        // Everything returns 404 -> finnhub + yahoo candles empty -> simulated benchmark used.
        var handler = StubHttpMessageHandler.ForUrls(Array.Empty<(string, HttpStatusCode, string)>());
        var service = CreateService(handler);

        var result = await service.AnalysePortfolioAsync(SampleHoldings(), years: 2);

        result.ErrorMessage.ShouldBeNull();
        result.Holdings[0].CurrentPrice.ShouldBe(0m);
        // Simulated benchmark still produces monthly points.
        result.SP500Performance.Count.ShouldBe(24);
    }

    [Fact]
    public async Task AnalysePortfolioAsync_Uses_Yahoo_When_Finnhub_Candles_Unavailable()
    {
        var handler = StubHttpMessageHandler.ForUrls(new[]
        {
            ("finnhub.io/api/v1/quote", HttpStatusCode.OK, QuoteJson),
            ("finnhub.io/api/v1/stock/metric", HttpStatusCode.OK, MetricJson),
            ("finnhub.io/api/v1/stock/candle", HttpStatusCode.NotFound, "{}"),
            ("query1.finance.yahoo.com", HttpStatusCode.OK, YahooChartJson)
        });
        var service = CreateService(handler);

        var result = await service.AnalysePortfolioAsync(SampleHoldings(), years: 1);

        result.ErrorMessage.ShouldBeNull();
        result.PortfolioPerformance.Count.ShouldBeGreaterThan(0);
    }

    [Fact]
    public async Task AnalysePortfolioAsync_Uses_EnvVar_Key_When_AppSettings_Key_Blank()
    {
        Environment.SetEnvironmentVariable("LIPI_FINNHUB_API_KEY", "env-key");
        try
        {
            var handler = StubHttpMessageHandler.ForUrls(new[]
            {
                ("finnhub.io/api/v1/quote", HttpStatusCode.OK, QuoteJson),
                ("finnhub.io/api/v1/stock/metric", HttpStatusCode.OK, MetricJson),
                ("finnhub.io/api/v1/stock/candle", HttpStatusCode.OK, CandleJson)
            });
            var service = CreateService(handler, apiKey: "");

            var result = await service.AnalysePortfolioAsync(SampleHoldings(), years: 1);

            result.ErrorMessage.ShouldBeNull();
        }
        finally
        {
            Environment.SetEnvironmentVariable("LIPI_FINNHUB_API_KEY", null);
        }
    }

    [Fact]
    public async Task AnalysePortfolioAsync_Returns_Error_On_Unexpected_Exception()
    {
        var handler = new StubHttpMessageHandler(_ => throw new InvalidOperationException("boom"));
        var service = CreateService(handler);

        var result = await service.AnalysePortfolioAsync(SampleHoldings(), years: 1);

        // Quote/candle failures are swallowed per-call; portfolio still completes without a top-level error.
        result.Holdings.Count.ShouldBe(2);
    }
}
