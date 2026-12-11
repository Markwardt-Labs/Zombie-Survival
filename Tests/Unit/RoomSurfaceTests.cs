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
