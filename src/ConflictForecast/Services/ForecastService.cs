using ConflictForecast.Configuration;
using ConflictForecast.Domain;
using ConflictForecast.Feedback;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Utils;
using SPTarkov.Server.Core.Services;

namespace ConflictForecast.Services;

[Injectable(TypePriority = OnLoadOrder.PostDBModLoader + 1)]
public sealed class ForecastService(
    ISptLogger<ForecastService> logger,
    ConfigLoader configLoader,
    DatabaseService databaseService,
    ForecastApplicator applicator,
    ForecastState state
) : IOnLoad
{
    public Task OnLoad()
    {
        var effectiveDate = DateOnly.FromDateTime(DateTime.Now);
        ForecastConfigurationSnapshot? configurationSnapshot = null;

        try
        {
            var config = configLoader.Load();
            configurationSnapshot = FeedbackConfigurationSnapshotFactory.Create(config);
            if (!config.Enabled)
            {
                state.SetDisabled(effectiveDate, configurationSnapshot);
                logger.Success(ForecastMessageFormatter.Format(state.Snapshot()));
                return Task.CompletedTask;
            }

            var mapId = ForecastSelector.Select(effectiveDate, config.Seed, config.EligibleMaps);
            var locations = Domain.MapCatalog.Resolve(databaseService.GetLocations(), mapId);
            var effects = applicator.Apply(locations, config);
            var forecast = new Forecast(effectiveDate, mapId, effects);

            state.SetActive(forecast, configurationSnapshot);
            logger.Success(ForecastMessageFormatter.Format(state.Snapshot()));
            return Task.CompletedTask;
        }
        catch (Exception exception)
        {
            state.SetFailed(effectiveDate, configurationSnapshot);
            logger.Error($"Conflict Forecast failed to initialize: {exception.Message}");
            throw;
        }
    }
}
