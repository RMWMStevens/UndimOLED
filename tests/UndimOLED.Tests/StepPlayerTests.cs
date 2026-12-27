namespace UndimOLED.Tests;

/// <summary>Shows real windows, far outside the visible screen.</summary>
public class StepPlayerTests
{
    private const int OffScreen = -30000;

    public static TheoryData<int> Steps => [.. Enumerable.Range(0, Step.All.Count)];

    [Theory]
    [MemberData(nameof(Steps))]
    public void Play_EachStep_Finishes(int step) => Assert.True(Player(() => true).Play(Step.All[step], fade: false));

    [Fact]
    public void Play_WithFade_Finishes() => Assert.True(Player(() => true).Play(Step.All[2], fade: true));

    [Fact]
    public void Play_GameStartsHalfway_StopsAtOnce()
    {
        int checks = 0;

        bool finished = Player(() => ++checks < 3).Play(Step.All[2], fade: true);

        Assert.False(finished);
        Assert.Equal(3, checks);
    }

    [Fact]
    public void FadeStrength_WholeFade_GoesFromNothingToFullAndNeverBack()
    {
        byte[] strengths = [.. Enumerable.Range(0, 101).Select(i => StepPlayer.FadeStrength(i / 100.0))];

        Assert.Equal(0, strengths[0]);
        Assert.Equal(255, strengths[100]);
        Assert.Equal(strengths.Order(), strengths);
    }

    private static StepPlayer Player(Func<bool> mayContinue) => new(OffScreen, OffScreen, 1920, 1080, mayContinue);
}
