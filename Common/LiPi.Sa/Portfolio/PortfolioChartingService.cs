using System.Text.Json;
using LiPi.Config.Configs;
using LiPi.Config.Configs.Appsettings;
using LiPi.Dto.Portfolio;
using LiPi.Logging;

namespace LiPi.Sa.Portfolio;

/// <summary>
/// Portfolio Charting Service - fetches historical performance data for a user portfolio
/// and comparison symbols (stocks, ETFs, indices) to render an overlay chart.
/// </summary>
public sealed class PortfolioChartingService : IPortfolioChartingService
{
    private static readonly string[] _defaultColors =
    [
        "#0d6efd", "#198754", "#dc3545", "#ffc107", "#6f42c1",
        "#20c997", "#fd7e14", "#0dcaf0", "#d63384", "#6610f2"
    ];

    private readonly HttpClient _httpClient;
    private readonly ILoggingService _loggingService;
    private readonly string _finnhubApiKey;

    public PortfolioChartingService(ILoggingService loggingService, HttpClient httpClient, IAppSettings appSettings)
    {
        _loggingService = loggingService;
        _httpClient = httpClient;
        _finnhubApiKey = !string.IsNullOrWhiteSpace(appSettings.FinnhubApiKey)
                                        ? appSettings.FinnhubApiKey
                                        : Environment.GetEnvironmentVariable(AppConstants.FinnhubApiKey) ?? "";
    }

    public async Task<PortfolioChartingViewModel> GetChartDataAsync(
        List<string> tickers,
        List<decimal> weights,
        List<string> comparisonSymbols,
        int years = 5)
    {
        var logRequest = new RestCallLogRequest
        {
            Resource = "FinnhubApi",
            HttpMethod = "GET"
        };

        try
        {
            var result = new PortfolioChartingViewModel
            {
                Tickers = tickers,
                Weights = weights,
                ComparisonSymbols = comparisonSymbols,
                Years = years
            };

            // Build portfolio series (weighted)
            var portfolioPoints = await FetchWeightedPortfolioPerformanceAsync(tickers, weights, years);

            if (portfolioPoints.Count > 0)
            {
                result.Labels = portfolioPoints.Select(p => p.Label).ToList();
                result.Series.Add(new ChartSeries
                {
                    Name = "Your Portfolio",
                    Data = portfolioPoints.Select(p => p.Value).ToList(),
                    Color = _defaultColors[0],
                    IsDashed = false
                });
            }

            // Add comparison series
            var colorIndex = 1;
            foreach (var symbol in comparisonSymbols.Where(s => !string.IsNullOrWhiteSpace(s)))
            {
                var displayName = GetDisplayName(symbol);
                var points = await FetchTickerPerformanceAsync(symbol, years);

                if (points.Count > 0)
                {
                    // Align labels if portfolio is empty
                    if (result.Labels.Count == 0)
                    {
                        result.Labels = points.Select(p => p.Label).ToList();
                    }

                    // Trim or pad to match labels length
                    var data = AlignSeries(points, result.Labels.Count);

                    result.Series.Add(new ChartSeries
                    {
                        Name = displayName,
                        Data = data,
                        Color = _defaultColors[colorIndex % _defaultColors.Length],
                        IsDashed = true
                    });
                }

                colorIndex++;
            }

            return result;
        }
        catch (Exception ex) when (!ex.IsFatal())
        {
            logRequest.IsSuccess = false;
            await _loggingService.LogRestFailureAsync<PortfolioChartingService>(nameof(GetChartDataAsync), logRequest, ex);

            return new PortfolioChartingViewModel
            {
                Tickers = tickers,
                Weights = weights,
                ComparisonSymbols = comparisonSymbols,
                Years = years,
                ErrorMessage = $"An error occurred: {ex.Message}"
            };
        }
    }

    private static string GetDisplayName(string symbol)
    {
        return symbol.ToUpperInvariant() switch
        {
            "SPY" => "S&P 500 (SPY)",
            "QQQ" => "NASDAQ 100 (QQQ)",
            "DIA" => "Dow Jones (DIA)",
            "IWM" => "Russell 2000 (IWM)",
            "VTI" => "Total Stock Market (VTI)",
            "BND" => "Total Bond Market (BND)",
            "GLD" => "Gold (GLD)",
            "SCHD" => "Schwab Dividend (SCHD)",
            "VYM" => "Vanguard High Div (VYM)",
            _ => symbol.ToUpperInvariant()
        };
    }

    private static List<decimal> AlignSeries(List<PerformanceDataPoint> points, int targetLength)
    {
        var data = points.Select(p => p.Value).ToList();
        if (data.Count > targetLength)
        {
            return data.Take(targetLength).ToList();
        }

        while (data.Count < targetLength)
        {
            data.Add(data.Count > 0 ? data[^1] : 0);
        }

        return data;
    }

    private async Task<List<PerformanceDataPoint>> FetchWeightedPortfolioPerformanceAsync(
        List<string> tickers, List<decimal> weights, int years)
    {
        var holdingPerformances = new List<(decimal Weight, List<PerformanceDataPoint> Points)>();

        for (int i = 0; i < tickers.Count; i++)
        {
            if (string.IsNullOrWhiteSpace(tickers[i]) || weights[i] <= 0)
            {
                continue;
            }

            var points = await FetchTickerPerformanceAsync(tickers[i].Trim().ToUpperInvariant(), years);
            holdingPerformances.Add((weights[i] / 100m, points));
        }

        if (holdingPerformances.Count == 0 || holdingPerformances.All(h => h.Points.Count == 0))
        {
            return [];
        }

        var minLength = holdingPerformances.Where(h => h.Points.Count > 0).Min(h => h.Points.Count);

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
        var points = await FetchTickerCandlesFromFinnhubAsync(ticker, years);
        if (points.Count > 0)
        {
            return points;
        }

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
}
