# Copilot Instructions

## Project Guidelines
- Git branching strategy: feature branches merge into `stage`, then `stage` merges into `main`. PRs should target `stage` (or `main` for hotfixes).
- New `.csproj` files should NOT duplicate properties defined in `Directory.Build.props` at the repo root, which includes `TargetFramework`, `ImplicitUsings`, `Nullable`, and other common properties.

## Development Standards
- Follow the development prompt at `.github/prompts/development.prompt.md` for all feature development, bug fixes, and refactoring. This includes TDD workflow (Red-Green-Refactor), Clean Architecture, SOLID principles, structured logging, and all coding conventions defined therein.
- Follow the curated ASP.NET Core instructions at `C:\Hari\Personal\git\Orgs\skills\skills\.curated\aspnet-core` for ASP.NET Core conventions, patterns, and best practices.

## Architecture Rules
- The presentation layer (UI/LiPi.Web) should not contain any business logic. All business logic belongs in the LiPi.BL project.
- Keep the UI/presentation layer dumb — no business logic in views or controllers. All logic belongs in the BL layer.
