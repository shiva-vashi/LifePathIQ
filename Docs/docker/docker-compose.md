# Docker Compose Guide - LiPi.Web

> **Last Updated:** 2026-12-06

## Overview

Docker Compose manages the `lipi-web` service, its environment variables, and networking in a single declarative file (`docker-compose.yml`) at the repository root.

## File Breakdown

```yaml
services:
```

Defines the set of containers to run. Currently there is one service: `lipi-web`.

---

### `lipi-web` Service

```yaml
  lipi-web:
```

The service name. Used as the hostname for inter-container networking and in all Compose CLI commands (e.g., `docker compose logs lipi-web`).

---

```yaml
    build:
      context: .
      dockerfile: UI/LiPi.Web/Dockerfile
```

| Key          | Description |
|--------------|-------------|
| `context`    | Build context is the repo root (`.`), so the Dockerfile can `COPY` any file in the repository. |
| `dockerfile` | Path to the multi-stage Dockerfile relative to the context. |

Running `docker compose build` uses these values to build the image locally.

---

```yaml
    image: veerendrahari/lipi-web:v1
```

Names and tags the built image. This serves two purposes:

1. **Build** — the image produced by `docker compose build` is tagged with this name.
2. **Push** — `docker compose push` pushes this exact tag to Docker Hub.

---

```yaml
    container_name: lipi-web
```

Assigns a fixed container name instead of the auto-generated `<project>-lipi-web-1`. Makes it easier to reference with `docker logs lipi-web`, `docker exec`, etc.

---

```yaml
    ports:
      - "8080:8080"
```

Maps **host port 8080** → **container port 8080**. The app is available at `http://localhost:8080`.

Format: `"<host>:<container>"`.

---

```yaml
    env_file:
      - .env.prod
```

Loads non-secret production settings from `.env.prod` at the repo root. The file is git-ignored (only `.env.example` may be committed, and the repository doesn't have one yet), so get it from a maintainer. Secrets are not kept there; see **Secrets** below.

### Secrets

```yaml
    environment:
      LIPI_SECRETS_PATH: /run/secrets/lipi_secrets
    secrets:
      - lipi_secrets

secrets:
  lipi_secrets:
    file: ./UI/LiPi.Web/secrets.json
```

Mounts the host's git-ignored `secrets.json` read-only at `/run/secrets/lipi_secrets`, and points the app at it. The file never enters the image: `.dockerignore` and the project file both exclude it. Compose stops with an error if the file is missing; create it from `UI/LiPi.Web/secrets.template.json`.

Variables in `.env.prod`, by category (descriptions in the [Configuration Reference](../reference/configuration.md)):

| Category | Variables |
|----------|-----------|
| Application | `ASPNETCORE_ENVIRONMENT`, `LIPI_APP_ENV` |
| Authentication | `LIPI_API_KEY`, `LIPI_AUTH_ENABLED`, `LIPI_AUTH_MODE` |
| Azure Blob Storage | `LIPI_BLOB_STORAGE_URI`, `LIPI_BLOB_CONTAINER_NAME` |
| Telemetry | `ENABLE_PER_INVOCATION_FLUSH`, `END_FLUSH_DELAY_MS` (unused), `MIN_FLUSH_INTERVAL_MS` |
| HTTPS | `LIPI_FORCE_HTTPS_SCHEME` (`true` in `.env.prod`; the local override sets `false`) |

---

```yaml
    volumes:
      - dp-keys:/app/keys

volumes:
  dp-keys:
```

Keeps Data Protection keys (which encrypt sign-in cookies and form tokens) in a named volume, so users stay signed in across container restarts. The app uses this folder whenever it doesn't store keys in Blob Storage, which is in `dev` or when `LIPI_BLOB_STORAGE_URI` is unset.

---

```yaml
    restart: unless-stopped
```

Restart policy for the container:

| Policy | Behavior |
|--------|----------|
| `no` | Never restart (default) |
| `always` | Always restart, including on daemon startup |
| **`unless-stopped`** | Restart on failure or daemon startup, but not if manually stopped |
| `on-failure` | Restart only on non-zero exit code |

---

## Running locally

A developer machine has no Azure managed identity, so the production settings in `.env.prod` can't reach Azure Blob Storage. Data Protection then fails and every page with a form (such as the login page) returns 500. Add `docker-compose.local.yml` to run with the `dev` environment instead:

```powershell
docker compose -f docker-compose.yml -f docker-compose.local.yml up -d --build
```

- Data Protection keys go in the `dp-keys` volume and logs go to a local file inside the container.
- The app is served at `http://localhost:8080`. For Sign in with Google, add `http://localhost:8080/signin-google` to the OAuth client's redirect URIs (see the [Google sign-in guide](../guides/google-sign-in.md)).
- Gita verses and comments still come from Azure Storage, so without Azure credentials the Gita page shows its "unavailable" messages.
- `Program.cs` copies `ASPNETCORE_ENVIRONMENT` into `LIPI_APP_ENV`, so the override sets both.

---

## Common Commands

```bash
# Setup: .env.prod (from a maintainer) and secrets.json
cp UI/LiPi.Web/secrets.template.json UI/LiPi.Web/secrets.json

# Build & Run
docker compose build              # Build the image
docker compose up -d              # Start in detached mode
docker compose up -d --build      # Build and start in one step

# Manage
docker compose ps                 # List running services
docker compose logs -f lipi-web    # Follow logs
docker compose down               # Stop and remove containers
docker compose down -v            # Also remove volumes
```

---

## Deploying to Azure Container Apps

Docker Compose manages environment variables **locally only**. Azure Container Apps requires env vars to be set separately after pushing the image.

Use the `deploy-env.ps1` script to sync `.env.prod` values to the Container App:

```powershell
./Scripts/deploy-env.ps1 -AppName sv-dev -ResourceGroup sv-dev -EnvFile .env.prod
```

Don't use `docker compose push` for releases: `docker-compose.yml` tags the image `v1`, so it would overwrite that tag on Docker Hub. Build and push an explicit tag instead, and follow the [Deployment Guide → Release steps](../operations/deployment.md#release-steps).
