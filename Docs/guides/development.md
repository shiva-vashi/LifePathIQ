# Development Guide

> **Last Updated:** 2026-12-11

## Branching Strategy

```
feature/* → stage → main
```

- Create feature branches from `stage`
- PRs target `stage`, hotfixes included
- `stage` is merged to `main` for releases. The *Source must be stage* check (`enforce-branch-rule.yml`) fails any PR into `main` from another branch or from a fork

### Opening a pull request

Push your branch, then run **Actions → Create Pull Request → Run workflow** with the source branch, the target (`stage`, or `main` from `stage` only), a title and, optionally, the issue it fixes. The PR body follows `.github/pull_request_template.md`: *What and why* gets the `CHANGELOG.md` lines your branch adds, under their *Added* / *Changed* / *Fixed* headings, plus `Fixes #<issue>`. *How it was tested* and the checklist are left for you to fill in. If an open PR already exists for the same branches, the workflow updates its title and body instead, so run it again after adding CHANGELOG entries.

To preview the body locally (Git Bash):

```bash
bash .github/scripts/pr-body.sh origin/stage HEAD 12
```

The workflow opens the PR with the `PR_TOKEN` secret, a fine-grained personal access token with *Contents: Read* and *Pull requests: Read and write* on this repository. Without it, it falls back to `GITHUB_TOKEN` and warns: GitHub doesn't run workflows on a PR opened with `GITHUB_TOKEN`, so *Build and test (.NET)* won't start until the next push to the branch. Either way, **Settings → Actions → General → Allow GitHub Actions to create and approve pull requests** must be on.

## Continuous Integration

GitHub Actions workflows live in `.github/workflows/`:

| Workflow | Runs on | What it does |
|----------|---------|--------------|
| `build-and-test.yml` | Push and PR to `main`/`stage`, manual, called by `create-release.yml` and `docker-release.yml` | Restores, builds, and tests with the SDK from `global.json`. Fails if any project except `LiPi.Dto` and `LiPi.Manual.ConsoleApp` is below 80% line coverage. Publishes a *Unit test results* check, uploads `.trx` and coverage files as the `test-results` artifact, and keeps one coverage comment on the PR up to date |
| `enforce-branch-rule.yml` | PR to `main` | Allows only `stage` of this repository as the source |
| `create-release.yml` | Manual | Validates the version, runs `build-and-test.yml` on the commit to tag, and creates the GitHub release. See [Deployment Guide](../operations/deployment.md) |
| `docker-release.yml` | Manual, with a release tag | Runs `build-and-test.yml` on the tagged commit, then builds the image and pushes `veerendrahari/lipi-web:<version>` (and `:latest` for stable releases) to Docker Hub. Refuses to replace an existing image tag unless *overwrite* is ticked. Needs `DOCKERHUB_USERNAME` and `DOCKERHUB_TOKEN`. See [Deployment Guide](../operations/deployment.md#2-build-and-push-the-image) |
| `create-pr.yml` | Manual | Opens or updates a PR whose body is the PR template with the branch's new `CHANGELOG.md` entries. See [Opening a pull request](#opening-a-pull-request) |
| `dependabot-auto-merge.yml` | Dependabot PR to `stage` | Approves patch and minor updates and turns on auto-merge |
| `codeql.yml` | Push and PR to `main`/`stage`, Mondays 06:00 UTC, manual | Builds the solution and runs CodeQL's `security-and-quality` queries for C#. Results in generated build output (`.artifacts/`, e.g. Razor `*.g.cs`) are dropped before upload, because `paths-ignore` doesn't apply to compiled languages. Results appear under **Security → Code scanning** |
| `dependency-review.yml` | PR to `main`/`stage` | Fails the PR if it adds a dependency with a known high or critical vulnerability, and comments a summary when it fails |
| `actionlint.yml` | Push and PR to `main`/`stage` that change `.github/workflows/`, manual | Checks workflow files with actionlint, including shellcheck on `run:` scripts |

`main` and `stage` are protected by the repository rulesets *Protect main* and *Protect stage*: changes need a pull request with resolved review threads, force pushes and deletion are blocked, and *Build and test (.NET)* must pass (on `main`, *Source must be stage* too). Repository admins can bypass them.

Dependabot (`.github/dependabot.yml`) opens one grouped PR into `stage` every two months, covering NuGet packages, GitHub Actions, and the Docker base images.

## Adding a New Feature

Follow this checklist when adding a new calculation or tool:

### 1. Define the DTO (`Common/LiPi.Dto/{Feature}/`)

```csharp
namespace LiPi.Dto.Finance;

public class MyNewViewModel
{
    public decimal InputValue { get; set; }
    public decimal Result { get; set; }
}
```

### 2. Create the Business Logic (`Common/LiPi.BL/{Feature}/`)

```csharp
namespace LiPi.BL.Finance;

public interface IMyCalculator
{
    MyNewViewModel Calculate(MyNewViewModel input);
}

public class MyCalculator : IMyCalculator
{
    public MyNewViewModel Calculate(MyNewViewModel input)
    {
        // Domain logic here — NO external calls
        input.Result = input.InputValue * 1.1m;
        return input;
    }
}
```

### 3. Register in DI (`Common/LiPi.FuncHelper/ServiceRegistry/`)

Add to `LiPiServiceExtensions.cs`:
```csharp
services.AddScoped<IMyCalculator, MyCalculator>();
```

### 4. Create the Controller (`UI/LiPi.Web/Controllers/`)

```csharp
public class MyFeatureController(IMyCalculator calculator) : Controller
{
    public IActionResult Index() => View(new MyNewViewModel());

    [HttpPost]
    public IActionResult Index(MyNewViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        var result = calculator.Calculate(model);
        return View(result);
    }
}
```

### 5. Add Tests (`Tests/LiPi.BL.Tests/{Feature}/`)

Write tests **first** (TDD Red-Green-Refactor):
```csharp
[Fact]
public void Calculate_ValidInput_ReturnsExpectedResult()
{
    var calculator = new MyCalculator();
    var input = new MyNewViewModel { InputValue = 100m };

    var result = calculator.Calculate(input);

    Assert.Equal(110m, result.Result);
}
```

### 6. Create the View (`UI/LiPi.Web/Views/{Feature}/Index.cshtml`)

## Code Standards

- Log through `ILoggingService` (`LogMethodSuccessAsync`, `LogRestFailureAsync`, ...), not `ILogger` directly. See the [Logging Service Usage Guide](../LoggingServiceV2-Usage.md)
- No business logic in controllers — delegate to BL layer
- All projects inherit from `Directory.Build.props` — do not duplicate TFM/Nullable/etc.
- `TreatWarningsAsErrors` is `false`, so warnings don't fail the build. Fix them anyway; code style is enforced in the build (`EnforceCodeStyleInBuild`)
- When you change behavior, update `CHANGELOG.md` and the matching page in `Docs/`, and bump its **Last Updated** date
