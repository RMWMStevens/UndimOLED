namespace UndimOLED;

/// <summary>The brightness, the frequency and the flash length, as the menu shows and saves them.</summary>
internal sealed record Settings(int Brightness, int Minutes, FlashLength Flash)
{
    public static readonly int[] BrightnessChoices = [3, 4, 5, 6, 7, 8, 9, 10];
    public static readonly int[] MinuteChoices = [1, 2, 3, 4, 5];

    public static readonly Settings Default = new(Brightness: 4, Minutes: 2, Flash: FlashLength.Normal);

    public TimeSpan Interval => TimeSpan.FromMinutes(Minutes);

    /// <summary>How long each fade of a flash takes. The white in between stays 0.2 s.</summary>
    public TimeSpan FadeTime => Flash switch
    {
        FlashLength.Shortest => TimeSpan.FromSeconds(0.25),
        FlashLength.Short => TimeSpan.FromSeconds(0.5),
        FlashLength.Normal => TimeSpan.FromSeconds(1),
        FlashLength.Long => TimeSpan.FromSeconds(2),
        FlashLength.Longest => TimeSpan.FromSeconds(3),
        _ => throw new ArgumentOutOfRangeException(nameof(Flash), Flash, "Unknown flash length"),
    };

    /// <summary>The word of the flash length in lower case, for the tooltip and the log.</summary>
    public string FlashWord => Flash.ToString().ToLowerInvariant();

    /// <summary>The tray tooltip, short by design.</summary>
    public string Tip => $"{Brightness}%, every {Minutes} min, {FlashWord} flash";
}
