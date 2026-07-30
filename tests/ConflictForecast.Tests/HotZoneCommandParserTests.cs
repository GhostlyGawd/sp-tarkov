using ConflictForecast.Commands;

namespace ConflictForecast.Tests;

public sealed class HotZoneCommandParserTests
{
    [Theory]
    [InlineData("spt hotzone")]
    [InlineData(" SPT   HOTZONE ")]
    public void StatusFormsAreAccepted(string command)
    {
        Assert.Equal(HotZoneCommandAction.Status, HotZoneCommandParser.Parse(command));
    }

    [Theory]
    [InlineData("spt hotzone report")]
    [InlineData(" spt  HOTZONE   REPORT ")]
    public void ReportFormsAreAccepted(string command)
    {
        Assert.Equal(HotZoneCommandAction.Report, HotZoneCommandParser.Parse(command));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("spt hotzone report extra")]
    [InlineData("spt other")]
    public void OtherFormsAreRejected(string? command)
    {
        Assert.Equal(HotZoneCommandAction.Invalid, HotZoneCommandParser.Parse(command));
    }
}
