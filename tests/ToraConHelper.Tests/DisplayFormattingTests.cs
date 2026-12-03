using ToraConHelper.Views;
using Xunit;

namespace ToraConHelper.Tests;

public sealed class DisplayFormattingTests
{
    [Theory]
    [InlineData(0, RemainingTimeWarning.Red)]
    [InlineData(60, RemainingTimeWarning.Red)]
    [InlineData(60.01, RemainingTimeWarning.Yellow)]
    [InlineData(120, RemainingTimeWarning.Yellow)]
    [InlineData(120.01, RemainingTimeWarning.None)]
    public void RestWarningsPreserveThresholds(double minutes, RemainingTimeWarning expected) =>
        Assert.Equal(expected, DisplayFormatting.Warning(TimeSpan.FromMinutes(minutes)));

    [Fact]
    public void UnknownTelemetryStaysBlankWithoutWarning()
    {
        Assert.Equal("", DisplayFormatting.Duration(null));
        Assert.Equal("", DisplayFormatting.Distance(null, "ATS"));
        Assert.Equal("", DisplayFormatting.Distance(100, null));
        Assert.Equal(RemainingTimeWarning.None, DisplayFormatting.Warning(null));
    }

    [Theory]
    [InlineData(161, "ATS", "161 km (100 mile)")]
    [InlineData(161, "ETS2", "161 km")]
    [InlineData(0, "ATS", "0 km (0 mile)")]
    public void DistanceKeepsGameSpecificUnits(float kilometres, string game, string expected) =>
        Assert.Equal(expected, DisplayFormatting.Distance(kilometres, game));

    [Theory]
    [InlineData(65, "1:05")]
    [InlineData(1565, "26:05")]
    public void DurationDoesNotWrapAfterTwentyFourHours(int minutes, string expected) =>
        Assert.Equal(expected, DisplayFormatting.Duration(TimeSpan.FromMinutes(minutes)));
}
