namespace UndimOLED;

/// <summary>Decides when a flash is due. The interval counts from the last flash or full-screen sighting.</summary>
internal sealed class FlashTimer(TimeProvider clock)
{
    private long? _lastRun;

    /// <summary>True when no flash has run yet, or the interval has passed since the last one.</summary>
    public bool IsDue(TimeSpan interval) => _lastRun is not { } run || clock.GetElapsedTime(run) >= interval;

    /// <summary>Returns true when a timer tick must flash, and counts it as run.
    /// Full screen restarts the interval, so a flash never comes right on alt-tab.
    /// The other pause reasons skip the flash and leave the interval alone.</summary>
    public bool Tick(string? pauseReason, TimeSpan interval)
    {
        if (pauseReason == PauseRule.FullScreen)
        {
            RunDone();
            return false;
        }

        if (pauseReason is not null || !IsDue(interval))
            return false;

        RunDone();
        return true;
    }

    /// <summary>A brightness or flash length pick flashes at once and restarts the interval.
    /// A full-screen app keeps the screen to itself: no flash, and the interval is left alone.</summary>
    public bool PickFlash(string? pauseReason)
    {
        if (pauseReason == PauseRule.FullScreen)
            return false;

        RunDone();
        return true;
    }

    private void RunDone() => _lastRun = clock.GetTimestamp();
}
