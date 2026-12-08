# Git Branching & Pull Request Process — comcast-wpitx

Follow this branching strategy and PR process in all comcast-wpitx repositories.

## Branching Strategy

```
feature/* ──► stage ──► main
hotfix/*  ──────────────► main
```

- **feature branches**: Created from `stage`, merged back into `stage` via PR.
- **stage**: Integration branch for testing and validation.
- **main**: Production-ready code only. Receives merges from `stage` (or hotfixes directly).
- **hotfix branches**: Created from `main` for urgent fixes, merged directly into `main`.

## Creating a Branch

```bash
git checkout stage
git pull origin stage
git checkout -b feature/your-feature-name
```

## Pull Request Checklist

1. **Target branch**: `stage` for features, `main` for hotfixes only.
2. **Description**: Clear summary of what changed and why.
3. **Tests**: All existing tests pass. New tests added for new functionality.
4. **Code coverage**: Aim for high coverage on new code (PR builds report automatically).
5. **Documentation**: Update README, CHANGELOG, or Docs if applicable.
6. **Changelog**: Add an entry under `[Unreleased]` in `CHANGELOG.md`.
7. **Review**: At least one team member must approve before merge.

## Commit Messages

- Use clear, descriptive commit messages.
- Reference issue numbers where applicable (e.g., `fix: resolve timeout in group sync (#42)`).

## Releases

1. Validate changes on `stage`.
2. Open a PR from `stage` → `main`.
3. After merge, tag `main` with a semantic version (e.g., `v1.2.0`).
4. Create a GitHub release with release notes.
