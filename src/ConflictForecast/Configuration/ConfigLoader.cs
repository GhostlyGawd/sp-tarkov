using System.Reflection;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.Helpers;

namespace ConflictForecast.Configuration;

[Injectable]
public sealed class ConfigLoader(ModHelper modHelper)
{
    public ValidatedForecastConfig Load()
    {
        var modPath = modHelper.GetAbsolutePathToModFolder(Assembly.GetExecutingAssembly());
        var config = modHelper.GetJsonDataFromFile<ForecastConfig>(modPath, "config.json");

        return ForecastConfigValidator.Validate(config);
    }
}
