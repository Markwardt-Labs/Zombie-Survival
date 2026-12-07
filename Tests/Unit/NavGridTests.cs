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
        CityMap map = CityMap.Generate(3);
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
}
