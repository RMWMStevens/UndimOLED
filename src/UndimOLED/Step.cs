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
    /// <summary>From hardly visible to very visible.</summary>
    public static readonly IReadOnlyList<Step> All =
    [
        new("small grey block moves across the screen, 1 s", StepKind.MovingBlock, 1, 1000),
        new("dark window in the middle of the screen, 1 s", StepKind.DarkWindow, 1, 1000),
        new("full screen white 3%, 0.2 s", StepKind.White, 0.03, 200),
        new("full screen white 10%, 0.2 s", StepKind.White, 0.10, 200),
        new("full screen white 25%, 0.2 s", StepKind.White, 0.25, 200),
        new("full screen white 50%, 0.3 s", StepKind.White, 0.50, 300),
        new("full screen white 100%, 0.5 s", StepKind.White, 1, 500),
        new("full screen white 100%, 2 s", StepKind.White, 1, 2000),
    ];
}
