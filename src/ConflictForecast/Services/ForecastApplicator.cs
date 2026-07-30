using ConflictForecast.Configuration;
using ConflictForecast.Domain;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.Models.Eft.Common;

namespace ConflictForecast.Services;

[Injectable]
public class ForecastApplicator
{
    public AppliedEffectCounts Apply(IReadOnlyList<Location> locations, ValidatedForecastConfig config)
    {
        ArgumentNullException.ThrowIfNull(locations);
        ArgumentNullException.ThrowIfNull(config);

        if (locations.Count == 0)
        {
            throw new InvalidDataException("The selected map did not resolve to any SPT locations.");
        }

        var snapshots = locations.Select(LocationMutationSnapshot.Capture).ToArray();

        try
        {
            var totals = AppliedEffectCounts.Empty;
            foreach (var location in locations)
            {
                totals += ApplyLocation(location, config);
            }

            return totals;
        }
        catch
        {
            foreach (var snapshot in snapshots)
            {
                snapshot.Restore();
            }

            throw;
        }
    }

    protected virtual AppliedEffectCounts ApplyLocation(Location location, ValidatedForecastConfig config)
    {
        var locationBase = location.Base ?? throw new InvalidDataException("A selected SPT location has no base data.");
        var bossChanges = 0;
        var airdropChanges = 0;
        var looseLootChanges = 0;
        var containerLootChanges = 0;

        foreach (var boss in locationBase.BossLocationSpawn ?? [])
        {
            if (TryScale(boss.BossChance, config.BossChanceMultiplier, 100.0, out var scaled))
            {
                boss.BossChance = scaled;
                bossChanges++;
            }
        }

        foreach (var airdrop in locationBase.AirdropParameters ?? [])
        {
            if (TryScale(airdrop.PlaneAirdropChance, config.AirdropChanceMultiplier, 1.0, out var scaled))
            {
                airdrop.PlaneAirdropChance = scaled;
                airdropChanges++;
            }
        }

        if (TryScale(locationBase.GlobalLootChanceModifier, config.LooseLootChanceMultiplier, null, out var looseLoot))
        {
            locationBase.GlobalLootChanceModifier = looseLoot;
            looseLootChanges++;
        }

        if (TryScale(locationBase.GlobalLootChanceModifierPvE, config.LooseLootChanceMultiplier, null, out var looseLootPve))
        {
            locationBase.GlobalLootChanceModifierPvE = looseLootPve;
            looseLootChanges++;
        }

        if (
            TryScale(
                locationBase.GlobalContainerChanceModifier,
                config.ContainerLootChanceMultiplier,
                null,
                out var containerLoot
            )
        )
        {
            locationBase.GlobalContainerChanceModifier = containerLoot;
            containerLootChanges++;
        }

        return new AppliedEffectCounts(bossChanges, airdropChanges, looseLootChanges, containerLootChanges);
    }

    private static bool TryScale(double? original, double multiplier, double? maximum, out double? scaled)
    {
        scaled = original;
        if (original is null)
        {
            return false;
        }

        if (!double.IsFinite(original.Value))
        {
            throw new InvalidDataException("SPT location data contains a non-finite modifier.");
        }

        var candidate = original.Value * multiplier;
        if (!double.IsFinite(candidate))
        {
            throw new InvalidDataException("A configured multiplier produced a non-finite modifier.");
        }

        candidate = Math.Max(0.0, candidate);
        if (maximum is not null)
        {
            candidate = Math.Min(maximum.Value, candidate);
        }

        candidate = Math.Round(candidate, 6, MidpointRounding.AwayFromZero);
        if (candidate.Equals(original.Value))
        {
            return false;
        }

        scaled = candidate;
        return true;
    }

    private sealed record LocationMutationSnapshot(
        LocationBase LocationBase,
        double?[] BossChances,
        double?[] AirdropChances,
        double? GlobalLootChanceModifier,
        double? GlobalLootChanceModifierPve,
        double? GlobalContainerChanceModifier
    )
    {
        public static LocationMutationSnapshot Capture(Location location)
        {
            var locationBase = location.Base ?? throw new InvalidDataException("A selected SPT location has no base data.");

            return new LocationMutationSnapshot(
                locationBase,
                (locationBase.BossLocationSpawn ?? []).Select(boss => boss.BossChance).ToArray(),
                (locationBase.AirdropParameters ?? []).Select(airdrop => airdrop.PlaneAirdropChance).ToArray(),
                locationBase.GlobalLootChanceModifier,
                locationBase.GlobalLootChanceModifierPvE,
                locationBase.GlobalContainerChanceModifier
            );
        }

        public void Restore()
        {
            var bosses = LocationBase.BossLocationSpawn ?? [];
            for (var index = 0; index < Math.Min(bosses.Count, BossChances.Length); index++)
            {
                bosses[index].BossChance = BossChances[index];
            }

            var airdrops = LocationBase.AirdropParameters ?? [];
            for (var index = 0; index < Math.Min(airdrops.Count, AirdropChances.Length); index++)
            {
                airdrops[index].PlaneAirdropChance = AirdropChances[index];
            }

            LocationBase.GlobalLootChanceModifier = GlobalLootChanceModifier;
            LocationBase.GlobalLootChanceModifierPvE = GlobalLootChanceModifierPve;
            LocationBase.GlobalContainerChanceModifier = GlobalContainerChanceModifier;
        }
    }
}
