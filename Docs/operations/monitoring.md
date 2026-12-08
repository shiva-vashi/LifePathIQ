# Monitoring

> **Last Updated:** 2026-12-06

## Health Endpoints

| Endpoint | Purpose | Expected Response |
|----------|---------|-------------------|
| `GET /health` | Liveness probe (`self` check) | `Healthy` (200) |
| `GET /health/ready` | Readiness probe (`azure-blob-storage`, `azure-table-storage`) | `Healthy` (200) when storage is reachable; 503 when a check is unhealthy. Error details are logged, not returned |

The Container App's own probes are TCP checks on port 8080; see [Docker → Azure Container Apps infrastructure](../docker/deployment.md#health-probes).

## Logging Architecture

```mermaid
flowchart LR
    A[Request] --> B[WebLoggingMiddleware]
    S[SessionTrackingMiddleware] --> B
    B --> C[ILoggingService]
    F[AuthMiddleware] --> C
    X[BL / Sa services] --> C
    C --> D[Serilog]
    D -->|LIPI_BLOB_STORAGE_URI set| E[(Azure Blob Storage<br/>logs/yyyy/MM/dd/yyyyMMdd_HH.txt)]
    D -->|dev or LIPI_APP_ENV unset| L[(.artifacts/logs/lipi-date.txt)]
    G[SerilogFlushMiddleware] -.flush.-> D
```

## What is Logged

| Category | Details |
|----------|---------|
| HTTP requests | Method, path, status code, request body, client IP (static files skipped) |
| Sessions | Session ID tracking across requests |
| Authentication | Unauthenticated requests (`Cookie` mode), rejected API keys (`ApiKey` mode) |
| Storage | Table queries and inserts (`DbLogRequest`), blob reads |
| External calls | Finnhub, Yahoo Finance and Open-Meteo failures (`RestCallLogRequest`) |
| Exceptions | Exception data with stack traces; health-check failures under the check's name |

## Alerts to Configure

| Condition | Severity | Action |
|-----------|----------|--------|
| `/health` fails | Critical | Restart the revision; check the latest release |
| `/health/ready` returns 503 | High | Check storage access and the managed identity's roles |
| Revision restarts repeatedly | High | Read container logs (`az containerapp logs show`) |
| Response time > 5 s | Medium | Check Finnhub / Yahoo / Open-Meteo latency; note cold starts after scale to zero |
| 5xx error rate > 1% | High | Review error logs |

## Container Monitoring

Azure Container Apps:

```powershell
az containerapp logs show -n sv-dev -g sv-dev --follow
```

```powershell
az containerapp revision list -n sv-dev -g sv-dev -o table
```

Docker host:

```bash
docker stats lipi-web
docker logs lipi-web --since 1h
```
