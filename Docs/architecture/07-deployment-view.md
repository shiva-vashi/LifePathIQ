# 7. Deployment View

> **Last Updated:** 2026-12-06

## 7.1 Infrastructure Topology

Production runs on Azure Container Apps behind Cloudflare. The same image can run on any Docker host with `docker compose`.

```mermaid
C4Deployment
    title Deployment Diagram - LifePathIQ (production)

    Deployment_Node(cf, "Cloudflare", "DNS / proxy") {
        Container(edge, "www.shiva-vashi.com", "HTTPS", "Public entry point")
    }

    Deployment_Node(aca, "Azure Container Apps", "Resource group sv-dev, West US 2") {
        Deployment_Node(app, "Container App sv-dev", "Consumption, 0-1 replicas") {
            Container(webapp, "lipi-web", "ASP.NET Core 10", "veerendrahari/lipi-web:vN on port 8080; system-assigned managed identity")
        }
    }

    Deployment_Node(azure, "Azure Storage account") {
        ContainerDb(blob, "Blob Storage", "Gita verse CSVs, logs, Data Protection keys")
        ContainerDb(table, "Table Storage", "Gita comments")
    }

    Deployment_Node(external, "External services") {
        Container(google, "Google OAuth", "Sign-in")
        Container(finnhub, "Finnhub / Yahoo Finance", "Stock data")
        Container(weather, "Open-Meteo", "Weather data")
    }

    Rel(edge, webapp, "HTTPS")
    Rel(webapp, blob, "Managed identity")
    Rel(webapp, table, "Managed identity")
```

## 7.2 Container Configuration

| Setting | Azure Container Apps | Docker Compose (`docker-compose.yml`) |
|---------|---------------------|---------------------------------------|
| Image | `veerendrahari/lipi-web:vN` (Docker Hub) | Built locally, tagged `veerendrahari/lipi-web:v1` |
| Base images | `mcr.microsoft.com/dotnet/aspnet:10.0` (runtime), `sdk:10.0` (build) | Same |
| Port | 8080 (ingress) | `8080:8080` |
| Settings | Container App environment variables from `.env.prod` (`Scripts/deploy-env.ps1`) | `env_file: .env.prod` |
| Secrets | Container App secrets via `secretref:` | `secrets.json` mounted at `/run/secrets/lipi_secrets` |
| Storage access | System-assigned managed identity | `DefaultAzureCredential` (needs a credential on the host) |
| Data Protection keys | Blob Storage (`data-protection-keys/keys.xml`) | `dp-keys` volume at `/app/keys` |
| Restart | Platform-managed, scale to zero | `unless-stopped` |

## 7.3 Environments

| Environment | Config File | Purpose |
|-------------|-------------|---------|
| `dev` | `appsettings.dev.json` | Local development (`launchSettings.json`, `docker-compose.local.yml`). Logs and blob reads use local files; Data Protection keys stay on disk |
| `ape` | `appsettings.ape.json` | Acceptance/Pre-production |
| `prod` | `appsettings.prod.json` | Production (`.env.prod`) |

## 7.4 Deployment Process

Deployment is manual. CI only builds and tests; `create-release.yml` creates the GitHub release.

1. Create the GitHub release with **Actions → Create Release** (stable releases from `main` only).
2. Build and push the next image tag: `docker build -f UI/LiPi.Web/Dockerfile -t veerendrahari/lipi-web:vN .` then `docker push veerendrahari/lipi-web:vN`.
3. Point the Container App at it: `az containerapp update -n sv-dev -g sv-dev --image veerendrahari/lipi-web:vN`.
4. Verify `/health` and `/health/ready`. Roll back by updating to the previous tag.

Full steps, including secrets and rollback: [Deployment Guide](../operations/deployment.md).
