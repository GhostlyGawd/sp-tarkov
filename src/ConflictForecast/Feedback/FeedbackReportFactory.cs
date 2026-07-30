using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using ConflictForecast.Domain;

namespace ConflictForecast.Feedback;

public static class FeedbackReportFactory
{
    public const int SchemaVersion = 1;
    public const int MaximumLoadedMods = 64;

    private const int MaximumGuidLength = 128;
    private const int MaximumVersionLength = 64;

    public static FeedbackReport Create(
        ForecastStateSnapshot state,
        string? sptVersion,
        IEnumerable<FeedbackLoadedMod> loadedMods,
        DateTimeOffset createdAtUtc
    )
    {
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(loadedMods);

        var sanitizedMods = loadedMods
            .Select(SanitizeLoadedMod)
            .OrderBy(mod => mod.Guid, StringComparer.Ordinal)
            .ThenBy(mod => mod.Version, StringComparer.Ordinal)
            .ToArray();
        var includedMods = sanitizedMods.Take(MaximumLoadedMods).ToArray();
        var metadata = new ModMetadata();
        var runtime = CreateRuntime(state, sptVersion);
        var mod = new FeedbackModInfo(
            Sanitize(metadata.ModGuid, MaximumGuidLength),
            Sanitize(metadata.Version.ToString(), MaximumVersionLength),
            Sanitize(metadata.SptVersion.ToString(), MaximumVersionLength)
        );
        var payload = new FeedbackReportPayload(
            SchemaVersion,
            mod,
            runtime,
            state.Configuration,
            sanitizedMods.Length,
            sanitizedMods.Length > includedMods.Length,
            includedMods
        );
        var reportId = Convert.ToHexString(
            SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(payload, FeedbackReportSerializer.CompactOptions))
        );

        return new FeedbackReport(
            SchemaVersion,
            reportId,
            createdAtUtc.ToUniversalTime(),
            mod,
            runtime,
            state.Configuration,
            sanitizedMods.Length,
            sanitizedMods.Length > includedMods.Length,
            includedMods
        );
    }

    private static FeedbackRuntimeInfo CreateRuntime(ForecastStateSnapshot state, string? sptVersion)
    {
        var effects = state.Forecast?.Effects;

        return new FeedbackRuntimeInfo(
            Sanitize(sptVersion, MaximumVersionLength),
            state.Status.ToString().ToLowerInvariant(),
            state.EffectiveDate,
            state.Forecast?.MapId,
            effects is null
                ? null
                : new FeedbackEffectCounts(
                    effects.BossEntriesChanged,
                    effects.AirdropEntriesChanged,
                    effects.LooseLootValuesChanged,
                    effects.ContainerLootValuesChanged
                )
        );
    }

    private static FeedbackLoadedMod SanitizeLoadedMod(FeedbackLoadedMod mod)
    {
        return new FeedbackLoadedMod(
            SanitizeMetadataToken(mod.Guid, MaximumGuidLength, "invalid-guid"),
            SanitizeMetadataToken(mod.Version, MaximumVersionLength, "invalid-version")
        );
    }

    private static string SanitizeMetadataToken(string? value, int maximumLength, string invalidPrefix)
    {
        if (
            !string.IsNullOrWhiteSpace(value)
            && value.Length <= maximumLength
            && value.All(character =>
                char.IsAsciiLetterOrDigit(character)
                || character is '.' or '_' or '-' or '+'
            )
        )
        {
            return value;
        }

        var fingerprint = Convert.ToHexString(
            SHA256.HashData(Encoding.UTF8.GetBytes(value ?? string.Empty))
        )[..12];

        return $"{invalidPrefix}-{fingerprint}";
    }

    private static string Sanitize(string? value, int maximumLength)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return "unknown";
        }

        var sanitized = new string(value.Where(character => !char.IsControl(character)).ToArray()).Trim();
        if (sanitized.Length == 0)
        {
            return "unknown";
        }

        return sanitized.Length <= maximumLength ? sanitized : sanitized[..maximumLength];
    }

    private sealed record FeedbackReportPayload(
        int SchemaVersion,
        FeedbackModInfo Mod,
        FeedbackRuntimeInfo Runtime,
        ForecastConfigurationSnapshot? Configuration,
        int LoadedServerModCount,
        bool LoadedServerModsTruncated,
        IReadOnlyList<FeedbackLoadedMod> LoadedServerMods
    );
}

public static class FeedbackReportSerializer
{
    internal static JsonSerializerOptions CompactOptions { get; } = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    };

    private static JsonSerializerOptions IndentedOptions { get; } = new(CompactOptions)
    {
        WriteIndented = true,
    };

    public static byte[] Serialize(FeedbackReport report)
    {
        ArgumentNullException.ThrowIfNull(report);
        return JsonSerializer.SerializeToUtf8Bytes(report, IndentedOptions);
    }
}
