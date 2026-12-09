namespace Markwardt.ZombieSurvival;

public class BodyCollisionTests(Node testScene) : TestClass(testScene)
{
    private static readonly int[] seeds = [4, 15, 12345];

    private static ZoneInfo Zone()
    {
        ZoneInfo zone = new() { Id = 0, Kind = ZoneKind.Street, Width = 600, Height = 200, Floor = new Rect2(0, 96, 600, 90) };
        zone.Blockers.Add(new Rect2(100, 120, 40, 12));
        return zone;
    }

    private static Vector2 Walk(ZoneInfo zone, Vector2 from, Vector2 direction, int steps)
    {
        Vector2 at = from;
        for (int i = 0; i < steps; i++)
        {
            Vector2 next = at + direction;
            if (!zone.CanMoveBody(at, next))
            {
                break;
            }

            at = next;
        }

        return at;
    }

    [Test]
    public void ABodyIsStoppedItsHalfWidthFromTheSideOfAPropFromBothSides()
    {
        ZoneInfo zone = Zone();
        float left = Walk(zone, new Vector2(60f, 126f), new Vector2(1f, 0f), 200).X;
        left.ShouldBeLessThanOrEqualTo(100f - ZoneInfo.BodyHalfWidth);
        left.ShouldBeGreaterThanOrEqualTo(100f - ZoneInfo.BodyHalfWidth - 1f);
        float right = Walk(zone, new Vector2(200f, 126f), new Vector2(-1f, 0f), 200).X;
        right.ShouldBeGreaterThanOrEqualTo(140f + ZoneInfo.BodyHalfWidth);
        right.ShouldBeLessThanOrEqualTo(140f + ZoneInfo.BodyHalfWidth + 1f);
        zone.CanStand(new Vector2(left + 1f, 126f)).ShouldBeTrue("the foot alone would have gone on");
    }

    [Test]
    public void ABodyKeepsItsDepthFromTheFrontAndBackOfAProp()
    {
        ZoneInfo zone = Zone();
        float front = Walk(zone, new Vector2(120f, 170f), new Vector2(0f, -1f), 100).Y;
        front.ShouldBeGreaterThanOrEqualTo(132f + Colliders.FrontMargin - 1f);
        float back = Walk(zone, new Vector2(120f, 100f), new Vector2(0f, 1f), 100).Y;
        back.ShouldBeLessThanOrEqualTo(120f - ZoneInfo.BodyHalfDepth);
    }

    [Test]
    public void ABodyCanSlideAlongTheSideOfAProp()
    {
        ZoneInfo zone = Zone();
        Vector2 at = new(100f - ZoneInfo.BodyHalfWidth - 1f, 100f);
        Vector2 end = Walk(zone, at, new Vector2(0f, 1f), 70);
        end.X.ShouldBe(at.X);
        end.Y.ShouldBeGreaterThan(160f);
    }

    [Test]
    public void ABodyThatOverlapsAPropCanWalkOutButNotDeeper()
    {
        ZoneInfo zone = Zone();
        Vector2 inside = new(110f, 130f);
        zone.CanStandBody(inside).ShouldBeFalse();
        zone.CanMoveBody(inside, inside + new Vector2(0f, 1f)).ShouldBeTrue("toward the front, the nearest way out");
        zone.CanMoveBody(inside, inside + new Vector2(0f, -1f)).ShouldBeFalse("deeper in");
        Vector2 out0 = Walk(zone, inside, new Vector2(0f, 1f), 40);
        zone.CanStandBody(out0).ShouldBeTrue();
        Vector2 edge = new(95f, 126f);
        zone.CanStandBody(edge).ShouldBeFalse();
        Walk(zone, edge, new Vector2(-1f, 0f), 10).X.ShouldBeLessThan(edge.X - 5f);
        zone.CanMoveBody(edge, edge + new Vector2(1f, 0f)).ShouldBeFalse();
    }

    [Test]
    public void ABodyStaysOffTheDrawnPartitionWallAndItsPostsAndADoorwayStaysOpen()
    {
        ZoneInfo zone = new() { Id = 0, Kind = ZoneKind.Room, Width = 600, Height = 200, Floor = new Rect2(20, 102, 560, 80) };
        zone.AddPartition(300f, 140f, InteriorGenerator.DoorwayHalfWidth);
        zone.BodyLineClear(new Vector2(260f, 140f), new Vector2(340f, 140f)).ShouldBeTrue();
        float edge = 140f + InteriorGenerator.DoorwayHalfWidth - ZoneInfo.BodyHalfDepth - 1f;
        zone.BodyLineClear(new Vector2(260f, edge), new Vector2(340f, edge)).ShouldBeTrue();
        zone.BodyLineClear(new Vector2(260f, 105f), new Vector2(340f, 105f)).ShouldBeFalse();
        float left = Walk(zone, new Vector2(250f, 105f), new Vector2(1f, 0f), 100).X;
        float right = Walk(zone, new Vector2(350f, 105f), new Vector2(-1f, 0f), 100).X;
        (300f - left - ZoneInfo.BodyHalfWidth).ShouldBeGreaterThanOrEqualTo(12f, "the body edge is past the 16 px frame posts");
        (right - 300f - ZoneInfo.BodyHalfWidth).ShouldBeGreaterThanOrEqualTo(12f);
        left.ShouldBeGreaterThan(300f - ZoneInfo.PartitionHalf - ZoneInfo.BodyHalfWidth - 1.5f);
    }

    [Test]
    public void EveryDoorwayOfTheSharedCitiesCanBeWalkedThroughByABody()
    {
        int checkedDoorways = 0;
        foreach (int seed in seeds)
        {
            foreach (ZoneInfo zone in TestCities.Get(seed).Zones.Where(z => z.IsRoom))
            {
                foreach (Doorway doorway in zone.Doorways)
                {
                    Vector2 side = doorway.Horizontal ? new Vector2(0f, 16f) : new Vector2(16f, 0f);
                    Vector2 middle = new(doorway.X, doorway.Y);
                    zone.BodyLineClear(middle - side, middle + side, true).ShouldBeTrue($"seed {seed} {zone.Name} doorway {doorway.DoorId} at {middle}");
                    checkedDoorways++;
                }
            }
        }

        checkedDoorways.ShouldBeGreaterThan(100);
    }

    [Test]
    public void RoutesOfTheNavigationGridCanBeWalkedByABody()
    {
        int routes = 0;
        foreach (int seed in seeds)
        {
            CityMap map = TestCities.Get(seed);
            foreach (ZoneInfo zone in map.Zones.Where(z => z.Gates.Count >= 2 && z.Kind != ZoneKind.Yard).Take(40))
            {
                NavGrid grid = map.Navigation(zone.Id);
                Vector2 from = zone.Standing(zone.Gates[0]) + (zone.Gates[0].Side.Inward * 6f);
                foreach (GateInfo gate in zone.Gates.Skip(1))
                {
                    Vector2 to = zone.Standing(gate) + (gate.Side.Inward * 6f);
                    List<Vector2>? route = grid.FindPath(from, to);
                    if (route == null)
                    {
                        continue;
                    }

                    Vector2 at = from;
                    foreach (Vector2 point in route)
                    {
                        zone.BodyLineClear(at, point, true).ShouldBeTrue($"seed {seed} {zone.Name} from {at} to {point}");
                        at = point;
                    }

                    routes++;
                }
            }
        }

        routes.ShouldBeGreaterThan(40);
    }

    private static bool SlowBodyLineClear(ZoneInfo zone, Vector2 from, Vector2 to, bool ignoreDoors)
    {
        int steps = Math.Max(1, (int)(from.DistanceTo(to) / 5f));
        Vector2 last = from;
        for (int i = 1; i <= steps; i++)
        {
            Vector2 next = from.Lerp(to, i / (float)steps);
            if (!zone.CanMoveBody(last, next, ignoreDoors))
            {
                return false;
            }

            last = next;
        }

        return true;
    }

    private static bool SlowLineClear(ZoneInfo zone, Vector2 from, Vector2 to, bool ignoreDoors)
    {
        int steps = Math.Max(1, (int)(from.DistanceTo(to) / 5f));
        for (int i = 1; i <= steps; i++)
        {
            if (!zone.CanStand(from.Lerp(to, i / (float)steps), ignoreDoors))
            {
                return false;
            }
        }

        return true;
    }

    [Test]
    public void LineChecksThatLookOnlyAtNearBlockersAgreeWithCheckingEveryBlockerAtEveryStep()
    {
        SeededRandom random = new(77);
        int clear = 0;
        int blocked = 0;
        foreach (int seed in seeds)
        {
            CityMap map = TestCities.Get(seed);
            IEnumerable<ZoneInfo> zones = map.Zones.Where(z => z.IsStreetLike).Take(3).Concat(map.Zones.Where(z => z.IsRoom && z.Doorways.Count > 0).Take(6));
            foreach (ZoneInfo zone in zones)
            {
                zone.DoorShut = id => id % 2 == 0;
                for (int i = 0; i < 120; i++)
                {
                    Vector2 from = new(random.Range(zone.Floor.Position.X, zone.Floor.End.X), random.Range(zone.Floor.Position.Y, zone.Floor.End.Y));
                    float reach = i % 3 == 0 ? 900f : 120f;
                    Vector2 to = new(Math.Clamp(from.X + random.Range(-reach, reach), zone.Floor.Position.X - 20f, zone.Floor.End.X + 20f), random.Range(zone.Floor.Position.Y, zone.Floor.End.Y));
                    foreach (bool ignoreDoors in new[] { false, true })
                    {
                        bool body = zone.BodyLineClear(from, to, ignoreDoors);
                        body.ShouldBe(SlowBodyLineClear(zone, from, to, ignoreDoors), $"seed {seed} {zone.Name} body {from} to {to} doors ignored {ignoreDoors}");
                        zone.LineClear(from, to, ignoreDoors).ShouldBe(SlowLineClear(zone, from, to, ignoreDoors), $"seed {seed} {zone.Name} line {from} to {to} doors ignored {ignoreDoors}");
                        clear += body ? 1 : 0;
                        blocked += body ? 0 : 1;
                    }
                }

                zone.DoorShut = null;
            }
        }

        clear.ShouldBeGreaterThan(50);
        blocked.ShouldBeGreaterThan(50);
    }

    [Test]
    public void ALongWalkAcrossAStreetOfBlockersIsCheapEnoughToAskEveryZombieEveryTick()
    {
        ZoneInfo street = TestCities.Get(12345).Zones.Where(z => z.IsStreetLike).OrderByDescending(z => z.Blockers.Count).First();
        Vector2 from = new(street.Floor.Position.X + 20f, street.Floor.Position.Y + 20f);
        Vector2 to = new(street.Floor.End.X - 20f, street.Floor.Position.Y + 24f);
        System.Diagnostics.Stopwatch watch = System.Diagnostics.Stopwatch.StartNew();
        for (int i = 0; i < 200; i++)
        {
            street.BodyLineClear(from, to);
        }

        watch.Stop();
        (watch.Elapsed.TotalMilliseconds / 200.0).ShouldBeLessThan(0.5, $"{street.Blockers.Count} blockers");
    }
}
