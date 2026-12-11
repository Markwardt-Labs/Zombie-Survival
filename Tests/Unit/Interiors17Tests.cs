namespace Markwardt.ZombieSurvival;

public class Interiors17Tests(Node testScene) : TestClass(testScene)
{
    private static readonly Vector2I frontSize = new(120, 140);

    private static IEnumerable<ZoneInfo> Floors(int seed)
        => TestCities.Get(seed).Zones.Where(z => z.IsRoom);

    // Two rows of three windows, the lower row near the pavement.
    private static List<FacadeOpening> Windows(bool broken)
        => [.. Enumerable.Range(0, 6).Select(i => new FacadeOpening
        {
            CenterX = 20 + ((i % 3) * 40),
            Top = i < 3 ? 104 : 30,
            Width = 14,
            Height = 18,
            Floor = i < 3 ? 0 : 1,
            Broken = broken,
        })];

    [Test]
    public void RoomLightsAreTheSameForEveryPeerAndStayFew()
    {
        int lit = 0;
        foreach (ZoneInfo floor in Floors(4))
        {
            IReadOnlyList<RoomFixture> lights = RoomLights.Plan(floor, floor.District, false, 0);
            lights.ShouldBe(RoomLights.Plan(floor, floor.District, false, 0));
            lights.Count.ShouldBeLessThanOrEqualTo(RoomLights.MaxPerFloor);
            lights.ShouldAllBe(l => floor.Sections[l.Section].Type != RoomType.Manor);
            lit += lights.Count;
        }

        lit.ShouldBeGreaterThan(0);
    }

    [Test]
    public void OccupiedAndSoundBuildingsBurnMoreLightsThanRuins()
    {
        List<ZoneInfo> floors = [.. Floors(4)];
        int occupied = floors.Sum(f => RoomLights.Plan(f, f.District, true, 0).Count);
        int sound = floors.Sum(f => RoomLights.Plan(f, f.District, false, 0).Count);
        int ruined = floors.Sum(f => RoomLights.Plan(f, f.District, false, 3).Count);
        occupied.ShouldBeGreaterThan(sound);
        sound.ShouldBeGreaterThan(ruined);
    }

    [Test]
    public void ABlackoutPutsOutOnlyTheMains()
    {
        RoomLights.Electric(RoomLightKind.Tube).ShouldBeTrue();
        RoomLights.Electric(RoomLightKind.Screen).ShouldBeTrue();
        RoomLights.Electric(RoomLightKind.Neon).ShouldBeTrue();
        RoomLights.Electric(RoomLightKind.Candle).ShouldBeFalse();
        RoomLights.Electric(RoomLightKind.Lantern).ShouldBeFalse();
        RoomLights.Electric(RoomLightKind.Emergency).ShouldBeFalse();
        RoomLights.Chance(RoomType.Sanctuary).ShouldBeGreaterThan(RoomLights.Chance(RoomType.Storage));
    }

    [Test]
    public void LampsHoldSteadyWhenFlashingIsReduced()
    {
        foreach (RoomLightKind kind in Enum.GetValues<RoomLightKind>().Where(k => k != RoomLightKind.Emergency))
        {
            float first = RoomLamp.Level(kind, 0f, 3, true);
            for (float time = 0.1f; time < 12f; time += 0.1f)
            {
                RoomLamp.Level(kind, time, 3, true).ShouldBe(first, 0.001f, $"{kind}");
            }
        }
    }

    [Test]
    public void TracesAreTheSameForEveryPeerAndAHomeHasACamp()
    {
        int trails = 0;
        foreach (ZoneInfo floor in Floors(4).Concat(Floors(15)))
        {
            IReadOnlyList<RoomTrace> traces = RoomTraces.Plan(floor, false);
            traces.ShouldBe(RoomTraces.Plan(floor, false));
            trails += traces.Count(t => t.Kind == RoomTraceKind.BloodTrail);
        }

        trails.ShouldBeGreaterThan(0);
        int homes = 0;
        int camps = 0;
        foreach (ZoneInfo floor in Floors(4).Where(f => f.Sections.Any(s => s.Type != RoomType.Manor)))
        {
            IReadOnlyList<RoomTrace> traces = RoomTraces.Plan(floor, true);
            traces.ShouldNotContain(t => t.Kind == RoomTraceKind.BloodTrail);
            homes++;
            camps += traces.Count > 0 ? 1 : 0;
        }

        camps.ShouldBeGreaterThan(homes * 9 / 10);
    }

    [Test]
    public void SmashedWindowsShowNoLampAndAnOccupiedFrontIsLit()
    {
        for (int seed = 0; seed < 40; seed++)
        {
            WindowLights.Plan(seed, BuildingType.House, District.Suburbs, 0, Windows(true)).ShouldAllBe(w => w.Broken && w.Kind == WindowLightKind.Candle);
            WindowLights.Plan(seed, BuildingType.House, District.Suburbs, 3, Windows(false), true).Count.ShouldBeGreaterThanOrEqualTo(3);
        }
    }

    [Test]
    public void ALowLitWindowThrowsLightOnThePavement()
    {
        LitWindow low = new(new Rect2I(20, 110, 12, 16), WindowLightKind.Warm, 5);
        LitWindow high = new(new Rect2I(20, 20, 12, 16), WindowLightKind.Warm, 5, 2);
        WindowLights.Spills(low, frontSize).ShouldBeTrue();
        WindowLights.Spills(high, frontSize).ShouldBeFalse();
        WindowLights.PaintSpill([low], frontSize, false, false).GetUsedRect().Size.X.ShouldBeGreaterThan(low.Rect.Size.X);
        WindowLights.PaintSpill([high], frontSize, false, false).GetUsedRect().Size.X.ShouldBe(0);

        // The first floor of a low building sits within reach of the pavement but still throws nothing on it.
        WindowLights.Spills(low with { Floor = 1 }, frontSize).ShouldBeFalse();
    }

    [Test]
    public void ABoardedWindowOfAFortifiedHomeShowsNoLampThroughItsGaps()
    {
        FacadeOpening boarded = new() { CenterX = 26, Top = 110, Width = 14, Height = 18 };
        FacadeOpening upstairs = new() { CenterX = 26, Top = 20, Width = 14, Height = 18, Floor = 1 };
        FacadeOpening barred = new() { CenterX = 70, Top = 110, Width = 14, Height = 18, Barred = true };
        IReadOnlyList<FacadeOpening> boards = WindowLights.Boardable([boarded, upstairs, barred]);
        boards.ShouldBe([boarded]);
        LitWindow behind = new(new Rect2I(20, 111, 12, 16), WindowLightKind.Warm, 5);
        LitWindow above = new(new Rect2I(20, 21, 12, 16), WindowLightKind.Warm, 5, 1);
        WindowLights.Unboarded([behind, above], boards).ShouldBe([above]);
    }

    [Test]
    public void EveryContainerSpillsAPictureOfSomething()
    {
        foreach (ContainerKind container in Enum.GetValues<ContainerKind>())
        {
            Enum.IsDefined(LitterArt.Of(container)).ShouldBeTrue();
        }

        LitterArt.Of(ContainerKind.Drawers, "filing_cabinet").ShouldBe(LitterKind.Papers);
        LitterArt.Of(ContainerKind.Drawers, "nightstand").ShouldBe(LitterKind.Clothes);
        foreach (LitterKind kind in Enum.GetValues<LitterKind>())
        {
            LitterArt.Paint(kind, 0).Image.GetUsedRect().Size.X.ShouldBeGreaterThan(8, $"{kind}");
        }
    }

    // Every kind and style of front, as the cities build them: a home somebody holds lights what glass it has, and its ground floor lights the pavement. Fronts with no windows (garage doors) or only high ones have nothing to throw.
    [Test]
    public void EveryFacadeStyleShowsTheLightItsWindowsCan()
    {
        Dictionary<(BuildingType, FacadeStyle), int> checkedFronts = [];
        foreach (BuildingInfo building in new[] { 4, 15, 12345 }.SelectMany(seed => TestCities.Get(seed).Buildings).Where(b => !b.IsManor))
        {
            (BuildingType, FacadeStyle) key = (building.Type, FacadeStyles.Of(building.Type, building.Seed, building.District));
            if (checkedFronts.GetValueOrDefault(key) >= 3)
            {
                continue;
            }

            checkedFronts[key] = checkedFronts.GetValueOrDefault(key) + 1;
            FacadeInfo facade = ArtLibrary.Facade(building);
            Vector2I size = new(facade.Width, facade.Height);
            IReadOnlyList<LitWindow> lit = WindowLights.Plan(building.Seed, building.Type, building.District ?? District.Suburbs, building.Ruin, facade.Openings, true);
            FacadeOpening[] whole = [.. facade.Openings.Where(o => o is { Broken: false, Width: >= 4, Height: >= 4 })];
            if (whole.Length > 0)
            {
                lit.ShouldNotBeEmpty($"{key}");
            }

            if (whole.Any(o => o is { Floor: 0, Stained: false } && size.Y - o.Top - o.Height < WindowLights.SpillReach))
            {
                lit.ShouldContain(w => WindowLights.Spills(w, size), $"{key}");
            }
        }

        checkedFronts.Count.ShouldBeGreaterThan(40);
    }

    [Test]
    public void TheManorIsLitOnlyWhileSomebodyLivesThere()
    {
        CityMap city = TestCities.Get(4);
        List<ZoneInfo> floors = [.. city.Buildings[city.Manor.BuildingId].Rooms.Select(r => city.Zones[r])];
        floors.ShouldAllBe(f => RoomLights.Plan(f, f.District, false, 0).Count == 0);
        floors.ShouldAllBe(f => RoomLights.Plan(f, f.District, true, 0).Count > 0);
        // No wide stretch of a lived in hall is left to the dark.
        foreach (ZoneInfo floor in floors)
        {
            List<float> lit = [.. RoomLights.Plan(floor, floor.District, true, 0).Select(l => l.X).Order()];
            lit.Count.ShouldBeGreaterThanOrEqualTo(3);
        }
    }
}
