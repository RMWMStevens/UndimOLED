namespace UndimOLED.Tests;

public class WhitePatternTests
{
    [Theory]
    [InlineData(0.03)]
    [InlineData(0.10)]
    [InlineData(0.25)]
    [InlineData(0.50)]
    [InlineData(1)]
    public void Alpha_AnyOpacity_AveragesToThatOpacity(double opacity) =>
        Assert.Equal(opacity * 255, Block(opacity).Average(alpha => alpha), 0.2);

    [Fact]
    public void Alpha_FullWhite_HasNoPattern() => Assert.All(Block(1), alpha => Assert.Equal(255, alpha));

    // The average brightness of a black screen during the fade. Without the pattern it has 9 levels, 1 apart.
    [Fact]
    public void Alpha_FadeToThreePercent_GrowsInSmallJumps()
    {
        byte[] block = Block(0.03);
        double[] brightness = [.. Enumerable.Range(0, 256).Select(strength => block.Average(alpha => Math.Round(alpha * strength / 255.0)))];
        double largestJump = brightness.Zip(brightness.Skip(1), (from, to) => to - from).Max();

        Assert.InRange(brightness.Distinct().Count(), 50, 256);
        Assert.InRange(largestJump, 0, 0.55);
    }

    private static byte[] Block(double opacity) =>
        [.. from y in Enumerable.Range(0, WhitePattern.Size) from x in Enumerable.Range(0, WhitePattern.Size) select WhitePattern.Alpha(opacity, x, y)];
}
