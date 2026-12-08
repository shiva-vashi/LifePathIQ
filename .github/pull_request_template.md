<!-- This PR should target `stage`. -->

## What and why

<!-- What does this change, and why is it needed? Link the issue it fixes, e.g. "Fixes #12". -->

## How it was tested

<!-- Tests added or updated, and what you checked by hand. -->

## Checklist

- [ ] Builds: `dotnet build LiPi.slnx`
- [ ] Tests pass: `dotnet test LiPi.slnx`, and coverage stays at or above 80% per project
- [ ] Secrets only in `UI/LiPi.Web/secrets.json` or Container App secrets, never in `.env.*`, `launchSettings.json` or `appsettings*.json`
- [ ] New behavior has tests
- [ ] Updated the matching page in `Docs/` and bumped its **Last Updated** date
- [ ] Added an entry under `[Unreleased]` in `CHANGELOG.md`
