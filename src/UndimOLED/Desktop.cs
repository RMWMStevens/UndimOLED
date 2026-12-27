using System.Runtime.InteropServices;

namespace UndimOLED;

/// <summary>Asks Windows what is in front and when the last input was. It never opens another program.</summary>
internal static unsafe class Desktop
{
    // Some games stay a pixel short of the screen on purpose
    private const int EdgeTolerance = 2;

    public static FrontWindow GetFrontWindow()
    {
        nint window = NativeMethods.GetForegroundWindow();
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

    /// <summary>Windows' own check, the one it uses to hold back notifications during a game.</summary>
    public static bool WindowsSaysFullScreen()
    {
        return NativeMethods.SHQueryUserNotificationState(out int state) == 0
            && state is NativeMethods.QunsBusy or NativeMethods.QunsRunningD3dFullScreen or NativeMethods.QunsPresentationMode;
    }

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

        return area.Left <= monitor.Screen.Left + EdgeTolerance
            && area.Top <= monitor.Screen.Top + EdgeTolerance
            && area.Right >= monitor.Screen.Right - EdgeTolerance
            && area.Bottom >= monitor.Screen.Bottom - EdgeTolerance;
    }
}
