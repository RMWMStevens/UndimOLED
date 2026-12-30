using System.Runtime.InteropServices;

namespace UndimOLED;

/// <summary>Asks Windows what is in front and when the last input was. It never opens another program.</summary>
internal static unsafe class Desktop
{
    // Some games stay a pixel short of the screen on purpose
    private const int EdgeTolerance = 2;

    // The class names of this app's own windows share this prefix
    private const string OwnClassPrefix = "UndimOLED.";

    public static FrontWindow GetFrontWindow() => Describe(NativeMethods.GetForegroundWindow());

    /// <summary>The top-level window at the middle of the main screen. The menu puts the app's own
    /// hidden window in front, so a pick must judge this window instead. Own windows count as
    /// nothing, so the overlay never reads as full screen and cannot stop a flash.</summary>
    // ⚠️ UNCERTAIN: whether WindowFromPoint returns the layered overlay mid-flash or passes
    // through it (WS_EX_TRANSPARENT) to the window beneath; that needs Windows to check.
    // Either way the flash continues. The own-window check stays: without it the overlay
    // reads as full screen where WindowFromPoint does return it.
    public static FrontWindow GetScreenWindow()
    {
        var middle = new NativeMethods.Point
        {
            X = NativeMethods.GetSystemMetrics(NativeMethods.SmCxScreen) / 2,
            Y = NativeMethods.GetSystemMetrics(NativeMethods.SmCyScreen) / 2,
        };
        FrontWindow window = Describe(NativeMethods.GetAncestor(NativeMethods.WindowFromPoint(middle), NativeMethods.GaRoot));
        return IsOwnWindow(window) ? new FrontWindow("", false, false, false) : window;
    }

    /// <summary>True for this app's own windows, which can stand in front of what the user sees.</summary>
    internal static bool IsOwnWindow(FrontWindow window) =>
        window.ClassName.StartsWith(OwnClassPrefix, StringComparison.Ordinal);

    private static FrontWindow Describe(nint window)
    {
        if (window == 0)
            return new FrontWindow("", false, false, false);

        const int MaxClassName = 256;
        char* name = stackalloc char[MaxClassName];
        int length = NativeMethods.GetClassName(window, name, MaxClassName);
        nint style = NativeMethods.GetWindowLongPtr(window, NativeMethods.GwlStyle);
        return new FrontWindow(
            new string(name, 0, length),
            CoversScreen(window),
            (style & NativeMethods.WsCaption) == NativeMethods.WsCaption,
            (style & NativeMethods.WsMaximize) != 0);
    }

    /// <summary>Windows' own check, the one it uses to hold back notifications.</summary>
    public static UserState GetUserState() =>
        NativeMethods.SHQueryUserNotificationState(out UserState state) == 0 ? state : UserState.Unknown;

    public static TimeSpan GetIdleTime()
    {
        var input = new NativeMethods.LastInput { Size = (uint)sizeof(NativeMethods.LastInput) };
        return NativeMethods.GetLastInputInfo(ref input)
            ? TimeSpan.FromMilliseconds(unchecked((uint)Environment.TickCount - input.Time))
            : TimeSpan.Zero;
    }

    private static bool CoversScreen(nint window)
    {
        var monitor = new NativeMethods.MonitorInfo { Size = (uint)sizeof(NativeMethods.MonitorInfo) };
        if (!NativeMethods.GetWindowRect(window, out var area)
            || !NativeMethods.GetMonitorInfo(NativeMethods.MonitorFromWindow(window, NativeMethods.MonitorDefaultToNearest), ref monitor))
        {
            return false;
        }

        return Covers(area, monitor.Screen);
    }

    internal static bool Covers(NativeMethods.Rectangle window, NativeMethods.Rectangle screen) =>
        window.Left <= screen.Left + EdgeTolerance
        && window.Top <= screen.Top + EdgeTolerance
        && window.Right >= screen.Right - EdgeTolerance
        && window.Bottom >= screen.Bottom - EdgeTolerance;
}
