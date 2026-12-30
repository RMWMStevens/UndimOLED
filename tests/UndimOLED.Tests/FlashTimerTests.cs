using Microsoft.Extensions.Time.Testing;

namespace UndimOLED.Tests;

public class FlashTimerTests
{
    private readonly FakeTimeProvider _clock = new();
    private static readonly TimeSpan TwoMinutes = TimeSpan.FromMinutes(2);
    private static readonly FrontWindow Game = new("Game", CoversScreen: true, HasCaption: false, IsMaximized: false);
    private static readonly FrontWindow Terminal = new("CASCADIA_HOSTING_WINDOW_CLASS", CoversScreen: false, HasCaption: true, IsMaximized: false);

    [Fact]
    public void IsDue_NeverFlashed_IsTrue()
    {
        Assert.True(new FlashTimer(_clock).IsDue(TwoMinutes));
    }

    [Fact]
    public void Tick_Flashed_NotDueAgainUntilTheIntervalPasses()
    {
        var timer = new FlashTimer(_clock);
        Assert.True(timer.Tick(null, TwoMinutes));

        // The flash stops halfway. The attempt still counts, so the next tick does not flash again
        _clock.Advance(TimeSpan.FromSeconds(5));
        Assert.False(timer.Tick(null, TwoMinutes));

        _clock.Advance(TwoMinutes - TimeSpan.FromSeconds(6));
        Assert.False(timer.Tick(null, TwoMinutes));

        _clock.Advance(TimeSpan.FromSeconds(1));
        Assert.True(timer.Tick(null, TwoMinutes));
    }

    [Fact]
    public void Tick_FullScreen_RestartsTheIntervalSoNoFlashComesRightOnAltTab()
    {
        var timer = new FlashTimer(_clock);
        Assert.True(timer.Tick(null, TwoMinutes));
        _clock.Advance(TimeSpan.FromMinutes(1));

        // In the game, before the interval is over: no flash, and the interval starts over
        Assert.False(timer.Tick(InGame(), TwoMinutes));
        _clock.Advance(TimeSpan.FromMinutes(1));
        Assert.False(timer.Tick(InGame(), TwoMinutes));

        // Out of the game: no flash until a full interval after the last sighting of the game
        _clock.Advance(TwoMinutes - TimeSpan.FromSeconds(1));
        Assert.False(timer.Tick(AtTerminal(), TwoMinutes));
        _clock.Advance(TimeSpan.FromSeconds(1));
        Assert.True(timer.Tick(AtTerminal(), TwoMinutes));
    }

    [Fact]
    public void Tick_StartInFullScreen_DelaysTheFirstFlashUntilAnIntervalAfterAltTab()
    {
        var timer = new FlashTimer(_clock);

        Assert.False(timer.Tick(InGame(), TwoMinutes));
        Assert.False(timer.Tick(AtTerminal(), TwoMinutes));

        _clock.Advance(TwoMinutes);
        Assert.True(timer.Tick(AtTerminal(), TwoMinutes));
    }

    [Fact]
    public void Tick_OtherPauseReasons_LeaveTheIntervalAlone()
    {
        var timer = new FlashTimer(_clock);
        Assert.True(timer.Tick(null, TwoMinutes));
        _clock.Advance(TwoMinutes);

        Assert.False(timer.Tick("locked", TwoMinutes));
        Assert.False(timer.Tick("desktop in front", TwoMinutes));
        Assert.False(timer.Tick("no input", TwoMinutes));

        // The pause ends: the flash is still due, as it was before
        Assert.True(timer.Tick(null, TwoMinutes));
    }

    [Fact]
    public void PickFlash_Normal_FlashesNowAndRestartsTheInterval()
    {
        var timer = new FlashTimer(_clock);
        Assert.True(timer.Tick(null, TwoMinutes));
        _clock.Advance(TimeSpan.FromMinutes(1));

        Assert.True(timer.PickFlash(null));

        // The next flash comes a full interval after the pick, not after the flash before it
        _clock.Advance(TwoMinutes - TimeSpan.FromSeconds(1));
        Assert.False(timer.IsDue(TwoMinutes));
        _clock.Advance(TimeSpan.FromSeconds(1));
        Assert.True(timer.IsDue(TwoMinutes));
    }

    [Fact]
    public void PickFlash_FullScreen_NoFlashAndTheIntervalStays()
    {
        var timer = new FlashTimer(_clock);
        Assert.True(timer.Tick(null, TwoMinutes));
        _clock.Advance(TimeSpan.FromMinutes(1));

        Assert.False(timer.PickFlash(InGame()));

        // The interval still counts from the last flash, not from the pick
        _clock.Advance(TimeSpan.FromMinutes(1));
        Assert.True(timer.IsDue(TwoMinutes));
    }

    [Fact]
    public void IsDue_ShorterInterval_CanBeDueAtTheNextCheck()
    {
        var timer = new FlashTimer(_clock);
        Assert.True(timer.Tick(null, TimeSpan.FromMinutes(5)));
        _clock.Advance(TwoMinutes);

        // A new frequency changes only the interval; the count still runs from the last flash
        Assert.False(timer.IsDue(TimeSpan.FromMinutes(5)));
        Assert.True(timer.IsDue(TwoMinutes));
    }

    private static string? InGame() => PauseRule.Check(Game, UserState.Unknown, TimeSpan.Zero);

    private static string? AtTerminal() => PauseRule.Check(Terminal, UserState.Unknown, TimeSpan.Zero);
}
