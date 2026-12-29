namespace UndimOLED;

/// <summary>
/// Makes a fade look smooth. White at 4% is only 10 of the 255 brightness levels, so a plain fade shows 10 jumps.
/// Here each pixel gets a slightly different opacity, so the pixels reach the next level at different moments.
/// </summary>
internal static class WhitePattern
{
    public const int Size = 8;
    private const double MaxSpread = 4;

    /// <summary>Returns the opacity (0 to 255) of a pixel. The average over a block of 8 by 8 is the asked opacity.</summary>
    public static byte Alpha(double opacity, int x, int y)
    {
        double level = opacity * 255;
        double spread = Math.Min(MaxSpread, Math.Min(level / 2, 255 - level));
        double threshold = (Bayer(x, y) + 0.5) / (Size * Size);
        return (byte)Math.Round(level + spread * (2 * threshold - 1));
    }

    // Order 0 to 63 in which the pixels of a block switch, spread out evenly (a Bayer matrix).
    private static int Bayer(int x, int y)
    {
        int order = 0;
        for (int bit = 0; bit < 3; bit++)
        {
            int xBit = (x >> bit) & 1;
            int yBit = (y >> bit) & 1;
            order = (order << 2) | ((xBit ^ yBit) << 1) | yBit;
        }

        return order;
    }
}
