namespace Markwardt.ZombieSurvival;

public class ActionMarkerTests(Node testScene) : TestClass(testScene)
{
    private static readonly Rect2 screen = new(0f, 0f, 640f, 360f);

    private static readonly Vector2 size = new(40f, 16f);

    [Test]
    public void TheMarkerIsLiftedOffTheHeadOfTheOneReadingIt()
    {
        Rect2 screen = new(0f, 0f, 640f, 360f);
        Vector2 size = new(60f, 16f);
        ActionAnchor door = new(new Vector2(300f, 300f), 30f);
        Rect2 player = OcclusionRules.Box(new Vector2(305f, 280f), 12f, ActionMarkerLayout.FigureHeight);
        Vector2 spot = ActionMarkerLayout.Place(door, size, screen, player);
        player.Intersects(new Rect2(spot.X - (size.X / 2f), spot.Y - size.Y, size)).ShouldBeFalse();
        spot.Y.ShouldBe(player.Position.Y - ActionMarkerLayout.FigureGap);
        ActionMarkerLayout.Place(door, size, screen, OcclusionRules.Box(new Vector2(400f, 280f), 12f, ActionMarkerLayout.FigureHeight)).ShouldBe(ActionMarkerLayout.Place(door, size, screen));
    }

    [Test]
    public void WordsInTheWorldStayBrightInAnUnlitRoom()
    {
        foreach (Color ambient in new[] { DayCycle.InteriorAmbientAt(23f), DayCycle.InteriorAmbientAt(12f), DayCycle.AmbientAt(23f), DayCycle.UndergroundAmbient, Colors.White })
        {
            Color counter = ActionMarkerLayout.Counter(ambient);
            (ambient.R * counter.R).ShouldBe(1f, 0.001f);
            (ambient.G * counter.G).ShouldBe(1f, 0.001f);
            (ambient.B * counter.B).ShouldBe(1f, 0.001f);
        }
    }

    [Test]
    public void TheMarkerHoversAboveTheTopOfTheTarget()
    {
        Vector2 spot = ActionMarkerLayout.Place(new ActionAnchor(new Vector2(300f, 200f), 40f), size, screen);
        spot.X.ShouldBe(300f);
        spot.Y.ShouldBe(200f - 40f - ActionMarkerLayout.Gap);
        ActionMarkerLayout.Place(new ActionAnchor(new Vector2(300f, 200f), 80f), size, screen).Y.ShouldBeLessThan(spot.Y);
    }

    [Test]
    public void TheMarkerIsKeptInsideTheView()
    {
        float half = size.X / 2f;
        ActionMarkerLayout.Place(new ActionAnchor(new Vector2(-50f, 200f), 30f), size, screen).X.ShouldBe(ActionMarkerLayout.Margin + half);
        ActionMarkerLayout.Place(new ActionAnchor(new Vector2(900f, 200f), 30f), size, screen).X.ShouldBe(640f - ActionMarkerLayout.Margin - half);
        ActionMarkerLayout.Place(new ActionAnchor(new Vector2(300f, 10f), 60f), size, screen).Y.ShouldBe(ActionMarkerLayout.TopMargin + size.Y);
        ActionMarkerLayout.Place(new ActionAnchor(new Vector2(300f, 900f), 0f), size, screen).Y.ShouldBe(360f - ActionMarkerLayout.Margin);
    }

    [Test]
    public void AMovedViewMovesTheLimits()
    {
        Rect2 view = ActionMarkerLayout.ViewOf(new Vector2(1000f, 180f), new Vector2(640f, 360f), Vector2.One);
        view.Position.ShouldBe(new Vector2(680f, 0f));
        Vector2 spot = ActionMarkerLayout.Place(new ActionAnchor(new Vector2(600f, 200f), 30f), size, view);
        spot.X.ShouldBe(680f + ActionMarkerLayout.Margin + (size.X / 2f));
        ActionMarkerLayout.ViewOf(Vector2.Zero, new Vector2(640f, 360f), new Vector2(2f, 2f)).Size.ShouldBe(new Vector2(320f, 180f));
    }

    [Test]
    public void AMarkerLargerThanTheViewIsCentred()
    {
        Vector2 spot = ActionMarkerLayout.Place(new ActionAnchor(new Vector2(10f, 10f), 5f), new Vector2(700f, 16f), screen);
        spot.X.ShouldBe(320f);
    }

    [Test]
    public void PlateWidthAddsChipsKeycapsAndGaps()
    {
        int one = ActionMarkerLayout.ChipWidth(9);
        one.ShouldBe(ActionIconArt.Size + ActionMarkerLayout.KeyGap + 9);
        ActionMarkerLayout.ChipWidth(0).ShouldBe(ActionIconArt.Size);
        ActionMarkerLayout.PlateWidth([one]).ShouldBe(one + (2 * ActionMarkerLayout.Pad));
        ActionMarkerLayout.PlateWidth([one, one]).ShouldBe((2 * one) + ActionMarkerLayout.ChipGap + (2 * ActionMarkerLayout.Pad));
        ActionMarkerLayout.PlateHeight.ShouldBe(ActionIconArt.Size + (2 * ActionMarkerLayout.Pad));
    }

    [Test]
    public void TheMarkerFadesInQuicklyAndBobsOnePixel()
    {
        ActionMarkerLayout.Opacity(0f).ShouldBe(0f);
        ActionMarkerLayout.Opacity(ActionMarkerLayout.FadeSeconds / 2f).ShouldBe(0.5f, 0.001f);
        ActionMarkerLayout.Opacity(5f).ShouldBe(1f);
        for (float t = 0f; t < 10f; t += 0.1f)
        {
            ActionMarkerLayout.Bob(t).ShouldBeOneOf(0f, -1f);
        }
    }
}
