# 10. Quality

> **Last Updated:** 2026-12-06

## 10.1 Quality Tree

```mermaid
mindmap
  root((Quality))
    Security
      CSRF Protection
      Rate Limiting
      Cookie Security
      HSTS
    Reliability
      Health Checks
      Structured Logging
      Resilience Patterns
    Maintainability
      Layered Architecture
      Interface-based DI
      Central Build Config
      TDD
    Performance
      Response Compression
      Memory Caching
      Static Assets
    Testability
      Unit Tests per layer
      Test helpers project
      Integration tests
```

## 10.2 Quality Scenarios

| ID | Attribute | Scenario | Measure |
|----|-----------|----------|---------|
| Q1 | Security | Attacker submits forged POST request | Rejected by CSRF token validation |
| Q2 | Security | Bot floods the sign-in endpoint or a Portfolio POST | `sliding` rate limit returns 429 after 30 requests/min per IP |
| Q3 | Reliability | Azure dependency unavailable | Health check reports unhealthy on `/health/ready` |
| Q4 | Performance | User opens a Gita chapter viewed in the last 30 minutes | Verses served from `IMemoryCache` without a blob read |
| Q6 | Security | Signed-in user not on the Portfolio allowlist opens `/PortfolioAnalyser` | Redirected to `/Account/AccessDenied` |
| Q7 | Reliability | Azure Table Storage unreachable | Gita page still renders verses with a "comments unavailable" notice |
| Q5 | Maintainability | Developer adds new calculator | Follows existing BL pattern, no UI logic needed |

## 10.3 Testing Strategy

| Layer | Test Type | Project |
|-------|-----------|---------|
| BL | Unit tests | `LiPi.BL.Tests` |
| Sa | Integration/Unit tests | `LiPi.Sa.Tests` |
| FuncHelper | Unit tests (middleware, security, health checks, secrets file) | `LiPi.FuncHelper.Tests` |
| Global | Unit tests | `LiPi.Global.Tests` |
| Logging | Unit tests | `LiPi.Logging.Tests` |
| Web | Controller and `WebApplicationFactory` integration tests | `LiPi.Web.Tests` |
| Shared | Test utilities | `LiPi.TestsHelper` |
| Manual | Exploratory | `LiPi.Manual.ConsoleApp` |
