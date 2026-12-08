# Testing Guide

> **Last Updated:** 2026-12-06

## Test Project Structure

| Project | Tests For | Type |
|---------|-----------|------|
| `LiPi.BL.Tests` | Business logic calculators | Unit |
| `LiPi.Sa.Tests` | Service access (HTTP stubbed with `StubHttpMessageHandler`) | Unit |
| `LiPi.FuncHelper.Tests` | Middleware, forwarded headers, force-HTTPS, health checks, secrets file | Unit |
| `LiPi.Global.Tests` | Utility functions | Unit |
| `LiPi.Logging.Tests` | Logging service | Unit |
| `LiPi.Web.Tests` | Controllers, Google sign-in pipeline, health endpoints (`LiPiWebApplicationFactory`) | Unit/Integration |
| `LiPi.TestsHelper` | Shared test utilities | Support library |
| `LiPi.Manual.ConsoleApp` | Manual/exploratory testing | Manual |

## Running Tests

```bash
# Run all tests
dotnet test LiPi.slnx

# Run specific project
dotnet test Tests/LiPi.BL.Tests

# Run with verbosity
dotnet test --verbosity normal

# Run with coverage (Cobertura, as CI does)
dotnet test LiPi.slnx --collect:"XPlat Code Coverage" --settings CodeCoverage.runsettings
```

## TDD Workflow

Follow **Red-Green-Refactor**:

1. **Red** — Write a failing test that describes expected behavior
2. **Green** — Write minimal code to make the test pass
3. **Refactor** — Clean up while keeping tests green

## Naming Convention

```
MethodName_StateUnderTest_ExpectedBehavior
```

Example:
```csharp
[Fact]
public void Calculate_ZeroInitialAmount_ReturnsZeroGrowth()
```

## Frameworks

xUnit, Moq, Shouldly, `Microsoft.AspNetCore.Mvc.Testing` and coverlet. Versions are in `Directory.Packages.props`.

## Coverage Gate

`build-and-test.yml` fails when any project except `LiPi.Dto` and `LiPi.Manual.ConsoleApp` is below 80% line coverage. Results appear as the *Unit test results* check and a coverage comment on the PR.

## Test Isolation

- BL tests should not depend on external services
- Sa tests may use mocks or integration test fixtures
- Use `LiPi.TestsHelper` for shared test builders and fixtures
- Web integration tests point `LIPI_SECRETS_PATH` at a missing file and `DP_KEYS_PATH` at a temporary folder, so they never read real secrets or write to `/app/keys`
