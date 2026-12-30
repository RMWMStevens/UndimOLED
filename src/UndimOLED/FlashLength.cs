namespace UndimOLED;

/// <summary>How long one flash takes, as the menu names and saves it.
/// The values start at 1, so every command id of the menu (FlashBase + value) is above FlashBase.</summary>
internal enum FlashLength
{
    Shortest = 1,
    Short,
    Normal,
    Long,
    Longest,
}
