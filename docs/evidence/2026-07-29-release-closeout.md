# Conflict Forecast 0.1.0 release closeout

- Local date: 2026-07-29
- Published at: `2026-07-30T01:01:54Z`
- Release: [Conflict Forecast 0.1.0](https://github.com/GhostlyGawd/sp-tarkov/releases/tag/v0.1.0)
- Tag: `v0.1.0`
- Tagged commit: `749ed7c083d7a209b8f544bfeb22ac2123111a61`
- Release state: prerelease, not draft

## Integration evidence

- Release-readiness pull request: [#2](https://github.com/GhostlyGawd/sp-tarkov/pull/2)
- Pull-request CI: [run 30504177111](https://github.com/GhostlyGawd/sp-tarkov/actions/runs/30504177111)
- Pull-request job: [build-and-test 90750215537](https://github.com/GhostlyGawd/sp-tarkov/actions/runs/30504177111/job/90750215537)
- Merged-main CI: [run 30504221306](https://github.com/GhostlyGawd/sp-tarkov/actions/runs/30504221306)
- Merged-main job: [build-and-test 90750349736](https://github.com/GhostlyGawd/sp-tarkov/actions/runs/30504221306/job/90750349736)

Both runs completed successfully. The tagged commit is the exact merged `main` commit tested by the
push-triggered run.

## Published assets

| Asset | Size | Verification |
|---|---:|---|
| `ConflictForecast-0.1.0.zip` | 31,041 bytes | SHA-256 and clean extraction passed |
| `ConflictForecast-0.1.0.sha256` | 93 bytes | Downloaded content matched the local checksum file |

Archive SHA-256:

```text
e1dc09222d53ec6591c68d43b2d6d9fcf6b03295043f6ae2371750831ef2c17d
```

The published assets were downloaded through GitHub after publication. The checksum passed. The
downloaded archive passed ZIP integrity testing and contained exactly:

```text
ConflictForecast/ConflictForecast.dll
ConflictForecast/config.json
```

Both extracted files were byte-identical to the locally validated Release build. GitHub reported
the expected tag, target commit, prerelease state, draft state, asset names, and asset sizes.

## Acceptance boundary

The locked restore, Release build, 39 automated tests, formatting, privacy and persistence checks,
exact build layout, archive inspection, checksum, publication, remote download, and clean extraction
gates completed successfully. Live SPT gameplay and other-mod compatibility remain user-feedback
inputs and are not release gates.

## Alignment closeout

- Required conflict: none identified.
- Recommended gap: GitHub Actions reports a non-blocking Node.js 20 metadata deprecation warning
  for `actions/checkout@v4` and `actions/setup-dotnet@v4`. The jobs run on Node.js 24 and pass.
- Implementation-defined omission: none identified.
- Documentation-only drift: none remains after the release-status and closeout changes.
- Reviewed and unaffected: mod behavior, configuration, commands, privacy boundaries, rollback,
  SPT package target, repository license, GitHub settings, and the unused staging directory did not
  change.

Completion state: `closeout`. All named release gates are complete. The remaining acceptance action
is merge of this closeout evidence followed by passing merged-main CI. User feedback is the next
operational input, not an open engineering gate.
