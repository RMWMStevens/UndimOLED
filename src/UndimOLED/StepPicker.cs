namespace UndimOLED;

/// <summary>Decides which step comes next, and when the saved step is due again.</summary>
internal sealed class StepPicker(TimeProvider clock, int? saved)
{
    public static readonly TimeSpan RepeatEvery = TimeSpan.FromMinutes(2);

    /// <summary>A press this long after the last one is about a new dim.</summary>
    public static readonly TimeSpan NewDimAfter = TimeSpan.FromMinutes(1);

    private int? _last;
    private long? _lastPress;
    private long? _lastRun;

    /// <summary>Index of the step that worked, or null when none is saved.</summary>
    public int? Saved { get; private set; } = saved;

    public TimeSpan? SinceLastRun => _lastRun is { } run ? clock.GetElapsedTime(run) : null;

    public bool RepeatIsDue => Saved is not null && (SinceLastRun is not { } since || since >= RepeatEvery);

    /// <summary>Returns the step a timer tick must flash, or null.
    /// Full screen restarts the interval, so a flash never comes right on alt-tab.
    /// A returned step counts as run, also when the flash stops halfway.</summary>
    public int? RepeatTick(string? pauseReason)
    {
        if (pauseReason == PauseRule.FullScreen)
        {
            RunDone();
            return null;
        }

        if (pauseReason is not null || !RepeatIsDue)
            return null;

        RunDone();
        return Saved;
    }

    /// <summary>Returns the next stronger step. A new dim starts just above the saved step.</summary>
    public int Next()
    {
        if (_lastPress is not { } press || clock.GetElapsedTime(press) > NewDimAfter)
            _last = Saved;

        _last = _last is { } last ? (last + 1) % Step.All.Count : 0;
        return _last.Value;
    }

    public void PressDone()
    {
        _lastPress = clock.GetTimestamp();
        RunDone();
    }

    public void RunDone() => _lastRun = clock.GetTimestamp();

    /// <summary>Saves the last tried step. Returns false when no step was tried yet.</summary>
    public bool Confirm()
    {
        if (_lastPress is null)
            return false;

        Saved = _last;
        return true;
    }
}
