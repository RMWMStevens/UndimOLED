namespace UndimOLED;

internal enum StepKind
{
    MovingBlock,
    DarkWindow,
    White,
}

/// <summary>One way to wake the monitor. Opacity counts for a white step only.</summary>
internal sealed record Step(string Name, StepKind Kind, double Opacity, int Milliseconds)
{
    /// <summary>From hardly visible to very visible. The white steps stop at 10%: higher is too distracting.</summary>
    public static readonly IReadOnlyList<Step> All =
    [
        new("small grey block moves across the screen, 1 s", StepKind.MovingBlock, 1, 1000),
        new("dark window in the middle of the screen, 1 s", StepKind.DarkWindow, 1, 1000),
        new("full screen white 4%, 0.2 s", StepKind.White, 0.04, 200),
        new("full screen white 5%, 0.2 s", StepKind.White, 0.05, 200),
        new("full screen white 6%, 0.2 s", StepKind.White, 0.06, 200),
        new("full screen white 7%, 0.2 s", StepKind.White, 0.07, 200),
        new("full screen white 8%, 0.2 s", StepKind.White, 0.08, 200),
        new("full screen white 9%, 0.2 s", StepKind.White, 0.09, 200),
        new("full screen white 10%, 0.2 s", StepKind.White, 0.10, 200),
    ];
}
