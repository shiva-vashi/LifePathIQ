# ASP.NET Core Practices Backlog

> Audit performed against curated ASP.NET Core instructions at `C:\Hari\Personal\git\Orgs\skills\skills\.curated\aspnet-core`  
> Target framework: `net10.0`  
> App model: MVC Controllers + Views (candidate for Razor Pages migration)  
> Last reviewed: Second pass — verified all 12 reference files + SKILL.md

---

## ✅ Already Compliant

| Practice | Reference | Evidence |
|----------|-----------|----------|
| Modern hosting model (`WebApplication.CreateBuilder`) | `program-and-pipeline.md` | `Program.cs` line 15 |
| Constructor injection as default | `data-state-and-services.md` | Used throughout (e.g., `AccountController`) |
| `IHttpClientFactory` for outbound HTTP | `data-state-and-services.md` | Typed clients with resilience handlers in `LiPiServiceExtensions.cs` |
| Intentional DI lifetimes (singleton/scoped) | `data-state-and-services.md` | Properly scoped middleware, services |
| DataProtection key persistence | `security-and-identity.md` | Azure Blob + file system fallback in `LiPiSecurityExtensions.cs` |
| Forwarded headers for reverse proxy | `program-and-pipeline.md` | `AddLiPiForwardedHeaders()` |
| HTTPS redirection + HSTS | `program-and-pipeline.md` | `UseLiPiSecurityPipeline()` |
| Cookie security (HttpOnly, Secure, SameSite) | `security-and-identity.md` | Configured in `Program.cs` |
| Rate limiting | `testing-performance-and-operations.md` | `AddLiPiRateLimiting()` + `UseRateLimiter()` |
| Response compression (non-dev only) | `testing-performance-and-operations.md` | Conditional registration |
| `UseAuthentication()` before `UseAuthorization()` | `program-and-pipeline.md` | Correct order in `Program.cs` |
| Business logic in BL layer, not controllers | `program-and-pipeline.md` | Controllers are thin, logic in `LiPi.BL` |
| Static assets in `wwwroot` | `program-and-pipeline.md` | Using `MapStaticAssets()` |
| Secrets via User Secrets (dev) | `security-and-identity.md` | `UserSecretsId` in `.csproj` |
| Security headers (X-Content-Type-Options, X-Frame-Options, etc.) | `security-and-identity.md` | Custom middleware in `UseLiPiSecurityPipeline()` |
| Dedicated DTOs separate from entities | `data-state-and-services.md` | `LiPi.Dto` project exists |
| Thin controllers; logic in injected services | `ui-mvc.md` | All controllers delegate to BL/Sa services |
| `IHttpClientFactory` with resilience handlers (retries, circuit breaker, timeouts) | `data-state-and-services.md` | `HttpResilienceExtensions.cs` with `AddStandardResilienceHandler` |
| Background hosted service for graceful Serilog flush | `realtime-grpc-and-background-work.md` | `SerilogFlushHostedService` registered in `LiPiLoggingExtensions.cs` |
| Scoped `ILoggingContext` for per-request state | `data-state-and-services.md` | Scoped registration in `LiPiLoggingExtensions.cs` |
| Authorization at controller boundary (`[Authorize]`) | `security-and-identity.md` | `DevotionalController`, `PortfolioAnalyserController`, `PortfolioChartingController` |
| Serilog enrichment from log context | `program-and-pipeline.md` | `.Enrich.FromLogContext()` in logging config |
| Service registration extracted to extension methods | `program-and-pipeline.md` | `AddLiPiServices()`, `AddLiPiDataProtection()`, `AddLiPiForwardedHeaders()`, etc. |
| Strongly typed view models (not entities) passed to views | `ui-mvc.md` | All controllers use DTO view models |
| Tag Helpers enabled for views | `ui-mvc.md` | `@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers` in `_ViewImports.cshtml` |

---

## ⚠️ Gaps — Prioritized Backlog

### Priority 1 — Security

#### 1.1 Antiforgery tokens on POST actions

| | |
|---|---|
| **Reference** | `security-and-identity.md` — "Use antiforgery protection for cookie-based interactive apps and form posts" |
| **Current state** | Only `DevotionalController.AddComment` has `[ValidateAntiForgeryToken]`. Missing from: `AccountController.Login`, `AccountController.Logout`, `CompoundGrowthController.Index`, `CompoundGrowthGuideController.Index`, `MortgageController.Index`, `WeatherController.Index`, `PortfolioAnalyserController.Index`, `PortfolioChartingController.Index` |
| **Action** | Add `[AutoValidateAntiforgeryToken]` as a global filter in `Program.cs` or apply to each controller. This protects all POST/PUT/DELETE by default while still allowing `[IgnoreAntiforgeryToken]` on specific AJAX endpoints if needed. |
| **Files** | `UI/LiPi.Web/Program.cs` (global filter) or all controllers |
| **Risk if skipped** | CSRF attacks on all authenticated form submissions |

---

### Priority 2 — Operational Visibility

#### 2.1 Health checks for dependencies

| | |
|---|---|
| **Reference** | `testing-performance-and-operations.md` — "Add health checks for dependencies that matter operationally" |
| **Current state** | No `AddHealthChecks()` or `MapHealthChecks()` anywhere in the codebase |
| **Action** | Register health checks for Azure Blob Storage, Azure Table Storage, and external HTTP services. Map `/health` (liveness) and `/health/ready` (readiness with tags). |
| **Files** | `UI/LiPi.Web/Program.cs`, new extension method in `LiPi.FuncHelper` |
| **Risk if skipped** | No automated way to detect degraded dependencies in production |

---

### Priority 3 — Testing Coverage

#### 3.1 Integration tests with `WebApplicationFactory`

| | |
|---|---|
| **Reference** | `testing-performance-and-operations.md` — "Use `Microsoft.AspNetCore.Mvc.Testing` and `WebApplicationFactory<Program>` for integration tests" |
| **Current state** | Only `LiPi.BL.Tests` exists (unit tests). No integration test project. |
| **Action** | Create `Tests/LiPi.Web.Tests` project. Add tests for: middleware pipeline order, auth redirect behavior, health check endpoints, error handling, antiforgery on forms. |
| **Files** | New project `Tests/LiPi.Web.Tests/LiPi.Web.Tests.csproj` |
| **Risk if skipped** | Pipeline, auth, and middleware regressions are undetectable until production |

---

### Priority 4 — Configuration Robustness

#### 4.1 Options pattern for structured configuration

| | |
|---|---|
| **Reference** | `data-state-and-services.md` — "Bind structured configuration into options classes" and "keep configuration access close to the service that owns it" |
| **Current state** | `IAppSettings` is manually constructed from `IConfiguration` in `LiPiServiceExtensions.cs` |
| **Action** | Migrate to `IOptions<T>` / `IOptionsSnapshot<T>` pattern using `builder.Services.Configure<AppSettings>(configuration.GetSection(...))`. Inject via `IOptions<AppSettings>`. |
| **Files** | `Common/LiPi.Config/Configs/Appsettings/AppSettings.cs`, `Common/LiPi.FuncHelper/ServiceRegistry/LiPiServiceExtensions.cs` |
| **Risk if skipped** | No early validation, tight coupling to raw `IConfiguration`, harder to test |

#### 4.2 Validate options early (fail fast)

| | |
|---|---|
| **Reference** | `data-state-and-services.md` — "Validate options early when bad configuration should fail fast" |
| **Current state** | No `.ValidateDataAnnotations()` or `.ValidateOnStart()` calls |
| **Action** | Add `[Required]`, `[Url]`, etc. annotations to options classes. Chain `.ValidateDataAnnotations().ValidateOnStart()` in registration. |
| **Files** | Options classes in `LiPi.Config`, registration in `LiPiServiceExtensions.cs` |
| **Risk if skipped** | App starts with invalid config and fails at runtime with unclear errors |

---

### Priority 5 — Architectural Alignment

#### 5.1 Evaluate Razor Pages migration for page-centered surfaces

| | |
|---|---|
| **Reference** | `ui-razor-pages.md` — "Prefer Razor Pages when requests naturally map to pages, forms, and page-level handlers" and `stack-selection.md` |
| **Current state** | All UI uses MVC Controllers + Views. Pages like Home/Index, Login, Privacy are simple page-mapped routes. |
| **Action** | Evaluate migrating simple page routes (Home, Privacy, Error, PageNotFound, Login) to Razor Pages. Keep MVC for any surfaces needing multiple actions or fine-grained action-level auth. Add `builder.Services.AddRazorPages()` and `app.MapRazorPages()`. |
| **Files** | `UI/LiPi.Web/Program.cs`, new `Pages/` folder |
| **Risk if skipped** | No functional risk; missed alignment with recommended ASP.NET Core patterns for page-centric apps |

---

### Priority 6 — Code Clarity

#### 6.1 Use `IHostEnvironment` API instead of raw environment variable checks

| | |
|---|---|
| **Reference** | `program-and-pipeline.md` — Modern hosting model implies using framework abstractions |
| **Current state** | Multiple `string.Equals(Environment.GetEnvironmentVariable(AppConstants.AppEnvironment), ...)` checks |
| **Action** | Replace with `app.Environment.IsDevelopment()` / `builder.Environment.IsDevelopment()` or `env.IsEnvironment("custom")` where applicable. |
| **Files** | `UI/LiPi.Web/Program.cs` |
| **Risk if skipped** | Verbose, error-prone string comparisons; diverges from framework idioms |

#### 6.2 Extract authentication configuration to extension method

| | |
|---|---|
| **Reference** | `program-and-pipeline.md` — "Extract feature registration to extension methods when it starts accumulating unrelated concerns" |
| **Current state** | Cookie auth configuration is inline in `Program.cs` (lines 31–41) |
| **Action** | Move to `AddLiPiAuthentication()` extension method in `LiPi.FuncHelper/ServiceRegistry/` |
| **Files** | `LiPiSecurityExtensions.cs` or new file, `Program.cs` |
| **Risk if skipped** | Minor — readability only |

---

### Priority 7 — Future / Incremental

#### 7.1 ProblemDetails for API-style error responses

| | |
|---|---|
| **Reference** | `program-and-pipeline.md` — "Prefer ProblemDetails-style responses for APIs" |
| **Current state** | Only `UseExceptionHandler("/Home/Error")` for HTML error page |
| **Action** | If any controllers return JSON responses, add `builder.Services.AddProblemDetails()` and configure for API endpoints. |
| **Files** | `Program.cs` |
| **Risk if skipped** | API consumers receive unstructured error responses |

#### 7.2 E2E / browser tests with Playwright

| | |
|---|---|
| **Reference** | `testing-performance-and-operations.md` — "browser tests for end-to-end user flows" |
| **Current state** | No browser automation tests |
| **Action** | Add Playwright for .NET tests covering login flow, navigation, and critical form submissions. |
| **Files** | New project or folder under `Tests/` |
| **Risk if skipped** | Full-stack regressions (JS, CSS, redirects) undetected |

#### 7.3 Structured logging audit

| | |
|---|---|
| **Reference** | `program-and-pipeline.md` — "Log structured values, not concatenated strings" |
| **Current state** | Custom logging methods (`LogCustomInfo`, `LogCustomError`) — need to verify they use message templates |
| **Action** | Audit all logging calls to ensure `{PropertyName}` templates are used instead of `$""` interpolation. |
| **Files** | `Common/LiPi.Logging/`, all callers |
| **Risk if skipped** | Logs lose queryability in structured sinks (Seq, Application Insights, etc.) |

#### 7.4 POST-Redirect-GET pattern for form submissions

| | |
|---|---|
| **Reference** | `ui-mvc.md` — "Use POST-Redirect-GET for form submissions" |
| **Current state** | `CompoundGrowthController.Index`, `MortgageController.Index`, `CompoundGrowthGuideController.Index`, `WeatherController.Index` all return `View(result)` directly from POST actions instead of redirecting |
| **Action** | Evaluate adopting PRG for form posts to prevent duplicate submissions on browser refresh. Use `TempData` or session to pass results across the redirect, or accept current pattern with explicit justification (e.g., no side effects). |
| **Files** | All controllers with `[HttpPost]` returning `View()` |
| **Risk if skipped** | Browser refresh re-submits forms; duplicate external API calls on portfolio/weather pages |

#### 7.5 ModelState validation before processing

| | |
|---|---|
| **Reference** | `ui-mvc.md` — "Use model binding and validation instead of manual request parsing" |
| **Current state** | None of the POST actions check `ModelState.IsValid` before invoking business logic. `CompoundGrowthController`, `MortgageController`, `CompoundGrowthGuideController` pass raw view model directly to calculators. |
| **Action** | Add `if (!ModelState.IsValid) return View(model);` guard to all POST actions. Add `[Required]`, `[Range]` etc. data annotations to DTO view models. |
| **Files** | All controllers with POST actions, `LiPi.Dto` view model classes |
| **Risk if skipped** | Invalid input reaches business logic; no user-friendly validation messages |

#### 7.6 Scoped service resolution safety in hosted services

| | |
|---|---|
| **Reference** | `realtime-grpc-and-background-work.md` — "create scopes for scoped dependencies" and "do not capture scoped services directly in singleton hosted services" |
| **Current state** | `SerilogFlushHostedService` is registered — need to verify it does not inject scoped services directly |
| **Action** | Audit `SerilogFlushHostedService` to confirm it either uses only singleton dependencies or creates an `IServiceScope` when accessing scoped services. |
| **Files** | `Common/LiPi.Logging/` (hosted service implementation) |
| **Risk if skipped** | `InvalidOperationException` at runtime or captured stale scoped instances |

#### 7.7 Output caching for cacheable pages

| | |
|---|---|
| **Reference** | `testing-performance-and-operations.md` — "output caching" as a built-in performance feature |
| **Current state** | No output caching configured. Pages like Home/Index, Privacy, CompoundGrowthGuide (GET with default model) are static/semi-static. |
| **Action** | Evaluate adding `builder.Services.AddOutputCache()` and `app.UseOutputCache()` with policies for anonymous GET pages. |
| **Files** | `Program.cs`, applicable controllers/actions |
| **Risk if skipped** | Every request re-executes the full pipeline for content that rarely changes |

#### 7.8 `AddControllersWithViews` → consider `AddRazorPages` alongside

| | |
|---|---|
| **Reference** | `stack-selection.md` — Mixed-model guidance: "Razor Pages or MVC for server-rendered UI plus Minimal APIs for AJAX or mobile endpoints" |
| **Current state** | Only `AddControllersWithViews()` registered. `DevotionalController.AddComment` returns JSON for AJAX — a pattern that could benefit from a small Minimal API endpoint. |
| **Action** | If AJAX endpoints grow, consider splitting them into Minimal API endpoints (`app.MapPost(...)`) for cleaner separation from view-returning controllers. |
| **Files** | `Program.cs`, `DevotionalController.cs` |
| **Risk if skipped** | Low — current approach works, but AJAX endpoints in view controllers blur concerns |

#### 7.9 Serilog `ILogger<T>` integration verification

| | |
|---|---|
| **Reference** | `program-and-pipeline.md` — "Use `ILogger<T>` from DI" |
| **Current state** | Logging uses custom `ILoggingService` abstraction. `builder.ClearProviders()` + `AddSerilog()` is called, but no controllers inject `ILogger<T>` directly — all go through custom service. |
| **Action** | Verify that the custom `ILoggingService` delegates to `ILogger<T>` internally so category names and log scopes behave correctly for filtering. If not, consider making `ILogger<T>` the primary interface with extension methods for custom formatting. |
| **Files** | `Common/LiPi.Logging/` |
| **Risk if skipped** | Log category filtering (e.g., `Microsoft:Warning`) may not apply correctly to custom wrapper |

#### 7.10 Developer exception page missing in development

| | |
|---|---|
| **Reference** | `program-and-pipeline.md` — "Keep the developer exception page limited to development" and `security-and-identity.md` — "Separate user-facing failures from internal exception details" |
| **Current state** | `Program.cs` only configures `UseExceptionHandler("/Home/Error")` for non-dev. In development mode, there is NO explicit `app.UseDeveloperExceptionPage()` and no exception handler — unhandled exceptions will show default Kestrel error response. |
| **Action** | Add `app.UseDeveloperExceptionPage()` in the `if (app.Environment.IsDevelopment())` block, or rely on the default behavior that .NET 10 includes it automatically. Verify behavior. |
| **Files** | `UI/LiPi.Web/Program.cs` |
| **Risk if skipped** | In dev, unhandled exceptions produce unhelpful generic error; no stack trace visibility for debugging |

#### 7.11 Missing `UseStaticFiles()` middleware — relying only on endpoint-mapped static assets

| | |
|---|---|
| **Reference** | `program-and-pipeline.md` — Middleware order: "4. Static files" should appear before routing |
| **Current state** | No `app.UseStaticFiles()` call. Only `app.MapStaticAssets()` (endpoint-routed) at the very end of the pipeline after auth/middleware. This means static file requests (images, fonts, etc. not matching CSS/JS/lib) execute through all middleware including custom auth logging, session tracking, and rate limiting. |
| **Action** | Add `app.UseStaticFiles()` before `UseRouting()` to short-circuit static file requests early in the pipeline. Keep `MapStaticAssets()` for fingerprinted assets if needed, but static files should not run through auth/logging middleware. |
| **Files** | `UI/LiPi.Web/Program.cs` |
| **Risk if skipped** | Performance degradation: every static file request runs through session tracking, logging, auth middleware. Also generates noise in logs. |

#### 7.12 Custom middleware runs after authorization — ordering concern

| | |
|---|---|
| **Reference** | `program-and-pipeline.md` — "Do not insert custom middleware randomly between auth and authorization without a reason" |
| **Current state** | `UseLiPiMiddleware()` (SessionTracking → Logging → Auth → SerilogFlush) runs AFTER `UseAuthorization()` at line 81. The custom `AuthMiddleware` duplicates concerns already handled by `UseAuthentication()`/`UseAuthorization()`. |
| **Action** | Evaluate whether `AuthMiddleware` should be removed in Cookie mode (it only logs unauthenticated requests). The framework's auth pipeline already handles 401/redirect. If kept for logging, ensure it doesn't interfere with authorization decisions. |
| **Files** | `Common/LiPi.FuncHelper/ServiceRegistry/LiPiServiceExtensions.cs`, `Program.cs` |
| **Risk if skipped** | Potential for confusing auth behavior; middleware runs after the framework has already evaluated authorization |

#### 7.13 Login form missing antiforgery token in Razor view

| | |
|---|---|
| **Reference** | `security-and-identity.md` — "Use antiforgery protection for cookie-based interactive apps and form posts" |
| **Current state** | `Views/Account/Login.cshtml` uses `<form method="post" asp-controller="Account" asp-action="Login">` — Tag Helpers auto-inject `__RequestVerificationToken`, but without `[ValidateAntiForgeryToken]` on the controller action, the token is generated but never validated server-side. |
| **Action** | Combined with item 1.1 — once `[AutoValidateAntiforgeryToken]` is added globally, this view is already emitting the token correctly. No view change needed, but verify the pairing works end-to-end. |
| **Files** | Verification only (view already emits token via Tag Helper) |
| **Risk if skipped** | False sense of security — token present in form but never checked |

#### 7.14 `Console.WriteLine` in production logging path

| | |
|---|---|
| **Reference** | `program-and-pipeline.md` — "Use `ILogger<T>` from DI" and structured logging guidance |
| **Current state** | `BaseLoggingService.WriteLogEntryAsync()` (line 177) calls `Console.WriteLine(serializedEntry)` unconditionally alongside `_logger.Log(...)`. This dual-writes every log entry to stdout regardless of environment or log level. |
| **Action** | Remove `Console.WriteLine` fallback or gate it behind development-only check. In production, all log output should flow through the configured Serilog sinks. The console write bypasses all sink-level filtering and formatting. |
| **Files** | `Common/LiPi.Logging/Service/BaseLoggingService.cs` line 177 |
| **Risk if skipped** | Noise in production stdout; bypasses log level filtering; potential performance drag on high-throughput paths |

#### 7.15 OpenTelemetry package referenced but not configured

| | |
|---|---|
| **Reference** | `testing-performance-and-operations.md` — "request tracing where applicable" and "metrics for critical paths" |
| **Current state** | `LiPi.Logging.csproj` references `OpenTelemetry` and `OpenTelemetry.Api` packages, but no `TracerProvider`, `MeterProvider`, or `ActivitySource` configuration found anywhere in the codebase. The packages are unused. |
| **Action** | Either configure OpenTelemetry tracing/metrics (add `AddOpenTelemetry()` in `Program.cs` with exporters for Azure Monitor / OTLP), or remove the unused package references to reduce dependency surface. |
| **Files** | `Common/LiPi.Logging/LiPi.Logging.csproj`, potentially `Program.cs` |
| **Risk if skipped** | Unused dependencies increase build time and attack surface; missed observability opportunity |

#### 7.16 Password comparison using `!=` instead of constant-time comparison

| | |
|---|---|
| **Reference** | `security-and-identity.md` — "Use the most secure authentication flow available" |
| **Current state** | `AccountController.Login` compares password with `password != expected` (line 30). This is a standard string comparison susceptible to timing attacks. |
| **Action** | Use `CryptographicOperations.FixedTimeEquals()` or at minimum hash the password before comparison. For a simple shared-password scheme, consider storing a bcrypt/PBKDF2 hash in config rather than a plaintext password. |
| **Files** | `UI/LiPi.Web/Controllers/AccountController.cs` |
| **Risk if skipped** | Timing side-channel attack can leak password length/characters |

#### 7.17 Configuration keys scattered as raw strings across environment variable reads

| | |
|---|---|
| **Reference** | `data-state-and-services.md` — "avoid scattering raw configuration keys across the codebase" |
| **Current state** | `AppConstants` centralizes key names (good), but multiple places read directly from `Environment.GetEnvironmentVariable(...)` instead of `IConfiguration`. Example: `AuthMiddleware`, `LiPiLoggingExtensions`, `LiPiSecurityExtensions` all call `Environment.GetEnvironmentVariable(...)` with fallback to `IConfiguration`. |
| **Action** | Consolidate environment variable reads into options classes bound at startup. Services should inject `IOptions<T>` rather than reading env vars directly. This also makes the code testable without setting real environment variables. |
| **Files** | `AuthMiddleware.cs`, `LiPiLoggingExtensions.cs`, `LiPiSecurityExtensions.cs`, `TelemetryFlushMiddleware.cs` |
| **Risk if skipped** | Hard to test, hard to override in integration tests, easy to miss required config |

---

## Summary

| Priority | Items | Theme |
|----------|-------|-------|
| 1 | 1.1 | Security — CSRF on 8 POST actions |
| 2 | 2.1 | Operational visibility — Health checks |
| 3 | 3.1 | Testing — Integration tests |
| 4 | 4.1, 4.2 | Configuration — Options pattern + validation |
| 5 | 5.1 | Architecture — Razor Pages evaluation |
| 6 | 6.1, 6.2 | Code clarity — Environment checks + auth extraction |
| 7 | 7.1–7.17 | Future / incremental |

### Priority 7 Breakdown

| Item | Category | Effort |
|------|----------|--------|
| 7.1 | API error responses (ProblemDetails) | Low |
| 7.2 | E2E browser tests (Playwright) | Medium |
| 7.3 | Structured logging audit | Low |
| 7.4 | POST-Redirect-GET pattern | Medium |
| 7.5 | ModelState validation on POST actions | Low–Medium |
| 7.6 | Scoped service in hosted service audit | Low |
| 7.7 | Output caching for GET pages | Low |
| 7.8 | AJAX endpoints as Minimal APIs | Low |
| 7.9 | `ILogger<T>` category verification | Low |
| 7.10 | Developer exception page in dev | Low |
| 7.11 | `UseStaticFiles()` before routing | Low |
| 7.12 | Custom middleware ordering review | Medium |
| 7.13 | Antiforgery token validation pairing | Low (paired with 1.1) |
| 7.14 | `Console.WriteLine` in production log path | Low |
| 7.15 | OpenTelemetry unused packages | Low |
| 7.16 | Timing-safe password comparison | Low |
| 7.17 | Env var reads → Options pattern | Medium (paired with 4.1) |

**Total compliant items:** 25  
**Total backlog items:** 26 (was 18 after second pass, +8 in this review)
