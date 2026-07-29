using System.Text.RegularExpressions;

namespace ConflictForecast.Commands;

public enum HotZoneCommandAction
{
    Invalid,
    Status,
    Report,
}

public static partial class HotZoneCommandParser
{
    public static HotZoneCommandAction Parse(string? commandText)
    {
        if (commandText is null)
        {
            return HotZoneCommandAction.Invalid;
        }

        var match = HotZoneCommandRegex().Match(commandText);
        if (!match.Success)
        {
            return HotZoneCommandAction.Invalid;
        }

        return match.Groups["action"].Success ? HotZoneCommandAction.Report : HotZoneCommandAction.Status;
    }

    [GeneratedRegex(
        @"^\s*spt\s+hotzone(?:\s+(?<action>report))?\s*$",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant
    )]
    private static partial Regex HotZoneCommandRegex();
}
