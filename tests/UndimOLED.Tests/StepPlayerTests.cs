using System.Runtime.InteropServices;

namespace UndimOLED.Tests;

/// <summary>Shows real windows, far outside the visible screen.</summary>
public partial class StepPlayerTests
{
    private const int OffScreen = -30000;

    public static TheoryData<int> Steps => [.. Enumerable.Range(0, Step.All.Count)];

    [Theory]
    [MemberData(nameof(Steps))]
    public void Play_EachStep_Finishes(int step) => Assert.True(Player(() => true).Play(Step.All[step], fade: false));

    [Fact]
    public void Play_WithFade_Finishes() => Assert.True(Player(() => true).Play(Step.All[2], fade: true));

    [Fact]
    public void Play_GameStartsHalfway_StopsAtOnce()
    {
        int checks = 0;

        bool finished = Player(() => ++checks < 3).Play(Step.All[2], fade: true);

        Assert.False(finished);
        Assert.Equal(3, checks);
        Assert.False(OwnOverlayIsOpen());
    }

    [Fact]
    public void Play_ExitDuringAStep_StopsAndKeepsTheExitForTheMainLoop()
    {
        bool finished = true, mayGoOn = true;

        // Its own thread, because the exit message stays behind in the queue of the thread
        var thread = new Thread(() =>
        {
            NativeMethods.PostQuitMessage(0);
            finished = Player(() => true).Play(Step.All[2], fade: true);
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
        byte[] strengths = [.. Enumerable.Range(0, 101).Select(i => StepPlayer.FadeStrength(i / 100.0))];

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

    private static StepPlayer Player(Func<bool> mayContinue) => new(OffScreen, OffScreen, 1920, 1080, mayContinue);
}
