namespace ConflictForecast.Domain;

public sealed record AppliedEffectCounts(
    int BossEntriesChanged,
    int AirdropEntriesChanged,
    int LooseLootValuesChanged,
    int ContainerLootValuesChanged
)
{
    public static AppliedEffectCounts Empty { get; } = new(0, 0, 0, 0);

    public int TotalChanged =>
        BossEntriesChanged + AirdropEntriesChanged + LooseLootValuesChanged + ContainerLootValuesChanged;

    public static AppliedEffectCounts operator +(AppliedEffectCounts left, AppliedEffectCounts right)
    {
        return new AppliedEffectCounts(
            left.BossEntriesChanged + right.BossEntriesChanged,
            left.AirdropEntriesChanged + right.AirdropEntriesChanged,
            left.LooseLootValuesChanged + right.LooseLootValuesChanged,
            left.ContainerLootValuesChanged + right.ContainerLootValuesChanged
        );
    }
}

public sealed record Forecast(DateOnly EffectiveDate, string MapId, AppliedEffectCounts Effects);

public enum ForecastStatus
{
    NotInitialized,
    Disabled,
    Active,
    Failed,
}

public sealed record ForecastConfigurationSnapshot(
    bool Enabled,
    string SeedSha256,
    IReadOnlyList<string> EligibleMaps,
    double BossChanceMultiplier,
    double AirdropChanceMultiplier,
    double LooseLootChanceMultiplier,
    double ContainerLootChanceMultiplier
);

public sealed record ForecastStateSnapshot(
    ForecastStatus Status,
    DateOnly? EffectiveDate,
    Forecast? Forecast,
    ForecastConfigurationSnapshot? Configuration = null
);
