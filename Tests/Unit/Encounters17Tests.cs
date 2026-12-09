namespace Markwardt.ZombieSurvival;

public class Encounters17Tests(Node testScene) : TestClass(testScene)
{
    private static readonly EncounterKind[] kinds =
    [
        EncounterKind.TriageTent, EncounterKind.RopeBasket, EncounterKind.VendingMachine, EncounterKind.StalledCar, EncounterKind.PigeonLoft,
        EncounterKind.RainCatcher, EncounterKind.PedalCharger, EncounterKind.FerryDock, EncounterKind.DisinfectionArch, EncounterKind.PostalCart,
    ];

    private static EncounterState StateOf(EncounterPlan plan, params string[] flags)
    {
        EncounterState state = new(plan, []);
        foreach (string flag in flags)
        {
            state.Set(flag);
        }

        return state;
    }

    private static EncounterAction? At(IEncounter rules, EncounterPlan plan, EncounterState state, string spot, params string[] bag)
        => rules.Interact(plan, state, new EncounterWho(plan.Spots.First(s => s.Id == spot).Point, i => bag.Contains(i) ? 3 : 0));

    // The first place along the streets of a shared city where the kind fits, so its rules are asked about a real layout whatever the planner chose.
    private static EncounterPlan Laid(EncounterKind kind)
    {
        CityMap city = TestCities.Get(4);
        IEncounter rules = EncounterRegistry.Of(kind);
        foreach (ZoneInfo zone in city.Zones.Where(z => z.Kind == ZoneKind.Street))
        {
            Lazy<NavGrid> grid = new(() => new NavGrid(zone));
            for (float x = 300f; x < zone.Width - 300f; x += 90f)
            {
                EncounterSite site = new(city, zone, 0, x, [], grid);
                EncounterPlan? plan = rules.Plan(site, SeededRandom.From(7, 1, (int)kind));
                if (plan != null && site.Accepts(plan))
                {
                    return plan;
                }
            }
        }

        throw new InvalidOperationException($"{kind} found no place");
    }

    [Test]
    public void TheTenKindsAreAppendedAndRegistered()
    {
        int first = (int)EncounterKind.TriageTent;
        first.ShouldBe((int)EncounterKind.MemorialWall + 1);
        for (int i = 0; i < kinds.Length; i++)
        {
            ((int)kinds[i]).ShouldBe(first + i);
            EncounterRegistry.Of(kinds[i]).Kind.ShouldBe(kinds[i]);
            Enum.GetValues<District>().Any(d => EncounterRegistry.Of(kinds[i]).Weight(d) > 0f).ShouldBeTrue($"{kinds[i]}");
        }
    }

    [Test]
    public void TheVignettesTurnUpAtMostOncePerStreetAndKeepClearOfTheOthers()
    {
        HashSet<EncounterKind> seen = [];
        foreach (int seed in new[] { 4, 15, 12345 })
        {
            List<EncounterPlan> plans = [.. EncounterPlanner.Plan(TestCities.Get(seed))];
            foreach (EncounterPlan plan in plans.Where(p => kinds.Contains(p.Kind)))
            {
                seen.Add(plan.Kind);
                plans.Count(p => p.Zone == plan.Zone && kinds.Contains(p.Kind)).ShouldBeLessThanOrEqualTo(1, $"seed {seed} zone {plan.Zone}");
                plans.Where(p => p.Zone == plan.Zone && p != plan).All(p => Math.Abs(p.Anchor.X - plan.Anchor.X) >= EncounterPlanner.ExtraClearance).ShouldBeTrue($"seed {seed} {plan.Key} {plan.Kind}");
            }
        }

        // The cities draw from the whole pool: most of the ten turn up across the shared seeds.
        seen.Count.ShouldBeGreaterThanOrEqualTo(6, string.Join(",", seen));
    }

    [Test]
    public void VignettesTradeRepeatedEncountersWithoutCrowdingTheStreetsOrDroppingAKind()
    {
        foreach (int seed in new[] { 4, 15, 12345 })
        {
            CityMap city = TestCities.Get(seed);
            List<EncounterPlan> replaced = [];
            List<EncounterPlan> plans = EncounterPlanner.Plan(city, replaced);
            float length = city.Zones.Where(z => z.Kind == ZoneKind.Street).Sum(z => z.Width) / 1000f;
            (plans.Count / length).ShouldBeLessThanOrEqualTo(1.2f, $"seed {seed}");
            replaced.ShouldNotBeEmpty($"seed {seed}");
            foreach (EncounterPlan old in replaced)
            {
                plans.ShouldContain(p => p.Kind == old.Kind, $"seed {seed}: {old.Kind} left the city");
                EncounterPlan taker = plans.Single(p => p.Zone == old.Zone && p.Index == EncounterPlanner.SwappedIndex + old.Index);
                kinds.ShouldContain(taker.Kind);
            }
        }
    }

    [Test]
    public void EveryStateOfEveryVignettePaintsAndNothingBlocksItsOwnSpots()
    {
        string[][] states = [[], ["a", "done"], ["b", "done"], ["sent"], ["sent", "back"], ["paid"], ["spray"], ["half"], ["half", "full"], ["done"]];
        foreach (EncounterKind kind in kinds)
        {
            IEncounter rules = EncounterRegistry.Of(kind);
            EncounterPlan plan = Laid(kind);
            foreach (string[] flags in states)
            {
                EncounterPicture picture = rules.Draw(plan, StateOf(plan, flags));
                picture.Sprites.ShouldNotBeEmpty($"{kind}");
                picture.Sprites.All(s => s.Canvas is { Width: > 0, Height: > 0 }).ShouldBeTrue($"{kind}");
                List<Rect2> blocks = EncounterBlockers.Of(picture);
                plan.Spots.Any(s => blocks.Any(b => b.HasPoint(s.Point))).ShouldBeFalse($"{kind} {string.Join(",", flags)}");
            }
        }
    }

    [Test]
    public void AChoiceGoesOneWayOnlyAndEachWayPaysDifferently()
    {
        foreach (EncounterKind kind in new[] { EncounterKind.TriageTent, EncounterKind.VendingMachine, EncounterKind.StalledCar, EncounterKind.PigeonLoft, EncounterKind.RainCatcher, EncounterKind.PostalCart })
        {
            IEncounter rules = EncounterRegistry.Of(kind);
            EncounterPlan plan = Laid(kind);
            foreach (string choice in new[] { "a", "b" })
            {
                HashSet<string> keys = [];
                EncounterState state = new(plan, keys);
                Host host = new(keys);
                rules.Act(host, plan, state, 1, choice).ShouldBeTrue($"{kind} {choice}");
                state.Done.ShouldBeTrue();
                ChoiceEncounter.Way(state).ShouldBe(choice == "a" ? 1 : 2);
                host.Gave.ShouldNotBeEmpty($"{kind} {choice}");
                host.Gave.All(g => ItemCatalog.Exists(g.Id)).ShouldBeTrue($"{kind} {choice}");
                rules.Act(host, plan, state, 1, choice == "a" ? "b" : "a").ShouldBeFalse($"{kind}");
                rules.Interact(plan, state, new EncounterWho(plan.Spots[0].Point, _ => 5)).ShouldBeNull();
            }
        }
    }

    [Test]
    public void TheBasketGoesUpComesBackAndIsEmptied()
    {
        IEncounter rules = EncounterRegistry.Of(EncounterKind.RopeBasket);
        EncounterPlan plan = Laid(EncounterKind.RopeBasket);
        HashSet<string> keys = [];
        EncounterState state = new(plan, keys);
        Host host = new(keys);
        At(rules, plan, state, "basket", "beans")!.Step.ShouldBe("send");
        At(rules, plan, state, "basket")!.Step.ShouldBeEmpty();
        rules.Act(host, plan, state, 1, "send").ShouldBeTrue();
        RopeBasketEncounter.Stage(state).ShouldBe(1);
        rules.Act(host, plan, state, 1, "take").ShouldBeFalse();
        rules.Tick(host, plan, state, RopeBasketEncounter.HaulSeconds + 0.1f);
        RopeBasketEncounter.Stage(state).ShouldBe(2);
        rules.Act(host, plan, state, 1, "take").ShouldBeTrue();
        RopeBasketEncounter.Stage(state).ShouldBe(3);
        host.Gave.ShouldNotBeEmpty();
        host.Revealed.ShouldBe(1);
    }

    [Test]
    public void TheFerryCastsOffAndLeavesAStashAndTheArchSpraysThenTurnsGreen()
    {
        foreach ((EncounterKind kind, string step, string spot, string item) in new[] { (EncounterKind.FerryDock, "pay", "ferryman", "fuel"), (EncounterKind.DisinfectionArch, "wash", "through", "water") })
        {
            IEncounter rules = EncounterRegistry.Of(kind);
            EncounterPlan plan = Laid(kind);
            HashSet<string> keys = [];
            EncounterState state = new(plan, keys);
            Host host = new(keys);
            At(rules, plan, state, spot, item)!.Step.ShouldBe(step);
            At(rules, plan, state, spot)!.Step.ShouldBeEmpty();
            rules.Act(host, plan, state, 1, step).ShouldBeTrue();
            state.Done.ShouldBeFalse();
            rules.Act(host, plan, state, 1, step).ShouldBeFalse();
            rules.Tick(host, plan, state, 10f);
            state.Done.ShouldBeTrue($"{kind}");
            host.Stashes.ShouldBe(1);
        }
    }

    [Test]
    public void ThePedalChargerNeedsTwoSpellsAndShowsEachStage()
    {
        IEncounter rules = EncounterRegistry.Of(EncounterKind.PedalCharger);
        EncounterPlan plan = Laid(EncounterKind.PedalCharger);
        HashSet<string> keys = [];
        EncounterState state = new(plan, keys);
        Host host = new(keys);
        PedalChargerEncounter.Charge(state).ShouldBe(0);
        rules.Act(host, plan, state, 1, "take").ShouldBeFalse();
        rules.Act(host, plan, state, 1, "pedal").ShouldBeTrue();
        PedalChargerEncounter.Charge(state).ShouldBe(1);
        rules.Act(host, plan, state, 1, "pedal").ShouldBeTrue();
        PedalChargerEncounter.Charge(state).ShouldBe(2);
        rules.Act(host, plan, state, 1, "pedal").ShouldBeFalse();
        rules.Act(host, plan, state, 1, "take").ShouldBeTrue();
        PedalChargerEncounter.Charge(state).ShouldBe(3);
    }

    [Test]
    public void TheRainJugsAreCountedByTheChoice()
    {
        EncounterPlan plan = Laid(EncounterKind.RainCatcher);
        RainCatcherEncounter.Jugs(StateOf(plan)).ShouldBe(3);
        RainCatcherEncounter.Jugs(StateOf(plan, "a")).ShouldBe(2);
        RainCatcherEncounter.Jugs(StateOf(plan, "b")).ShouldBe(0);
    }

    [Test]
    public void TheFourCuesHaveSoundsScenesAndWeightsOnlyInTheLaterGroups()
    {
        WorldCues.Round17.Count.ShouldBe(4);
        List<WorldSceneKind> scenes = [];
        foreach (WorldCue cue in WorldCues.Round17)
        {
            WorldCues.IsRound17(cue.Kind).ShouldBeTrue();
            WorldCues.Of(cue.Kind).ShouldBe(cue);
            SoundBank.Encounters17.ShouldContain(cue.Sound);
            scenes.Add(WorldSceneRules.OfEvent(cue.Kind));
            WorldEventPlan.IsTimed(cue.Kind).ShouldBeFalse();
            cue.NearMax.ShouldBeGreaterThan(cue.NearMin);
            cue.MaxSpawn.ShouldBeLessThanOrEqualTo(2);
        }

        scenes.ShouldNotContain(WorldSceneKind.None);
        scenes.Distinct().Count().ShouldBe(4);
        foreach (WorldSceneKind scene in scenes)
        {
            WorldSceneRules.SecondsOf(scene).ShouldBeGreaterThanOrEqualTo(30f);
        }

        List<(WorldEventKind, float)> early = [];
        WorldCues.AddRound17Weights(early, 1, District.Military, false);
        early.ShouldBeEmpty();
        List<(WorldEventKind, float)> second = [];
        WorldCues.AddRound17Weights(second, 2, District.Downtown, false);
        second.ShouldNotContain(w => w.Item1 == WorldEventKind.ConvoyPass);
        second.ShouldContain(w => w.Item1 == WorldEventKind.BlockSurge);
        List<(WorldEventKind, float)> later = [];
        WorldCues.AddRound17Weights(later, 3, District.Suburbs, true);
        later.ShouldContain(w => w.Item1 == WorldEventKind.ConvoyPass);
        later.ShouldNotContain(w => w.Item1 == WorldEventKind.ShopRaid);
        later.ShouldAllBe(w => w.Item2 > 0f);
    }

    [Test]
    public void EveryNewSoundBuildsWithoutClipping()
    {
        foreach (string name in SoundBank.Encounters17)
        {
            short[] samples = SoundBank.Samples(name);
            samples.Length.ShouldBeGreaterThan(SoundBank.SampleRate / 10, name);
            samples.Max(s => Math.Abs((int)s)).ShouldBeInRange(2000, 30000, name);
        }
    }

    [Test]
    public void EveryPlaceTradeHasItsOwnStationAndShowsOnlyWhatItDealsIn()
    {
        HashSet<string> pictures = [];
        foreach (SpecialService service in Enum.GetValues<SpecialService>())
        {
            IReadOnlyList<string> wares = PlaceWares.ItemsOf(service);
            wares.Count.ShouldBeLessThanOrEqualTo(PlaceWares.Shown);
            wares.All(ItemCatalog.Exists).ShouldBeTrue($"{service}");
            if (PlaceOffers.Stock(service).Count > 0)
            {
                wares.ShouldNotBeEmpty($"{service}");
                wares[0].ShouldBe(PlaceOffers.Stock(service)[0].Give);
            }

            PixelCanvas station = PlaceStationArt.Paint(service);
            pictures.Add(Convert.ToHexString(station.Image.GetData())).ShouldBeTrue($"{service} looks like another station");
        }
    }

    [Test]
    public void ARequestShowsWhatIsWantedAndThenThatItWasBrought()
    {
        SurvivorRequest fetch = new() { Id = 1, Member = 3, Kind = RequestKind.Fetch, Item = "beans", Count = 4 };
        SurvivorRequest scout = new() { Id = 2, Member = 5, Kind = RequestKind.Scout };
        CrewActor.DeliverableKey(fetch, null).ShouldBe("want:beans:4");
        CrewActor.DeliverableKey(scout, null).ShouldBe("task:Scout");
        CrewActor.DeliverableKey(null, null).ShouldBeEmpty();

        RequestState state = new();
        state.Add(fetch);
        state.Add(scout);
        state.Delivered(3).ShouldBeNull();
        state.Complete(fetch);
        state.Complete(scout);
        CrewActor.DeliverableKey(null, state.Delivered(3)).ShouldBe("full:beans");
        CrewActor.DeliverableKey(null, state.Delivered(5)).ShouldBe("done");

        RequestState loaded = new();
        loaded.Load(state.ToData());
        loaded.Delivered(3).ShouldBe("beans");
        loaded.Delivered(5).ShouldBe(string.Empty);
        DeliverableArt.Small("beans").Width.ShouldBe(14);
    }

    private sealed class Host(HashSet<string> keys) : IEncounterHost
    {
        public int Group => 2;

        public List<(string Id, int Count)> Gave { get; } = [];

        public int Revealed { get; private set; }

        public int Stashes { get; private set; }

        public void Give(int peer, IReadOnlyList<(string Id, int Count)> loot)
            => Gave.AddRange(loot);

        public void Bark(int zone, Vector2 position, string text)
        {
        }

        public void Sound(string name, int zone, Vector2 position)
        {
        }

        public void Flag(EncounterPlan plan, string flag)
            => keys.Add(EncounterKeys.Flag(plan.Key, flag));

        public void SpawnZombies(int zone, Vector2 around, int count, float min, float max)
        {
        }

        public void SpawnRaiders(int zone, IReadOnlyList<Vector2> at)
        {
        }

        public void PlaceStash(int zone, Vector2 around, int seed)
            => Stashes++;

        public void Reveal(int peer, int zone, Vector2 from)
            => Revealed++;

        public void Morale()
        {
        }

        public bool PlayerNear(int zone, Vector2 position, float radius)
            => false;
    }
}
