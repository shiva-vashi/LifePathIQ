# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Added
- `create-pr.yml` (manual): opens a pull request, or updates the open one for the same branches, with a body that follows `.github/pull_request_template.md` and lists the `CHANGELOG.md` entries the branch adds under *What and why*. The body is built by `.github/scripts/pr-body.sh`, which also runs locally. Uses the `PR_TOKEN` secret when set so the PR's checks run
- `docker-release.yml` (manual): for a release tag, runs Build and Test on that commit and then pushes two tags to Docker Hub, `veerendrahari/lipi-web:<version>` and `:latest` (pre-releases push only the version tag). Point the Container App at `:latest` once and each stable release goes live when the app next restarts; the version tags stay for rollback. It won't replace an existing version tag unless asked. Needs the `DOCKERHUB_USERNAME` and `DOCKERHUB_TOKEN` secrets
- **Community files:** a pull request template, `SECURITY.md` (how to report a vulnerability privately) and `CODE_OF_CONDUCT.md` (Contributor Covenant 2.1); `CONTRIBUTING.md` links them.
- **Issue forms** in `.github/ISSUE_TEMPLATE/`: Bug report and Feature request; blank issues are off and the docs are linked.
- MIT License (`LICENSE`); README links it
- README links the live site, https://www.shiva-vashi.com/
- Workflows now that the repository is public: `codeql.yml` (CodeQL code scanning for C# on pushes, PRs and weekly), `dependency-review.yml` (fails PRs that add a dependency with a high or critical vulnerability) and `actionlint.yml` (lints workflow files)
- "Sign in with Google" via ASP.NET Core external login (`LIPI_GOOGLE_CLIENT_ID`, `LIPI_GOOGLE_CLIENT_SECRET`); no user database
- `PortfolioAccess` policy: Portfolio Analyser and Portfolio Charting require an email on `LIPI_PORTFOLIO_ALLOWED_EMAILS`
- `GitaAccess` policy: the Bhagavad Gita pages require an email on their own list, `LIPI_GITA_ALLOWED_EMAILS`, independent of the Portfolio list
- `/Account/AccessDenied` page and a sign-in / sign-out control in the navigation bar
- Git-ignored `UI/LiPi.Web/secrets.json` for secrets, with a committed `secrets.template.json`; `LIPI_SECRETS_PATH` overrides its location. docker-compose mounts it as a Compose secret
- `Docs/guides/google-sign-in.md`: step-by-step Google Cloud OAuth setup for local and production
- `.vscode/extensions.json` recommending C# Dev Kit so the VS Code Testing panel finds the tests
- `LIPI_TRUSTED_PROXY_NETWORKS` setting for which reverse-proxy networks may set `X-Forwarded-*` headers
- Comprehensive Arc42 architecture documentation
- C4 model diagrams (Context, Container, Component levels)
- Developer guides (getting started, development, testing, troubleshooting)
- Operations documentation (deployment, runbook, monitoring)
- Reference documentation (API, data models, configuration, error codes)
- `docker-compose.local.yml` override for running the container on a developer machine without Azure access (`dev` environment, Data Protection keys in the `dp-keys` volume).
- `LIPI_FORCE_HTTPS_SCHEME` setting: treats every request as HTTPS on HTTPS-only platforms (Azure Container Apps behind Cloudflare), so the Google redirect URI is `https://` without trusting any proxy network. On in `.env.prod`.
- `.github/dependabot.yml`: one grouped update PR into `stage` every two months for NuGet, GitHub Actions, and the Docker base images
- CI publishes a *Unit test results* check and uploads `.trx` and coverage files as the `test-results` artifact

### Changed
- Docker images are tagged with the release version (`lipi-web:1.4.0` for release `v1.4.0`) instead of their own `v3`, `v4` numbering, and are built and pushed by `docker-release.yml` instead of by hand. The deployment guide's release and rollback steps follow suit
- Upgraded from .NET 10 to .NET 11: every project targets `net11.0`, `global.json` pins SDK `11.0.100` (with `latestFeature` roll-forward), the Docker image builds on `sdk:11.0` and runs on `aspnet:11.0`, and the Microsoft packages move to 11.x (the `Microsoft.Extensions.DependencyInjection.Abstractions` pin was still on a 10.0 preview). The VS Code debug launch points at the `net11.0` output folder. .NET 11 is a Standard Term Support release (supported for 18 months)
- Workflow fixes from actionlint's first run: `build-and-test.yml` passes test results to `publish-unit-test-result-action` with `files` instead of the deprecated `trx_files`, and `create-release.yml` writes its outputs in one redirect (shellcheck SC2129)
- Web project renamed from `LiPi.WebApp1` to `LiPi.Web` (folder, project, namespaces, test project `LiPi.Web.Tests`). The Docker image is now `veerendrahari/lipi-web` (releases up to `v2` stay under `veerendrahari/webapp1`) and the Compose service and container are `lipi-web`. The Data Protection application name is now `LiPi.Web` too, so on first deploy everyone is signed out once and must sign in again
- Gita comments are attributed to the signed-in account name; the free-text name field is gone
- Auth cookie uses `SameSite=Lax` (required for the redirect back from Google)
- Deployment guide rewritten for Azure Container Apps: secrets and allowlists as Container App secrets, release and rollback steps, and a Docker-host alternative.
- Workflows reworked to match Project-Rudra's. `Building-And-Testing.yml` is now `build-and-test.yml`: it reads the SDK from `global.json`, keeps one coverage comment per PR instead of adding one on every push, and only its report job can write to PRs. `Dependabot-Auto-Merge.yml` is now `dependabot-auto-merge.yml` and only handles PRs into `stage`
- Documentation brought in line with the code: `Readme.md` (was empty) now has an overview, quick start and documentation links; `CONTRIBUTING.md` no longer describes another project; the Arc42 pages, C4 diagrams, flowcharts, sequences, reference, guides, operations and Docker pages now cover Google sign-in and the allowlist policies, Azure Container Apps hosting, Open-Meteo and Yahoo Finance, `ILoggingService` (the usage guide described a non-existent `ILoggingServiceV2`), the real middleware order, every `LIPI_*` setting, the hourly blob log path (`logs/{yyyy}/{MM}/{dd}/{yyyyMMdd}_{HH}.txt`), and `TreatWarningsAsErrors` being `false`
- `create-release.yml` inputs changed: `version` (no `v`), `release_type` (stable or prerelease), `target_branch`, `change_request`, `title`, `notes`, `generate_notes`, `draft`. It rejects existing tags and stable releases from `stage`, runs the build and tests on the commit to tag, and takes release notes from `CHANGELOG.md`

### Removed
- Shared-password login and the `LIPI_LOGIN_PASSWORD` setting
- `Dependency-Review.yml` and `CodeQL.yml` workflows: both need GitHub Advanced Security, which this private repository doesn't have, so they failed on every run. Re-added as `codeql.yml` and `dependency-review.yml` once the repository became public (see Added)

### Fixed
- All 75 open CodeQL code scanning alerts:
  - Catch-all handlers no longer swallow fatal exceptions: they use `when (!ex.IsFatal())` (new `ExceptionExtensions.IsFatal` in `LiPi.Logging`), and tests catch the exact exception type
  - `Path.Combine` replaced with `Path.Join`, so a rooted later argument can't silently discard the base directory (e.g. the local blob fallback in `BlobStorageService`)
  - `HttpRequestMessage`, `HttpResponseMessage` and test `FormUrlEncodedContent` instances are disposed
  - Mortgage amortization keeps the growing property tax, insurance, HOA and other costs in a `RecurringCosts` value instead of four `ref` parameters; one-time payments are summed with LINQ. Results are unchanged (pinned by a new test)
  - Gita CSV parsing uses a `StringBuilder` and LINQ; the unused `GetAvailableChapters` is gone
  - Smaller fixes: useless assignments and casts, a redundant null-conditional in the Weather view, and the Gita comment table flag is set from a static method
  - `codeql.yml` drops results in generated build output (`.artifacts/`) before uploading, which removes the alerts on Razor `*.g.cs` files
- VS Code Run and Debug started the site but never opened the browser: Serilog replaced the console logger, so the host's `Now listening on:` line that `serverReadyAction` waits for was never printed. When running locally, the host's startup and shutdown messages (`Microsoft.Hosting.Lifetime`) now go to the console; everything else still goes to the Blob and file logs only
- Web integration tests failed on the Linux CI runner (`Access to the path '/app' is denied`): they wrote Data Protection keys to the default `/app/keys`. The test factory now sets `DP_KEYS_PATH` to a temporary folder
- `/health/ready` reported Azure Table Storage as unhealthy (403) in production. The check read account-level service properties, which the app's *Storage Table Data Contributor* role doesn't allow; it now reads one row from the Gita comments table, and a not-yet-created table counts as healthy
- Bhagavad Gita page no longer returns HTTP 500 when Azure Storage is unreachable (for example, no Azure login on a dev machine). Verses still show with a "comments unavailable" notice; if the verses themselves can't load, the page says so. The comments repository no longer calls storage in its constructor, treats a missing table as "no comments yet", and creates the table on first write. A failed comment post shows an inline error instead of failing silently
- "Sign in with Google" button did nothing: the Content-Security-Policy `form-action` directive blocked the redirect to `accounts.google.com`
- Reverse-proxy headers are now trusted from loopback and private networks by default. Previously only loopback was trusted, so behind a Docker proxy every visitor shared one rate-limit bucket and the app built `http://` URLs (breaking Google sign-in redirect URIs)
- Docker build failed with "A compatible .NET SDK was not found": the Dockerfile used the `10.0-preview` images; it now uses the released `aspnet:10.0` and `sdk:10.0` images.
- "Sign in with Google" button was invisible in dark mode until hovered; it now follows the light/dark theme.
- `enforce-branch-rule.yml` let any branch whose name contained "stage" (such as `feature-stage-x`) into `main`, and accepted `stage` from forks. It now requires exactly `stage` from this repository, and runs again when a PR's base branch changes

### Security
- Script injection in `enforce-branch-rule.yml` and `create-release.yml`: branch names and release inputs went straight into shell scripts. They are now passed through environment variables
- `/health/ready` no longer returns exception messages (Azure error text, request IDs) to anonymous callers; they are still logged
- Secrets removed from tracked files: the Finnhub key from `launchSettings.json` and `.env.dev`, and the Google/allowlist placeholders from `.env.*`. `secrets.json` is excluded from git, build/publish output and the Docker build context. Keys already in git history still need rotating
- `.env` files removed from git history; `.gitignore` now ignores `.env.*` except `.env.example`
- `Docs/operations/secret-rotation.md`: how to rotate the Finnhub key and Google client secret locally and on Azure Container Apps
- Request logs record the client IP resolved by the forwarded-headers middleware instead of the raw `X-Forwarded-For` header, which clients could spoof
- New Gita comments are rendered with `textContent` instead of `innerHTML`, closing a script-injection path

---

*For older changes, see Git history.*
