# Rotating Secrets

> **Last Updated:** 2026-12-06

This guide shows how to replace each secret the app uses. Rotate a secret on a regular schedule, when someone with access leaves, or whenever you think a value may have been exposed.

## Where secrets live

| Environment | Location |
|-------------|----------|
| Local development | `UI/LiPi.Web/secrets.json` (git-ignored). Template: `secrets.template.json` |
| Production (Azure Container Apps, `sv-dev`) | Container App secrets, referenced by environment variables with `secretref:` |
| Docker host | `UI/LiPi.Web/secrets.json` on the host, mounted as a Compose secret |

See [Configuration → Secrets file](../reference/configuration.md#secrets-file) and [Deployment → How settings reach the Container App](deployment.md#how-settings-reach-the-container-app).

## Secrets at a glance

| Setting | Container App secret | Issued by |
|---------|----------------------|-----------|
| `LIPI_FINNHUB_API_KEY` | `finnhub-api-key` | [Finnhub dashboard](https://finnhub.io/dashboard) |
| `LIPI_GOOGLE_CLIENT_SECRET` | `google-client-secret` | [Google Cloud Console → Credentials](https://console.cloud.google.com/apis/credentials) |
| `LIPI_GOOGLE_CLIENT_ID` | `google-client-id` | Google Cloud Console. Changes only if you create a new OAuth client |

`LIPI_BLOB_STORAGE_URI` isn't a secret: it holds only the storage account address, and the app authenticates with managed identity.

## How rotation works

Every rotation follows the same pattern:

1. Get the new value from the issuer.
2. Put it in your local `secrets.json`.
3. Copy it to the Container App secret. The commands below read the value from `secrets.json`, so it's never typed or shown.
4. Restart the active revision. Changing a secret doesn't restart the app on its own.
5. Check that the feature still works.
6. Retire the old value at the issuer, if it's still valid.

Run the commands from the repository root, in one PowerShell session.

## Rotate the Finnhub API key

Regenerating the key on Finnhub disables the old one at once, so the Portfolio pages fail until production has the new key. Do the steps without a long pause.

1. Sign in at [finnhub.io/dashboard](https://finnhub.io/dashboard) and regenerate the **API key**. Don't use the **webhook secret**, which looks similar.
2. Put the new key in `LIPI_FINNHUB_API_KEY` in `UI/LiPi.Web/secrets.json`.
3. Update the Container App secret:

   ```powershell
   $s = Get-Content UI\LiPi.Web\secrets.json -Raw | ConvertFrom-Json
   az containerapp secret set -n sv-dev -g sv-dev --secrets "finnhub-api-key=$($s.LIPI_FINNHUB_API_KEY)"
   ```

4. [Restart the active revision](#restart-the-active-revision).
5. Open **Portfolio Analyser**, locally and in production. Quotes load without an API error.
6. Update any Docker host that has its own `secrets.json`.

## Rotate the Google client secret

Google lets an OAuth client have two secrets at once, so this rotation has no downtime.

1. In [Google Cloud Console → Credentials](https://console.cloud.google.com/apis/credentials), open the app's OAuth client (type *Web application*).
2. Click **Add secret** and copy the new secret.
3. Put it in `LIPI_GOOGLE_CLIENT_SECRET` in `UI/LiPi.Web/secrets.json`.
4. Update the Container App secret:

   ```powershell
   $s = Get-Content UI\LiPi.Web\secrets.json -Raw | ConvertFrom-Json
   az containerapp secret set -n sv-dev -g sv-dev --secrets "google-client-secret=$($s.LIPI_GOOGLE_CLIENT_SECRET)"
   ```

5. [Restart the active revision](#restart-the-active-revision).
6. Sign out, then **Sign in with Google**, locally and in production. You return signed in.
7. Back on the OAuth client, disable the old secret, then delete it.

Rotating the client secret doesn't sign anyone out. Sign-in cookies are protected by the Data Protection keys, not the client secret.

## Restart the active revision

```powershell
az containerapp revision restart -n sv-dev -g sv-dev --revision $(az containerapp show -n sv-dev -g sv-dev --query "properties.latestRevisionName" -o tsv)
```

Then check that the revision is healthy:

```powershell
az containerapp revision list -n sv-dev -g sv-dev --query "[?properties.trafficWeight>``0``].{name:name, health:properties.healthState}" -o table
```

## Good practice

- Keep secrets only in `secrets.json` and Container App secrets, never in `.env` files, `launchSettings.json` or `appsettings*.json`. `.gitignore` excludes `.env.*` (except `.env.example`) and `secrets.json`.
- Before committing, run `git status` and make sure no secrets file is staged.
- Remove settings the app no longer reads from the Container App, for example with `az containerapp update -n sv-dev -g sv-dev --remove-env-vars <NAME>`.

## Related

- [Deployment Guide](deployment.md)
- [Configuration Reference](../reference/configuration.md)
- [Google sign-in guide](../guides/google-sign-in.md)
