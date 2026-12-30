namespace UndimOLED;

/// <summary>The brightness and the frequency, as the menu shows and saves them.</summary>
internal sealed record Settings(int Brightness, int Minutes)
{
    public static readonly int[] BrightnessChoices = [3, 4, 5, 6, 7, 8, 9, 10];
    public static readonly int[] MinuteChoices = [1, 2, 3, 4, 5];

    public static readonly Settings Default = new(Brightness: 4, Minutes: 2);

    public TimeSpan Interval => TimeSpan.FromMinutes(Minutes);

    /// <summary>The tray tooltip, short by design.</summary>
    public string Tip => $"{Brightness}%, every {Minutes} min";
}
