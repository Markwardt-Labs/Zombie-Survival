namespace Markwardt.ZombieSurvival;

/// <summary>The happenings of the days: where they stand, how the days differ and what each does for the player.</summary>
public class DailyHappeningTests(Node testScene) : TestClass(testScene)
{
    private static readonly int[] seeds = [4, 15, 12345];

    private static readonly DailyEncounter[] kinds = [.. EncounterRegistry.All.OfType<DailyEncounter>().OrderBy(k => k.Kind)];

    private static Dictionary<int, List<Vector2>> SitesOf(CityMap city)
        => DailyPlanner.Sites(city, [.. ForagePlan.Plan(city, city.Seed).Select(s => (s.Zone, s.Position))]);

    private static string Describe(IEnumerable<EncounterPlan> plans)
        => string.Join(";", plans.Select(p => $"{p.Key}:{p.Kind}:{p.Anchor}:{p.Seed}"));

    private static EncounterPlan Staged(DailyEncounter rules)
    {
        EncounterPlan blank = new() { Key = EncounterKeys.Of(1, DailyPlanner.IndexBase + 1), Kind = rules.Kind, Zone = 1, Index = DailyPlanner.IndexBase + 1, District = District.Midtown, Anchor = new Vector2(900f, 246f), Seed = 7 };
        return rules.At(blank, blank.Anchor, new SeededRandom(1));
    }

    // Plays a happening through every step it offers a player who carries what it asks for.
    private static (Host Host, EncounterState State, int Steps) Play(DailyEncounter rules, EncounterPlan plan, params string[] flags)
    {
        HashSet<string> keys = [.. flags.Select(f => EncounterKeys.Flag(plan.Key, f))];
        EncounterState state = new(plan, keys);
        Host host = new(keys);
        int steps = 0;
        while (!state.Done && steps < 4)
        {
            EncounterAction? action = plan.Spots.Select(s => rules.Interact(plan, state, new EncounterWho(s.Point, _ => 0))).FirstOrDefault(a => a is { Step.Length: > 0 });
            action.ShouldNotBeNull($"{rules.Kind} offers nothing");
            action.Prompt.ShouldNotBeEmpty();
            rules.Act(host, plan, state, 1, action.Step).ShouldBeTrue($"{rules.Kind} {action.Step}");
            steps++;
        }

        return (host, state, steps);
    }

    [Test]
    public void AJoiningPlayerLeavesOutTheSameHappeningAsTheHostForABoxOrAParkedCart()
    {
        EncounterPlan plan = Staged(kinds[0]);
        GardenState garden = new();
        garden.Place(plan.Zone, plan.Anchor + new Vector2(18f, 6f), "Host");
        HaulState haul = new();
        haul.SetOut([(plan.Zone, plan.Anchor + new Vector2(300f, 0f)), (plan.Zone + 1, plan.Anchor)], []);

        // The client reads what the host sends a joiner.
        GardenState joinedGarden = new();
        joinedGarden.Load(JsonSerializer.Deserialize<GardenData>(JsonSerializer.Serialize(garden.ToData()))!, 99);
        HaulState joinedHaul = new();
        joinedHaul.Load(JsonSerializer.Deserialize<HaulData>(JsonSerializer.Serialize(haul.ToData()))!, 99, true);

        DailyPlanner.Covered(plan, joinedGarden.Planters.Select(p => (p.Zone, p.Position))).ShouldBeTrue();
        DailyPlanner.Covered(plan, joinedHaul.Carts.Select(c => (c.Zone, c.Position))).ShouldBeFalse("one cart is far off and one in another street");
        DailyPlanner.Covered(plan, [(plan.Zone, plan.Anchor + new Vector2(-30f, -8f))]).ShouldBeTrue();
        DailyPlanner.Covered(plan, [(plan.Zone, plan.Anchor + new Vector2(0f, 40f))]).ShouldBeFalse("out in the road");
    }

    [Test]
    public void OnlyALiveHappeningRingsOrArcs()
    {
        EncounterPlan plan = Staged(kinds[0]);
        DailyPlanner.IsPast(plan, 1).ShouldBeFalse();
        DailyPlanner.IsPast(plan, 2).ShouldBeTrue();
        kinds.Where(k => !k.MovesPastItsDay).Select(k => k.Kind).ShouldBe([EncounterKind.CrashedDrone, EncounterKind.RingingPhone, EncounterKind.BatteryTrolley], true);
    }

    [Test]
    public void EveryDistrictHasSeveralHappeningsAndThePlannerOfTheLastingOnesNeverPlacesOne()
    {
        kinds.Length.ShouldBe(12);
        foreach (District district in Enum.GetValues<District>())
        {
            kinds.Count(k => k.Weight(district) > 0f).ShouldBeGreaterThanOrEqualTo(3, district.ToString());
        }

        foreach (int seed in seeds)
        {
            TestCities.Get(seed).PlannedEncounters.ShouldAllBe(p => !DailyPlanner.IsDaily(p) && EncounterRegistry.Of(p.Kind) is DailyEncounter == false);
        }
    }

    [Test]
    public void EveryStreetKeepsPlacesClearOfDoorsAndEveryKindTurnsUpOverTheDays()
    {
        HashSet<EncounterKind> seen = [];
        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            Dictionary<int, List<Vector2>> sites = SitesOf(city);
            sites.Values.ShouldAllBe(s => s.Count > 0 && s.Count <= DailyPlanner.MaxSites, $"seed {seed} {string.Join(" ", sites.Select(s => $"{s.Key}:{city.Zones[s.Key].District}={s.Value.Count}"))}");
            List<EncounterPlan> week = [.. Enumerable.Range(1, 12).SelectMany(day => DailyPlanner.Plan(city, sites, day))];
            seen.UnionWith(week.Select(p => p.Kind));
            week.Select(p => p.Key).Distinct().Count().ShouldBe(week.Count);
            foreach (EncounterPlan plan in week)
            {
                ZoneInfo zone = city.Zones[plan.Zone];
                EncounterRegistry.Of(plan.Kind).Weight(zone.District).ShouldBeGreaterThan(0f, plan.Key);
                EncounterBlockers.Of(plan, new EncounterState(plan, [])).ShouldBeEmpty($"{plan.Kind} appears while people are about, so it blocks nothing");
                foreach (EncounterSpot spot in plan.Spots)
                {
                    (zone.CanStandBody(spot.Point, true) || zone.CanStandBody(spot.Point + new Vector2(-6f, 0f), true)).ShouldBeTrue($"seed {seed} {plan.Key} {plan.Kind} {spot.Point}");
                    spot.Point.Y.ShouldBeLessThanOrEqualTo(EncounterSite.LaneTop);
                    zone.Gates.Where(g => g.Side.IsHorizontalEdge).Any(g => zone.NearGate(g, spot.Point)).ShouldBeFalse($"seed {seed} {plan.Key} {plan.Kind}: a door would take the key");
                }
            }
        }

        seen.Count.ShouldBe(kinds.Length, string.Join(",", seen));
    }

    [Test]
    public void TheSameDayIsTheSameEverywhereAndAStreetDoesNotRepeatItselfTheNextDay()
    {
        CityMap city = TestCities.Get(4);
        Dictionary<int, List<Vector2>> sites = SitesOf(city);
        Describe(DailyPlanner.Plan(city, SitesOf(city), 3)).ShouldBe(Describe(DailyPlanner.Plan(city, sites, 3)));
        DailyPlanner.Plan(city, sites, 1).ShouldContain(p => p.Zone == city.StartZone);
        foreach (ZoneInfo zone in city.Zones.Where(z => z.Kind == ZoneKind.Street))
        {
            List<EncounterKind> cycle = DailyPlanner.Cycle(city.Seed, zone.Id, zone.District);
            cycle.Count.ShouldBeGreaterThanOrEqualTo(3);
            for (int i = 0; i < cycle.Count; i++)
            {
                cycle[i].ShouldNotBe(cycle[(i + 1) % cycle.Count], $"{zone.District} street {zone.Id}");
            }
        }
    }

    [Test]
    public void EveryHappeningCanBeFinishedOnceAndGivesRealThings()
    {
        foreach (DailyEncounter rules in kinds)
        {
            EncounterPlan plan = Staged(rules);
            (Host host, EncounterState state, int steps) = Play(rules, plan);
            state.Done.ShouldBeTrue(rules.Kind.ToString());
            host.Given.ShouldAllBe(g => ItemCatalog.Exists(g.Id) && g.Count > 0);
            if (rules.Kind != EncounterKind.RingingPhone)
            {
                host.Given.ShouldNotBeEmpty(rules.Kind.ToString());
            }

            rules.Act(host, plan, state, 1, "take").ShouldBeFalse();
            rules.Interact(plan, state, new EncounterWho(plan.Spots[0].Point, _ => 9)).ShouldBeNull();
            host.Sounds.ShouldAllBe(s => SoundBank.Has(s));
            host.Sounds.ShouldNotBeEmpty(rules.Kind.ToString());
            foreach (EncounterState drawn in new[] { new EncounterState(plan, []), state })
            {
                foreach (EncounterSprite sprite in rules.Draw(plan, drawn).Sprites)
                {
                    (sprite.Canvas?.Spilled ?? 0).ShouldBe(0, $"{rules.Kind} {sprite.Name} done={drawn.Done}");
                }
            }
        }
    }

    [Test]
    public void FeedingTheHensKeepsTheEggsAndSnatchingThemBringsTheDead()
    {
        LooseHensEncounter hens = new();
        EncounterPlan plan = Staged(hens);
        (Host snatched, _, _) = Play(hens, plan);
        snatched.Zombies.ShouldBeGreaterThan(0);
        HashSet<string> keys = [];
        EncounterState state = new(plan, keys);
        EncounterAction? fed = hens.Interact(plan, state, new EncounterWho(plan.Spots[0].Point, id => id == "bread" ? 1 : 0));
        fed.ShouldNotBeNull();
        fed.PayItem.ShouldBe("bread");
        Host calm = new(keys);
        hens.Act(calm, plan, state, 1, fed.Step).ShouldBeTrue();
        calm.Zombies.ShouldBe(0);
        calm.Given.Sum(g => g.Count).ShouldBeGreaterThan(snatched.Given.Sum(g => g.Count));
    }

    [Test]
    public void WhatKeepsBadlyTurnsAsTheDayGoesAndPaysLess()
    {
        foreach ((DailyEncounter rules, string flag) in new (DailyEncounter, string)[] { (new MedicCoolerEncounter(), "warm"), (new GullCatchEncounter(), "warm"), (new StewPotEncounter(), "burnt") })
        {
            EncounterPlan plan = Staged(rules);
            HashSet<string> keys = [];
            EncounterState state = new(plan, keys);
            Host host = new(keys) { Hour = 9f };
            rules.Tick(host, plan, state, 0.1f);
            state.Has(flag).ShouldBeFalse(rules.Kind.ToString());
            host.Hour = 19f;
            rules.Tick(host, plan, state, 0.1f);
            state.Has(flag).ShouldBeTrue(rules.Kind.ToString());
            (Host late, _, _) = Play(rules, plan, flag);
            (Host early, _, _) = Play(rules, plan);
            late.Given.Select(g => g.Id).SequenceEqual(early.Given.Select(g => g.Id)).ShouldBe(rules is GullCatchEncounter, rules.Kind.ToString());
            late.Given.Sum(g => g.Count).ShouldBeLessThanOrEqualTo(early.Given.Sum(g => g.Count) + 1, rules.Kind.ToString());
        }

        DailyEncounter.Late(2f, 13f).ShouldBeTrue();
        DailyEncounter.Late(7f, 13f).ShouldBeFalse();
    }

    [Test]
    public void APhoneRingsTheDeadInUntilTheCallerGivesUpAndATrolleyStingsUntilUnplugged()
    {
        RingingPhoneEncounter phone = new();
        EncounterPlan plan = Staged(phone);
        HashSet<string> keys = [];
        EncounterState state = new(plan, keys);
        Host host = new(keys);
        for (int i = 0; i < 80 && !state.Done; i++)
        {
            phone.Tick(host, plan, state, 1f);
        }

        state.Done.ShouldBeTrue();
        host.Lures.ShouldBeGreaterThan(8);
        host.Reveals.ShouldBe(0);

        BatteryTrolleyEncounter trolley = new();
        EncounterPlan cart = Staged(trolley);
        EncounterState live = new(cart, []);
        EncounterWho near = new(cart.Point("it") + BatteryTrolleyEncounter.ArcAt, _ => 0);
        trolley.Hazard(cart, live, 0.5d, near).ShouldBeGreaterThan(0f);
        trolley.Hazard(cart, live, 2.5d, near).ShouldBe(0f);
        trolley.Interact(cart, live, new EncounterWho(cart.Spots.First(s => s.Id == "it").Point, _ => 0))!.Step.ShouldBeEmpty();
        live.Set("unplugged");
        trolley.Hazard(cart, live, 0.5d, near).ShouldBe(0f);
    }

    [Test]
    public void ASoundComesAtTheStartOfItsMotionAndNotPartWayThrough()
    {
        RingingPhoneEncounter phone = new();
        EncounterPlan plan = Staged(phone);
        HashSet<string> keys = [];
        EncounterState state = new(plan, keys);
        Host host = new(keys) { Clock = 1.7d };
        phone.Tick(host, plan, state, 0.1f);
        host.Sounds.ShouldBeEmpty();
        host.Clock = 3.55d;
        phone.Tick(host, plan, state, 0.1f);
        host.Sounds.Count.ShouldBe(1);

        // The next one waits for the next period of the clock the lamp blinks by.
        for (int i = 0; i < 40; i++)
        {
            host.Clock += 0.1d;
            phone.Tick(host, plan, state, 0.1f);
        }

        host.Sounds.Count.ShouldBe(2);
    }

    [Test]
    public void AHappeningIsSeenFartherAheadWhereTheCameraStopsAtAStreetEnd()
    {
        DailyPlanner.InSight(600f, 40f, 2400f, 640f).ShouldBeTrue();
        DailyPlanner.InSight(1800f, 2380f, 2400f, 640f).ShouldBeTrue();
        DailyPlanner.InSight(1700f, 1200f, 2400f, 640f).ShouldBeFalse();
        DailyPlanner.InSight(900f, 1200f, 2400f, 640f).ShouldBeTrue();
    }

    [Test]
    public void ANewDayReplacesTheHappeningsAndKeepsWhatWasDone()
    {
        CityMap city = TestCities.Get(4);
        Dictionary<int, List<Vector2>> sites = SitesOf(city);
        HashSet<string> keys = [];
        EncounterBook book = new(city.PlannedEncounters, keys);
        book.SetDay(1, DailyPlanner.Plan(city, sites, 1));
        EncounterPlan first = book.Daily.First(p => p.Zone == city.StartZone);
        book.LiveIn(city.StartZone).ShouldContain(first);
        book.InZone(city.StartZone).ShouldNotContain(first);
        book.State(first).Set("done");
        book.DoneCount().ShouldBe(0);
        book.SetDay(2, DailyPlanner.Plan(city, sites, 2));
        book.Find(first.Key).ShouldBeNull();
        book.Daily.ShouldNotContain(p => p.Key == first.Key);
        book.State(first).Done.ShouldBeTrue();
        book.SetDay(1, DailyPlanner.Plan(city, sites, 1));
        book.Find(first.Key)!.Done.ShouldBeTrue();
        EncounterKeys.TryParse(first.Key, out _, out _).ShouldBeTrue();
    }

    private sealed class Host(HashSet<string> keys) : IEncounterHost
    {
        public int Group => 2;

        public float Hour { get; set; } = 10f;

        public double Clock { get; set; }

        public List<(string Id, int Count)> Given { get; } = [];

        public List<string> Sounds { get; } = [];

        public int Zombies { get; private set; }

        public int Lures { get; private set; }

        public int Reveals { get; private set; }

        public void Give(int peer, IReadOnlyList<(string Id, int Count)> loot)
            => Given.AddRange(loot);

        public void Bark(int zone, Vector2 position, string text)
            => text.ShouldNotContain(((char)0x2014).ToString());

        public void Sound(string name, int zone, Vector2 position)
            => Sounds.Add(name);

        public void Flag(EncounterPlan plan, string flag)
            => keys.Add(EncounterKeys.Flag(plan.Key, flag));

        public void Lure(int zone, Vector2 position, float radius)
            => Lures++;

        public void SpawnZombies(int zone, Vector2 around, int count, float min, float max)
            => Zombies += count;

        public void SpawnRaiders(int zone, IReadOnlyList<Vector2> at)
        {
        }

        public void PlaceStash(int zone, Vector2 around, int seed)
        {
        }

        public void Reveal(int peer, int zone, Vector2 from)
            => Reveals++;

        public void Morale()
        {
        }

        public bool PlayerNear(int zone, Vector2 position, float radius)
            => true;
    }
}
