# Troubleshooting

> **Last Updated:** 2026-12-08

## Common Issues

### Build fails on a code-style rule

**Symptom:** Build fails with an `IDE*` or `CA*` diagnostic reported as an error.  
**Cause:** `Directory.Build.props` sets `EnforceCodeStyleInBuild` and `AnalysisLevel=latest-recommended`, and `.editorconfig` raises some rules to errors. (`TreatWarningsAsErrors` itself is `false`.)  
**Fix:** Resolve the diagnostic rather than suppressing it with `#pragma`. Common causes:
- Nullable reference type issues (add `?` or null checks)
- Unused variables or `using` statements

### VS Code Run and Debug doesn't open the browser

**Symptom:** F5 builds and starts the app, but no browser opens.  
**Cause:** The `LiPi.Web` launch configuration opens the browser when the app prints `Now listening on: http://...`. Logging goes through Serilog, so that line only reaches the console because `AddLiPiLogging` adds a console logger for `Microsoft.Hosting.Lifetime` when running locally (`LIPI_APP_ENV` unset or `dev`).  
**Fix:**
1. Check the Debug Console for `Now listening on: http://localhost:5145`. If it's missing, check that `ASPNETCORE_ENVIRONMENT` is `dev` in `.vscode/launch.json`.
2. If the line is there, open http://localhost:5145 yourself; the app is running.

### Docker container won't start

**Symptom:** Container exits immediately after `docker-compose up`.  
**Fix:**
1. Check logs: `docker logs lipi-web`
2. Verify `.env.prod` exists in the repository root and `UI/LiPi.Web/secrets.json` exists (Compose mounts it)
3. Ensure port 8080 is not already in use
4. Look for a `FormatException` about `LIPI_TRUSTED_PROXY_NETWORKS` or `LIPI_FORCE_HTTPS_SCHEME`: an invalid value stops startup

### Health check reports unhealthy

**Symptom:** `/health/ready` returns unhealthy.  
**Cause:** Azure Storage is unreachable, or the app's identity lacks a storage role.  
**Fix:**
1. Look at which check failed in the response (`azure-blob-storage` or `azure-table-storage`). The response leaves out error details; find them in the app logs, under the health check's name.
2. Check network connectivity to Azure.
3. Check that the managed identity (or service principal) has *Storage Blob Data Contributor* and *Storage Table Data Contributor* on the storage account. See [Deployment → Prerequisites](../operations/deployment.md#prerequisites).

The table check reads one row from the Gita comments table. A table that doesn't exist yet counts as healthy, because it's created on the first comment.

### Authentication redirect loop

**Symptom:** Login page keeps redirecting back to itself.  
**Fix:**
1. Clear browser cookies for the site
2. Verify `LIPI_AUTH_MODE` is `Cookie` (in `ApiKey` mode with `LIPI_AUTH_ENABLED=true`, `AuthMiddleware` rejects requests without an `X-Api-Key` header)
3. Check that Data Protection keys persist: the `dp-keys` volume with Compose, or Blob Storage access on Container Apps
4. Over plain HTTP the `Secure` auth cookie is never sent back. Use `https://localhost:7096` locally

### Google sign-in fails with `redirect_uri_mismatch`

**Symptom:** Google shows "Error 400: redirect_uri_mismatch" after clicking "Sign in with Google".  
**Fix:**
1. Add `https://<your-host>/signin-google` to the OAuth client's authorized redirect URIs in Google Cloud Console.
2. If the URI in the error starts with `http://`, the app isn't trusting your proxy's `X-Forwarded-Proto: https`. Make sure the proxy sends that header, and if the proxy's address isn't loopback or private, add its network to `LIPI_TRUSTED_PROXY_NETWORKS` (CIDR, e.g. `100.64.0.0/10`). On Azure Container Apps, set `LIPI_FORCE_HTTPS_SCHEME=true` instead.

### Every visitor gets rate-limited together (HTTP 429)

**Cause:** The app sees all requests as coming from the proxy's IP because it doesn't trust that proxy, so everyone shares one rate-limit bucket.  
**Fix:** Add the proxy's network to `LIPI_TRUSTED_PROXY_NETWORKS`.

### "Sign-in isn't configured on this server yet"

**Cause:** `LIPI_GOOGLE_CLIENT_ID` or `LIPI_GOOGLE_CLIENT_SECRET` is missing. Set both and restart.

### Signed in but Portfolio or Gita shows "Access denied"

**Cause:** Your Google email isn't in `LIPI_PORTFOLIO_ALLOWED_EMAILS` (Portfolio) or `LIPI_GITA_ALLOWED_EMAILS` (Gita). The lists are separate. Add it (comma-separated) and restart.

### Bhagavad Gita shows "Comments are unavailable right now"

**Cause:** The app can't reach Azure Table Storage. Locally this usually means no Azure credential: `DefaultAzureCredential` found no Azure CLI login, Azure PowerShell login or supported Visual Studio account. The app log in `.artifacts/logs/` shows `DefaultAzureCredential failed to retrieve a token`.  
**Fix:**
1. Install the Azure CLI and sign in: `winget install -e --id Microsoft.AzureCLI`, then `az login` in a new terminal.
2. Give that account **Storage Table Data Contributor** and **Storage Blob Data Contributor** on the storage account (Owner/Contributor alone don't grant data access).
3. Restart the app.

If the page says the verses can't be loaded, blob storage is unreachable too (in `dev`, verses come from local CSV files, so this only happens in other environments).

### Static assets not loading

**Symptom:** CSS/JS files return 404 in non-development environments.  
**Cause:** `UseStaticWebAssets()` is called but assets may not be published.  
**Fix:** Ensure `dotnet publish` includes static assets, or verify the Docker build copies `wwwroot/`.

## Debugging Tips

- In `dev`, no exception handler is registered, so exceptions aren't replaced by the `/Home/Error` page
- Local logs are in `.artifacts/logs/lipi-<date>.txt`; production logs are in the blob container under `logs/{yyyy}/{MM}/{dd}/`
- Use `/health` endpoint to verify the app is running
- Use `LiPi.Manual.ConsoleApp` for isolated service testing
