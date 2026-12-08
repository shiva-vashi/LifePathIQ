# Data Models

> **Last Updated:** 2026-12-06

## View Models (`LiPi.Dto`)

### Finance

| Model | Purpose |
|-------|---------|
| `CompoundGrowthViewModel` | Compound growth input (display value × multiplier pairs, return %, years) and results: four projection series, milestone, doubling, crossover and free-money tables, Rule of 72 |
| `CompoundGrowthGuideViewModel` | Guide input (portfolio value, return %) and results: contribution scenarios (`ScenarioRow`) and daily swing table (`SwingRow`) |

### Mortgage

| Model | Purpose |
|-------|---------|
| `MortgageViewModel` | Loan inputs (price, down payment, rate, term, taxes, insurance, PMI, HOA, extra and one-time payments) and results (payments, payoff date, interest saved, PMI cancel date, break-even, schedule) |
| `OneTimePayment` | Extra payment in a given month and year |
| `AmortizationRow` | One month of the schedule: payment split, balance, LTV |
| `AnnualSummaryRow` | Yearly totals of the schedule |

### Portfolio

| Model | Purpose |
|-------|---------|
| `PortfolioAnalyserViewModel` | Holdings, years, DRIP flag; portfolio, S&P 500 and NASDAQ performance; DRIP projections and totals; `ErrorMessage` |
| `StockHolding` | Ticker, weight %, current price, performance %, dividend yield |
| `PerformanceDataPoint` | Label (month) and cumulative value |
| `DripYearProjection` | Value with and without dividend reinvestment for one year |
| `PortfolioChartingViewModel` | Tickers, weights, comparison symbols, years; chart `Labels` and `Series`; `ErrorMessage` |
| `ChartSeries` | Named data series with color and dashed flag |

### Devotional

| Model | Purpose |
|-------|---------|
| `GitaChapterViewModel` | Selected chapter, chapters 1–18, verses, and the `VersesUnavailable` / `CommentsUnavailable` flags |
| `GitaVerseViewModel` | One verse: ID, chapter and verse numbers, Sanskrit text, translation, meaning, comments |
| `VerseComment` | Comment text, author name and date |
| `AddCommentResult` | Outcome of posting a comment: success flag, author, text, formatted date, error message |

### Weather

| Model | Purpose |
|-------|---------|
| `WeatherViewModel` | ZIP code, location, current conditions, sunrise/sunset, UV index, weekly forecast, `ErrorMessage` |
| `DailyForecast` | One forecast day: min/max temperature, wind, precipitation, weather code, sunrise/sunset, UV |
| `GeoResult` | Geocoding result (record struct): latitude, longitude, location, country, state, county, time zone |
| `WeatherData` | Parsed forecast response (record struct) |

### Errors

| Model | Purpose |
|-------|---------|
| `ErrorViewModel` | Request ID shown on the error page |

## Logging DTOs (`LiPi.Logging`)

| Model | Purpose |
|-------|---------|
| `BaseLogRequest` | Shared fields: start/end time, level, success, attempt count, request type, target address, status code |
| `ActivityLogRequest` | Method-level activity: request, response, up to five `ReportingPair`s, app name, `MetaData` |
| `RestCallLogRequest` | Outbound HTTP call: resource, URL, method, headers, body, response |
| `DbLogRequest` | Database or storage operation: query, table, bucket, region |
| `MessageBrokerLogRequest` | Message broker operation: destination, message body and ID, region |
| `MethodLogRequest` | Method entry/exit logging |
| `LoggingRequest` | Full log entry built by `ILoggingService` and written to Serilog |
| `LoggingResponse` | Result of a logging call |
| `ExceptionData` | Structured exception capture |
| `MetaData` | Host and batch context (file counts, originator, Azure/AWS invocation details) |
| `ReportingPair` | Key/value pair for reporting |
| `LoggingLevel` | `Trace`, `Debug`, `Information`, `Warning`, `Error`, `Critical` |
| `RequestType` | Kind of target: `RestService`, `Database`, `BlobStorage`, `ServiceBus`, `CosmosDb`, ... |

## Storage Entities (`LiPi.Sa`)

| Entity | Storage | Keys | Fields |
|--------|---------|------|--------|
| `GitaCommentEntity` | Azure Table Storage, table `GitaCommentTracker` | `PartitionKey` = verse ID, `RowKey` = GUID | `UserName`, `Comment`, `CommentDate` |

Gita verses aren't stored as entities: they come from CSV files at `AppConfigs/devotional/bhagavad-gita/bhagavad_gita_chapter_{n}.csv` in the blob container (local copies in `dev`).

## Relationships

```mermaid
classDiagram
    class CompoundGrowthViewModel {
        +decimal InitialInvestment
        +decimal MonthlyContribution
        +decimal TargetAmount
        +decimal AnnualReturnPercent
        +int ProjectionYears
        +List~ProjectionYearRow~ ProjectionUserContributions
        +List~MilestoneRow~ MilestoneTimeline
        +List~DoublingRow~ DoublingTimeline
        +int? CrossoverYear
        +decimal FinalBalance
    }

    class MortgageViewModel {
        +decimal HomePrice
        +decimal DownPaymentValue
        +decimal InterestRate
        +int LoanTermYears
        +decimal LoanAmount
        +decimal TotalMonthlyPayment
        +List~OneTimePayment~ OneTimePayments
        +List~AmortizationRow~ AmortizationSchedule
        +List~AnnualSummaryRow~ AnnualSummary
    }

    class PortfolioAnalyserViewModel {
        +List~StockHolding~ Holdings
        +int Years
        +bool DripEnabled
        +List~PerformanceDataPoint~ PortfolioPerformance
        +List~PerformanceDataPoint~ SP500Performance
        +List~DripYearProjection~ DripProjections
        +string? ErrorMessage
    }

    class GitaChapterViewModel {
        +int SelectedChapter
        +List~GitaVerseViewModel~ Verses
        +bool VersesUnavailable
        +bool CommentsUnavailable
    }

    class GitaVerseViewModel {
        +string Id
        +int ChapterNo
        +int VerseNo
        +string SanskritText
        +string Translation
        +string Meaning
        +List~VerseComment~ Comments
    }

    class GitaCommentEntity {
        +string PartitionKey
        +string RowKey
        +string UserName
        +string Comment
        +DateTime CommentDate
    }

    MortgageViewModel "1" *-- "*" AmortizationRow
    MortgageViewModel "1" *-- "*" OneTimePayment
    PortfolioAnalyserViewModel "1" *-- "*" StockHolding
    GitaChapterViewModel "1" *-- "*" GitaVerseViewModel
    GitaVerseViewModel "1" *-- "*" VerseComment
    GitaCommentEntity ..> VerseComment : mapped to
```
