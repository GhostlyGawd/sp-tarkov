using ConflictForecast.Domain;

namespace ConflictForecast.Tests;

public sealed class MapCatalogTests
{
    [Fact]
    public void FactoryMapsBothDayAndNightLocations()
    {
        Assert.Equal(["Factory4Day", "Factory4Night"], MapCatalog.GetLocationKeys("Factory"));
    }

    [Fact]
    public void GroundZeroMapsBothLevelVariants()
    {
        Assert.Equal(["Sandbox", "SandboxHigh"], MapCatalog.GetLocationKeys("GroundZero"));
    }

    [Fact]
    public void LabsIsSupportedButNotRequiredByDefaults()
    {
        Assert.Contains("Labs", MapCatalog.SupportedMapIds);
    }
}
