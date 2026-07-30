# Conflict Forecast implementation workpad

Active outcome: deliver the approved `0.1.0` server-only daily hot-zone milestone for stable SPT
4.0.x with a one-command, sanitized user-feedback workflow. Client UI, permanent rewards,
maintainer gameplay testing, telemetry, SPT 4.1 prereleases, release automation, and portfolio
classification remain deferred. Manual `0.1.0` prerelease publication is approved.

| Contract item | Normative level | Implementation | Test | Docs/example | Status |
|---|---|---|---|---|---|
| Validated configuration before mutation | Required | `ConfigLoader`, `ForecastConfigValidator` | `ForecastConfigValidatorTests` | README, project specification | Verified locally |
| Deterministic daily rotation | Required | `ForecastSelector` | `ForecastSelectorTests` | Project specification | Verified locally |
| Canonical map mapping | Required | `MapCatalog` | `MapCatalogTests` | README, project specification | Verified locally |
| Bounded location mutation | Required | `ForecastApplicator` | `ForecastApplicatorTests` | README, project specification | Verified locally |
| Atomic rollback | Required | `ForecastApplicator` snapshots | Rollback and non-finite tests | Security policy, project specification | Verified locally |
| Process-local forecast state and status command | Required | `ForecastState`, `HotZoneCommand`, formatter | Formatter and parser tests | README, architecture | Verified locally |
| Explicit-only report creation | Required | `HotZoneCommand`, `FeedbackReportService` | Parser and writer tests | README, support guide | Verified locally |
| Versioned sanitized report | Required | Report factory, models, configuration snapshot | Factory and snapshot tests | Project specification, support guide | Verified locally |
| Bounded third-party metadata | Required | Report factory | Sorting, truncation, malformed-token, and size tests | Project specification, security policy | Verified locally |
| Contained atomic report write | Required | Report writer | Collision, oversized-output, symlink, and cleanup tests | Architecture, security policy | Verified locally |
| No profile, network, telemetry, or background writes | Required | No such dependencies or calls | Source-boundary review and CI check | README, security policy | Verified locally |
| SPT 4.0.13 build | Required | Pinned package references | Locked release build | README | Verified locally |
| User-led live feedback | Operational observation | Report file and issue template | Deterministic fallback coverage | Support guide, issue template | Begins after publication; not an engineering gate |
| Manual prerelease package | Owner-approved operation | Top-level `ConflictForecast` directory with two release files | Archive layout, checksum, and clean extraction checks | README, release-readiness evidence | Approved; publication pending |
| GitHub discoverability settings | Recommended | Not changed | Not applicable | README uses natural product terms | Reviewed; settings require separate authorization |
| Repository licensing | Owner decision | `UNLICENSED` metadata | Build inspection | README | Reviewed; no license change authorized |

Completion state: `self-contained`. The full deterministic validation matrix passed. User gameplay
feedback is a post-release operational input, not a release gate. The evidence destination is
`docs/evidence/2026-07-29-release-readiness.md`. Release publication is the external gate and the
terminal action is `keep-open` until a closeout evidence change records and verifies the published
assets. The unused `D:\SPT\ConflictForecast-Dev` staging directory remains untouched.
