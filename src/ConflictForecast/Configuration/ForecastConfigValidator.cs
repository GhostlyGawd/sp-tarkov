using ConflictForecast.Domain;

namespace ConflictForecast.Configuration;

public static class ForecastConfigValidator
{
    public static ValidatedForecastConfig Validate(ForecastConfig? config)
    {
        if (config is null)
        {
            throw new InvalidDataException("Configuration content is missing.");
        }

        if (string.IsNullOrWhiteSpace(config.Seed))
        {
            throw new InvalidDataException("seed must contain at least one non-whitespace character.");
        }

        if (config.EligibleMaps is null || config.EligibleMaps.Count == 0)
        {
            throw new InvalidDataException("eligibleMaps must contain at least one supported map.");
        }

        var eligibleMaps = config
            .EligibleMaps
            .Select(MapCatalog.Canonicalize)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Order(StringComparer.Ordinal)
            .ToArray();

        ValidateMultiplier(config.BossChanceMultiplier, 1.0, 5.0, "bossChanceMultiplier");
        ValidateMultiplier(config.AirdropChanceMultiplier, 1.0, 5.0, "airdropChanceMultiplier");
        ValidateMultiplier(config.LooseLootChanceMultiplier, 1.0, 3.0, "looseLootChanceMultiplier");
        ValidateMultiplier(config.ContainerLootChanceMultiplier, 1.0, 3.0, "containerLootChanceMultiplier");

        return new ValidatedForecastConfig(
            config.Enabled,
            config.Seed.Trim(),
            eligibleMaps,
            config.BossChanceMultiplier,
            config.AirdropChanceMultiplier,
            config.LooseLootChanceMultiplier,
            config.ContainerLootChanceMultiplier
        );
    }

    private static void ValidateMultiplier(double value, double minimum, double maximum, string name)
    {
        if (!double.IsFinite(value) || value < minimum || value > maximum)
        {
            throw new InvalidDataException($"{name} must be a finite number from {minimum:0.0} through {maximum:0.0}.");
        }
    }
}
