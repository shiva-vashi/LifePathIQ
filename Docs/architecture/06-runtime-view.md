# 6. Runtime View

> **Last Updated:** 2026-12-06

## 6.1 HTTP Request Pipeline

Middleware runs in the order `Program.cs` registers it. Response compression and the exception handler are skipped in the `dev` environment.

```mermaid
sequenceDiagram
    actor User
    participant Browser
    participant Kestrel
    participant Middleware
    participant Controller
    participant BL
    participant Sa
    participant External

    User->>Browser: Navigate to page
    Browser->>Kestrel: HTTP request (port 8080 in the container)
    Kestrel->>Middleware: ExceptionHandler + HSTS (not in dev)
    Middleware->>Middleware: StatusCodePages (re-execute /Home/PageNotFound)
    Middleware->>Middleware: ForwardedHeaders → ForceHttpsScheme → HttpsRedirection → SecurityHeaders
    Middleware->>Middleware: ResponseCompression (not in dev)
    Middleware->>Middleware: Routing → RateLimiter
    Middleware->>Middleware: Authentication (cookie) → Authorization
    Middleware->>Middleware: SessionTracking → WebLogging → AuthMiddleware → SerilogFlush
    Middleware->>Controller: Endpoint ([Authorize] policy checked here)
    Controller->>BL: Call business logic
    BL->>Sa: Fetch external data (if needed)
    Sa->>External: Azure Storage / API call
    External-->>Sa: Response
    Sa-->>BL: Processed data
    BL-->>Controller: Result
    Controller-->>Browser: Razor View (HTML)
```

## 6.2 Compound Growth Calculation Flow

```mermaid
sequenceDiagram
    actor User
    participant Controller as CompoundGrowthController
    participant Calc as CompoundGrowthCalculator

    User->>Controller: POST /CompoundGrowth (form data + antiforgery token)
    Controller->>Calc: Calculate(model)
    Calc->>Calc: Projections, milestones, doubling and crossover tables
    Calc-->>Controller: CompoundGrowthViewModel
    Controller-->>User: View with projection tables
```

The controller doesn't check `ModelState`; the calculator works from the posted values and their defaults.

## 6.3 Portfolio Analysis Flow

Requires a signed-in user whose email is on `LIPI_PORTFOLIO_ALLOWED_EMAILS`.

```mermaid
sequenceDiagram
    actor User
    participant Controller as PortfolioAnalyserController
    participant BL as PortfolioInputProcessor
    participant Sa as PortfolioAnalyserService
    participant Finnhub as Finnhub API
    participant Yahoo as Yahoo Finance

    User->>Controller: POST tickers, weights, years, DRIP
    Controller->>BL: ProcessInput(tickers, weights)
    alt Invalid input
        BL-->>Controller: ErrorMessage
        Controller-->>User: Form with error
    else Valid input
        BL-->>Controller: Holdings
        Controller->>Sa: AnalysePortfolioAsync(holdings, years, dripEnabled)
        loop Each holding
            Sa->>Finnhub: GET /quote, /stock/metric
            Sa->>Yahoo: Dividend yield (if Finnhub has none)
        end
        Sa->>Finnhub: GET /stock/candle (holdings, SPY, QQQ)
        Sa->>Yahoo: Chart history (if Finnhub returns nothing)
        Sa->>Sa: Weighted performance + DRIP projections
        Sa-->>Controller: PortfolioAnalyserViewModel
        Controller-->>User: Analysis view
    end
```

## 6.4 Bhagavad Gita Flow

Requires a signed-in user whose email is on `LIPI_GITA_ALLOWED_EMAILS`.

```mermaid
sequenceDiagram
    actor User
    participant Controller as DevotionalController
    participant Gita as GitaService
    participant Cache as IMemoryCache
    participant Blob as BlobStorageService
    participant Repo as GitaCommentRepository

    User->>Controller: GET /Devotional/BhagavadGita?chapter=2
    Controller->>Gita: GetChapterAsync(2)
    Gita->>Cache: Chapter CSV cached?
    alt Not cached
        Gita->>Blob: Read bhagavad_gita_chapter_2.csv
        Blob-->>Gita: CSV (local file in dev)
    end
    Gita->>Repo: Comments for each verse
    Repo-->>Gita: Comments (missing table = none)
    Gita-->>Controller: GitaChapterViewModel
    Controller-->>User: Verses + comments
    Note over Gita,Repo: If storage fails, the page still renders with VersesUnavailable or CommentsUnavailable set
```

A comment is posted with `POST /Devotional/AddComment`. The author is the signed-in account name. AJAX requests get JSON back; other requests are redirected to the chapter.

Sign-in is shown in [Sequence Diagrams → Authentication Flow](../diagrams/sequences.md#authentication-flow).
