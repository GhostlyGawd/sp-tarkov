using System.Security.Cryptography;
using System.Text;
using ConflictForecast.Configuration;
using ConflictForecast.Feedback;

namespace ConflictForecast.Tests;

public sealed class FeedbackConfigurationSnapshotFactoryTests
{
    [Fact]
    public void SnapshotHashesSeedAndSortsMaps()
    {
        var configuration = new ValidatedForecastConfig(
            true,
            "private-seed",
            ["Woods", "Customs"],
            1.5,
            1.5,
            1.15,
            1.15
        );

        var snapshot = FeedbackConfigurationSnapshotFactory.Create(configuration);

        Assert.Equal(
            Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes("private-seed"))),
            snapshot.SeedSha256
        );
        Assert.Equal(["Customs", "Woods"], snapshot.EligibleMaps);
    }
}
