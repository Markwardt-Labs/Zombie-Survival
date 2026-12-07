#if DEBUG
namespace Markwardt.ZombieSurvival;

public class StreetEndsTests(Node testScene) : TestClass(testScene)
{
    private static readonly int[] seeds = [4, 15, 12345];

    [Test]
    public void EveryEndPieceExistsBlocksAndHasAPainterOfItsOwn()
    {
        foreach (string id in StreetEnds.Ids().Concat(StreetPropCatalog.EndIds))
        {
            StreetPropCatalog.TryGet(id, out StreetPropDef? def).ShouldBeTrue(id);
            def!.Blocks.ShouldBeTrue(id);
            def.FootWidth.ShouldBeGreaterThanOrEqualTo(48, id);
            def.FootDepth.ShouldBeGreaterThanOrEqualTo(8, id);
            StreetArt.HasPainter(id).ShouldBeTrue(id);
        }

        foreach (string id in StreetPropCatalog.EndIds)
        {
            StreetPropDef def = StreetPropCatalog.Get(id);
            PixelCanvas canvas = StreetArt.Prop(id, 3);
            canvas.Width.ShouldBe(def.Width, id);
            canvas.Height.ShouldBe(def.Height, id);
            def.FootWidth.ShouldBeLessThanOrEqualTo(def.Width, id);
        }
    }

    [Test]
    public void ThePiecesOfAnEndOverlapFromTheBackOfTheLaneToTheFrontAndReachFromTheEdgeToTheSeal()
    {
        foreach (District district in Enum.GetValues<District>())
        {
            for (int seed = 1; seed <= 25; seed++)
            {
                foreach (bool left in new[] { true, false })
                {
                    List<StreetProp> pieces = StreetEnds.Plan(district, left, CityMap.StreetWidth, new SeededRandom(seed));
                    List<Rect2> blockers = pieces.Select(p => Colliders.Of(StreetPropCatalog.Get(p.Id), p.Position)).ToList();
                    float covered = CityMap.FloorTop;
                    foreach (Rect2 rect in blockers.OrderBy(r => r.Position.Y))
                    {
                        rect.Position.Y.ShouldBeLessThanOrEqualTo(covered, $"{district} seed {seed}: gap in the lane at y {covered}");
                        covered = Math.Max(covered, rect.End.Y);
                    }

                    covered.ShouldBeGreaterThan(CityMap.FloorBottom, $"{district} seed {seed}: the front of the lane is open");
                    foreach (Rect2 rect in blockers)
                    {
                        if (left)
                        {
                            rect.Position.X.ShouldBeLessThanOrEqualTo(40f, $"{district} seed {seed}");
                            rect.End.X.ShouldBeGreaterThanOrEqualTo(StreetEnds.SealX);
                            rect.End.X.ShouldBeLessThanOrEqualTo(StreetEnds.SealX + StreetEnds.Ragged);
                        }
                        else
                        {
                            rect.End.X.ShouldBeGreaterThanOrEqualTo(CityMap.StreetWidth - 40f);
                            rect.Position.X.ShouldBeLessThanOrEqualTo(CityMap.StreetWidth - StreetEnds.SealX);
                            rect.Position.X.ShouldBeGreaterThanOrEqualTo(CityMap.StreetWidth - StreetEnds.SealX - StreetEnds.Ragged);
                        }
                    }
                }
            }
        }
    }

    [Test]
    public void EveryStreetEndIsBlockedAcrossTheWholeDepthOfTheLane()
    {
        int ends = 0;
        foreach (int seed in seeds)
        {
            CityMap map = TestCities.Get(seed);
            foreach (ZoneInfo zone in map.Zones.Where(z => z.Kind == ZoneKind.Street))
            {
                for (float y = zone.Floor.Position.Y; y < zone.Floor.End.Y; y += 1f)
                {
                    for (float x = zone.Floor.Position.X; x < StreetEnds.SealX; x += 2f)
                    {
                        zone.CanStand(new Vector2(x, y)).ShouldBeFalse($"seed {seed} street {zone.Id}: the left end is open at {x},{y}");
                        zone.CanStand(new Vector2(zone.Width - x, y)).ShouldBeFalse($"seed {seed} street {zone.Id}: the right end is open at {zone.Width - x},{y}");
                    }
                }

                ends += 2;
            }
        }

        ends.ShouldBeGreaterThan(40);
    }

    [Test]
    public void WalkingFromTheStreetNeverReachesTheEdgeStripAndTheStartStaysFree()
    {
        foreach (int seed in seeds)
        {
            CityMap map = TestCities.Get(seed);
            ZoneInfo start = map.Zones[map.StartZone];
            map.Start.X.ShouldBeGreaterThan(StreetEnds.SealX + StreetEnds.Ragged + 40f);
            start.CanStand(map.Start).ShouldBeTrue();
            start.LineClear(map.Start, new Vector2(StreetEnds.SealX + StreetEnds.Ragged + 14f, map.Start.Y)).ShouldBeTrue();
            foreach (ZoneInfo zone in map.Zones.Where(z => z.Kind == ZoneKind.Street))
            {
                foreach (bool left in new[] { true, false })
                {
                    int reached = FloodEnd(zone, left, out float nearest);
                    reached.ShouldBeGreaterThan(0, $"seed {seed} street {zone.Id}");
                    float distance = left ? nearest : zone.Width - nearest;
                    distance.ShouldBeGreaterThanOrEqualTo(StreetEnds.SealX, $"seed {seed} street {zone.Id} left {left}: the edge strip can be walked");
                }
            }
        }
    }

    [Test]
    public void ThePlanIsTheSameEveryTime()
    {
        foreach (District district in Enum.GetValues<District>())
        {
            List<StreetProp> first = StreetEnds.Plan(district, true, CityMap.StreetWidth, new SeededRandom(9));
            List<StreetProp> second = StreetEnds.Plan(district, true, CityMap.StreetWidth, new SeededRandom(9));
            first.ShouldBe(second);
            first.Count.ShouldBeGreaterThanOrEqualTo(3);
            first.Select(p => p.Id).Distinct().Count().ShouldBeGreaterThanOrEqualTo(2, district.ToString());
        }
    }

    [Test]
    public void TheEndBuildingReachesFromTheNeighbourPastTheStreetEnd()
    {
        StreetEnds.BuildingWidth.ShouldBeGreaterThanOrEqualTo(CityMap.Margin + StreetEnds.BuildingInset + 40);
        foreach (int seed in seeds)
        {
            CityMap map = TestCities.Get(seed);
            foreach (ZoneInfo zone in map.Zones.Where(z => z.Kind == ZoneKind.Street))
            {
                List<BuildingInfo> row = map.Buildings.Where(b => b.Street == zone.Id && !b.IsManor).ToList();
                float first = row.Min(b => b.CenterX - (b.WallWidth / 2f));
                float last = zone.Id == map.Manor.StreetZone ? map.Manor.SpanX1 : row.Max(b => b.CenterX + (b.WallWidth / 2f));
                (StreetEndSpec Spec, float CenterX) left = StreetEnds.Building(map, zone, true)!.Value;
                (StreetEndSpec Spec, float CenterX) right = StreetEnds.Building(map, zone, false)!.Value;
                (left.CenterX - (left.Spec.Width / 2f)).ShouldBeLessThanOrEqualTo(0f, $"seed {seed} street {zone.Id}");
                (left.CenterX + (left.Spec.Width / 2f) - StreetEnds.BuildingInset).ShouldBe(first, 1.01f);
                (right.CenterX + (right.Spec.Width / 2f)).ShouldBeGreaterThanOrEqualTo(zone.Width);
                (right.CenterX - (right.Spec.Width / 2f) + StreetEnds.BuildingInset).ShouldBe(last, 1.01f);
                left.Spec.District.ShouldBe(zone.District);
            }
        }
    }

    [Test]
    public void TheEndBuildingIsPaintedSolidAcrossItsWallInEveryDistrict()
    {
        foreach (District district in Enum.GetValues<District>())
        {
            StreetEndSpec spec = new(BuildingKind.Tenement, district, 1234 + (int)district, StreetEnds.BuildingWidth);
            FacadeResult result = StreetEndPainter.Paint(spec);
            result.Size.X.ShouldBe(spec.Width);
            result.Size.Y.ShouldBeGreaterThanOrEqualTo(110);
            Image image = result.Texture.GetImage();
            for (int x = StreetEnds.BuildingInset + 1; x < spec.Width - StreetEnds.BuildingInset - 1; x++)
            {
                image.GetPixel(x, result.Size.Y - 3).A.ShouldBeGreaterThan(0.9f, $"{district} ground row at {x}");
                image.GetPixel(x, result.Size.Y - 60).A.ShouldBeGreaterThan(0.9f, $"{district} wall at {x}");
            }
        }
    }

    /// <summary>Walks outward from a standable point of the lane near the end and returns how many 4 px cells could be reached, and the x of the cell nearest the end.</summary>
    private static int FloodEnd(ZoneInfo zone, bool left, out float nearest)
    {
        float step = 4f;
        float x0 = left ? zone.Floor.Position.X : zone.Width - 420f;
        float x1 = left ? 420f : zone.Floor.End.X;
        int columns = (int)((x1 - x0) / step);
        int rows = (int)((zone.Floor.End.Y - zone.Floor.Position.Y) / step);
        bool[,] seen = new bool[columns, rows];
        Vector2 Point(int cx, int cy)
            => new(x0 + (cx * step), zone.Floor.Position.Y + (cy * step));
        Queue<(int X, int Y)> queue = [];
        int seedColumn = left ? columns - 2 : 1;
        for (int cy = 0; cy < rows && queue.Count == 0; cy++)
        {
            if (zone.CanStand(Point(seedColumn, cy)))
            {
                queue.Enqueue((seedColumn, cy));
                seen[seedColumn, cy] = true;
            }
        }

        int reached = 0;
        nearest = left ? float.MaxValue : float.MinValue;
        while (queue.Count > 0)
        {
            (int cx, int cy) = queue.Dequeue();
            reached++;
            float x = Point(cx, cy).X;
            nearest = left ? Math.Min(nearest, x) : Math.Max(nearest, x);
            foreach ((int dx, int dy) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) })
            {
                int nx = cx + dx;
                int ny = cy + dy;
                if (nx >= 0 && ny >= 0 && nx < columns && ny < rows && !seen[nx, ny] && zone.CanStand(Point(nx, ny)))
                {
                    seen[nx, ny] = true;
                    queue.Enqueue((nx, ny));
                }
            }
        }

        return reached;
    }
}
#endif
