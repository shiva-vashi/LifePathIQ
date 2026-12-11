using System.Text.Json;
using LiPi.Config.Configs;
using LiPi.Config.Configs.Appsettings;
using LiPi.Dto.Portfolio;
using LiPi.Logging;

namespace LiPi.Sa.Portfolio;

/// <summary>
/// Portfolio Analyser Service - calculates asset allocation and fetches benchmark performance data
/// using the Finnhub API (https://finnhub.io)
/// </summary>
public sealed class PortfolioAnalyserService : IPortfolioAnalyserService
{
    private readonly HttpClient _httpClient;
    private readonly ILoggingService _loggingServiceV2;
    private readonly string _finnhubApiKey;

    public PortfolioAnalyserService(ILoggingService loggingServiceV2, HttpClient httpClient, IAppSettings appSettings)
    {
        _loggingServiceV2 = loggingServiceV2;
        _httpClient = httpClient;
        _finnhubApiKey = !string.IsNullOrWhiteSpace(appSettings.FinnhubApiKey)
                                        ? appSettings.FinnhubApiKey
                                        : Environment.GetEnvironmentVariable(AppConstants.FinnhubApiKey) ?? "";
    }

    public async Task<PortfolioAnalyserViewModel> AnalysePortfolioAsync(List<StockHolding> holdings, int years = 10, bool dripEnabled = true)
    {
        var logRequest = new RestCallLogRequest
        {
            Resource = "FinnhubApi",
            HttpMethod = "GET"
        };

        try
        {
            var result = new PortfolioAnalyserViewModel
            {
                Holdings = holdings,
                Years = years,
                DripEnabled = dripEnabled
            };

            // Fetch current price, performance, and dividend yield for each holding
            foreach (var holding in holdings)
            {
                var (price, perfPercent) = await FetchQuoteAndPerformanceAsync(holding.Ticker);
                holding.CurrentPrice = price;
                holding.PerformancePercent = perfPercent;
                holding.DividendYield = await FetchDividendYieldAsync(holding.Ticker);
            }

            // Weighted portfolio performance from actual historical candles
            result.PortfolioPerformance = await FetchWeightedPortfolioPerformanceAsync(holdings, years);
            result.SP500Performance = await FetchBenchmarkPerformanceAsync("^GSPC", "S&P 500", years);
            result.NasdaqPerformance = await FetchBenchmarkPerformanceAsync("^IXIC", "NASDAQ", years);

            // DRIP comparison: with vs without dividend reinvestment
            result.DripProjections = CalculateDripProjections(holdings, years);
            if (result.DripProjections.Count > 0)
            {
                var lastYear = result.DripProjections[^1];
                result.DripTotalValue = lastYear.ValueWithDrip;
                result.NoDripTotalValue = lastYear.ValueWithoutDrip;
                result.TotalDividendsEarned = lastYear.TotalDividendsToDate;
            }

            return result;
        }
        catch (Exception ex) when (!ex.IsFatal())
        {
            logRequest.IsSuccess = false;
            await _loggingServiceV2.LogRestFailureAsync<PortfolioAnalyserService>(nameof(AnalysePortfolioAsync), logRequest, ex);

            return new PortfolioAnalyserViewModel
            {
                Holdings = holdings,
                ErrorMessage = $"An error occurred: {ex.Message}"
            };
        }
    }

    private async Task<(decimal Price, decimal PerformancePercent)> FetchQuoteAndPerformanceAsync(string ticker)
    {
        var url = $"https://finnhub.io/api/v1/quote?symbol={ticker}&token={_finnhubApiKey}";
        var startTime = DateTime.UtcNow;
        var logRequest = new RestCallLogRequest
        {
            StartTime = startTime,
            Resource = "FinnhubApi",
            RequestUrl = url,
            HttpMethod = "GET",
            RequestParameters = new { ticker }
        };

        try
        {
            var response = await _httpClient.GetAsync(url);
            var body = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                logRequest.ResponseContent = body;
                logRequest.StatusCode = (int)response.StatusCode;
                logRequest.IsSuccess = false;
                logRequest.Level = LoggingLevel.Warning;
                await _loggingServiceV2.LogRestFailureAsync<PortfolioAnalyserService>(nameof(FetchQuoteAndPerformanceAsync), logRequest, null!);
                return (0, 0);
            }

            using var doc = JsonDocument.Parse(body);
            var root = doc.RootElement;

            // Finnhub quote: c = current, dp = day percent change
            var currentPrice = root.TryGetProperty("c", out var c) ? c.GetDecimal() : 0;
            var dayChangePercent = root.TryGetProperty("dp", out var dp) ? dp.GetDecimal() : 0;

            logRequest.ResponseContent = JsonSerializer.Serialize(new { ticker, currentPrice, dayChangePercent });
            logRequest.StatusCode = 200;
            logRequest.IsSuccess = true;
            await _loggingServiceV2.LogRestSuccessAsync<PortfolioAnalyserService>(nameof(FetchQuoteAndPerformanceAsync), logRequest);

            return (currentPrice, dayChangePercent);
        }
        catch (Exception ex) when (!ex.IsFatal())
        {
            logRequest.IsSuccess = false;
            await _loggingServiceV2.LogRestFailureAsync<PortfolioAnalyserService>(nameof(FetchQuoteAndPerformanceAsync), logRequest, ex);
            return (0, 0);
        }
    }

    private async Task<List<PerformanceDataPoint>> FetchBenchmarkPerformanceAsync(string symbol, string name, int years)
    {
        // Finnhub uses standard symbols: SPY for S&P 500, QQQ for NASDAQ
        var finnhubSymbol = symbol switch
        {
            "^GSPC" => "SPY",
            "^IXIC" => "QQQ",
            _ => symbol
        };

        // Try Finnhub first
        var points = await FetchTickerCandlesFromFinnhubAsync(finnhubSymbol, years);
        if (points.Count > 0)
        {
            return points;
        }

        // Fallback: Yahoo Finance chart (use ETF symbol for Yahoo too)
        points = await FetchTickerCandlesFromYahooAsync(finnhubSymbol, years);
        if (points.Count > 0)
        {
            return points;
        }

        return GenerateSimulatedBenchmark(name, years);
    }

    private async Task<List<PerformanceDataPoint>> FetchWeightedPortfolioPerformanceAsync(List<StockHolding> holdings, int years)
    {
        // Fetch monthly candle data for each holding
        var holdingPerformances = new List<(decimal Weight, List<PerformanceDataPoint> Points)>();

        foreach (var holding in holdings)
        {
            var points = await FetchTickerPerformanceAsync(holding.Ticker, years);
            holdingPerformances.Add((holding.WeightPercent / 100m, points));
        }

        if (holdingPerformances.Count == 0 || holdingPerformances.All(h => h.Points.Count == 0))
        {
            return [];
        }

        // Use the shortest series length as the common timeline
        var minLength = holdingPerformances.Where(h => h.Points.Count > 0).Min(h => h.Points.Count);

        // Compute weighted portfolio return at each month
        var result = new List<PerformanceDataPoint>();
        for (int i = 0; i < minLength; i++)
        {
            decimal weightedValue = 0;
            string label = string.Empty;

            foreach (var (weight, points) in holdingPerformances)
            {
                if (points.Count > i)
                {
                    weightedValue += weight * points[i].Value;
                    label = points[i].Label;
                }
            }

            result.Add(new PerformanceDataPoint
            {
                Label = label,
                Value = Math.Round(weightedValue, 2)
            });
        }

        return result;
    }

    private async Task<List<PerformanceDataPoint>> FetchTickerPerformanceAsync(string ticker, int years)
    {
        // Try Finnhub first
        var points = await FetchTickerCandlesFromFinnhubAsync(ticker, years);
        if (points.Count > 0)
        {
            return points;
        }

        // Fallback: Yahoo Finance chart (works for ETFs)
        points = await FetchTickerCandlesFromYahooAsync(ticker, years);
        return points;
    }

    private async Task<List<PerformanceDataPoint>> FetchTickerCandlesFromFinnhubAsync(string ticker, int years)
    {
        var toUnix = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var fromUnix = DateTimeOffset.UtcNow.AddYears(-years).ToUnixTimeSeconds();
        var url = $"https://finnhub.io/api/v1/stock/candle?symbol={ticker}&resolution=M&from={fromUnix}&to={toUnix}&token={_finnhubApiKey}";

        try
        {
            var response = await _httpClient.GetAsync(url);
            if (!response.IsSuccessStatusCode)
            {
                return [];
            }

            var body = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(body);
            var root = doc.RootElement;

            if (!root.TryGetProperty("s", out var status) || status.GetString() != "ok")
            {
                return [];
            }

            var closes = root.GetProperty("c");
            var timestamps = root.GetProperty("t");

            var points = new List<PerformanceDataPoint>();
            var baseValue = closes[0].GetDecimal();

            for (int i = 0; i < timestamps.GetArrayLength(); i++)
            {
                var epoch = timestamps[i].GetInt64();
                var date = DateTimeOffset.FromUnixTimeSeconds(epoch).DateTime;
                var close = closes[i].GetDecimal();
                var percentChange = baseValue > 0 ? ((close - baseValue) / baseValue) * 100 : 0;

                points.Add(new PerformanceDataPoint
                {
                    Label = date.ToString("MMM yyyy", System.Globalization.CultureInfo.InvariantCulture),
                    Value = Math.Round(percentChange, 2)
                });
            }

            return points;
        }
        catch (Exception ex) when (!ex.IsFatal())
        {
            return [];
        }
    }

    private async Task<List<PerformanceDataPoint>> FetchTickerCandlesFromYahooAsync(string ticker, int years)
    {
        // Yahoo chart endpoint — no auth required, works for ETFs
        var period1 = DateTimeOffset.UtcNow.AddYears(-years).ToUnixTimeSeconds();
        var period2 = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var url = $"https://query1.finance.yahoo.com/v8/finance/chart/{ticker}?period1={period1}&period2={period2}&interval=1mo";

        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.Add("User-Agent", "Mozilla/5.0");

            using var response = await _httpClient.SendAsync(request);
            if (!response.IsSuccessStatusCode)
            {
                return [];
            }

            var body = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(body);

            var chart = doc.RootElement.GetProperty("chart");
            if (!chart.TryGetProperty("result", out var results) || results.GetArrayLength() == 0)
            {
                return [];
            }

            var result = results[0];
            var timestamps = result.GetProperty("timestamp");
            var closes = result.GetProperty("indicators")
                .GetProperty("quote")[0]
                .GetProperty("close");

            var points = new List<PerformanceDataPoint>();

            // Find first non-null close as base
            decimal baseValue = 0;
            int startIndex = 0;
            for (int i = 0; i < closes.GetArrayLength(); i++)
            {
                if (closes[i].ValueKind == JsonValueKind.Number)
                {
                    baseValue = closes[i].GetDecimal();
                    startIndex = i;
                    break;
                }
            }

            if (baseValue == 0)
            {
                return [];
            }

            for (int i = startIndex; i < timestamps.GetArrayLength(); i++)
            {
                if (closes[i].ValueKind != JsonValueKind.Number)
                {
                    continue;
                }

                var epoch = timestamps[i].GetInt64();
                var date = DateTimeOffset.FromUnixTimeSeconds(epoch).DateTime;
                var close = closes[i].GetDecimal();
                var percentChange = ((close - baseValue) / baseValue) * 100;

                points.Add(new PerformanceDataPoint
                {
                    Label = date.ToString("MMM yyyy", System.Globalization.CultureInfo.InvariantCulture),
                    Value = Math.Round(percentChange, 2)
                });
            }

            return points;
        }
        catch (Exception ex) when (!ex.IsFatal())
        {
            return [];
        }
    }

    private static List<PerformanceDataPoint> GenerateSimulatedBenchmark(string name, int years = 10)
    {
        // Fallback simulated data if API fails
        var points = new List<PerformanceDataPoint>();
        var now = DateTime.UtcNow;
        var random = new Random(name.GetHashCode());
        var totalMonths = years * 12;

        decimal cumulative = 0;
        for (int i = totalMonths - 1; i >= 0; i--)
        {
            var month = now.AddMonths(-i);
            cumulative += (decimal)(random.NextDouble() * 4 - 1);
            points.Add(new PerformanceDataPoint
            {
                Label = month.ToString("MMM yyyy", System.Globalization.CultureInfo.InvariantCulture),
                Value = Math.Round(cumulative, 2)
            });
        }

        return points;
    }

    private async Task<decimal> FetchDividendYieldAsync(string ticker)
    {
        // Try Finnhub first (works for individual stocks)
        var yield = await FetchDividendYieldFromFinnhubAsync(ticker);
        if (yield > 0)
        {
            return yield;
        }

        // Fallback: Yahoo Finance quoteSummary (works for ETFs like SCHD, VYM, etc.)
        yield = await FetchDividendYieldFromYahooAsync(ticker);
        return yield;
    }

    private async Task<decimal> FetchDividendYieldFromFinnhubAsync(string ticker)
    {
        var url = $"https://finnhub.io/api/v1/stock/metric?symbol={ticker}&metric=all&token={_finnhubApiKey}";
        var startTime = DateTime.UtcNow;
        var logRequest = new RestCallLogRequest
        {
            StartTime = startTime,
            Resource = "FinnhubApi",
            RequestUrl = url,
            HttpMethod = "GET",
            RequestParameters = new { ticker }
        };

        try
        {
            var response = await _httpClient.GetAsync(url);
            var body = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                logRequest.ResponseContent = body;
                logRequest.StatusCode = (int)response.StatusCode;
                logRequest.IsSuccess = false;
                logRequest.Level = LoggingLevel.Warning;
                await _loggingServiceV2.LogRestFailureAsync<PortfolioAnalyserService>(nameof(FetchDividendYieldFromFinnhubAsync), logRequest, null!);
                return 0;
            }

            using var doc = JsonDocument.Parse(body);
            var root = doc.RootElement;

            if (root.TryGetProperty("metric", out var metric) &&
                metric.TryGetProperty("dividendYieldIndicatedAnnual", out var yieldElement) &&
                yieldElement.ValueKind == JsonValueKind.Number)
            {
                var yield = yieldElement.GetDecimal();

                logRequest.ResponseContent = JsonSerializer.Serialize(new { ticker, dividendYield = yield });
                logRequest.StatusCode = 200;
                logRequest.IsSuccess = true;
                await _loggingServiceV2.LogRestSuccessAsync<PortfolioAnalyserService>(nameof(FetchDividendYieldFromFinnhubAsync), logRequest);

                return yield;
            }

            return 0;
        }
        catch (Exception ex) when (!ex.IsFatal())
        {
            logRequest.IsSuccess = false;
            await _loggingServiceV2.LogRestFailureAsync<PortfolioAnalyserService>(nameof(FetchDividendYieldFromFinnhubAsync), logRequest, ex);
            return 0;
        }
    }

    private async Task<decimal> FetchDividendYieldFromYahooAsync(string ticker)
    {
        // Yahoo Finance chart endpoint with dividend events — no auth/crumb required
        // Returns actual dividend payments over the last year; we calculate yield from that
        var url = $"https://query1.finance.yahoo.com/v8/finance/chart/{ticker}?range=1y&interval=1mo&events=div";
        var startTime = DateTime.UtcNow;
        var logRequest = new RestCallLogRequest
        {
            StartTime = startTime,
            Resource = "YahooFinanceApi",
            RequestUrl = url,
            HttpMethod = "GET",
            RequestParameters = new { ticker }
        };

        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.Add("User-Agent", "Mozilla/5.0");

            using var response = await _httpClient.SendAsync(request);
            var body = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                logRequest.ResponseContent = body;
                logRequest.StatusCode = (int)response.StatusCode;
                logRequest.IsSuccess = false;
                logRequest.Level = LoggingLevel.Warning;
                await _loggingServiceV2.LogRestFailureAsync<PortfolioAnalyserService>(nameof(FetchDividendYieldFromYahooAsync), logRequest, null!);
                return 0;
            }

            using var doc = JsonDocument.Parse(body);
            var chart = doc.RootElement.GetProperty("chart");

            if (!chart.TryGetProperty("result", out var results) || results.GetArrayLength() == 0)
            {
                return 0;
            }

            var result = results[0];

            // Get current price from meta
            var currentPrice = result.GetProperty("meta").GetProperty("regularMarketPrice").GetDecimal();
            if (currentPrice == 0)
            {
                return 0;
            }

            // Sum all dividend payments from events.dividends
            decimal annualDividends = 0;
            if (result.TryGetProperty("events", out var events) &&
                events.TryGetProperty("dividends", out var dividends))
            {
                annualDividends = dividends.EnumerateObject()
                    .Select(div => div.Value.TryGetProperty("amount", out var amount) && amount.ValueKind == JsonValueKind.Number
                        ? amount.GetDecimal()
                        : 0m)
                    .Sum();
            }

            if (annualDividends == 0)
            {
                return 0;
            }

            // Yield = (annual dividends / current price) * 100
            var yield = (annualDividends / currentPrice) * 100m;

            logRequest.ResponseContent = JsonSerializer.Serialize(new { ticker, annualDividends, currentPrice, dividendYield = yield });
            logRequest.StatusCode = 200;
            logRequest.IsSuccess = true;
            await _loggingServiceV2.LogRestSuccessAsync<PortfolioAnalyserService>(nameof(FetchDividendYieldFromYahooAsync), logRequest);

            return Math.Round(yield, 2);
        }
        catch (Exception ex) when (!ex.IsFatal())
        {
            logRequest.IsSuccess = false;
            await _loggingServiceV2.LogRestFailureAsync<PortfolioAnalyserService>(nameof(FetchDividendYieldFromYahooAsync), logRequest, ex);
            return 0;
        }
    }

    private static List<DripYearProjection> CalculateDripProjections(List<StockHolding> holdings, int years)
    {
        // Weighted dividend yield across the portfolio
        var weightedYield = holdings.Sum(h => (h.WeightPercent / 100m) * (h.DividendYield / 100m));

        // Weighted annual growth rate (using performance% as proxy for annual appreciation)
        var weightedGrowth = holdings.Sum(h => (h.WeightPercent / 100m) * (h.PerformancePercent / 100m));
        weightedGrowth = Math.Clamp(weightedGrowth, -0.20m, 0.30m);

        var projections = new List<DripYearProjection>();

        // Start with $100,000 baseline to show relative DRIP impact
        const decimal startingPortfolio = 100_000m;
        var dripValue = startingPortfolio;
        var noDripValue = startingPortfolio;
        var totalDividends = 0m;

        for (int year = 1; year <= years; year++)
        {
            // Dividends for the year (paid quarterly)
            var dripDividends = 0m;
            var noDripDividends = 0m;

            for (int quarter = 1; quarter <= 4; quarter++)
            {
                var dripQuarterDiv = dripValue * (weightedYield / 4m);
                var noDripQuarterDiv = noDripValue * (weightedYield / 4m);

                dripDividends += dripQuarterDiv;
                noDripDividends += noDripQuarterDiv;

                // DRIP: reinvest dividends back into portfolio
                dripValue += dripQuarterDiv;
                // No DRIP: dividends are paid out, not reinvested (still counted)
            }

            // Price appreciation applied to both
            dripValue *= (1 + weightedGrowth);
            noDripValue *= (1 + weightedGrowth);

            totalDividends += dripDividends;

            projections.Add(new DripYearProjection
            {
                Year = year,
                ValueWithDrip = Math.Round(dripValue, 2),
                ValueWithoutDrip = Math.Round(noDripValue + (noDripDividends * year), 2),
                DividendsEarned = Math.Round(dripDividends, 2),
                TotalDividendsToDate = Math.Round(totalDividends, 2)
            });
        }

        return projections;
    }
}
