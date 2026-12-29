namespace UndimOLED.Tests;

/// <summary>These tests are about the files, so they use a real folder.</summary>
public sealed class AppFilesTests : IDisposable
{
    private readonly string _folder = Path.Combine(Path.GetTempPath(), "UndimOLED.Tests-" + Guid.NewGuid());

    public void Dispose() => Directory.Delete(_folder, recursive: true);

    [Fact]
    public void ReadStep_NothingSaved_ReturnsNull() => Assert.Null(new AppFiles(_folder).ReadStep());

    [Fact]
    public void ReadStep_AfterSave_ReturnsTheSameStep()
    {
        new AppFiles(_folder).SaveStep(3);

        Assert.Equal("4", File.ReadAllText(Path.Combine(_folder, "step.txt")));
        Assert.Equal(3, new AppFiles(_folder).ReadStep());
    }

    [Theory]
    [InlineData("0")]
    [InlineData("10")]
    [InlineData("three")]
    public void ReadStep_WrongContent_SaysWhichFileToDelete(string content)
    {
        var files = new AppFiles(_folder);
        File.WriteAllText(Path.Combine(_folder, "step.txt"), content);

        var error = Assert.Throws<InvalidDataException>(() => files.ReadStep());

        Assert.Contains("step.txt", error.Message);
    }
}
