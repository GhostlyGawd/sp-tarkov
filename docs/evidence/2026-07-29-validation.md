# Conflict Forecast validation evidence

- Evidence date: 2026-07-29
- Scope: Conflict Forecast `0.1.0`
- Repository base: `8ea31177e6b64ab03fd35a5bbb21f1f57ac61483`
- Target: stable SPT `4.0.x`, with package references pinned to `4.0.13`
- Runtime: D-backed Ubuntu 24.04 WSL, Linux-native repository path
- SDK: .NET SDK `9.0.119`

## Deterministic validation

The following checks passed in `/home/rhenm/src/GhostlyGawd/sp-tarkov`:

- Locked restore: `dotnet restore ConflictForecast.sln --locked-mode`
- Release build: zero warnings and zero errors
- Unit tests: 22 passed, zero failed, zero skipped
- Formatting: `dotnet format ConflictForecast.sln --verify-no-changes --no-restore`
- Package resolution: all SPT packages resolved to `4.0.13`
- Package audit: no vulnerable direct or transitive packages reported by the configured NuGet source
- Configuration parse: `jq` accepted the release `config.json`
- Patch hygiene: `git diff --check`
- State-boundary review: no source calls to profile services, persistent file writes, HTTP clients,
  web requests, or sockets

The release directory contains exactly:

- `ConflictForecast.dll`: 45,568 bytes; SHA-256
  `bd7b34a6f3ce774e5f6fca7da6aa53ca4fd0173dc740b9429cc9a0f1ee3182a0`
- `config.json`: 368 bytes; SHA-256
  `2e1c88db3641e33a4708bcf70acb44b723597fc55c397bfdf8027fcdd990ce8b`

## External validation gate

Live SPT validation did not run. Bounded checks of common Windows game locations did not identify a
verified SPT 4.0.13 server path. The checks did not modify an SPT installation, game files, or a
player profile.

Do not make a live compatibility or release-readiness claim until a reviewer completes these steps:

1. Copy the release directory to `<SPT>\user\mods\ConflictForecast`.
2. Start an SPT 4.0.13 server with the default configuration.
3. Confirm that the server loads the mod without an exception.
4. Send `spt hotzone` to the Commando bot and record the active map and effect counts.
5. Start a raid on the selected map and a non-selected map, then inspect sanitized server evidence.
6. Restart the server with `enabled` set to `false` and confirm that the command reports disabled.
7. Restore the default configuration and preserve sanitized evidence in a new dated file.

The completion state is `post-merge-pending`. The terminal action is `keep-open`.

## Documentation alignment

- Required conflict: none remains. The implementation, tests, project specification, README,
  architecture, security boundary, and two-file release layout agree.
- Recommended gap: live SPT command and raid evidence are pending. GitHub discoverability settings
  were not changed because they require separate authorization.
- Implementation-defined omission: none detected during the semantic review.
- Documentation-only drift: none remains. The install guide now matches the generated release
  directory.
- Reviewed and unaffected: repository licensing, GitHub settings, portfolio classification,
  publication state, and historical evidence.

The source-graph mapper could not map the Linux-native checkout from its Windows-hosted process.
Symbol-level graph evidence is therefore unavailable. Build, test, source review, and documentation
checks supply the local evidence for this milestone.
