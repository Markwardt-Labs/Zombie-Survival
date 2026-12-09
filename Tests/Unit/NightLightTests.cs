namespace Markwardt.ZombieSurvival;

public class NightLightTests(Node testScene) : TestClass(testScene)
{
    private static readonly int[] seeds = [4, 15, 12345];

    [Test]
    public void WorkingLampsAreSeededAndAStreetKeepsAtLeastTwoOfThem()
    {
        List<int> lamps = [.. Enumerable.Range(1, 3)];
        foreach (District district in Enum.GetValues<District>())
        {
            bool[] a = NightLights.Working(lamps, district);
            a.ShouldBe(NightLights.Working(lamps, district));
            a.Count(w => w).ShouldBeGreaterThanOrEqualTo(2);
        }

        NightLights.Working([5], District.Downtown).ShouldBe([true]);
        NightLights.Working([], District.Downtown).ShouldBeEmpty();
    }

    [Test]
    public void MostLampsAreDeadInEveryDistrictOnALongStreet()
    {
        List<int> lamps = [.. Enumerable.Range(1, 400).Select(i => i * 7919)];
        foreach (District district in Enum.GetValues<District>())
        {
            float working = NightLights.Working(lamps, district).Count(w => w) / 400f;
            working.ShouldBeLessThan(0.6f, district.ToString());
            working.ShouldBeGreaterThan(0.05f, district.ToString());
        }
    }

    [Test]
    public void DistrictsGiveTheirOwnLamps()
    {
        HashSet<LampKind> medical = [.. Enumerable.Range(1, 200).Select(i => NightLights.KindOf(i * 31, District.Medical))];
        medical.ShouldContain(LampKind.Emergency);
        HashSet<LampKind> industrial = [.. Enumerable.Range(1, 200).Select(i => NightLights.KindOf(i * 31, District.Industrial))];
        industrial.ShouldContain(LampKind.Bright);
        industrial.ShouldNotContain(LampKind.Emergency);
        Enumerable.Range(1, 200).Select(i => NightLights.KindOf(i * 31, District.Waterfront)).ShouldContain(LampKind.Flicker);
        NightLights.ToneOf(LampKind.Emergency, District.Military, 3).ShouldBe(LampTone.Red);
        NightLights.EntranceKind(5, District.Medical).ShouldBeOneOf(LampKind.Emergency, LampKind.Steady);
        NightLights.EntranceShare(District.Medical).ShouldBeGreaterThan(NightLights.EntranceShare(District.Suburbs));
    }

    [Test]
    public void EmergencyLampsSwellSlowlyAndStayAtOnceWhenFlashingIsReduced()
    {
        float last = NightLights.EmergencyLevel(0f, 3, false);
        float swing = 0f;
        for (float t = 0.05f; t < 4f; t += 0.05f)
        {
            float level = NightLights.EmergencyLevel(t, 3, false);
            swing = Math.Max(swing, Math.Abs(level - last));
            level.ShouldBeInRange(0.1f, 1f);
            last = level;
        }

        swing.ShouldBeLessThan(0.2f);
        NightLights.EmergencyRate.ShouldBeLessThanOrEqualTo(1f);
        NightLights.EmergencyLevel(0.3f, 3, true).ShouldBe(NightLights.EmergencyLevel(2.1f, 3, true));
        LampPlan.Level(LampKind.Emergency, 1.1f, 4, false).ShouldBe(NightLights.EmergencyLevel(1.1f, 4, false));
    }

    [Test]
    public void LightsAreCappedAndTheNearestWin()
    {
        List<float> xs = [.. Enumerable.Range(0, 60).Select(i => i * 20f)];
        HashSet<int> picked = NightLights.Nearest(xs, 600f, 520f, NightLights.LampShare);
        picked.Count.ShouldBe(NightLights.LampShare);
        picked.ShouldContain(30);
        picked.ShouldNotContain(0);
        picked.ShouldBe(NightLights.Nearest(xs, 600f, 520f, NightLights.LampShare));
        NightLights.Nearest(xs, 0f, 100f, 24).Count.ShouldBe(6);
        NightLights.Nearest(xs, 0f, 100f, 0).ShouldBeEmpty();
        (NightLights.LampShare < NightLights.MaxLights).ShouldBeTrue();
        NightLights.MaxLights.ShouldBe(24);
    }

    [Test]
    public void EveryStreetOfTheTestCitiesHasWorkingLightsAndEntranceLampsHangOnTheirWall()
    {
        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            foreach (ZoneInfo street in city.Zones.Where(z => z.Kind == ZoneKind.Street))
            {
                IReadOnlyList<LampGlow> all = LampPlan.All(street);
                int poles = street.StreetProps.Count(p => p.Id == "lamp_post");
                int working = all.Count(l => l.Kind != LampKind.Dead && l.FootDrop == LampPlan.HeadHeight && !l.Warm);
                working.ShouldBeGreaterThanOrEqualTo(Math.Min(NightLights.MinWorking, poles));
                foreach (LampGlow entrance in all.Where(l => l.FootDrop != LampPlan.HeadHeight))
                {
                    entrance.Position.Y.ShouldBe(CityMap.BaseY - NightLights.EntranceHeight);
                    entrance.Kind.ShouldNotBe(LampKind.Dead);
                }

                all.Select(l => (l.Position, l.Kind, l.Tone, l.FootDrop)).ShouldBe(LampPlan.All(street).Select(l => (l.Position, l.Kind, l.Tone, l.FootDrop)));
            }
        }
    }

    [Test]
    public void TheGroundPoolIsAFlatSoftEllipseThatIsOnlyThereWhileTheLampBurns()
    {
        AmbientArt.ImageOf(AmbientArt.Pool(false)).GetWidth().ShouldBe(LampPlan.PoolWidth * 2);
        AmbientArt.ImageOf(AmbientArt.Pool(true)).GetHeight().ShouldBe(LampPlan.WidePoolHeight * 2);
        (LampPlan.PoolWidth > LampPlan.PoolHeight).ShouldBeTrue();
        NightLights.PoolStrength(0f, 1f).ShouldBe(0f);
        NightLights.PoolStrength(1f, 0f).ShouldBe(0f);
        NightLights.PoolStrength(1f, 1f).ShouldBe(1f);
    }

    [Test]
    public void FootprintsFollowTheSurfaceUnderTheFoot()
    {
        FootprintRules.Choose(true, WorldEventKind.ColdSnap, District.Downtown, 0).ShouldBe(PrintSurface.Snow);
        FootprintRules.Choose(true, WorldEventKind.Storm, District.Suburbs, 0).ShouldBe(PrintSurface.Mud);
        FootprintRules.Choose(true, WorldEventKind.Storm, District.Downtown, 0).ShouldBe(PrintSurface.Wet);
        FootprintRules.Choose(true, WorldEventKind.DustStorm, District.Downtown, 0).ShouldBe(PrintSurface.Dust);
        FootprintRules.Choose(true, WorldEventKind.None, District.Downtown, 0).ShouldBe(PrintSurface.None);
        FootprintRules.Choose(false, WorldEventKind.Storm, District.Downtown, 0).ShouldBe(PrintSurface.None);
        FootprintRules.Choose(false, WorldEventKind.None, District.Downtown, 3).ShouldBe(PrintSurface.Blood);
        FootprintRules.Carry(0, true).ShouldBe(FootprintRules.BloodSteps);
        FootprintRules.Carry(1, false).ShouldBe(0);
        FootprintRules.Carry(0, false).ShouldBe(0);
    }

    [Test]
    public void PrintsFadeAndATrailKeepsOnlyTheNewest()
    {
        foreach (PrintSurface surface in Enum.GetValues<PrintSurface>().Where(s => s != PrintSurface.None))
        {
            FootprintRules.Alpha(surface, 0f, 6).ShouldBeGreaterThan(0.2f);
            FootprintRules.Alpha(surface, FootprintRules.Life(surface), 6).ShouldBe(0f);
            FootprintRules.Alpha(surface, 1f, 6).ShouldBeGreaterThan(FootprintRules.Alpha(surface, FootprintRules.Life(surface) * 0.9f, 6));
        }

        FootprintRules.Life(PrintSurface.Wet).ShouldBeLessThan(FootprintRules.Life(PrintSurface.Mud));
        FootprintRules.Alpha(PrintSurface.Blood, 0f, 1).ShouldBeLessThan(FootprintRules.Alpha(PrintSurface.Blood, 0f, 6));
        FootprintTrail trail = new();
        for (int i = 0; i < 100; i++)
        {
            trail.Add(new Vector2(i * 4f, 200f), i % 2 == 0, true, PrintSurface.Snow, 0);
        }

        trail.Count.ShouldBe(FootprintRules.MaxPrints);
        trail.Add(Vector2.Zero, true, true, PrintSurface.None, 0);
        trail.Count.ShouldBe(FootprintRules.MaxPrints);
        trail.Free();
    }

    [Test]
    public void WeatherDrivesPuddlesSnowWindAndFog()
    {
        WeatherRules.Ease(0f, 1f, 1f).ShouldBe(0.3f);
        WeatherRules.Ease(1f, 0f, 1f).ShouldBe(0.97f);
        WeatherRules.Ease(0.2f, 0.2f, 5f).ShouldBe(0.2f);
        WeatherRules.PuddleFill(0f, 0f).ShouldBe(0f);
        WeatherRules.PuddleFill(1f, 0f).ShouldBe(1f);
        WeatherRules.PuddleFill(0.5f, 1f).ShouldBe(0.1f, 0.001f);
        WeatherRules.PuddleFill(0.3f, 0.9f).ShouldBe(0f);
        WeatherRules.SnowCover(WorldEventKind.ColdSnap).ShouldBe(1f);
        WeatherRules.SnowCover(WorldEventKind.Storm).ShouldBe(0f);
        WeatherRules.WindStrength(WorldEventKind.Windstorm).ShouldBeGreaterThan(WeatherRules.WindStrength(WorldEventKind.Storm));
        WeatherRules.WindStrength(WorldEventKind.None).ShouldBe(0f);
        WeatherRules.WindSpeed(0f).ShouldBe(1f);
        WeatherRules.WindSpeed(1f).ShouldBe(3f);
        WeatherRules.WindMoves(AmbientLoopKind.Flag).ShouldBeTrue();
        WeatherRules.WindMoves(AmbientLoopKind.Campfire).ShouldBeFalse();
        WeatherRules.FogDensity(District.Waterfront).ShouldBeGreaterThan(WeatherRules.FogDensity(District.Downtown));
        Enum.GetValues<District>().ShouldAllBe(d => WeatherRules.FogDensity(d) >= 0.5f && WeatherRules.FogDensity(d) <= 1.8f);
    }

    [Test]
    public void GlassShardsFallAndLieOnTheFloorBeforeTheyFade()
    {
        BurstEffect shards = new(FxKind.Shards, new SeededRandom(9));
        for (int i = 0; i < 20; i++)
        {
            shards._Process(0.05);
        }

        shards.Settled.ShouldBeFalse();
        shards.ZIndex.ShouldBeGreaterThan(0);
        shards.Modulate.A.ShouldBe(1f);
        shards.Free();
    }
}
