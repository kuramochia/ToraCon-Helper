using System.Text.Json;
using ToraConHelper.Services;
using ToraConHelper.ViewModels;
using ToraConHelper.Views;
using Xunit;

namespace ToraConHelper.Tests;

public sealed class SettingsMigrationTests : IDisposable
{
    private readonly string directory = Path.Combine(Path.GetTempPath(), "ToraConHelper-tests-" + Guid.NewGuid().ToString("N"));
    private string SettingsPath => Path.Combine(directory, "settings.json");

    public SettingsMigrationTests() => Directory.CreateDirectory(directory);
    public void Dispose() => Directory.Delete(directory, true);

    [Theory]
    [InlineData("Version")]
    [InlineData("SchemeVersion")]
    public void MigratesLegacyNamesAndBacksUpOriginal(string versionProperty)
    {
        var json = $$"""
            {"{{versionProperty}}":1,"ReterderAllReduceActionEnabled":true,
             "ReterderAllReduceActionLimitSpeedKph":27,"ReterderFullOnActionEnabled":true,
             "ReterderFullOffActionEnabled":true,"ReterderAutoOffActionEnabled":true,
             "ReterderAutoOffActionLimitSpeedKph":11,"ReterderSkipInputActionEnabled":true,
             "ReterderSkipInputLevel":3,"ReterderAllReduceOnThrottleEnabled":true}
            """;
        File.WriteAllText(SettingsPath, json);

        var settings = new SettingFileManager(SettingsPath).Load();

        Assert.True(settings.RetarderAllReduceActionEnabled);
        Assert.Equal(27, settings.RetarderAllReduceActionLimitSpeedKph);
        Assert.True(settings.RetarderFullOnActionEnabled);
        Assert.True(settings.RetarderFullOffActionEnabled);
        Assert.True(settings.RetarderAutoOffActionEnabled);
        Assert.Equal(11, settings.RetarderAutoOffActionLimitSpeedKph);
        Assert.True(settings.RetarderSkipInputActionEnabled);
        Assert.Equal(3, settings.RetarderSkipInputLevel);
        Assert.True(settings.RetarderAllReduceOnThrottleEnabled);
        Assert.Equal(json, File.ReadAllText(SettingsPath + ".bak"));
        using var migrated = JsonDocument.Parse(File.ReadAllText(SettingsPath));
        Assert.Equal(2, migrated.RootElement.GetProperty("SchemeVersion").GetInt32());
        Assert.False(migrated.RootElement.TryGetProperty("Version", out _));
        Assert.False(migrated.RootElement.TryGetProperty("ReterderSkipInputLevel", out _));
    }

    [Theory]
    [InlineData(@"""ReterderSkipInputLevel"":4,""RetarderSkipInputLevel"":2")]
    [InlineData(@"""RetarderSkipInputLevel"":2,""ReterderSkipInputLevel"":4")]
    public void CurrentNameWinsRegardlessOfPropertyOrder(string properties)
    {
        File.WriteAllText(SettingsPath, "{" + properties + "}");
        Assert.Equal(2, new SettingFileManager(SettingsPath).Load().RetarderSkipInputLevel);
    }

    [Fact]
    public void RoundTripsEverySettingAndKeepsCurrentFileUntouchedOnLoad()
    {
        var expected = new Settings();
        foreach (var property in typeof(Settings).GetProperties())
        {
            if (property.PropertyType == typeof(bool))
                property.SetValue(expected, !(bool)property.GetValue(expected)!);
            else if (property.PropertyType == typeof(int))
                property.SetValue(expected, 17);
            else if (property.PropertyType == typeof(string))
                property.SetValue(expected, "PowerToysPage");
        }
        expected.BlinkerDInputJoyStickType = BlinkerJoyStickType.RightStick;
        expected.PowerToysSettings = new()
        {
            [GameType.ETS2] = new() { GameDataFolder = "D:\\ETS2\\Profiles \u30c6\u30b9\u30c8" },
            [GameType.ATS] = new() { GameDataFolder = @"E:\ATS data" },
        };
        var manager = new SettingFileManager(SettingsPath);
        manager.Save(expected);
        var original = File.ReadAllText(SettingsPath);

        var actual = manager.Load();

        Assert.Equivalent(expected, actual, strict: true);
        Assert.Equal(original, File.ReadAllText(SettingsPath));
        Assert.False(File.Exists(SettingsPath + ".bak"));
        Assert.Contains("\"rightStick\"", original);
        manager.Save(actual);
        Assert.Equal(original, File.ReadAllText(SettingsPath));
        Assert.Empty(Directory.GetFiles(directory, "*.tmp"));
    }

    [Theory]
    [InlineData("null")]
    [InlineData("{")]
    [InlineData(@"{""BlinkerDInputJoyStickType"":""not-a-lever""}")]
    public void InvalidSettingsAreNotOverwritten(string original)
    {
        File.WriteAllText(SettingsPath, original);
        Assert.ThrowsAny<JsonException>(() => new SettingFileManager(SettingsPath).Load());
        Assert.Equal(original, File.ReadAllText(SettingsPath));
        Assert.False(File.Exists(SettingsPath + ".bak"));
    }

    [Fact]
    public void FailedReplacementKeepsOriginalAndRemovesTemporaryFile()
    {
        const string original = """{"SchemeVersion":2,"LastShownPage":"AboutPage"}""";
        File.WriteAllText(SettingsPath, original);
        using (File.Open(SettingsPath, FileMode.Open, FileAccess.Read, FileShare.None))
        {
            var error = Record.Exception(() => new SettingFileManager(SettingsPath).Save(new Settings()));
            Assert.True(error is IOException or UnauthorizedAccessException);
        }
        Assert.Equal(original, File.ReadAllText(SettingsPath));
        Assert.Empty(Directory.GetFiles(directory, "*.tmp"));
    }

    [Fact]
    public void ImportsLegacyWindowCoordinatesUsingInvariantCulture()
    {
        const string xml = """
            <configuration><userSettings><ToraConHelper.Properties.Settings>
            <setting name="WindowLeft"><value>-1800.5</value></setting>
            <setting name="WindowTop"><value>12.5</value></setting>
            <setting name="WindowWidth"><value>900.25</value></setting>
            <setting name="WindowHeight"><value>720.5</value></setting>
            </ToraConHelper.Properties.Settings></userSettings></configuration>
            """;
        var culture = System.Globalization.CultureInfo.CurrentCulture;
        try
        {
            System.Globalization.CultureInfo.CurrentCulture = new("fr-FR");
            var bounds = Assert.IsType<WindowBounds>(WindowBounds.ReadLegacy(xml));
            Assert.Equal(-1800.5, bounds.Left);
            Assert.Equal(12.5, bounds.Top);
            Assert.Equal(900.25, bounds.Width);
            Assert.Equal(720.5, bounds.Height);
        }
        finally { System.Globalization.CultureInfo.CurrentCulture = culture; }
    }

    [Theory]
    [InlineData(double.NaN, 800)]
    [InlineData(double.PositiveInfinity, 800)]
    [InlineData(0, 0)]
    [InlineData(0, -800)]
    public void RejectsUnusableWindowBounds(double left, double width) =>
        Assert.Throws<InvalidDataException>(() => new WindowBounds { Left = left, Width = width, Height = 800 }.Validate());
}
