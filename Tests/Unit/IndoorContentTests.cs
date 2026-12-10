namespace Markwardt.ZombieSurvival;

/// <summary>What is inside the buildings: the room scenes, the animals and the sounds of a room.</summary>
public class IndoorContentTests(Node testScene) : TestClass(testScene)
{
    private static readonly int[] seeds = [4, 15, 12345];

    private static IReadOnlyList<RoomScene> Scenes(CityMap city)
        => RoomScenes.Plan(city.Buildings, city.Zones, city.Seed, new HashSet<int>());

    private static IEnumerable<(ZoneInfo Floor, IndoorSpot Spot)> Life(CityMap city)
        => city.Zones.Where(z => z.IsRoom).SelectMany(z => IndoorLife.Plan(z, city.Buildings[z.BuildingId].Type, city.Buildings[z.BuildingId].Ruin, false).Select(s => (z, s)));

    private static float[] Levels(BuildingType building, float hour, bool storm = false)
    {
        float[] levels = new float[AmbiencePlan.LayerCount];
        AmbiencePlan.Fill(new AmbienceScene(ZoneKind.Room, AccessType.Street, District.Suburbs, storm, RideKind.None, false, Building: building, Hour: hour), levels, new float[AmbiencePlan.LayerCount]);
        return levels;
    }

    [Test]
    public void EveryRoomSceneTurnsUpAndTheyAreCommonEnoughToMeet()
    {
        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            IReadOnlyList<RoomScene> plans = Scenes(city);
            plans.Select(p => p.Prop).Distinct().Order().ShouldBe(PropCatalog.SceneIds.Order(), $"seed {seed}");
            plans.Count.ShouldBeGreaterThan(city.Zones.Count(z => z.IsRoom) / 5, $"seed {seed}");
            foreach (RoomScene plan in plans)
            {
                RoomSection section = city.Zones[plan.Zone].SectionAt(plan.X, plan.FootY)!;
                PropCatalog.Get(plan.Prop).Rooms.ShouldContain(section.Type, $"seed {seed} {plan.Prop}");
            }

            Scenes(city).ShouldBe(plans, $"seed {seed}");
        }
    }

    [Test]
    public void ScenesAreAddedAfterEverythingElseAndCutNoRoute()
    {
        CityMap city = CityMap.Generate(4);
        IReadOnlyList<RoomScene> plans = Scenes(city);
        foreach (IGrouping<int, RoomScene> floorPlans in plans.GroupBy(p => p.Zone))
        {
            ZoneInfo floor = city.Zones[floorPlans.Key];
            string[] before = [.. floor.Props.Select(p => $"{p.Index}:{p.Def.Id}:{p.X}:{p.FootY}:{p.Seed}")];
            Vector2[] points = [.. floor.Gates.Select(floor.Arrival), .. floor.Containers.Select(c => floor.Props[c.PropIndex].UsePoint)];
            NavGrid open = new(floor);
            int[] regions = [.. points.Select(open.Region)];

            RoomScenes.Apply(city.Zones, [.. floorPlans]);

            floor.Props.Take(before.Length).Select(p => $"{p.Index}:{p.Def.Id}:{p.X}:{p.FootY}:{p.Seed}").ShouldBe(before);
            floor.Props.Count.ShouldBe(before.Length + floorPlans.Count());
            NavGrid blocked = new(floor);
            int[] after = [.. points.Select(blocked.Region)];
            for (int a = 0; a < points.Length; a++)
            {
                for (int b = a + 1; b < points.Length; b++)
                {
                    if (regions[a] >= 0 && regions[a] == regions[b])
                    {
                        after[a].ShouldBe(after[b], $"zone {floor.Id}: {points[a]} and {points[b]} are cut apart by {string.Join(",", floorPlans.Select(p => p.Prop))}");
                    }
                }
            }
        }
    }

    [Test]
    public void ExcludedBuildingsAndTheManorGetNoScene()
    {
        CityMap city = TestCities.Get(15);
        HashSet<int> excluded = [.. city.Buildings.Where(b => !b.IsManor && b.Id % 2 == 0).Select(b => b.Id)];
        foreach (RoomScene plan in RoomScenes.Plan(city.Buildings, city.Zones, city.Seed, excluded))
        {
            BuildingInfo building = city.Buildings[city.Zones[plan.Zone].BuildingId];
            building.IsManor.ShouldBeFalse();
            excluded.ShouldNotContain(building.Id);
        }
    }

    [Test]
    public void ScenesOfABaseAreClearedAwayAndPutBackWithoutLosingAPiece()
    {
        CityMap city = CityMap.Generate(4);
        IReadOnlyList<RoomScene> plans = Scenes(city);
        RoomScenes.Apply(city.Zones, plans);
        RoomScene plan = plans[0];
        ZoneInfo floor = city.Zones[plan.Zone];
        Vector2 middle = Colliders.Of(PropCatalog.Get(plan.Prop), plan.X, plan.FootY).GetCenter();
        int pieces = floor.Props.Count;
        floor.CanStand(middle).ShouldBeFalse();

        RoomScenes.SetStowed(city.Zones, plans, floor.BuildingId, true);
        floor.CanStand(middle).ShouldBeTrue();
        floor.Props.Count.ShouldBe(pieces);

        RoomScenes.SetStowed(city.Zones, plans, floor.BuildingId, false);
        floor.CanStand(middle).ShouldBeFalse();
    }

    [Test]
    public void EveryIndoorAnimalLivesSomewhereAndAKeptHouseHasNoVermin()
    {
        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            (ZoneInfo Floor, IndoorSpot Spot)[] life = [.. Life(city)];
            foreach (IndoorKind kind in Enum.GetValues<IndoorKind>().Where(k => k != IndoorKind.Flies))
            {
                life.Count(l => l.Spot.Kind == kind).ShouldBeGreaterThan(5, $"seed {seed} {kind}");
            }

            foreach ((ZoneInfo floor, IndoorSpot spot) in life.Where(l => l.Spot.Kind is IndoorKind.Roach or IndoorKind.Rat or IndoorKind.Pigeon))
            {
                floor.CanStand(spot.At).ShouldBeTrue($"seed {seed} zone {floor.Id} {spot.Kind} at {spot.At}");
            }

            foreach (ZoneInfo floor in city.Zones.Where(z => z.IsRoom))
            {
                BuildingInfo building = city.Buildings[floor.BuildingId];
                IndoorLife.Plan(floor, building.Type, building.Ruin, true).ShouldAllBe(s => s.Kind == IndoorKind.Mouse);
            }
        }
    }

    [Test]
    public void FliesComeToWhatHasSpoiled()
    {
        CityMap city = CityMap.Generate(4);
        RoomScenes.Apply(city.Zones, Scenes(city));
        (ZoneInfo Floor, IndoorSpot Spot)[] flies = [.. Life(city).Where(l => l.Spot.Kind == IndoorKind.Flies)];
        flies.Length.ShouldBeGreaterThan(5);
        foreach ((ZoneInfo floor, IndoorSpot spot) in flies)
        {
            floor.Props.ShouldContain(p => IndoorLife.Spoiled.Contains(p.Def.Id) && p.X == spot.At.X);
        }
    }

    [Test]
    public void AMouseKeepsToItsHoleAndAPigeonFliesUpFromAPerson()
    {
        CityMap city = TestCities.Get(4);
        (ZoneInfo Floor, IndoorSpot Spot)[] life = [.. Life(city)];
        (ZoneInfo floor, IndoorSpot spot) = life.First(l => l.Spot.Kind == IndoorKind.Mouse);
        IndoorCreature mouse = new(spot, floor);
        mouse.Out.ShouldBeFalse();
        bool came = false;
        for (int i = 0; i < 100 && !came; i++)
        {
            mouse.Step(0.1f, []);
            came = mouse.Out;
        }

        came.ShouldBeTrue("a mouse comes out in a quiet room");
        for (int i = 0; i < 40; i++)
        {
            mouse.Step(0.1f, [mouse.Position + new Vector2(20f, 0f)]);
        }

        mouse.Out.ShouldBeFalse("a mouse is back down its hole with somebody there");
        mouse.Free();

        (ZoneInfo roost, IndoorSpot bird) = life.First(l => l.Spot.Kind == IndoorKind.Pigeon && l.Floor.SectionAt(l.Spot.At.X, l.Spot.At.Y)!.Row == 0);
        IndoorCreature pigeon = new(bird, roost);
        for (int i = 0; i < 40; i++)
        {
            pigeon.Step(0.1f, [bird.At + new Vector2(24f, 0f)]);
        }

        pigeon.Roosting.ShouldBeTrue("a pigeon sits up on the back wall");
        pigeon.TakeSound()!.Value.Name.ShouldBe(CritterRules.FlushSound);
        pigeon.Free();
    }

    [Test]
    public void RoomsSoundByWhatTheyAreAndWhatHourItIs()
    {
        Levels(BuildingType.House, 12f)[(int)AmbienceLayer.Hearth].ShouldBe(1f);
        Levels(BuildingType.Diner, 12f)[(int)AmbienceLayer.Larder].ShouldBe(1f);
        Levels(BuildingType.Church, 12f)[(int)AmbienceLayer.Hearth].ShouldBe(0f);
        Levels(BuildingType.House, 23f)[(int)AmbienceLayer.NightPane].ShouldBeGreaterThan(0f);
        Levels(BuildingType.House, 7f)[(int)AmbienceLayer.DawnPane].ShouldBeGreaterThan(0f);
        float[] noon = Levels(BuildingType.House, 12f);
        noon[(int)AmbienceLayer.NightPane].ShouldBe(0f);
        noon[(int)AmbienceLayer.DawnPane].ShouldBe(0f);
        Levels(BuildingType.House, 23f, true)[(int)AmbienceLayer.NightPane].ShouldBe(0f);
    }

    [Test]
    public void ARadioAndStandingWaterAreHeard()
    {
        PlaceSounds.OfProp("scene_radio").ShouldBe("static");
        PlaceSounds.OfProp("scene_water").ShouldBe("tapdrip");
    }
}
