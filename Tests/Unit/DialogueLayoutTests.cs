namespace Markwardt.ZombieSurvival;

public class DialogueLayoutTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void TheTextColumnTakesTheWidestWidthThatFits()
    {
        DialogueLayout.TextWidth(1000f, 80f, 430f, 200f).ShouldBe(430f);
        DialogueLayout.TextWidth(400f, 80f, 430f, 200f).ShouldBe(320f);
    }

    [Test]
    public void TheTextColumnNeverGetsNarrowerThanTheLeastWidth()
    {
        DialogueLayout.TextWidth(150f, 80f, 430f, 200f).ShouldBe(200f);
        DialogueLayout.TextWidth(-10f, 80f, 430f, 200f).ShouldBe(200f);
    }

    [Test]
    public void TheTextColumnIsAWholeNumberOfPixels()
    {
        DialogueLayout.TextWidth(333.7f, 80f, 430f, 200f).ShouldBe(253f);
    }

    [Test]
    public void AShortListOfChoicesIsShownWhole()
    {
        DialogueLayout.ListHeight(60f, 60f, 140f, 48f).ShouldBe(60f);
    }

    [Test]
    public void ALongListOfChoicesStopsAtItsFirstRowsOrTheFreeHeight()
    {
        DialogueLayout.ListHeight(300f, 100f, 140f, 48f).ShouldBe(100f);
        DialogueLayout.ListHeight(300f, 100f, 71.4f, 48f).ShouldBe(72f);
        DialogueLayout.ListHeight(300f, 100f, 10f, 48f).ShouldBe(48f);
    }
}
