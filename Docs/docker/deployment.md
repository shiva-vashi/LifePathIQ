# Azure Container Apps Infrastructure

> **Last Updated:** 2026-12-06

This page records how the production Container App is set up. For releases, secrets and rollback, follow the [Deployment Guide](../operations/deployment.md).

## Infrastructure

| Resource | Value |
|---|---|
| **Resource Group** | `sv-dev` |
| **Container App** | `sv-dev` |
| **Region** | West US 2 |
| **Managed Environment** | `sv-dev-container-app-manged-env` |
| **Image** | `docker.io/veerendrahari/lipi-web` |
| **Ingress Port** | 8080 |
| **Custom Domain** | `www.shiva-vashi.com` |
| **Identity** | System-assigned managed identity |
| **Workload Profile** | Consumption |

## Scaling

| Setting | Value |
|---|---|
| Min replicas | 0 (scale to zero) |
| Max replicas | 1 |
| Cooldown period | 300s |
| Polling interval | 30s |
| Scale rule | HTTP – 10 concurrent requests |

> Because `minReplicas` is `0`, the app can scale to zero when idle. The first request after that is slower (cold start).
> Environment variables and revision config persist across scale-to-zero events.

## Environment Variables

Env vars are stored in the revision template and persist across container restarts, scale-to-zero, and new revisions. Non-secret values come from `.env.prod` (git-ignored); sync them with:

```powershell
./Scripts/deploy-env.ps1 -AppName sv-dev -ResourceGroup sv-dev -EnvFile .env.prod
```

Typical values:

```text
ASPNETCORE_ENVIRONMENT=prod
LIPI_APP_ENV=prod
LIPI_AUTH_ENABLED=false
LIPI_AUTH_MODE=Cookie
LIPI_BLOB_STORAGE_URI=https://svdevstorageacc.blob.core.windows.net
LIPI_BLOB_CONTAINER_NAME=app-logs
ENABLE_PER_INVOCATION_FLUSH=false
MIN_FLUSH_INTERVAL_MS=15000
LIPI_FORCE_HTTPS_SCHEME=true
```

| Variable | Purpose |
|---|---|
| `ASPNETCORE_ENVIRONMENT` | ASP.NET runtime environment (`prod`) |
| `LIPI_APP_ENV` | Application environment; `Program.cs` sets it from `ASPNETCORE_ENVIRONMENT` |
| `LIPI_AUTH_ENABLED` | `AuthMiddleware` on/off. Page access is enforced by the `[Authorize]` policies either way |
| `LIPI_AUTH_MODE` | `AuthMiddleware` mode (`Cookie`) |
| `LIPI_BLOB_STORAGE_URI` | Storage account endpoint: Serilog sink, Gita verses and comments, Data Protection keys |
| `LIPI_BLOB_CONTAINER_NAME` | Blob container for logs, Gita verse CSVs and Data Protection keys |
| `ENABLE_PER_INVOCATION_FLUSH` | Flush logs at the end of every request |
| `MIN_FLUSH_INTERVAL_MS` | Minimum interval between log flushes (ms). The app clamps it to 200–5000 |
| `LIPI_FORCE_HTTPS_SCHEME` | Treat every request as HTTPS, so the Google redirect URI is `https://` |

`.env.prod` also sets `END_FLUSH_DELAY_MS`, which the web app doesn't read.

Secrets (`LIPI_GOOGLE_CLIENT_ID`, `LIPI_GOOGLE_CLIENT_SECRET`, `LIPI_FINNHUB_API_KEY`) are Container App secrets referenced with `secretref:`, and the allowlists (`LIPI_PORTFOLIO_ALLOWED_EMAILS`, `LIPI_GITA_ALLOWED_EMAILS`) are plain environment variables. See [first-time setup](../operations/deployment.md#first-time-setup-secrets-and-allowlists).

> **⚠ WARNING:** Redeploying the Container App from an ARM template overwrites CLI-set env vars,
> because the template's own `env` block wins. Keep any such template in sync with `.env.prod`.

## Data Protection

The app persists its own Data Protection keys. Outside `dev`, with `LIPI_BLOB_STORAGE_URI` set, `AddLiPiDataProtection` stores them in Blob Storage at `data-protection-keys/keys.xml` in the `LIPI_BLOB_CONTAINER_NAME` container, using the managed identity. Keys survive restarts, scale to zero and new revisions, so sign-in cookies and antiforgery tokens stay valid.

The Container App also has a platform setting, `runtime.dotnet.autoConfigureDataProtection`. The app doesn't rely on it, because it configures Data Protection itself.

Don't delete `keys.xml`: everyone would be signed out.

## Health Probes

| Probe | Port | Period | Timeout | Failure Threshold |
|---|---|---|---|---|
| Startup | 8080 (TCP) | 1s | 3s | 240 |
| Readiness | 8080 (TCP) | 5s | 5s | 48 |
| Liveness | 8080 (TCP) | 10s | 5s | 3 |

The probes only check that port 8080 accepts connections. The app's own `/health` and `/health/ready` endpoints are for manual checks and external monitoring.

## Deploy a New Image

```bash
docker build -t veerendrahari/lipi-web:<tag> -f UI/LiPi.Web/Dockerfile .
docker push veerendrahari/lipi-web:<tag>
az containerapp update -n sv-dev -g sv-dev --image docker.io/veerendrahari/lipi-web:<tag>
```

See [Deployment Guide → Release steps](../operations/deployment.md#release-steps) for choosing the tag, verification and rollback.
