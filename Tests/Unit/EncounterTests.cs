namespace Markwardt.ZombieSurvival;

public class EncounterTests(Node testScene) : TestClass(testScene)
{
    private static readonly int[] seeds = [4, 15, 12345];

    private static string Describe(CityMap city)
        => string.Join(";", EncounterPlanner.Plan(city).Select(p => $"{p.Key}:{p.Kind}:{p.Anchor}:{p.Seed}:{string.Join(",", p.Points.OrderBy(q => q.Key).Select(q => $"{q.Key}={q.Value}"))}"));

    private static Dictionary<EncounterKind, EncounterPlan> OnePerKind()
    {
        Dictionary<EncounterKind, EncounterPlan> found = [];
        foreach (int seed in new[] { 4, 15, 12345 })
        {
            foreach (EncounterPlan plan in EncounterPlanner.Plan(TestCities.Get(seed)))
            {
                found.TryAdd(plan.Kind, plan);
            }
        }

        return found;
    }

    private static EncounterPlan? roadblock;

    private static EncounterPlan? gasLeak;

    // Rare kinds come from the shared seeds when one is planned there and are laid out by hand when not, once for the whole class.
    private static EncounterPlan Rare(EncounterKind kind)
    {
        foreach (int seed in new[] { 4, 15, 12345 })
        {
            if (EncounterPlanner.Plan(TestCities.Get(seed)).FirstOrDefault(p => p.Kind == kind) is { } planned)
            {
                return planned;
            }
        }

        CityMap city = TestCities.Get(4);
        foreach (ZoneInfo zone in city.Zones.Where(z => z.Kind == ZoneKind.Street))
        {
            Lazy<NavGrid> grid = new(() => new NavGrid(zone));
            for (float x = 600f; x < zone.Width - 600f; x += 130f)
            {
                if (EncounterRegistry.Of(kind).Plan(new EncounterSite(city, zone, 0, x, [], grid), SeededRandom.From(4, 77, (int)x)) is { } laid)
                {
                    return laid;
                }
            }
        }

        throw new InvalidOperationException($"no {kind} could be laid out");
    }

    private static EncounterPlan RoadblockPlan()
        => roadblock ??= Rare(EncounterKind.Roadblock);

    private static EncounterPlan GasLeakPlan()
        => gasLeak ??= Rare(EncounterKind.GasLeak);

    private static EncounterWho Who(EncounterPlan plan, string spot, Dictionary<string, int>? bag = null, string? held = null)
        => new(plan.Spots.First(s => s.Id == spot).Point, id => bag?.GetValueOrDefault(id) ?? 0, held);

    [Test]
    public void ThePlanIsTheSameEveryTimeForASeed()
    {
        foreach (int seed in seeds.Take(1))
        {
            string first = Describe(CityMap.Generate(seed));
            first.ShouldNotBeEmpty();
            Describe(CityMap.Generate(seed)).ShouldBe(first);
        }

        Describe(CityMap.Generate(seeds[0])).ShouldNotBe(Describe(CityMap.Generate(seeds[1])));
    }

    [Test]
    public void ThePlanMadeOnAWorkerThreadIsTheSameAsOnTheMainThread()
    {
        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            string onWorker = Task.Run(() => Describe(city)).GetAwaiter().GetResult();
            onWorker.ShouldNotBeEmpty();
            onWorker.ShouldBe(Describe(city), $"seed {seed}");
        }
    }

    [Test]
    public void AboutOneEncounterStandsInEveryTwelveHundredPixelsOfStreet()
    {
        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            List<EncounterPlan> plans = EncounterPlanner.Plan(city);
            float length = city.Zones.Where(z => z.Kind == ZoneKind.Street).Sum(z => z.Width);
            float perThousand = plans.Count / (length / 1000f);
            perThousand.ShouldBeInRange(0.55f, 1.2f, $"seed {seed}: {plans.Count} in {length}");
            foreach (ZoneInfo zone in city.Zones.Where(z => z.Kind == ZoneKind.Street && z.Width > 4000))
            {
                plans.Count(p => p.Zone == zone.Id).ShouldBeGreaterThanOrEqualTo(2, $"seed {seed} zone {zone.Id}");
            }
        }
    }

    [Test]
    public void KeysAreUniqueAndStartWithThePrefix()
    {
        foreach (int seed in seeds)
        {
            List<EncounterPlan> plans = EncounterPlanner.Plan(TestCities.Get(seed));
            plans.Select(p => p.Key).Distinct().Count().ShouldBe(plans.Count);
            plans.ShouldAllBe(p => p.Key == EncounterKeys.Of(p.Zone, p.Index) && EncounterKeys.IsEncounter(p.Key));
        }
    }

    [Test]
    public void EncountersStayAwayFromGatesDoorsAndRubble()
    {
        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            foreach (EncounterPlan plan in EncounterPlanner.Plan(city))
            {
                ZoneInfo zone = city.Zones[plan.Zone];
                (float X, float Radius)[] avoid = [.. zone.Gates.Where(g => g.Side.IsHorizontalEdge && g.Kind != GateKind.BackLadder).Select(g => (g.Position, EncounterSite.GateClearance)), .. city.Buildings.Where(b => b.Street == zone.Id).Select(b => (b.DoorX, EncounterSite.DoorClearance)), .. city.Rubble.Where(r => r.Zone == zone.Id).Select(r => (r.X, EncounterSite.RubbleClearance))];
                foreach (Vector2 foot in plan.Spots.Select(s => s.Point).Append(plan.Anchor))
                {
                    avoid.ShouldAllBe(a => Math.Abs(a.X - foot.X) >= a.Radius, $"seed {plan.Key} {plan.Kind} at {foot}");
                }

                if (zone.Id == 0)
                {
                    plan.Points.Values.ShouldAllBe(p => p.X < city.Manor.SpanX0 - 100f);
                }
            }
        }
    }

    [Test]
    public void NothingBlocksTheLaneAndPlanningLeavesTheBlockersAlone()
    {
        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            int[] before = city.Zones.Select(z => z.Blockers.Count).ToArray();
            foreach (EncounterPlan plan in EncounterPlanner.Plan(city))
            {
                plan.Points.Values.ShouldAllBe(p => p.Y <= EncounterSite.LaneTop - 6f, $"{plan.Key} {plan.Kind}");
                plan.Spots.ShouldAllBe(s => s.Point.Y <= EncounterSite.LaneTop, $"{plan.Key} {plan.Kind}");
            }

            city.Zones.Select(z => z.Blockers.Count).ToArray().ShouldBe(before);
        }
    }

    [Test]
    public void EverySpotCanBeStoodOnAndWalkedTo()
    {
        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            foreach (IGrouping<int, EncounterPlan> street in EncounterPlanner.Plan(city).GroupBy(p => p.Zone))
            {
                ZoneInfo zone = city.Zones[street.Key];
                NavGrid grid = new(zone);
                Vector2[] anchors = zone.Gates.Where(g => g.Side.IsHorizontalEdge).Select(zone.Arrival).ToArray();
                foreach (EncounterPlan plan in street)
                {
                    foreach (EncounterSpot spot in plan.Spots)
                    {
                        zone.CanStand(spot.Point).ShouldBeTrue($"{plan.Key} {plan.Kind} {spot.Id} at {spot.Point}");
                        spot.Reaches(spot.Point).ShouldBeTrue();
                        anchors.Any(a => grid.FindPath(a, spot.Point, 40000) != null).ShouldBeTrue($"seed {seed} {plan.Key} {plan.Kind} {spot.Id} at {spot.Point}");
                    }
                }
            }
        }
    }

    [Test]
    public void EveryKindTurnsUpAndTheRegistryHoldsThemAll()
    {
        EncounterRegistry.All.Count.ShouldBe(Enum.GetValues<EncounterKind>().Length);
        foreach (EncounterKind kind in Enum.GetValues<EncounterKind>())
        {
            EncounterRegistry.Of(kind).Kind.ShouldBe(kind);
            EncounterRegistry.Of(kind).Name.ShouldNotBeEmpty();
        }

        OnePerKind().Keys.Count.ShouldBeGreaterThanOrEqualTo(8);
    }

    [Test]
    public void DistrictsFavourTheirOwnKinds()
    {
        EncounterRegistry.Of(EncounterKind.Soldier).Weight(District.Military).ShouldBeGreaterThan(EncounterRegistry.Of(EncounterKind.Soldier).Weight(District.Suburbs));
        EncounterRegistry.Of(EncounterKind.GasLeak).Weight(District.Industrial).ShouldBeGreaterThan(EncounterRegistry.Of(EncounterKind.GasLeak).Weight(District.OldTown));
        EncounterRegistry.Of(EncounterKind.Shrine).Weight(District.OldTown).ShouldBeGreaterThan(EncounterRegistry.Of(EncounterKind.Shrine).Weight(District.Industrial));
        EncounterRegistry.Of(EncounterKind.Dog).Weight(District.Suburbs).ShouldBeGreaterThan(EncounterRegistry.Of(EncounterKind.Dog).Weight(District.Military));
    }

    [Test]
    public void EncounterKeysRoundTripAndLiveInTheSearchedSet()
    {
        EncounterKeys.Flag("enc:3:1", "done").ShouldBe("enc:3:1");
        EncounterKeys.Flag("enc:3:1", "open").ShouldBe("enc:3:1:open");
        EncounterKeys.TryParse("enc:3:1:open", out string encounter, out string flag).ShouldBeTrue();
        encounter.ShouldBe("enc:3:1");
        flag.ShouldBe("open");
        EncounterKeys.TryParse("enc:3:1", out encounter, out flag).ShouldBeTrue();
        flag.ShouldBe("done");
        EncounterKeys.TryParse("3:1", out _, out _).ShouldBeFalse();
        EncounterKeys.TryParse("enc:x:1", out _, out _).ShouldBeFalse();

        EncounterPlan plan = RoadblockPlan();
        HashSet<string> keys = ["1:2"];
        EncounterBook book = new([plan], keys);
        EncounterState state = book.State(plan);
        state.Done.ShouldBeFalse();
        int version = state.Version;
        state.Set("switch").ShouldBeTrue();
        state.Set("switch").ShouldBeFalse();
        state.Version.ShouldBe(version + 1);
        state.Has("switch").ShouldBeTrue();
        keys.ShouldContain($"{plan.Key}:switch");
        state.Set("done");
        keys.ShouldContain(plan.Key);
        state.Keys().Order().ToArray().ShouldBe([plan.Key, $"{plan.Key}:switch"]);
        book.Find(plan.Key).ShouldBeSameAs(state);
        book.DoneCount().ShouldBe(1);

        EncounterBook reloaded = new([plan], [.. keys]);
        reloaded.State(plan).Has("switch").ShouldBeTrue();
        reloaded.State(plan).Done.ShouldBeTrue();
    }

    [Test]
    public void EveryKindDrawsInEveryStateWithPaintedPieces()
    {
        foreach ((EncounterKind kind, EncounterPlan plan) in OnePerKind())
        {
            IEncounter rules = EncounterRegistry.Of(kind);
            foreach (string[] flags in new[] { Array.Empty<string>(), ["switch", "open", "sealed", "off"], ["switch", "open", "sealed", "off", "done"] })
            {
                HashSet<string> keys = [];
                EncounterState state = new(plan, keys);
                foreach (string flag in flags)
                {
                    state.Set(flag);
                }

                EncounterPicture picture = rules.Draw(plan, state);
                (picture.Sprites.Count + picture.Figures.Count).ShouldBeGreaterThan(0, $"{kind}");
                foreach (EncounterSprite sprite in picture.Sprites)
                {
                    (sprite.Canvas != null || StreetPropCatalog.All.Any(d => d.Id == sprite.Prop)).ShouldBeTrue($"{kind} {sprite.Name} {sprite.Prop}");
                    if (sprite.Canvas != null)
                    {
                        sprite.Canvas.Width.ShouldBeGreaterThan(0);
                    }
                }
            }
        }
    }

    [Test]
    public void TheTravelerAsksForMedicineOrACanAndPaysWithAMapOrAStash()
    {
        EncounterPlan plan = OnePerKind()[EncounterKind.Traveler];
        IEncounter rules = EncounterRegistry.Of(plan.Kind);
        HashSet<string> keys = [];
        EncounterState state = new(plan, keys);
        RecordingHost host = new(keys);
        EncounterAction hint = rules.Interact(plan, state, Who(plan, "traveler"))!;
        hint.Step.ShouldBeEmpty();
        hint.Prompt.ShouldContain("needs");
        EncounterAction medicine = rules.Interact(plan, state, Who(plan, "traveler", new() { ["bandage"] = 2 }))!;
        (medicine.Step, medicine.PayItem, medicine.PayCount).ShouldBe(("help", "bandage", 2));
        EncounterAction can = rules.Interact(plan, state, Who(plan, "traveler", new() { ["beans"] = 1, ["bandage"] = 1 }))!;
        (can.PayItem, can.PayCount).ShouldBe(("beans", 1));
        rules.Act(host, plan, state, 1, "nonsense").ShouldBeFalse();
        rules.Act(host, plan, state, 1, "help").ShouldBeTrue();
        state.Done.ShouldBeTrue();
        (host.Gave.Any(g => g.Id == "mapfragment") || host.Stashes > 0).ShouldBeTrue();
        host.Barks.ShouldNotBeEmpty();
        rules.Act(host, plan, state, 1, "help").ShouldBeFalse();
        rules.Interact(plan, state, Who(plan, "traveler", new() { ["bandage"] = 2 })).ShouldBeNull();
    }

    [Test]
    public void BothTravelerRewardsHappenAcrossSeeds()
    {
        bool map = false;
        bool stash = false;
        foreach (int seed in new[] { 4, 15, 12345 })
        {
            foreach (EncounterPlan plan in EncounterPlanner.Plan(TestCities.Get(seed)).Where(p => p.Kind == EncounterKind.Traveler))
            {
                HashSet<string> keys = [];
                RecordingHost host = new(keys);
                EncounterRegistry.Of(plan.Kind).Act(host, plan, new EncounterState(plan, keys), 1, "help");
                map |= host.Gave.Any(g => g.Id == "mapfragment");
                stash |= host.Stashes > 0;
            }
        }

        (map && stash).ShouldBeTrue($"map {map} stash {stash}");
    }

    [Test]
    public void TheRoadblockNeedsTheBreakerThenTheFuseThenGivesACache()
    {
        EncounterPlan plan = RoadblockPlan();
        IEncounter rules = EncounterRegistry.Of(plan.Kind);
        HashSet<string> keys = [];
        EncounterState state = new(plan, keys);
        RecordingHost host = new(keys);
        rules.Interact(plan, state, Who(plan, "fuse"))!.Step.ShouldBeEmpty();
        rules.Act(host, plan, state, 1, "open").ShouldBeFalse();
        rules.Act(host, plan, state, 1, "loot").ShouldBeFalse();
        rules.Interact(plan, state, Who(plan, "switch"))!.Step.ShouldBe("switch");
        rules.Act(host, plan, state, 1, "switch").ShouldBeTrue();
        rules.Interact(plan, state, Who(plan, "switch")).ShouldBeNull();
        rules.Interact(plan, state, Who(plan, "fuse"))!.Step.ShouldBe("open");
        rules.Act(host, plan, state, 1, "open").ShouldBeTrue();
        rules.Interact(plan, state, Who(plan, "cache"))!.Step.ShouldBe("loot");
        rules.Act(host, plan, state, 1, "loot").ShouldBeTrue();
        state.Done.ShouldBeTrue();
        host.Gave.Count.ShouldBeGreaterThan(3);
        host.Gave.ShouldAllBe(g => ItemCatalog.Exists(g.Id) && g.Count > 0);
        Math.Abs(plan.Point("switch").X - plan.Anchor.X).ShouldBeGreaterThanOrEqualTo(180f);
    }

    [Test]
    public void TheDogIsFreedAndThanksWithFood()
    {
        EncounterPlan plan = Rare(EncounterKind.Dog);
        IEncounter rules = EncounterRegistry.Of(plan.Kind);
        HashSet<string> keys = [];
        EncounterState state = new(plan, keys);
        RecordingHost host = new(keys);
        rules.Interact(plan, state, Who(plan, "gate"))!.Step.ShouldBe("free");
        rules.Tick(host, plan, state, 0.1f);
        rules.Act(host, plan, state, 2, "free").ShouldBeTrue();
        state.Done.ShouldBeTrue();
        host.Gave.ShouldAllBe(g => ItemCatalog.Exists(g.Id));
        host.Gave.Any(g => ItemCatalog.Get(g.Id).Kind == ItemKind.Food).ShouldBeTrue();
        rules.Interact(plan, state, Who(plan, "gate")).ShouldBeNull();
    }

    [Test]
    public void TheDogBarksWhileAPlayerIsNear()
    {
        EncounterPlan plan = Rare(EncounterKind.Dog);
        IEncounter rules = EncounterRegistry.Of(plan.Kind);
        HashSet<string> keys = [];
        EncounterState state = new(plan, keys);
        RecordingHost host = new(keys) { PlayerIsNear = true };
        for (int i = 0; i < 200; i++)
        {
            rules.Tick(host, plan, state, 0.1f);
        }

        host.Barks.Count.ShouldBeGreaterThanOrEqualTo(1);
        host.Barks.Count.ShouldBeLessThan(8);
    }

    [Test]
    public void TakingTheBaitSpringsTheAmbush()
    {
        EncounterPlan plan = OnePerKind()[EncounterKind.Looters];
        IEncounter rules = EncounterRegistry.Of(plan.Kind);
        HashSet<string> keys = [];
        EncounterState state = new(plan, keys);
        RecordingHost host = new(keys) { Group = 3 };
        rules.Act(host, plan, state, 1, "take").ShouldBeTrue();
        host.Gave.ShouldNotBeEmpty();
        host.RaidersSpawned.ShouldBe(0);
        for (int i = 0; i < 15; i++)
        {
            rules.Tick(host, plan, state, 0.1f);
        }

        host.RaidersSpawned.ShouldBeInRange(3, 4);
        rules.Act(host, plan, state, 1, "take").ShouldBeFalse();
        LootersEncounter.Hiding(plan).ShouldAllBe(p => Math.Abs(p.X - plan.Anchor.X) > 100f);
    }

    [Test]
    public void AnAmbushSavedBeforeItSpringsStillSpringsOnce()
    {
        EncounterPlan plan = OnePerKind()[EncounterKind.Looters];
        IEncounter rules = EncounterRegistry.Of(plan.Kind);
        HashSet<string> keys = [];
        RecordingHost host = new(keys) { Group = 1, PlayerIsNear = true };
        rules.Act(host, plan, new EncounterState(plan, keys), 1, "take").ShouldBeTrue();

        // A load keeps the flags and drops the timers.
        EncounterState loaded = new(plan, keys);
        for (int i = 0; i < 40; i++)
        {
            rules.Tick(host, plan, loaded, 0.1f);
        }

        int raiders = host.RaidersSpawned;
        raiders.ShouldBeInRange(2, 4);
        EncounterState again = new(plan, keys);
        for (int i = 0; i < 40; i++)
        {
            rules.Tick(host, plan, again, 0.1f);
        }

        host.RaidersSpawned.ShouldBe(raiders);
    }

    [Test]
    public void AnAmbushFinishedInAnOlderSaveStaysQuiet()
    {
        EncounterPlan plan = OnePerKind()[EncounterKind.Looters];
        HashSet<string> keys = [EncounterKeys.Flag(plan.Key, "done")];
        RecordingHost host = new(keys) { PlayerIsNear = true };
        EncounterState state = new(plan, keys);
        for (int i = 0; i < 40; i++)
        {
            EncounterRegistry.Of(plan.Kind).Tick(host, plan, state, 0.1f);
        }

        host.RaidersSpawned.ShouldBe(0);
    }

    [Test]
    public void TheRadioPointsAtASourceAndTheShrineLiftsTheMood()
    {
        EncounterPlan radio = Rare(EncounterKind.Radio);
        HashSet<string> keys = [];
        RecordingHost host = new(keys);
        EncounterState radioState = new(radio, keys);
        EncounterRegistry.Of(radio.Kind).Interact(radio, radioState, Who(radio, "car"))!.Seconds.ShouldBeGreaterThan(2f);
        EncounterRegistry.Of(radio.Kind).Act(host, radio, radioState, 5, "tune").ShouldBeTrue();
        host.Revealed.ShouldBe([5]);

        EncounterPlan shrine = Rare(EncounterKind.Shrine);
        EncounterState shrineState = new(shrine, keys);
        EncounterRegistry.Of(shrine.Kind).Interact(shrine, shrineState, Who(shrine, "shrine"))!.Step.ShouldBeEmpty();
        EncounterAction offer = EncounterRegistry.Of(shrine.Kind).Interact(shrine, shrineState, Who(shrine, "shrine", new() { ["cloth"] = 3 }))!;
        (offer.Step, offer.PayItem, offer.PayCount).ShouldBe(("offer", "cloth", 1));
        EncounterRegistry.Of(shrine.Kind).Act(host, shrine, shrineState, 1, "offer").ShouldBeTrue();
        host.Morales.ShouldBe(1);
        shrineState.Done.ShouldBeTrue();
    }

    [Test]
    public void TheSoldierTradesABandageForAmmoAndArmor()
    {
        EncounterPlan plan = OnePerKind()[EncounterKind.Soldier];
        IEncounter rules = EncounterRegistry.Of(plan.Kind);
        HashSet<string> keys = [];
        EncounterState state = new(plan, keys);
        RecordingHost host = new(keys) { Group = 3 };
        rules.Interact(plan, state, Who(plan, "soldier"))!.Step.ShouldBeEmpty();
        EncounterAction dress = rules.Interact(plan, state, Who(plan, "soldier", new() { ["bandage"] = 1 }))!;
        (dress.Step, dress.PayItem).ShouldBe(("dress", "bandage"));
        rules.Act(host, plan, state, 1, "dress").ShouldBeTrue();
        host.Gave.Any(g => g.Id.StartsWith("ammo_", StringComparison.Ordinal)).ShouldBeTrue();
        host.Gave.Any(g => g.Id is "riothelmet" or "motojacket" or "flakvest" or "platecarrier" or "bikehelmet" or "leatherjacket").ShouldBeTrue();
        host.Gave.ShouldAllBe(g => ItemCatalog.Exists(g.Id));
        state.Done.ShouldBeTrue();
    }

    [Test]
    public void TheGasLeakHurtsUntilMaskedSealedOrTimed()
    {
        EncounterPlan plan = GasLeakPlan();
        IEncounter rules = EncounterRegistry.Of(plan.Kind);
        HashSet<string> keys = [];
        EncounterState state = new(plan, keys);
        double thick = Enumerable.Range(0, 36).Select(i => (double)i).First(c => GasLeakEncounter.IsThick(c, plan.Seed));
        double thin = Enumerable.Range(0, 36).Select(i => (double)i).First(c => !GasLeakEncounter.IsThick(c, plan.Seed));
        EncounterWho inside = new(plan.Anchor, _ => 0);
        rules.Hazard(plan, state, thick, inside).ShouldBeGreaterThan(0f);
        rules.Hazard(plan, state, thin, inside).ShouldBe(0f);
        rules.Hazard(plan, state, thick, new EncounterWho(plan.Anchor + new Vector2(300f, 0f), _ => 0)).ShouldBe(0f);
        rules.Hazard(plan, state, thick, new EncounterWho(plan.Anchor, id => id == "riothelmet" ? 1 : 0)).ShouldBe(0f);

        RecordingHost host = new(keys);
        rules.Interact(plan, state, Who(plan, "valve"))!.Step.ShouldBeEmpty();
        rules.Interact(plan, state, Who(plan, "valve", new() { ["wrench"] = 1 }))!.Step.ShouldBe("seal");
        rules.Act(host, plan, state, 1, "seal").ShouldBeTrue();
        rules.Hazard(plan, state, thick, inside).ShouldBe(0f);
        rules.Act(host, plan, state, 1, "loot").ShouldBeTrue();
        host.Gave.ShouldNotBeEmpty();
        state.Done.ShouldBeTrue();
    }

    [Test]
    public void ThePowerLineIsCutOrInsulatedAndLootLiesUnderIt()
    {
        EncounterPlan plan = OnePerKind()[EncounterKind.PowerLine];
        IEncounter rules = EncounterRegistry.Of(plan.Kind);
        EncounterWho bare = new(plan.Anchor, _ => 0);
        rules.Hazard(plan, new EncounterState(plan, []), 0d, bare).ShouldBeGreaterThan(0f);
        rules.Hazard(plan, new EncounterState(plan, []), 0d, new EncounterWho(plan.Anchor, id => id == "waders" ? 1 : 0)).ShouldBe(0f);
        rules.Hazard(plan, new EncounterState(plan, []), 0d, new EncounterWho(plan.Anchor + new Vector2(90f, 0f), _ => 0)).ShouldBe(0f);

        HashSet<string> keys = [];
        EncounterState state = new(plan, keys);
        RecordingHost host = new(keys);
        rules.Interact(plan, state, Who(plan, "box"))!.Step.ShouldBeEmpty();
        rules.Interact(plan, state, Who(plan, "box", new() { ["axe"] = 1 }))!.Step.ShouldBe("cut");
        EncounterAction tape = rules.Interact(plan, state, Who(plan, "box", new() { ["tape"] = 2 }))!;
        (tape.Step, tape.PayItem, tape.PayCount).ShouldBe(("insulate", "tape", 2));
        rules.Act(host, plan, state, 1, "cut").ShouldBeTrue();
        rules.Hazard(plan, state, 0d, bare).ShouldBe(0f);
        rules.Interact(plan, state, Who(plan, "box"))!.Step.ShouldBe("loot");
        rules.Act(host, plan, state, 1, "loot").ShouldBeTrue();
        host.Gave.ShouldNotBeEmpty();
        state.Done.ShouldBeTrue();
    }

    [Test]
    public void TheShutterIsQuickerWithACrowbarAndNoisyEitherWay()
    {
        EncounterPlan plan = OnePerKind()[EncounterKind.Shutter];
        IEncounter rules = EncounterRegistry.Of(plan.Kind);
        HashSet<string> keys = [];
        EncounterState state = new(plan, keys);
        RecordingHost host = new(keys) { Group = 2 };
        float bare = rules.Interact(plan, state, Who(plan, "shop"))!.Seconds;
        float tool = rules.Interact(plan, state, Who(plan, "shop", new() { ["crowbar"] = 1 }))!.Seconds;
        tool.ShouldBeLessThan(bare);
        rules.Act(host, plan, state, 1, "loot").ShouldBeFalse();
        rules.Act(host, plan, state, 1, "force").ShouldBeTrue();
        host.ZombiesSpawned.ShouldBeGreaterThanOrEqualTo(3);
        host.Sounds.ShouldContain("crash");
        rules.Act(host, plan, state, 1, "force").ShouldBeFalse();
        rules.Interact(plan, state, Who(plan, "shop"))!.Step.ShouldBe("loot");
        rules.Act(host, plan, state, 1, "loot").ShouldBeTrue();
        host.Gave.Count.ShouldBeGreaterThanOrEqualTo(5);
        host.Gave.ShouldAllBe(g => ItemCatalog.Exists(g.Id) && g.Count > 0);
        state.Done.ShouldBeTrue();
    }

    [Test]
    public void ARefusedStepIsTheOnlyOneThatLeavesTheEncounterOpen()
    {
        foreach ((EncounterKind kind, EncounterPlan plan) in OnePerKind())
        {
            IEncounter rules = EncounterRegistry.Of(kind);
            HashSet<string> keys = [];
            EncounterState state = new(plan, keys);
            RecordingHost host = new(keys);
            rules.Act(host, plan, state, 1, "bogus").ShouldBeFalse($"{kind}");
            state.Done.ShouldBeFalse($"{kind}");
            host.Gave.ShouldBeEmpty($"{kind}");
        }
    }

    private sealed class RecordingHost(HashSet<string> keys) : IEncounterHost
    {
        public int Group { get; init; } = 1;

        public bool PlayerIsNear { get; init; }

        public List<(string Id, int Count)> Gave { get; } = [];

        public List<string> Barks { get; } = [];

        public List<string> Sounds { get; } = [];

        public List<int> Revealed { get; } = [];

        public int Stashes { get; private set; }

        public int Morales { get; private set; }

        public int ZombiesSpawned { get; private set; }

        public int RaidersSpawned { get; private set; }

        public void Give(int peer, IReadOnlyList<(string Id, int Count)> loot)
            => Gave.AddRange(loot);

        public void Bark(int zone, Vector2 position, string text)
            => Barks.Add(text);

        public void Sound(string name, int zone, Vector2 position)
            => Sounds.Add(name);

        public void Flag(EncounterPlan plan, string flag)
            => keys.Add(EncounterKeys.Flag(plan.Key, flag));

        public void SpawnZombies(int zone, Vector2 around, int count, float min, float max)
            => ZombiesSpawned += count;

        public void SpawnRaiders(int zone, IReadOnlyList<Vector2> at)
            => RaidersSpawned += at.Count;

        public void PlaceStash(int zone, Vector2 around, int seed)
            => Stashes++;

        public void Reveal(int peer, int zone, Vector2 from)
            => Revealed.Add(peer);

        public void Morale()
            => Morales++;

        public bool PlayerNear(int zone, Vector2 position, float radius)
            => PlayerIsNear;
    }
}
