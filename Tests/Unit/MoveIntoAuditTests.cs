namespace Markwardt.ZombieSurvival;

/// <summary>Audits that nobody can walk into scenery: every placed solid (a painted prop base, a wall, a fence, a hut) is compared with the ground a body may stand on.</summary>
public class MoveIntoAuditTests(Node testScene) : TestClass(testScene)
{
    private static readonly int[] seeds = [4, 15, 12345];

    /// <summary>How far, in pixels, a body's foot box may overlap a painted edge before it counts as walking into it.</summary>
    private static readonly float slack = 1f;

    private static readonly Dictionary<(string Id, int Seed), (int X0, int X1)?> streetBases = [];

    /// <summary>The widest opaque span of the lowest rows of a sprite, as the first and last opaque column, or null when nothing is opaque there.</summary>
    private static (int X0, int X1)? BaseSpan(PixelCanvas canvas, int rows)
    {
        (int X0, int X1)? best = null;
        int widest = 0;
        for (int y = Math.Max(0, canvas.Height - Math.Max(6, rows)); y < canvas.Height; y++)
        {
            int x0 = -1;
            int x1 = -1;
            for (int x = 0; x < canvas.Width; x++)
            {
                if (canvas.Get(x, y).A > 0.5f)
                {
                    x0 = x0 < 0 ? x : x0;
                    x1 = x;
                }
            }

            if (x0 >= 0 && x1 - x0 + 1 > widest)
            {
                widest = x1 - x0 + 1;
                best = (x0, x1);
            }
        }

        return best;
    }

    private static (int X0, int X1)? StreetBase(StreetPropDef def, int seed)
    {
        if (!streetBases.TryGetValue((def.Id, seed), out (int X0, int X1)? span))
        {
            span = BaseSpan(StreetArt.Prop(def.Id, seed), def.FootDepth);
            streetBases[(def.Id, seed)] = span;
        }

        return span;
    }

    /// <summary>Returns how many pixels of the painted base lie outside the blocker, measured left and right of it, with the sprite drawn as ZoneView draws it (left edge at the foot minus half the width, mirrored for a flip).</summary>
    private static (float Left, float Right) Overhang(StreetPropDef def, (int X0, int X1) span, bool flip)
    {
        int left = -(def.Width / 2);
        float from = flip ? left + def.Width - 1 - span.X1 : left + span.X0;
        float to = flip ? left + def.Width - span.X0 : left + span.X1 + 1;
        float blockLeft = -def.FootWidth / 2f;
        float blockRight = def.FootWidth / 2f;
        return (Math.Max(0f, blockLeft - from), Math.Max(0f, to - blockRight));
    }

    /// <summary>Returns the narrowest blocker width, centered on the foot, that covers the painted base whichever way the prop is mirrored, never wider than the sprite.</summary>
    private static int NeededWidth(StreetPropDef def, (int X0, int X1) span)
    {
        int left = def.Width / 2;
        float widest = Math.Max(Math.Max(left - span.X0, span.X1 + 1 - left), Math.Max(left - (def.Width - 1 - span.X1), def.Width - span.X0 - left));
        return Math.Min(def.Width, (int)MathF.Ceiling(widest * 2f));
    }

    private static void Report(string name, List<string> failures)
    {
        foreach (string failure in failures)
        {
            GD.Print($"MOVEINTO {name} {failure}");
        }

        failures.Count.ShouldBe(0, $"{name}: {failures.Count} problems, first: {string.Join("; ", failures.Take(6))}");
    }


    /// <summary>Returns the first point a whole body can stand on whose foot box (half width and half depth of a body) overlaps a solid ground footprint, or null when none does. A body touching the edge of a solid is not overlapping it.</summary>
    private static Vector2? WalkableInside(ZoneInfo zone, Rect2 solid, float step = 2f)
    {
        // A body whose foot is in front of the foot line of the solid is drawn over its base and only touches it.
        Rect2 region = solid.GrowIndividual(ZoneInfo.BodyHalfWidth - slack, ZoneInfo.BodyHalfDepth - slack, ZoneInfo.BodyHalfWidth - slack, 0f);
        List<Rect2> near = zone.Blockers.Select(zone.BodyReach).Where(r => r.Intersects(region)).ToList();
        for (float y = region.Position.Y; y <= region.End.Y; y += step)
        {
            for (float x = region.Position.X; x <= region.End.X; x += step)
            {
                Vector2 point = new(x, y);
                if (zone.Floor.HasPoint(point) && !near.Any(r => r.HasPoint(point)))
                {
                    return point;
                }
            }
        }

        return null;
    }

    private static Rect2 SolidOf(StreetPropDef def, StreetProp prop, (int X0, int X1) span)
    {
        int left = -(def.Width / 2);
        float from = prop.Flip ? left + def.Width - 1 - span.X1 : left + span.X0;
        float to = prop.Flip ? left + def.Width - span.X0 : left + span.X1 + 1;
        float rows = Math.Max(4, def.FootDepth);
        return new Rect2(prop.Position.X + from, prop.Position.Y - rows, to - from, rows);
    }

    [Test]
    public void NoBodyCanStandOnThePaintedBaseOfAnyPlacedStreetProp()
    {
        List<string> failures = [];
        int checkedProps = 0;
        foreach (int seed in seeds)
        {
            CityMap map = TestCities.Get(seed);
            foreach (ZoneInfo zone in map.Zones.Where(z => z.StreetProps.Count > 0))
            {
                foreach (StreetProp prop in zone.StreetProps)
                {
                    StreetPropDef def = StreetPropCatalog.Get(prop.Id);
                    if (!ColliderRule.MustBlock(def) || StreetBase(def, prop.Seed) is not { } span)
                    {
                        continue;
                    }

                    checkedProps++;
                    if (WalkableInside(zone, SolidOf(def, prop, span)) is { } hit)
                    {
                        failures.Add($"seed {seed} zone {zone.Id} {zone.Kind} {prop.Id} at {prop.Position} flip {prop.Flip}: a body can stand at {hit} solid {SolidOf(def, prop, span)} def {def.Width}x{def.Height} foot {def.FootWidth}x{def.FootDepth} blockers {string.Join(",", zone.Blockers.Where(b => b.Grow(8f).HasPoint(prop.Position)))}");
                    }
                }
            }
        }

        checkedProps.ShouldBeGreaterThan(5000);
        Report("placed street props", failures);
    }


    [Test]
    public void NoBodyCanStandOnTheBaseOfAnyPlacedPieceOfFurniture()
    {
        List<string> failures = [];
        int checkedProps = 0;
        foreach (int seed in seeds)
        {
            foreach (ZoneInfo zone in TestCities.Get(seed).Zones.Where(z => z.IsRoom))
            {
                foreach (PlacedProp prop in zone.Props.Where(p => ColliderRule.MustBlock(p.Def)))
                {
                    checkedProps++;
                    Rect2 solid = new(prop.X - (prop.Def.Width / 2f), prop.FootY - Math.Max(4, prop.Def.FootDepth), prop.Def.Width, Math.Max(4, prop.Def.FootDepth));
                    if (WalkableInside(zone, solid) is { } hit)
                    {
                        failures.Add($"seed {seed} {zone.Name} zone {zone.Id} {prop.Def.Id} at {prop.X},{prop.FootY}: a body can stand at {hit} (blockers {string.Join(",", zone.Blockers.Where(b => b.Grow(8f).HasPoint(new Vector2(prop.X, prop.FootY))))})");
                    }
                }
            }
        }

        checkedProps.ShouldBeGreaterThan(5000);
        Report("placed furniture", failures);
    }


    /// <summary>Returns the ground footprint of a drawn texture: the widest opaque span of its lowest rows, placed as a sprite drawn with its bottom centre on a foot, or null when the lowest rows are empty.</summary>
    private static Rect2? BaseOf(Texture2D texture, Vector2 foot, bool flip = false, int rows = 4)
    {
        Image image = texture.GetImage();
        PixelCanvas canvas = new(image.GetWidth(), image.GetHeight());
        for (int y = 0; y < canvas.Height; y++)
        {
            for (int x = 0; x < canvas.Width; x++)
            {
                canvas.Put(x, y, image.GetPixel(x, y));
            }
        }

        if (BaseSpan(canvas, rows) is not { } span)
        {
            return null;
        }

        int left = -(canvas.Width / 2);
        float from = flip ? left + canvas.Width - 1 - span.X1 : left + span.X0;
        float to = flip ? left + canvas.Width - span.X0 : left + span.X1 + 1;
        return new Rect2(foot.X + from, foot.Y - rows, to - from, rows);
    }

    private static void CheckWalkable(List<string> failures, ZoneInfo zone, string name, Texture2D texture, Vector2 foot, bool flip = false, int rows = 4)
    {
        if (BaseOf(texture, foot, flip, rows) is { } solid && WalkableInside(zone, solid) is { } hit)
        {
            failures.Add($"zone {zone.Id} {name} at {foot} base {solid}: a body can stand at {hit}");
        }
    }

    [Test]
    public void NoBodyCanStandOnTheManorFrontageOrTheYardScenery()
    {
        List<string> failures = [];
        foreach (int seed in seeds)
        {
            CityMap map = TestCities.Get(seed);
            ManorGrounds manor = map.Manor;
            ManorArt art = ArtLibrary.ManorExterior(map.Seed);
            ZoneInfo street = map.Zones[manor.StreetZone];
            List<string> found = [];
            foreach (Texture2D segment in art.FenceSegments)
            {
                float step = segment.GetWidth();
                for (float x = manor.SpanX0; x < manor.StreetGateX - 48 - 4; x += step)
                {
                    CheckWalkable(found, street, "manor fence", segment, new Vector2(x + (step / 2f), CityMap.BaseY + 3));
                }

                for (float x = manor.StreetGateX + 48 + 4; x < manor.SpanX1 - 4; x += step)
                {
                    CheckWalkable(found, street, "manor fence", segment, new Vector2(x + (step / 2f), CityMap.BaseY + 3));
                }
            }

            foreach (float x in new[] { manor.StreetGateX - 54, manor.StreetGateX + 54, manor.SpanX0 + 6, manor.SpanX1 - 6 })
            {
                CheckWalkable(found, street, "manor fence post", art.FencePost, new Vector2(x, CityMap.BaseY + 5));
            }

            foreach (float side in new[] { -1f, 1f })
            {
                CheckWalkable(found, street, "manor street lamp", art.LampPost, new Vector2(manor.StreetGateX + (side * 90), CityMap.FloorTop + 14));
            }

            CheckWalkable(found, street, "manor gate", art.GateClosed[0], new Vector2(manor.StreetGateX, CityMap.BaseY + 4));
            ZoneInfo yard = map.Zones[manor.YardZone];
            foreach (YardDecor decor in manor.Scenery)
            {
                Texture2D? texture = decor.Kind switch
                {
                    "fountain" => art.Fountain,
                    "statue" => art.Statue,
                    "tree" => art.Trees[decor.Variant % art.Trees.Length],
                    "lamp" => art.LampPost,
                    "hedge" => art.Hedge,
                    _ => null,
                };
                if (texture != null)
                {
                    CheckWalkable(found, yard, decor.Kind, texture, decor.Foot, decor.Flip, 6);
                }
            }

            foreach (Texture2D segment in art.FenceSegments)
            {
                float step = segment.GetWidth();
                for (float x = 20; x < manor.YardGateX - 48 - 4; x += step)
                {
                    CheckWalkable(found, yard, "yard fence", segment, new Vector2(x + (step / 2f), manor.FenceY + 2));
                }
            }

            foreach (float x in new[] { 22f, yard.Width - 22f })
            {
                foreach (float y in ManorFencePlan.SidePosts(yard.Seed, manor.HouseBaseY + 24, manor.FenceY))
                {
                    CheckWalkable(found, yard, "yard side post", art.FencePost, new Vector2(x, y + 1));
                }

                for (float y = manor.FenceY + 2; y > manor.HouseBaseY + 24; y -= ManorFencePlan.SideStep)
                {
                    CheckWalkable(found, yard, "yard side run", art.FenceSide(2, 0), new Vector2(x, y));
                }
            }

            CheckWalkable(found, yard, "yard gate", art.GateClosed[0], new Vector2(manor.YardGateX, manor.FenceY + 3));

            // The upgrade buildings are solid only while built: check them on a copy of the yard with every upgrade.
            ZoneInfo built = new() { Id = yard.Id, Kind = yard.Kind, Width = yard.Width, Height = yard.Height, Floor = yard.Floor };
            built.Blockers.AddRange(yard.Blockers);
            built.Blockers.AddRange(YardScenery.UpgradeBlockers(manor, yard.Width, Enum.GetValues<ManorUpgrade>()));
            CheckWalkable(found, built, "watchtower", art.WatchtowerOverlay, YardScenery.Tower(yard.Width, manor), false, 8);
            CheckWalkable(found, built, "workshop", art.WorkshopOverlay, YardScenery.Workshop(manor), false, 8);
            CheckWalkable(found, built, "garden", art.GardenOverlay, YardScenery.Garden(yard.Width, manor), false, 8);
            failures.AddRange(found.Select(f => $"seed {seed} {f}"));
        }

        Report("manor", failures.Distinct().ToList());
    }


    /// <summary>Returns a spot a body can stand on within a rectangle around a point, nearest to the point, or null.</summary>
    private static Vector2? StandableNear(ZoneInfo zone, Vector2 point, float reachX, float reachY)
    {
        if (zone.CanStandBody(point, true))
        {
            return point;
        }

        Vector2? best = null;
        float bestDistance = float.MaxValue;
        for (float y = point.Y - reachY; y <= point.Y + reachY; y += 3f)
        {
            for (float x = point.X - reachX; x <= point.X + reachX; x += 3f)
            {
                Vector2 spot = new(x, y);
                if (zone.CanStandBody(spot, true) && spot.DistanceTo(point) < bestDistance)
                {
                    best = spot;
                    bestDistance = spot.DistanceTo(point);
                }
            }
        }

        return best;
    }

    [Test]
    public void EverySpawnAndInteractionSpotIsOnGroundABodyCanStandOnAndReachFromTheGates()
    {
        List<string> failures = [];
        int checkedSpots = 0;
        foreach (int seed in seeds)
        {
            CityMap map = TestCities.Get(seed);
            HashSet<int> split = map.Rubble.Select(r => r.Zone).ToHashSet();
            List<(string Name, int Zone, Vector2 Point, float ReachX, float ReachY)> spots = [];
            foreach (GateInfo gate in map.Gates)
            {
                ZoneInfo zone = map.Zones[gate.ZoneId];
                spots.Add(($"gate {gate.Id} {gate.Kind} arrival", zone.Id, zone.Arrival(gate), 0f, 0f));
                spots.Add(($"gate {gate.Id} {gate.Kind} standing", zone.Id, zone.Standing(gate) + (gate.Side.Inward * 6f), 8f, 8f));
            }

            spots.Add(("start", map.StartZone, map.Start, 0f, 0f));
            foreach (DogSpot dog in DogPlanner.Plan(map, seed))
            {
                spots.Add(($"dog {dog.Id}", dog.Zone, dog.Position, 0f, 0f));
            }

            foreach (SurvivorEncounter survivor in SurvivorPlanner.Plan(map.Buildings, map.Zones, seed))
            {
                spots.Add(($"survivor {survivor.Id}", survivor.Zone, survivor.Position, 0f, 0f));
            }

            foreach (HostileSpawn camp in HostilePlanner.Plan(map.Buildings, map.Sources, seed, map.DistrictOf, map.Zones))
            {
                spots.Add(($"hostile {camp.CampId}", camp.Street, camp.Position, 0f, 0f));
            }

            foreach (EncounterPlan plan in EncounterPlanner.Plan(map))
            {
                foreach (EncounterSpot spot in plan.Spots)
                {
                    spots.Add(($"encounter {plan.Key} {spot.Id}", plan.Zone, spot.Point, spot.ReachX, spot.ReachY));
                }
            }

            foreach (ForageSite site in ForagePlan.Plan(map, seed).Where(f => f.Kind != ForageKind.Wreck))
            {
                spots.Add(($"forage {site.Id} {site.Kind}", site.Zone, site.Position, 24f, 12f));
            }

            foreach (ZoneInfo zone in map.Zones)
            {
                foreach (ContainerInfo container in zone.Containers)
                {
                    float width = zone.HasStreetProps ? StreetPropCatalog.Get(zone.StreetProps[container.PropIndex].Id).Width : zone.Props[container.PropIndex].Def.Width;
                    spots.Add(($"container {container.Id} {container.Name}", zone.Id, container.UsePoint, (width / 2f) + 10f, 15f));
                }
            }

            foreach (IGrouping<int, (string Name, int Zone, Vector2 Point, float ReachX, float ReachY)> group in spots.GroupBy(s => s.Zone))
            {
                ZoneInfo zone = map.Zones[group.Key];
                if (split.Contains(zone.Id) || zone.Kind == ZoneKind.Yard)
                {
                    continue;
                }

                NavGrid grid = map.Navigation(zone.Id);
                int home = zone.Gates.Count > 0 ? grid.Region(zone.Arrival(zone.Gates[0])) : -2;
                foreach ((string name, _, Vector2 point, float reachX, float reachY) in group)
                {
                    checkedSpots++;
                    Vector2? stand = StandableNear(zone, point, reachX, reachY);
                    if (stand == null)
                    {
                        failures.Add($"seed {seed} zone {zone.Id} {zone.Name} {name} at {point}: no body can stand there");
                    }
                    else if (home != -2 && grid.Region(stand.Value) != home)
                    {
                        failures.Add($"seed {seed} zone {zone.Id} {zone.Name} {name} at {point}: walled off from the gates");
                    }
                }
            }
        }

        checkedSpots.ShouldBeGreaterThan(1000);
        Report("spawn and interaction spots", failures);
    }


    [Test]
    public void TheCrossOfALostOutpostLiesOnItsDoor()
    {
        // A door forty tall standing on the ground: the thirty pixels of the cross all fall within it.
        float foot = BaseMarkerPlan.LostCrossFoot(100f, 140f);
        (foot - 30f).ShouldBeGreaterThanOrEqualTo(100f);
        foot.ShouldBeLessThanOrEqualTo(140f);
    }

    [Test]
    public void NoBodyCanStandOnTheGroundPiecesOfTheBaseAndOutpostMarkers()
    {
        List<string> failures = [];
        MarkerPiece[] all = Enum.GetValues<MarkerPiece>();
        MarkerGround[] frames =
        [
            new(0, 1000f, 1300f, 1150f, 36, CityMap.BaseY, false, false),
            new(0, 1000f, 1130f, 1100f, 30, CityMap.BaseY, false, false),
            new(0, 4000f, 4260f, 4130f, 96, CityMap.BaseY + 4f, true, false),
            new(0, 2000f, 2060f, 2030f, 30, CityMap.BaseY + 34f, false, true),
        ];
        int pieces = 0;
        foreach (MarkerGround frame in frames)
        {
            ZoneInfo zone = new() { Id = 0, Kind = ZoneKind.Street, Width = 6000, Height = CityMap.ZoneHeight, Floor = new Rect2(40, CityMap.FloorTop, 5920, CityMap.FloorBottom - CityMap.FloorTop) };
            zone.Blockers.AddRange(frame.Blockers(all));
            foreach (MarkerPiece piece in all)
            {
                foreach ((Vector2 foot, bool flip) in frame.Feet(piece))
                {
                    pieces++;
                    CheckWalkable(failures, zone, $"marker {piece} manor {frame.Manor} node {frame.Node}", BaseMarkerArt.Get(piece), foot, flip, 4);
                }
            }
        }

        pieces.ShouldBeGreaterThan(20);
        Report("markers", failures);
    }


    [Test]
    public void TheMarkersOfABaseAndOfOutpostsNeverShutTheFrontDoorOrTheNodeFromTheLane()
    {
        List<string> failures = [];
        string[] projects = [BaseProjects.Windows, BaseProjects.Palisade, BaseProjects.ElectricFence, BaseProjects.Garden, BaseProjects.Generator, BaseProjects.Infirmary];
        int checkedMarkers = 0;
        foreach (int seed in seeds)
        {
            CityMap map = TestCities.Get(seed);
            foreach (GateInfo door in map.Gates.Where(g => g.Kind == GateKind.FrontDoor && g.Side == GateSide.North && g.ZoneId != map.Manor.YardZone).Where((g, i) => i % 3 == 0))
            {
                ZoneInfo zone = map.Zones[door.ZoneId];
                if (MarkerGround.Of(map, door.BuildingId) is not { } ground)
                {
                    continue;
                }

                ZoneInfo clone = new() { Id = zone.Id, Kind = zone.Kind, Width = zone.Width, Height = zone.Height, Floor = zone.Floor };
                clone.Blockers.AddRange(zone.Blockers);
                clone.Blockers.AddRange(ground.Blockers(BaseMarkerPlan.ForBase(projects)));
                NavGrid grid = new(clone);
                Vector2 standing = zone.Standing(door) + (door.Side.Inward * 6f);
                int home = grid.Region(standing);
                Vector2 lane = new(door.Position, CityMap.LaneY);
                Vector2? stand = clone.NearestStandable(lane, 40f);
                if (home <= 0 || stand == null || grid.Region(stand.Value) != home)
                {
                    failures.Add($"seed {seed} zone {zone.Id} building {door.BuildingId}: the door at {door.Position} is shut in by its markers");
                }

                checkedMarkers++;
            }
        }

        checkedMarkers.ShouldBeGreaterThan(50);
        Report("marker access", failures);
    }


    [Test]
    public void TheWalkableFloorOfEveryKindOfZoneKeepsABodyOffTheWallsAndParapetsItIsDrawnBeside()
    {
        float half = ZoneInfo.BodyHalfWidth;
        float depth = ZoneInfo.BodyHalfDepth;
        int checkedZones = 0;
        foreach (int seed in seeds)
        {
            CityMap map = TestCities.Get(seed);
            foreach (ZoneInfo zone in map.Zones)
            {
                string where = $"seed {seed} zone {zone.Id} {zone.Kind} {zone.Name}";
                Rect2 floor = zone.Floor;
                switch (zone.Kind)
                {
                    case ZoneKind.Street:
                        // Facades stand on y 210, the fence on the front is drawn at 358.
                        (floor.Position.Y - depth).ShouldBeGreaterThanOrEqualTo(CityMap.BaseY, where);
                        (floor.End.Y + depth).ShouldBeLessThanOrEqualTo(CityMap.ZoneHeight - 2f, where);
                        break;
                    case ZoneKind.Room:
                        (floor.Position.X - half).ShouldBeGreaterThanOrEqualTo(ZoneInfo.SideWall, where);
                        (floor.End.X + half).ShouldBeLessThanOrEqualTo(zone.Width - ZoneInfo.SideWall, where);
                        (floor.Position.Y - depth).ShouldBeGreaterThanOrEqualTo(ZoneInfo.FloorTop, where);
                        (floor.End.Y + depth).ShouldBeLessThanOrEqualTo(zone.Height - ZoneInfo.FrontWall, where);
                        break;
                    case ZoneKind.Roof:
                        (floor.Position.X - half).ShouldBeGreaterThanOrEqualTo(RoofLayout.SideMargin, where);
                        (floor.End.X + half).ShouldBeLessThanOrEqualTo(zone.Width - RoofLayout.SideMargin, where);
                        (floor.Position.Y - depth).ShouldBeGreaterThanOrEqualTo(RoofLayout.Top + 2f, where);
                        (floor.End.Y + depth).ShouldBeLessThanOrEqualTo(zone.Height - 32f, where);
                        break;
                    case ZoneKind.Yard:
                        (floor.Position.X - half).ShouldBeGreaterThanOrEqualTo(30f, where);
                        (floor.End.X + half).ShouldBeLessThanOrEqualTo(zone.Width - 30f, where);
                        (floor.Position.Y - depth).ShouldBeGreaterThanOrEqualTo(map.Manor.HouseBaseY, where);
                        (floor.End.Y + depth).ShouldBeLessThanOrEqualTo(map.Manor.FenceY, where);
                        break;
                    case ZoneKind.Tunnel:
                        (floor.Position.Y - depth).ShouldBeGreaterThan(60f, where);
                        (floor.End.Y + depth).ShouldBeLessThanOrEqualTo(CityMap.ZoneHeight, where);
                        break;
                }

                checkedZones++;
            }
        }

        checkedZones.ShouldBeGreaterThan(1000);
    }

    [Test]
    public void NoBodyCanReachTheSealedEndsOfAStreet()
    {
        int checkedStreets = 0;
        foreach (int seed in seeds)
        {
            CityMap map = TestCities.Get(seed);
            foreach (ZoneInfo street in map.Zones.Where(z => z.Kind == ZoneKind.Street))
            {
                // Every body spot within the sealed strip of either end is blocked, along the whole depth of the lane.
                for (float y = street.Floor.Position.Y; y < street.Floor.End.Y; y += 2f)
                {
                    for (float x = street.Floor.Position.X; x < StreetEnds.SealX - 4f; x += 2f)
                    {
                        street.CanStandBody(new Vector2(x, y)).ShouldBeFalse($"seed {seed} street {street.Id} at {x},{y}");
                        street.CanStandBody(new Vector2(street.Width - x, y)).ShouldBeFalse($"seed {seed} street {street.Id} at {street.Width - x},{y}");
                    }
                }

                checkedStreets++;
            }
        }

        checkedStreets.ShouldBeGreaterThan(20);
    }

    [Test]
    public void EveryStreetPropBaseIsCoveredByItsBlockerWhicheverWayItIsMirrored()
    {
        List<string> failures = [];
        foreach (StreetPropDef def in StreetPropCatalog.All.Where(ColliderRule.MustBlock))
        {
            for (int seed = 1; seed <= 16; seed++)
            {
                (int X0, int X1)? span = StreetBase(def, seed);
                if (span == null)
                {
                    continue;
                }

                foreach (bool flip in new[] { false, true })
                {
                    (float left, float right) = Overhang(def, span.Value, flip);
                    if (left > 0.5f || right > 0.5f)
                    {
                        failures.Add($"{def.Id} {def.Width}x{def.Height} foot {def.FootWidth}x{def.FootDepth} flip {flip}: base {span.Value.X0}..{span.Value.X1} of {def.Width} sticks out {left}/{right} px past the {def.FootWidth} px blocker, needs {NeededWidth(def, span.Value)}");
                    }
                }
            }
        }

        Report("catalog street", failures.Distinct().ToList());
    }
}
