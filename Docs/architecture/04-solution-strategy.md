# 4. Solution Strategy

> **Last Updated:** 2026-12-06

## 4.1 Technology Decisions

| Decision | Choice | Rationale |
|----------|--------|-----------|
| Web Framework | ASP.NET Core MVC (.NET 10) | Mature, server-rendered, SEO-friendly |
| UI | Razor Views + Bootstrap 5 | Simple, no SPA complexity needed |
| Authentication | Cookie auth + Sign in with Google, email-allowlist policies | No passwords or user database to manage |
| Logging | `ILoggingService` over Serilog | Typed log requests, persisted to Azure Blob Storage |
| Hosting | Docker image on Azure Container Apps (docker-compose for other hosts) | Same image everywhere; scale to zero |
| Storage | Azure Table + Blob Storage | Cost-effective, serverless-friendly |
| Build System | Central `Directory.Build.props` | Single source of truth for framework/analysis settings |

## 4.2 Architecture Pattern

**Layered Architecture** with downward-only dependencies:

```
UI (LiPi.Web)
  ↓
BL (Business Logic)
  ↓
Sa (Service Access)
  ↓
Config / Dto / Global / Logging / FuncHelper (Shared Libraries)
```

## 4.3 Quality Achievement

| Quality Goal | Approach |
|-------------|----------|
| Security | Google sign-in, allowlist policies, CSRF tokens, rate limiting, HSTS, CSP and security headers, secrets outside git |
| Reliability | Health checks (liveness + readiness), resilience extensions |
| Maintainability | Layered architecture, DI, interface-based design, TDD, 80% coverage gate in CI |
| Performance | Response compression, memory cache, static asset optimization |
