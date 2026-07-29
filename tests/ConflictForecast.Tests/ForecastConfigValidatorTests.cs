using System.Text.Json;
using ConflictForecast.Configuration;

namespace ConflictForecast.Tests;

public sealed class ForecastConfigValidatorTests
{
    [Fact]
    public void ValidationCanonicalizesSortsAndDeduplicatesMaps()
    {
        var config = ValidConfig() with
        {
            EligibleMaps = ["woods", "Customs", "WOODS"],
        };

        var validated = ForecastConfigValidator.Validate(config);

        Assert.Equal(["Customs", "Woods"], validated.EligibleMaps);
    }

    [Theory]
    [InlineData(0.99)]
    [InlineData(5.01)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    public void InvalidBossMultiplierFailsBeforeUse(double value)
    {
        var config = ValidConfig() with
        {
            BossChanceMultiplier = value,
        };

        var exception = Assert.Throws<InvalidDataException>(() => ForecastConfigValidator.Validate(config));

        Assert.Contains("bossChanceMultiplier", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void UnsupportedMapFailsWithSupportedValues()
    {
        var config = ValidConfig() with
        {
            EligibleMaps = ["NotARealMap"],
        };

        var exception = Assert.Throws<InvalidDataException>(() => ForecastConfigValidator.Validate(config));

        Assert.Contains("Unsupported map", exception.Message, StringComparison.Ordinal);
        Assert.Contains("Customs", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void MissingRequiredJsonPropertyFailsDeserialization()
    {
        const string json = """
            {
              "enabled": true,
              "eligibleMaps": ["Customs"],
              "bossChanceMultiplier": 1.5,
              "airdropChanceMultiplier": 1.5,
              "looseLootChanceMultiplier": 1.15,
              "containerLootChanceMultiplier": 1.15
            }
            """;

        Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<ForecastConfig>(json));
    }

    private static ForecastConfig ValidConfig()
    {
        return new ForecastConfig
        {
            Enabled = true,
            Seed = "seed",
            EligibleMaps = ["Customs", "Woods"],
            BossChanceMultiplier = 1.5,
            AirdropChanceMultiplier = 1.5,
            LooseLootChanceMultiplier = 1.15,
            ContainerLootChanceMultiplier = 1.15,
        };
    }
}
