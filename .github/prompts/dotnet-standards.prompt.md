# .NET Coding Standards — LifePathIQ

Apply these conventions when writing or reviewing .NET code in any LifePathIQ repository.

## Project & Naming

- Project names use the `LiPi.*` prefix (e.g., `LiPi.SomeAction.FunctionApp`, `LiPi.Core`).
- Interfaces use the `I` prefix (e.g., `ISomeAction`, `ISomeQueryClient`).
- Use PascalCase for public members, camelCase for private fields with `_` prefix.

## Dependency Injection

- Register all services as **Singleton** unless there is a documented reason otherwise.

## Serialization

- Use **Newtonsoft.Json** (`JsonConvert`) for all serialization/deserialization — not `System.Text.Json`.

## Logging

- Use `AppLogHelper.LogCustomInfo` and `AppLogHelper.LogCustomError` — not `ILogger` directly.
- Always include the `trackingId` in log messages.

## Error Handling

- Catch exceptions, log them with a tracking ID via `AppLogHelper.LogCustomError`, and add the error to the `Errors` list.
- Never swallow exceptions silently.

## Tracking

- Every operation must generate a `trackingId` (GUID) and propagate it through all downstream calls and log entries.

## Azure Functions

- Function apps live under `Functions/` (e.g., `Functions/LiPi.SomeAction.FunctionApp`).
- Use isolated worker model with .NET 10.
- Trigger-specific configuration goes in `local.settings.json` (dev) and app settings (deployed).
