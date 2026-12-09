namespace Markwardt.ZombieSurvival;

public class NavGridTests(Node testScene) : TestClass(testScene)
{
    private static ZoneInfo Walled()
    {
        ZoneInfo zone = new() { Id = 0, Kind = ZoneKind.Room, Width = 400, Height = 200, Floor = new Rect2(14, 96, 372, 90) };
        zone.Blockers.Add(new Rect2(190, 96, 20, 70));
        return zone;
    }

    private static void ShouldWalkClear(ZoneInfo zone, Vector2 from, List<Vector2> route)
    {
        Vector2 at = from;
        foreach (Vector2 point in route)
        {
            zone.LineClear(at, point).ShouldBeTrue();
            at = point;
        }
    }

    [Test]
    public void RoutesGoAroundAWall()
    {
        ZoneInfo zone = Walled();
        NavGrid grid = new(zone);
        Vector2 from = new(60, 130);
        Vector2 to = new(340, 130);
        zone.LineClear(from, to).ShouldBeFalse();
        List<Vector2>? route = grid.FindPath(from, to);
        route.ShouldNotBeNull();
        route.Count.ShouldBeGreaterThan(1);
        route[^1].ShouldBe(to);
        ShouldWalkClear(zone, from, route);
    }

    [Test]
    public void SealedOffGoalsHaveNoRoute()
    {
        ZoneInfo zone = Walled();
        zone.Blockers.Add(new Rect2(190, 160, 20, 30));
        new NavGrid(zone).FindPath(new Vector2(60, 130), new Vector2(340, 130)).ShouldBeNull();
    }

    [Test]
    public void EveryGateInEveryRoomCanReachEveryOtherGate()
    {
        CityMap map = TestCities.Get(4);
        int checkedRooms = 0;
        foreach (ZoneInfo zone in map.Zones.Where(z => z.IsRoom).Take(60))
        {
            NavGrid grid = map.Navigation(zone.Id);
            foreach (GateInfo a in zone.Gates)
            {
                foreach (GateInfo b in zone.Gates)
                {
                    Vector2 from = zone.Standing(a) + (a.Side.Inward * 6f);
                    Vector2 to = zone.Standing(b) + (b.Side.Inward * 6f);
                    List<Vector2>? route = grid.FindPath(from, to);
                    route.ShouldNotBeNull($"{zone.Name} {a.Side} to {b.Side}");
                }
            }

            checkedRooms++;
        }

        checkedRooms.ShouldBeGreaterThan(20);
    }

    [Test]
    public void CanReachAnswersLikeASearchWithNoLimitAndTheRegionsLabelEachAreaOnce()
    {
        ZoneInfo zone = Walled();
        NavGrid open = new(zone);
        NavGrid cut = open.WithBlockers([new Rect2(300, 96, 24, 90)]);
        Vector2[] points = [new(40, 120), new(60, 170), new(150, 130), new(250, 110), new(280, 175), new(340, 130), new(360, 100), new(500, 500)];
        foreach (NavGrid grid in new[] { open, cut })
        {
            foreach (Vector2 from in points)
            {
                foreach (Vector2 to in points)
                {
                    grid.CanReach(from, to).ShouldBe(grid.FindPath(from, to, 40000) != null, $"{from} to {to}");
                }
            }
        }

        cut.CanReach(new Vector2(60, 130), new Vector2(360, 130)).ShouldBeFalse();
        open.CanReach(new Vector2(60, 130), new Vector2(360, 130)).ShouldBeTrue();
        cut.Region(new Vector2(60, 130)).ShouldNotBe(cut.Region(new Vector2(360, 130)));
        open.Region(new Vector2(60, 130)).ShouldBe(open.Region(new Vector2(360, 130)));
        NavGrid street = TestCities.Get(4).Navigation(1);
        street.Region(new Vector2(200, CityMap.LaneY)).ShouldBeGreaterThan(0);
    }
}
