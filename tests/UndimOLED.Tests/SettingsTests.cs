namespace UndimOLED.Tests;

public class SettingsTests
{
    [Fact]
    public void BrightnessChoices_RunsFrom3To10() =>
        Assert.Equal(new[] { 3, 4, 5, 6, 7, 8, 9, 10 }, Settings.BrightnessChoices);

    [Fact]
    public void MinuteChoices_Are1To5() =>
        Assert.Equal(new[] { 1, 2, 3, 4, 5 }, Settings.MinuteChoices);

    [Fact]
    public void Default_Is4PercentEvery2Minutes()
    {
        Assert.Equal(4, Settings.Default.Brightness);
        Assert.Equal(2, Settings.Default.Minutes);
        Assert.Equal("4%, every 2 min", Settings.Default.Tip);
        Assert.Equal(TimeSpan.FromMinutes(2), Settings.Default.Interval);
    }
}
