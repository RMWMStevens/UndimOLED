using Microsoft.Extensions.Time.Testing;

namespace UndimOLED.Tests;

public class StepPickerTests
{
    private readonly FakeTimeProvider _clock = new();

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

    private static int Press(StepPicker picker)
    {
        int step = picker.Next();
        picker.PressDone();
        return step;
    }
}
