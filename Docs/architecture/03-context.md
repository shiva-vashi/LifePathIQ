# 3. Context & Scope

> **Last Updated:** 2026-12-06

## 3.1 System Context Diagram

```mermaid
C4Context
    title System Context - LifePathIQ

    Person(user, "Visitor", "Uses the calculators and weather pages")
    Person(member, "Allowlisted user", "Signed in with Google; email on the Portfolio and/or Gita allowlist")

    System(lipi, "LifePathIQ", "ASP.NET Core MVC web application for personal finance and wellness")

    System_Ext(google, "Google OAuth", "Sign in with Google")
    System_Ext(azureBlob, "Azure Blob Storage", "Gita verse CSVs, logs, Data Protection keys")
    System_Ext(azureTable, "Azure Table Storage", "Gita comments")
    System_Ext(finnhub, "Finnhub API", "Quotes, monthly candles, dividend metrics")
    System_Ext(yahoo, "Yahoo Finance", "Fallback price history and dividends")
    System_Ext(openMeteo, "Open-Meteo", "Geocoding and weather forecasts")

    Rel(user, lipi, "Uses", "HTTPS")
    Rel(member, lipi, "Uses", "HTTPS")
    Rel(lipi, google, "Redirects to for sign-in", "OAuth 2.0")
    Rel(lipi, azureBlob, "Reads verses, writes logs and keys", "HTTPS")
    Rel(lipi, azureTable, "Reads/writes comments", "HTTPS")
    Rel(lipi, finnhub, "Fetches stock data", "REST/HTTPS")
    Rel(lipi, yahoo, "Fetches price history", "REST/HTTPS")
    Rel(lipi, openMeteo, "Fetches weather", "REST/HTTPS")
```

## 3.2 External Systems

| System | Purpose | Protocol |
|--------|---------|----------|
| Google OAuth | Identity for "Sign in with Google" (`/signin-google` callback) | OAuth 2.0 / HTTPS |
| Azure Blob Storage | Gita verse CSVs (`AppConfigs/devotional/bhagavad-gita/`), Serilog log files, Data Protection keys (`data-protection-keys/keys.xml`) | HTTPS (Azure SDK, `DefaultAzureCredential`) |
| Azure Table Storage | Gita comments (table `GitaCommentTracker`) | HTTPS (Azure SDK, `DefaultAzureCredential`) |
| Finnhub API | Quotes, monthly candles and dividend metrics for the Portfolio pages (needs `LIPI_FINNHUB_API_KEY`) | REST/HTTPS |
| Yahoo Finance chart API | Fallback when Finnhub returns nothing: price history, the S&P 500 (`SPY`) and NASDAQ (`QQQ`) benchmarks, and dividend yield. If both fail, the benchmarks are simulated | REST/HTTPS |
| Open-Meteo | Geocoding (`geocoding-api.open-meteo.com`) and forecasts (`api.open-meteo.com`); no API key | REST/HTTPS |

In the `dev` environment, Gita verses and other blob reads come from local files copied to the build output instead of Blob Storage.

## 3.3 User Roles

| Role | Access |
|------|--------|
| Anonymous visitor | Home, Privacy, Compound Growth, Compound Growth Guide, Mortgage, Weather |
| Signed-in user | Same as anonymous; can sign out. Allowlisted pages show **Access denied** |
| Portfolio user | Signed in with an email on `LIPI_PORTFOLIO_ALLOWED_EMAILS` (policy `PortfolioAccess`): Portfolio Analyser and Portfolio Charting |
| Gita user | Signed in with an email on `LIPI_GITA_ALLOWED_EMAILS` (policy `GitaAccess`): Bhagavad Gita pages and comments |

The two allowlists are independent: being on one doesn't grant the other.
