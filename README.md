# Conflict Forecast

Conflict Forecast is an experimental server mod for SPT 4.0.x. It selects one daily hot zone and
increases that map's boss chance, airdrop chance, loose-loot chance, and container-loot chance.
The player can choose the additional risk and opportunity or raid another map.

Status: **experimental prerelease**. Version `0.1.0` targets SPT 4.0.x. Live compatibility
evidence comes from reviewed user reports; maintainers do not make a gameplay-test claim.

## Requirements

- SPT 4.0.x. Development targets stable SPT 4.0.13.
- .NET 9 SDK to build from source.
- No client plugin or other mod dependency.

## Install

Download `ConflictForecast-0.1.0.zip` from the GitHub prerelease. Extract its
`ConflictForecast` directory to:

```text
<SPT>\user\mods
```

The installed directory must contain only `ConflictForecast.dll` and `config.json`. Restart the
SPT server. Send `spt hotzone` to the Commando chat bot to see the active forecast.

## Build from source

```text
dotnet restore --locked-mode
dotnet build ConflictForecast.sln -c Release --no-restore
```

Copy the generated `src/ConflictForecast/bin/Release/ConflictForecast` directory to:

```text
<SPT>\user\mods\ConflictForecast
```

Restart the SPT server after copying the directory.

## Configuration

Edit `config.json` while the SPT server is stopped.

| Setting | Default | Valid values |
|---|---:|---|
| `enabled` | `true` | `true` or `false` |
| `seed` | `conflict-forecast-v1` | Non-empty text |
| `eligibleMaps` | Main maps except Labs | Supported map IDs listed below |
| `bossChanceMultiplier` | `1.5` | `1.0` through `5.0` |
| `airdropChanceMultiplier` | `1.5` | `1.0` through `5.0` |
| `looseLootChanceMultiplier` | `1.15` | `1.0` through `3.0` |
| `containerLootChanceMultiplier` | `1.15` | `1.0` through `3.0` |

Supported map IDs are `Customs`, `Factory`, `GroundZero`, `Interchange`, `Labs`, `Lighthouse`,
`Reserve`, `Shoreline`, `Streets`, and `Woods`. `Factory` changes both time variants.
`GroundZero` changes both level variants.

The server's local date at startup selects the forecast. A running server does not change the
forecast at midnight. Restart the server to calculate a forecast for the new date.

## Removal and compatibility

Conflict Forecast changes only SPT's in-memory location database. It does not write player profiles
or persistent gameplay state. Disable or remove the mod, then restart the server to restore base
values. The only optional persistent files are diagnostic reports created by an explicit command.

Mods that change boss, airdrop, or map-loot values can overwrite these changes or be overwritten by
them. SPT load order determines the final value. Compatibility with Fika, SVM, SAIN, SWAG/Donuts,
and loot overhauls is not verified.

## Feedback

Send `spt hotzone report` to create a sanitized JSON file in this mod's `reports` folder. Review the
file, then attach it to a Conflict Forecast bug report with the reproduction steps, expected
behavior, and actual behavior.

The command does not upload data. Reports exclude raw configuration seeds, profiles, usernames,
session identifiers, inventory, filesystem paths, IP addresses, full logs, and game assets. If the
command fails, use the bug-report form without a report file.

- [Support and feedback guide](SUPPORT.md)

## Design and safety

- [Project specification](docs/PROJECT_SPEC.md)
- [Architecture and limitations](docs/architecture.md)
- [Security policy](SECURITY.md)
- [Contribution guidance](CONTRIBUTING.md)
- [Initial implementation validation](docs/evidence/2026-07-29-validation.md)
- [Historical SPT staging evidence](docs/evidence/2026-07-29-spt-staging.md)
- [Release-readiness evidence](docs/evidence/2026-07-29-release-readiness.md)
- [Release closeout evidence](docs/evidence/2026-07-29-release-closeout.md)
- [Current feedback workflow validation](docs/evidence/2026-07-29-feedback-workflow-validation.md)

This repository has no license file. The source and mod metadata are `UNLICENSED`; no reuse
permission is granted.
