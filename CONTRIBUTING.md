# Contributing to LifePathIQ

> **Last Updated:** 2026-12-08

Thank you for contributing to LifePathIQ.

---

## Code of Conduct

Be professional and respectful in all interactions. By taking part you agree to the
[Code of Conduct](CODE_OF_CONDUCT.md) (Contributor Covenant 2.1). Report security problems
privately as described in [SECURITY.md](SECURITY.md), not in an issue.

---

## Getting Started

1. **Clone the repository:**
   ```bash
   git clone git@github.com:shiva-vashi/LifePathIQ.git
   cd LifePathIQ
   ```

2. **Set up your environment:** Follow the [Getting Started Guide](Docs/guides/getting-started.md).

3. **Create a feature branch** from `stage`:
   ```bash
   git checkout stage
   git pull origin stage
   git checkout -b feature/your-feature-name
   ```

---

## Development Workflow

1. Make changes following the [Development Guide](Docs/guides/development.md).
2. Build: `dotnet build LiPi.slnx`
3. Run all tests: `dotnet test LiPi.slnx`
4. Commit with clear, descriptive messages.
5. Push your branch and open a pull request into `stage`.

---

## Pull Request Process

1. **Target branch:** All PRs, hotfixes included, target `stage`. Only `stage` itself may merge into `main`; the *Source must be stage* check fails any other source.
2. **Description:** Summarize the change and the reason for it.
3. **Tests:** All tests must pass. Add tests for new behavior.
4. **Code coverage:** `build-and-test.yml` fails if a project (except `LiPi.Dto` and `LiPi.Manual.ConsoleApp`) drops below 80% line coverage, and posts a coverage comment on the PR.
5. **Documentation:** When you change behavior, update `CHANGELOG.md` under `## [Unreleased]` and the matching page in `Docs/`, and bump that page's **Last Updated** date.
6. **Review:** At least one other person approves the PR before merge.

---

## Coding Standards

| Convention | Details |
|------------|---------|
| **Project naming** | `LiPi.*` prefix |
| **Interface naming** | `I` prefix (for example `ICompoundGrowthCalculator`, `IGitaCommentRepository`) |
| **Layering** | Controllers stay thin. Calculations go in `LiPi.BL`, external calls in `LiPi.Sa` |
| **DI registration** | Register services in `LiPiServiceExtensions.AddLiPiServices`. BL and storage services are scoped; HTTP services use typed clients with `AddLiPiResilienceHandler()` |
| **Logging** | Inject `ILoggingService` and use its typed methods (`LogMethodSuccessAsync`, `LogRestFailureAsync`, and so on). See the [Logging Service Usage Guide](Docs/LoggingServiceV2-Usage.md) |
| **Serialization** | `System.Text.Json` |
| **Secrets** | Only in `UI/LiPi.Web/secrets.json` (git-ignored) or Container App secrets. Never in `.env.*`, `launchSettings.json` or `appsettings*.json` |
| **Build settings** | Inherit from `Directory.Build.props`; don't repeat TFM, nullable or analyzer settings in `.csproj` files |

---

## Adding New Features

See [Development Guide → Adding a New Feature](Docs/guides/development.md#adding-a-new-feature) for the checklist: DTO, business logic, DI registration, controller, tests, and view.

---

## Reporting Issues

Open an issue with one of the forms: **Bug report** (steps to reproduce, expected and actual
behavior, and relevant log entries from Azure Blob Storage or `.artifacts/logs/` locally) or
**Feature request**.

---

## Documentation

If your change affects architecture, configuration, or public interfaces, update the relevant page in `Docs/`. See [Docs/INDEX.md](Docs/INDEX.md) for the full documentation map.
