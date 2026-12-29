namespace UndimOLED.Tests;

public class StepTests
{
    [Fact]
    public void All_TheLadder_EndsAtWhiteTenPercent()
    {
        Assert.Equal(9, Step.All.Count);
        Assert.Equal(StepKind.MovingBlock, Step.All[0].Kind);
        Assert.Equal(StepKind.DarkWindow, Step.All[1].Kind);

        // Step 3 is white 4%, so a saved 3 in step.txt needs no change
        for (int index = 2; index < Step.All.Count; index++)
        {
            Assert.Equal(StepKind.White, Step.All[index].Kind);
            Assert.Equal((index + 2) / 100.0, Step.All[index].Opacity, 3);
            Assert.Equal(200, Step.All[index].Milliseconds);
        }
    }
}
