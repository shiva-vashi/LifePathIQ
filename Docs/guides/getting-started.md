# Getting Started

> **Last Updated:** 2026-12-11 | **Time to complete:** 5 minutes

## Prerequisites

| Requirement | Version |
|-------------|---------|
| .NET SDK | 11.0.100 or a later 11.0 feature band (`global.json`) |
| Docker Desktop | Latest (for containerized runs) |
| Azure CLI | Optional: signed in with `az login` to load Gita verses and comments from Azure Storage |
| IDE | Visual Studio 2026+ or VS Code with C# Dev Kit |
| Git | 2.x+ |

## Quick Start

### 1. Clone the repository

```bash
git clone git@github.com:shiva-vashi/LifePathIQ.git
cd LifePathIQ
```

### 2. Restore and build

```bash
dotnet restore
dotnet build
```

### 3. Run the application

```bash
dotnet run --project UI/LiPi.Web --launch-profile https
```

Navigate to `https://localhost:7096`. The `http` profile listens on `http://localhost:5145`, but Google sign-in needs HTTPS.

### 4. Run tests

```bash
dotnet test
```

## Configuration

The app uses environment-based configuration. For local development:

1. The launch profiles set `ASPNETCORE_ENVIRONMENT=dev` and `LIPI_BLOB_STORAGE_URI` (the dev storage account)
2. Config files load from `Common/LiPi.Config/appsettings.dev.json`. In `dev`, logs go to `.artifacts/logs/` and blob reads use local files
3. Secrets go in `UI/LiPi.Web/secrets.json` (git-ignored). Create it from the template and fill in the values:
   ```powershell
   Copy-Item UI/LiPi.Web/secrets.template.json UI/LiPi.Web/secrets.json
   ```
   - `LIPI_FINNHUB_API_KEY` — Finnhub stock data API key
   - `LIPI_GOOGLE_CLIENT_ID` / `LIPI_GOOGLE_CLIENT_SECRET` — "Sign in with Google" (see [Setting Up Google Sign-In](google-sign-in.md))
   - `LIPI_PORTFOLIO_ALLOWED_EMAILS` — who may use the Portfolio pages
   - `LIPI_GITA_ALLOWED_EMAILS` — who may use the Bhagavad Gita pages

   The calculators, weather and home pages work without any of these.

## Docker Quick Start

Create `UI/LiPi.Web/secrets.json` first; Compose mounts it into the container and fails if it's missing.

On a developer machine, add the local override. It switches to `dev` and turns off `LIPI_FORCE_HTTPS_SCHEME`, which `.env.prod` sets for Azure:

```bash
docker compose -f docker-compose.yml -f docker-compose.local.yml up -d --build
```

Access the app at `http://localhost:8080`. `.env.prod` must exist in the repository root (it's git-ignored; ask a maintainer for it). See [Docker Compose Guide → Running locally](../docker/docker-compose.md#running-locally).

## Verify Setup

After running, verify:
- ✅ Home page loads at the root URL
- ✅ `/health` returns healthy status
- ✅ `/health/ready` confirms Azure dependencies are accessible (only checks storage when `LIPI_BLOB_STORAGE_URI` is set)

## Next Steps

- Read the [Development Guide](development.md) for workflow details
- Review [Architecture](../architecture/01-introduction.md) for system design
- Check [Configuration](../reference/configuration.md) for all available settings
