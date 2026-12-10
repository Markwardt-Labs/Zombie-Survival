namespace Markwardt.ZombieSurvival;

public class OverheadStackTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void AVoiceFromPastTheSideOfTheViewIsShownWhollyInside()
    {
        Rect2 view = new(0f, 0f, 640f, 360f);
        float shift = OverheadStack.Shift(700f, 80f, view);
        (700f + shift + 40f).ShouldBeLessThanOrEqualTo(view.End.X - OverheadStack.Margin);
        float other = OverheadStack.Shift(-50f, 80f, view);
        (-50f + other - 40f).ShouldBeGreaterThanOrEqualTo(OverheadStack.Margin);
        OverheadStack.Heard(700f, view).ShouldBeTrue();
        OverheadStack.Heard(900f, view).ShouldBeFalse();
    }

    [Test]
    public void ABubbleOverlappingTheMarkerRisesAboveIt()
    {
        Rect2 marker = new(-20f, -58f, 40f, 21f);
        Rect2 bubble = new(-30f, -80f, 60f, 27f);
        float lift = OverheadStack.Lift(bubble, marker);
        lift.ShouldBeGreaterThan(0f);
        new Rect2(bubble.Position.X, bubble.Position.Y - lift, bubble.Size.X, bubble.Size.Y).End.Y.ShouldBeLessThanOrEqualTo(marker.Position.Y - OverheadStack.Gap);
    }

    [Test]
    public void BubblesApartFromTheMarkerStayPut()
    {
        Rect2 marker = new(-20f, -58f, 40f, 21f);
        OverheadStack.Lift(new Rect2(-30f, -120f, 60f, 27f), marker).ShouldBe(0f);
        OverheadStack.Lift(new Rect2(100f, -80f, 60f, 27f), marker).ShouldBe(0f);
        OverheadStack.Lift(new Rect2(-30f, -80f, 60f, 27f), new Rect2()).ShouldBe(0f);
    }

    [Test]
    public void ALiftedBubbleDoesNotAskForMoreLift()
    {
        Rect2 marker = new(-20f, -58f, 40f, 21f);
        Rect2 bubble = new(-30f, -80f, 60f, 27f);
        float lift = OverheadStack.Lift(bubble, marker);
        Rect2 settled = new(bubble.Position.X, bubble.Position.Y - lift, bubble.Size.X, bubble.Size.Y);
        OverheadStack.Lift(settled, marker).ShouldBe(0f);
    }

    [Test]
    public void BubblesAreShiftedBackIntoTheViewWithTheirTailOnTheSpeaker()
    {
        Rect2 view = new(0f, 0f, 640f, 360f);
        OverheadStack.Shift(320f, 80f, view).ShouldBe(0f);
        float left = OverheadStack.Shift(10f, 80f, view);
        left.ShouldBeGreaterThan(0f);
        (10f + left - 40f).ShouldBeGreaterThanOrEqualTo(OverheadStack.Margin - 32f);
        left.ShouldBeLessThanOrEqualTo(32f);
        OverheadStack.Shift(635f, 80f, view).ShouldBeLessThan(0f);
        OverheadStack.Shift(10f, 900f, view).ShouldBe(0f);
    }
}
