using System.Diagnostics;

namespace UndimOLED;

/// <summary>Shows a white flash on a screen area. It stops at once when mayContinue says no.</summary>
internal sealed class FlashPlayer(int left, int top, int width, int height, Func<bool> mayContinue)
{
    public static readonly TimeSpan FadeTime = TimeSpan.FromSeconds(1);
    public static readonly TimeSpan Shown = TimeSpan.FromMilliseconds(200);
    private static readonly TimeSpan CheckEvery = TimeSpan.FromMilliseconds(100);

    /// <summary>Returns false when the flash was stopped halfway. It fades in and out.</summary>
    public bool Play(double opacity)
    {
        using var white = Overlay.White(left, top, width, height, opacity);
        // The fade ends at full strength and draws it, so the flash itself only waits
        return Animate(FadeTime, part => white.SetStrength(FadeStrength(part)))
            && Animate(Shown, _ => { })
            && Animate(FadeTime, part => white.SetStrength(FadeStrength(1 - part)));
    }

    /// <summary>Starts and ends slowly (smoothstep), so neither end of the fade stands out.</summary>
    internal static byte FadeStrength(double part) => (byte)Math.Round(255 * part * part * (3 - 2 * part));

    // Draws once per screen refresh. The time decides how far the animation is, so a missed frame does not slow it down.
    private bool Animate(TimeSpan duration, Action<double> draw)
    {
        long start = Stopwatch.GetTimestamp();
        TimeSpan nextCheck = CheckEvery;
        while (true)
        {
            TimeSpan elapsed = Stopwatch.GetElapsedTime(start);
            if (elapsed >= duration)
            {
                draw(1);
                return true;
            }

            if (elapsed >= nextCheck)
            {
                nextCheck = elapsed + CheckEvery;
                if (!mayContinue())
                    return false;
            }

            draw(elapsed / duration);
            if (!MessageLoop.HandleWaiting())
                return false;

            // Without screen composition (a locked or remote session) there is no refresh to wait for
            if (NativeMethods.DwmFlush() != 0)
                Thread.Sleep(10);
        }
    }
}
