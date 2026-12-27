using System.Diagnostics;

namespace UndimOLED;

/// <summary>Shows a step on a screen area. It stops at once when mayContinue says no.</summary>
internal sealed class StepPlayer(int left, int top, int width, int height, Func<bool> mayContinue)
{
    public static readonly TimeSpan FadeTime = TimeSpan.FromSeconds(1);
    private static readonly TimeSpan CheckEvery = TimeSpan.FromMilliseconds(100);

    /// <summary>Returns false when the step was stopped halfway. Only a white step fades.</summary>
    public bool Play(Step step, bool fade)
    {
        var shown = TimeSpan.FromMilliseconds(step.Milliseconds);
        switch (step.Kind)
        {
            case StepKind.MovingBlock:
                const int BlockWidth = 600, BlockHeight = 400;
                int blockTop = top + (height - BlockHeight) / 2;
                using (var block = Overlay.Solid(left, blockTop, BlockWidth, BlockHeight, 128))
                {
                    block.SetStrength(255);
                    return Animate(shown, part => block.MoveTo(left + (int)((width - BlockWidth) * part), blockTop));
                }

            case StepKind.DarkWindow:
                using (var window = Overlay.Solid(left + width / 4, top + height / 4, width / 2, height / 2, 30))
                {
                    window.SetStrength(255);
                    return Animate(shown, _ => { });
                }

            default:
                using (var white = Overlay.White(left, top, width, height, step.Opacity))
                {
                    if (fade && !Animate(FadeTime, part => white.SetStrength(FadeStrength(part))))
                        return false;

                    white.SetStrength(255);
                    return Animate(shown, _ => { })
                        && (!fade || Animate(FadeTime, part => white.SetStrength(FadeStrength(1 - part))));
                }
        }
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
