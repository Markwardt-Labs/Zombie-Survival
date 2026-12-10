namespace Markwardt.ZombieSurvival;

/// <summary>Rotten floorboards and sagging ceilings: where they are planned, what sets them off, what they remember and how they look.</summary>
public class IndoorHazardTests(Node testScene) : TestClass(testScene)
{
    private static readonly int[] seeds = [4, 15, 12345];

    [Test]
    public void TheSameCityPlansTheSameHazardsOfBothKinds()
    {
        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            IReadOnlyList<IndoorHazard> plan = IndoorHazardPlanner.Plan(city, new HashSet<int>());
            IndoorHazardPlanner.Plan(city, new HashSet<int>()).ShouldBe(plan);
            plan.Count(h => h.Kind == IndoorHazardKind.Floor).ShouldBeGreaterThan(10, $"seed {seed}");
            plan.Count(h => h.Kind == IndoorHazardKind.Ceiling).ShouldBeGreaterThan(5, $"seed {seed}");
            plan.Select(h => h.Id).Distinct().Count().ShouldBe(plan.Count);
        }
    }

    [Test]
    public void NoneWaitsInTheManorOnTheStartingStreetOrInALeftOutBuilding()
    {
        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            HashSet<int> excluded = [.. IndoorHazardPlanner.Plan(city, new HashSet<int>()).Select(h => h.Building).Distinct().Take(3)];
            foreach (IndoorHazard hazard in IndoorHazardPlanner.Plan(city, excluded))
            {
                BuildingInfo building = city.Buildings[hazard.Building];
                building.IsManor.ShouldBeFalse();
                building.Street.ShouldNotBe(city.StartZone);
                excluded.ShouldNotContain(hazard.Building);
                building.Rooms.ShouldContain(hazard.Zone);
            }
        }
    }

    [Test]
    public void EveryHazardCanBeWalkedRoundAndKeepsOffDoorwaysStairsAndContainers()
    {
        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            foreach (IndoorHazard hazard in IndoorHazardPlanner.Plan(city, new HashSet<int>()))
            {
                ZoneInfo floor = city.Zones[hazard.Zone];
                Rect2 box = IndoorHazardRules.Box(hazard.Kind, hazard.Position).GrowIndividual(12f, 8f, 12f, 8f);
                foreach (Vector2 corner in (ReadOnlySpan<Vector2>)[box.Position, box.End, new(box.Position.X, box.End.Y), new(box.End.X, box.Position.Y)])
                {
                    floor.CanStandBody(corner, true).ShouldBeTrue($"seed {seed} hazard {hazard.Id}");
                }

                floor.Doorways.ShouldNotContain(d => hazard.Position.DistanceTo(new Vector2(d.X, d.Y)) < 40f);
                floor.Gates.ShouldNotContain(g => hazard.Position.DistanceTo(floor.Standing(g)) < 40f);
                floor.Containers.ShouldNotContain(c => IndoorHazardRules.Covers(hazard, c.UsePoint, 10f));
            }
        }
    }

    [Test]
    public void CreepingNeverBreaksBoardsRunningAlwaysDoesAndDawdlingOnCrackedOnesDoes()
    {
        IndoorHazardRules.Breaks(false, 0f, false, false).ShouldBeFalse();
        IndoorHazardRules.Breaks(false, 0f, false, true).ShouldBeTrue();
        IndoorHazardRules.Breaks(true, 0.1f, false, false).ShouldBeFalse();
        IndoorHazardRules.Breaks(true, IndoorHazardRules.CrackedSeconds, false, false).ShouldBeTrue();
        IndoorHazardRules.Breaks(true, 9f, true, false).ShouldBeFalse();
    }

    [Test]
    public void OnlyALoudNoiseNearbyBringsACeilingDown()
    {
        Vector2 at = new(500f, 130f);
        IndoorHazardRules.Jars(at, at + new Vector2(100f, 0f), 400f).ShouldBeTrue();
        IndoorHazardRules.Jars(at, at + new Vector2(100f, 0f), RangedRules.SuppressedNoise).ShouldBeFalse();
        IndoorHazardRules.Jars(at, at + new Vector2(IndoorHazardRules.JarReach + 20f, 0f), 900f).ShouldBeFalse();
        IndoorHazardRules.Jars(at, at + new Vector2(0f, 20f), IndoorHazardRules.CrashRadius).ShouldBeTrue();
    }

    [Test]
    public void WhatHasGoneStaysGoneThroughASaveAndAJoin()
    {
        IndoorHazardState state = new();
        state.Set(10, IndoorHazardStage.Cracked);
        state.Set(20, IndoorHazardStage.Sprung);
        state.Set(31, IndoorHazardStage.Falling, 0.5f);
        state.Set(20, IndoorHazardStage.Cracked);
        state.Stage(20).ShouldBe(IndoorHazardStage.Sprung);

        SaveData? read = JsonSerializer.Deserialize<SaveData>(JsonSerializer.Serialize(new SaveData { IndoorHazards = state.ToSave() }));
        IndoorHazardState loaded = new();
        loaded.Load(read!.IndoorHazards);
        loaded.Stage(10).ShouldBe(IndoorHazardStage.Cracked);
        loaded.Stage(20).ShouldBe(IndoorHazardStage.Sprung);
        loaded.Stage(31).ShouldBe(IndoorHazardStage.Sprung);

        loaded.Load(JsonSerializer.Deserialize<IndoorHazardData>(JsonSerializer.Serialize(state.ToSync())));
        loaded.Stage(31).ShouldBe(IndoorHazardStage.Falling);
        loaded.Advance(1f).ShouldBe([31]);
        loaded.Load(new SaveData().IndoorHazards);
        loaded.Stage(20).ShouldBe(IndoorHazardStage.Whole);
    }

    [Test]
    public void EachStageLooksUnlikeTheLastAndSoundsReal()
    {
        PixelCanvas whole = IndoorHazardArt.PaintBoards(IndoorHazardStage.Whole, 1);
        PixelCanvas cracked = IndoorHazardArt.PaintBoards(IndoorHazardStage.Cracked, 1);
        PixelCanvas broken = IndoorHazardArt.PaintBoards(IndoorHazardStage.Sprung, 1);
        Differences(whole, cracked).ShouldBeGreaterThan(60);
        Differences(cracked, broken).ShouldBeGreaterThan(200);
        Differences(IndoorHazardArt.PaintSag(false, 1), IndoorHazardArt.PaintSag(true, 1)).ShouldBeGreaterThan(400);
        foreach (string name in (string[])["floorcreak", "floorcrash", "plastercreak", "plasterfall"])
        {
            SoundBank.Has(name).ShouldBeTrue(name);
        }

        HintPlan.Find("rotfloor").ShouldNotBeNull();
        HintPlan.Find("sagceiling").ShouldNotBeNull();
    }

    private static int Differences(PixelCanvas a, PixelCanvas b)
    {
        int count = 0;
        for (int y = 0; y < a.Height; y++)
        {
            for (int x = 0; x < a.Width; x++)
            {
                count += a.Get(x, y).IsEqualApprox(b.Get(x, y)) ? 0 : 1;
            }
        }

        return count;
    }
}
