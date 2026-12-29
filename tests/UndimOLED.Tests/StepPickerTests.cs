using Microsoft.Extensions.Time.Testing;

namespace UndimOLED.Tests;

public class StepPickerTests
{
    private readonly FakeTimeProvider _clock = new();
    private static readonly FrontWindow Game = new("Game", CoversScreen: true, HasCaption: false, IsMaximized: false);
    private static readonly FrontWindow Terminal = new("CASCADIA_HOSTING_WINDOW_CLASS", CoversScreen: false, HasCaption: true, IsMaximized: false);

    [Fact]
    public void Next_QuickPresses_GoesThroughAllStepsAndStartsOver()
    {
        var picker = new StepPicker(_clock, null);

        int[] steps = [.. Enumerable.Range(0, Step.All.Count + 1).Select(_ => Press(picker))];

        Assert.Equal([0, 1, 2, 3, 4, 5, 6, 7, 8, 0], steps);
    }

    [Fact]
    public void Next_NewDim_StartsJustAboveTheSavedStep()
    {
        var picker = new StepPicker(_clock, 2);
        Press(picker);
        Press(picker);

        _clock.Advance(StepPicker.NewDimAfter + TimeSpan.FromSeconds(1));

        Assert.Equal(3, Press(picker));
    }

    [Fact]
    public void Confirm_AfterAStep_SavesThatStep()
    {
        var picker = new StepPicker(_clock, null);
        Press(picker);
        Press(picker);

        Assert.True(picker.Confirm());
        Assert.Equal(1, picker.Saved);
    }

    [Fact]
    public void Confirm_BeforeAnyStep_KeepsTheSavedStep()
    {
        var picker = new StepPicker(_clock, 4);

        Assert.False(picker.Confirm());
        Assert.Equal(4, picker.Saved);
    }

    [Fact]
    public void RepeatIsDue_NoSavedStep_IsFalse() => Assert.False(new StepPicker(_clock, null).RepeatIsDue);

    [Fact]
    public void RepeatIsDue_SavedStep_IsTrueAtStartAndAgainAfterTwoMinutes()
    {
        var picker = new StepPicker(_clock, 2);
        Assert.True(picker.RepeatIsDue);

        picker.RunDone();
        _clock.Advance(TimeSpan.FromMinutes(2) - TimeSpan.FromSeconds(1));
        Assert.False(picker.RepeatIsDue);

        _clock.Advance(TimeSpan.FromSeconds(1));
        Assert.True(picker.RepeatIsDue);
    }

    [Fact]
    public void RepeatTick_FlashThatStopsHalfway_CountsAsARun()
    {
        var picker = new StepPicker(_clock, 2);

        Assert.Equal(2, picker.RepeatTick(null));

        // The flash stops halfway. The attempt still counts, so the next tick does not flash again
        _clock.Advance(TimeSpan.FromSeconds(5));
        Assert.Null(picker.RepeatTick(null));

        _clock.Advance(StepPicker.RepeatEvery - TimeSpan.FromSeconds(6));
        Assert.Null(picker.RepeatTick(null));

        _clock.Advance(TimeSpan.FromSeconds(1));
        Assert.Equal(2, picker.RepeatTick(null));
    }

    [Fact]
    public void RepeatTick_FullScreen_RestartsTheIntervalSoNoFlashComesRightOnAltTab()
    {
        var picker = new StepPicker(_clock, 2);
        picker.RunDone();
        _clock.Advance(TimeSpan.FromMinutes(1));

        // In the game, before the interval is over: no flash, and the timer starts over
        Assert.Null(picker.RepeatTick(InGame()));
        _clock.Advance(TimeSpan.FromMinutes(1));
        Assert.Null(picker.RepeatTick(InGame()));

        // Out of the game: no flash until a full interval after the last sighting of the game
        _clock.Advance(StepPicker.RepeatEvery - TimeSpan.FromSeconds(1));
        Assert.Null(picker.RepeatTick(AtTerminal()));
        _clock.Advance(TimeSpan.FromSeconds(1));
        Assert.Equal(2, picker.RepeatTick(AtTerminal()));
    }

    [Fact]
    public void RepeatTick_StartInGame_DelaysTheFirstFlashUntilAnIntervalAfterAltTab()
    {
        var picker = new StepPicker(_clock, 2);

        Assert.Null(picker.RepeatTick(InGame()));
        Assert.Null(picker.RepeatTick(AtTerminal()));

        _clock.Advance(StepPicker.RepeatEvery);
        Assert.Equal(2, picker.RepeatTick(AtTerminal()));
    }

    [Fact]
    public void RepeatTick_OtherPauseReasons_LeaveTheIntervalAlone()
    {
        var picker = new StepPicker(_clock, 2);
        picker.RunDone();
        _clock.Advance(StepPicker.RepeatEvery);

        Assert.Null(picker.RepeatTick("locked"));
        Assert.Null(picker.RepeatTick("no input"));

        // The pause ends: the flash is still due, as it was before
        Assert.Equal(2, picker.RepeatTick(null));
    }

    private static string? InGame() => PauseRule.Check(Game, UserState.Unknown, TimeSpan.Zero);

    private static string? AtTerminal() => PauseRule.Check(Terminal, UserState.Unknown, TimeSpan.Zero);

    private static int Press(StepPicker picker)
    {
        int step = picker.Next();
        picker.PressDone();
        return step;
    }
}
