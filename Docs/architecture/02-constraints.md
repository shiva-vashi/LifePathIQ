# 2. Constraints

> **Last Updated:** 2026-12-11

## 2.1 Technical Constraints

| Constraint | Description |
|-----------|-------------|
| .NET 11 | Target framework for all projects. `global.json` pins SDK `11.0.100` with `latestFeature` roll-forward |
| C# latest | Language version set to `latest` |
| Nullable enabled | All projects enforce nullable reference types |
| Code style in build | `EnforceCodeStyleInBuild` with `AnalysisLevel=latest-recommended`. `TreatWarningsAsErrors` is `false`, so warnings don't fail the build |
| Central build props | `Directory.Build.props` controls TFM, analysis and output paths; `Directory.Packages.props` holds package versions |
| Docker | One Linux container image (`veerendrahari/lipi-web`), run on Azure Container Apps in production |
| Azure Storage only | No relational database: Blob Storage and Table Storage, reached with `DefaultAzureCredential` |

## 2.2 Organizational Constraints

| Constraint | Description |
|-----------|-------------|
| Git branching | `feature/*` → `stage` → `main`. PRs target `stage`; only `stage` may merge into `main` |
| CI gate | `build-and-test.yml` must pass, including 80% line coverage per project |
| Structured logging | Use `ILoggingService` typed methods (`LogMethodSuccessAsync`, `LogRestFailureAsync`, ...) for application logs |
| No business logic in UI | Calculations live in `LiPi.BL`; controllers stay thin |
| Secrets | Only in the git-ignored `secrets.json` or Container App secrets |

## 2.3 Conventions

- Namespace matches folder structure
- One class per file
- Interface prefix: `I` (for example `ICompoundGrowthCalculator`)
- Solution folders: `Common/`, `UI/`, `Tests/`
- Build output goes to `.artifacts/_Bin/` and `.artifacts/_Obj/`; local log files go to `.artifacts/logs/`
