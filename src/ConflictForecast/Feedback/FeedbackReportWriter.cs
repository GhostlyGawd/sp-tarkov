namespace ConflictForecast.Feedback;

public static class FeedbackReportWriter
{
    public const int MaximumReportBytes = 32 * 1024;

    private const int MaximumCollisionAttempts = 100;
    private const string ReportsDirectoryName = "reports";

    public static FeedbackReportWriteResult Write(string modRoot, FeedbackReport report)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(modRoot);
        ArgumentNullException.ThrowIfNull(report);

        var rootPath = Path.GetFullPath(modRoot);
        var reportsPath = Path.GetFullPath(Path.Combine(rootPath, ReportsDirectoryName));
        EnsureContained(rootPath, reportsPath);

        var reportBytes = FeedbackReportSerializer.Serialize(report);
        if (reportBytes.Length > MaximumReportBytes)
        {
            throw new InvalidDataException(
                $"The feedback report is {reportBytes.Length} bytes; the maximum is {MaximumReportBytes} bytes."
            );
        }

        var reportsDirectoryExisted = Directory.Exists(reportsPath);
        if (reportsDirectoryExisted && IsReparsePoint(reportsPath))
        {
            throw new IOException("The reports directory cannot be a reparse point.");
        }

        Directory.CreateDirectory(reportsPath);
        if (IsReparsePoint(reportsPath))
        {
            throw new IOException("The reports directory cannot be a reparse point.");
        }

        try
        {
            return WriteWithCollisionHandling(reportsPath, report, reportBytes);
        }
        catch
        {
            if (!reportsDirectoryExisted && Directory.Exists(reportsPath) && !Directory.EnumerateFileSystemEntries(reportsPath).Any())
            {
                Directory.Delete(reportsPath);
            }

            throw;
        }
    }

    private static FeedbackReportWriteResult WriteWithCollisionHandling(
        string reportsPath,
        FeedbackReport report,
        byte[] reportBytes
    )
    {
        var timestamp = report.CreatedAtUtc.ToUniversalTime().ToString("yyyyMMdd'T'HHmmssfff'Z'");
        var shortReportId = report.ReportId[..Math.Min(12, report.ReportId.Length)];

        for (var attempt = 1; attempt <= MaximumCollisionAttempts; attempt++)
        {
            var suffix = attempt == 1 ? string.Empty : $"-{attempt}";
            var fileName = $"conflict-forecast-report-{timestamp}-{shortReportId}{suffix}.json";
            var finalPath = Path.GetFullPath(Path.Combine(reportsPath, fileName));
            EnsureContained(reportsPath, finalPath);

            if (File.Exists(finalPath))
            {
                continue;
            }

            var temporaryPath = Path.Combine(reportsPath, $".{fileName}.{Guid.NewGuid():N}.tmp");
            try
            {
                using (var stream = new FileStream(
                    temporaryPath,
                    FileMode.CreateNew,
                    FileAccess.Write,
                    FileShare.None,
                    4096,
                    FileOptions.WriteThrough
                ))
                {
                    stream.Write(reportBytes);
                    stream.Flush(flushToDisk: true);
                }

                File.Move(temporaryPath, finalPath);
                return new FeedbackReportWriteResult(true, fileName, report.ReportId);
            }
            catch (IOException) when (File.Exists(finalPath))
            {
                continue;
            }
            finally
            {
                if (File.Exists(temporaryPath))
                {
                    File.Delete(temporaryPath);
                }
            }
        }

        throw new IOException("A unique feedback report filename could not be allocated.");
    }

    private static void EnsureContained(string parentPath, string candidatePath)
    {
        var relativePath = Path.GetRelativePath(parentPath, candidatePath);
        if (
            Path.IsPathRooted(relativePath)
            || relativePath.Equals("..", StringComparison.Ordinal)
            || relativePath.StartsWith($"..{Path.DirectorySeparatorChar}", StringComparison.Ordinal)
            || relativePath.StartsWith($"..{Path.AltDirectorySeparatorChar}", StringComparison.Ordinal)
        )
        {
            throw new IOException("The feedback report path is outside the permitted directory.");
        }
    }

    private static bool IsReparsePoint(string path)
    {
        return (File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0;
    }
}
