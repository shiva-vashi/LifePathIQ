# C4 Container Diagram

> **Last Updated:** 2026-12-06

## Container View (Level 2)

```mermaid
graph TB
    User[👤 User]

    subgraph ACA[Azure Container Apps - sv-dev]
        subgraph WebApp[LiPi.Web Container - port 8080]
            UI[UI Layer<br/>Controllers, Razor Views,<br/>Google sign-in + policies]
            BL[Business Logic<br/>Calculators, input processor,<br/>Gita service]
            Sa[Service Access<br/>Storage + HTTP clients]
            FH[FuncHelper<br/>Middleware, DI, security,<br/>health checks]
            Config[Config<br/>Constants, AppSettings]
            Logging[Logging<br/>ILoggingService + Serilog]
            Dto[DTOs<br/>View Models]
        end
    end

    Google[Google OAuth]
    AzureBlob[(Azure Blob Storage)]
    AzureTable[(Azure Table Storage)]
    Finnhub[Finnhub API]
    Yahoo[Yahoo Finance]
    OpenMeteo[Open-Meteo]

    User -->|HTTPS| UI
    UI -->|Sign-in redirect| Google
    UI --> BL
    UI --> Sa
    UI --> FH
    BL --> Sa
    Sa --> AzureBlob
    Sa --> AzureTable
    Sa --> Finnhub
    Sa --> Yahoo
    Sa --> OpenMeteo
    Logging -->|Serilog sink| AzureBlob
    FH -->|Data Protection keys| AzureBlob
```

The Portfolio and Weather controllers call `LiPi.Sa` services directly; the other features go through `LiPi.BL`.

## Container Descriptions

| Container | Technology | Purpose |
|-----------|-----------|---------|
| LiPi.Web | ASP.NET Core 10 (Docker image `veerendrahari/lipi-web`) | Single deployable unit hosting all layers |
| Azure Blob Storage | Azure PaaS | Gita verse CSVs, Serilog logs, Data Protection keys |
| Azure Table Storage | Azure PaaS | Gita comments (`GitaCommentTracker`) |
| dp-keys volume | Docker volume | Data Protection keys when run with Compose or in `dev` |
