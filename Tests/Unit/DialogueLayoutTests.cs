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

        // The list ends after a whole choice, never through the middle of one.
        float[] rows = [26f, 26f, 26f, 40f, 26f, 26f];
        DialogueLayout.WholeRows(rows, 5, 300f).ShouldBe(144f);
        DialogueLayout.WholeRows(rows, 5, 100f).ShouldBe(78f);
        DialogueLayout.WholeRows(rows, 5, 118f).ShouldBe(118f);
        DialogueLayout.WholeRows(rows, 5, 10f).ShouldBe(26f);
    }
}
