namespace Markwardt.ZombieSurvival;

public class CameraRulesTests(Node testScene) : TestClass(testScene)
{
    private static readonly Vector2 view = CameraRules.ViewSize;

    [Test]
    public void AZoneSmallerThanTheViewStaysCentredOnThatAxis()
    {
        CameraRules.Axis(300f, 10f, 640f).ShouldBe(150f);
        CameraRules.Axis(300f, 290f, 640f).ShouldBe(150f);
        CameraRules.Axis(640f, 500f, 640f).ShouldBe(320f);
        Vector2 target = CameraRules.Target(500f, 260f, new Vector2(480f, 240f), view);
        target.ShouldBe(new Vector2(250f, 130f));
    }

    [Test]
    public void TheCameraStopsHalfAViewFromEveryEdge()
    {
        Vector2 zone = new(1400f, 700f);
        CameraRules.Target(zone.X, zone.Y, new Vector2(20f, 110f), view).ShouldBe(new Vector2(320f, 180f));
        CameraRules.Target(zone.X, zone.Y, new Vector2(1390f, 690f), view).ShouldBe(new Vector2(1080f, 520f));
        CameraRules.Target(zone.X, zone.Y, new Vector2(20f, 690f), view).ShouldBe(new Vector2(320f, 520f));
        CameraRules.Target(zone.X, zone.Y, new Vector2(1390f, 110f), view).ShouldBe(new Vector2(1080f, 180f));
    }

    [Test]
    public void TheCameraFollowsThePlayerInTheMiddleWithTheLift()
    {
        Vector2 target = CameraRules.Target(1400f, 700f, new Vector2(700f, 350f), view, CameraRules.RoomLift);
        target.ShouldBe(new Vector2(700f, 350f - CameraRules.RoomLift));
        CameraRules.Target(1400f, 700f, new Vector2(701f, 351f), view, CameraRules.RoomLift).ShouldBe(new Vector2(701f, 351f - CameraRules.RoomLift));
    }

    [Test]
    public void AViewNeverShowsOutsideAZoneThatCoversIt()
    {
        foreach (float x in new[] { 0f, 5f, 400f, 900f, 1795f, 1800f })
        {
            foreach (float y in new[] { 0f, 100f, 300f, 600f, 690f, 700f })
            {
                Vector2 target = CameraRules.Target(1800f, 700f, new Vector2(x, y), view, CameraRules.RoomLift);
                (target.X - (view.X / 2f)).ShouldBeGreaterThanOrEqualTo(0f);
                (target.X + (view.X / 2f)).ShouldBeLessThanOrEqualTo(1800f);
                (target.Y - (view.Y / 2f)).ShouldBeGreaterThanOrEqualTo(0f);
                (target.Y + (view.Y / 2f)).ShouldBeLessThanOrEqualTo(700f);
            }
        }
    }

    [Test]
    public void EveryOrdinaryFloorIsLargerThanTheViewSoTheCameraAlwaysFollows()
    {
        foreach (int seed in new[] { 4, 15, 12345 })
        {
            CityMap map = TestCities.Get(seed);
            foreach (ZoneInfo floor in map.Zones.Where(z => z.IsRoom && !map.Buildings[z.BuildingId].IsManor))
            {
                Vector2 near = CameraRules.Target(floor.Width, floor.Height, new Vector2(100f, 150f), view, CameraRules.RoomLift);
                Vector2 far = CameraRules.Target(floor.Width, floor.Height, new Vector2(floor.Width - 100f, floor.Height - 40f), view, CameraRules.RoomLift);
                (far.X - near.X).ShouldBeGreaterThan(0f, floor.Name);
                (far.Y - near.Y).ShouldBeGreaterThan(0f, floor.Name);
            }
        }
    }

    [Test]
    public void TheManorFloorsAreTallerThanTheViewToo()
    {
        CityMap map = TestCities.Get(4);
        foreach (int id in map.Buildings[map.Manor.BuildingId].Rooms)
        {
            map.Zones[id].Height.ShouldBeGreaterThan(view.Y);
            map.Zones[id].Width.ShouldBeGreaterThan(view.X);
        }
    }

    [Test]
    public void TheFollowSettlesOnItsTargetInsteadOfStallingShort()
    {
        Vector2 target = new(300f, 180f);
        Vector2 at = new(296f, 180f);
        for (int i = 0; i < 240; i++)
        {
            at = CameraRules.Step(at, target, 1f / 60f);
        }

        at.ShouldBe(target);
    }

    [Test]
    public void TheFollowJumpsAcrossLongDistancesAndEasesShortOnes()
    {
        Vector2 target = new(1000f, 180f);
        CameraRules.Step(new Vector2(0f, 180f), target, 0.016f).ShouldBe(target);
        Vector2 step = CameraRules.Step(new Vector2(900f, 180f), target, 0.016f);
        step.X.ShouldBeGreaterThan(900f);
        step.X.ShouldBeLessThan(1000f);
    }
}
