# C4 Component Diagrams

> **Last Updated:** 2026-12-06

## Controllers and Business Logic (Level 3)

```mermaid
graph TB
    subgraph Controllers[LiPi.Web - Controllers]
        HomeCtrl[HomeController]
        AcctCtrl[AccountController]
        CGCtrl[CompoundGrowthController]
        CGGCtrl[CompoundGrowthGuideController]
        MortCtrl[MortgageController]
        PortCtrl[PortfolioAnalyserController<br/>PortfolioAccess]
        ChartCtrl[PortfolioChartingController<br/>PortfolioAccess]
        DevCtrl[DevotionalController<br/>GitaAccess]
        WxCtrl[WeatherController]
    end

    subgraph BL[LiPi.BL - Business Logic]
        CGCalc[CompoundGrowthCalculator]
        CGGuide[CompoundGrowthGuideCalculator]
        Mortgage[AmortizationCalculator]
        Portfolio[PortfolioInputProcessor]
        Gita[GitaService]
    end

    subgraph Sa[LiPi.Sa - Service Access]
        PortSa[PortfolioAnalyserService]
        ChartSa[PortfolioChartingService]
        WxSa[WeatherService]
        BlobSa[BlobStorageService]
        GitaRepo[GitaCommentRepository]
    end

    Auth[Auth/SocialAuthenticationExtensions<br/>Cookie + Google, allowlist policies]

    AcctCtrl -.->|Google scheme registered by| Auth
    CGCtrl --> CGCalc
    CGGCtrl --> CGGuide
    MortCtrl --> Mortgage
    PortCtrl --> Portfolio
    PortCtrl --> PortSa
    ChartCtrl --> ChartSa
    DevCtrl --> Gita
    WxCtrl --> WxSa
    Gita --> BlobSa
    Gita --> GitaRepo
```

## Service Access Components (Level 3)

```mermaid
graph TB
    subgraph Sa[LiPi.Sa - Service Access]
        Blob[BlobStorageService]
        PortSa[PortfolioAnalyserService]
        ChartSa[PortfolioChartingService]
        GitaRepo[GitaCommentRepository]
        Weather[WeatherService]
    end

    subgraph External
        AzBlob[(Azure Blob)]
        AzTable[(Azure Table)]
        LocalFiles[(Local files<br/>dev only)]
        Finnhub[Finnhub API]
        Yahoo[Yahoo Finance]
        OpenMeteo[Open-Meteo]
    end

    Blob --> AzBlob
    Blob --> LocalFiles
    GitaRepo --> AzTable
    PortSa --> Finnhub
    PortSa -->|fallback| Yahoo
    ChartSa --> Finnhub
    ChartSa -->|fallback| Yahoo
    Weather --> OpenMeteo
```

## FuncHelper: Middleware and Service Registry (Level 3)

```mermaid
graph LR
    subgraph Middleware[LiPi.FuncHelper.Middleware]
        Session[SessionTrackingMiddleware]
        WebLog[WebLoggingMiddleware]
        Auth[AuthMiddleware]
        Flush[SerilogFlushMiddleware]
        StaticFilter[StaticFileFilter]
        Resilience[HttpResilienceExtensions]
        FuncLog[FuncLoggingMiddleware<br/>Azure Functions only]
    end

    subgraph Registry[LiPi.FuncHelper.ServiceRegistry]
        Services[LiPiServiceExtensions<br/>AddLiPiServices, UseLiPiMiddleware,<br/>config + secrets file]
        Health[LiPiHealthCheckExtensions]
        Security[LiPiSecurityExtensions<br/>Data Protection, forwarded headers,<br/>headers, rate limiting]
        Logging[LiPiLoggingExtensions<br/>Serilog sinks, ILoggingService]
    end

    Services --> Logging
    Services --> Session
    Services --> WebLog
    Services --> Auth
    Services --> Flush
    Services --> Resilience
    WebLog --> StaticFilter
    Auth --> StaticFilter
```

`UseLiPiMiddleware()` runs `SessionTrackingMiddleware` → `WebLoggingMiddleware` → `AuthMiddleware` → `SerilogFlushMiddleware` (class `SerilogFlushMiddleware` lives in `TelemetryFlushMiddleware.cs`). `FuncLoggingMiddleware` is for Azure Functions hosts and isn't used by the web app.
