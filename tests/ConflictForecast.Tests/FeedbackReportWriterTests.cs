using ConflictForecast.Domain;
using ConflictForecast.Feedback;

namespace ConflictForecast.Tests;

public sealed class FeedbackReportWriterTests
{
    [Fact]
    public void WriteCreatesJsonOnlyOnRequestAndHandlesNameCollisions()
    {
        var root = Path.Combine(Path.GetTempPath(), "ConflictForecastTests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);

        try
        {
            var reportsPath = Path.Combine(root, "reports");
            Assert.False(Directory.Exists(reportsPath));

            var report = FeedbackReportFactory.Create(
                new ForecastStateSnapshot(ForecastStatus.NotInitialized, null, null),
                "4.0.13",
                [],
                new DateTimeOffset(2026, 7, 29, 12, 30, 0, TimeSpan.Zero)
            );
            var first = FeedbackReportWriter.Write(root, report);
            var second = FeedbackReportWriter.Write(root, report);

            Assert.True(first.Success);
            Assert.True(second.Success);
            Assert.NotEqual(first.FileName, second.FileName);
            Assert.EndsWith("-2.json", second.FileName, StringComparison.Ordinal);
            Assert.Equal(2, Directory.EnumerateFiles(reportsPath, "*.json").Count());
            Assert.Empty(Directory.EnumerateFiles(reportsPath, "*.tmp"));
            Assert.All(
                Directory.EnumerateFiles(reportsPath),
                path => Assert.Equal(reportsPath, Path.GetDirectoryName(path))
            );
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    [Fact]
    public void OversizedReportDoesNotCreateReportsDirectory()
    {
        var root = Path.Combine(Path.GetTempPath(), "ConflictForecastTests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);

        try
        {
            var report = new FeedbackReport(
                1,
                new string('A', 64),
                DateTimeOffset.UnixEpoch,
                new FeedbackModInfo("mod", new string('x', FeedbackReportWriter.MaximumReportBytes), "~4.0.0"),
                new FeedbackRuntimeInfo("4.0.13", "active", null, null, null),
                null,
                0,
                false,
                []
            );

            Assert.Throws<InvalidDataException>(() => FeedbackReportWriter.Write(root, report));
            Assert.False(Directory.Exists(Path.Combine(root, "reports")));
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    [Fact]
    public void FinalizationFailureRemovesTemporaryFile()
    {
        var root = Path.Combine(Path.GetTempPath(), "ConflictForecastTests", Guid.NewGuid().ToString("N"));
        var reportsPath = Path.Combine(root, "reports");
        Directory.CreateDirectory(reportsPath);

        try
        {
            var report = FeedbackReportFactory.Create(
                new ForecastStateSnapshot(ForecastStatus.NotInitialized, null, null),
                "4.0.13",
                [],
                new DateTimeOffset(2026, 7, 29, 12, 30, 0, TimeSpan.Zero)
            );
            var blockedName = $"conflict-forecast-report-20260729T123000000Z-{report.ReportId[..12]}.json";
            Directory.CreateDirectory(Path.Combine(reportsPath, blockedName));

            Assert.Throws<IOException>(() => FeedbackReportWriter.Write(root, report));
            Assert.Empty(Directory.EnumerateFiles(reportsPath, "*.tmp"));
            Assert.Empty(Directory.EnumerateFiles(reportsPath, "*.json"));
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    [Fact]
    public void ReportsDirectorySymlinkIsRejected()
    {
        if (OperatingSystem.IsWindows())
        {
            return;
        }

        var parent = Path.Combine(Path.GetTempPath(), "ConflictForecastTests", Guid.NewGuid().ToString("N"));
        var root = Path.Combine(parent, "mod");
        var outside = Path.Combine(parent, "outside");
        Directory.CreateDirectory(root);
        Directory.CreateDirectory(outside);

        try
        {
            Directory.CreateSymbolicLink(Path.Combine(root, "reports"), outside);
            var report = FeedbackReportFactory.Create(
                new ForecastStateSnapshot(ForecastStatus.NotInitialized, null, null),
                "4.0.13",
                [],
                DateTimeOffset.UnixEpoch
            );

            Assert.Throws<IOException>(() => FeedbackReportWriter.Write(root, report));
            Assert.Empty(Directory.EnumerateFileSystemEntries(outside));
        }
        finally
        {
            Directory.Delete(parent, recursive: true);
        }
    }
}
