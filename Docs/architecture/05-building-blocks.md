# 5. Building Block View

> **Last Updated:** 2026-12-06

## 5.1 Solution Structure

```
LiPi.slnx
├── UI/
│   └── LiPi.Web          → ASP.NET Core MVC (Razor Views)
├── Common/
│   ├── LiPi.Config            → App constants, settings, environment configs
│   ├── LiPi.Dto               → View models and data transfer objects
│   ├── LiPi.Global            → Shared utilities (currently empty)
│   ├── LiPi.Logging           → Custom structured logging framework
│   ├── LiPi.Sa                → Service Access (Azure Storage, external APIs)
│   ├── LiPi.BL                → Business Logic (calculators, processors)
│   └── LiPi.FuncHelper        → Middleware, DI service registry, security
└── Tests/
    ├── LiPi.BL.Tests
    ├── LiPi.FuncHelper.Tests
    ├── LiPi.Sa.Tests
    ├── LiPi.Global.Tests
    ├── LiPi.Logging.Tests
    ├── LiPi.Web.Tests
    ├── LiPi.TestsHelper
    └── LiPi.Manual.ConsoleApp
```

## 5.2 Project Responsibilities

| Project | Responsibility |
|---------|---------------|
| **LiPi.Web** | HTTP request handling, routing, views, Google sign-in and allowlist policies (`Auth/SocialAuthenticationExtensions`) |
| **LiPi.BL** | Domain calculations (compound growth, mortgage, portfolio, Gita) |
| **LiPi.Sa** | External service integration (Blob and Table Storage, Finnhub, Yahoo Finance, Open-Meteo) |
| **LiPi.FuncHelper** | Middleware stack, DI composition root, security/health extensions |
| **LiPi.Config** | `AppConstants`, `AppSettings`, environment-specific JSON configs |
| **LiPi.Dto** | View models for each feature domain |
| **LiPi.Logging** | `ILoggingService` and typed log request DTOs; Serilog sinks are configured in `LiPi.FuncHelper` |

## 5.3 Feature Modules

### Finance
- **Compound Growth** — Projects investment growth with configurable parameters
- **Compound Growth Guide** — Educational compound growth scenarios
- **Mortgage** — Amortization schedule calculator

### Portfolio
- **Portfolio Analyser** — Weighted portfolio performance, dividend yield and DRIP projections (Finnhub, Yahoo Finance fallback). `PortfolioAccess` policy
- **Portfolio Charting** — Portfolio performance chart against comparison symbols. `PortfolioAccess` policy

### Devotional
- **Bhagavad Gita** — Verses from CSV files in Blob Storage, with comments in Azure Table Storage. `GitaAccess` policy

### Utilities
- **Weather** — Current conditions and 7-day forecast for a ZIP code (Open-Meteo)
