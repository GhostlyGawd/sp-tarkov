using ConflictForecast.Domain;
using SPTarkov.DI.Annotations;

namespace ConflictForecast.Services;

[Injectable(InjectionType.Singleton)]
public sealed class ForecastState
{
    private readonly object sync = new();
    private ForecastStateSnapshot current = new(ForecastStatus.NotInitialized, null, null);

    public ForecastStateSnapshot Snapshot()
    {
        lock (sync)
        {
            return current;
        }
    }

    public void SetDisabled(DateOnly effectiveDate, ForecastConfigurationSnapshot configuration)
    {
        Set(new ForecastStateSnapshot(ForecastStatus.Disabled, effectiveDate, null, configuration));
    }

    public void SetActive(Forecast forecast, ForecastConfigurationSnapshot configuration)
    {
        Set(new ForecastStateSnapshot(ForecastStatus.Active, forecast.EffectiveDate, forecast, configuration));
    }

    public void SetFailed(DateOnly effectiveDate, ForecastConfigurationSnapshot? configuration = null)
    {
        Set(new ForecastStateSnapshot(ForecastStatus.Failed, effectiveDate, null, configuration));
    }

    private void Set(ForecastStateSnapshot state)
    {
        lock (sync)
        {
            current = state;
        }
    }
}
