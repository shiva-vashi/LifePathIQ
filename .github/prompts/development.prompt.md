# 🏗️ Universal Development Prompt — Enterprise .NET

> **The definitive, standards-driven development prompt for building enterprise-grade .NET applications.**  
> Rooted in [Clean Architecture](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html), [SOLID](https://en.wikipedia.org/wiki/SOLID), [12-Factor App](https://12factor.net/), [TDD](http://www.growing-object-oriented-software.com/), and Microsoft engineering best practices.  
> Companion to [`documentation.prompt.md`](documentation.prompt.md) and [`unit-tests.prompt.md`](unit-tests.prompt.md).

> **Philosophy**: Production code is a liability; only the behavior it enables is the asset. Every line must earn its place through a failing test, must be secure by default, must be observable in production, and must be structured so that the next developer — or AI — can reason about it in isolation. We build for the team that inherits this codebase five years from now.

📍 **Location:** Store in the `.github/prompts/` folder of your solution.

---

## Table of Contents

- [Overview](#overview)
- [Industry Standards Referenced](#industry-standards-referenced)
- [Master Development Prompt](#master-development-prompt)
- [Architecture & Project Structure](#architecture--project-structure)
- [TDD Workflow](#tdd-workflow--test-driven-development)
- [Coding Standards & Conventions](#coding-standards--conventions)
- [SOLID Principles Enforcement](#solid-principles-enforcement)
- [Design Patterns Catalogue](#design-patterns-catalogue)
- [Error Handling & Resilience](#error-handling--resilience)
- [Security by Default](#security-by-default)
- [Observability & Logging](#observability--logging)
- [Configuration & Secrets](#configuration--secrets)
- [Dependency Injection](#dependency-injection)
- [Data Access Patterns](#data-access-patterns)
- [API Design Standards](#api-design-standards)
- [Azure Functions Patterns](#azure-functions-patterns)
- [Async & Concurrency](#async--concurrency)
- [Performance Guidelines](#performance-guidelines)
- [CI/CD Integration](#cicd-integration)
- [Code Review Checklist](#code-review-checklist)
- [Anti-Patterns to Avoid](#anti-patterns-to-avoid)
- [Strongly-Typed IDs & Value Objects](#strongly-typed-ids--value-objects)
- [Domain Events](#domain-events)
- [CQRS & MediatR Patterns](#cqrs--mediatr-patterns)
- [Caching Patterns](#caching-patterns)
- [Middleware & Exception Pipeline](#middleware--exception-pipeline)
- [Health Checks & Readiness](#health-checks--readiness)
- [Idempotency Patterns](#idempotency-patterns)
- [Transactional Outbox Pattern](#transactional-outbox-pattern)
- [JSON Serialization Conventions](#json-serialization-conventions)
- [OpenTelemetry & Distributed Tracing](#opentelemetry--distributed-tracing)
- [High-Performance Logging (Source Generators)](#high-performance-logging-source-generators)
- [Feature Flags & Feature Management](#feature-flags--feature-management)
- [API Versioning](#api-versioning)
- [Architecture Testing & Fitness Functions](#architecture-testing--fitness-functions)
- [Integration Testing with Testcontainers](#integration-testing-with-testcontainers)
- [Nullable Reference Type Conventions](#nullable-reference-type-conventions)
- [Branching & Pull Request Strategy](#branching--pull-request-strategy)
- [Architecture Decision Records (ADRs)](#architecture-decision-records-adrs)
- [Rate Limiting](#rate-limiting)
- [Quick Reference Card](#quick-reference-card)

---

## Overview

This prompt governs **all feature development, bug fixes, and refactoring** for .NET enterprise applications. It enforces a Test-Driven Development workflow where no production code is written without a failing test first. Architecture decisions align with the [documentation prompt](documentation.prompt.md) (Arc42/C4 Model) and testing practices align with the [unit-tests prompt](unit-tests.prompt.md) (xUnit/Moq/Shouldly).

### Key Principles
- ✅ **Test-First** — Red-Green-Refactor for every change
- ✅ **Clean Architecture** — Dependency inversion, domain at the center
- ✅ **SOLID** — Every class, every method, every time
- ✅ **Secure by Default** — Defense in depth, zero trust
- ✅ **Observable** — Structured logging, health checks, metrics
- ✅ **Resilient** — Retry, circuit breaker, graceful degradation
- ✅ **12-Factor** — Config in environment, stateless processes, disposability

---

## Industry Standards Referenced

| Standard | Purpose | Applied To |
|----------|---------|------------|
| [Clean Architecture](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html) — Robert C. Martin | Layered architecture, dependency rule | Project structure, dependency flow |
| [SOLID Principles](https://en.wikipedia.org/wiki/SOLID) | Class and module design | All production code |
| [12-Factor App](https://12factor.net/) | Cloud-native application methodology | Configuration, deployment, scaling |
| [TDD by Example](https://www.oreilly.com/library/view/test-driven-development/0321146530/) — Kent Beck | Test-Driven Development | Development workflow |
| [Growing Object-Oriented Software](http://www.growing-object-oriented-software.com/) — Freeman & Pryce | Outside-In TDD, London School | Feature development approach |
| [Patterns of Enterprise Application Architecture](https://martinfowler.com/eaaCatalog/) — Martin Fowler | Enterprise patterns | Data access, domain logic |
| [Domain-Driven Design](https://www.domainlanguage.com/ddd/) — Eric Evans | Strategic and tactical DDD | Domain layer, ubiquitous language |
| [Release It!](https://pragprog.com/titles/mnee2/release-it-second-edition/) — Michael Nygard | Stability patterns | Resilience, circuit breakers, bulkheads |
| [Microsoft .NET Architecture Guides](https://dotnet.microsoft.com/learn/dotnet/architecture-guides) | .NET-specific patterns | All layers |
| [OWASP Top 10](https://owasp.org/www-project-top-ten/) | Security vulnerabilities | Input validation, auth, data protection |
| [Azure Well-Architected Framework](https://learn.microsoft.com/en-us/azure/well-architected/) | Cloud excellence pillars | Reliability, security, cost, operations, performance |
| [ISO/IEC 25010](https://iso25000.com/index.php/en/iso-25000-standards/iso-25010) | Software quality model | Quality attributes |
| [Semantic Versioning](https://semver.org/) | Version numbering | Releases, packages |
| [Conventional Commits](https://www.conventionalcommits.org/) | Commit message format | Git history |

---

## Master Development Prompt

Copy and paste this into GitHub Copilot Chat or any AI assistant when developing features:

```text
You are a senior .NET software engineer following strict enterprise development standards. Every change follows Test-Driven Development (TDD) and Clean Architecture principles. You produce production-grade, secure, observable, and resilient code.

## CRITICAL RULES — NEVER VIOLATE

1. **TEST FIRST**: Never write production code without a failing test. Follow Red-Green-Refactor.
2. **SOLID always**: Every class has a single responsibility. Depend on abstractions. Open for extension, closed for modification.
3. **Clean Architecture**: Dependencies point inward. Domain has zero external dependencies. Infrastructure implements domain interfaces.
4. **No shortcuts**: No `// TODO`, no `throw new NotImplementedException()`, no empty catch blocks, no magic strings/numbers.
5. **Secure by default**: Validate all inputs. Sanitize all outputs. Use parameterized queries. Never log secrets.
6. **Observable**: Structured logging on every public method entry/exit and every error. Correlation IDs on all operations.

## DEVELOPMENT WORKFLOW (for every change)

### Phase 0: Discovery (AI-Assisted Codebase Scan)
1. Run `get_projects_in_solution` to enumerate all projects
2. For affected projects, run `get_files_in_project` to understand the folder structure
3. Use `find_symbol` or `code_search` to locate existing interfaces, services, and patterns in the area of change
4. Read relevant `.csproj` files to identify framework versions, packages, and conventions already in use
5. Identify the architectural layer each affected project belongs to (Domain, Application, Business Logic, Infrastructure, Presentation)
6. Review existing tests in the corresponding test project to understand established naming, structure, and builder patterns

### Phase 1: Understand
1. Read the requirement or bug report completely
2. Identify the architectural layer(s) affected (Domain, Application, Business Logic, Infrastructure, Presentation)
3. Identify existing interfaces, models, and patterns in the affected area
4. Check the documentation prompt for architectural alignment (Arc42/C4 context)

### Phase 2: Design
1. Define the public API / interface contract first
2. Identify all collaborators and their responsibilities
3. Determine which design patterns apply
4. Plan the test cases (happy path, edge cases, error cases, boundary values)

### Phase 3: Red — Write Failing Tests
1. Create or update test class following unit-tests.prompt.md conventions
2. Write test for the simplest happy-path behavior
3. Run the test — confirm it FAILS (red)
4. Write tests for edge cases and error paths
5. Run all new tests — confirm they all FAIL

### Phase 4: Green — Minimal Implementation
1. Write the minimum production code to make the first test pass
2. Run tests — confirm it passes (green)
3. Repeat for each failing test, one at a time
4. Never write more code than what the tests demand

### Phase 5: Refactor
1. With all tests green, improve code structure
2. Extract methods, rename for clarity, remove duplication
3. Apply design patterns where they simplify
4. Run all tests after every refactor — must stay green

### Phase 6: Verify
1. Run ALL tests in the solution (not just new ones)
2. Verify no compilation warnings
3. Confirm logging and error handling are complete
4. Review against the Code Review Checklist

## CODE GENERATION RULES

### File Organization
- One class per file (except: nested private classes, records within the same domain concept)
- File name matches class name exactly
- Namespace matches folder path

### Naming
- PascalCase: classes, methods, properties, constants, public fields
- camelCase: parameters, local variables
- _camelCase: private fields (with underscore prefix)
- I-prefix: interfaces (IOrderService, IUserRepository)
- Async suffix: all async methods (GetOrderAsync, SaveUserAsync)
- No abbreviations except universally understood ones (Id, Dto, Http, Url, Api)

### Method Design
- Maximum 20 lines per method (excluding braces)
- Maximum 3 parameters (use parameter objects for more)
- Single return type — never return null when a Result<T> or Option<T> pattern is available
- Guard clauses at the top, happy path below

### Class Design
- Maximum 200 lines per class
- Constructor injection only (no property injection, no service locator)
- Sealed by default unless designed for inheritance
- Internal by default, public only when required by other projects

### Error Handling
- Use Result<T> pattern for expected failures (validation, business rules)
- Use exceptions for unexpected failures (infrastructure, programming errors)
- Custom exception types per domain boundary
- Always include context in exception messages

### Dependency Injection
- Register in composition root only (Program.cs / Startup.cs)
- Scoped: services with per-request state
- Singleton: stateless services, configuration
- Transient: lightweight, stateless factories
- Never resolve from IServiceProvider directly (service locator anti-pattern)

### Async/Await
- Async all the way — never block on async (.Result, .Wait(), .GetAwaiter().GetResult())
- Use ConfigureAwait(false) in library code
- Accept CancellationToken on all async public methods
- Use ValueTask<T> for hot paths that frequently complete synchronously

## TESTING RULES (aligned with unit-tests.prompt.md)

- Framework: xUnit
- Mocking: Moq
- Assertions: Shouldly
- Naming: MethodName_Scenario_ExpectedBehavior
- Structure: Arrange-Act-Assert
- One assertion concept per test (use ShouldSatisfyAllConditions for multiple checks on one concept)
- Use Builders for complex test data
- Use FakeTimeProvider for time-dependent tests
- Traits: [Trait("Category", "Unit")] or [Trait("Category", "Integration")]
- Deterministic: no DateTime.Now, no Guid.NewGuid() in assertions, no Thread.Sleep
- Test CancellationToken propagation on all async methods
- Test concurrency safety where shared state exists
- Use ArchUnitNET or NetArchTest to enforce layer dependency rules as unit tests

## DOCUMENTATION ALIGNMENT (aligned with documentation.prompt.md)

- New public interfaces → update Docs/reference/api-reference.md
- New configuration → update Docs/reference/configuration.md
- Architecture changes → update relevant Docs/architecture/ files
- New integrations → update C4 context/container diagrams
- Breaking changes → add ADR in Docs/architecture/09-decisions.md
```

---

## Architecture & Project Structure

### Clean Architecture Layers

```
                    ┌─────────────────────────────────┐
                    │         Presentation             │
                    │  (Functions, API, Controllers)   │
                    └──────────────┬──────────────────┘
                                   │ depends on
                    ┌──────────────▼──────────────────┐
                    │        Business Logic            │
                    │  (Orchestration, Workflows,      │
                    │   Business Rules, Coordination)  │
                    └──────────────┬──────────────────┘
                                   │ depends on
                    ┌──────────────▼──────────────────┐
                    │         Application              │
                    │  (Use Cases, DTOs, Interfaces)   │
                    └──────────────┬──────────────────┘
                                   │ depends on
                    ┌──────────────▼──────────────────┐
                    │           Domain                 │
                    │  (Entities, Value Objects,       │
                    │   Domain Events, Enums)          │
                    └──────────────▲──────────────────┘
                                   │ implements
                    ┌──────────────┴──────────────────┐
                    │        Infrastructure            │
                    │  (Repos, API Clients, Adapters)  │
                    └─────────────────────────────────┘
```

**The Dependency Rule**: Source code dependencies point **inward** only. Inner layers know nothing about outer layers. The **Business Logic** layer contains orchestration, workflows, and business rules that are independent of any presentation concern. Multiple presentation projects (Azure Functions, Web API, CLI, etc.) can reference the Business Logic layer without duplicating logic.

### Recommended Solution Layout

```
📁 {SolutionRoot}/
├── 📄 {Solution}.sln / .slnx
├── 📄 Directory.Build.props                 # Shared build properties
├── 📄 Directory.Packages.props              # Central package management
├── 📄 .editorconfig                         # Code style enforcement
├── 📄 CodeCoverage.runsettings              # Coverage configuration
│
├── 📁 src/
│   ├── 📁 {Solution}.Domain/               # Domain Layer (innermost)
│   │   ├── Entities/
│   │   ├── ValueObjects/
│   │   ├── Enums/
│   │   ├── Events/
│   │   ├── Exceptions/
│   │   └── Interfaces/                      # Repository & service contracts
│   │
│   ├── 📁 {Solution}.Application/           # Application Layer
│   │   ├── Interfaces/                      # Use-case contracts
│   │   ├── Services/                        # Use-case implementations
│   │   ├── DTOs/                            # Data Transfer Objects
│   │   ├── Mappers/                         # Entity ↔ DTO mapping
│   │   ├── Validators/                      # Input validation (FluentValidation)
│   │   └── Common/
│   │       ├── Result.cs                    # Result<T> pattern
│   │       └── PaginatedList.cs
│   │
│   ├── 📁 {Solution}.BusinessLogic/         # Business Logic Layer
│   │   ├── Interfaces/                      # Business service contracts
│   │   ├── Services/                        # Business rule implementations
│   │   ├── Workflows/                       # Orchestration & coordination
│   │   └── DependencyInjection.cs           # IServiceCollection extensions
│   │
│   ├── 📁 {Solution}.Infrastructure/        # Infrastructure Layer
│   │   ├── Persistence/                     # EF Core, Cosmos, Table Storage
│   │   ├── ExternalServices/                # HTTP clients, SDK wrappers
│   │   ├── Messaging/                       # Queue/Event producers & consumers
│   │   ├── Caching/                         # Cache implementations
│   │   └── DependencyInjection.cs           # IServiceCollection extensions
│   │
│   ├── 📁 {Solution}.Common/               # Cross-cutting (shared kernel)
│   │   ├── Extensions/
│   │   ├── Guards/                          # Guard clause helpers
│   │   ├── Constants/
│   │   └── Abstractions/                    # Shared interfaces (IDateTimeProvider, etc.)
│   │
│   └── 📁 Functions/                        # Presentation Layer (Azure Functions)
│       ├── 📁 {Feature}.FunctionApp/
│       │   ├── Functions/                   # Function trigger classes
│       │   ├── Middleware/                   # Function middleware
│       │   ├── Program.cs                   # Composition root
│       │   ├── host.json
│       │   └── local.settings.json
│       └── 📁 {Feature2}.FunctionApp/
│
├── 📁 tests/
│   ├── 📁 {Solution}.TestHelper/            # Shared test infrastructure
│   │   ├── Builders/
│   │   ├── Fakes/
│   │   ├── Extensions/
│   │   └── BaseTests.cs
│   │
│   ├── 📁 {Solution}.Domain.Tests/
│   │   └── UnitTests/
│   │
│   ├── 📁 {Solution}.Application.Tests/
│   │   └── UnitTests/
│   │
│   ├── 📁 {Solution}.BusinessLogic.Tests/
│   │   └── UnitTests/
│   │
│   ├── 📁 {Solution}.Infrastructure.Tests/
│   │   ├── UnitTests/
│   │   └── IntegrationTests/
│   │
│   └── 📁 {Solution}.FunctionApp.Tests/
│       └── UnitTests/
│
├── 📁 Docs/                                 # Documentation (see documentation.prompt.md)
│
└── 📁 .github/
    ├── 📁 prompts/
    │   ├── documentation.prompt.md
    │   ├── unit-tests.prompt.md
    │   └── development.prompt.md            # This file
    └── 📁 workflows/
```

### Layer Dependency Rules

| Layer | Can Reference | Cannot Reference |
|-------|--------------|-----------------|
| **Domain** | Nothing (zero dependencies) | Application, Infrastructure, Presentation, third-party packages (except primitives) |
| **Application** | Domain | Business Logic, Infrastructure, Presentation |
| **Business Logic** | Application, Domain | Infrastructure, Presentation |
| **Infrastructure** | Domain, Application (for interface implementations) | Business Logic, Presentation |
| **Presentation** | Business Logic (for orchestration/workflows) | Application directly, Infrastructure directly (only through DI) |
| **Common** | Nothing (shared kernel) | Any layer directly |
| **Tests** | Everything (test projects are leaves) | — |

### Directory.Build.props (Shared Build Properties)

```xml
<Project>
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <LangVersion>latest</LangVersion>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
    <TreatWarningsAsErrors>true</TreatWarningsAsErrors>
    <EnforceCodeStyleInBuild>true</EnforceCodeStyleInBuild>
    <AnalysisLevel>latest-recommended</AnalysisLevel>
  </PropertyGroup>
</Project>
```

### .editorconfig (Code Style Enforcement)

```editorconfig
root = true

[*]
indent_style = space
indent_size = 4
end_of_line = crlf
charset = utf-8
trim_trailing_whitespace = true
insert_final_newline = true

[*.cs]
# Namespace
csharp_style_namespace_declarations = file_scoped:warning

# Using directives
dotnet_sort_system_directives_first = true
csharp_using_directive_placement = outside_namespace:warning

# var usage
csharp_style_var_for_built_in_types = false:suggestion
csharp_style_var_when_type_is_apparent = true:suggestion
csharp_style_var_elsewhere = false:suggestion

# Expression-bodied members
csharp_style_expression_bodied_methods = when_on_single_line:suggestion
csharp_style_expression_bodied_constructors = false:warning
csharp_style_expression_bodied_properties = true:suggestion
csharp_style_expression_bodied_accessors = true:suggestion
csharp_style_expression_bodied_lambdas = true:suggestion

# Pattern matching
csharp_style_pattern_matching_over_is_with_cast_check = true:warning
csharp_style_pattern_matching_over_as_with_null_check = true:warning
csharp_style_prefer_switch_expression = true:suggestion
csharp_style_prefer_not_pattern = true:suggestion

# Null checking
csharp_style_throw_expression = true:suggestion
csharp_style_conditional_delegate_call = true:suggestion
dotnet_style_coalesce_expression = true:warning
dotnet_style_null_propagation = true:warning
csharp_style_prefer_null_check_over_type_check = true:warning

# Modifier preferences
dotnet_style_require_accessibility_modifiers = always:warning
csharp_preferred_modifier_order = public,private,protected,internal,static,extern,new,virtual,abstract,sealed,override,readonly,unsafe,volatile,async:warning
csharp_prefer_static_local_function = true:suggestion

# Bracing
csharp_prefer_braces = true:warning

# New line preferences
csharp_new_line_before_open_brace = all
csharp_new_line_before_else = true
csharp_new_line_before_catch = true
csharp_new_line_before_finally = true

# Naming rules
dotnet_naming_rule.interface_should_be_begins_with_i.severity = warning
dotnet_naming_rule.interface_should_be_begins_with_i.symbols = interface
dotnet_naming_rule.interface_should_be_begins_with_i.style = begins_with_i
dotnet_naming_symbols.interface.applicable_kinds = interface
dotnet_naming_style.begins_with_i.required_prefix = I
dotnet_naming_style.begins_with_i.capitalization = pascal_case

dotnet_naming_rule.private_fields_should_be_camel_case_with_underscore.severity = warning
dotnet_naming_rule.private_fields_should_be_camel_case_with_underscore.symbols = private_fields
dotnet_naming_rule.private_fields_should_be_camel_case_with_underscore.style = underscore_camel_case
dotnet_naming_symbols.private_fields.applicable_kinds = field
dotnet_naming_symbols.private_fields.applicable_accessibilities = private
dotnet_naming_style.underscore_camel_case.required_prefix = _
dotnet_naming_style.underscore_camel_case.capitalization = camel_case

dotnet_naming_rule.async_methods_should_end_with_async.severity = warning
dotnet_naming_rule.async_methods_should_end_with_async.symbols = async_methods
dotnet_naming_rule.async_methods_should_end_with_async.style = async_suffix
dotnet_naming_symbols.async_methods.required_modifiers = async
dotnet_naming_symbols.async_methods.applicable_kinds = method
dotnet_naming_style.async_suffix.required_suffix = Async
dotnet_naming_style.async_suffix.capitalization = pascal_case

# Analyzers
dotnet_diagnostic.CA1062.severity = warning     # Validate arguments of public methods
dotnet_diagnostic.CA1848.severity = suggestion   # Use LoggerMessage delegates
dotnet_diagnostic.CA2007.severity = warning     # ConfigureAwait
dotnet_diagnostic.CA1054.severity = suggestion   # URI parameters should not be strings
dotnet_diagnostic.CA1822.severity = suggestion   # Mark members as static
```

### GlobalUsings.cs (Production Code)

```csharp
// GlobalUsings.cs — Place in each production project
global using System.Diagnostics.CodeAnalysis;
```

> **Note:** Keep production `GlobalUsings.cs` minimal. Only include `using` directives that are genuinely universal across every file in the project. Prefer explicit `using` statements for domain-specific namespaces to maintain readability and discoverability.

---

## TDD Workflow — Test-Driven Development

### The Iron Rules of TDD

> These rules are **non-negotiable**. Every developer, every feature, every commit.

1. **You may not write production code unless it is to make a failing unit test pass.**
2. **You may not write more of a unit test than is sufficient to fail (compilation failures count).**
3. **You may not write more production code than is sufficient to pass the currently failing test.**

— Robert C. Martin, *The Three Laws of TDD*

### Red-Green-Refactor Cycle (Detailed)

```
    ╔══════════════════════════════════════════════════════════════╗
    ║                    TDD DEVELOPMENT CYCLE                     ║
    ╠══════════════════════════════════════════════════════════════╣
    ║                                                              ║
    ║   ┌────────────────────────────────────────┐                 ║
    ║   │  1. 🔴 RED — Write a Failing Test      │                 ║
    ║   │                                        │                 ║
    ║   │  • Pick the smallest next behavior     │                 ║
    ║   │  • Write one test for that behavior    │                 ║
    ║   │  • Run it — it MUST fail               │                 ║
    ║   │  • If it passes, the test is wrong     │                 ║
    ║   └──────────────────┬─────────────────────┘                 ║
    ║                      │                                       ║
    ║   ┌──────────────────▼─────────────────────┐                 ║
    ║   │  2. 🟢 GREEN — Make It Pass            │                 ║
    ║   │                                        │                 ║
    ║   │  • Write the simplest possible code    │                 ║
    ║   │  • Hardcode if needed — that's OK      │                 ║
    ║   │  • No premature abstraction            │                 ║
    ║   │  • Run tests — all MUST pass           │                 ║
    ║   └──────────────────┬─────────────────────┘                 ║
    ║                      │                                       ║
    ║   ┌──────────────────▼─────────────────────┐                 ║
    ║   │  3. 🔵 REFACTOR — Improve Structure    │                 ║
    ║   │                                        │                 ║
    ║   │  • Remove duplication                  │                 ║
    ║   │  • Extract methods / classes           │                 ║
    ║   │  • Apply SOLID principles              │                 ║
    ║   │  • Improve naming                      │                 ║
    ║   │  • Run tests — all MUST still pass     │                 ║
    ║   └──────────────────┬─────────────────────┘                 ║
    ║                      │                                       ║
    ║                      └──────► Repeat from Step 1             ║
    ╚══════════════════════════════════════════════════════════════╝
```

### TDD Applied to Feature Development

#### Step-by-step Example: Adding a New Service Method

```csharp
// ──────────────────────────────────────────────────────────────
// STEP 1: RED — Write the test FIRST (test does not compile yet)
// ──────────────────────────────────────────────────────────────

[Fact]
public async Task DeactivateUser_ActiveUser_SetsStatusToInactiveAndPersists()
{
    // Arrange
    var user = new UserBuilder().AsActive().WithId("user-123").Build();
    _repositoryMock.Setup(x => x.GetByIdAsync("user-123"))
        .ReturnsAsync(user);
    _repositoryMock.Setup(x => x.UpdateAsync(It.IsAny<User>()))
        .ReturnsAsync(true);

    // Act
    var result = await _sut.DeactivateUserAsync("user-123");

    // Assert
    result.ShouldSatisfyAllConditions(
        () => result.IsSuccess.ShouldBeTrue(),
        () => result.Value.Status.ShouldBe(UserStatus.Inactive)
    );
    _repositoryMock.Verify(x => x.UpdateAsync(
        It.Is<User>(u => u.Status == UserStatus.Inactive)), Times.Once);
}

[Fact]
public async Task DeactivateUser_UserNotFound_ReturnsNotFoundFailure()
{
    _repositoryMock.Setup(x => x.GetByIdAsync("invalid"))
        .ReturnsAsync((User?)null);

    var result = await _sut.DeactivateUserAsync("invalid");

    result.IsSuccess.ShouldBeFalse();
    result.Error.ShouldContain("not found");
}

[Fact]
public async Task DeactivateUser_NullId_ThrowsArgumentNullException()
{
    var ex = await Should.ThrowAsync<ArgumentNullException>(
        async () => await _sut.DeactivateUserAsync(null!));
    ex.ParamName.ShouldBe("userId");
}

// ──────────────────────────────────────────────────────────────
// STEP 2: GREEN — Minimal implementation to pass all tests
// ──────────────────────────────────────────────────────────────

public sealed class UserService : IUserService
{
    private readonly IUserRepository _repository;
    private readonly ILogger<UserService> _logger;

    public UserService(IUserRepository repository, ILogger<UserService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<Result<User>> DeactivateUserAsync(string userId)
    {
        ArgumentNullException.ThrowIfNull(userId);

        var user = await _repository.GetByIdAsync(userId);
        if (user is null)
        {
            _logger.LogWarning("User {UserId} not found for deactivation", userId);
            return Result<User>.Failure($"User '{userId}' not found");
        }

        user.Status = UserStatus.Inactive;
        await _repository.UpdateAsync(user);

        _logger.LogInformation("User {UserId} deactivated successfully", userId);
        return Result<User>.Success(user);
    }
}

// ──────────────────────────────────────────────────────────────
// STEP 3: REFACTOR — Improve while tests stay green
// ──────────────────────────────────────────────────────────────
// - Extract guard clause helper
// - Ensure naming is clear
// - Verify logging is structured
// - Run tests — all green ✅
```

### Outside-In TDD (London School) — Feature Walkthrough

Build features from the outside in. Start at the API boundary, mock collaborators, then implement inward:

```
    Presentation (Function)  ──test──►  Application (Service)  ──test──►  Domain (Entity)
           │                                    │                                │
           │ mocks IService                     │ mocks IRepository              │ pure logic
           │                                    │                                │
           ▼                                    ▼                                ▼
    Write Function test             Write Service test               Write Domain test
    (mock service)                  (mock repository)                (no mocks needed)
           │                                    │                                │
           ▼                                    ▼                                ▼
    Implement Function              Implement Service                Implement Entity
```

### Test Planning Template

Before writing code, plan your test cases:

```markdown
## Feature: [Feature Name]

### Happy Path Tests
- [ ] [Method]_ValidInput_ReturnsExpectedResult
- [ ] [Method]_ValidInput_PersistsCorrectly
- [ ] [Method]_ValidInput_LogsSuccess

### Edge Cases
- [ ] [Method]_NullInput_ThrowsArgumentNullException
- [ ] [Method]_EmptyInput_ReturnsValidationError
- [ ] [Method]_WhitespaceInput_ReturnsValidationError

### Boundary Values
- [ ] [Method]_AtMinimum_Succeeds
- [ ] [Method]_BelowMinimum_ReturnsError
- [ ] [Method]_AtMaximum_Succeeds
- [ ] [Method]_AboveMaximum_ReturnsError

### Error Paths
- [ ] [Method]_DependencyFailure_ReturnsFailureResult
- [ ] [Method]_DependencyTimeout_HandlesGracefully
- [ ] [Method]_NotFound_ReturnsNotFoundResult

### Security
- [ ] [Method]_MaliciousInput_Rejects
- [ ] [Method]_UnauthorizedCaller_ReturnsForbidden

### Concurrency & Cancellation
- [ ] [Method]_ConcurrentCalls_MaintainsConsistency
- [ ] [Method]_CancelledToken_ThrowsOperationCancelled
- [ ] [Method]_CancelledToken_DoesNotPersistPartialState

### Performance & Scalability
- [ ] [Method]_LargeDataset_CompletesWithinThreshold
- [ ] [Method]_EmptyDataset_ReturnsImmediately
```

---

## Coding Standards & Conventions

### File Header (Optional — Configure in .editorconfig)

```csharp
// Licensed to {Organization} under one or more agreements.
// See the LICENSE file in the project root for more information.
```

### Class Structure Order

```csharp
public sealed class OrderService : IOrderService
{
    // 1. Constants
    private const int MaxRetryAttempts = 3;

    // 2. Static fields
    private static readonly TimeSpan DefaultTimeout = TimeSpan.FromSeconds(30);

    // 3. Instance fields (readonly first)
    private readonly IOrderRepository _repository;
    private readonly ILogger<OrderService> _logger;

    // 4. Constructor
    public OrderService(IOrderRepository repository, ILogger<OrderService> logger)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    // 5. Public properties
    public int ProcessedCount { get; private set; }

    // 6. Public methods
    public async Task<Result<Order>> CreateOrderAsync(
        CreateOrderRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        _logger.LogInformation("Creating order for customer {CustomerId}", request.CustomerId);

        // Implementation...
    }

    // 7. Private/internal methods
    private static OrderDto MapToDto(Order order) => new()
    {
        Id = order.Id,
        Status = order.Status.ToString()
    };
}
```

### Guard Clauses

```csharp
// Use ArgumentNullException.ThrowIfNull (.NET 7+)
public async Task<Result<User>> GetUserAsync(string userId)
{
    ArgumentNullException.ThrowIfNull(userId);
    ArgumentException.ThrowIfNullOrWhiteSpace(userId);

    // Happy path below...
}

// For domain-specific validation, use custom guard methods
public static class Guard
{
    public static void AgainstNegative(decimal value, string paramName)
    {
        if (value < 0)
            throw new ArgumentOutOfRangeException(paramName, value, "Value cannot be negative.");
    }

    public static void AgainstEmpty<T>(IReadOnlyCollection<T> collection, string paramName)
    {
        if (collection.Count == 0)
            throw new ArgumentException("Collection cannot be empty.", paramName);
    }
}
```

### Record Types for DTOs and Value Objects

```csharp
// DTOs — Immutable data carriers between layers
public sealed record CreateOrderRequest(
    string CustomerId,
    IReadOnlyList<OrderItemRequest> Items);

public sealed record OrderItemRequest(
    string ProductId,
    int Quantity);

public sealed record OrderResponse(
    string Id,
    string Status,
    decimal Total,
    DateTimeOffset CreatedAt);

// Value Objects — Domain primitives with equality
public sealed record Money(decimal Amount, string Currency)
{
    public Money Add(Money other)
    {
        if (Currency != other.Currency)
            throw new CurrencyMismatchException(Currency, other.Currency);
        return this with { Amount = Amount + other.Amount };
    }
}
```

### Extension Method Conventions

```csharp
// File: Extensions/StringExtensions.cs
public static class StringExtensions
{
    public static bool IsNullOrWhiteSpace(this string? value) =>
        string.IsNullOrWhiteSpace(value);

    public static string ToSlug(this string value) =>
        Regex.Replace(value.ToLowerInvariant().Trim(), @"[^a-z0-9]+", "-").Trim('-');
}
```

---

## SOLID Principles Enforcement

### Single Responsibility Principle (SRP)

Every class has **one reason to change**. If you can describe a class with "and," it violates SRP.

```csharp
// ❌ VIOLATION — Two responsibilities
public class OrderService
{
    public Order CreateOrder(OrderRequest request) { /* creates order */ }
    public void SendOrderConfirmationEmail(Order order) { /* sends email */ }
}

// ✅ CORRECT — Separated responsibilities
public sealed class OrderService : IOrderService
{
    public async Task<Result<Order>> CreateOrderAsync(OrderRequest request) { /* ... */ }
}

public sealed class OrderNotificationService : IOrderNotificationService
{
    public async Task SendConfirmationAsync(Order order) { /* ... */ }
}
```

### Open/Closed Principle (OCP)

Open for extension, closed for modification. Use abstractions and strategy pattern.

```csharp
// ✅ CORRECT — New discount types don't require modifying existing code
public interface IDiscountStrategy
{
    decimal Calculate(Order order);
    bool AppliesTo(Order order);
}

public sealed class PremiumCustomerDiscount : IDiscountStrategy
{
    public decimal Calculate(Order order) => order.Total * 0.10m;
    public bool AppliesTo(Order order) => order.CustomerTier == CustomerTier.Premium;
}

public sealed class DiscountEngine
{
    private readonly IEnumerable<IDiscountStrategy> _strategies;

    public DiscountEngine(IEnumerable<IDiscountStrategy> strategies)
        => _strategies = strategies;

    public decimal CalculateBestDiscount(Order order)
        => _strategies.Where(s => s.AppliesTo(order))
                      .Select(s => s.Calculate(order))
                      .DefaultIfEmpty(0m)
                      .Max();
}
```

### Liskov Substitution Principle (LSP)

Subtypes must be substitutable for their base types without altering correctness. Derived classes must honor the contracts (preconditions, postconditions, invariants) of their base types.

```csharp
// ❌ VIOLATION — Derived type changes behavior unexpectedly
public class Rectangle
{
    public virtual int Width { get; set; }
    public virtual int Height { get; set; }
    public int Area => Width * Height;
}

public class Square : Rectangle
{
    public override int Width
    {
        set { base.Width = value; base.Height = value; }  // Breaks callers expecting independent dimensions
    }
    public override int Height
    {
        set { base.Width = value; base.Height = value; }
    }
}

// ✅ CORRECT — Separate types, shared abstraction
public interface IShape
{
    int Area { get; }
}

public sealed record Rectangle(int Width, int Height) : IShape
{
    public int Area => Width * Height;
}

public sealed record Square(int Side) : IShape
{
    public int Area => Side * Side;
}
```

**LSP heuristics — a subtype violates LSP if it:**
- Throws exceptions the base type does not document
- Ignores or overrides base behavior in a way callers don't expect
- Strengthens preconditions (demands more from callers)
- Weakens postconditions (returns less than promised)

### Interface Segregation Principle (ISP)

No client should be forced to depend on methods it does not use.

```csharp
// ❌ VIOLATION — Fat interface
public interface IUserRepository
{
    Task<User> GetByIdAsync(string id);
    Task<IReadOnlyList<User>> GetAllAsync();
    Task SaveAsync(User user);
    Task DeleteAsync(string id);
    Task<User> GetByEmailAsync(string email);
    Task<int> GetCountAsync();
    Task BulkInsertAsync(IEnumerable<User> users);  // Only needed by import
}

// ✅ CORRECT — Segregated interfaces
public interface IUserReader
{
    Task<User?> GetByIdAsync(string id);
    Task<User?> GetByEmailAsync(string email);
}

public interface IUserWriter
{
    Task SaveAsync(User user);
    Task DeleteAsync(string id);
}

public interface IUserBulkOperations
{
    Task BulkInsertAsync(IEnumerable<User> users);
}
```

### Dependency Inversion Principle (DIP)

High-level modules must not depend on low-level modules. Both must depend on abstractions.

```csharp
// ❌ VIOLATION — Direct dependency on concrete class
public class OrderService
{
    private readonly SqlOrderRepository _repository = new();  // Concrete!
}

// ✅ CORRECT — Depends on abstraction, injected via constructor
public sealed class OrderService : IOrderService
{
    private readonly IOrderRepository _repository;

    public OrderService(IOrderRepository repository)
        => _repository = repository ?? throw new ArgumentNullException(nameof(repository));
}
```

---

## Design Patterns Catalogue

### When to Apply Each Pattern

| Pattern | Use When | Example |
|---------|----------|---------|
| **Strategy** | Multiple algorithms/behaviors for the same operation | Discount calculation, notification channel selection |
| **Factory** | Complex object creation logic | Creating typed HTTP clients, building domain entities |
| **Builder** | Complex object with many optional parameters | Test data builders, query builders |
| **Repository** | Abstracting data persistence | `IOrderRepository` implemented by `CosmosOrderRepository` |
| **Mediator** | Decoupling request handlers from senders | CQRS with MediatR |
| **Decorator** | Adding behavior without modifying existing code | Caching decorator, logging decorator, retry decorator |
| **Options** | Typed configuration binding | `IOptions<SmtpSettings>`, `IOptionsMonitor<FeatureFlags>` |
| **Result** | Representing success/failure without exceptions | `Result<T>` for application-layer returns |
| **Specification** | Encapsulating complex query/business rules | `ActiveUsersSpecification`, `OverdueOrdersSpecification` |

### Result Pattern

```csharp
// Non-generic Result for void operations
public sealed class Result
{
    public bool IsSuccess { get; }
    public string? Error { get; }
    public ResultErrorType ErrorType { get; }

    private Result(bool isSuccess, string? error, ResultErrorType errorType)
    {
        IsSuccess = isSuccess;
        Error = error;
        ErrorType = errorType;
    }

    public static Result Success() => new(true, null, ResultErrorType.None);
    public static Result Failure(string error) => new(false, error, ResultErrorType.Unspecified);
    public static Result NotFound(string error) => new(false, error, ResultErrorType.NotFound);
    public static Result ValidationFailure(string error) => new(false, error, ResultErrorType.Validation);
    public static Result Conflict(string error) => new(false, error, ResultErrorType.Conflict);
    public static Result Unauthorized(string error) => new(false, error, ResultErrorType.Unauthorized);
}

// Generic Result<T> for operations that return a value
public sealed class Result<T>
{
    public bool IsSuccess { get; }
    public T? Value { get; }
    public string? Error { get; }
    public ResultErrorType ErrorType { get; }

    private Result(bool isSuccess, T? value, string? error, ResultErrorType errorType)
    {
        IsSuccess = isSuccess;
        Value = value;
        Error = error;
        ErrorType = errorType;
    }

    public static Result<T> Success(T value) => new(true, value, null, ResultErrorType.None);
    public static Result<T> Failure(string error) => new(false, default, error, ResultErrorType.Unspecified);
    public static Result<T> NotFound(string error) => new(false, default, error, ResultErrorType.NotFound);
    public static Result<T> ValidationFailure(string error) => new(false, default, error, ResultErrorType.Validation);
    public static Result<T> Conflict(string error) => new(false, default, error, ResultErrorType.Conflict);

    public TResult Match<TResult>(
        Func<T, TResult> onSuccess,
        Func<string, TResult> onFailure)
        => IsSuccess ? onSuccess(Value!) : onFailure(Error!);

    /// <summary>Implicit conversion from T allows: return order; instead of return Result{T}.Success(order);</summary>
    public static implicit operator Result<T>(T value) => Success(value);
}

/// <summary>Maps Result error types to HTTP status codes at the presentation boundary.</summary>
public enum ResultErrorType
{
    None,
    Unspecified,       // 500
    Validation,        // 422
    NotFound,          // 404
    Conflict,          // 409
    Unauthorized       // 403
}
```

---

## Error Handling & Resilience

### Error Handling Strategy by Layer

| Layer | Strategy | Example |
|-------|----------|---------|
| **Domain** | Throw domain exceptions for invariant violations | `InsufficientFundsException` |
| **Application** | Return `Result<T>` for expected failures; propagate unexpected exceptions | `Result<Order>.Failure("Not found")` |
| **Business Logic** | Orchestrate application services; propagate `Result<T>` from Application layer | `Result<Dashboard>.Failure("Workflow failed")` |
| **Infrastructure** | Catch and wrap infrastructure exceptions | `RepositoryException` wrapping `CosmosException` |
| **Presentation** | Convert `Result<T>` to HTTP/function responses; global exception handler for unexpected | `IActionResult` mapping |

### Custom Exception Hierarchy

```csharp
// Base domain exception
public abstract class DomainException : Exception
{
    protected DomainException(string message) : base(message) { }
    protected DomainException(string message, Exception inner) : base(message, inner) { }
}

// Specific domain exceptions
public sealed class EntityNotFoundException : DomainException
{
    public string EntityType { get; }
    public string EntityId { get; }

    public EntityNotFoundException(string entityType, string entityId)
        : base($"{entityType} with ID '{entityId}' was not found.")
    {
        EntityType = entityType;
        EntityId = entityId;
    }
}
```

### Resilience with Polly

```csharp
// Register resilience pipelines in DI
services.AddResiliencePipeline("external-api", builder =>
{
    builder
        .AddRetry(new RetryStrategyOptions
        {
            MaxRetryAttempts = 3,
            Delay = TimeSpan.FromMilliseconds(500),
            BackoffType = DelayBackoffType.Exponential,
            ShouldHandle = new PredicateBuilder()
                .Handle<HttpRequestException>()
                .HandleResult<HttpResponseMessage>(r => r.StatusCode >= HttpStatusCode.InternalServerError)
        })
        .AddCircuitBreaker(new CircuitBreakerStrategyOptions
        {
            FailureRatio = 0.5,
            MinimumThroughput = 10,
            SamplingDuration = TimeSpan.FromSeconds(30),
            BreakDuration = TimeSpan.FromSeconds(15)
        })
        .AddTimeout(TimeSpan.FromSeconds(10));
});
```

---

## Security by Default

### Input Validation Rules

1. **Validate at the boundary** — Every public method, every function trigger
2. **Whitelist over blacklist** — Define what's allowed, reject everything else
3. **Use FluentValidation** for complex validation rules
4. **Never trust client input** — Including headers, query strings, route parameters

```csharp
public sealed class CreateOrderRequestValidator : AbstractValidator<CreateOrderRequest>
{
    public CreateOrderRequestValidator()
    {
        RuleFor(x => x.CustomerId)
            .NotEmpty().WithMessage("Customer ID is required")
            .MaximumLength(50).WithMessage("Customer ID cannot exceed 50 characters")
            .Matches(@"^[a-zA-Z0-9\-]+$").WithMessage("Customer ID contains invalid characters");

        RuleFor(x => x.Items)
            .NotEmpty().WithMessage("Order must contain at least one item");

        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.ProductId).NotEmpty();
            item.RuleFor(i => i.Quantity).InclusiveBetween(1, 999);
        });
    }
}
```

### Security Checklist

- [ ] All inputs validated and sanitized
- [ ] Parameterized queries (no string concatenation for queries)
- [ ] Secrets in Azure Key Vault / managed identity — never in code or config files
- [ ] Structured logging excludes PII and secrets
- [ ] HTTPS enforced, TLS 1.2+ minimum
- [ ] Authentication and authorization on every endpoint
- [ ] CORS configured restrictively
- [ ] Rate limiting on public endpoints
- [ ] Dependency vulnerability scanning in CI (e.g., `dotnet list package --vulnerable`)

---

## Observability & Logging

### Structured Logging Standards

```csharp
// ✅ CORRECT — Structured, contextual, using message templates
_logger.LogInformation(
    "Processing order {OrderId} for customer {CustomerId} with {ItemCount} items",
    order.Id, order.CustomerId, order.Items.Count);

// ❌ WRONG — String interpolation (defeats structured logging)
_logger.LogInformation($"Processing order {order.Id} for customer {order.CustomerId}");

// ❌ WRONG — No context
_logger.LogInformation("Processing order");
```

### Logging Level Guidelines

| Level | Use For | Example |
|-------|---------|---------|
| **Trace** | Detailed diagnostic data (disabled in production) | Method entry/exit with parameters |
| **Debug** | Development diagnostics | Cache hit/miss, query details |
| **Information** | Normal operations, business events | Order created, user registered |
| **Warning** | Recoverable issues, degraded state | Retry attempted, deprecated API used, slow query |
| **Error** | Operation failures that need attention | External service failure, data inconsistency |
| **Critical** | System-level failures requiring immediate action | Database unreachable, out of memory |

### Correlation & Scoped Context

```csharp
// Use scoped logging for request-level context
using (_logger.BeginScope(new Dictionary<string, object>
{
    ["CorrelationId"] = correlationId,
    ["UserId"] = userId,
    ["Operation"] = nameof(CreateOrderAsync)
}))
{
    _logger.LogInformation("Starting order creation");
    // All logs within this scope include CorrelationId, UserId, Operation
}
```

---

## Configuration & Secrets

### Options Pattern (Strongly Typed Configuration)

```csharp
// 1. Define settings class
public sealed class ExternalApiSettings
{
    public const string SectionName = "ExternalApi";

    public required string BaseUrl { get; init; }
    public required int TimeoutSeconds { get; init; }
    public required int MaxRetryAttempts { get; init; }
}

// 2. Register with validation
services.AddOptions<ExternalApiSettings>()
    .BindConfiguration(ExternalApiSettings.SectionName)
    .ValidateDataAnnotations()
    .ValidateOnStart();

// 3. Inject and use
public sealed class ExternalApiClient
{
    private readonly ExternalApiSettings _settings;

    public ExternalApiClient(IOptions<ExternalApiSettings> options)
        => _settings = options.Value;
}
```

### Configuration Hierarchy

```
Lowest priority ──────────────────────────────────► Highest priority

appsettings.json → appsettings.{Environment}.json → Environment Variables → Azure App Configuration → Key Vault
```

### Secrets Management Rules

1. **Never** store secrets in source code, `appsettings.json`, or `local.settings.json` (committed to git)
2. Use **Azure Key Vault** references in App Settings
3. Use **Managed Identity** for Azure-to-Azure authentication
4. Use **User Secrets** (`dotnet user-secrets`) for local development only
5. Rotate secrets on a defined schedule

---

## Dependency Injection

### Registration Conventions

```csharp
// Infrastructure DI extension method
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Repositories
        services.AddScoped<IOrderRepository, CosmosOrderRepository>();
        services.AddScoped<IUserRepository, CosmosUserRepository>();

        // External service clients
        services.AddHttpClient<IExternalApiClient, ExternalApiClient>(client =>
        {
            client.BaseAddress = new Uri(configuration["ExternalApi:BaseUrl"]!);
            client.Timeout = TimeSpan.FromSeconds(30);
        });

        // Time abstraction
        services.AddSingleton(TimeProvider.System);

        return services;
    }
}
```

### Lifetime Rules

| Lifetime | Use For | Caution |
|----------|---------|---------|
| **Singleton** | Stateless services, `IMemoryCache`, `TimeProvider`, `HttpClient` factory | Never capture Scoped dependencies |
| **Scoped** | Per-request services, `DbContext`, unit of work, repositories | Default choice for business services |
| **Transient** | Lightweight, stateless helpers, factories | Avoid if the service has expensive construction |

---

## Data Access Patterns

### Repository Pattern

```csharp
// Domain-defined interface (in Domain layer)
public interface IOrderRepository
{
    Task<Order?> GetByIdAsync(string id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Order>> GetByCustomerIdAsync(string customerId, CancellationToken cancellationToken = default);
    Task<bool> SaveAsync(Order order, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(string id, CancellationToken cancellationToken = default);
}

// Infrastructure implementation (in Infrastructure layer)
internal sealed class CosmosOrderRepository : IOrderRepository
{
    private readonly Container _container;
    private readonly ILogger<CosmosOrderRepository> _logger;

    public CosmosOrderRepository(CosmosClient client, ILogger<CosmosOrderRepository> logger)
    {
        _container = client.GetDatabase("AppDb").GetContainer("Orders");
        _logger = logger;
    }

    public async Task<Order?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _container.ReadItemAsync<Order>(
                id, new PartitionKey(id), cancellationToken: cancellationToken);
            return response.Resource;
        }
        catch (CosmosException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }
    }
}
```

---

## API Design Standards

### Azure Function HTTP Triggers

```csharp
public sealed class OrderFunctions
{
    private readonly IOrderService _orderService;
    private readonly IValidator<CreateOrderRequest> _validator;
    private readonly ILogger<OrderFunctions> _logger;

    public OrderFunctions(
        IOrderService orderService,
        IValidator<CreateOrderRequest> validator,
        ILogger<OrderFunctions> logger)
    {
        _orderService = orderService;
        _validator = validator;
        _logger = logger;
    }

    [Function("CreateOrder")]
    public async Task<HttpResponseData> CreateOrderAsync(
        [HttpTrigger(AuthorizationLevel.Function, "post", Route = "orders")] HttpRequestData req,
        CancellationToken cancellationToken)
    {
        var request = await req.ReadFromJsonAsync<CreateOrderRequest>(cancellationToken);
        if (request is null)
            return req.CreateResponse(HttpStatusCode.BadRequest);

        var validation = await _validator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
        {
            var response = req.CreateResponse(HttpStatusCode.BadRequest);
            await response.WriteAsJsonAsync(validation.Errors, cancellationToken);
            return response;
        }

        var result = await _orderService.CreateOrderAsync(request, cancellationToken);

        return await result.Match(
            onSuccess: async order =>
            {
                var response = req.CreateResponse(HttpStatusCode.Created);
                await response.WriteAsJsonAsync(order, cancellationToken);
                return response;
            },
            onFailure: async error =>
            {
                var response = req.CreateResponse(HttpStatusCode.UnprocessableEntity);
                await response.WriteAsJsonAsync(new { error }, cancellationToken);
                return response;
            });
    }
}
```

### Response Conventions

| HTTP Status | Meaning | When to Use |
|-------------|---------|-------------|
| 200 OK | Success with body | GET, PUT (updated resource) |
| 201 Created | Resource created | POST (new resource) |
| 204 No Content | Success, no body | DELETE, PUT (no response needed) |
| 400 Bad Request | Malformed request | Deserialization failure, missing fields |
| 401 Unauthorized | Not authenticated | Missing/invalid token |
| 403 Forbidden | Authenticated but not authorized | Insufficient permissions |
| 404 Not Found | Resource doesn't exist | GET by ID, not found |
| 409 Conflict | State conflict | Duplicate creation, version mismatch |
| 422 Unprocessable Entity | Valid syntax but semantic error | Business rule violation |
| 500 Internal Server Error | Unexpected failure | Unhandled exceptions only |
| 503 Service Unavailable | Temporary inability | Dependency down, circuit breaker open |

---

## Azure Functions Patterns

### Isolated Worker Model (Required for .NET 10+)

```csharp
// Program.cs — Composition Root
var host = new HostBuilder()
    .ConfigureFunctionsWebApplication()
    .ConfigureServices((context, services) =>
    {
        services.AddApplication();          // Application layer DI
        services.AddBusinessLogic();           // Business Logic layer DI
        services.AddInfrastructure(context.Configuration);  // Infrastructure layer DI

        // FluentValidation
        services.AddValidatorsFromAssemblyContaining<CreateOrderRequestValidator>();
    })
    .ConfigureLogging(logging =>
    {
        logging.AddApplicationInsights();
    })
    .Build();

host.Run();
```

### Function Trigger Patterns

```csharp
// Timer Trigger — Scheduled operations
[Function("CleanupExpiredOrders")]
public async Task RunCleanupAsync(
    [TimerTrigger("0 0 2 * * *")] TimerInfo timer,    // Daily at 2 AM UTC
    CancellationToken cancellationToken)
{
    _logger.LogInformation("Cleanup started at {Timestamp}", DateTime.UtcNow);
    await _cleanupService.RemoveExpiredOrdersAsync(cancellationToken);
}

// Queue Trigger — Event-driven processing
[Function("ProcessOrderEvent")]
public async Task ProcessOrderAsync(
    [QueueTrigger("order-events")] OrderCreatedEvent message,
    CancellationToken cancellationToken)
{
    _logger.LogInformation("Processing order event {OrderId}", message.OrderId);
    await _eventHandler.HandleAsync(message, cancellationToken);
}
```

---

## Async & Concurrency

### Async Rules

```csharp
// ✅ CORRECT — Async all the way
public async Task<Result<Order>> GetOrderAsync(string id, CancellationToken cancellationToken)
{
    var order = await _repository.GetByIdAsync(id, cancellationToken);
    return order is not null ? Result<Order>.Success(order) : Result<Order>.Failure("Not found");
}

// ❌ NEVER — Blocking on async (causes deadlocks and thread pool starvation)
public Order GetOrder(string id)
{
    return _repository.GetByIdAsync(id).Result;      // DEADLOCK RISK
    return _repository.GetByIdAsync(id).GetAwaiter().GetResult();  // ALSO BAD
}

// ✅ CORRECT — Pass CancellationToken through the entire call chain
public async Task<Result<Order>> CreateOrderAsync(
    CreateOrderRequest request,
    CancellationToken cancellationToken = default)
{
    var order = MapToOrder(request);
    await _repository.SaveAsync(order, cancellationToken);
    await _eventPublisher.PublishAsync(new OrderCreatedEvent(order.Id), cancellationToken);
    return Result<Order>.Success(order);
}
```

### Parallel Operations

```csharp
// ✅ CORRECT — Parallel independent operations
public async Task<DashboardData> GetDashboardAsync(string userId, CancellationToken cancellationToken)
{
    var ordersTask = _orderService.GetRecentAsync(userId, cancellationToken);
    var notificationsTask = _notificationService.GetUnreadAsync(userId, cancellationToken);
    var profileTask = _userService.GetProfileAsync(userId, cancellationToken);

    await Task.WhenAll(ordersTask, notificationsTask, profileTask);

    return new DashboardData(
        Orders: await ordersTask,
        Notifications: await notificationsTask,
        Profile: await profileTask);
}
```

---

## Performance Guidelines

### General Rules

1. **Measure first** — Never optimize without profiling data
2. **Allocate less** — Use `Span<T>`, `ReadOnlySpan<T>`, `ArrayPool<T>` for hot paths
3. **Cache wisely** — Cache expensive computations, not everything
4. **Stream large data** — Use `IAsyncEnumerable<T>` for large result sets
5. **Right collection** — `List<T>` for mutation, `IReadOnlyList<T>` for return types, `HashSet<T>` for lookups

### Avoid Common Pitfalls

```csharp
// ❌ Allocating a new list when returning read-only data
public List<Order> GetOrders() => _orders.ToList();

// ✅ Return read-only interface
public IReadOnlyList<Order> GetOrders() => _orders.AsReadOnly();

// ❌ LINQ in hot loops — allocates enumerators and delegates
for (int i = 0; i < 10_000; i++)
    items.Where(x => x.IsActive).Count();

// ✅ Use a simple loop or pre-filter
var activeItems = items.Where(x => x.IsActive).ToList();
```

---

## CI/CD Integration

### Build & Test Pipeline Expectations

Every PR must pass:

1. **Build** — Zero warnings (`TreatWarningsAsErrors`)
2. **Unit Tests** — 100% pass rate
3. **Code Coverage** — Minimum thresholds met (line ≥80%, branch ≥75%)
4. **Code Style** — `.editorconfig` enforced at build
5. **Security Scan** — No known vulnerabilities in dependencies
6. **Integration Tests** — Run in isolated environment

### Commit Message Convention (Conventional Commits)

```
<type>(<scope>): <description>

[optional body]

[optional footer(s)]
```

| Type | Purpose |
|------|---------|
| `feat` | New feature |
| `fix` | Bug fix |
| `refactor` | Code restructuring (no behavior change) |
| `test` | Adding or modifying tests |
| `docs` | Documentation changes |
| `chore` | Build, CI, tooling changes |
| `perf` | Performance improvement |
| `security` | Security fix or improvement |

Example:
```
feat(orders): add order cancellation with refund calculation

- Implement CancelOrderAsync in OrderService
- Add refund calculation based on cancellation policy
- Add 15 unit tests covering all cancellation scenarios

Closes #142
```

---

## Code Review Checklist

### Architecture & Design

- [ ] Change aligns with Clean Architecture layer boundaries
- [ ] Dependencies point inward only (Domain has no external refs)
- [ ] New interfaces defined in the correct layer
- [ ] SOLID principles followed

### TDD Compliance

- [ ] Tests were written **before** production code (review commit history)
- [ ] Test coverage exists for happy path, edge cases, error paths, boundary values
- [ ] Test names follow `MethodName_Scenario_ExpectedBehavior` convention
- [ ] Tests use Shouldly assertions (no raw `Assert.*`)
- [ ] Tests are independent (no shared mutable state)
- [ ] Builders used for complex test data
- [ ] No non-deterministic tests (time, random, ordering)

### Code Quality

- [ ] Methods ≤ 20 lines, Classes ≤ 200 lines
- [ ] Parameters ≤ 3 per method
- [ ] Guard clauses at method entry
- [ ] No magic strings or numbers (use constants or enums)
- [ ] No `// TODO`, `// HACK`, or `throw new NotImplementedException()`
- [ ] `sealed` on classes not designed for inheritance
- [ ] `CancellationToken` on all async public methods
- [ ] `ConfigureAwait(false)` in library code

### Security

- [ ] All inputs validated at the boundary
- [ ] No secrets in code or config files
- [ ] Structured logging excludes PII
- [ ] Parameterized queries (no string concatenation)

### Observability

- [ ] Structured logging with message templates (no string interpolation)
- [ ] Appropriate log levels used
- [ ] Error paths logged with sufficient context
- [ ] Correlation IDs propagated

### Documentation Alignment

- [ ] New public APIs documented in `Docs/reference/api-reference.md`
- [ ] New config options added to `Docs/reference/configuration.md`
- [ ] Architecture changes reflected in C4 diagrams
- [ ] Breaking changes have an ADR

---

## Anti-Patterns to Avoid

| Anti-Pattern | Why It's Harmful | Correct Approach |
|-------------|-----------------|-----------------|
| **God Class** | Violates SRP, untestable, merge conflicts | Split by responsibility, one reason to change |
| **Service Locator** | Hidden dependencies, untestable, runtime failures | Constructor injection only |
| **Anemic Domain Model** | Domain logic scattered across services | Rich domain entities with behavior |
| **Primitive Obsession** | No type safety, scattered validation | Value objects (`Money`, `EmailAddress`, `UserId`) |
| **Stringly-Typed** | No compile-time safety, typos cause runtime bugs | Enums, strongly-typed IDs, constants |
| **Exception-Driven Flow** | Performance cost, unclear control flow | `Result<T>` for expected failures |
| **Leaky Abstraction** | Infrastructure concerns leak into domain | Domain interfaces, infrastructure implementations |
| **Copy-Paste Code** | Maintenance nightmare, inconsistent behavior | Extract shared abstractions, DRY in production code |
| **Test After** | Tests become afterthought, low coverage, brittle | TDD — test first, always |
| **Big Bang Integration** | Late defect discovery, integration pain | Outside-In TDD, continuous integration |
| **Magic Configuration** | Undocumented, undiscoverable settings | Options pattern with validation, document all config |
| **Sync-over-Async** | Thread pool starvation, deadlocks | Async all the way |
| **Catch-All** | Swallows important errors | Catch specific exceptions, let unexpected propagate |

---

## Strongly-Typed IDs & Value Objects

### Why Strongly-Typed IDs

Primitive obsession leads to bugs: passing a `customerId` where an `orderId` is expected compiles fine but fails at runtime. Strongly-typed IDs catch these errors at compile time.

```csharp
// ✅ Strongly-typed ID — prevents misassignment at compile time
public readonly record struct OrderId(string Value)
{
    public static OrderId New() => new(Guid.NewGuid().ToString());
    public static OrderId From(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);
        return new OrderId(value);
    }
    public override string ToString() => Value;
}

public readonly record struct CustomerId(string Value)
{
    public static CustomerId From(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);
        return new CustomerId(value);
    }
    public override string ToString() => Value;
}

// Usage — compiler prevents mixing IDs
public interface IOrderRepository
{
    Task<Order?> GetByIdAsync(OrderId id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Order>> GetByCustomerAsync(CustomerId customerId, CancellationToken cancellationToken = default);
}

// ❌ COMPILE ERROR — Cannot pass CustomerId where OrderId expected
var order = await _repository.GetByIdAsync(customerId); // Won't compile!
```

### Value Objects

```csharp
// Value Object with validation and behavior
public sealed record EmailAddress
{
    public string Value { get; }

    private EmailAddress(string value) => Value = value;

    public static EmailAddress From(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);
        if (!value.Contains('@') || !value.Contains('.'))
            throw new DomainException($"'{value}' is not a valid email address.");
        return new EmailAddress(value.ToLowerInvariant().Trim());
    }

    public override string ToString() => Value;
}

// Money value object with currency safety
public sealed record Money
{
    public decimal Amount { get; }
    public string Currency { get; }

    private Money(decimal amount, string currency)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(amount);
        ArgumentException.ThrowIfNullOrWhiteSpace(currency);
        Amount = amount;
        Currency = currency.ToUpperInvariant();
    }

    public static Money Create(decimal amount, string currency) => new(amount, currency);
    public static Money Zero(string currency) => new(0m, currency);

    public Money Add(Money other)
    {
        if (Currency != other.Currency)
            throw new CurrencyMismatchException(Currency, other.Currency);
        return new Money(Amount + other.Amount, Currency);
    }

    public Money Subtract(Money other)
    {
        if (Currency != other.Currency)
            throw new CurrencyMismatchException(Currency, other.Currency);
        if (Amount < other.Amount)
            throw new InsufficientFundsException(Amount, other.Amount, Currency);
        return new Money(Amount - other.Amount, Currency);
    }

    public Money MultiplyBy(decimal factor)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(factor);
        return new Money(Amount * factor, Currency);
    }
}

// DateRange value object
public sealed record DateRange
{
    public DateTimeOffset Start { get; }
    public DateTimeOffset End { get; }

    private DateRange(DateTimeOffset start, DateTimeOffset end)
    {
        if (end <= start)
            throw new DomainException("End date must be after start date.");
        Start = start;
        End = end;
    }

    public static DateRange Create(DateTimeOffset start, DateTimeOffset end) => new(start, end);
    public bool Contains(DateTimeOffset date) => date >= Start && date <= End;
    public bool Overlaps(DateRange other) => Start < other.End && End > other.Start;
    public TimeSpan Duration => End - Start;
}
```

### JSON Serialization for Strongly-Typed IDs

```csharp
public sealed class OrderIdJsonConverter : JsonConverter<OrderId>
{
    public override OrderId Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        => OrderId.From(reader.GetString()!);

    public override void Write(Utf8JsonWriter writer, OrderId value, JsonSerializerOptions options)
        => writer.WriteStringValue(value.Value);
}
```

---

## Domain Events

### Domain Event Pattern

Domain events represent something meaningful that happened in the domain. They enable loose coupling between aggregates and trigger side effects without polluting the domain logic.

```csharp
// Base domain event interface (in Domain layer)
public interface IDomainEvent
{
    DateTimeOffset OccurredAt { get; }
    string EventId { get; }
}

// Base implementation
public abstract record DomainEvent : IDomainEvent
{
    public DateTimeOffset OccurredAt { get; init; } = DateTimeOffset.UtcNow;
    public string EventId { get; init; } = Guid.NewGuid().ToString();
}

// Specific domain events
public sealed record OrderCreatedEvent(
    OrderId OrderId,
    CustomerId CustomerId,
    Money Total) : DomainEvent;

public sealed record OrderCancelledEvent(
    OrderId OrderId,
    string Reason,
    Money RefundAmount) : DomainEvent;

public sealed record UserDeactivatedEvent(
    string UserId,
    string DeactivatedBy,
    string Reason) : DomainEvent;
```

### Aggregate Root with Domain Events

```csharp
// Base aggregate root that collects domain events
public abstract class AggregateRoot
{
    private readonly List<IDomainEvent> _domainEvents = [];

    public IReadOnlyList<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    protected void RaiseDomainEvent(IDomainEvent domainEvent)
        => _domainEvents.Add(domainEvent);

    public void ClearDomainEvents() => _domainEvents.Clear();
}

// Order aggregate raising events
public sealed class Order : AggregateRoot
{
    public OrderId Id { get; private set; }
    public CustomerId CustomerId { get; private set; }
    public OrderStatus Status { get; private set; }
    public Money Total { get; private set; }

    private Order() { } // For ORM

    public static Order Create(CustomerId customerId, Money total)
    {
        var order = new Order
        {
            Id = OrderId.New(),
            CustomerId = customerId,
            Status = OrderStatus.Created,
            Total = total
        };

        order.RaiseDomainEvent(new OrderCreatedEvent(order.Id, customerId, total));
        return order;
    }

    public void Cancel(string reason)
    {
        if (Status == OrderStatus.Shipped)
            throw new DomainException("Cannot cancel a shipped order.");

        Status = OrderStatus.Cancelled;
        RaiseDomainEvent(new OrderCancelledEvent(Id, reason, Total));
    }
}
```

### Domain Event Dispatcher

```csharp
// Event dispatcher interface
public interface IDomainEventDispatcher
{
    Task DispatchAsync(IEnumerable<IDomainEvent> events, CancellationToken cancellationToken = default);
}

// Event handler interface
public interface IDomainEventHandler<in TEvent> where TEvent : IDomainEvent
{
    Task HandleAsync(TEvent domainEvent, CancellationToken cancellationToken = default);
}

// Dispatcher implementation using DI
internal sealed class DomainEventDispatcher : IDomainEventDispatcher
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<DomainEventDispatcher> _logger;

    public DomainEventDispatcher(IServiceProvider serviceProvider, ILogger<DomainEventDispatcher> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    public async Task DispatchAsync(IEnumerable<IDomainEvent> events, CancellationToken cancellationToken = default)
    {
        foreach (var domainEvent in events)
        {
            _logger.LogInformation("Dispatching domain event {EventType} ({EventId})",
                domainEvent.GetType().Name, domainEvent.EventId);

            var handlerType = typeof(IDomainEventHandler<>).MakeGenericType(domainEvent.GetType());
            var handlers = _serviceProvider.GetServices(handlerType);

            foreach (var handler in handlers)
            {
                var method = handlerType.GetMethod(nameof(IDomainEventHandler<IDomainEvent>.HandleAsync))!;
                await (Task)method.Invoke(handler, [domainEvent, cancellationToken])!;
            }
        }
    }
}

// Example handler
internal sealed class OrderCreatedEventHandler : IDomainEventHandler<OrderCreatedEvent>
{
    private readonly INotificationService _notificationService;
    private readonly ILogger<OrderCreatedEventHandler> _logger;

    public OrderCreatedEventHandler(INotificationService notificationService, ILogger<OrderCreatedEventHandler> logger)
    {
        _notificationService = notificationService;
        _logger = logger;
    }

    public async Task HandleAsync(OrderCreatedEvent domainEvent, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Handling OrderCreated for {OrderId}", domainEvent.OrderId);
        await _notificationService.SendOrderConfirmationAsync(domainEvent.OrderId, cancellationToken);
    }
}
```

---

## CQRS & MediatR Patterns

### Command/Query Separation

CQRS (Command Query Responsibility Segregation) separates read and write operations, enabling independent optimization and scaling.

```csharp
// ── Abstractions (in Application layer) ──

// Queries return data, never modify state
public interface IQuery<TResult> { }

public interface IQueryHandler<in TQuery, TResult> where TQuery : IQuery<TResult>
{
    Task<Result<TResult>> HandleAsync(TQuery query, CancellationToken cancellationToken = default);
}

// Commands modify state, optionally return a result
public interface ICommand { }
public interface ICommand<TResult> { }

public interface ICommandHandler<in TCommand> where TCommand : ICommand
{
    Task<Result> HandleAsync(TCommand command, CancellationToken cancellationToken = default);
}

public interface ICommandHandler<in TCommand, TResult> where TCommand : ICommand<TResult>
{
    Task<Result<TResult>> HandleAsync(TCommand command, CancellationToken cancellationToken = default);
}
```

### MediatR Implementation

```csharp
// ── Query Example ──

public sealed record GetOrderByIdQuery(OrderId OrderId) : IRequest<Result<OrderResponse>>;

internal sealed class GetOrderByIdQueryHandler : IRequestHandler<GetOrderByIdQuery, Result<OrderResponse>>
{
    private readonly IOrderRepository _repository;
    private readonly ILogger<GetOrderByIdQueryHandler> _logger;

    public GetOrderByIdQueryHandler(IOrderRepository repository, ILogger<GetOrderByIdQueryHandler> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<Result<OrderResponse>> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Querying order {OrderId}", request.OrderId);

        var order = await _repository.GetByIdAsync(request.OrderId, cancellationToken);
        if (order is null)
        {
            return Result<OrderResponse>.NotFound($"Order '{request.OrderId}' not found");
        }

        return Result<OrderResponse>.Success(order.ToResponse());
    }
}

// ── Command Example ──

public sealed record CreateOrderCommand(
    CustomerId CustomerId,
    IReadOnlyList<OrderItemDto> Items) : IRequest<Result<OrderId>>;

internal sealed class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, Result<OrderId>>
{
    private readonly IOrderRepository _repository;
    private readonly IDomainEventDispatcher _eventDispatcher;
    private readonly ILogger<CreateOrderCommandHandler> _logger;

    public CreateOrderCommandHandler(
        IOrderRepository repository,
        IDomainEventDispatcher eventDispatcher,
        ILogger<CreateOrderCommandHandler> logger)
    {
        _repository = repository;
        _eventDispatcher = eventDispatcher;
        _logger = logger;
    }

    public async Task<Result<OrderId>> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Creating order for customer {CustomerId}", request.CustomerId);

        var order = Order.Create(request.CustomerId, CalculateTotal(request.Items));

        await _repository.SaveAsync(order, cancellationToken);
        await _eventDispatcher.DispatchAsync(order.DomainEvents, cancellationToken);
        order.ClearDomainEvents();

        _logger.LogInformation("Order {OrderId} created successfully", order.Id);
        return Result<OrderId>.Success(order.Id);
    }

    private static Money CalculateTotal(IReadOnlyList<OrderItemDto> items)
        => items.Aggregate(Money.Zero("USD"), (total, item) => total.Add(item.Price.MultiplyBy(item.Quantity)));
}
```

### MediatR Pipeline Behaviors

```csharp
// Validation behavior — validates all commands/queries before handling
internal sealed class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
        => _validators = validators;

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (!_validators.Any())
            return await next();

        var context = new ValidationContext<TRequest>(request);
        var results = await Task.WhenAll(
            _validators.Select(v => v.ValidateAsync(context, cancellationToken)));

        var failures = results.SelectMany(r => r.Errors).Where(f => f is not null).ToList();

        if (failures.Count > 0)
            throw new ValidationException(failures);

        return await next();
    }
}

// Logging behavior — logs all requests
internal sealed class LoggingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly ILogger<LoggingBehavior<TRequest, TResponse>> _logger;

    public LoggingBehavior(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
        => _logger = logger;

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name;
        _logger.LogInformation("Handling {RequestName}", requestName);

        var response = await next();

        _logger.LogInformation("Handled {RequestName}", requestName);
        return response;
    }
}

// Registration
services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssemblyContaining<CreateOrderCommandHandler>();
    cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
    cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));
});
```

---

## Caching Patterns

### HybridCache (.NET 9+)

`HybridCache` combines L1 (in-memory) and L2 (distributed) caching with stampede protection built-in.

```csharp
// Registration
services.AddHybridCache(options =>
{
    options.DefaultEntryOptions = new HybridCacheEntryOptions
    {
        Expiration = TimeSpan.FromMinutes(5),
        LocalCacheExpiration = TimeSpan.FromMinutes(2)
    };
});
services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = configuration.GetConnectionString("Redis");
});

// Usage in a service
internal sealed class CachedOrderService : IOrderService
{
    private readonly HybridCache _cache;
    private readonly IOrderRepository _repository;
    private readonly ILogger<CachedOrderService> _logger;

    public CachedOrderService(HybridCache cache, IOrderRepository repository, ILogger<CachedOrderService> logger)
    {
        _cache = cache;
        _repository = repository;
        _logger = logger;
    }

    public async Task<Result<Order>> GetByIdAsync(OrderId orderId, CancellationToken cancellationToken = default)
    {
        var order = await _cache.GetOrCreateAsync(
            $"order:{orderId}",
            async ct => await _repository.GetByIdAsync(orderId, ct),
            new HybridCacheEntryOptions { Expiration = TimeSpan.FromMinutes(10) },
            cancellationToken: cancellationToken);

        return order is not null
            ? Result<Order>.Success(order)
            : Result<Order>.NotFound($"Order '{orderId}' not found");
    }

    public async Task InvalidateCacheAsync(OrderId orderId, CancellationToken cancellationToken = default)
    {
        await _cache.RemoveAsync($"order:{orderId}", cancellationToken);
        _logger.LogInformation("Cache invalidated for order {OrderId}", orderId);
    }
}
```

### Cache-Aside Pattern with Decorator

```csharp
// Decorator pattern for transparent caching
internal sealed class CachingOrderRepositoryDecorator : IOrderRepository
{
    private readonly IOrderRepository _inner;
    private readonly HybridCache _cache;

    public CachingOrderRepositoryDecorator(IOrderRepository inner, HybridCache cache)
    {
        _inner = inner;
        _cache = cache;
    }

    public async Task<Order?> GetByIdAsync(OrderId id, CancellationToken cancellationToken = default)
        => await _cache.GetOrCreateAsync(
            $"order:{id}",
            async ct => await _inner.GetByIdAsync(id, ct),
            cancellationToken: cancellationToken);

    public async Task<bool> SaveAsync(Order order, CancellationToken cancellationToken = default)
    {
        var result = await _inner.SaveAsync(order, cancellationToken);
        if (result)
        {
            await _cache.RemoveAsync($"order:{order.Id}", cancellationToken);
        }
        return result;
    }
}

// Register with decorator
services.AddScoped<CosmosOrderRepository>();
services.AddScoped<IOrderRepository>(sp =>
    new CachingOrderRepositoryDecorator(
        sp.GetRequiredService<CosmosOrderRepository>(),
        sp.GetRequiredService<HybridCache>()));
```

### Cache Key Conventions

```csharp
// Use consistent, hierarchical cache keys
public static class CacheKeys
{
    public static string Order(OrderId id) => $"order:{id}";
    public static string OrdersByCustomer(CustomerId id) => $"customer:{id}:orders";
    public static string UserProfile(string userId) => $"user:{userId}:profile";
    public static string Configuration(string section) => $"config:{section}";
}
```

---

## Middleware & Exception Pipeline

### Azure Functions Middleware

```csharp
// Exception handling middleware
internal sealed class ExceptionHandlingMiddleware : IFunctionsWorkerMiddleware
{
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(ILogger<ExceptionHandlingMiddleware> logger)
        => _logger = logger;

    public async Task Invoke(FunctionContext context, FunctionExecutionDelegate next)
    {
        try
        {
            await next(context);
        }
        catch (ValidationException ex)
        {
            _logger.LogWarning(ex, "Validation failed for function {FunctionName}", context.FunctionDefinition.Name);
            await WriteErrorResponseAsync(context, HttpStatusCode.BadRequest, ex.Errors);
        }
        catch (DomainException ex)
        {
            _logger.LogWarning(ex, "Domain error in {FunctionName}: {Message}", context.FunctionDefinition.Name, ex.Message);
            await WriteErrorResponseAsync(context, HttpStatusCode.UnprocessableEntity, ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception in {FunctionName}", context.FunctionDefinition.Name);
            await WriteErrorResponseAsync(context, HttpStatusCode.InternalServerError, "An unexpected error occurred.");
        }
    }

    private static async Task WriteErrorResponseAsync(FunctionContext context, HttpStatusCode statusCode, object error)
    {
        var httpReqData = await context.GetHttpRequestDataAsync();
        if (httpReqData is not null)
        {
            var response = httpReqData.CreateResponse(statusCode);
            await response.WriteAsJsonAsync(new { error }, statusCode);
            context.GetInvocationResult().Value = response;
        }
    }
}

// Correlation ID middleware
internal sealed class CorrelationIdMiddleware : IFunctionsWorkerMiddleware
{
    private const string CorrelationIdHeader = "X-Correlation-Id";

    public async Task Invoke(FunctionContext context, FunctionExecutionDelegate next)
    {
        var correlationId = ExtractOrGenerateCorrelationId(context);
        context.Items["CorrelationId"] = correlationId;

        using (context.InstanceServices.GetRequiredService<ILogger<CorrelationIdMiddleware>>()
            .BeginScope(new Dictionary<string, object> { ["CorrelationId"] = correlationId }))
        {
            await next(context);
        }
    }

    private static string ExtractOrGenerateCorrelationId(FunctionContext context)
    {
        var httpReqData = context.GetHttpRequestDataAsync().GetAwaiter().GetResult();
        if (httpReqData?.Headers.TryGetValues(CorrelationIdHeader, out var values) == true)
        {
            return values.First();
        }
        return Guid.NewGuid().ToString();
    }
}

// Registration in Program.cs
var host = new HostBuilder()
    .ConfigureFunctionsWebApplication(worker =>
    {
        worker.UseMiddleware<CorrelationIdMiddleware>();
        worker.UseMiddleware<ExceptionHandlingMiddleware>();
    })
    .Build();
```

### ASP.NET Core Exception Pipeline (for Web API presentations)

```csharp
// Global exception handler
internal sealed class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
        => _logger = logger;

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var (statusCode, message) = exception switch
        {
            ValidationException ex => (StatusCodes.Status400BadRequest, ex.Message),
            EntityNotFoundException ex => (StatusCodes.Status404NotFound, ex.Message),
            DomainException ex => (StatusCodes.Status422UnprocessableEntity, ex.Message),
            OperationCanceledException => (StatusCodes.Status499ClientClosedRequest, "Request cancelled"),
            _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred")
        };

        _logger.LogError(exception, "Exception handled: {StatusCode} - {Message}", statusCode, message);

        httpContext.Response.StatusCode = statusCode;
        await httpContext.Response.WriteAsJsonAsync(
            new ProblemDetails
            {
                Status = statusCode,
                Title = message,
                Instance = httpContext.Request.Path
            }, cancellationToken);

        return true;
    }
}
```

---

## Health Checks & Readiness

### Health Check Implementation

```csharp
// Custom health check for external dependencies
internal sealed class CosmosDbHealthCheck : IHealthCheck
{
    private readonly CosmosClient _client;
    private readonly ILogger<CosmosDbHealthCheck> _logger;

    public CosmosDbHealthCheck(CosmosClient client, ILogger<CosmosDbHealthCheck> logger)
    {
        _client = client;
        _logger = logger;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _client.ReadAccountAsync();
            return HealthCheckResult.Healthy($"Cosmos DB reachable. Account: {response.Id}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Cosmos DB health check failed");
            return HealthCheckResult.Unhealthy("Cosmos DB unreachable", ex);
        }
    }
}

// External API health check
internal sealed class ExternalApiHealthCheck : IHealthCheck
{
    private readonly HttpClient _httpClient;

    public ExternalApiHealthCheck(IHttpClientFactory factory)
        => _httpClient = factory.CreateClient("ExternalApi");

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.GetAsync("/health", cancellationToken);
            return response.IsSuccessStatusCode
                ? HealthCheckResult.Healthy()
                : HealthCheckResult.Degraded($"External API returned {response.StatusCode}");
        }
        catch (Exception ex)
        {
            return HealthCheckResult.Unhealthy("External API unreachable", ex);
        }
    }
}

// Registration
services.AddHealthChecks()
    .AddCheck<CosmosDbHealthCheck>("cosmos-db", tags: ["ready", "infra"])
    .AddCheck<ExternalApiHealthCheck>("external-api", tags: ["ready", "external"])
    .AddCheck("self", () => HealthCheckResult.Healthy(), tags: ["live"]);
```

### Health Check Endpoints (Azure Functions)

```csharp
public sealed class HealthFunctions
{
    private readonly HealthCheckService _healthCheckService;

    public HealthFunctions(HealthCheckService healthCheckService)
        => _healthCheckService = healthCheckService;

    // Liveness — "Is the process running?"
    [Function("HealthLive")]
    public async Task<HttpResponseData> LiveAsync(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "health/live")] HttpRequestData req,
        CancellationToken cancellationToken)
    {
        var result = await _healthCheckService.CheckHealthAsync(
            r => r.Tags.Contains("live"), cancellationToken);

        var response = req.CreateResponse(result.Status == HealthStatus.Healthy
            ? HttpStatusCode.OK : HttpStatusCode.ServiceUnavailable);
        await response.WriteAsJsonAsync(new { status = result.Status.ToString() }, cancellationToken);
        return response;
    }

    // Readiness — "Can I serve traffic?"
    [Function("HealthReady")]
    public async Task<HttpResponseData> ReadyAsync(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "health/ready")] HttpRequestData req,
        CancellationToken cancellationToken)
    {
        var result = await _healthCheckService.CheckHealthAsync(
            r => r.Tags.Contains("ready"), cancellationToken);

        var status = result.Status == HealthStatus.Healthy
            ? HttpStatusCode.OK : HttpStatusCode.ServiceUnavailable;

        var response = req.CreateResponse(status);
        await response.WriteAsJsonAsync(new
        {
            status = result.Status.ToString(),
            checks = result.Entries.Select(e => new
            {
                name = e.Key,
                status = e.Value.Status.ToString(),
                description = e.Value.Description
            })
        }, cancellationToken);
        return response;
    }
}
```

---

## Idempotency Patterns

### Why Idempotency

In distributed systems, operations may be retried due to network failures, queue redelivery, or client retries. Idempotent operations produce the same result regardless of how many times they're executed.

```csharp
// Idempotency key approach
public interface IIdempotencyStore
{
    Task<bool> ExistsAsync(string idempotencyKey, CancellationToken cancellationToken = default);
    Task<T?> GetResultAsync<T>(string idempotencyKey, CancellationToken cancellationToken = default);
    Task StoreResultAsync<T>(string idempotencyKey, T result, TimeSpan expiry, CancellationToken cancellationToken = default);
}

// Idempotent command handler decorator
internal sealed class IdempotentCommandHandler<TCommand, TResult> : ICommandHandler<TCommand, TResult>
    where TCommand : ICommand<TResult>, IIdempotentCommand
{
    private readonly ICommandHandler<TCommand, TResult> _inner;
    private readonly IIdempotencyStore _idempotencyStore;
    private readonly ILogger<IdempotentCommandHandler<TCommand, TResult>> _logger;

    public IdempotentCommandHandler(
        ICommandHandler<TCommand, TResult> inner,
        IIdempotencyStore idempotencyStore,
        ILogger<IdempotentCommandHandler<TCommand, TResult>> logger)
    {
        _inner = inner;
        _idempotencyStore = idempotencyStore;
        _logger = logger;
    }

    public async Task<Result<TResult>> HandleAsync(TCommand command, CancellationToken cancellationToken = default)
    {
        var key = command.IdempotencyKey;

        // Check if already processed
        var existing = await _idempotencyStore.GetResultAsync<Result<TResult>>(key, cancellationToken);
        if (existing is not null)
        {
            _logger.LogInformation("Idempotent hit for key {IdempotencyKey}", key);
            return existing;
        }

        // Execute and store
        var result = await _inner.HandleAsync(command, cancellationToken);
        await _idempotencyStore.StoreResultAsync(key, result, TimeSpan.FromHours(24), cancellationToken);

        return result;
    }
}

// Interface for idempotent commands
public interface IIdempotentCommand
{
    string IdempotencyKey { get; }
}

// Usage
public sealed record CreatePaymentCommand(
    OrderId OrderId,
    Money Amount,
    string IdempotencyKey) : ICommand<PaymentId>, IIdempotentCommand;
```

### Queue Message Idempotency

```csharp
// For queue-triggered functions, use message ID as idempotency key
[Function("ProcessPayment")]
public async Task ProcessAsync(
    [QueueTrigger("payments")] QueueMessage message,
    CancellationToken cancellationToken)
{
    var idempotencyKey = message.MessageId;

    if (await _idempotencyStore.ExistsAsync(idempotencyKey, cancellationToken))
    {
        _logger.LogInformation("Skipping duplicate message {MessageId}", message.MessageId);
        return;
    }

    var payment = message.Body.ToObjectFromJson<ProcessPaymentCommand>();
    await _paymentService.ProcessAsync(payment, cancellationToken);
    await _idempotencyStore.StoreResultAsync(idempotencyKey, true, TimeSpan.FromDays(7), cancellationToken);
}
```

---

## Transactional Outbox Pattern

### Why Outbox

The outbox pattern ensures reliable message publishing in distributed systems. It solves the dual-write problem: writing to a database AND publishing a message must both succeed or both fail.

```csharp
// Outbox message entity (stored in the same database as domain data)
public sealed class OutboxMessage
{
    public string Id { get; init; } = Guid.NewGuid().ToString();
    public string EventType { get; init; } = string.Empty;
    public string Payload { get; init; } = string.Empty;
    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? ProcessedAt { get; set; }
    public int RetryCount { get; set; }
    public string? Error { get; set; }
}

// Outbox writer — called within the same transaction as domain changes
public interface IOutboxWriter
{
    Task WriteAsync<TEvent>(TEvent domainEvent, CancellationToken cancellationToken = default)
        where TEvent : IDomainEvent;
}

internal sealed class OutboxWriter : IOutboxWriter
{
    private readonly IOutboxRepository _repository;
    private readonly JsonSerializerOptions _jsonOptions;

    public OutboxWriter(IOutboxRepository repository, JsonSerializerOptions jsonOptions)
    {
        _repository = repository;
        _jsonOptions = jsonOptions;
    }

    public async Task WriteAsync<TEvent>(TEvent domainEvent, CancellationToken cancellationToken = default)
        where TEvent : IDomainEvent
    {
        var message = new OutboxMessage
        {
            EventType = typeof(TEvent).AssemblyQualifiedName!,
            Payload = JsonSerializer.Serialize(domainEvent, _jsonOptions),
            CreatedAt = domainEvent.OccurredAt
        };

        await _repository.AddAsync(message, cancellationToken);
    }
}

// Outbox processor — runs on a timer to publish pending messages
internal sealed class OutboxProcessor
{
    private readonly IOutboxRepository _repository;
    private readonly IMessagePublisher _publisher;
    private readonly ILogger<OutboxProcessor> _logger;
    private const int BatchSize = 50;

    public OutboxProcessor(
        IOutboxRepository repository,
        IMessagePublisher publisher,
        ILogger<OutboxProcessor> logger)
    {
        _repository = repository;
        _publisher = publisher;
        _logger = logger;
    }

    public async Task ProcessPendingMessagesAsync(CancellationToken cancellationToken = default)
    {
        var messages = await _repository.GetUnprocessedAsync(BatchSize, cancellationToken);

        foreach (var message in messages)
        {
            try
            {
                await _publisher.PublishAsync(message.EventType, message.Payload, cancellationToken);
                message.ProcessedAt = DateTimeOffset.UtcNow;
                _logger.LogInformation("Published outbox message {MessageId} ({EventType})", message.Id, message.EventType);
            }
            catch (Exception ex)
            {
                message.RetryCount++;
                message.Error = ex.Message;
                _logger.LogError(ex, "Failed to publish outbox message {MessageId}", message.Id);
            }

            await _repository.UpdateAsync(message, cancellationToken);
        }
    }
}

// Timer-triggered function for outbox processing
[Function("ProcessOutbox")]
public async Task RunOutboxAsync(
    [TimerTrigger("*/30 * * * * *")] TimerInfo timer, // Every 30 seconds
    CancellationToken cancellationToken)
{
    await _outboxProcessor.ProcessPendingMessagesAsync(cancellationToken);
}
```

---

## JSON Serialization Conventions

### System.Text.Json Configuration

```csharp
// Centralized JSON options (register as singleton)
public static class JsonDefaults
{
    public static JsonSerializerOptions Options { get; } = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        WriteIndented = false,
        Converters =
        {
            new JsonStringEnumConverter(JsonNamingPolicy.CamelCase),
            new OrderIdJsonConverter(),
            new CustomerIdJsonConverter()
        },
        NumberHandling = JsonNumberHandling.AllowReadingFromString,
        ReferenceHandler = ReferenceHandler.IgnoreCycles
    };
}

// Registration
services.AddSingleton(JsonDefaults.Options);
services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});
```

### Serialization Rules

| Rule | Example |
|------|---------|
| Property names: camelCase in JSON | `customerId`, `orderTotal` |
| Enums: serialize as strings | `"status": "active"` not `"status": 1` |
| Dates: ISO 8601 with timezone | `"2024-01-15T10:30:00+00:00"` |
| Nulls: omit when writing | Don't include `"middleName": null` |
| Collections: empty array not null | `"items": []` not `"items": null` |
| IDs: serialize as strings | `"orderId": "abc123"` |

### Custom Converters for Domain Types

```csharp
// DateOnly converter
public sealed class DateOnlyJsonConverter : JsonConverter<DateOnly>
{
    private const string Format = "yyyy-MM-dd";

    public override DateOnly Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        => DateOnly.ParseExact(reader.GetString()!, Format);

    public override void Write(Utf8JsonWriter writer, DateOnly value, JsonSerializerOptions options)
        => writer.WriteStringValue(value.ToString(Format));
}

// TimeOnly converter
public sealed class TimeOnlyJsonConverter : JsonConverter<TimeOnly>
{
    private const string Format = "HH:mm:ss";

    public override TimeOnly Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        => TimeOnly.ParseExact(reader.GetString()!, Format);

    public override void Write(Utf8JsonWriter writer, TimeOnly value, JsonSerializerOptions options)
        => writer.WriteStringValue(value.ToString(Format));
}
```

### Source-Generated Serialization (AOT-Friendly)

```csharp
// Use source generators for trimming/AOT scenarios
[JsonSerializable(typeof(OrderResponse))]
[JsonSerializable(typeof(CreateOrderRequest))]
[JsonSerializable(typeof(IReadOnlyList<OrderResponse>))]
[JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull)]
internal partial class AppJsonSerializerContext : JsonSerializerContext { }
```

---

## OpenTelemetry & Distributed Tracing

### Why OpenTelemetry

OpenTelemetry (OTel) is the vendor-neutral standard for observability. It provides traces, metrics, and logs that work across any backend (Application Insights, Jaeger, Grafana, Datadog, etc.).

```csharp
// Registration in Program.cs
services.AddOpenTelemetry()
    .ConfigureResource(resource => resource
        .AddService(
            serviceName: "OrderService",
            serviceVersion: Assembly.GetExecutingAssembly().GetName().Version?.ToString() ?? "1.0.0"))
    .WithTracing(tracing => tracing
        .AddAspNetCoreInstrumentation()
        .AddHttpClientInstrumentation()
        .AddSource("OrderService.Application")  // Custom activity source
        .AddOtlpExporter()
        .AddAzureMonitorTraceExporter(options =>
            options.ConnectionString = configuration["ApplicationInsights:ConnectionString"]))
    .WithMetrics(metrics => metrics
        .AddAspNetCoreInstrumentation()
        .AddHttpClientInstrumentation()
        .AddRuntimeInstrumentation()
        .AddMeter("OrderService.Application")   // Custom meter
        .AddOtlpExporter()
        .AddAzureMonitorMetricExporter(options =>
            options.ConnectionString = configuration["ApplicationInsights:ConnectionString"]));
```

### Custom Activity Sources (Distributed Tracing)

```csharp
// Define activity source per bounded context
internal static class Telemetry
{
    public static readonly ActivitySource Source = new("OrderService.Application", "1.0.0");

    // Custom metrics
    public static readonly Meter Meter = new("OrderService.Application", "1.0.0");
    public static readonly Counter<long> OrdersCreated = Meter.CreateCounter<long>("orders.created");
    public static readonly Counter<long> OrdersFailed = Meter.CreateCounter<long>("orders.failed");
    public static readonly Histogram<double> OrderProcessingDuration =
        Meter.CreateHistogram<double>("orders.processing.duration", "ms");
}

// Usage in services
public sealed class OrderService : IOrderService
{
    public async Task<Result<Order>> CreateOrderAsync(CreateOrderRequest request, CancellationToken cancellationToken)
    {
        using var activity = Telemetry.Source.StartActivity("CreateOrder");
        activity?.SetTag("customer.id", request.CustomerId.ToString());

        var stopwatch = Stopwatch.StartNew();
        try
        {
            var order = Order.Create(request.CustomerId, CalculateTotal(request.Items));
            await _repository.SaveAsync(order, cancellationToken);

            activity?.SetTag("order.id", order.Id.ToString());
            activity?.SetStatus(ActivityStatusCode.Ok);
            Telemetry.OrdersCreated.Add(1, new KeyValuePair<string, object?>("customer.tier", request.CustomerTier));

            return Result<Order>.Success(order);
        }
        catch (Exception ex)
        {
            activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
            activity?.RecordException(ex);
            Telemetry.OrdersFailed.Add(1);
            throw;
        }
        finally
        {
            Telemetry.OrderProcessingDuration.Record(stopwatch.Elapsed.TotalMilliseconds);
        }
    }
}
```

### Trace Context Propagation

```csharp
// Propagate trace context across service boundaries
// HTTP clients automatically propagate W3C Trace Context headers when instrumented

// For queue messages, propagate manually
public sealed class TracedMessagePublisher : IMessagePublisher
{
    private readonly QueueClient _queueClient;

    public async Task PublishAsync<T>(T message, CancellationToken cancellationToken = default)
    {
        var envelope = new MessageEnvelope<T>
        {
            Payload = message,
            TraceId = Activity.Current?.TraceId.ToString(),
            SpanId = Activity.Current?.SpanId.ToString()
        };

        await _queueClient.SendMessageAsync(
            JsonSerializer.Serialize(envelope),
            cancellationToken: cancellationToken);
    }
}
```

---

## High-Performance Logging (Source Generators)

### Why Source-Generated Logging

The `[LoggerMessage]` attribute generates high-performance logging code at compile time, avoiding boxing, string allocations, and `params object[]` arrays on every log call. This is the recommended approach for hot paths (CA1848).

```csharp
// Define log messages as partial methods
internal static partial class LogMessages
{
    // Information level
    [LoggerMessage(Level = LogLevel.Information, Message = "Creating order for customer {CustomerId} with {ItemCount} items")]
    public static partial void OrderCreating(ILogger logger, string customerId, int itemCount);

    [LoggerMessage(Level = LogLevel.Information, Message = "Order {OrderId} created successfully. Total: {Total}")]
    public static partial void OrderCreated(ILogger logger, string orderId, decimal total);

    [LoggerMessage(Level = LogLevel.Information, Message = "User {UserId} deactivated by {DeactivatedBy}")]
    public static partial void UserDeactivated(ILogger logger, string userId, string deactivatedBy);

    // Warning level
    [LoggerMessage(Level = LogLevel.Warning, Message = "Order {OrderId} not found during {Operation}")]
    public static partial void OrderNotFound(ILogger logger, string orderId, string operation);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Retry attempt {Attempt} for {Operation}. Reason: {Reason}")]
    public static partial void RetryAttempt(ILogger logger, int attempt, string operation, string reason);

    // Error level
    [LoggerMessage(Level = LogLevel.Error, Message = "Failed to process order {OrderId}")]
    public static partial void OrderProcessingFailed(ILogger logger, Exception exception, string orderId);

    [LoggerMessage(Level = LogLevel.Error, Message = "External service {ServiceName} returned {StatusCode}")]
    public static partial void ExternalServiceError(ILogger logger, string serviceName, int statusCode);

    // Debug level
    [LoggerMessage(Level = LogLevel.Debug, Message = "Cache {CacheAction} for key {CacheKey}")]
    public static partial void CacheOperation(ILogger logger, string cacheAction, string cacheKey);
}

// Usage in services
public sealed class OrderService : IOrderService
{
    private readonly ILogger<OrderService> _logger;

    public async Task<Result<Order>> CreateOrderAsync(CreateOrderRequest request, CancellationToken cancellationToken)
    {
        LogMessages.OrderCreating(_logger, request.CustomerId.ToString(), request.Items.Count);

        var order = Order.Create(request.CustomerId, CalculateTotal(request.Items));
        await _repository.SaveAsync(order, cancellationToken);

        LogMessages.OrderCreated(_logger, order.Id.ToString(), order.Total.Amount);
        return Result<Order>.Success(order);
    }
}
```

### When to Use Source-Generated vs Template Logging

| Scenario | Approach |
|----------|----------|
| Hot paths (called >100/sec) | `[LoggerMessage]` source-generated |
| Services, handlers (moderate traffic) | `[LoggerMessage]` source-generated (preferred) |
| One-off startup/shutdown messages | Message templates (acceptable) |
| Tests | Message templates (simplicity) |

---

## Feature Flags & Feature Management

### Azure App Configuration Feature Management

```csharp
// Registration
services.AddAzureAppConfiguration();
services.AddFeatureManagement()
    .AddFeatureFilter<PercentageFilter>()
    .AddFeatureFilter<TimeWindowFilter>()
    .AddFeatureFilter<TargetingFilter>();

// Configure Azure App Configuration
builder.Configuration.AddAzureAppConfiguration(options =>
{
    options.Connect(configuration["AppConfig:ConnectionString"])
        .UseFeatureFlags(featureFlags =>
        {
            featureFlags.CacheExpirationInterval = TimeSpan.FromMinutes(5);
        });
});
```

### Feature Flag Definition

```csharp
// Centralized feature flag names (avoid magic strings)
public static class FeatureFlags
{
    public const string NewOrderWorkflow = "NewOrderWorkflow";
    public const string BulkOperations = "BulkOperations";
    public const string EnhancedNotifications = "EnhancedNotifications";
    public const string V2Api = "V2Api";
}
```

### Usage in Services

```csharp
public sealed class OrderService : IOrderService
{
    private readonly IFeatureManager _featureManager;
    private readonly IOrderRepository _repository;
    private readonly ILogger<OrderService> _logger;

    public OrderService(
        IFeatureManager featureManager,
        IOrderRepository repository,
        ILogger<OrderService> logger)
    {
        _featureManager = featureManager;
        _repository = repository;
        _logger = logger;
    }

    public async Task<Result<Order>> CreateOrderAsync(CreateOrderRequest request, CancellationToken cancellationToken)
    {
        if (await _featureManager.IsEnabledAsync(FeatureFlags.NewOrderWorkflow))
        {
            _logger.LogInformation("Using new order workflow for customer {CustomerId}", request.CustomerId);
            return await CreateOrderV2Async(request, cancellationToken);
        }

        return await CreateOrderV1Async(request, cancellationToken);
    }
}

// Feature flag in Azure Functions
[Function("CreateOrderV2")]
public async Task<HttpResponseData> CreateOrderV2Async(
    [HttpTrigger(AuthorizationLevel.Function, "post", Route = "v2/orders")] HttpRequestData req,
    CancellationToken cancellationToken)
{
    if (!await _featureManager.IsEnabledAsync(FeatureFlags.V2Api))
    {
        return req.CreateResponse(HttpStatusCode.NotFound);
    }

    // V2 implementation...
}
```

### Testing with Feature Flags

```csharp
// In tests, control feature flags via mock
[Fact]
public async Task CreateOrder_NewWorkflowEnabled_UsesV2Logic()
{
    // Arrange
    _featureManagerMock.Setup(x => x.IsEnabledAsync(FeatureFlags.NewOrderWorkflow))
        .ReturnsAsync(true);

    // Act
    var result = await _sut.CreateOrderAsync(request, CancellationToken.None);

    // Assert — verify V2 behavior
}
```

---

## API Versioning

### Versioning Strategy

Use **URL path versioning** for Azure Functions and **header/query versioning** for ASP.NET APIs.

```csharp
// URL Path Versioning (Azure Functions)
// Route: /api/v1/orders, /api/v2/orders

public sealed class OrderFunctionsV1
{
    [Function("CreateOrder_V1")]
    public async Task<HttpResponseData> CreateOrderAsync(
        [HttpTrigger(AuthorizationLevel.Function, "post", Route = "v1/orders")] HttpRequestData req,
        CancellationToken cancellationToken)
    {
        // V1 implementation
    }
}

public sealed class OrderFunctionsV2
{
    [Function("CreateOrder_V2")]
    public async Task<HttpResponseData> CreateOrderAsync(
        [HttpTrigger(AuthorizationLevel.Function, "post", Route = "v2/orders")] HttpRequestData req,
        CancellationToken cancellationToken)
    {
        // V2 implementation with enhanced response
    }
}
```

### ASP.NET API Versioning

```csharp
// Registration
services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new ApiVersion(1, 0);
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.ReportApiVersions = true;
    options.ApiVersionReader = ApiVersionReader.Combine(
        new UrlSegmentApiVersionReader(),
        new HeaderApiVersionReader("X-Api-Version"));
})
.AddApiExplorer(options =>
{
    options.GroupNameFormat = "'v'VVV";
    options.SubstituteApiVersionInUrl = true;
});

// Controller versioning
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/orders")]
public sealed class OrdersV1Controller : ControllerBase { }

[ApiVersion("2.0")]
[Route("api/v{version:apiVersion}/orders")]
public sealed class OrdersV2Controller : ControllerBase { }
```

### Versioning Rules

| Rule | Description |
|------|-------------|
| Never break existing versions | Add new fields, don't rename/remove |
| Deprecate before removing | Mark deprecated, give migration timeline |
| Version in response headers | `api-supported-versions: 1.0, 2.0` |
| Changelog per version | Document what changed between versions |
| Default to latest stable | New clients get the latest non-deprecated version |

---

## Architecture Testing & Fitness Functions

### NetArchTest — Enforce Layer Dependencies

```csharp
// Architecture unit tests ensure no one accidentally violates layer rules
[Trait("Category", "Architecture")]
public sealed class ArchitectureTests
{
    private static readonly Assembly DomainAssembly = typeof(Order).Assembly;
    private static readonly Assembly ApplicationAssembly = typeof(IOrderService).Assembly;
    private static readonly Assembly InfrastructureAssembly = typeof(CosmosOrderRepository).Assembly;
    private static readonly Assembly BusinessLogicAssembly = typeof(OrderWorkflow).Assembly;
    private static readonly Assembly PresentationAssembly = typeof(OrderFunctions).Assembly;

    [Fact]
    public void Domain_ShouldNotReference_Application()
    {
        var result = Types.InAssembly(DomainAssembly)
            .ShouldNot()
            .HaveDependencyOn(ApplicationAssembly.GetName().Name)
            .GetResult();

        result.IsSuccessful.ShouldBeTrue(result.FailingTypeNames?.FirstOrDefault());
    }

    [Fact]
    public void Domain_ShouldNotReference_Infrastructure()
    {
        var result = Types.InAssembly(DomainAssembly)
            .ShouldNot()
            .HaveDependencyOn(InfrastructureAssembly.GetName().Name)
            .GetResult();

        result.IsSuccessful.ShouldBeTrue();
    }

    [Fact]
    public void Domain_ShouldNotReference_AnyExternalPackage()
    {
        var result = Types.InAssembly(DomainAssembly)
            .ShouldNot()
            .HaveDependencyOnAny(
                "Microsoft.Extensions",
                "Microsoft.Azure",
                "Newtonsoft",
                "FluentValidation")
            .GetResult();

        result.IsSuccessful.ShouldBeTrue();
    }

    [Fact]
    public void Application_ShouldNotReference_Infrastructure()
    {
        var result = Types.InAssembly(ApplicationAssembly)
            .ShouldNot()
            .HaveDependencyOn(InfrastructureAssembly.GetName().Name)
            .GetResult();

        result.IsSuccessful.ShouldBeTrue();
    }

    [Fact]
    public void Application_ShouldNotReference_Presentation()
    {
        var result = Types.InAssembly(ApplicationAssembly)
            .ShouldNot()
            .HaveDependencyOn(PresentationAssembly.GetName().Name)
            .GetResult();

        result.IsSuccessful.ShouldBeTrue();
    }

    [Fact]
    public void BusinessLogic_ShouldNotReference_Infrastructure()
    {
        var result = Types.InAssembly(BusinessLogicAssembly)
            .ShouldNot()
            .HaveDependencyOn(InfrastructureAssembly.GetName().Name)
            .GetResult();

        result.IsSuccessful.ShouldBeTrue();
    }

    [Fact]
    public void BusinessLogic_ShouldNotReference_Presentation()
    {
        var result = Types.InAssembly(BusinessLogicAssembly)
            .ShouldNot()
            .HaveDependencyOn(PresentationAssembly.GetName().Name)
            .GetResult();

        result.IsSuccessful.ShouldBeTrue();
    }

    [Fact]
    public void Infrastructure_ShouldNotReference_Presentation()
    {
        var result = Types.InAssembly(InfrastructureAssembly)
            .ShouldNot()
            .HaveDependencyOn(PresentationAssembly.GetName().Name)
            .GetResult();

        result.IsSuccessful.ShouldBeTrue();
    }
}
```

### Naming Convention Tests

```csharp
[Trait("Category", "Architecture")]
public sealed class NamingConventionTests
{
    [Fact]
    public void Interfaces_ShouldStartWith_I()
    {
        var result = Types.InAssembly(typeof(IOrderService).Assembly)
            .That().AreInterfaces()
            .Should().HaveNameStartingWith("I")
            .GetResult();

        result.IsSuccessful.ShouldBeTrue();
    }

    [Fact]
    public void AsyncMethods_ShouldEndWith_Async()
    {
        var types = Types.InAssembly(typeof(OrderService).Assembly)
            .That().AreClasses().And().ArePublic()
            .GetTypes();

        var violations = types
            .SelectMany(t => t.GetMethods(BindingFlags.Public | BindingFlags.Instance))
            .Where(m => m.ReturnType == typeof(Task) || (m.ReturnType.IsGenericType && m.ReturnType.GetGenericTypeDefinition() == typeof(Task<>)))
            .Where(m => !m.Name.EndsWith("Async"))
            .Select(m => $"{m.DeclaringType!.Name}.{m.Name}")
            .ToList();

        violations.ShouldBeEmpty($"Methods returning Task should end with 'Async': {string.Join(", ", violations)}");
    }

    [Fact]
    public void Services_ShouldBeSealed()
    {
        var result = Types.InAssembly(typeof(OrderService).Assembly)
            .That().HaveNameEndingWith("Service")
            .And().AreClasses()
            .Should().BeSealed()
            .GetResult();

        result.IsSuccessful.ShouldBeTrue();
    }

    [Fact]
    public void Repositories_ShouldBeInternal()
    {
        var result = Types.InAssembly(typeof(CosmosOrderRepository).Assembly)
            .That().HaveNameEndingWith("Repository")
            .And().AreClasses()
            .Should().NotBePublic()
            .GetResult();

        result.IsSuccessful.ShouldBeTrue();
    }
}
```

---

## Integration Testing with Testcontainers

### Why Testcontainers

Testcontainers provides disposable, lightweight containers for integration tests. No shared test databases, no environment conflicts, fully isolated per test class.

```csharp
// Base class for integration tests using Cosmos DB emulator
public abstract class CosmosIntegrationTestBase : IAsyncLifetime
{
    private readonly CosmosDbContainer _cosmosContainer;
    protected CosmosClient CosmosClient { get; private set; } = null!;
    protected Container Container { get; private set; } = null!;

    protected CosmosIntegrationTestBase()
    {
        _cosmosContainer = new CosmosDbBuilder()
            .WithImage("mcr.microsoft.com/cosmosdb/linux/azure-cosmos-emulator:latest")
            .Build();
    }

    public async Task InitializeAsync()
    {
        await _cosmosContainer.StartAsync();

        CosmosClient = new CosmosClient(
            _cosmosContainer.GetConnectionString(),
            new CosmosClientOptions { HttpClientFactory = () => _cosmosContainer.HttpClient });

        var database = await CosmosClient.CreateDatabaseIfNotExistsAsync("TestDb");
        Container = await database.Database.CreateContainerIfNotExistsAsync("TestContainer", "/partitionKey");
    }

    public async Task DisposeAsync()
    {
        CosmosClient?.Dispose();
        await _cosmosContainer.DisposeAsync();
    }
}

// Integration test using real Cosmos DB
[Trait("Category", "Integration")]
public sealed class CosmosOrderRepositoryTests : CosmosIntegrationTestBase
{
    [Fact]
    public async Task SaveAndRetrieve_Order_RoundTripsCorrectly()
    {
        // Arrange
        var repository = new CosmosOrderRepository(CosmosClient, NullLogger<CosmosOrderRepository>.Instance);
        var order = new OrderBuilder().WithId(OrderId.New()).Build();

        // Act
        await repository.SaveAsync(order);
        var retrieved = await repository.GetByIdAsync(order.Id);

        // Assert
        retrieved.ShouldNotBeNull();
        retrieved.Id.ShouldBe(order.Id);
        retrieved.Status.ShouldBe(order.Status);
    }
}
```

### Testing with Azure Storage (Azurite)

```csharp
public abstract class AzuriteIntegrationTestBase : IAsyncLifetime
{
    private readonly AzuriteContainer _azuriteContainer;
    protected BlobServiceClient BlobClient { get; private set; } = null!;
    protected QueueServiceClient QueueClient { get; private set; } = null!;
    protected TableServiceClient TableClient { get; private set; } = null!;

    protected AzuriteIntegrationTestBase()
    {
        _azuriteContainer = new AzuriteBuilder()
            .WithImage("mcr.microsoft.com/azure-storage/azurite:latest")
            .Build();
    }

    public async Task InitializeAsync()
    {
        await _azuriteContainer.StartAsync();
        var connectionString = _azuriteContainer.GetConnectionString();
        BlobClient = new BlobServiceClient(connectionString);
        QueueClient = new QueueServiceClient(connectionString);
        TableClient = new TableServiceClient(connectionString);
    }

    public async Task DisposeAsync() => await _azuriteContainer.DisposeAsync();
}
```

### WebApplicationFactory for Function Integration Tests

```csharp
// Custom test host for Azure Functions
public sealed class FunctionTestFixture : IAsyncLifetime
{
    private IHost _host = null!;
    public IServiceProvider Services => _host.Services;

    public async Task InitializeAsync()
    {
        _host = new HostBuilder()
            .ConfigureFunctionsWebApplication()
            .ConfigureServices((context, services) =>
            {
                services.AddApplication();
                services.AddBusinessLogic();
                // Replace real infrastructure with test doubles
                services.AddScoped<IOrderRepository, InMemoryOrderRepository>();
                services.AddSingleton(TimeProvider.System);
            })
            .Build();

        await _host.StartAsync();
    }

    public async Task DisposeAsync() => await _host.StopAsync();
}
```

---

## Nullable Reference Type Conventions

### Project-Wide Nullable Settings

All projects must have nullable reference types enabled in `Directory.Build.props`:

```xml
<Nullable>enable</Nullable>
```

### Nullable Annotation Rules

```csharp
// ✅ CORRECT — Clearly express nullability intent

// Return null when entity might not exist
public async Task<Order?> GetByIdAsync(string id, CancellationToken cancellationToken = default);

// Accept nullable when parameter is optional
public async Task<IReadOnlyList<Order>> SearchAsync(
    string? customerId = null,
    OrderStatus? status = null,
    CancellationToken cancellationToken = default);

// Never return null for collections — return empty
public async Task<IReadOnlyList<Order>> GetAllAsync(CancellationToken cancellationToken = default);
// Implementation: return Array.Empty<Order>(); or return [];

// Use required keyword for non-nullable init properties
public sealed record CreateOrderRequest
{
    public required string CustomerId { get; init; }
    public required IReadOnlyList<OrderItemRequest> Items { get; init; }
    public string? Notes { get; init; }  // Optional
}
```

### Null-Forgiving Operator Rules

```csharp
// ❌ AVOID — Suppressing without justification
var name = user.Name!;  // Why is this safe?

// ✅ ACCEPTABLE — Only when you've validated above
var user = await _repository.GetByIdAsync(id);
if (user is null)
    return Result<User>.NotFound("Not found");

// At this point, user is guaranteed non-null by the compiler
user.Deactivate();  // No ! needed, flow analysis handles it

// ✅ ACCEPTABLE — In test assertions after ShouldNotBeNull
var result = await _sut.GetOrderAsync(orderId);
result.Value.ShouldNotBeNull();
result.Value.Status.ShouldBe(OrderStatus.Active);  // Safe after ShouldNotBeNull
```

### Method Return Guidelines

| Scenario | Return Type | Convention |
|----------|-------------|------------|
| Entity lookup by ID | `Task<T?>` | Return null if not found |
| Collection queries | `Task<IReadOnlyList<T>>` | Return empty list, never null |
| Service operations | `Task<Result<T>>` | Use Result pattern, never null |
| Factory methods | `T` | Never return null, throw if creation fails |
| String properties | `string` / `string?` | Use `string` for required, `string?` for optional |

---

## Branching & Pull Request Strategy

### Git Branching Model

```
main ─────────────────────────────────────────────► (production releases)
  │                                        ▲
  │                                        │ merge (hotfix)
  │     stage ─────────────────────────────┼──► (staging/pre-production)
  │       │              ▲         ▲       │
  │       │              │         │       │
  │       │     feature/add-orders │       │
  │       │              │         │       │
  │       └──────────────┘         │       │
  │                         feature/fix-auth
  │                                │       │
  └────────────────────────────────────────┘
                                    hotfix/security-patch
```

### Branch Naming Convention

| Type | Pattern | Example |
|------|---------|---------|
| Feature | `feature/{ticket-id}-{description}` | `feature/142-order-cancellation` |
| Bug Fix | `fix/{ticket-id}-{description}` | `fix/203-null-ref-in-deactivate` |
| Hotfix | `hotfix/{ticket-id}-{description}` | `hotfix/210-security-patch` |
| Chore | `chore/{description}` | `chore/update-dependencies` |
| Release | `release/v{major}.{minor}.{patch}` | `release/v2.1.0` |

### Pull Request Rules

1. **Target `stage`** for features and bug fixes
2. **Target `main`** only for hotfixes
3. **One logical change per PR** — Split large features into incremental PRs
4. **PR title follows Conventional Commits** format
5. **Description includes**: What, Why, How, Testing, and Breaking Changes
6. **All CI checks must pass** before merge
7. **At least 1 approval** required (2 for infrastructure changes)
8. **Squash merge** to keep history clean

### PR Description Template

```markdown
## What
Brief description of the change.

## Why
Link to ticket/issue. Business justification.

## How
Technical approach. Key design decisions.

## Testing
- [ ] Unit tests added/updated
- [ ] Integration tests added/updated (if applicable)
- [ ] Manual testing steps (if applicable)

## Breaking Changes
None / Describe any breaking changes and migration steps.

## Checklist
- [ ] Code follows development standards (this prompt)
- [ ] Tests pass locally
- [ ] Documentation updated (if applicable)
- [ ] No secrets or PII in code
```

---

## Architecture Decision Records (ADRs)

### ADR Template

Store ADRs in `Docs/architecture/decisions/` with sequential numbering.

```markdown
# ADR-{NNN}: {Title}

## Status
Proposed | Accepted | Deprecated | Superseded by ADR-{NNN}

## Date
YYYY-MM-DD

## Context
What is the issue that we're seeing that is motivating this decision or change?

## Decision
What is the change that we're proposing and/or doing?

## Consequences

### Positive
- Benefit 1
- Benefit 2

### Negative
- Trade-off 1
- Trade-off 2

### Risks
- Risk 1 and mitigation

## Alternatives Considered

### Option A: {Name}
- Pros: ...
- Cons: ...
- Why rejected: ...

### Option B: {Name}
- Pros: ...
- Cons: ...
- Why rejected: ...

## References
- Link to relevant documentation
- Link to spike/proof of concept
```

### ADR Examples

```markdown
# ADR-001: Use HybridCache over IDistributedCache

## Status
Accepted

## Date
2024-11-15

## Context
We need a caching solution that provides both in-memory (L1) and distributed (L2) caching
with built-in stampede protection. Our current IDistributedCache approach causes cache stampedes
under high load and requires manual L1 management.

## Decision
Adopt .NET 9's HybridCache as our primary caching abstraction.

## Consequences
### Positive
- Built-in stampede protection (single-flight)
- Transparent L1+L2 layering
- Compatible with existing IDistributedCache backends (Redis)
- Simpler code — no manual cache-aside implementation

### Negative
- Requires .NET 9+ (already our target)
- Team needs to learn new API
- Existing cache code requires migration
```

### When to Write an ADR

- Choosing a new library or framework
- Changing architectural patterns (e.g., adding CQRS)
- Selecting data stores or messaging infrastructure
- Defining cross-cutting standards (serialization, logging)
- Any decision with significant trade-offs or long-term implications

---

## Rate Limiting

### .NET Rate Limiting Middleware

```csharp
// Registration
services.AddRateLimiter(options =>
{
    // Fixed window — simple per-endpoint limiting
    options.AddFixedWindowLimiter("fixed", config =>
    {
        config.PermitLimit = 100;
        config.Window = TimeSpan.FromMinutes(1);
        config.QueueLimit = 10;
        config.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
    });

    // Sliding window — smoother rate limiting
    options.AddSlidingWindowLimiter("sliding", config =>
    {
        config.PermitLimit = 100;
        config.Window = TimeSpan.FromMinutes(1);
        config.SegmentsPerWindow = 4;
    });

    // Token bucket — burst-friendly
    options.AddTokenBucketLimiter("token-bucket", config =>
    {
        config.TokenLimit = 50;
        config.ReplenishmentPeriod = TimeSpan.FromSeconds(10);
        config.TokensPerPeriod = 10;
    });

    // Concurrency — limit simultaneous requests
    options.AddConcurrencyLimiter("concurrent", config =>
    {
        config.PermitLimit = 20;
        config.QueueLimit = 5;
    });

    options.OnRejected = async (context, cancellationToken) =>
    {
        context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
        await context.HttpContext.Response.WriteAsJsonAsync(
            new { error = "Too many requests. Please retry later." },
            cancellationToken);
    };
});
```

### Rate Limiting in Azure Functions

```csharp
// For Azure Functions without ASP.NET middleware, use a custom approach
internal sealed class RateLimiterService
{
    private readonly FixedWindowRateLimiter _limiter;

    public RateLimiterService()
    {
        _limiter = new FixedWindowRateLimiter(new FixedWindowRateLimiterOptions
        {
            PermitLimit = 100,
            Window = TimeSpan.FromMinutes(1)
        });
    }

    public async Task<bool> TryAcquireAsync(CancellationToken cancellationToken = default)
    {
        using var lease = await _limiter.AcquireAsync(1, cancellationToken);
        return lease.IsAcquired;
    }
}

// Usage in function
[Function("CreateOrder")]
public async Task<HttpResponseData> CreateOrderAsync(
    [HttpTrigger(AuthorizationLevel.Function, "post", Route = "orders")] HttpRequestData req,
    CancellationToken cancellationToken)
{
    if (!await _rateLimiter.TryAcquireAsync(cancellationToken))
    {
        var response = req.CreateResponse(HttpStatusCode.TooManyRequests);
        response.Headers.Add("Retry-After", "60");
        return response;
    }

    // Normal processing...
}
```

---

## Quick Reference Card

### New Feature Checklist

```
□ Plan test cases (happy path, edge cases, errors, boundaries)
□ Write failing tests (Red)
□ Implement minimum code (Green)
□ Refactor (Blue)
□ Verify all tests pass
□ Check code review checklist
□ Update documentation if needed
□ Commit with conventional commit message
```

### File Naming

```
{ClassName}.cs                    — Production code
{ClassName}Tests.cs               — Unit tests
{ClassName}IntegrationTests.cs    — Integration tests
I{ServiceName}.cs                 — Interface
{ClassName}Extensions.cs          — Extension methods
{ClassName}Validator.cs           — FluentValidation validator
{ClassName}Builder.cs             — Test data builder
```

### Common Guard Clauses

```csharp
ArgumentNullException.ThrowIfNull(param);
ArgumentException.ThrowIfNullOrWhiteSpace(param);
ArgumentOutOfRangeException.ThrowIfNegative(param);
ArgumentOutOfRangeException.ThrowIfZero(param);
ArgumentOutOfRangeException.ThrowIfGreaterThan(param, max);
ObjectDisposedException.ThrowIf(disposed, this);
```

### Result Pattern Usage

```csharp
// Return from service
return Result<Order>.Success(order);
return Result<Order>.Failure("Order not found");

// Consume in function trigger
return await result.Match(
    onSuccess: async value => req.CreateResponse(HttpStatusCode.OK),
    onFailure: async error => req.CreateResponse(HttpStatusCode.UnprocessableEntity));
```

### Logging Templates

```csharp
_logger.LogInformation("Starting {Operation} for {EntityType} {EntityId}", operation, type, id);
_logger.LogWarning("{EntityType} {EntityId} not found during {Operation}", type, id, operation);
_logger.LogError(ex, "Failed {Operation} for {EntityType} {EntityId}", operation, type, id);
```

---

## Additional Resources

- [Clean Architecture — Robert C. Martin](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html)
- [Microsoft .NET Architecture Guides](https://dotnet.microsoft.com/learn/dotnet/architecture-guides)
- [Azure Functions Developer Guide](https://learn.microsoft.com/en-us/azure/azure-functions/functions-reference)
- [Polly Resilience Library](https://github.com/App-vNext/Polly)
- [FluentValidation Documentation](https://docs.fluentvalidation.net/)
- [OWASP .NET Security Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/DotNet_Security_Cheat_Sheet.html)
- [Azure Well-Architected Framework](https://learn.microsoft.com/en-us/azure/well-architected/)
- [12-Factor App Methodology](https://12factor.net/)
- [Conventional Commits](https://www.conventionalcommits.org/)
- [Microsoft Logging Best Practices](https://learn.microsoft.com/en-us/dotnet/core/extensions/logging)

---

## Companion Prompts

| Prompt | Purpose | Location |
|--------|---------|----------|
| [Documentation Prompt](documentation.prompt.md) | Arc42/C4 architecture documentation generation | `.github/prompts/documentation.prompt.md` |
| [Unit Tests Prompt](unit-tests.prompt.md) | xUnit/Moq/Shouldly test generation standards | `.github/prompts/unit-tests.prompt.md` |
| **Development Prompt** (this file) | TDD workflow, SOLID, Clean Architecture, enterprise standards | `.github/prompts/development.prompt.md` |

---

<p align="center">
  <sub>🏗️ This is a living document. Update it as your engineering practices evolve.</sub>
</p>
