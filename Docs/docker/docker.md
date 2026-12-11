# Docker Guide - LiPi.Web

> **Last Updated:** 2026-12-11

## Image

- **Registry**: Docker Hub
- **Image**: `veerendrahari/lipi-web:<tag>`. Tags are `v3`, `v4`, ... and increase by one per release; releases up to `v2` were published as `veerendrahari/webapp1`
- **Dockerfile**: `UI/LiPi.Web/Dockerfile` (multi-stage: `mcr.microsoft.com/dotnet/sdk:11.0` build, `aspnet:11.0` runtime), listens on port 8080

Find the tag that production runs with:

```powershell
az containerapp show -n sv-dev -g sv-dev --query "properties.template.containers[0].image" -o tsv
```

## Prerequisites

- [Docker](https://docs.docker.com/get-docker/) installed
- `UI/LiPi.Web/secrets.json` (copy `secrets.template.json`) if you want sign-in, Portfolio or Gita to work

## Build

From the repository root:

```bash
docker build -t veerendrahari/lipi-web:<tag> -f UI/LiPi.Web/Dockerfile .
```

`secrets.json` is excluded by `.dockerignore`, so it never ends up in the image.

## Run

Without Azure access, run in the `dev` environment so Data Protection keys and logs stay local:

```bash
docker run -d -p 8080:8080 --name lipi-web -e ASPNETCORE_ENVIRONMENT=dev -e LIPI_APP_ENV=dev veerendrahari/lipi-web:<tag>
```

The application is available at `http://localhost:8080`. The calculators and weather pages work; sign-in needs the secrets file (see below), and Gita needs Azure Storage access.

To pass secrets, mount the file and point the app at it:

```bash
docker run -d -p 8080:8080 --name lipi-web -e ASPNETCORE_ENVIRONMENT=dev -e LIPI_APP_ENV=dev -e LIPI_SECRETS_PATH=/run/secrets/lipi_secrets -v "$(pwd)/UI/LiPi.Web/secrets.json:/run/secrets/lipi_secrets:ro" veerendrahari/lipi-web:<tag>
```

## Push to Docker Hub

```bash
docker login
docker push veerendrahari/lipi-web:<tag>
```

For a production release, follow the [Deployment Guide](../operations/deployment.md#release-steps); it picks the next tag from the one that is live.

## Docker Compose (Recommended)

Compose sets the environment variables, mounts `secrets.json` and keeps Data Protection keys in a volume. On a developer machine:

```bash
docker compose -f docker-compose.yml -f docker-compose.local.yml up -d --build
docker compose down
```

`docker-compose.yml` reads `.env.prod` (git-ignored). See the [Docker Compose Guide](docker-compose.md) for each setting.

## Stop and Remove (Standalone)

```bash
docker stop lipi-web
docker rm lipi-web
```
