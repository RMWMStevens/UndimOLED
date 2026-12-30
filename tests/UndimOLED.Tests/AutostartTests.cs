namespace UndimOLED.Tests;

public class AutostartTests
{
    [Theory]
    [InlineData("\"C:\\Tools\\UndimOLED.exe\"", "C:\\Tools\\UndimOLED.exe", true)]
    [InlineData("C:\\Tools\\UndimOLED.exe", "C:\\Tools\\UndimOLED.exe", true)]
    [InlineData("\"c:\\tools\\undimoled.exe\"", "C:\\Tools\\UndimOLED.exe", true)]
    [InlineData("\"C:\\Tools\\Other.exe\"", "C:\\Tools\\UndimOLED.exe", false)]
    [InlineData("\"C:\\Old\\UndimOLED.exe\"", "C:\\Tools\\UndimOLED.exe", false)]
    public void NamesThisExe_Value_MatchesOnlyThisExe(string data, string exePath, bool expected) =>
        Assert.Equal(expected, Autostart.NamesThisExe(data, exePath));
}
