namespace Markwardt.ZombieSurvival;

public class RoomSurfaceTests(Node testScene) : TestClass(testScene)
{
    private static readonly Rect2 area = new(0f, 96f, 420f, 180f);

    private static IReadOnlyList<SurfaceDetail> Floor(FloorGrain grain, int unit, int seed, int ruin, IReadOnlyList<Rect2>? taken = null)
        => RoomSurfacePlan.Floor(area, new FloorSurface(grain, unit), seed, ruin, [new Vector2(200f, 270f)], taken ?? []);

    [Test]
    public void EveryDetailRepeatsFromItsSeedAndStaysOnItsFloorOrWall()
    {
        foreach (FloorGrain grain in Enum.GetValues<FloorGrain>())
        {
            IReadOnlyList<SurfaceDetail> floor = Floor(grain, 8, 77, 3);
            floor.ShouldBe(Floor(grain, 8, 77, 3));
            floor.ShouldNotBe(Floor(grain, 8, 78, 3), grain.ToString());
            floor.ShouldAllBe(d => area.Encloses(d.Area));
        }

        foreach (WallGrain grain in Enum.GetValues<WallGrain>())
        {
            WallSurface surface = new(grain, grain, 6, 8);
            IReadOnlyList<SurfaceDetail> wall = RoomSurfacePlan.Wall(100f, 520f, surface, 5, 2, true, []);
            wall.ShouldBe(RoomSurfacePlan.Wall(100f, 520f, surface, 5, 2, true, []));
            wall.ShouldNotBeEmpty();
            wall.ShouldAllBe(d => d.Area.Position.X >= 100f && d.Area.End.X <= 520f && d.Area.Position.Y >= 0f && d.Area.End.Y <= ZoneInfo.WallHeight);
        }
    }

    [Test]
    public void BoardsHaveTheirOwnLengthsAndCoverEveryRow()
    {
        List<SurfaceDetail> boards = [.. Floor(FloorGrain.Planks, 8, 3, 0).Where(d => d.Kind == SurfaceDetailKind.Plank)];
        boards.Select(d => d.Area.Position.Y).Distinct().Count().ShouldBe((int)MathF.Ceiling(area.Size.Y / 8f));
        boards.Select(d => d.Area.Size.X).Distinct().Count().ShouldBeGreaterThan(20);
        boards.ShouldAllBe(d => (d.Area.Position.Y - area.Position.Y) % 8f == 0f);
    }

    [Test]
    public void DamageComesOnlyWithRuinAndKeepsClearOfWhatLiesThere()
    {
        SurfaceDetailKind[] damage = [SurfaceDetailKind.PlankGap, SurfaceDetailKind.TileCrack, SurfaceDetailKind.TileChip, SurfaceDetailKind.TileGone, SurfaceDetailKind.Torn, SurfaceDetailKind.Threadbare, SurfaceDetailKind.WallTileGone];
        Rect2 half = new(area.Position, new Vector2(area.Size.X / 2f, area.Size.Y));
        HashSet<SurfaceDetailKind> seen = [];
        for (int seed = 1; seed < 40; seed++)
        {
            foreach (FloorGrain grain in Enum.GetValues<FloorGrain>())
            {
                Floor(grain, 16, seed, 0).ShouldNotContain(d => damage.Contains(d.Kind));
                seen.UnionWith(Floor(grain, 16, seed, 3).Select(d => d.Kind));
                Floor(grain, 16, seed, 3, [half]).ShouldNotContain(d => damage.Contains(d.Kind) && half.Intersects(d.Area));
            }

            IReadOnlyList<SurfaceDetail> wall = RoomSurfacePlan.Wall(0f, 420f, new WallSurface(WallGrain.Tile, WallGrain.Tile, 6, 8), seed, 3, false, []);
            seen.UnionWith(wall.Select(d => d.Kind));
        }

        foreach (SurfaceDetailKind kind in damage)
        {
            seen.ShouldContain(kind);
        }
    }

    private static readonly FloorPattern[] patterns = [.. Enum.GetValues<FloorPattern>().Where(p => p != FloorPattern.None)];

    [Test]
    public void EveryFloorTileIsPaintedAllOver()
    {
        HashSet<string> seen = [];
        foreach (RoomType room in Enum.GetValues<RoomType>())
        {
            foreach (SurfaceGroup group in Enum.GetValues<SurfaceGroup>())
            {
                for (int variant = 0; variant < InteriorSurfaces.BaseVariants * 3; variant++)
                {
                    if (!seen.Add($"{room}:{InteriorFloorStyles.Describe(room, group, variant)}"))
                    {
                        continue;
                    }

                    PixelCanvas tile = InteriorFloorStyles.Floor(room, new SurfaceLook(group, variant, variant, SurfaceWear.None));
                    int holes = Enumerable.Range(0, 1024).Count(i => tile.Get(i % 32, i / 32).A < 1f);
                    holes.ShouldBe(0, $"{room} {group} {InteriorFloorStyles.Describe(room, group, variant)}");
                }
            }
        }
    }

    [Test]
    public void TheBlocksOfAPatternNeverOverlapAndFillTheirFloor()
    {
        foreach (FloorPattern pattern in patterns.Where(p => p != FloorPattern.Diagonal))
        {
            int[] covered = new int[32 * 32];
            foreach (FloorPiece piece in FloorPatterns.Pieces(pattern))
            {
                FloorPieceShape shape = FloorPatterns.Shapes(pattern)[piece.Shape];
                for (int i = 0; i < shape.Mask.Length; i++)
                {
                    if (shape.Mask[i])
                    {
                        covered[((((piece.Offset.Y + (i / shape.Width)) % 32) + 32) % 32 * 32) + ((((piece.Offset.X + (i % shape.Width)) % 32) + 32) % 32)]++;
                    }
                }
            }

            covered.ShouldAllBe(c => c <= 1, pattern.ToString());

            // Only grout lies between blocks.
            covered.Count(c => c == 1).ShouldBeGreaterThan(pattern is FloorPattern.Paver or FloorPattern.Octagon ? 600 : 800, pattern.ToString());
        }

        FloorPatterns.Shapes(FloorPattern.Herringbone).Select(s => (s.Width, s.Height)).Order().ShouldBe([(4, 8), (8, 4)]);
        FloorPatterns.Shapes(FloorPattern.Diagonal).Count.ShouldBe(FloorPatterns.DiagonalLengths.Count);
    }

    [Test]
    public void PatternedFloorsVaryBlockByBlockAndBreakAsTheyAreRuined()
    {
        Rect2 half = new(area.Position, new Vector2(area.Size.X / 2f, area.Size.Y));
        foreach (FloorPattern pattern in patterns)
        {
            IReadOnlyList<SurfaceDetail> Plan(int seed, int ruin, IReadOnlyList<Rect2> taken)
                => RoomSurfacePlan.Floor(area, new FloorSurface(FloorGrain.Pattern, 32, pattern), seed, ruin, [], taken);

            IReadOnlyList<SurfaceDetail> sound = Plan(5, 0, []);
            sound.ShouldBe(Plan(5, 0, []));
            sound.Count(d => d.Pattern == pattern).ShouldBeGreaterThan(40, pattern.ToString());
            sound.ShouldNotContain(d => d.Kind == SurfaceDetailKind.PieceCrack || d.Kind == SurfaceDetailKind.PieceChip || d.Kind == SurfaceDetailKind.PieceGone || d.Kind == SurfaceDetailKind.PieceLoose);

            HashSet<SurfaceDetailKind> seen = [];
            for (int seed = 1; seed < 20; seed++)
            {
                IReadOnlyList<SurfaceDetail> ruined = Plan(seed, 3, []);
                seen.UnionWith(ruined.Select(d => d.Kind));
                ruined.Count.ShouldBeLessThan(1600, pattern.ToString());
                ruined.ShouldAllBe(d => area.Encloses(d.Area));
                ruined.Where(d => d.Pattern != FloorPattern.None).ShouldAllBe(d => d.Shape < FloorPatterns.Shapes(pattern).Count && d.Area.Position.X >= d.Origin.X && d.Area.Position.Y >= d.Origin.Y);
                Plan(seed, 3, [half]).ShouldNotContain(d => RoomSurfacePlan.IsConspicuous(d.Kind) && half.Intersects(d.Area));
            }

            RoomSurfacePlan.Floor(new Rect2(0f, 96f, 700f, 360f), new FloorSurface(FloorGrain.Pattern, 32, pattern), 7, 3, [], []).Count.ShouldBeLessThan(1900, pattern.ToString());
            seen.ShouldContain(SurfaceDetailKind.PieceCrack, pattern.ToString());
            seen.ShouldContain(SurfaceDetailKind.PieceChip, pattern.ToString());
            seen.ShouldContain(SurfaceDetailKind.PieceGone, pattern.ToString());
            seen.Contains(SurfaceDetailKind.PieceLoose).ShouldBe(FloorPatterns.IsWood(pattern), pattern.ToString());
        }
    }

    [Test]
    public void EveryRoomOfACityHasASurfaceAndItsDetailsPaintOnce()
    {
        CityMap city = TestCities.Get(4);
        int rooms = 0;
        int most = 0;
        foreach (ZoneInfo zone in city.Zones.Where(z => z.IsRoom && z.BuildingId >= 0 && !city.Buildings[z.BuildingId].IsManor))
        {
            SurfaceLook[] looks = InteriorSurfaces.ForZone(zone, city);
            for (int i = 0; i < looks.Length; i++)
            {
                RoomSection section = zone.Sections[i];
                FloorSurface floor = InteriorFloorStyles.Surface(section.Type, looks[i]);
                floor.Unit.ShouldBeGreaterThanOrEqualTo(4);
                InteriorWallStyles.Surface(section.Type, looks[i]).Unit.ShouldBeGreaterThanOrEqualTo(4);
                most = Math.Max(most, RoomSurfacePlan.Floor(RoomSurfacePlan.FloorArea(section, zone.Floor.End.Y), floor, section.Seed, 1, [], []).Count);
                rooms++;
            }
        }

        rooms.ShouldBeGreaterThan(100);
        most.ShouldBeLessThan(1600);
    }

    [Test]
    public void TheFenceMixesItsDressingsWithMostlySoundOnes()
    {
        IReadOnlyList<int> looks = ManorFencePlan.Segments(9, 200);
        looks.ShouldBe(ManorFencePlan.Segments(9, 200));
        looks.Distinct().Count().ShouldBe(ManorFencePlan.Variants);
        looks.Count(l => l == 0).ShouldBeGreaterThan(70);
        looks.Zip(looks.Skip(1)).ShouldNotContain(p => p.First != 0 && p.First == p.Second);

        IReadOnlyList<int> posts = ManorFencePlan.Posts(9, 60);
        posts.ShouldNotBeEmpty();
        posts.ShouldAllBe(p => p >= 4 && p <= 57);
        posts.Zip(posts.Skip(1)).ShouldAllBe(p => p.Second - p.First >= 5);

        IReadOnlyList<float> side = ManorFencePlan.SidePosts(9, 100f, 600f);
        side[0].ShouldBe(100f);
        side.ShouldAllBe(y => y < 520f);
        side.Zip(side.Skip(1)).ShouldAllBe(p => p.Second - p.First >= 108f);
    }

    [Test]
    public void EveryFenceDressingAndPillarLooksDifferent()
    {
        ManorArt art = ArtLibrary.ManorExterior(15);
        for (int level = 0; level < 3; level++)
        {
            Enumerable.Range(0, ManorFencePlan.Variants).Select(v => Hash(art.FenceSegment(level, v))).Distinct().Count().ShouldBe(ManorFencePlan.Variants, $"level {level}");
            Enumerable.Range(0, ManorFencePlan.SideVariants).Select(v => Hash(art.FenceSide(level, v))).Distinct().Count().ShouldBe(ManorFencePlan.SideVariants, $"side {level}");
        }

        Enumerable.Range(0, ManorFencePlan.PostLooks).Select(l => Hash(art.FencePostLook(l))).Distinct().Count().ShouldBe(ManorFencePlan.PostLooks);
    }

    [Test]
    public void TheManorWallsCarryPicturesAndRepairsClearOfWhatIsBuiltIn()
    {
        Rect2 door = new(180f, 0f, 60f, ZoneInfo.FloorTop);
        HashSet<ManorWallKind> seen = [];
        for (int seed = 1; seed < 30; seed++)
        {
            IReadOnlyList<ManorWallPiece> pieces = ManorWallPlan.Plan(0f, 520f, seed, [door]);
            pieces.ShouldBe(ManorWallPlan.Plan(0f, 520f, seed, [door]));
            pieces.Count.ShouldBeGreaterThan(8);
            pieces.ShouldAllBe(p => p.Area.Position.X >= 0f && p.Area.End.X <= 520f && p.Area.Position.Y >= 8f && p.Area.End.Y <= 90f && !p.Area.Intersects(door));
            for (int i = 0; i < pieces.Count; i++)
            {
                pieces.Skip(i + 1).ShouldNotContain(p => p.Area.Intersects(pieces[i].Area));
            }

            seen.UnionWith(pieces.Select(p => p.Kind));
        }

        foreach (ManorWallKind kind in Enum.GetValues<ManorWallKind>())
        {
            seen.ShouldContain(kind);
            ManorWallArt.Paint(kind, kind == ManorWallKind.Landscape ? 40 : 24, kind == ManorWallKind.Landscape ? 28 : 32, 3).Spilled.ShouldBe(0, kind.ToString());
        }
    }

    [Test]
    public void TheFarShapesOfASkylineRepeatOnlyAfterTheirPeriodAndAllPaint()
    {
        foreach (District district in Enum.GetValues<District>())
        {
            IReadOnlyList<SkyLandmark> first = SkyLandmarkPlan.Between(district, 0f, SkyLandmarkPlan.Period - 1f);
            first.Count.ShouldBeGreaterThanOrEqualTo(SkyLandmarkPlan.Slots - 1);
            first.Select(l => l.Kind).Distinct().Count().ShouldBeGreaterThanOrEqualTo(3, district.ToString());
            IReadOnlyList<SkyLandmark> next = SkyLandmarkPlan.Between(district, SkyLandmarkPlan.Period, (2 * SkyLandmarkPlan.Period) - 1f);
            next.Select(l => l with { X = l.X - SkyLandmarkPlan.Period }).ShouldBe(first);
        }

        foreach (SkyLandmarkKind kind in Enum.GetValues<SkyLandmarkKind>())
        {
            PixelCanvas art = SkyLandmarkArt.Paint(kind);
            art.Spilled.ShouldBe(0, kind.ToString());
            Enumerable.Range(0, art.Width).Count(x => art.Get(x, SkyLandmarkArt.Height - 1).A > 0f).ShouldBeGreaterThan(0, $"{kind} stands on nothing");
        }
    }

    private static int Hash(Texture2D texture)
    {
        HashCode hash = new();
        hash.AddBytes(texture.GetImage().GetData());
        return hash.ToHashCode();
    }
}
