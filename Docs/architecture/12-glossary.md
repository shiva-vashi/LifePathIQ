# 12. Glossary

> **Last Updated:** 2026-12-06

## Domain Terms

| Term | Definition |
|------|-----------|
| Compound Growth | The effect of earning returns on previously earned returns over time |
| Rule of 72 | Quick estimate of the years needed to double money: 72 ÷ annual return % |
| Crossover year | The first year in which annual growth exceeds annual contributions |
| Amortization | Paying off a loan through scheduled payments; each payment splits into principal and interest |
| LTV (Loan-to-Value) | Loan balance as a percentage of the home's value; PMI can be cancelled at a set LTV |
| PMI | Private Mortgage Insurance, charged while LTV is above the cancel threshold |
| Portfolio Analysis | Evaluation of weighted stock holdings against the S&P 500 and NASDAQ |
| DRIP | Dividend Reinvestment Plan: dividends buy more shares instead of being paid out |
| Bhagavad Gita | Hindu scripture; the app shows its 18 chapters verse by verse with user comments |
| Allowlist | List of Google account emails allowed into an area (`LIPI_PORTFOLIO_ALLOWED_EMAILS`, `LIPI_GITA_ALLOWED_EMAILS`) |

## Technical Terms

| Term | Definition |
|------|-----------|
| BL | Business Logic layer: domain services and calculators |
| Sa | Service Access layer: external system integrations |
| FuncHelper | Shared project with middleware, DI registration, security and health-check extensions |
| Data Protection | ASP.NET Core mechanism that encrypts auth cookies and antiforgery tokens |
| CSRF | Cross-Site Request Forgery, prevented with antiforgery tokens |
| CSP | Content Security Policy: response header limiting where scripts, styles and forms may go |
| HSTS | HTTP Strict Transport Security: tells browsers to use HTTPS only |
| OAuth 2.0 | Authorization protocol behind "Sign in with Google" |
| Forwarded headers | `X-Forwarded-For` / `X-Forwarded-Proto` set by a reverse proxy; trusted only from `LIPI_TRUSTED_PROXY_NETWORKS` |
| Managed identity | Azure identity of the Container App, used by `DefaultAzureCredential` to reach storage |
| Container App secret | Secret value stored on the Azure Container App and referenced by an environment variable with `secretref:` |
| Liveness / readiness | Health probes: `/health` (process up) and `/health/ready` (storage reachable) |

## Acronyms

| Acronym | Expansion |
|---------|-----------|
| LiPi | LifePathIQ |
| DTO | Data Transfer Object |
| DI | Dependency Injection |
| TFM | Target Framework Moniker |
| ADR | Architecture Decision Record |
| ACA | Azure Container Apps |
| SRE | Site Reliability Engineering |
