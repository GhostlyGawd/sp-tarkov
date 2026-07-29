# Feedback workflow validation evidence

- Evidence date: 2026-07-29
- Scope: Conflict Forecast `0.1.0` user-led feedback workflow
- Repository base: `8ea31177e6b64ab03fd35a5bbb21f1f57ac61483`
- Target: stable SPT `4.0.x`, with package references pinned to `4.0.13`
- Runtime: D-backed Ubuntu 24.04 WSL, Linux-native repository path
- SDK: .NET SDK `9.0.119`

## Active release decision

Maintainers do not use gameplay testing as a release gate. Local deterministic verification is the
engineering gate. Users can submit reviewed, sanitized diagnostic reports after publication.
User feedback can justify later fixes and updates, but it does not establish compatibility by
itself.

## Deterministic evidence

The following checks passed in `/home/rhenm/src/GhostlyGawd/sp-tarkov`:

- Locked restore: `dotnet restore ConflictForecast.sln --locked-mode`
- Release build: zero warnings and zero errors
- Unit tests: 39 passed, zero failed, zero skipped
- Formatting: `dotnet format ConflictForecast.sln --verify-no-changes --no-restore`
- Package audit: no vulnerable direct or transitive packages reported by the configured NuGet
  source
- Release configuration parse: `jq`
- Patch hygiene: `git diff --check`
- Privacy boundary: no source reference to HTTP clients, web requests, sockets, profile services,
  or the save server
- Persistence boundary: source file operations are isolated to `FeedbackReportWriter`
- Release layout: exactly `ConflictForecast.dll` and `config.json`

The feedback-specific tests prove these bounded invariants:

- Status, report, and invalid command forms route deterministically.
- Raw configuration seeds become SHA-256 values before process-local capture.
- Equivalent diagnostic payloads have the same report ID when creation times differ.
- Malformed third-party metadata becomes a non-reversible fingerprint.
- Loaded mod metadata is sorted, limited to 64 entries, and marked when truncated.
- Maximum allowed metadata remains below the 32 KiB report limit.
- No report directory exists before an explicit write request.
- Name collisions create distinct final files.
- Successful writes and simulated finalization failures leave no temporary file.
- Oversized output creates no reports directory.
- A reports-directory symbolic link is rejected without writing outside the mod directory.

## Release artifacts

- `ConflictForecast.dll`: 74,752 bytes; SHA-256
  `3bb0beff249f57b47b289107886232c0c62c2dcb5f5fa07fc02e0aab75a4f04b`
- `config.json`: 368 bytes; SHA-256
  `2e1c88db3641e33a4708bcf70acb44b723597fc55c397bfdf8027fcdd990ce8b`

## External and publication evidence

No maintainer gameplay test ran, by owner decision. The GitHub issue form received semantic review,
but GitHub has not parsed it because commit, push, and publication were not authorized. User reports
cannot begin until the implementation and issue form are published.

The completion state is `self-contained`. The terminal action is `human-handoff`.

## Documentation alignment

- Required conflict: none remains. The command contract, implementation, tests, README, support
  guide, project specification, security boundary, architecture, CI checks, and release layout
  agree.
- Recommended gap: GitHub's issue-form parser and the real user-feedback path remain unobserved
  until publication.
- Implementation-defined omission: none detected during semantic review.
- Documentation-only drift: corrected. Current documentation no longer treats maintainer gameplay
  testing as a release gate. Earlier dated reports remain unchanged as historical evidence.
- Reviewed and unaffected: hot-zone selection, map mappings, configured multipliers, atomic
  location rollback, SPT package target, repository license, GitHub settings, portfolio
  classification, publication state, and the unused D-backed SPT staging directory.

The source-graph mapper still could not map the Linux-native checkout from its Windows-hosted
process. Symbol-level graph evidence is unavailable. Direct source review, build evidence, and the
deterministic test matrix provide the local structural evidence for this milestone.
