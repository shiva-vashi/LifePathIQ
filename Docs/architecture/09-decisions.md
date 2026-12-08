# 9. Architecture Decision Records

> **Last Updated:** 2026-12-06

## ADR-001: Use ASP.NET Core MVC with Razor Views

- **Status:** Accepted
- **Context:** Need a web UI for financial calculators and devotional content. SPA frameworks add complexity without clear benefit for form-based tools.
- **Decision:** Use ASP.NET Core MVC with server-rendered Razor Views.
- **Consequences:** Simpler deployment, SEO-friendly, no separate frontend build. Limited interactivity without JavaScript.

## ADR-002: Layered Architecture with Shared Libraries

- **Status:** Accepted
- **Context:** Need clear separation of concerns and testability.
- **Decision:** Separate into UI → BL → Sa → Config/Dto/Logging/FuncHelper layers with downward-only dependencies.
- **Consequences:** Each layer can be tested independently. Adding new features follows a predictable pattern.

## ADR-003: Central Directory.Build.props

- **Status:** Accepted
- **Context:** Multiple projects need consistent build settings.
- **Decision:** Use a root `Directory.Build.props` for TFM, nullable, code-style enforcement, analysis level, and artifact paths, and `Directory.Packages.props` for package versions. `TreatWarningsAsErrors` is currently `false`.
- **Consequences:** Single place to update framework version. Individual `.csproj` files stay minimal.

## ADR-004: Custom Structured Logging over Standard ILogger

- **Status:** Accepted
- **Context:** Need rich structured logs with blob persistence and domain-specific metadata.
- **Decision:** Implement `LiPi.Logging` with `ILoggingService`, whose typed methods (`LogMethodSuccessAsync`, `LogRestFailureAsync`, `LogDbSuccessAsync`, ...) take typed log request DTOs and write through Serilog.
- **Consequences:** Richer log context. Application code uses `ILoggingService` instead of standard `ILogger` extension methods.

## ADR-005: Cookie Authentication with Sign in with Google

- **Status:** Accepted (revised 2026-12-06; replaces the shared-password login)
- **Context:** Public, server-rendered MVC app with no API consumers. A single shared password couldn't tell users apart, so Gita comments took a free-text name anyone could fake, and the password ended up committed to git. An enterprise identity provider (Entra ID) is more than this app needs.
- **Decision:** Use ASP.NET Core's built-in Google external login, with the session kept in the encrypted auth cookie. No user database. Each private area has its own email allowlist: the Bhagavad Gita pages require an email on `LIPI_GITA_ALLOWED_EMAILS` (policy `GitaAccess`), and the Portfolio pages one on `LIPI_PORTFOLIO_ALLOWED_EMAILS` (policy `PortfolioAccess`). Being on one list doesn't grant the other. The auth cookie uses `SameSite=Lax` because `Strict` would drop it on the redirect back from Google.
- **Consequences:** No passwords to store, reset or leak. Comments are attributed to the Google account name. Requires a Google Cloud OAuth client per environment and correct `X-Forwarded-Proto` handling behind a proxy. Adding more providers (Microsoft, GitHub) is one `Add...()` call each.

## ADR-006: Docker Image on Azure Container Apps

- **Status:** Accepted (revised 2026-12-06)
- **Context:** Need portable, reproducible deployments at low cost for a low-traffic site.
- **Decision:** Build one Docker image (`veerendrahari/lipi-web`) and run it on Azure Container Apps with scale to zero. `docker-compose.yml` remains for other Docker hosts and `docker-compose.local.yml` for local runs.
- **Consequences:** Same image everywhere. On Container Apps, settings and secrets live on the app, the managed identity reaches storage, and Data Protection keys go to Blob Storage. With Compose, keys persist in the `dp-keys` volume. Releases are manual (build, push, `az containerapp update`).

## ADR-007: Azure Storage for Persistence

- **Status:** Accepted
- **Context:** Need lightweight persistence without a full database.
- **Decision:** Use Azure Blob Storage for logs/files and Azure Table Storage for structured data.
- **Consequences:** Cost-effective, serverless-friendly. Limited query capabilities compared to SQL.
