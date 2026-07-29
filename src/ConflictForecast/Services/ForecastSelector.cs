using System.Security.Cryptography;
using System.Text;

namespace ConflictForecast.Services;

public static class ForecastSelector
{
    private static readonly DateOnly Epoch = new(2000, 1, 1);

    public static string Select(DateOnly date, string seed, IReadOnlyCollection<string> eligibleMaps)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(seed);
        ArgumentNullException.ThrowIfNull(eligibleMaps);

        if (eligibleMaps.Count == 0)
        {
            throw new ArgumentException("At least one eligible map is required.", nameof(eligibleMaps));
        }

        var orderedMaps = eligibleMaps
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Select(mapId => new
            {
                MapId = mapId,
                Hash = Convert.ToHexString(
                    SHA256.HashData(Encoding.UTF8.GetBytes($"{seed}\u001f{mapId}"))
                ),
            })
            .OrderBy(item => item.Hash, StringComparer.Ordinal)
            .ThenBy(item => item.MapId, StringComparer.Ordinal)
            .Select(item => item.MapId)
            .ToArray();

        var dayOffset = date.DayNumber - Epoch.DayNumber;
        var index = ((dayOffset % orderedMaps.Length) + orderedMaps.Length) % orderedMaps.Length;

        return orderedMaps[index];
    }
}
