# Flowcharts

> **Last Updated:** 2026-12-06

## Request Processing Pipeline

Order as registered in `UI/LiPi.Web/Program.cs`. `dev` is the development environment name.

```mermaid
flowchart TD
    A([Incoming request]) --> B{Environment is dev?}
    B -->|No| C[Exception handler /Home/Error + HSTS]
    B -->|Yes| D[Status code pages]
    C --> D
    D --> E[Forwarded headers<br/>trusted networks only]
    E --> F{LIPI_FORCE_HTTPS_SCHEME?}
    F -->|true| G[Set scheme to https]
    F -->|false| H[HTTPS redirection]
    G --> H
    H --> I[Security headers + CSP]
    I --> J{Environment is dev?}
    J -->|No| K[Response compression]
    J -->|Yes| L[Routing]
    K --> L
    L --> M{Rate limit exceeded?}
    M -->|Yes| N([429 Too Many Requests])
    M -->|No| O[Authentication: read auth cookie]
    O --> P[Session tracking → Web logging → AuthMiddleware → Serilog flush]
    P --> Q{Endpoint has a policy?<br/>PortfolioAccess / GitaAccess}
    Q -->|No| T[Controller action]
    Q -->|Yes| R{Signed in?}
    R -->|No| S1([302 → /Account/Login])
    R -->|Yes| S{Email on the allowlist?}
    S -->|No| S2([302 → /Account/AccessDenied])
    S -->|Yes| T
    T --> U([View / JSON / redirect])
```

The authorization check runs inside the endpoint routing step. It is drawn after the LiPi middleware because that is where its result shows up.

## Compound Growth Calculation

```mermaid
flowchart TD
    A([POST /CompoundGrowth]) --> B{Antiforgery token valid?}
    B -->|No| X([400 Bad Request])
    B -->|Yes| C[CompoundGrowthCalculator.Calculate]
    C --> D[Resolve display values × multipliers]
    D --> E[Loop: year 1 to ProjectionYears]
    E --> F[Apply monthly contributions and annual return]
    F --> G{More years?}
    G -->|Yes| E
    G -->|No| H[Build projection, milestone, doubling,<br/>crossover and free-money tables]
    H --> I([View with results])
```

## Portfolio Analysis

```mermaid
flowchart TD
    A([POST /PortfolioAnalyser]) --> B[PortfolioInputProcessor.ProcessInput]
    B --> C{Input valid?}
    C -->|No| D([View with ErrorMessage])
    C -->|Yes| E[Loop: each holding]
    E --> F[Finnhub /quote: price and day change]
    F --> G[Dividend yield: Finnhub /stock/metric]
    G --> G1{Found?}
    G1 -->|No| G2[Yahoo Finance dividends]
    G1 -->|Yes| H
    G2 --> H{More holdings?}
    H -->|Yes| E
    H -->|No| I[Monthly history per holding:<br/>Finnhub candles, else Yahoo chart]
    I --> J[Weighted portfolio performance]
    J --> K[Benchmarks SPY / QQQ:<br/>Finnhub, else Yahoo, else simulated]
    K --> L[DRIP projections]
    L --> M([View with analysis])
    E -. any exception .-> Z([View with ErrorMessage; failure logged])
```

## Bhagavad Gita Comment

```mermaid
flowchart TD
    A([POST /Devotional/AddComment]) --> B{Signed in and on Gita allowlist?}
    B -->|No| C([302 → Login or AccessDenied])
    B -->|Yes| D[Author = signed-in account name]
    D --> E{verseId, name and comment non-blank?}
    E -->|No| F[Result: Success = false]
    E -->|Yes| G[Add entity to Table Storage<br/>table created on first write]
    G --> H{Stored?}
    H -->|No| I[Result: Success = false, ErrorMessage]
    H -->|Yes| J[Result: Success = true]
    F --> K{AJAX request?}
    I --> K
    J --> K
    K -->|Yes| L([JSON result])
    K -->|No| M([302 → chapter page])
```
