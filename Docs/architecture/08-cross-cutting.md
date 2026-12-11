# 8. Cross-Cutting Concepts

> **Last Updated:** 2026-12-11

## 8.1 Security

| Mechanism | Implementation |
|-----------|----------------|
| Authentication | Cookie authentication with "Sign in with Google" (`AddLiPiSocialAuthentication`). The Google handler is only registered when both `LIPI_GOOGLE_CLIENT_ID` and `LIPI_GOOGLE_CLIENT_SECRET` are set. No user database |
| Authorization | Policies `PortfolioAccess` and `GitaAccess`: signed-in user whose email claim is on `LIPI_PORTFOLIO_ALLOWED_EMAILS` or `LIPI_GITA_ALLOWED_EMAILS` (case-insensitive; an empty list allows nobody) |
| CSRF Protection | Global `AutoValidateAntiforgeryTokenAttribute` on all POST/PUT/DELETE actions |
| Rate Limiting | `AddLiPiRateLimiting()`: global limit of 100 requests/min per IP; `sliding` policy (30/min per IP) on the home page, sign-in, Portfolio and Weather POSTs. Rejections return 429 |
| Security Headers | `UseLiPiSecurityPipeline()`: `X-Content-Type-Options`, `X-Frame-Options: DENY`, `Referrer-Policy`, `Permissions-Policy`, `Content-Security-Policy` (`form-action` allows `accounts.google.com`), `X-Robots-Tag: noai, noimageai` |
| HTTPS | HSTS and HTTPS redirection. Proxy headers are trusted only from `LIPI_TRUSTED_PROXY_NETWORKS` (default: loopback and private ranges); `LIPI_FORCE_HTTPS_SCHEME=true` marks every request HTTPS on Azure Container Apps |
| Cookie Security | `HttpOnly`, `SecurePolicy.Always`, `SameSite=Lax` (needed for the redirect back from Google) |
| Session Expiry | 2-hour sliding expiration |
| Data Protection | Application name `LiPi.Web`, 90-day key lifetime. Keys go to Azure Blob Storage (`data-protection-keys/keys.xml`) when `LIPI_BLOB_STORAGE_URI` is set outside `dev`, otherwise to `DP_KEYS_PATH` (default `/app/keys`, the `dp-keys` volume in Compose) |
| Secrets | Git-ignored `secrets.json` (or `LIPI_SECRETS_PATH`), overridden by environment variables. Container App secrets in production |
| Output encoding | Gita comments added on the page are inserted with `textContent`, not `innerHTML` |

## 8.2 Logging & Monitoring

- **Structured logging** via `LiPi.Logging`: inject `ILoggingService` and call the typed methods (`LogMethodSuccessAsync`, `LogMethodFailureAsync`, `LogRestFailureAsync`, `LogDbSuccessAsync`, ...). See the [Logging Service Usage Guide](../LoggingServiceV2-Usage.md)
- Serilog writes to Azure Blob Storage (`{container}/logs/{yyyy}/{MM}/{dd}/{yyyyMMdd}_{HH}.txt`, one file per hour) when `LIPI_BLOB_STORAGE_URI` is set, and to `.artifacts/logs/lipi-.txt` when `LIPI_APP_ENV` is `dev` or unset
- Serilog replaces the default console logger. Locally (`LIPI_APP_ENV` `dev` or unset), a console logger is added for the host's startup and shutdown messages (`Microsoft.Hosting.Lifetime`) only, so `Now listening on: ...` still prints; VS Code's launch configuration opens the browser on that line
- Middleware (`UseLiPiMiddleware`): `SessionTrackingMiddleware`, `WebLoggingMiddleware` (skips static files), `AuthMiddleware` (logs unauthenticated requests in `Cookie` mode), `SerilogFlushMiddleware`
- Flushing is tuned with `ENABLE_PER_INVOCATION_FLUSH` (default `true`) and `MIN_FLUSH_INTERVAL_MS` (default 800, clamped to 200–5000); `SerilogFlushHostedService` flushes on shutdown
- Request logs use the client IP resolved by the forwarded-headers middleware

## 8.3 Error Handling

- Global exception handler: `/Home/Error` (not registered in `dev`)
- Status code pages (`UseStatusCodePagesWithReExecute`): error responses without a body are re-executed through `/Home/PageNotFound`, which renders the not-found view with status 404
- Storage failures degrade the page instead of failing it: the Gita page shows "verses/comments unavailable", and a failed comment post returns an inline error
- External API failures in the Portfolio services are logged and returned as an `ErrorMessage` on the view model
- Broad handlers that degrade instead of failing use `catch (Exception ex) when (!ex.IsFatal())` (`LiPi.Logging.ExceptionExtensions`), so out-of-memory, stack overflow and access violations are never swallowed
- `ErrorViewModel` renders the request ID on the error page

See [Error Codes](../reference/error-codes.md).

## 8.4 Configuration Management

- Central `LiPi.Config` project with `AppConstants` (setting names) and `AppSettings` (`LiPiApp` section)
- Load order: `appsettings.json` → `appsettings.{LIPI_APP_ENV}.json` → environment variables → `secrets.json` → environment variables (so environment variables win)
- `Program.cs` copies `ASPNETCORE_ENVIRONMENT` into `LIPI_APP_ENV` at startup; `dev` is the development environment name
- Full list: [Configuration Reference](../reference/configuration.md)

## 8.5 Resilience

- Typed `HttpClient`s use `AddLiPiResilienceHandler()`: 5 retries, 60 s per attempt, 3 min total, circuit breaker (20% failure ratio over 120 s, minimum 20 requests, 5 s break)
- Portfolio data falls back from Finnhub to Yahoo Finance, and benchmarks to a simulated series
- Health checks: liveness (`/health`) and readiness (`/health/ready`, Blob and Table Storage)
- Docker Compose restart policy: `unless-stopped`

## 8.6 Response Optimization

- Response compression with HTTPS enabled (not in `dev`)
- Static assets served with `MapStaticAssets()`
- Gita chapter CSVs cached in `IMemoryCache` for 30 minutes; a failed download isn't cached
