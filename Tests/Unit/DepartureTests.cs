namespace Markwardt.ZombieSurvival;

public class DepartureTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void SomeoneLeavingWalksAwayFromTheWatcherTowardTheLane()
    {
        DepartureRules.Away(500f, 300f).ShouldBe(1f);
        DepartureRules.Away(200f, 300f).ShouldBe(-1f);

        Vector2 next = DepartureRules.Step(new Vector2(500f, 250f), 1f, 280f, 1f);

        next.X.ShouldBe(500f + DepartureRules.Speed);
        next.Y.ShouldBe(250f + (DepartureRules.Speed * 0.5f));
        DepartureRules.Step(new Vector2(0f, 279f), -1f, 280f, 1f).Y.ShouldBe(280f);
    }

    [Test]
    public void NothingIsClearedWhileItIsInView()
    {
        DepartureRules.WalkerGone(1f, true, true).ShouldBeFalse();
        DepartureRules.WalkerGone(1f, true, false).ShouldBeTrue();
        DepartureRules.WalkerGone(1f, false, true).ShouldBeTrue();
        DepartureRules.WalkerGone(DepartureRules.LongestSeconds, true, true).ShouldBeTrue();

        DepartureRules.Cleared(false, false, true, true).ShouldBeFalse();
        DepartureRules.Cleared(true, false, true, true).ShouldBeTrue();
        DepartureRules.Cleared(true, true, true, true).ShouldBeFalse();
        DepartureRules.Cleared(true, true, true, false).ShouldBeTrue();
        DepartureRules.Cleared(true, true, false, true).ShouldBeTrue();
    }
}
