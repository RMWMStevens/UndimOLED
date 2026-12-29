namespace UndimOLED;

/// <summary>The brightness and the rhythm, as the menu shows and saves them.</summary>
internal sealed record Settings(int Brightness, int Minutes)
{
    public const int DefaultBrightness = 4, DefaultMinutes = 2;

    public static readonly int[] BrightnessChoices = [3, 4, 5, 6, 7, 8, 9, 10];
    public static readonly int[] MinuteChoices = [1, 2, 3, 4, 5];

    public static readonly Settings Default = new(DefaultBrightness, DefaultMinutes);

    public TimeSpan Interval => TimeSpan.FromMinutes(Minutes);

    /// <summary>The tray tooltip, short by design.</summary>
    public string Tip => $"{Brightness}%, every {Minutes} min";
}
