namespace Markwardt.ZombieSurvival;

public class DoorPushTests(Node testScene) : TestClass(testScene)
{
    private static readonly Doorway vertical = new(100f, 200f, 28f);

    private static readonly Doorway horizontal = new(300f, 100f, 28f, true);

    private static readonly Func<Vector2, bool> anywhere = static _ => true;

    [Test]
    public void AWallRunningFrontToBackPushesToTheNearerSideAlongX()
    {
        Rect2 area = DoorPush.Area(vertical);
        Vector2 left = DoorPush.Destination(vertical, new Vector2(97f, 190f), anywhere);
        left.Y.ShouldBe(190f);
        left.X.ShouldBeLessThan(area.Position.X);
        Vector2 right = DoorPush.Destination(vertical, new Vector2(104f, 220f), anywhere);
        right.Y.ShouldBe(220f);
        right.X.ShouldBeGreaterThan(area.End.X);
    }

    [Test]
    public void AWallRunningSideToSidePushesToTheNearerSideAlongY()
    {
        Rect2 area = DoorPush.Area(horizontal);
        Vector2 back = DoorPush.Destination(horizontal, new Vector2(310f, 98f), anywhere);
        back.X.ShouldBe(310f);
        back.Y.ShouldBeLessThan(area.Position.Y);
        Vector2 front = DoorPush.Destination(horizontal, new Vector2(280f, 112f), anywhere);
        front.X.ShouldBe(280f);
        front.Y.ShouldBeGreaterThan(area.End.Y);
    }

    [Test]
    public void TheDestinationIsNeverInsideTheDoorOrItsBodyReach()
    {
        foreach (Doorway doorway in new[] { vertical, horizontal })
        {
            Rect2 area = DoorPush.Area(doorway);
            for (float x = area.Position.X; x < area.End.X; x += 1.5f)
            {
                for (float y = area.Position.Y; y < area.End.Y; y += 1.5f)
                {
                    Vector2 foot = new(x, y);
                    Vector2 spot = DoorPush.Destination(doorway, foot, anywhere);
                    area.HasPoint(spot).ShouldBeFalse($"{foot} to {spot}");
                    doorway.Block.HasPoint(spot).ShouldBeFalse();
                }
            }
        }
    }

    [Test]
    public void AFootFlushAgainstAShutDoorIsNotInsideItButOneInTheGapIs()
    {
        Rect2 area = DoorPush.Area(vertical);
        DoorPush.Inside(vertical, new Vector2(area.Position.X, 200f)).ShouldBeFalse();
        DoorPush.Inside(vertical, new Vector2(area.End.X + 1f, 200f)).ShouldBeFalse();
        DoorPush.Inside(vertical, new Vector2(100f, 200f)).ShouldBeTrue();
        DoorPush.Inside(vertical, new Vector2(100f, 150f)).ShouldBeFalse();
        DoorPush.Inside(horizontal, new Vector2(300f, 100f)).ShouldBeTrue();
        DoorPush.Inside(horizontal, new Vector2(300f, 140f)).ShouldBeFalse();
    }

    [Test]
    public void ABlockedNearerSideFallsBackToTheOtherSideThenToTheNearerOneAnyway()
    {
        Rect2 area = DoorPush.Area(vertical);
        Vector2 foot = new(97f, 200f);
        Vector2 other = DoorPush.Destination(vertical, foot, spot => spot.X > 100f);
        other.X.ShouldBeGreaterThan(area.End.X);
        Vector2 none = DoorPush.Destination(vertical, foot, static _ => false);
        none.X.ShouldBeLessThan(area.Position.X);
        Vector2 further = DoorPush.Destination(vertical, foot, spot => spot.X < area.Position.X - DoorPush.Step);
        further.X.ShouldBeLessThan(area.Position.X - DoorPush.Step);
    }

    [Test]
    public void SomeoneExactlyInTheMiddleGoesToTheTieSide()
    {
        Vector2 middle = new(100f, 200f);
        DoorPush.SideOf(vertical, middle).ShouldBe(0);
        DoorPush.Destination(vertical, middle, anywhere, -1).X.ShouldBeLessThan(100f);
        DoorPush.Destination(vertical, middle, anywhere, 1).X.ShouldBeGreaterThan(100f);
        DoorPush.SideOf(vertical, new Vector2(90f, 200f)).ShouldBe(-1);
        DoorPush.SideOf(vertical, new Vector2(110f, 200f)).ShouldBe(1);
    }

    [Test]
    public void EveryDoorwayOfACityPushesIntoWalkableGroundInsideTheFloor()
    {
        CityMap map = TestCities.Get(15);
        int checkedDoorways = 0;
        foreach (ZoneInfo zone in map.Zones.Where(z => z.Doorways.Count > 0).Take(40))
        {
            Func<int, bool>? before = zone.DoorShut;
            zone.DoorShut = static _ => true;
            try
            {
                foreach (Doorway doorway in zone.Doorways)
                {
                    Rect2 block = doorway.Block;
                    foreach (Vector2 foot in new[] { block.GetCenter(), block.Position + new Vector2(2f, 2f), block.End - new Vector2(2f, 2f) })
                    {
                        if (!zone.Floor.HasPoint(foot))
                        {
                            continue;
                        }

                        Vector2 spot = DoorPush.Destination(doorway, foot, p => zone.CanStandBody(p));
                        zone.Floor.HasPoint(spot).ShouldBeTrue();
                        block.HasPoint(spot).ShouldBeFalse();
                        DoorPush.Inside(doorway, spot).ShouldBeFalse();
                    }

                    checkedDoorways++;
                }
            }
            finally
            {
                zone.DoorShut = before;
            }
        }

        checkedDoorways.ShouldBeGreaterThan(0);
    }
}
