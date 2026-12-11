# Deployment Guide

> **Last Updated:** 2026-12-11

Production runs on **Azure Container Apps** (app `sv-dev`, resource group `sv-dev`) from the `veerendrahari/lipi-web` image on Docker Hub. A release takes three steps: `create-release.yml` creates the GitHub release, `docker-release.yml` tests that commit and pushes its image, and you switch the app to the new image by hand.

To create the GitHub release, run **Actions → Create Release → Run workflow** with a Semantic Version without the `v` (for example `1.4.0`, or `1.4.0-rc.1` with release type *prerelease*) and the Change Request number. Stable releases come from `main` only, and pre-releases from `main` or `stage`. The workflow fails if the tag already exists, runs the build and tests on the commit to tag, and puts the matching `CHANGELOG.md` section in the release notes: `## [<version>]` if there is one, otherwise `## [Unreleased]`. The Docker image is tagged with the same version without the `v`: release `v1.4.0` is image `lipi-web:1.4.0`.

The app can also run on any Docker host with `docker compose`; see [Alternative: Docker host](#alternative-docker-host). To run the container on your own machine, see [Docker Compose Guide → Running locally](../docker/docker-compose.md#running-locally).

## Prerequisites

- Docker, signed in to Docker Hub (`docker login`)
- [Azure CLI](https://learn.microsoft.com/cli/azure/install-azure-cli), signed in to the subscription that holds `sv-dev` (see [Sign in to Azure](#sign-in-to-azure))
- The Container App's managed identity has these roles on the storage account:
  - *Storage Blob Data Contributor*: Gita verses, logs, Data Protection keys
  - *Storage Table Data Contributor*: Gita comments
- A Google OAuth client with `https://<your-domain>/signin-google` as a redirect URI. See the [Google sign-in guide](../guides/google-sign-in.md).

## Sign in to Azure

```powershell
winget install -e --id Microsoft.AzureCLI
```

Open a **new** terminal after installing, so `az` is on the path. The tenant requires multi-factor authentication, so sign in to it directly:

```powershell
az login --tenant 641aa4fb-a00c-4079-a3a6-30822a57d655
```

If the sign-in window doesn't open or fails, use a device code:

```powershell
az login --tenant 641aa4fb-a00c-4079-a3a6-30822a57d655 --use-device-code
```

Check the subscription, and switch if it isn't the one that holds `sv-dev`:

```powershell
az account show --query "{name:name, id:id}" -o table
```

```powershell
az account set --subscription <subscription-id>
```

## How settings reach the Container App

`docker-compose.yml` and `secrets.json` are **not used** on Container Apps. Settings are set on the app itself:

| Kind | Where it lives | How to set it |
|------|----------------|---------------|
| Non-secret settings (`.env.prod`) | Container App environment variables | `Scripts/deploy-env.ps1` |
| Secrets (Google client ID and secret, Finnhub key) | Container App secrets, referenced by environment variables with `secretref:` | `az containerapp secret set`, once and whenever a value changes |
| Allowlists (`LIPI_GITA_ALLOWED_EMAILS`, `LIPI_PORTFOLIO_ALLOWED_EMAILS`) | Container App environment variables | `az containerapp update --set-env-vars` |

## First-time setup: secrets and allowlists

Do this once, before the first release that uses Sign in with Google. Repeat the relevant command when a secret rotates or the allowlists change.

The commands below read the values from your local `UI/LiPi.Web/secrets.json`, so fill that in first and nothing secret is typed or shown. Run them from the repository root, in one terminal so `$s` carries over.

1. Load the local secrets file:

   ```powershell
   $s = Get-Content UI\LiPi.Web\secrets.json -Raw | ConvertFrom-Json
   ```

2. Store the secrets on the app. Secret names must be lowercase letters, digits and `-`:

   ```powershell
   az containerapp secret set -n sv-dev -g sv-dev --secrets "google-client-id=$($s.LIPI_GOOGLE_CLIENT_ID)" "google-client-secret=$($s.LIPI_GOOGLE_CLIENT_SECRET)" "finnhub-api-key=$($s.LIPI_FINNHUB_API_KEY)"
   ```

3. Point the environment variables at the secrets, and copy the allowlists:

   ```powershell
   az containerapp update -n sv-dev -g sv-dev --set-env-vars LIPI_GOOGLE_CLIENT_ID=secretref:google-client-id LIPI_GOOGLE_CLIENT_SECRET=secretref:google-client-secret LIPI_FINNHUB_API_KEY=secretref:finnhub-api-key "LIPI_GITA_ALLOWED_EMAILS=$($s.LIPI_GITA_ALLOWED_EMAILS)" "LIPI_PORTFOLIO_ALLOWED_EMAILS=$($s.LIPI_PORTFOLIO_ALLOWED_EMAILS)"
   ```

4. Remove settings the app no longer uses, if they're still set:

   ```powershell
   az containerapp update -n sv-dev -g sv-dev --remove-env-vars LIPI_LOGIN_PASSWORD
   ```

The app reads these values at startup. Changing a secret value alone doesn't restart the app: run `az containerapp update` (for example step 3 again), or [restart the active revision](#restart-without-a-release), to pick it up.

## Release steps

Run these from the repository root, in one terminal so `$live` and `$tag` carry over.

### 1. Note the live image and set the version

```powershell
$live = az containerapp show -n sv-dev -g sv-dev --query "properties.template.containers[0].image" -o tsv
```

```powershell
$tag = "1.4.0"
```

`$live` is kept for rollback. `$tag` is the version of the GitHub release, without the `v`.

> **Older images:** images released before versioned tags used their own numbering (`lipi-web:v3`, `lipi-web:v4`, …), and up to `v2` the image was named `veerendrahari/webapp1`. They stay on Docker Hub for rollback. New images use the release version.

### 2. Build and push the image

Run **Actions → Docker Release → Run workflow** with the release tag, for example `v1.4.0`. It:

1. checks that the tag has a GitHub release
2. runs *Build and test (.NET)* on the tagged commit, with the 80% coverage gate
3. builds `UI/LiPi.Web/Dockerfile` and pushes it under two tags: the version, `veerendrahari/lipi-web:1.4.0`, and `veerendrahari/lipi-web:latest`

A pre-release (such as `v1.4.0-rc.1`) gets only its version tag, so `:latest` always holds the newest stable release and an app that runs `:latest` never picks up a release candidate.

The workflow stops if that version tag is already on Docker Hub, so an image that rollback relies on isn't replaced. Tick *overwrite* only to replace a broken push. The run summary shows the commands for step 3.

It needs the repository secrets `DOCKERHUB_USERNAME` and `DOCKERHUB_TOKEN` (a [Docker Hub access token](https://docs.docker.com/security/for-developers/access-tokens/) with *Read & Write*). Create Release can't start it for you: GitHub doesn't run a workflow from an event raised with `GITHUB_TOKEN`.

To build and push by hand instead (for example, when Actions is down):

```powershell
docker build -f UI/LiPi.Web/Dockerfile -t "veerendrahari/lipi-web:$tag" .
```

```powershell
docker login
```

```powershell
docker push "veerendrahari/lipi-web:$tag"
```

The image never contains `secrets.json`: it is excluded by `.dockerignore` and from publish output.

> **Don't use `docker compose push` for releases.** `docker-compose.yml` tags the image `v1`, so it would overwrite that tag on Docker Hub with your local build and break rollback to it.

### 3. Get the new image running

**If the app runs `:latest`** (the default, see [Run the app on `:latest`](#run-the-app-on-latest)), there's nothing to change: containers pull `:latest` again whenever they start, so the new release goes live the next time the app restarts, gets a new revision or scales out. To make it live now, restart the revision:

```powershell
az containerapp revision restart -n sv-dev -g sv-dev --revision $(az containerapp show -n sv-dev -g sv-dev --query "properties.latestRevisionName" -o tsv)
```

Until then, replicas that are already running keep the previous image. When the app runs more than one replica, a scale-out can briefly serve the old and new release side by side.

**If the app is pinned to a version tag** (for example after a rollback, or to try a pre-release), switch it to the new one:

```powershell
az containerapp update -n sv-dev -g sv-dev --image "docker.io/veerendrahari/lipi-web:$tag"
```

No separate restart is needed: every `az containerapp update` (new image or changed environment variables) starts a new revision with fresh containers and moves traffic to it.

#### Run the app on `:latest`

Point the app at `:latest` once; after that every stable release reaches it without an image change:

```powershell
az containerapp update -n sv-dev -g sv-dev --image docker.io/veerendrahari/lipi-web:latest
```

To see which release is running, compare the image digest of the running replicas with the *Digest* in the Docker Release run summary, or check `org.opencontainers.image.version` on the image.

### 4. Sync non-secret settings

Only needed when `.env.prod` changed:

```powershell
./Scripts/deploy-env.ps1 -AppName sv-dev -ResourceGroup sv-dev -EnvFile .env.prod
```

### 5. Verify

```powershell
curl.exe https://www.shiva-vashi.com/health
```

```powershell
curl.exe https://www.shiva-vashi.com/health/ready
```

Check that the new revision is active and takes the traffic:

```powershell
az containerapp revision list -n sv-dev -g sv-dev --query "[].{name:name, active:properties.active, traffic:properties.trafficWeight, image:properties.template.containers[0].image, created:properties.createdTime}" -o table
```

Then in a browser:

- [ ] **Sign in** → **Sign in with Google** returns you signed in, with your name in the top bar.
- [ ] **Bhagavad Gita** shows verses, and a posted comment appears under your Google name.
- [ ] **Portfolio Analyser** opens for an allowlisted email and shows *Access denied* for others.

## Troubleshooting a release

| Symptom | Fix |
|---------|-----|
| Google shows `redirect_uri_mismatch` with an `http://` address | The app doesn't trust the Container Apps ingress proxy, so it thinks requests are plain HTTP. `LIPI_FORCE_HTTPS_SCHEME` isn't `true` on the app, so it sees the plain-HTTP last hop from the Container Apps proxy. It's set in `.env.prod`, so run step 4 (`deploy-env.ps1`), or set it directly: `az containerapp update -n sv-dev -g sv-dev --set-env-vars LIPI_FORCE_HTTPS_SCHEME=true`. Needs image `v3` or later. |
| Google shows `redirect_uri_mismatch` with an `https://` address | Add exactly that address to the OAuth client. Add both `www` and bare-domain addresses if the site answers on both. |
| Login page says sign-in isn't configured | The Google secrets aren't set or not referenced. Repeat [first-time setup](#first-time-setup-secrets-and-allowlists) steps 1–3. |
| Only test users can sign in | The Google consent screen is still in *Testing*. Click **Publish app** under **Audience**. |
| Gita shows "unavailable" messages | The managed identity is missing a storage role (see [Prerequisites](#prerequisites)). |

More in the [Troubleshooting guide](../guides/troubleshooting.md).

## Rollback

Rollback pins the app to a version tag. If the app ran `:latest`, `$live` is `...:latest`, which now holds the new release, so give the previous version tag instead (the example below). Once a fixed stable release is out, point the app back at `:latest` (see [Run the app on `:latest`](#run-the-app-on-latest)).

Switch back to the image noted in step 1:

```powershell
az containerapp update -n sv-dev -g sv-dev --image $live
```

In a new terminal `$live` is gone; give the image instead, for example:

```powershell
az containerapp update -n sv-dev -g sv-dev --image docker.io/veerendrahari/lipi-web:1.4.0
```

To roll back to an image from before versioned tags, use its old tag, for example `docker.io/veerendrahari/lipi-web:v3`, or for `v2` and earlier the old name, `docker.io/veerendrahari/webapp1:v2`.

Secrets and environment variables aren't tied to the image, so they stay as they are.

## Restart without a release

Needed only after changing a secret value on its own (`az containerapp secret set`), which doesn't restart anything:

```powershell
az containerapp revision restart -n sv-dev -g sv-dev --revision $(az containerapp show -n sv-dev -g sv-dev --query "properties.latestRevisionName" -o tsv)
```

## Data Protection keys

In production the keys that encrypt sign-in cookies are stored in Azure Blob Storage (`data-protection-keys/keys.xml` in the `LIPI_BLOB_CONTAINER_NAME` container), so signed-in users stay signed in across restarts and new revisions. Don't delete that blob: everyone would be signed out.

## Alternative: Docker host

To run on your own server instead of Container Apps:

1. Put production values in `UI/LiPi.Web/secrets.json` on the host (copy `secrets.template.json`) and restrict it to the deploying user (`chmod 600`). `docker-compose.yml` mounts it read-only at `/run/secrets/lipi_secrets` and sets `LIPI_SECRETS_PATH`:

   ```json
   {
     "LIPI_FINNHUB_API_KEY": "<your-finnhub-key>",
     "LIPI_GOOGLE_CLIENT_ID": "<google-oauth-client-id>",
     "LIPI_GOOGLE_CLIENT_SECRET": "<google-oauth-client-secret>",
     "LIPI_PORTFOLIO_ALLOWED_EMAILS": "you@example.com",
     "LIPI_GITA_ALLOWED_EMAILS": "you@example.com"
   }
   ```

2. Give the host access to Azure Storage. Outside Azure there is no managed identity, so set `AZURE_TENANT_ID`, `AZURE_CLIENT_ID` and `AZURE_CLIENT_SECRET` for a service principal with the storage roles above. Without Azure access, Data Protection fails in production mode and form pages return 500.
3. Put a TLS-terminating reverse proxy in front of port 8080 that sends `X-Forwarded-Proto: https`.
4. Start it:

   ```powershell
   docker compose up -d
   ```

5. Roll back by changing the `image:` tag in `docker-compose.yml` and running `docker compose up -d` again.

## Related

- [Configuration Reference](../reference/configuration.md): every `LIPI_*` setting
- [Google sign-in guide](../guides/google-sign-in.md)
- [Docker Compose Guide](../docker/docker-compose.md)
