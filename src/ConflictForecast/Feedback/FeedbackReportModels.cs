using ConflictForecast.Domain;

namespace ConflictForecast.Feedback;

public sealed record FeedbackReport(
    int SchemaVersion,
    string ReportId,
    DateTimeOffset CreatedAtUtc,
    FeedbackModInfo Mod,
    FeedbackRuntimeInfo Runtime,
    ForecastConfigurationSnapshot? Configuration,
    int LoadedServerModCount,
    bool LoadedServerModsTruncated,
    IReadOnlyList<FeedbackLoadedMod> LoadedServerMods
);

public sealed record FeedbackModInfo(string Guid, string Version, string SptRange);

public sealed record FeedbackRuntimeInfo(
    string SptVersion,
    string Status,
    DateOnly? EffectiveDate,
    string? MapId,
    FeedbackEffectCounts? EffectCounts
);

public sealed record FeedbackEffectCounts(int Bosses, int Airdrops, int LooseLoot, int ContainerLoot);

public sealed record FeedbackLoadedMod(string Guid, string Version);

public sealed record FeedbackReportWriteResult(
    bool Success,
    string? FileName,
    string? ReportId
)
{
    public string ShortReportId =>
        string.IsNullOrEmpty(ReportId) ? "unavailable" : ReportId[..Math.Min(12, ReportId.Length)];

    public static FeedbackReportWriteResult Failed { get; } = new(false, null, null);
}
