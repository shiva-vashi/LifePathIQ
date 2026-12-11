# LifePathIQ (LiPi)

> **Last Updated:** 2026-12-11 | **Framework:** .NET 11 | **Solution:** `LiPi.slnx`

[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)
[![Build and Test](https://github.com/shiva-vashi/LifePathIQ/actions/workflows/build-and-test.yml/badge.svg?branch=stage)](https://github.com/shiva-vashi/LifePathIQ/actions/workflows/build-and-test.yml)

LifePathIQ is a server-rendered ASP.NET Core MVC web app with personal finance and wellness tools: a compound growth calculator and guide, a mortgage amortization calculator, a weather lookup, a stock portfolio analyser and chart, and the Bhagavad Gita with verse comments. Visitors sign in with Google. The Portfolio and Bhagavad Gita pages are limited to separate email allowlists. The app runs as a Docker container on Azure Container Apps and keeps its data in Azure Blob and Table Storage.

**Live site:** <https://www.shiva-vashi.com/>

## Quick start

You need the .NET 11 SDK (see `global.json`). Docker Desktop is optional.

1. Clone the repository and build it:

   ```powershell
   git clone git@github.com:shiva-vashi/LifePathIQ.git
   ```

   ```powershell
   cd LifePathIQ; dotnet build LiPi.slnx
   ```

2. Create your secrets file from the template, then fill in the values you need:

   ```powershell
   Copy-Item UI/LiPi.Web/secrets.template.json UI/LiPi.Web/secrets.json
   ```

3. Run the web app. The `https` launch profile listens on `https://localhost:7096`:

   ```powershell
   dotnet run --project UI/LiPi.Web --launch-profile https
   ```

4. Run the tests:

   ```powershell
   dotnet test LiPi.slnx
   ```

The calculators and weather pages work without any secrets. Sign-in needs a Google OAuth client, the Portfolio pages need a Finnhub key, and the Gita pages need an Azure login with storage access. See [Getting Started](Docs/guides/getting-started.md) for details.

## Project structure

```text
LiPi.slnx
├── UI/LiPi.Web            ASP.NET Core MVC app: controllers, Razor views, Google sign-in
├── Common/
│   ├── LiPi.BL            Business logic: calculators, portfolio input, Gita service
│   ├── LiPi.Sa            Service access: Blob and Table Storage, Finnhub, Yahoo Finance, Open-Meteo
│   ├── LiPi.FuncHelper    Middleware, DI registration, security, health checks
│   ├── LiPi.Logging       Structured logging service (Serilog to Azure Blob or local files)
│   ├── LiPi.Config        Constants, AppSettings, appsettings.{env}.json
│   ├── LiPi.Dto           View models
│   └── LiPi.Global        Shared utilities (empty)
├── Tests/                 xUnit test projects, test helpers, manual console app
├── Scripts/               Deployment, analysis and security-scan scripts
├── _Automation/           ARM templates and repository setup scripts
└── Docs/                  Documentation (start at Docs/INDEX.md)
```

## Documentation

| Topic | Link |
|-------|------|
| Documentation home | [Docs/INDEX.md](Docs/INDEX.md) |
| Architecture (Arc42) | [Introduction & Goals](Docs/architecture/01-introduction.md) |
| Local setup | [Getting Started](Docs/guides/getting-started.md) |
| Development workflow and CI | [Development Guide](Docs/guides/development.md) |
| Google sign-in setup | [Setting Up Google Sign-In](Docs/guides/google-sign-in.md) |
| Settings and secrets | [Configuration Reference](Docs/reference/configuration.md) |
| Releases and Azure deployment | [Deployment Guide](Docs/operations/deployment.md) |
| Change history | [CHANGELOG.md](CHANGELOG.md) |

## Contributing

Branch from `stage` and open pull requests into `stage`; only `stage` merges into `main`. See [CONTRIBUTING.md](CONTRIBUTING.md).

## License

Released under the [MIT License](LICENSE). Copyright (c) 2026 Shiva-Vashi.
