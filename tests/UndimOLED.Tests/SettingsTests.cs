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
    public void Default_Is4PercentEvery2MinutesAndANormalFlash()
    {
        Assert.Equal(4, Settings.Default.Brightness);
        Assert.Equal(2, Settings.Default.Minutes);
        Assert.Equal(FlashLength.Normal, Settings.Default.Flash);
        Assert.Equal("4%, every 2 min, normal flash", Settings.Default.Tip);
        Assert.Equal(TimeSpan.FromMinutes(2), Settings.Default.Interval);
    }

    [Theory]
    [InlineData("Shortest", 0.25, 0.7)]
    [InlineData("Short", 0.5, 1.2)]
    [InlineData("Normal", 1, 2.2)]
    [InlineData("Long", 2, 4.2)]
    [InlineData("Longest", 3, 6.2)]
    public void FadeTime_EachLength_MatchesThePlannedTimes(string word, double fadeSeconds, double wholeSeconds)
    {
        var settings = new Settings(4, 2, Enum.Parse<FlashLength>(word));

        Assert.Equal(TimeSpan.FromSeconds(fadeSeconds), settings.FadeTime);
        Assert.Equal(TimeSpan.FromSeconds(wholeSeconds), 2 * settings.FadeTime + FlashPlayer.Shown);
    }

    [Fact]
    public void Tip_WithLong_NamesTheLengthInLowerCase() =>
        Assert.Equal("4%, every 2 min, long flash", new Settings(4, 2, FlashLength.Long).Tip);
}
