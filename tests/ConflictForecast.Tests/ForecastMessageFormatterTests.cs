using ConflictForecast.Domain;
using ConflictForecast.Services;

namespace ConflictForecast.Tests;

public sealed class ForecastMessageFormatterTests
{
    [Fact]
    public void ActiveMessageContainsDateMapAndEffectCounts()
    {
        var date = new DateOnly(2026, 7, 29);
        var forecast = new Forecast(date, "Woods", new AppliedEffectCounts(2, 1, 2, 1));
        var state = new ForecastStateSnapshot(ForecastStatus.Active, date, forecast);

        var message = ForecastMessageFormatter.Format(state);

        Assert.Contains("2026-07-29", message, StringComparison.Ordinal);
        Assert.Contains("Woods", message, StringComparison.Ordinal);
        Assert.Contains("Applied 6 changes", message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(ForecastStatus.NotInitialized, "not initialized")]
    [InlineData(ForecastStatus.Disabled, "disabled")]
    [InlineData(ForecastStatus.Failed, "failed")]
    public void NonActiveStatesReturnUsefulMessages(ForecastStatus status, string expected)
    {
        var state = new ForecastStateSnapshot(status, new DateOnly(2026, 7, 29), null);

        var message = ForecastMessageFormatter.Format(state);

        Assert.Contains(expected, message, StringComparison.OrdinalIgnoreCase);
    }
}
