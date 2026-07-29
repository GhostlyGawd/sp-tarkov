using System.Text.Json.Serialization;

namespace ConflictForecast.Configuration;

public sealed record ForecastConfig
{
    [JsonPropertyName("enabled")]
    public required bool Enabled { get; init; }

    [JsonPropertyName("seed")]
    public required string Seed { get; init; }

    [JsonPropertyName("eligibleMaps")]
    public required List<string> EligibleMaps { get; init; }

    [JsonPropertyName("bossChanceMultiplier")]
    public required double BossChanceMultiplier { get; init; }

    [JsonPropertyName("airdropChanceMultiplier")]
    public required double AirdropChanceMultiplier { get; init; }

    [JsonPropertyName("looseLootChanceMultiplier")]
    public required double LooseLootChanceMultiplier { get; init; }

    [JsonPropertyName("containerLootChanceMultiplier")]
    public required double ContainerLootChanceMultiplier { get; init; }
}

public sealed record ValidatedForecastConfig(
    bool Enabled,
    string Seed,
    IReadOnlyList<string> EligibleMaps,
    double BossChanceMultiplier,
    double AirdropChanceMultiplier,
    double LooseLootChanceMultiplier,
    double ContainerLootChanceMultiplier
);
