# Sequence Diagrams

> **Last Updated:** 2026-12-06

## Application Startup

Steps in the order `UI/LiPi.Web/Program.cs` runs them.

```mermaid
sequenceDiagram
    participant Host as WebApplication.CreateBuilder
    participant Config as Configuration
    participant DI as ServiceCollection
    participant Pipeline as Middleware Pipeline

    Host->>Host: Copy ASPNETCORE_ENVIRONMENT into LIPI_APP_ENV
    Host->>Config: appsettings.json, appsettings.{env}.json, environment variables
    Host->>Config: GetIConfigurationForIsolatedProcess() (appsettings.{LIPI_APP_ENV}.json)
    Host->>Config: AddLiPiSecretsFile() (secrets.json or LIPI_SECRETS_PATH, then env vars)
    Host->>DI: AddLiPiServices() (logging, middleware, storage clients, BL, HTTP clients)
    Host->>DI: AddLiPiDataProtection("LiPi.Web")
    Host->>DI: AddLiPiForwardedHeaders() (validates LIPI_TRUSTED_PROXY_NETWORKS)
    Host->>DI: AddLiPiSocialAuthentication() (cookie, Google, allowlist policies)
    Host->>DI: AddMemoryCache(), AddControllersWithViews(CSRF filter)
    Host->>DI: AddLiPiResponseCompression() (not in dev)
    Host->>DI: AddLiPiRateLimiting(), AddLiPiHealthChecks()
    Host->>Pipeline: UseExceptionHandler + UseHsts (not in dev)
    Host->>Pipeline: UseStatusCodePagesWithReExecute("/Home/PageNotFound")
    Host->>Pipeline: UseLiPiSecurityPipeline() (forwarded headers, force HTTPS, redirect, headers)
    Host->>Pipeline: UseResponseCompression() (not in dev)
    Host->>Pipeline: UseRouting(), UseRateLimiter()
    Host->>Pipeline: UseAuthentication(), UseAuthorization()
    Host->>Pipeline: UseLiPiMiddleware()
    Host->>Pipeline: MapStaticAssets(), MapControllerRoute(), MapLiPiHealthChecks()
    Host->>Host: app.Run()
```

## Authentication Flow

The redirects come from the cookie authentication handler when an `[Authorize]` policy fails. `AuthMiddleware` only logs unauthenticated requests in `Cookie` mode.

```mermaid
sequenceDiagram
    actor User
    participant Browser
    participant App as LiPi.Web (authorization)
    participant Controller as AccountController
    participant Google

    User->>Browser: Open /PortfolioAnalyser
    Browser->>App: GET /PortfolioAnalyser
    App->>App: PortfolioAccess policy: not signed in
    App-->>Browser: 302 → /Account/Login?ReturnUrl=/PortfolioAnalyser
    Browser->>Controller: GET /Account/Login
    Controller-->>Browser: "Sign in with Google" button
    User->>Browser: Click the button
    Browser->>Controller: POST /Account/ExternalLogin (antiforgery token, rate limited)
    Controller-->>Browser: 302 → accounts.google.com
    Browser->>Google: User signs in and consents
    Google-->>Browser: 302 → /signin-google?code=...
    Browser->>App: GET /signin-google (Google handler exchanges the code)
    App-->>Browser: Set-Cookie (HttpOnly, Secure, SameSite=Lax) + 302 → /PortfolioAnalyser
    Browser->>App: GET /PortfolioAnalyser (with cookie)
    App->>App: PortfolioAccess policy: email on LIPI_PORTFOLIO_ALLOWED_EMAILS?
    alt On the allowlist
        App-->>Browser: 200 OK (page content)
    else Not on the allowlist
        App-->>Browser: 302 → /Account/AccessDenied
    end
```

`ExternalLogin` only honours local return URLs. If Google isn't configured, it sends the user back to the login page, which shows "Sign-in isn't configured".
