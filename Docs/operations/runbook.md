# Runbook

> **Last Updated:** 2026-12-06

Production is the Azure Container App `sv-dev` in resource group `sv-dev`, served at `https://www.shiva-vashi.com`. Docker commands apply when the app runs with `docker compose` on your own host. Sign in to Azure first: see [Deployment → Sign in to Azure](deployment.md#sign-in-to-azure).

## Health Checks

| Endpoint | Type | What it checks |
|----------|------|----------------|
| `/health` | Liveness | App process is running |
| `/health/ready` | Readiness | Blob Storage container and Gita comments table are reachable (when `LIPI_BLOB_STORAGE_URI` is set) |

```powershell
curl.exe https://www.shiva-vashi.com/health/ready
```

## Common Operations

### Restart the application

Azure Container Apps:

```powershell
az containerapp revision restart -n sv-dev -g sv-dev --revision $(az containerapp show -n sv-dev -g sv-dev --query "properties.latestRevisionName" -o tsv)
```

Docker host:

```bash
docker compose restart lipi-web
```

### View logs

Application logs are written by Serilog to the blob container (`LIPI_BLOB_CONTAINER_NAME`, default `app-logs`) under `logs/{yyyy}/{MM}/{dd}/{yyyyMMdd}_{HH}.txt` (one file per hour). Console output from the container:

```powershell
az containerapp logs show -n sv-dev -g sv-dev --follow
```

```bash
docker logs lipi-web --tail 100 -f
```

### Release a new version or roll back

Follow [Deployment → Release steps](deployment.md#release-steps) and [Rollback](deployment.md#rollback). Every `az containerapp update` starts a new revision.

### Change a secret or an allowlist

See [Rotating Secrets](secret-rotation.md). Changing a Container App secret alone doesn't restart the app; restart the revision afterwards.

## Incident Response

### App returns 500 errors

1. Check `/health` and `/health/ready`.
2. Read the latest log blob, or `az containerapp logs show`.
3. If storage checks fail, confirm the managed identity still has *Storage Blob Data Contributor* and *Storage Table Data Contributor*.
4. If the problem started with a release, roll back to the previous image tag.

### Everyone was signed out

The Data Protection keys changed or couldn't be read. Check that `data-protection-keys/keys.xml` still exists in the blob container and that the application name in `Program.cs` is still `LiPi.Web`. Users only need to sign in again.

### Sign-in fails

See [Troubleshooting a release](deployment.md#troubleshooting-a-release) (`redirect_uri_mismatch`, "Sign-in isn't configured", consent screen in testing).

### Rate limiting triggers for legitimate users

1. Limits are in `AddLiPiRateLimiting()` (`Common/LiPi.FuncHelper/ServiceRegistry/LiPiSecurityExtensions.cs`): 100 requests/min per IP globally, 30/min on `sliding` routes.
2. If every visitor is limited together, the app is seeing the proxy's IP. On a Docker host, add the proxy network to `LIPI_TRUSTED_PROXY_NETWORKS`.
3. Change the limits in code and release.

### High memory usage

1. Container Apps: check the app's **Metrics** blade in the Azure portal. Docker: `docker stats lipi-web`.
2. Review recent traffic patterns.
3. Restart the revision or container if needed.

## Maintenance Tasks

| Task | Frequency | How |
|------|-----------|-----|
| Check health | Continuous (monitoring) | `/health`, `/health/ready` |
| Review logs | Daily | Blob container `app-logs` |
| Rotate secrets | When exposed, when someone leaves, or on schedule | [Rotating Secrets](secret-rotation.md) |
| Review Dependabot PRs | Every two months | Grouped PR into `stage` |
| Back up Data Protection keys (Docker host only) | Monthly | `docker cp lipi-web:/app/keys ./backup` |
