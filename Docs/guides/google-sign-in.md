# Setting Up Google Sign-In

> **Last Updated:** 2026-12-06 | **Time to complete:** 15–20 minutes

This guide connects LifePathIQ to a Google Cloud OAuth client so visitors can use **Sign in with Google**. You do it once per environment (local, production).

## How it works

```mermaid
sequenceDiagram
    actor User
    participant App as LifePathIQ
    participant Google

    User->>App: Clicks "Sign in with Google"
    App-->>User: 302 → accounts.google.com (client ID + redirect URI)
    User->>Google: Signs in, approves name + email
    Google-->>User: 302 → https://<host>/signin-google?code=...
    User->>App: GET /signin-google
    App->>Google: Exchanges code (client ID + secret)
    App-->>User: Sets auth cookie, returns to the page they wanted
```

- No user database: Google confirms who the visitor is, and the app keeps that in an encrypted cookie for 2 hours (sliding).
- The app asks Google only for the basic `openid`, `profile` and `email` scopes.
- **Bhagavad Gita** pages: only emails listed in `LIPI_GITA_ALLOWED_EMAILS`. Comments are posted under the account's name.
- **Portfolio Analyser / Portfolio Charting**: only emails listed in `LIPI_PORTFOLIO_ALLOWED_EMAILS`.
- The two lists are independent: an email can be on either, both, or neither. Anyone signed in but not on the page's list sees *Access denied*.

## What you need

- A Google account with access to [Google Cloud Console](https://console.cloud.google.com/)
- The address the app is served from, for example `https://lifepathiq.example.com`. Google requires HTTPS for every host except `localhost`.
- For local runs: the .NET HTTPS development certificate (step 5)

## 1. Create a Google Cloud project

1. Open [Google Cloud Console](https://console.cloud.google.com/).
2. Use the project picker at the top → **New project**.
3. Name it (for example `LifePathIQ`) and click **Create**, then select it.

One project can hold the OAuth clients for all your environments.

## 2. Configure the consent screen

Google calls this area **Google Auth Platform** (older docs say *OAuth consent screen*).

1. Go to **APIs & Services → OAuth consent screen**. If the project has none yet, click **Get started**.
2. **App information**: app name (`LifePathIQ`) and a support email. Visitors see both on Google's sign-in page.
3. **Audience**: choose **External**, so any Google account can sign in. *Internal* only exists for Google Workspace organizations.
4. **Contact information**: an email for Google's notices.
5. Accept the policy and click **Create**.

No scopes need to be added under **Data Access**: `openid`, `profile` and `email` are allowed by default.

### Testing vs. production

A new app starts in **Testing** status:

| Status | Who can sign in | When to use |
|--------|-----------------|-------------|
| **Testing** | Only accounts listed under **Audience → Test users** (up to 100) | Local development, or a private site for a few people |
| **In production** | Any Google account | A public site where strangers read and comment on the Gita |

To go public, open **Audience** and click **Publish app**. Apps that use only the basic scopes don't normally need Google's verification review. Google may still ask you to verify your branding (app name, logo, domain) before your app name and logo show on the sign-in screen.

## 3. Create the OAuth client

1. Go to **APIs & Services → Credentials**, or **Google Auth Platform → Clients**.
2. Click **Create client** (or **Create credentials → OAuth client ID**).
3. **Application type**: **Web application**.
4. **Name**: for example `LifePathIQ web`.
5. Under **Authorized redirect URIs**, add every address the app runs on, each ending in `/signin-google`:

   | Environment | Redirect URI |
   |-------------|--------------|
   | Local (`https` launch profile) | `https://localhost:7096/signin-google` |
   | Local Docker (`docker-compose.local.yml`) | `http://localhost:8080/signin-google` |
   | Production | `https://<your-domain>/signin-google` |

   The URI must match exactly: scheme, host, port, and no trailing slash. **Authorized JavaScript origins** can stay empty.
6. Click **Create**.
7. Copy the **Client ID** and **Client secret** right away, or click **Download JSON**. Google may not show the secret again. If you lose it, add a new secret on the client's page and delete the old one.

Redirect URI changes can take a few minutes to apply, sometimes longer.

## 4. Put the values in `secrets.json`

Secrets never go in `.env` files, `launchSettings.json` or appsettings. They go in the git-ignored `UI/LiPi.Web/secrets.json`.

1. Create the file from the template if it doesn't exist yet:

   ```powershell
   Copy-Item UI/LiPi.Web/secrets.template.json UI/LiPi.Web/secrets.json
   ```

2. Fill in the Google values and both allowlists:

   ```jsonc
   {
     "LIPI_FINNHUB_API_KEY": "<your-finnhub-key>",
     "LIPI_GOOGLE_CLIENT_ID": "1234567890-abc123.apps.googleusercontent.com",
     "LIPI_GOOGLE_CLIENT_SECRET": "<client-secret>",
     "LIPI_PORTFOLIO_ALLOWED_EMAILS": "you@gmail.com",
     "LIPI_GITA_ALLOWED_EMAILS": "you@gmail.com, family.member@gmail.com"
   }
   ```

   - Both allowlists take comma- or semicolon-separated values and ignore case. Leaving one empty locks its pages for everyone.
   - The app reads these values at startup, so restart it after any change.

See [Configuration Reference → Secrets file](../reference/configuration.md#secrets-file) for load order and overrides.

## 5. Run and test locally

Use HTTPS locally too. The auth and sign-in cookies are marked `Secure`; over plain `http://` some browsers drop them, which shows up as a *Correlation failed* error or a loop back to the login page.

1. Trust the .NET development certificate (once per machine):

   ```powershell
   dotnet dev-certs https --trust
   ```

2. Start the app with the `https` launch profile:

   ```powershell
   dotnet run --project UI/LiPi.Web --launch-profile https
   ```

   The VS Code debug configuration in `.vscode/launch.json` listens on `http://localhost:5145` only, so start it from the terminal as above for sign-in testing.

3. Open `https://localhost:7096`, click **Sign in** in the top bar, then **Sign in with Google**.
4. Check the result:
   - [ ] The top bar shows your Google name and a **Sign out** button.
   - [ ] **Devotional → Bhagavad Gita** opens if your email is on the Gita list, and a posted comment shows your Google name.
   - [ ] **Portfolio Analyser** opens if your email is on the Portfolio list, and shows *Access denied* if it isn't.
   - [ ] **Sign out** returns you to the home page signed out.

## 6. Production (Docker)

1. **Redirect URI.** Make sure `https://<your-domain>/signin-google` is listed on the OAuth client (step 3).
2. **Secrets.** Create `UI/LiPi.Web/secrets.json` on the server with production values and restrict it to the deploying user (`chmod 600`). `docker-compose.yml` mounts it read-only into the container at `/run/secrets/lipi_secrets`. Compose refuses to start if the file is missing.
3. **HTTPS in front of the app.** The container listens on plain HTTP port 8080, so put a TLS-terminating reverse proxy (nginx, Caddy, Traefik, or a cloud load balancer) in front of it. The proxy must send `X-Forwarded-Proto: https`.
4. **Trusted proxy.** The app accepts forwarded headers from loopback and private addresses by default, which covers a proxy on the same Docker network or host. If your proxy reaches the app from any other address, add its network to `LIPI_TRUSTED_PROXY_NETWORKS` in `.env.prod` (CIDR, for example `100.64.0.0/10`). On Azure Container Apps, `LIPI_FORCE_HTTPS_SCHEME=true` (already in `.env.prod`) does this job instead; see the [Deployment Guide](../operations/deployment.md).
5. **Publish the consent screen** (step 2) if people other than your test users should sign in.
6. Deploy:

   ```powershell
   docker compose up -d
   ```

7. Run the checklist from step 5 against the production URL.

## Troubleshooting

| Symptom | Cause | Fix |
|---------|-------|-----|
| Login page says *"Sign-in isn't configured on this server yet"* | `LIPI_GOOGLE_CLIENT_ID` or `LIPI_GOOGLE_CLIENT_SECRET` is empty or wasn't loaded | Fill in both in `secrets.json` and restart. In Docker, check the file exists on the host and `LIPI_SECRETS_PATH` is set. |
| Google: **Error 400: redirect_uri_mismatch** | The redirect URI the app sent isn't on the OAuth client | The error page shows the URI that was sent. Add exactly that URI to the client. If it starts with `http://` in production, the app isn't trusting your proxy; see step 6.3–6.4. |
| Google: **Error 401: invalid_client** | Wrong client ID or secret, or the secret was deleted | Copy the values again, or create a new secret, and restart. |
| Google: **Error 403: access_denied** / "has not completed the Google verification process" | The app is in **Testing** and this account isn't a test user | Add the account under **Audience → Test users**, or publish the app. |
| App error page after returning from Google, log mentions **Correlation failed** | The sign-in cookies were lost on the way back: plain HTTP, or blocked cookies | Use HTTPS (local `https` profile, or a TLS proxy in production), and allow cookies for the site. |
| Signed in, but Portfolio or Gita shows **Access denied** | Your Google email isn't in that page's list (`LIPI_PORTFOLIO_ALLOWED_EMAILS` or `LIPI_GITA_ALLOWED_EMAILS`) | Add it to `secrets.json` and restart. The value is the account's primary email, matched without regard to case. |
| Sign-in works, but you're signed out after a container restart | Data Protection keys were lost, so old cookies can't be decrypted | Check the `dp-keys` volume (or blob storage) is persisted. Users just sign in again. |

More in the [Troubleshooting guide](troubleshooting.md).

## Related

- [Configuration Reference](../reference/configuration.md): every `LIPI_*` setting and the secrets file
- [ADR-005: Cookie Authentication with Sign in with Google](../architecture/09-decisions.md#adr-005-cookie-authentication-with-sign-in-with-google)
- [Deployment Guide](../operations/deployment.md)
- Microsoft: [Google external login setup in ASP.NET Core](https://learn.microsoft.com/aspnet/core/security/authentication/social/google-logins)
