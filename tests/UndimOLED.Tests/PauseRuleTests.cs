namespace UndimOLED.Tests;

public class PauseRuleTests
{
    private static readonly FrontWindow Terminal = new("CASCADIA_HOSTING_WINDOW_CLASS", CoversScreen: false, HasCaption: true, IsMaximized: false);

    [Fact]
    public void Check_NormalWindow_MayRun() => Assert.Null(Check(Terminal));

    [Fact]
    public void Check_MaximizedWindowWithHiddenTaskbar_MayRun() =>
        Assert.Null(Check(new FrontWindow("MozillaWindowClass", CoversScreen: true, HasCaption: true, IsMaximized: true)));

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    public void Check_BorderlessGame_Pauses(bool hasCaption, bool isMaximized) =>
        Assert.Equal(PauseRule.FullScreen, Check(new FrontWindow("Game", CoversScreen: true, hasCaption, isMaximized)));

    [Fact]
    public void Check_WindowsSaysFullScreen_Pauses() =>
        Assert.Equal(PauseRule.FullScreen, Check(Terminal, windowsSaysFullScreen: true));

    [Theory]
    [InlineData("")]
    [InlineData("Progman")]
    [InlineData("WorkerW")]
    public void Check_DesktopInFront_Pauses(string className) =>
        Assert.Equal("desktop in front", Check(new FrontWindow(className, CoversScreen: true, HasCaption: false, IsMaximized: false)));

    [Fact]
    public void Check_Locked_Pauses() => Assert.Equal("locked", Check(Terminal, isLocked: true));

    [Theory]
    [InlineData(299, null)]
    [InlineData(300, "no input")]
    public void Check_IdleTime_PausesAfterFiveMinutes(int seconds, string? expected) =>
        Assert.Equal(expected, PauseRule.Check(Terminal, false, false, TimeSpan.FromSeconds(seconds)));

    private static string? Check(FrontWindow front, bool windowsSaysFullScreen = false, bool isLocked = false) =>
        PauseRule.Check(front, windowsSaysFullScreen, isLocked, TimeSpan.Zero);
}
