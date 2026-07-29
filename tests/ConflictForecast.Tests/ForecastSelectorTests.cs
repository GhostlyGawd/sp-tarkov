using ConflictForecast.Services;

namespace ConflictForecast.Tests;

public sealed class ForecastSelectorTests
{
    private static readonly string[] EligibleMaps =
    [
        "Customs",
        "Factory",
        "GroundZero",
        "Interchange",
        "Lighthouse",
        "Reserve",
        "Shoreline",
        "Streets",
        "Woods",
    ];

    [Fact]
    public void SameInputsSelectSameMap()
    {
        var date = new DateOnly(2026, 7, 29);

        var first = ForecastSelector.Select(date, "seed", EligibleMaps);
        var second = ForecastSelector.Select(date, "seed", EligibleMaps);

        Assert.Equal(first, second);
    }

    [Fact]
    public void InputOrderDoesNotChangeSelection()
    {
        var date = new DateOnly(2026, 7, 29);

        var forward = ForecastSelector.Select(date, "seed", EligibleMaps);
        var reverse = ForecastSelector.Select(date, "seed", EligibleMaps.Reverse().ToArray());

        Assert.Equal(forward, reverse);
    }

    [Fact]
    public void EachMapAppearsOncePerCycle()
    {
        var cycleStart = new DateOnly(2000, 1, 1);
        var selected = Enumerable
            .Range(0, EligibleMaps.Length)
            .Select(offset => ForecastSelector.Select(cycleStart.AddDays(offset), "seed", EligibleMaps))
            .ToArray();

        Assert.Equal(EligibleMaps.Length, selected.Distinct(StringComparer.OrdinalIgnoreCase).Count());
        Assert.Equal(
            ForecastSelector.Select(cycleStart, "seed", EligibleMaps),
            ForecastSelector.Select(cycleStart.AddDays(EligibleMaps.Length), "seed", EligibleMaps)
        );
    }

    [Fact]
    public void DatesBeforeEpochUsePositiveRotation()
    {
        var selected = ForecastSelector.Select(new DateOnly(1999, 12, 31), "seed", EligibleMaps);

        Assert.Contains(selected, EligibleMaps);
    }
}
