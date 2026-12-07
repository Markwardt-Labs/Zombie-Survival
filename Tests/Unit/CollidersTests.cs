#if DEBUG
namespace Markwardt.ZombieSurvival;

public class CollidersTests(Node testScene) : TestClass(testScene)
{
    private static readonly int[] seeds = [4, 15, 12345];

    /// <summary>Street effects that are tall but not solid, so they never block.</summary>
    private static readonly string[] effects = ["smoke_plume", "flare_plume"];

    [Test]
    public void ABlockerCoversTheBaseFromItsBackEdgeToTheFootLinePlusTheMargin()
    {
        Rect2 rect = Colliders.Foot(100f, 200f, 40f, 12f);
        rect.Position.ShouldBe(new Vector2(80f, 188f));
        rect.End.ShouldBe(new Vector2(120f, 200f + Colliders.FrontMargin));
        Colliders.FrontMargin.ShouldBeGreaterThanOrEqualTo(2f);
        Colliders.FrontMargin.ShouldBeLessThanOrEqualTo(4f);
        StreetPropDef street = StreetPropCatalog.Get("car_sedan");
        Rect2 car = Colliders.Of(street, new Vector2(300f, 300f));
        car.Size.X.ShouldBe(street.FootWidth);
        car.End.Y.ShouldBe(300f + Colliders.FrontMargin);
        PropDef table = PropCatalog.Get("kitchen_table");
        Rect2 furniture = Colliders.Of(table, 50f, 150f);
        furniture.Size.X.ShouldBe(table.Width);
        furniture.Position.Y.ShouldBe(150f - table.FootDepth);
        BraceGeometry.Block(table, 50f, 150f).ShouldBe(furniture);
    }

    [Test]
    public void EverySolidSizedPropBlocksExceptFlatClutterAndEffects()
    {
        foreach (PropDef def in PropCatalog.All.Where(d => d.Placement is PropPlacement.Back or PropPlacement.Floor && d.WallHeight == 0 && !d.Blocks))
        {
            Colliders.IsSolidSize(def.Width, def.Height).ShouldBeFalse($"room prop {def.Id} {def.Width}x{def.Height} is big enough to block");
        }

        foreach (StreetPropDef def in StreetPropCatalog.All.Where(d => !d.Blocks && !effects.Contains(d.Id)))
        {
            Colliders.IsSolidSize(def.Width, def.Height).ShouldBeFalse($"street prop {def.Id} {def.Width}x{def.Height} is big enough to block");
        }

        foreach (PropDef def in PropCatalog.All.Where(d => d.Blocks))
        {
            def.FootDepth.ShouldBeGreaterThanOrEqualTo(4, def.Id);
        }

        foreach (StreetPropDef def in StreetPropCatalog.All.Where(d => d.Blocks))
        {
            def.FootDepth.ShouldBeGreaterThanOrEqualTo(4, def.Id);
        }
    }

    [Test]
    public void EveryPlacedBlockingPropCoversItsWholeBaseUpToTheFootLine()
    {
        int checkedProps = 0;
        foreach (int seed in seeds)
        {
            CityMap map = TestCities.Get(seed);
            foreach (ZoneInfo zone in map.Zones)
            {
                foreach (StreetProp prop in zone.StreetProps)
                {
                    StreetPropDef def = StreetPropCatalog.Get(prop.Id);
                    if (!def.Blocks || Cleared(zone, prop.Position))
                    {
                        continue;
                    }

                    ShouldCover(zone, new Vector2(prop.Position.X, prop.Position.Y - def.FootDepth + 1f), new Vector2(prop.Position.X, prop.Position.Y + Colliders.FrontMargin - 1f), $"seed {seed} zone {zone.Id} {prop.Id} at {prop.Position}");
                    checkedProps++;
                }

                foreach (PlacedProp prop in zone.Props.Where(p => p.Def.Blocks))
                {
                    if (Cleared(zone, new Vector2(prop.X, prop.FootY)))
                    {
                        continue;
                    }

                    ShouldCover(zone, new Vector2(prop.X, prop.FootY - prop.Def.FootDepth + 1f), new Vector2(prop.X, prop.FootY + Colliders.FrontMargin - 1.5f), $"seed {seed} zone {zone.Id} {prop.Def.Id} at {prop.X},{prop.FootY}");
                    checkedProps++;
                }
            }
        }

        checkedProps.ShouldBeGreaterThan(2000);
    }

    [Test]
    public void GatesDoorwaysAndContainersStayReachableInEveryZone()
    {
        int checkedZones = 0;
        int checkedSpots = 0;
        foreach (int seed in seeds)
        {
            CityMap map = TestCities.Get(seed);
            HashSet<int> split = map.Rubble.Select(r => r.Zone).ToHashSet();
            foreach (ZoneInfo zone in map.Zones.Where(z => !split.Contains(z.Id) && z.Kind != ZoneKind.Yard))
            {
                List<(string Name, Vector2 Point)> spots = [];
                foreach (GateInfo gate in zone.Gates)
                {
                    spots.Add(($"gate {gate.Id} ({gate.Kind})", zone.Standing(gate) + (gate.Side.Inward * 6f)));
                }

                foreach (Doorway doorway in zone.Doorways)
                {
                    Vector2 side = doorway.Horizontal ? new Vector2(0f, 16f) : new Vector2(16f, 0f);
                    Vector2 middle = new(doorway.X, doorway.Y);
                    spots.Add(($"doorway {doorway.DoorId} near", middle - side));
                    spots.Add(($"doorway {doorway.DoorId} far", middle + side));
                }

                foreach (ContainerInfo container in zone.Containers)
                {
                    spots.Add(($"container {container.Id} ({container.Name})", container.UsePoint));
                }

                if (spots.Count < 2)
                {
                    continue;
                }

                NavGrid grid = map.Navigation(zone.Id);
                int first = grid.Region(spots[0].Point);
                first.ShouldBeGreaterThan(0, $"seed {seed} zone {zone.Id} {spots[0].Name}");
                foreach ((string name, Vector2 point) in spots.Skip(1))
                {
                    grid.Region(point).ShouldBe(first, $"seed {seed} zone {zone.Id} ({zone.Name}) {name} at {point} is walled off from {spots[0].Name}");
                    checkedSpots++;
                }

                checkedZones++;
            }
        }

        checkedZones.ShouldBeGreaterThan(100);
        checkedSpots.ShouldBeGreaterThan(500);
    }

    [Test]
    public void ACharacterStoppedByABlockerIsNeverSortedBehindThePropItStandsBeside()
    {
        CityMap map = TestCities.Get(4);
        ZoneInfo street = map.Zones.First(z => z.Kind == ZoneKind.Street && z.StreetProps.Any(p => p.Id == "car_sedan"));
        StreetProp car = street.StreetProps.First(p => p.Id == "car_sedan");
        Rect2 rect = street.Blockers.First(b => b.HasPoint(car.Position - new Vector2(0f, 1f)));
        float stop = rect.End.Y;
        stop.ShouldBeGreaterThan(car.Position.Y + 1.5f);
        street.CanStand(new Vector2(car.Position.X, stop + 0.1f)).ShouldBeTrue();
        street.CanStand(new Vector2(car.Position.X, car.Position.Y + 0.5f)).ShouldBeFalse();
    }

    [Test]
    public void PropBlockersNeverCrossTheWalkingLaneOfASuburbOrMidtownStreet()
    {
        int checkedProps = 0;
        foreach (int seed in seeds)
        {
            CityMap map = TestCities.Get(seed);
            foreach (ZoneInfo street in map.Zones.Where(z => z.Kind == ZoneKind.Street && z.District is District.Suburbs or District.Midtown))
            {
                // The set pieces that close the street ends stand across the whole depth on purpose.
                foreach (StreetProp prop in street.StreetProps.Where(p => StreetPropCatalog.Get(p.Id).Blocks && p.Position.X > CityMap.Margin && p.Position.X < street.Width - CityMap.Margin))
                {
                    Rect2 rect = Colliders.Of(StreetPropCatalog.Get(prop.Id), prop.Position);
                    (rect.End.Y <= CityMap.LaneY - 8f || rect.Position.Y >= CityMap.LaneY + 10f).ShouldBeTrue($"seed {seed} zone {street.Id} {prop.Id} at {prop.Position}");
                    checkedProps++;
                }
            }
        }

        checkedProps.ShouldBeGreaterThan(300);
    }

    private static bool Cleared(ZoneInfo zone, Vector2 foot)
        => zone.Gates.Any(g => zone.Arrival(g).DistanceTo(foot) < 40f);

    private static void ShouldCover(ZoneInfo zone, Vector2 back, Vector2 front, string message)
    {
        zone.Blockers.Any(b => b.HasPoint(back)).ShouldBeTrue($"{message}: back edge {back} is not blocked");
        zone.Blockers.Any(b => b.HasPoint(front)).ShouldBeTrue($"{message}: foot line {front} is not blocked");
    }
}
#endif
