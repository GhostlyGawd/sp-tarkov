# Support and feedback

Conflict Forecast uses user reports to find live SPT compatibility problems. Maintainers run
deterministic build, test, privacy, and packaging checks. Users supply optional live behavior
evidence after installation.

## Create a diagnostic report

1. Reproduce the problem when practical.
2. Send `spt hotzone report` to the Commando bot.
3. Open this mod's `reports` folder.
4. Review the generated JSON file.
5. Open a Conflict Forecast bug report and attach the file.
6. Describe the smallest reproduction sequence, expected behavior, and actual behavior.

The report contains Conflict Forecast state, sanitized configuration, the SPT version, and bounded
server-mod identifiers and versions. It does not contain raw configuration seeds, profiles,
session identifiers, inventory, usernames, filesystem paths, IP addresses, full logs, or game
assets.

The mod creates a report only after the command. It never uploads a report. Delete reports at any
time with the file manager while the SPT server is stopped.

## Report-command failure

Use the same bug-report form if the command fails. Select `The report command failed` and provide
the short error shown by the bot. Do not attach a complete server log. Include only the smallest
sanitized excerpt requested by a maintainer.

## Security reports

Follow [SECURITY.md](SECURITY.md) for suspected security or privacy problems.
