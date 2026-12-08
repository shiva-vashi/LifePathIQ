# 1. Introduction & Goals

> **Last Updated:** 2026-12-06

## 1.1 Purpose

**LifePathIQ (LiPi)** is a personal finance and wellness web application built on ASP.NET Core MVC (.NET 10). It provides:

- **Finance tools:** a compound growth calculator, a compound growth guide, and a mortgage amortization calculator
- **Portfolio tools:** a stock portfolio analyser (with dividend reinvestment projections) and a portfolio chart against market benchmarks
- **Weather:** current conditions and a 7-day forecast for a ZIP code
- **Devotional content:** the Bhagavad Gita, chapter by chapter, with comments on each verse

Visitors sign in with their Google account. The Portfolio and Bhagavad Gita pages are limited to two separate email allowlists. The calculators, weather and home pages are open to everyone.

## 1.2 Quality Goals

| Priority | Quality Attribute | Description |
|----------|------------------|-------------|
| 1 | **Security** | Google sign-in, per-area email allowlists, CSRF protection, rate limiting, strict security headers, secrets kept out of git |
| 2 | **Reliability** | Health checks, structured logging, HTTP resilience, graceful degradation when Azure Storage is unreachable |
| 3 | **Maintainability** | Layered architecture, separation of concerns, central build configuration, 80% coverage gate in CI |
| 4 | **Performance** | Response compression, memory caching of Gita verses, static asset optimization |
| 5 | **Deployability** | Single Docker image, environment-based configuration, Azure Container Apps |

## 1.3 Stakeholders

| Role | Concern |
|------|---------|
| Product Owner | Feature delivery, user experience |
| Developer | Code maintainability, testability, local dev experience |
| DevOps | Releases, Azure Container Apps configuration, secrets, monitoring |
| End User | Fast page loads, accurate calculations, private access to Portfolio and Gita pages |

## 1.4 Solution Overview

The application is structured as a layered .NET solution:

- **UI Layer** (`LiPi.Web`): ASP.NET Core MVC with Razor Views and Google sign-in
- **Business Logic** (`LiPi.BL`): calculators, portfolio input validation, Gita service
- **Service Access** (`LiPi.Sa`): Azure Blob and Table Storage, Finnhub, Yahoo Finance and Open-Meteo clients
- **Common Libraries:** `LiPi.Config`, `LiPi.Dto`, `LiPi.Logging`, `LiPi.FuncHelper` (middleware and DI registration)

See [Building Block View](05-building-blocks.md) for details.
