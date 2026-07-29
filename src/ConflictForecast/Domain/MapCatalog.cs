using SPTarkov.Server.Core.Models.Eft.Common;
using SPTarkov.Server.Core.Models.Spt.Server;

namespace ConflictForecast.Domain;

public static class MapCatalog
{
    private static readonly IReadOnlyDictionary<string, string[]> MapLocationKeys =
        new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
        {
            ["Customs"] = ["Bigmap"],
            ["Factory"] = ["Factory4Day", "Factory4Night"],
            ["GroundZero"] = ["Sandbox", "SandboxHigh"],
            ["Interchange"] = ["Interchange"],
            ["Labs"] = ["Laboratory"],
            ["Lighthouse"] = ["Lighthouse"],
            ["Reserve"] = ["RezervBase"],
            ["Shoreline"] = ["Shoreline"],
            ["Streets"] = ["TarkovStreets"],
            ["Woods"] = ["Woods"],
        };

    public static IReadOnlyCollection<string> SupportedMapIds { get; } = MapLocationKeys.Keys.ToArray();

    public static string Canonicalize(string? mapId)
    {
        if (string.IsNullOrWhiteSpace(mapId))
        {
            throw new InvalidDataException("eligibleMaps cannot contain an empty map identifier.");
        }

        var canonical = MapLocationKeys.Keys.FirstOrDefault(
            candidate => string.Equals(candidate, mapId.Trim(), StringComparison.OrdinalIgnoreCase)
        );

        return canonical ?? throw new InvalidDataException(
            $"Unsupported map '{mapId}'. Supported maps: {string.Join(", ", MapLocationKeys.Keys.Order(StringComparer.Ordinal))}."
        );
    }

    public static IReadOnlyList<string> GetLocationKeys(string mapId)
    {
        return MapLocationKeys[Canonicalize(mapId)];
    }

    public static IReadOnlyList<Location> Resolve(Locations locations, string mapId)
    {
        return Canonicalize(mapId) switch
        {
            "Customs" => [locations.Bigmap],
            "Factory" => [locations.Factory4Day, locations.Factory4Night],
            "GroundZero" => [locations.Sandbox, locations.SandboxHigh],
            "Interchange" => [locations.Interchange],
            "Labs" => [locations.Laboratory],
            "Lighthouse" => [locations.Lighthouse],
            "Reserve" => [locations.RezervBase],
            "Shoreline" => [locations.Shoreline],
            "Streets" => [locations.TarkovStreets],
            "Woods" => [locations.Woods],
            _ => throw new InvalidOperationException("The canonical map identifier has no location mapping."),
        };
    }
}
