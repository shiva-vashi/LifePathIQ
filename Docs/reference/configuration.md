# Configuration Reference

> **Last Updated:** 2026-12-11

## Environment Variables

| Variable | Description | Required |
|----------|-------------|----------|
| `ASPNETCORE_ENVIRONMENT` | Runtime environment (`dev`, `ape`, `prod`). `Program.cs` copies it into `LIPI_APP_ENV` at startup | Yes |
| `LIPI_APP_ENV` | Application environment; picks `appsettings.{env}.json`. `dev` turns off compression and the exception handler and switches logs, blob reads and Data Protection keys to local storage | Set from `ASPNETCORE_ENVIRONMENT` |
| `LIPI_BLOB_STORAGE_URI` | Storage account blob endpoint, for example `https://<account>.blob.core.windows.net`. The table endpoint is derived from it. Enables the Blob log sink, Blob/Table clients, readiness checks and (outside `dev`) Data Protection keys in Blob Storage | For storage |
| `LIPI_BLOB_CONTAINER_NAME` | Blob container for logs, Gita verse CSVs and Data Protection keys. Default `app-logs` | No |
| `DP_KEYS_PATH` | Folder for Data Protection keys when they aren't in Blob Storage. Default `/app/keys` | No |
| `LIPI_SECRETS_PATH` | Path of the secrets file. Unset means `secrets.json` in the content root (`UI/LiPi.Web/` when run locally). Relative paths resolve against the content root. docker-compose sets it to `/run/secrets/lipi_secrets`. | No |
| `LIPI_FINNHUB_API_KEY` | Finnhub API key for the Portfolio pages. Keep it in the secrets file. | For Portfolio |
| `LIPI_AUTH_ENABLED` | Turns `AuthMiddleware` on or off. Default `true`; production sets `false`. Page access is enforced by the `[Authorize]` policies either way | No |
| `LIPI_AUTH_MODE` | `AuthMiddleware` mode: `Cookie` (only logs unauthenticated requests) or `ApiKey` (default; rejects requests without a matching `X-Api-Key` header). `appsettings.json` sets `Cookie` | Yes |
| `LIPI_API_KEY` | Expected `X-Api-Key` value in `ApiKey` mode | Only in `ApiKey` mode |
| `LIPI_GOOGLE_CLIENT_ID` | OAuth client ID of the Google Cloud app for "Sign in with Google". Without it (or the secret) the login page shows "Sign-in isn't configured". | For sign-in |
| `LIPI_GOOGLE_CLIENT_SECRET` | OAuth client secret of that app. Keep it in the secrets file; never commit it. | For sign-in |
| `LIPI_TRUSTED_PROXY_NETWORKS` | Comma- or semicolon-separated CIDR networks whose `X-Forwarded-For` / `X-Forwarded-Proto` headers are trusted. Unset trusts loopback and private ranges (`127.0.0.0/8`, `::1/128`, `10.0.0.0/8`, `172.16.0.0/12`, `192.168.0.0/16`, `fc00::/7`), which covers Docker networks. An invalid entry stops startup. | No |
| `LIPI_FORCE_HTTPS_SCHEME` | `true` treats every request as HTTPS without trusting any proxy headers. Use only where the platform's entry point accepts HTTPS alone; production (Azure Container Apps) sets it in `.env.prod`. Unset or `false` leaves the scheme as received. A value other than `true`/`false` stops startup. | No |
| `LIPI_PORTFOLIO_ALLOWED_EMAILS` | Comma- or semicolon-separated Google account emails allowed into the Portfolio pages. Case-insensitive. Empty means nobody. Keep it in the secrets file. | For Portfolio |
| `LIPI_GITA_ALLOWED_EMAILS` | Same format, for the Bhagavad Gita pages. Separate from the Portfolio list: being on one doesn't grant the other. Empty means nobody. Keep it in the secrets file. | For Gita |
| `ENABLE_PER_INVOCATION_FLUSH` | Flush Serilog at the end of every request. Default `true` | No |
| `MIN_FLUSH_INTERVAL_MS` | Minimum time between flushes, in ms. Default 800, clamped to 200–5000 | No |
| `END_FLUSH_DELAY_MS` | Set in `.env.*` files; not read by the web app | No |

### Secrets file

Secrets live in a JSON file, not in `.env` files, `launchSettings.json` or appsettings:

1. Copy `UI/LiPi.Web/secrets.template.json` to `UI/LiPi.Web/secrets.json` and fill in the values. Keys use the environment-variable names above.
2. `secrets.json` is git-ignored, excluded from build and publish output, and excluded from the Docker build context, so it never reaches the image.
3. Precedence, lowest to highest: appsettings files → `secrets.json` → environment variables. A set environment variable overrides the file.
4. In Docker, `docker-compose.yml` mounts the host's `UI/LiPi.Web/secrets.json` read-only as a Compose secret at `/run/secrets/lipi_secrets`.

Integration tests point `LIPI_SECRETS_PATH` at a file that doesn't exist, so they never load a developer's real secrets.

### Setting up Google sign-in

Step-by-step walkthrough with Google Cloud Console screens, local HTTPS and production notes: [Setting Up Google Sign-In](../guides/google-sign-in.md). Summary:

1. In Google Cloud Console, create an **OAuth client ID** of type *Web application*.
2. Add an authorized redirect URI for each host: `https://<your-host>/signin-google` (and `https://localhost:7096/signin-google` for local runs).
3. Put `LIPI_GOOGLE_CLIENT_ID` and `LIPI_GOOGLE_CLIENT_SECRET` in `secrets.json`.
4. Put the accounts that may use the Portfolio pages in `LIPI_PORTFOLIO_ALLOWED_EMAILS`, and those that may use the Bhagavad Gita pages in `LIPI_GITA_ALLOWED_EMAILS`, in `secrets.json`.

Behind a TLS-terminating proxy, the app must see `X-Forwarded-Proto: https`; otherwise it builds an `http://` redirect URI and Google rejects it. That works out of the box when the proxy reaches the app from a private address. If your proxy connects from a public or carrier-grade address, add its network to `LIPI_TRUSTED_PROXY_NETWORKS`. On a platform that accepts only HTTPS, such as Azure Container Apps, set `LIPI_FORCE_HTTPS_SCHEME=true` instead, which trusts no proxy at all.

## AppSettings Structure

```json
{
  "LiPiApp": {
    "AppEnvironment": "dev",
    "ApiKey": "<application-api-key>",
    "FinnhubApiKey": "<finnhub-api-key>"
  }
}
```

| Key | Description |
|-----|-------------|
| `LiPiApp:AppEnvironment` | Active environment name |
| `LiPiApp:ApiKey` | API key exposed on `IAppSettings` |
| `LiPiApp:FinnhubApiKey` | Finnhub stock data API key |

## Configuration Files

| File | Location | Purpose |
|------|----------|---------|
| `appsettings.json` | `UI/LiPi.Web/` | Base settings (all environments) |
| `appsettings.Development.json` | `UI/LiPi.Web/` | ASP.NET dev overrides |
| `appsettings.dev.json` | `Common/LiPi.Config/` | Dev environment config |
| `appsettings.ape.json` | `Common/LiPi.Config/` | Acceptance/Pre-prod config |
| `appsettings.prod.json` | `Common/LiPi.Config/` | Production config |
| `.env.prod` | Solution root (git-ignored) | Production settings, no secrets: used by `docker-compose.yml` and `Scripts/deploy-env.ps1` |
| `.env.dev` | Solution root (git-ignored) | Development settings, no secrets |
| `docker-compose.local.yml` | Solution root | Override for local Docker runs (`dev`, `LIPI_FORCE_HTTPS_SCHEME=false`) |
| `launchSettings.json` | `UI/LiPi.Web/Properties/` | Local profiles: `http` (`http://localhost:5145`) and `https` (`https://localhost:7096`), both `dev` |
| `secrets.template.json` | `UI/LiPi.Web/` | Committed template listing the secret keys |
| `secrets.json` | `UI/LiPi.Web/` | Real secrets; git-ignored, never published |

## Build Configuration

Defined in `Directory.Build.props`:

| Property | Value |
|----------|-------|
| `TargetFramework` | `net11.0` |
| `LangVersion` | `latest` |
| `ImplicitUsings` | `enable` |
| `Nullable` | `enable` |
| `TreatWarningsAsErrors` | `false` |
| `EnforceCodeStyleInBuild` | `true` |
| `AnalysisLevel` | `latest-recommended` |
| `BaseOutputPath` | `.artifacts/_Bin/{project}/` |
| `BaseIntermediateOutputPath` | `.artifacts/_Obj/{project}/` |

## Docker Configuration

| Setting | Value |
|---------|-------|
| Port mapping | `8080:8080` |
| Env file | `.env.prod` |
| Volume | `dp-keys:/app/keys` (Data Protection) |
| Restart | `unless-stopped` |
