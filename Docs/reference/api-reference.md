# API Reference

> **Last Updated:** 2026-12-06

All routes use the conventional pattern `{controller=Home}/{action=Index}/{id?}`. Every POST needs an antiforgery token (global `AutoValidateAntiforgeryTokenAttribute`). Routes marked *sliding* use the stricter `sliding` rate-limit policy (30 requests/min per IP); everything else falls under the global limit of 100 requests/min per IP.

## Controllers (MVC Routes)

### HomeController

| Route | Method | Access | Description |
|-------|--------|--------|-------------|
| `/` | GET | Anyone (*sliding*) | Home page |
| `/Home/Privacy` | GET | Anyone | Privacy policy |
| `/Home/Error` | GET | Anyone | Error page with request ID (not cached) |
| `/Home/PageNotFound` | GET | Anyone | Not-found page; returns 404 |

### AccountController

| Route | Method | Access | Description |
|-------|--------|--------|-------------|
| `/Account/Login?returnUrl=` | GET | Anyone | Sign-in page with the "Sign in with Google" button, or a notice when Google isn't configured |
| `/Account/ExternalLogin?returnUrl=` | POST | Anyone (*sliding*) | Starts the Google sign-in round trip. Only local return URLs are honoured |
| `/signin-google` | GET | Google callback | Handled by the Google authentication handler; sets the auth cookie |
| `/Account/AccessDenied` | GET | Anyone | Shown to signed-in users who aren't on the allowlist for the page they opened |
| `/Account/Logout` | POST | Anyone | Signs out and redirects to the home page |

### CompoundGrowthController

| Route | Method | Access | Description |
|-------|--------|--------|-------------|
| `/CompoundGrowth` | GET | Anyone | Calculator form with defaults |
| `/CompoundGrowth` | POST | Anyone | Calculates projections (`CompoundGrowthViewModel`) |

### CompoundGrowthGuideController

| Route | Method | Access | Description |
|-------|--------|--------|-------------|
| `/CompoundGrowthGuide` | GET | Anyone | Scenarios calculated for the default portfolio value and return |
| `/CompoundGrowthGuide` | POST | Anyone | Recalculates scenarios for the posted values |

### MortgageController

| Route | Method | Access | Description |
|-------|--------|--------|-------------|
| `/Mortgage` | GET | Anyone | Amortization calculator form |
| `/Mortgage` | POST | Anyone | Builds the schedule, annual summary and key metrics |

### PortfolioAnalyserController

Policy `PortfolioAccess`: signed in, email on `LIPI_PORTFOLIO_ALLOWED_EMAILS`.

| Route | Method | Description |
|-------|--------|-------------|
| `/PortfolioAnalyser` | GET | Analysis input form |
| `/PortfolioAnalyser` | POST (*sliding*) | Form fields `tickers[]`, `weights[]`, `years` (default 10), `dripEnabled` (default `true`). Returns performance against S&P 500 and NASDAQ, dividend yields and DRIP projections |

### PortfolioChartingController

Policy `PortfolioAccess`.

| Route | Method | Description |
|-------|--------|-------------|
| `/PortfolioCharting` | GET | Chart form |
| `/PortfolioCharting` | POST (*sliding*) | Form fields `tickers[]`, `weights[]`, `comparisonSymbols[]`, `years` (default 5). Needs at least one ticker and one weight per ticker |

### DevotionalController

Policy `GitaAccess`: signed in, email on `LIPI_GITA_ALLOWED_EMAILS`.

| Route | Method | Description |
|-------|--------|-------------|
| `/Devotional/BhagavadGita?chapter=1` | GET | Verses and comments for a chapter (1–18, default 1) |
| `/Devotional/AddComment` | POST | Form fields `verseId`, `comment`, `chapter`. The author is the signed-in account name. With `X-Requested-With: XMLHttpRequest` it returns JSON; otherwise it redirects to the chapter |

`AddComment` JSON responses:

```json
{ "success": true, "userName": "Priya Sharma", "comment": "Beautiful verse.", "date": "Dec 06, 2026 14:05" }
```

```json
{ "success": false, "message": "Comments are unavailable right now. Please try again later." }
```

### WeatherController

| Route | Method | Access | Description |
|-------|--------|--------|-------------|
| `/Weather` | GET | Anyone | ZIP code form |
| `/Weather` | POST | Anyone (*sliding*) | Form field `zipCode`. Returns current conditions and a 7-day forecast, or "Please enter a zip code." when blank |

## Health Endpoints

Both allow anonymous access.

| Route | Checks | Response |
|-------|--------|----------|
| `/health` | `self` (tag `live`) | Minimal status |
| `/health/ready` | `azure-blob-storage`, `azure-table-storage` (tag `ready`; registered only when `LIPI_BLOB_STORAGE_URI` is set) | Status per check, without exception details |

## Business Logic Interfaces (`LiPi.BL`)

### ICompoundGrowthCalculator
```csharp
CompoundGrowthViewModel Calculate(CompoundGrowthViewModel model);
```

### ICompoundGrowthGuideCalculator
```csharp
CompoundGrowthGuideViewModel Calculate(CompoundGrowthGuideViewModel model);
```

### IAmortizationCalculator
```csharp
MortgageViewModel Calculate(MortgageViewModel model);
decimal CalculateMonthlyPI(decimal loanAmount, decimal monthlyRate, int totalMonths);
decimal CalculateTotalInterest(decimal loanAmount, decimal monthlyRate, int totalMonths, decimal monthlyPI);
MortgageViewModel BuildAmortization(MortgageViewModel model, decimal monthlyRate, int maxMonths, decimal propertyTaxAnnual);
MortgageViewModel CalculateKeyMetrics(MortgageViewModel model);
```

### IPortfolioInputProcessor
```csharp
// Pairs tickers with weights and validates them. ErrorMessage is null when the input is valid.
(List<StockHolding> Holdings, string? ErrorMessage) ProcessInput(List<string>? tickers, List<decimal>? weights);
```

### IGitaService
```csharp
// Verses from the chapter CSV (cached 30 min) plus comments; sets VersesUnavailable / CommentsUnavailable on storage failure.
Task<GitaChapterViewModel> GetChapterAsync(int chapterNo);
// Returns Success = false (with ErrorMessage on a storage failure) instead of throwing.
Task<AddCommentResult> AddCommentAsync(string verseId, string userName, string comment);
```

## Service Access Interfaces (`LiPi.Sa`)

### IBlobStorageService
```csharp
// In the dev environment these read and write local files instead of Blob Storage.
Task<string> GetBlobContentAsync(string containerName, string blobPath);
Task<Stream> GetBlobStreamAsync(string containerName, string blobPath);
Task UploadBlobAsync(string containerName, string blobPath, string content, string contentType = "application/octet-stream");
Task UploadBlobAsync(string containerName, string blobPath, Stream stream, string contentType = "application/octet-stream");
Task<bool> DeleteBlobAsync(string containerName, string blobPath);
Task<bool> BlobExistsAsync(string containerName, string blobPath);
```

### IPortfolioAnalyserService
```csharp
// Finnhub quotes, candles and metrics, with Yahoo Finance fallback. Errors come back in ErrorMessage.
Task<PortfolioAnalyserViewModel> AnalysePortfolioAsync(List<StockHolding> holdings, int years = 10, bool dripEnabled = true);
```

### IPortfolioChartingService
```csharp
Task<PortfolioChartingViewModel> GetChartDataAsync(List<string> tickers, List<decimal> weights, List<string> comparisonSymbols, int years = 5);
```

### IGitaCommentRepository
```csharp
// Table GitaCommentTracker; PartitionKey = verse ID, RowKey = new GUID. A missing table reads as no comments.
Task<List<GitaCommentEntity>> GetCommentsForVerseAsync(string verseId);
// Creates the table on first write.
Task AddCommentAsync(string verseId, string userName, string comment);
```

### IWeatherService
```csharp
// Open-Meteo geocoding, then the forecast API (Fahrenheit, mph, 7 days).
Task<WeatherViewModel> GetWeatherByZipCodeAsync(string zipCode);
```

## Logging (`LiPi.Logging`)

`ILoggingService` methods are listed in the [Logging Service Usage Guide](../LoggingServiceV2-Usage.md).
