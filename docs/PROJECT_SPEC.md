# Conflict Forecast project specification

- Contract version: `0.1.0`
- Target: stable SPT `4.0.x`
- Reference implementation: SPT `4.0.13` packages
- Status: experimental prerelease

## Purpose

Conflict Forecast creates a visible daily risk-and-opportunity choice without adding permanent
profile data, custom content, or a client plugin.

## Required behavior

1. The mod must load configuration before it changes the SPT database.
2. The configuration must contain a non-empty seed, at least one supported map, and finite
   multipliers within the documented ranges.
3. Map identifiers must be case-insensitive. Duplicate identifiers must collapse to one canonical
   identifier. Configuration order must not affect selection.
4. The seed must create a stable SHA-256 ordering of canonical eligible map identifiers.
5. The day offset from `2000-01-01` must select one map from that ordering.
6. Each eligible map must appear exactly once in each complete rotation cycle.
7. The effective date must be the SPT server's local calendar date when the mod loads.
8. The forecast must remain unchanged until the SPT server restarts.
9. `Factory` must change both day and night location records.
10. `GroundZero` must change both level-specific location records.
11. Boss chance must be multiplied and clamped to `100`.
12. Airdrop chance must be multiplied and clamped to `1`.
13. Existing loose-loot and container-loot chance values must be multiplied. Missing optional
    values must remain missing.
14. The mod must count only values whose resulting value differs from the original value.
15. The mod must capture every affected value before it starts mutation.
16. A mutation failure must restore every captured value before the failure escapes.
17. Disabled configuration must cause no database mutation.
18. The `spt hotzone` command must report active, disabled, not-initialized, and failed states.
19. The mod must not read or write player profiles, create persistent gameplay state, or make
    network requests.
20. The status form of `spt hotzone` must not create a directory or file.
21. `spt hotzone report` must create one local diagnostic report only after an explicit user
    request.
22. A report must use the validated startup configuration and must not reread changed configuration
    as though it described the applied forecast.
23. A report must not contain raw seeds, profiles, session identifiers, usernames, inventory,
    filesystem paths, IP addresses, full logs, or game assets.
24. A report must include schema version, stable report ID, UTC creation time, mod version, target
    SPT range, detected SPT version, forecast state, sanitized configuration, effect counts, and
    bounded loaded-server-mod metadata when available.
25. Loaded-server-mod metadata must be sorted, limited to 64 entries, length-bounded, and replaced
    with non-reversible fingerprints when it is not a safe identifier or version token.
26. The serialized report must not exceed 32 KiB.
27. The report writer must keep all output inside this mod's `reports` directory, reject a
    reports-directory reparse point, complete with an atomic same-directory move, and remove
    temporary files after failure.
28. Report creation failure must not terminate the SPT server and must give the user a stable error
    code.
29. The mod must not upload or automatically delete reports.

## Configuration contract

Boss and airdrop multipliers must be from `1.0` through `5.0`. Loose-loot and container-loot
multipliers must be from `1.0` through `3.0`.

Supported public map identifiers are:

- `Customs`
- `Factory`
- `GroundZero`
- `Interchange`
- `Labs`
- `Lighthouse`
- `Reserve`
- `Shoreline`
- `Streets`
- `Woods`

Labs is supported but is not in the default allowlist.

## Feedback-report contract

Report schema version `1` contains these top-level fields:

- `schemaVersion`
- `reportId`
- `createdAtUtc`
- `mod`
- `runtime`
- `configuration`
- `loadedServerModCount`
- `loadedServerModsTruncated`
- `loadedServerMods`

The report ID is the uppercase SHA-256 of the canonical diagnostic payload. It excludes the report
ID and creation time, so equivalent state produces the same identifier. The final filename contains
the UTC creation time and the first 12 report-ID characters. The user owns each report and must
review it before publication.

## Precedence and recovery

SPT owns the base location database. Conflict Forecast changes the in-memory copy after the SPT
post-database loader. Another mod that writes the same values later has precedence.

Configuration changes, disablement, and removal take effect after an SPT server restart. The
restart reloads the base database, so the mod does not need a persistent gameplay-state recovery
file. User-requested diagnostic reports remain until the user deletes them or removes the mod
folder.

## Non-goals

- Client UI or unsolicited player messages.
- Currency, experience, item, trader, quest, or profile rewards.
- Runtime rollover at midnight.
- Compatibility claims for other mods or SPT prereleases.
- Maintainer gameplay testing as a release gate.
- Automatic telemetry, crash uploads, report uploads, or background report creation.
- Automated release publication or repository-setting changes.
