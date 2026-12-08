# GitHub Actions Workflow Authoring — comcast-wpitx

Use these conventions when creating or modifying GitHub Actions workflows in any comcast-wpitx repository.

## Reusable Workflows

- Trigger reusable workflows with `workflow_call`.
- Always reference the shared workflows from `comcast-wpitx/Shared-Workflows`:
  ```yaml
  uses: comcast-wpitx/Shared-Workflows/.github/workflows/<workflow>.yml@main
  ```
- Pin to a tag (e.g., `@v1.0.0`) in production for stability.

## Available Shared Workflows

| Workflow | Purpose |
|---|---|
| `deploy-azure-function.yml` | Multi-stage Azure Function deploy (dev → stage → prod), builds once |
| `deploy-azure-function-env.yml` | Single-environment deploy — chain with `needs` for custom pipelines |
| `dotnet-build-test-pr.yml` | .NET build, test & coverage with PR comment |
| `dotnet-build-test-push.yml` | .NET build, test & coverage for push events |
| `create-release.yml` | Tagged GitHub release with change request tracking |

## Available Composite Actions

| Action | Purpose |
|---|---|
| `actions/setup-environment` | .NET/Node setup + git variable outputs (`short-sha`, `branch-name`) |
| `actions/label-pr` | Auto-label PRs by changed file paths |

## Conventions

- **Runner labels**: Default to `ubuntu-latest` via an input with a default value.
- **Inputs & secrets**: Provide sensible defaults; mark truly required inputs with `required: true`.
- **Action versions**: Pin third-party actions to a major version tag (e.g., `actions/checkout@v4`).
- **File naming**: Use lowercase kebab-case for workflow files (e.g., `deploy-my-app.yml`).
- **Secrets**: Pass publish profiles and tokens via `secrets:` block — never hardcode.

## Deploying an Azure Function App

For the standard 3-stage pipeline (dev → stage → prod):
```yaml
uses: comcast-wpitx/Shared-Workflows/.github/workflows/deploy-azure-function.yml@main
with:
  package-path: "./Functions/MyApp.FunctionApp"
  func-app-name-var: "MY_FUNC_APP_NAME"
secrets:
  publish-profile-dev: ${{ secrets.DEV_PROFILE }}
  publish-profile-stage: ${{ secrets.STAGE_PROFILE }}
  publish-profile-prod: ${{ secrets.PROD_PROFILE }}
```

For a custom pipeline (e.g., dev → qa → stage → prod), chain `deploy-azure-function-env.yml` calls with `needs`.
