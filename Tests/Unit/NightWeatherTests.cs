namespace Markwardt.ZombieSurvival;

/// <summary>Weather clothes of people, the street animals at night and against the dead, the newer happenings and the keepsake feats.</summary>
public class NightWeatherTests(Node testScene) : TestClass(testScene)
{
    private static List<SurvivorLook> Crowd()
        => [.. Enumerable.Range(0, 120).Select(i => SurvivorLook.Random(new SeededRandom(i + 3)))];

    [Test]
    public void PeopleDressForTheSkyTheSameWayEveryTimeAndKeepTheirArmor()
    {
        List<SurvivorLook> crowd = Crowd();
        crowd.ShouldAllBe(l => WeatherWearRules.Dress(l, WorldEventKind.None, true) == l && WeatherWearRules.Umbrella(l, WorldEventKind.None, true) == -1);
        foreach (WorldEventKind weather in new[] { WorldEventKind.Storm, WorldEventKind.ColdSnap, WorldEventKind.Heatwave, WorldEventKind.DustStorm })
        {
            crowd.ShouldAllBe(l => WeatherWearRules.Dress(l, weather, true) == WeatherWearRules.Dress(l, weather, true), weather.ToString());
            crowd.Count(l => WeatherWearRules.Dress(l, weather, true) != l).ShouldBeGreaterThan(30, weather.ToString());
        }

        crowd.Count(l => WeatherWearRules.Umbrella(l, WorldEventKind.Storm, true) >= 0).ShouldBeInRange(20, 80);
        crowd.ShouldAllBe(l => WeatherWearRules.Umbrella(l, WorldEventKind.Storm, false) == -1 && WeatherWearRules.Umbrella(l, WorldEventKind.ColdSnap, true) == -1);
        crowd.ShouldAllBe(l => WeatherWearRules.Dress(l, WorldEventKind.DustStorm, true).Neck == SurvivorLook.FaceCloth);
        foreach (SurvivorLook look in crowd)
        {
            SurvivorLook armored = look with { Vest = 3, Helmet = 2 };
            foreach (WorldEventKind weather in Enum.GetValues<WorldEventKind>())
            {
                SurvivorLook worn = WeatherWearRules.Dress(armored, weather, false);
                worn.Vest.ShouldBe(3);
                worn.Helmet.ShouldBe(2);
                worn.Accessory.ShouldBe(armored.Accessory);
            }
        }
    }

    [Test]
    public void OnlyTheCatArchesAndEveryShiningEyeSitsOnThePaintedAnimal()
    {
        CritterRules.Bristling(CritterKind.Cat).ShouldBe(CritterRules.Frames(CritterKind.Cat) - 1);
        Enum.GetValues<CritterKind>().Where(k => CritterRules.Bristling(k) >= 0).ShouldBe([CritterKind.Cat]);
        foreach (CritterKind kind in Enum.GetValues<CritterKind>().Where(CritterRules.EyesShine))
        {
            for (int frame = 0; frame < CritterRules.Frames(kind); frame++)
            {
                if (frame == CritterRules.Sleeping(kind) || (CritterRules.Flies(kind) && frame >= 3))
                {
                    continue;
                }

                Image image = CritterArt.ImageOf(CritterArt.Key(kind, 0, frame));
                (Vector2I at, int pair) = CritterArt.EyesOf(kind, frame);
                image.GetPixel(at.X, at.Y).A.ShouldBeGreaterThan(0f, $"{kind} {frame} {at}");
                image.GetPixel(at.X - pair, at.Y).A.ShouldBeGreaterThan(0f, $"{kind} {frame} {at} pair {pair}");
            }
        }

        SoundBank.Has(CritterRules.HissSound).ShouldBeTrue();
    }

    [Test]
    public void TheDeadThatHuntStartleAnimalsFromFartherThanTheOnesThatShuffle()
    {
        (float close, float run) = CritterRules.Alarm(CritterKind.Pigeon);
        float between = (close + run) / 2f;
        StartleRules.Bolts(between, StartleRules.HuntingSpeed, close, run).ShouldBeTrue();
        StartleRules.Bolts(between, 0f, close, run).ShouldBeFalse();
        StartleRules.Bolts(close - 1f, 0f, close, run).ShouldBeTrue();
    }

    [Test]
    public void TheCatTheHiveAndTheLampAnswerToTheHour()
    {
        foreach ((DailyEncounter rules, string flag, float before, float after) in new (DailyEncounter, string, float, float)[] { (new TreedCatEncounter(), "dusk", 17f, 20f), (new FallenHiveEncounter(), "asleep", 18f, 20f), (new WorkLampEncounter(), "dusk", 17f, 20f) })
        {
            EncounterPlan plan = Staged(rules);
            HashSet<string> keys = [];
            EncounterState state = new(plan, keys);
            Host host = new(keys) { Hour = before };
            rules.Tick(host, plan, state, 0.1f);
            state.Has(flag).ShouldBeFalse(rules.Kind.ToString());
            host.Hour = after;
            rules.Tick(host, plan, state, 0.1f);
            state.Has(flag).ShouldBeTrue(rules.Kind.ToString());
            host.Sounds.ShouldAllBe(s => SoundBank.Has(s));
        }
    }

    [Test]
    public void SleepingBeesGiveTheirCombQuietlyAndAwakeOnesWantSmoke()
    {
        FallenHiveEncounter hive = new();
        EncounterPlan plan = Staged(hive);
        EncounterState state = new(plan, []);
        Vector2 at = plan.Spots[0].Point;
        hive.Interact(plan, state, new EncounterWho(at, _ => 0))!.Step.ShouldBe("grabbed");
        hive.Interact(plan, state, new EncounterWho(at, id => id == "cloth" ? 1 : 0))!.PayItem.ShouldBe("cloth");
        state.Set("asleep");
        hive.Interact(plan, state, new EncounterWho(at, _ => 0))!.Step.ShouldBe("quiet");
    }

    [Test]
    public void TheScenesOfRoomsHaveAHintAndFeats()
    {
        HintPlan.Find("roomscene")!.When(new HintContext(10, false, false, new Dictionary<PlayStat, int>()) { SawScene = true }).ShouldBeTrue();
        HintPlan.Find("roomscene")!.When(new HintContext(10, false, false, new Dictionary<PlayStat, int>())).ShouldBeFalse();
        AchievementCatalog.Find("keepsake")!.Stat.ShouldBe(PlayStat.Keepsakes);
        AchievementCatalog.Find("keepsakes")!.Target.ShouldBeLessThanOrEqualTo(PropCatalog.SceneIds.Count);
    }

    private static EncounterPlan Staged(DailyEncounter rules)
    {
        EncounterPlan blank = new() { Key = EncounterKeys.Of(1, DailyPlanner.IndexBase + 1), Kind = rules.Kind, Zone = 1, Index = DailyPlanner.IndexBase + 1, District = District.Midtown, Anchor = new Vector2(900f, 246f), Seed = 7 };
        return rules.At(blank, blank.Anchor, new SeededRandom(1));
    }

    private sealed class Host(HashSet<string> keys) : IEncounterHost
    {
        public int Group => 1;

        public float Hour { get; set; }

        public double Clock { get; set; }

        public List<string> Sounds { get; } = [];

        public bool PlayerNear(int zone, Vector2 position, float radius)
            => true;

        public void Sound(string name, int zone, Vector2 position)
            => Sounds.Add(name);

        public void Flag(EncounterPlan plan, string flag)
            => keys.Add(EncounterKeys.Flag(plan.Key, flag));

        public void Give(int peer, IReadOnlyList<(string Id, int Count)> loot)
        {
        }

        public void Bark(int zone, Vector2 position, string text)
        {
        }

        public void SpawnZombies(int zone, Vector2 around, int count, float min, float max)
        {
        }

        public void SpawnRaiders(int zone, IReadOnlyList<Vector2> at)
        {
        }

        public void PlaceStash(int zone, Vector2 around, int seed)
        {
        }

        public void Reveal(int peer, int zone, Vector2 from)
        {
        }

        public void Morale()
        {
        }
    }
}
