using System.Text;
using ConflictForecast.Domain;
using ConflictForecast.Feedback;

namespace ConflictForecast.Tests;

public sealed class FeedbackReportFactoryTests
{
    [Fact]
    public void ActiveReportContainsApprovedSchemaWithoutRawSeedOrUnsafeMetadata()
    {
        var configuration = new ForecastConfigurationSnapshot(
            true,
            "AABBCC",
            ["Customs", "Woods"],
            1.5,
            1.5,
            1.15,
            1.15
        );
        var forecast = new Forecast(
            new DateOnly(2026, 7, 29),
            "Woods",
            new AppliedEffectCounts(2, 1, 2, 1)
        );
        var state = new ForecastStateSnapshot(
            ForecastStatus.Active,
            forecast.EffectiveDate,
            forecast,
            configuration
        );

        var report = FeedbackReportFactory.Create(
            state,
            "4.0.13",
            [
                new FeedbackLoadedMod("z.safe-mod", "2.0.0"),
                new FeedbackLoadedMod(@"C:\Users\private\mod", "1.0.0\r\nprivate"),
            ],
            new DateTimeOffset(2026, 7, 29, 12, 30, 0, TimeSpan.Zero)
        );
        var json = Encoding.UTF8.GetString(FeedbackReportSerializer.Serialize(report));

        Assert.Equal(FeedbackReportFactory.SchemaVersion, report.SchemaVersion);
        Assert.Equal(64, report.ReportId.Length);
        Assert.Equal("active", report.Runtime.Status);
        Assert.Equal("Woods", report.Runtime.MapId);
        Assert.Equal(6, report.Runtime.EffectCounts!.Bosses + report.Runtime.EffectCounts.Airdrops
            + report.Runtime.EffectCounts.LooseLoot + report.Runtime.EffectCounts.ContainerLoot);
        Assert.StartsWith("invalid-guid-", report.LoadedServerMods[0].Guid, StringComparison.Ordinal);
        Assert.Equal("invalid-guid-".Length + 12, report.LoadedServerMods[0].Guid.Length);
        Assert.StartsWith("invalid-version-", report.LoadedServerMods[0].Version, StringComparison.Ordinal);
        Assert.DoesNotContain(@"C:\Users", json, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("private-seed", json, StringComparison.Ordinal);
        Assert.DoesNotContain("sessionId", json, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("profile", json, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void EquivalentPayloadHasStableReportIdAcrossCreationTimes()
    {
        var state = new ForecastStateSnapshot(ForecastStatus.NotInitialized, null, null);
        FeedbackLoadedMod[] mods = [new("example.mod", "1.0.0")];

        var first = FeedbackReportFactory.Create(
            state,
            "4.0.13",
            mods,
            new DateTimeOffset(2026, 7, 29, 12, 0, 0, TimeSpan.Zero)
        );
        var second = FeedbackReportFactory.Create(
            state,
            "4.0.13",
            mods,
            new DateTimeOffset(2026, 7, 30, 12, 0, 0, TimeSpan.Zero)
        );

        Assert.Equal(first.ReportId, second.ReportId);
        Assert.NotEqual(first.CreatedAtUtc, second.CreatedAtUtc);
    }

    [Fact]
    public void LoadedModsAreSortedBoundedAndMarkedWhenTruncated()
    {
        var mods = Enumerable
            .Range(0, FeedbackReportFactory.MaximumLoadedMods + 6)
            .Select(index => new FeedbackLoadedMod($"mod.{index:D3}", "1.0.0"))
            .Reverse()
            .ToArray();

        var report = FeedbackReportFactory.Create(
            new ForecastStateSnapshot(ForecastStatus.Disabled, new DateOnly(2026, 7, 29), null),
            "4.0.13",
            mods,
            DateTimeOffset.UnixEpoch
        );

        Assert.Equal(mods.Length, report.LoadedServerModCount);
        Assert.True(report.LoadedServerModsTruncated);
        Assert.Equal(FeedbackReportFactory.MaximumLoadedMods, report.LoadedServerMods.Count);
        Assert.Equal(
            report.LoadedServerMods.OrderBy(mod => mod.Guid, StringComparer.Ordinal),
            report.LoadedServerMods
        );
    }

    [Fact]
    public void MaximumMetadataReportRemainsBelowSizeLimit()
    {
        var mods = Enumerable
            .Range(0, FeedbackReportFactory.MaximumLoadedMods)
            .Select(index => new FeedbackLoadedMod(
                $"mod.{index:D3}." + new string('a', 115),
                "1." + new string('9', 60)
            ));

        var report = FeedbackReportFactory.Create(
            new ForecastStateSnapshot(ForecastStatus.NotInitialized, null, null),
            new string('4', 64),
            mods,
            DateTimeOffset.UnixEpoch
        );
        var bytes = FeedbackReportSerializer.Serialize(report);

        Assert.True(bytes.Length <= FeedbackReportWriter.MaximumReportBytes);
    }
}
