using ConflictForecast.Domain;

namespace ConflictForecast.Services;

public static class ForecastMessageFormatter
{
    public static string Format(ForecastStateSnapshot state)
    {
        return state.Status switch
        {
            ForecastStatus.NotInitialized => "Conflict Forecast has not initialized.",
            ForecastStatus.Disabled => $"Conflict Forecast is disabled for {FormatDate(state.EffectiveDate)}.",
            ForecastStatus.Failed => "Conflict Forecast failed to initialize. Check the SPT server log.",
            ForecastStatus.Active when state.Forecast is not null => FormatActive(state.Forecast),
            _ => "Conflict Forecast state is unavailable.",
        };
    }

    private static string FormatActive(Forecast forecast)
    {
        return $"Conflict Forecast for {forecast.EffectiveDate:yyyy-MM-dd}: {forecast.MapId} is the hot zone. "
            + $"Applied {forecast.Effects.TotalChanged} changes "
            + $"(boss {forecast.Effects.BossEntriesChanged}, airdrop {forecast.Effects.AirdropEntriesChanged}, "
            + $"loose loot {forecast.Effects.LooseLootValuesChanged}, containers {forecast.Effects.ContainerLootValuesChanged}).";
    }

    private static string FormatDate(DateOnly? date)
    {
        return date?.ToString("yyyy-MM-dd") ?? "the current server date";
    }
}
