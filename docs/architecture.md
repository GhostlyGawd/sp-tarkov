# Architecture and limitations

```mermaid
flowchart LR
    C[config.json] --> V[Config loader and validator]
    D[Server local date] --> S[Deterministic selector]
    V --> S
    S --> M[Map catalog]
    M --> A[Atomic location applicator]
    DB[(SPT in-memory location database)] --> A
    A --> R[Forecast state]
    R --> L[SPT server log]
    R --> Q[spt hotzone command]
    Q --> F[Sanitized report factory]
    F --> J[Local JSON report]
    J --> U[User-reviewed issue attachment]
```

Text fallback: configuration and the server date enter the selector. The selector chooses a public
map ID. The map catalog resolves one or two SPT location records. The applicator snapshots and
changes those in-memory records. The resulting state supplies the server log and Commando response.
Only the report form of the command sends the process-local state through the sanitizer and atomic
writer. The user reviews and attaches the local JSON report; the mod has no upload path.

The diagram is repository-authored documentation derived from the `0.1.0` implementation contract.
It was created on 2026-07-29 and contains no game assets or third-party artwork.

## Component boundaries

- Configuration validation has no SPT database side effects.
- Selection is a pure function of date, seed, and canonical map IDs.
- The map catalog owns the public-to-SPT identifier mapping.
- The applicator owns snapshots, mutation, clamping, counts, and rollback.
- Forecast state is process-local and immutable to readers.
- The status command formats state but does not change it.
- The report command owns the only user-triggered persistent output.
- The report factory owns schema, sanitization, stable IDs, metadata bounds, and the size limit.
- The report writer owns path containment, reparse-point rejection, atomic completion, and
  temporary-file cleanup.
- GitHub receives a report only through a separate user attachment action.

## Limitations

- The server must restart after midnight to calculate the next forecast.
- Some maps have no applicable boss or airdrop data. The mod skips absent values.
- The mod changes spawn and loot chance values, not guaranteed raid outcomes.
- Another mod can overwrite the same in-memory fields because SPT mod load order is authoritative.
- Live SPT and other-mod compatibility evidence comes from reviewed user reports after release.
- Maintainers do not use gameplay testing as a release gate.
