using System.Reflection;
using ConflictForecast.Services;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.Helpers;
using SPTarkov.Server.Core.Models.Spt.Mod;
using SPTarkov.Server.Core.Models.Utils;
using SPTarkov.Server.Core.Utils;

namespace ConflictForecast.Feedback;

[Injectable]
public sealed class FeedbackReportService(
    ISptLogger<FeedbackReportService> logger,
    ModHelper modHelper,
    ForecastState state,
    Watermark watermark,
    IReadOnlyList<SptMod> loadedMods
)
{
    public FeedbackReportWriteResult CreateReport()
    {
        try
        {
            var report = FeedbackReportFactory.Create(
                state.Snapshot(),
                watermark.GetVersionTag(),
                loadedMods.Select(mod => new FeedbackLoadedMod(
                    mod.ModMetadata.ModGuid,
                    mod.ModMetadata.Version.ToString()
                )),
                DateTimeOffset.UtcNow
            );
            var modRoot = modHelper.GetAbsolutePathToModFolder(Assembly.GetExecutingAssembly());

            return FeedbackReportWriter.Write(modRoot, report);
        }
        catch (Exception exception)
        {
            logger.Error($"CF-REPORT-WRITE: {exception}");
            return FeedbackReportWriteResult.Failed;
        }
    }
}
