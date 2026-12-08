# 11. Risks & Technical Debt

> **Last Updated:** 2026-12-06

## 11.1 Technical Risks

| Risk | Probability | Impact | Mitigation |
|------|-------------|--------|------------|
| Finnhub API rate limits | Medium | Medium | Implement caching, handle 429 responses |
| Azure Storage outage | Low | High | Health checks detect; graceful degradation |
| Data Protection key loss | Low | Medium | Keys in Blob Storage on Container Apps, `dp-keys` volume with Compose. Loss only signs everyone out |
| SDK or package upgrade breaks the build | Low | Medium | `global.json` pins the SDK feature band; Dependabot PRs go through CI into `stage` |
| Yahoo Finance chart API changes or blocks requests | Medium | Low | Used only as a fallback; benchmarks fall back to a simulated series |

## 11.2 Technical Debt

| Item | Description | Priority |
|------|-------------|----------|
| LiPi.Global empty | Project exists but has no utilities yet | Low |
| No automated deployment | CI builds and tests, and `create-release.yml` creates releases, but images are built, pushed and deployed by hand | Medium |
| Stale Docker image tag | `docker-compose.yml` still tags the image `v1`; Container Apps releases use incrementing tags set by hand | Low |
| No vault for secrets | Secrets moved to a git-ignored `secrets.json` (mounted as a Compose secret in Docker). The Finnhub key and the old login password remain in git history and must be rotated. Azure Key Vault is still an option for multi-host deployments. | Medium |
| Warnings don't fail the build | `TreatWarningsAsErrors` is `false` in `Directory.Build.props` | Low |

## 11.3 Known Issues

- Weather feature depends on external free-tier API (potential rate limits)
- No automated database migrations (Table Storage is schemaless)
