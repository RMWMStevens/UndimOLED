namespace UndimOLED.Tests;

public class DesktopTests
{
    [Theory]
    [InlineData("UndimOLED.Tray", true)]
    [InlineData("UndimOLED.Overlay", true)]
    [InlineData("Progman", false)]
    [InlineData("", false)]
    public void IsOwnWindow_ClassName_MatchesOnlyTheAppItself(string className, bool expected) =>
        Assert.Equal(expected, Desktop.IsOwnWindow(new FrontWindow(className, CoversScreen: false, HasCaption: false, IsMaximized: false)));

    [Theory]
    [InlineData(0, true)]
    [InlineData(2, true)]
    [InlineData(3, false)]
    public void Covers_WindowThatManyPixelsShort_AllowsTwo(int pixels, bool expected)
    {
        var screen = new NativeMethods.Rectangle { Left = 1920, Top = 0, Right = 3840, Bottom = 1080 };
        var shorter = screen;
        shorter.Bottom -= pixels;
        var narrower = screen;
        narrower.Left += pixels;

        Assert.Equal(expected, Desktop.Covers(shorter, screen));
        Assert.Equal(expected, Desktop.Covers(narrower, screen));
    }
}
