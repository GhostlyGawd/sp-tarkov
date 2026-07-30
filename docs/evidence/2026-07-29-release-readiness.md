# Conflict Forecast 0.1.0 release readiness

- Date: 2026-07-29
- Source repository: `GhostlyGawd/sp-tarkov`
- Version: `0.1.0`
- Release type: GitHub prerelease
- Target: stable SPT `4.0.x`
- Reference packages: SPT `4.0.13`

## Approved release boundary

The owner approved manual publication of the `0.1.0` prerelease. The approval does not change the
repository license, visibility, settings, topics, homepage, social preview, or the decision to use
user reports instead of maintainer gameplay testing.

The release tag must target the exact `main` commit that passes the release build and GitHub CI.
The release must contain these assets:

- `ConflictForecast-0.1.0.zip`
- `ConflictForecast-0.1.0.sha256`

The archive must contain one top-level `ConflictForecast` directory. That directory must contain
only `ConflictForecast.dll` and `config.json`. The checksum file must contain the SHA-256 of the
archive.

## Verification boundary

The release gate consists of:

1. Locked dependency restore.
2. Release build with no warnings or errors.
3. Complete automated test suite.
4. Formatting verification.
5. Privacy and persistence source-boundary checks.
6. Exact two-file build output.
7. Archive path and content inspection.
8. SHA-256 verification before upload.
9. Download of the published assets followed by checksum and clean-extraction verification.

Live SPT gameplay validation is not a release gate. Compatibility with SPT installations and other
mods remains unverified until users provide reviewed reports.

## Alignment review

- Required conflict: none identified.
- Recommended gap: live SPT and other-mod compatibility evidence remains unavailable by design.
- Implementation-defined omission: none identified.
- Documentation-only drift: release-status and install instructions are reconciled in the same
  change as this evidence.
- Reviewed and unaffected: configuration, commands, privacy boundaries, rollback behavior, SPT
  package target, repository license, GitHub settings, and the unused staging directory do not
  change.

Completion state: `post-merge-pending`. Release publication and published-asset verification are
external gates. The evidence destination for closeout is a new dated Markdown release receipt, and
the terminal action is `keep-open`.
