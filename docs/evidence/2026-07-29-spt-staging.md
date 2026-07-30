# SPT staging evidence

- Evidence date: 2026-07-29
- Purpose: prepare a D-backed SPT development installation for Conflict Forecast
- Staging directory: `D:\SPT\ConflictForecast-Dev`
- Source: official SPT Forge installer page
- Installer URL: `https://ligma.waffle-lord.net/SPTInstaller.exe`
- Installer product version: `1.0.0+acae19cb6a8233df77004948e75d3f9ea84a7b06`
- Installer file version: `2.102`
- Installer size: 184,871,717 bytes
- Installer SHA-256:
  `AB07F1D19CA025F98D8BCBC7FE6590F673364E6C14F7A379F4F1184F3DF06A1B`
- Authenticode status: not signed

The installer came directly from the download URL linked by the official SPT Forge installer page.
The lack of an Authenticode signature is recorded as an execution risk. The installer did not run.

No legitimate Escape from Tarkov installation was found in the Battlestate Games registry keys or
the bounded common installation paths. Windows also does not currently expose `dotnet.exe`. The SPT
installer requires an installed and updated legitimate copy of EFT and checks the required Windows
.NET runtimes.

No SPT server, launcher, game files, user profile, or mod installation exists in the staging
directory yet. Live validation remains an external gate. The completion state remains
`post-merge-pending`, and the terminal action remains `keep-open`.

## Documentation alignment

- Required conflict: none. The repository still makes no live compatibility claim.
- Recommended gap: EFT and the required Windows .NET runtimes are not installed, so the official
  SPT installer and Conflict Forecast cannot run.
- Implementation-defined omission: none detected.
- Documentation-only drift: corrected in the implementation workpad, which now records the staged
  installer instead of reporting that no SPT path exists.
- Reviewed and unaffected: mod behavior, configuration, tests, architecture, security boundary,
  licensing, GitHub settings, portfolio classification, and publication state.
