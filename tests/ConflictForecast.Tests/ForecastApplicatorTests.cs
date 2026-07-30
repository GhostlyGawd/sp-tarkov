using ConflictForecast.Configuration;
using ConflictForecast.Domain;
using ConflictForecast.Services;
using SPTarkov.Server.Core.Models.Eft.Common;

namespace ConflictForecast.Tests;

public sealed class ForecastApplicatorTests
{
    [Fact]
    public void AppliesAndClampsEverySupportedModifier()
    {
        var location = CreateLocation();
        var applicator = new ForecastApplicator();

        var counts = applicator.Apply([location], ValidatedConfig());

        Assert.Equal(100.0, location.Base.BossLocationSpawn[0].BossChance);
        Assert.Equal(1.0, location.Base.AirdropParameters![0].PlaneAirdropChance);
        Assert.Equal(2.3, location.Base.GlobalLootChanceModifier);
        Assert.Equal(1.725, location.Base.GlobalLootChanceModifierPvE);
        Assert.Equal(0.575, location.Base.GlobalContainerChanceModifier);
        Assert.Equal(new AppliedEffectCounts(1, 1, 2, 1), counts);
    }

    [Fact]
    public void MissingOptionalDataIsSkipped()
    {
        var location = CreateLocation();
        location.Base.BossLocationSpawn = [];
        location.Base.AirdropParameters = null;
        location.Base.GlobalLootChanceModifier = null;
        location.Base.GlobalLootChanceModifierPvE = null;
        location.Base.GlobalContainerChanceModifier = null;

        var counts = new ForecastApplicator().Apply([location], ValidatedConfig());

        Assert.Equal(AppliedEffectCounts.Empty, counts);
    }

    [Fact]
    public void FailureRestoresEveryCapturedValue()
    {
        var first = CreateLocation();
        var second = CreateLocation();
        var applicator = new ThrowingApplicator();

        Assert.Throws<InvalidOperationException>(() => applicator.Apply([first, second], ValidatedConfig()));

        Assert.Equal(80.0, first.Base.BossLocationSpawn[0].BossChance);
        Assert.Equal(0.8, first.Base.AirdropParameters![0].PlaneAirdropChance);
        Assert.Equal(2.0, first.Base.GlobalLootChanceModifier);
        Assert.Equal(1.5, first.Base.GlobalLootChanceModifierPvE);
        Assert.Equal(0.5, first.Base.GlobalContainerChanceModifier);
    }

    [Fact]
    public void NonFiniteSptValueFailsWithoutLeavingPartialChanges()
    {
        var location = CreateLocation();
        location.Base.GlobalContainerChanceModifier = double.NaN;

        Assert.Throws<InvalidDataException>(() =>
            new ForecastApplicator().Apply([location], ValidatedConfig())
        );

        Assert.Equal(80.0, location.Base.BossLocationSpawn[0].BossChance);
        Assert.Equal(0.8, location.Base.AirdropParameters![0].PlaneAirdropChance);
        Assert.True(double.IsNaN(location.Base.GlobalContainerChanceModifier!.Value));
    }

    private static Location CreateLocation()
    {
        return new Location
        {
            Base = new LocationBase
            {
                Id = "test",
                BossLocationSpawn =
                [
                    new BossLocationSpawn
                    {
                        BossChance = 80.0,
                    },
                ],
                AirdropParameters =
                [
                    new AirdropParameter
                    {
                        PlaneAirdropChance = 0.8,
                    },
                ],
                GlobalLootChanceModifier = 2.0,
                GlobalLootChanceModifierPvE = 1.5,
                GlobalContainerChanceModifier = 0.5,
            },
        };
    }

    private static ValidatedForecastConfig ValidatedConfig()
    {
        return new ValidatedForecastConfig(
            true,
            "seed",
            ["Customs"],
            1.5,
            1.5,
            1.15,
            1.15
        );
    }

    private sealed class ThrowingApplicator : ForecastApplicator
    {
        private int calls;

        protected override AppliedEffectCounts ApplyLocation(
            Location location,
            ValidatedForecastConfig config
        )
        {
            calls++;
            if (calls == 2)
            {
                throw new InvalidOperationException("Injected test failure.");
            }

            return base.ApplyLocation(location, config);
        }
    }
}
