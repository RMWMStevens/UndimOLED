namespace UndimOLED.Tests;

/// <summary>These tests are about the files, so they use a real folder.</summary>
public sealed class AppFilesTests : IDisposable
{
    private readonly string _folder = Path.Combine(Path.GetTempPath(), "UndimOLED.Tests-" + Guid.NewGuid());

    public void Dispose() => Directory.Delete(_folder, recursive: true);

    [Fact]
    public void ReadSettings_NoFile_ReturnsTheDefaults()
    {
        Settings settings = new AppFiles(_folder).ReadSettings();

        Assert.Equal(4, settings.Brightness);
        Assert.Equal(2, settings.Minutes);
        Assert.Equal(FlashLength.Normal, settings.Flash);
    }

    [Fact]
    public void ReadSettings_AfterSave_ReturnsTheSame()
    {
        new AppFiles(_folder).SaveSettings(new Settings(7, 3, FlashLength.Long));

        Assert.Equal("7\n3\nLong\n", File.ReadAllText(Path.Combine(_folder, "settings.txt")));
        Assert.Equal(new Settings(7, 3, FlashLength.Long), new AppFiles(_folder).ReadSettings());
    }

    [Fact]
    public void ReadSettings_TwoLines_ReadsThemAsANormalFlash()
    {
        // A file from v1.0.4, which had no flash length yet
        var files = new AppFiles(_folder);
        File.WriteAllText(Path.Combine(_folder, "settings.txt"), "7\n3\n");

        Assert.Equal(new Settings(7, 3, FlashLength.Normal), files.ReadSettings());
    }

    [Theory]
    [InlineData("Shortest")]
    [InlineData("Short")]
    [InlineData("Normal")]
    [InlineData("Long")]
    [InlineData("Longest")]
    public void ReadSettings_EachFlashWord_ReadsIt(string word)
    {
        var files = new AppFiles(_folder);
        File.WriteAllText(Path.Combine(_folder, "settings.txt"), $"4\n2\n{word}\n");

        Assert.Equal(Enum.Parse<FlashLength>(word), files.ReadSettings().Flash);
    }

    [Theory]
    [InlineData("")]
    [InlineData("4")]
    [InlineData("4\n2\n3")]
    [InlineData("4\n2\nLong\n5")]
    [InlineData("4\n2\n0")]
    [InlineData("4\n2\nFast")]
    [InlineData("4\n2\nlong")]
    [InlineData("0\n2")]
    [InlineData("11\n2")]
    [InlineData("4\n0")]
    [InlineData("4\n6")]
    [InlineData("three\n2")]
    public void ReadSettings_WrongContent_SaysWhichFileToDelete(string content)
    {
        var files = new AppFiles(_folder);
        File.WriteAllText(Path.Combine(_folder, "settings.txt"), content);

        var error = Assert.Throws<InvalidDataException>(() => files.ReadSettings());

        Assert.Contains("settings.txt", error.Message);
        Assert.Contains("Delete", error.Message);
    }
}
