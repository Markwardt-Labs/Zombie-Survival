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
}
