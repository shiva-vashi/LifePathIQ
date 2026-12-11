# C4 Context Diagram

> **Last Updated:** 2026-12-11

## System Context (Level 1)

```mermaid
graph TB
    User[👤 Visitor / signed-in user<br/>Uses financial tools, weather<br/>and devotional content]

    subgraph LifePathIQ[LifePathIQ System]
        WebApp[🌐 LiPi.Web<br/>ASP.NET Core MVC<br/>.NET 11]
    end

    Google[🔑 Google OAuth<br/>Sign in with Google]
    AzureBlob[(☁️ Azure Blob Storage<br/>Gita verses, logs,<br/>Data Protection keys)]
    AzureTable[(☁️ Azure Table Storage<br/>Gita comments)]
    Finnhub[📈 Finnhub API<br/>Quotes, candles, dividends]
    Yahoo[📉 Yahoo Finance<br/>Fallback price history]
    OpenMeteo[🌤️ Open-Meteo<br/>Geocoding & forecasts]

    User -->|HTTPS| WebApp
    WebApp -->|OAuth 2.0 redirect| Google
    WebApp -->|Azure SDK| AzureBlob
    WebApp -->|Azure SDK| AzureTable
    WebApp -->|REST/HTTPS| Finnhub
    WebApp -->|REST/HTTPS| Yahoo
    WebApp -->|REST/HTTPS| OpenMeteo
```

## Context Description

**LifePathIQ** is a personal finance and wellness web application that:

1. **Serves users** through a browser (ASP.NET Core MVC with Razor Views). Calculators and weather are public; Portfolio and Bhagavad Gita pages need Google sign-in and an allowlisted email
2. **Authenticates** with Google OAuth and keeps the session in an encrypted cookie; there is no user database
3. **Persists data** to Azure Table Storage (Gita comments) and Azure Blob Storage (Gita verse CSVs, logs, Data Protection keys)
4. **Fetches external data** from Finnhub and Yahoo Finance (stocks) and Open-Meteo (weather)
5. **Runs as a container** on Azure Container Apps

See [Context & Scope](../architecture/03-context.md) for the role and system tables.
