# Error Codes

> **Last Updated:** 2026-12-06

## HTTP Status Codes

| Code | When | What the user sees |
|------|------|--------------------|
| 200 | Normal response | The page |
| 302 → `/Account/Login` | Page with a `PortfolioAccess` or `GitaAccess` policy, not signed in | Sign-in page, then back to the original page |
| 302 → `/Account/AccessDenied` | Signed in, but the email isn't on that page's allowlist | "Access denied" page |
| 400 | Missing or invalid antiforgery token on a POST | Bad Request |
| 404 | No matching route, or a GET error response without a body | Not-found page (`/Home/PageNotFound`, re-executed by status code pages) |
| 429 | Rate limit exceeded (100/min per IP globally, 30/min on *sliding* routes) | Too Many Requests |
| 500 | Unhandled exception outside `dev` | Error page (`/Home/Error`) with the request ID |
| 503 | `/health/ready` with an unhealthy check | Health report without exception details |

## Error Handling Flow

```mermaid
flowchart TD
    A[Request] --> B{Unhandled exception?}
    B -->|No| G{Error status without a body?}
    B -->|Yes| D{Environment is dev?}
    D -->|Yes| E[No exception handler registered]
    D -->|No| F[/Home/Error: 500 + request ID/]
    G -->|No| C[Normal response]
    G -->|Yes| H[/Home/PageNotFound re-executed/]
```

## Logging Levels (`LiPi.Logging.LoggingLevel`)

| Level | Usage |
|-------|-------|
| `Trace` | Very detailed diagnostics |
| `Debug` | Development diagnostics |
| `Information` | Normal operations, request completion |
| `Warning` | Recoverable issues, unauthenticated requests, rejected API keys |
| `Error` | Failed operations, exceptions |
| `Critical` | System-level failures |

## Common Error Scenarios

| Scenario | Handling |
|----------|----------|
| Invalid calculator input | Calculator uses the posted values and defaults; no `ModelState` errors are shown |
| Invalid portfolio input | View re-rendered with `ErrorMessage` from `PortfolioInputProcessor` or the charting controller |
| External API failure (Finnhub, Open-Meteo) | Resilience handler retries; then Portfolio falls back to Yahoo Finance or a simulated benchmark, or returns `ErrorMessage`; Weather returns `ErrorMessage` |
| Blob Storage unreachable | Gita page shows "verses unavailable"; `/health/ready` reports `azure-blob-storage` unhealthy |
| Table Storage unreachable | Gita page shows "Comments are unavailable right now"; posting returns an inline error |
| Google not configured | Login page shows "Sign-in isn't configured on this server yet." |
| Authentication expired (2 h sliding) | Redirect to `/Account/Login` |
| Invalid `LIPI_TRUSTED_PROXY_NETWORKS` or `LIPI_FORCE_HTTPS_SCHEME` | `FormatException` at startup; the app doesn't start |

See [Troubleshooting](../guides/troubleshooting.md) for fixes.
