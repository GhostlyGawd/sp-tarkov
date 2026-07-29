# Security and privacy

## Supported state

Conflict Forecast has no released version. Security reports currently apply to the `main` branch.

## Data boundary

The mod reads its local `config.json`, loaded server-mod metadata, the SPT version, and SPT's
in-memory location database. It does not require credentials, make network requests, collect
telemetry, or intentionally read or write player profiles. It does not include Escape from Tarkov
or SPT assets.

Invalid configuration stops initialization before mutation. A mutation failure restores all values
captured by the mod before it reports failure.

`spt hotzone report` is the only operation that writes a persistent file. It writes one bounded,
sanitized JSON report inside this mod's `reports` directory. It rejects a reports-directory
reparse point, uses an atomic same-directory move, and removes temporary files after a failure. The
mod never uploads or automatically deletes reports.

## Reporting

Report a suspected vulnerability through a GitHub issue only when the report contains no secret,
profile, or personal data. Do not publish credentials, private paths, proprietary game files, or
full SPT logs. Use a minimal sanitized reproduction.
