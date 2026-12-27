namespace UndimOLED;

/// <summary>Says when the tool must leave the screen alone.</summary>
internal static class PauseRule
{
    public const string FullScreen = "full-screen app or game";
    public static readonly TimeSpan IdleAfter = TimeSpan.FromMinutes(5);

    /// <summary>Returns why nothing may be shown now, or null.</summary>
    public static string? Check(FrontWindow front, UserState user, TimeSpan idle)
    {
        if (user == UserState.NotPresent)
            return "locked";

        if (front.ClassName is "" or "Progman" or "WorkerW")
            return "desktop in front";

        if (user is UserState.FullScreenDirect3D or UserState.Presentation || IsFullScreen(front))
            return FullScreen;

        return idle >= IdleAfter ? "no input" : null;
    }

    // With a hidden taskbar a maximized window covers the screen too, but it is maximized and keeps its
    // caption style. A borderless game misses at least one of those two.
    private static bool IsFullScreen(FrontWindow front) =>
        front.CoversScreen && !(front.HasCaption && front.IsMaximized);
}
