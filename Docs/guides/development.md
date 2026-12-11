# Development Guide

> **Last Updated:** 2026-12-11

## Branching Strategy

```
feature/* → stage → main
```

- Create feature branches from `stage`
- PRs target `stage`, hotfixes included
- `stage` is merged to `main` for releases. The *Source must be stage* check (`enforce-branch-rule.yml`) fails any PR into `main` from another branch or from a fork

## Continuous Integration

GitHub Actions workflows live in `.github/workflows/`:

| Workflow | Runs on | What it does |
|----------|---------|--------------|
| `build-and-test.yml` | Push and PR to `main`/`stage`, manual, called by `create-release.yml` | Restores, builds, and tests with the SDK from `global.json`. Fails if any project except `LiPi.Dto` and `LiPi.Manual.ConsoleApp` is below 80% line coverage. Publishes a *Unit test results* check, uploads `.trx` and coverage files as the `test-results` artifact, and keeps one coverage comment on the PR up to date |
| `enforce-branch-rule.yml` | PR to `main` | Allows only `stage` of this repository as the source |
| `create-release.yml` | Manual | Validates the version, runs `build-and-test.yml` on the commit to tag, and creates the GitHub release. See [Deployment Guide](../operations/deployment.md) |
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
