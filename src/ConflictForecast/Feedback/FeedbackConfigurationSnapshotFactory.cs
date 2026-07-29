using System.Security.Cryptography;
using System.Text;
using ConflictForecast.Configuration;
using ConflictForecast.Domain;

namespace ConflictForecast.Feedback;

public static class FeedbackConfigurationSnapshotFactory
{
    public static ForecastConfigurationSnapshot Create(ValidatedForecastConfig configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);

        return new ForecastConfigurationSnapshot(
            configuration.Enabled,
            Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(configuration.Seed))),
            configuration.EligibleMaps.Order(StringComparer.Ordinal).ToArray(),
            configuration.BossChanceMultiplier,
            configuration.AirdropChanceMultiplier,
            configuration.LooseLootChanceMultiplier,
            configuration.ContainerLootChanceMultiplier
        );
    }
}
