using System.Diagnostics;
using System.Runtime.InteropServices;

namespace UndimOLED.Tests;

/// <summary>Shows real windows, far outside the visible screen. Off Windows, the tests that open them skip.</summary>
public partial class FlashPlayerTests
{
    private const int OffScreen = -30000;
    private const string NeedsWindows = "Opens real windows through user32; runs on Windows and in CI.";
    private static readonly TimeSpan NormalFade = TimeSpan.FromSeconds(1);

    [Theory]
    [InlineData(0.25)]
    [InlineData(0.5)]
    [InlineData(1.0)]
    [InlineData(2.0)]
    [InlineData(3.0)]
    public void Play_EachFadeTime_TakesAtLeastItsTime(double fadeSeconds)
    {
        Assert.SkipUnless(OperatingSystem.IsWindows(), NeedsWindows);

        var fade = TimeSpan.FromSeconds(fadeSeconds);
        var atLeast = FlashPlayer.Shown + 2 * fade;
        long start = Stopwatch.GetTimestamp();

        Assert.True(Player(() => true, fade).Play(0.04));
        Assert.True(Stopwatch.GetElapsedTime(start) >= atLeast);
    }

    [Fact]
    public void Play_GameStartsHalfway_StopsAtOnce()
    {
        Assert.SkipUnless(OperatingSystem.IsWindows(), NeedsWindows);

        int checks = 0;

        bool finished = Player(() => ++checks < 3).Play(0.04);

        Assert.False(finished);
        Assert.Equal(3, checks);
        Assert.False(OwnOverlayIsOpen());
    }

    [Fact]
    public void Play_ExitDuringAFlash_StopsAndKeepsTheExitForTheMainLoop()
    {
        Assert.SkipUnless(OperatingSystem.IsWindows(), NeedsWindows);

        bool finished = true, mayGoOn = true;

        // Its own thread, because the exit message stays behind in the queue of the thread
        var thread = new Thread(() =>
        {
            NativeMethods.PostQuitMessage(0);
            finished = Player(() => true).Play(0.04);
            mayGoOn = MessageLoop.HandleWaiting();
        });
        thread.Start();
        thread.Join();

        Assert.False(finished);
        Assert.False(mayGoOn);
    }

    [Fact]
    public void FadeStrength_WholeFade_GoesFromNothingToFullAndNeverBack()
    {
        byte[] strengths = [.. Enumerable.Range(0, 101).Select(i => FlashPlayer.FadeStrength(i / 100.0))];

        Assert.Equal(0, strengths[0]);
        Assert.Equal(255, strengths[100]);
        Assert.Equal(strengths.Order(), strengths);
    }

    // UndimOLED itself may run on this PC, so only an overlay of this process counts
    private static bool OwnOverlayIsOpen()
    {
        nint window = 0;
        while ((window = FindWindowEx(0, window, "UndimOLED.Overlay", null)) != 0)
        {
            _ = GetWindowThreadProcessId(window, out int process);
            if (process == Environment.ProcessId)
                return true;
        }

        return false;
    }

    [LibraryImport("user32", EntryPoint = "FindWindowExW", StringMarshalling = StringMarshalling.Utf16)]
    private static partial nint FindWindowEx(nint parent, nint after, string className, string? title);

    [LibraryImport("user32")]
    private static partial uint GetWindowThreadProcessId(nint window, out int process);

    private static FlashPlayer Player(Func<bool> mayContinue, TimeSpan? fadeTime = null) =>
        new(OffScreen, OffScreen, 1920, 1080, mayContinue, fadeTime ?? NormalFade);
}
