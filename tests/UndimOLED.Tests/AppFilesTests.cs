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
    }

    [Fact]
    public void ReadSettings_AfterSave_ReturnsTheSame()
    {
        new AppFiles(_folder).SaveSettings(new Settings(7, 3));

        Assert.Equal("7\n3\n", File.ReadAllText(Path.Combine(_folder, "settings.txt")));
        Assert.Equal(new Settings(7, 3), new AppFiles(_folder).ReadSettings());
    }

    [Theory]
    [InlineData("")]
    [InlineData("4")]
    [InlineData("4\n2\n3")]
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
