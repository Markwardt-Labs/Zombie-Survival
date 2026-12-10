namespace Markwardt.ZombieSurvival;

public class PlaceTests(Node testScene) : TestClass(testScene)
{
    private static readonly int[] seeds = [4, 15, 12345];

    private static readonly Dictionary<int, (List<SpecialPlan> Plans, HashSet<int> Excluded)> cache = [];

    private static (List<SpecialPlan> Plans, HashSet<int> Excluded) Planned(int seed)
    {
        if (cache.TryGetValue(seed, out (List<SpecialPlan>, HashSet<int>) found))
        {
            return found;
        }

        CityMap city = TestCities.Get(seed);
        List<SurvivorEncounter> encounters = SurvivorPlanner.Plan(city.Buildings, city.Zones, seed);
        List<SurvivorEncounter> specialists = SpecialistPlanner.Plan(city.Buildings, city.Zones, seed, city.DistrictOf, encounters.Select(e => e.Id).ToHashSet());
        HashSet<int> excluded = [.. encounters.Select(e => e.Id), .. specialists.Select(e => e.Id), .. city.Sources.Values];
        List<SafehousePlan> safehouses = SafehousePlanner.Plan(city.Buildings, city.Zones, seed, city.DistrictOf, excluded);
        excluded.UnionWith(safehouses.Select(p => p.Building));
        List<SecretPlan> secrets = SecretRooms.Plan(city.Buildings, city.Zones, seed, city.DistrictOf, excluded);
        HashSet<int> taken = [.. excluded, .. secrets.Select(s => s.Building)];
        List<SpecialPlan> plans = SpecialPlanner.Plan(city.Buildings, city.Zones, seed, city.DistrictOf, taken);
        cache[seed] = (plans, taken);
        return cache[seed];
    }

    private static DialogueSpeaker Speaker(SpecialLocation location)
        => new() { Id = location.SpeakerId, Kind = DialogueKind.Place, Name = location.Character.Name, Personality = location.Character.Personality, Tone = location.Character.Tone, Look = location.Character.Look, Home = 0, Place = location, Cost = [] };

    private static DialogueContext Context(SpecialLocation location, int trust = 0, int day = 5, int reputation = 3, IReadOnlyDictionary<string, int>? uses = null, int visits = 1)
        => new()
        {
            Speaker = Speaker(location),
            Seed = 9,
            Day = day,
            Hour = 11f,
            Visits = visits,
            Trust = trust,
            Reputation = reputation,
            Bag = ItemCatalog.All.ToDictionary(i => i.Id, _ => 40),
            Discovered = new HashSet<DiscoveryFlag> { DiscoveryFlag.Everything },
            Uses = uses ?? new Dictionary<string, int>(),
            Vars = new Dictionary<string, string> { ["district"] = "Midtown", ["street"] = "Main", ["player"] = "Ada", ["place"] = "Shop" },
        };

    private static IEnumerable<DialogueEffect> AllEffects(DialogueTree tree)
        => tree.Nodes.SelectMany(n => n.Enter.Concat(n.Choices.SelectMany(c => c.Effects)));

    [Test]
    public void CatalogHasTheRightShape()
    {
        SpecialCatalog.All.Count.ShouldBeInRange(14, 42);
        SpecialCatalog.All.Select(l => l.Id).ShouldBe(Enumerable.Range(0, SpecialCatalog.All.Count));
        SpecialCatalog.All.Select(l => l.Key).Distinct().Count().ShouldBe(SpecialCatalog.All.Count);
        SpecialCatalog.All.Select(l => l.Character.Name).Distinct().Count().ShouldBe(SpecialCatalog.All.Count);
        SpecialCatalog.All.Select(l => l.Service).Distinct().Count().ShouldBe(SpecialCatalog.All.Count);
        foreach (District district in Enum.GetValues<District>())
        {
            SpecialCatalog.In(district).ShouldNotBeEmpty(district.ToString());
        }

        SpecialCatalog.In(District.Suburbs).Count().ShouldBeGreaterThan(1);
        foreach (SpecialLocation location in SpecialCatalog.All)
        {
            location.Kinds.ShouldNotBeEmpty(location.Key);
            location.Kinds.ShouldNotContain(BuildingType.Manor);
            location.Character.Voice.Barks.ShouldNotBeEmpty(location.Key);
            SpecialCatalog.Get(location.Id).ShouldBe(location);
            SpecialCatalog.OfSpeaker(location.SpeakerId).ShouldBe(location);
            PlaceRules.LocationOf(location.SpeakerId).ShouldBe(location.Id);
        }

        PlaceRules.LocationOf(5).ShouldBe(-1);
        PlaceRules.LocationOf(-1).ShouldBe(-1);
    }

    [Test]
    public void EveryPlaceHasMoreToSayThanItsFirstThreeLines()
    {
        foreach (SpecialLocation location in SpecialCatalog.All)
        {
            PlaceChatter.Lines? more = PlaceChatter.Of(location.Key);
            more.ShouldNotBeNull(location.Key);
            IReadOnlyList<string> night = PlaceChatter.BarksOf(location, true, true);
            night.Count.ShouldBeGreaterThanOrEqualTo(11, location.Key);
            night.Distinct().Count().ShouldBe(night.Count, location.Key);
            // A bubble has to be read in a few seconds.
            night.Skip(location.Character.Voice.Barks.Length).ShouldAllBe(l => l.Length <= 48 && !l.Contains((char)0x2014), location.Key);
            PlaceChatter.BarksOf(location, false, false).ShouldNotContain(more.Night);
            PlaceHabits.Of(location.Key).ShouldNotBe(NpcIdlePose.None, location.Key);
            SocialArt.HasHomeGoods(location.Key).ShouldBeTrue(location.Key);
        }

        foreach (PlaceHand hand in PlaceHands.All)
        {
            IReadOnlyList<string> lines = PlaceChatter.BarksOf(hand);
            lines.Count.ShouldBeGreaterThanOrEqualTo(7, hand.Name);
            lines.ShouldAllBe(l => l.Length <= 48, hand.Name);
        }
    }

    [Test]
    public void DistrictAndTraderBarksFitTheirBubbles()
    {
        foreach (District district in Enum.GetValues<District>())
        {
            BarkPlan.Around(BarkSituation.Idle, district, false, false).Count.ShouldBeGreaterThanOrEqualTo(5, district.ToString());
            BarkPlan.Around(BarkSituation.Greeting, district, true, true).Count.ShouldBeGreaterThan(BarkPlan.Around(BarkSituation.Greeting, district, false, false).Count);
            foreach (BarkSituation situation in new[] { BarkSituation.Idle, BarkSituation.Loot, BarkSituation.Taunt, BarkSituation.Greeting })
            {
                BarkPlan.Around(situation, district, true, true).ShouldAllBe(l => l.Length <= 48 && !l.Contains((char)0x2014));
            }
        }
    }

    [Test]
    public void TradeDisplayCoversNoPieceWindowOrDoor()
    {
        int shown = 0;
        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            foreach (SpecialPlan plan in Planned(seed).Plans)
            {
                ZoneInfo room = city.Zones[plan.Zone];
                if (PlaceDisplay.Spot(room, plan, 30f, 32f) is not { } spot)
                {
                    continue;
                }

                shown++;
                if (spot.Y > ZoneInfo.FloorTop + 6f)
                {
                    Rect2 ground = new(spot.X - 15f, spot.Y - 8f, 30f, 10f);
                    room.Blockers.ShouldAllBe(b => !b.Intersects(ground));
                    spot.DistanceTo(plan.Position).ShouldBeGreaterThanOrEqualTo(56f);
                    continue;
                }

                room.Windows.Where(w => w.Side == GateSide.North).ShouldAllBe(w => Math.Abs(w.Position - spot.X) >= 15f + (w.Width / 2f));
                room.Gates.Where(g => g.Side == GateSide.North).ShouldAllBe(g => Math.Abs(g.Position - spot.X) >= 15f + g.HalfWidth);
                room.Props.Where(p => p.FootY <= ZoneInfo.FloorTop + 30f && PlaceDisplay.Covers(p.Def)).ShouldAllBe(p => Math.Abs(p.X - spot.X) >= 15f + (p.Def.Width / 2f));
            }
        }

        shown.ShouldBeGreaterThan(0);
    }

    [Test]
    public void ATradeDisplayDoesNotStandInFrontOfWhatHangsOnTheWall()
    {
        CityMap city = TestCities.Get(seeds[0]);
        int moved = 0;
        foreach (SpecialPlan plan in Planned(seeds[0]).Plans)
        {
            ZoneInfo room = city.Zones[plan.Zone];
            if (PlaceDisplay.Spot(room, plan, 30f, 32f) is not { } spot || spot.Y > ZoneInfo.FloorTop + 6f)
            {
                continue;
            }

            Rect2 hung = new(spot.X - 8f, ZoneInfo.FloorTop - 30f, 16f, 16f);
            Vector2? other = PlaceDisplay.Spot(room, plan, 30f, 32f, [hung]);
            moved++;
            if (other is { } at && at.Y <= ZoneInfo.FloorTop + 6f)
            {
                Math.Abs(at.X - hung.GetCenter().X).ShouldBeGreaterThanOrEqualTo(23f);
            }
        }

        moved.ShouldBeGreaterThan(0);
    }

    [Test]
    public void TextHasNoDashes()
    {
        string[] dashes = [((char)0x2014).ToString(), ((char)0x2013).ToString()];
        foreach (SpecialLocation location in SpecialCatalog.All)
        {
            DialogueTree tree = DialogueCatalog.All[location.TreeKey];
            IEnumerable<string> text = tree.Nodes.SelectMany(n => n.Lines.Select(l => l.Text).Concat(n.Choices.Select(c => c.Text))).Concat(new[] { location.Name, location.Summary, location.Character.Personality });
            foreach (string line in text)
            {
                dashes.ShouldAllBe(d => !line.Contains(d), line);
            }
        }
    }

    [Test]
    public void PlannerIsDeterministicAndSeedDependent()
    {
        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            (List<SpecialPlan> plans, HashSet<int> excluded) = Planned(seed);
            List<SpecialPlan> again = SpecialPlanner.Plan(city.Buildings, city.Zones, seed, city.DistrictOf, excluded);
            again.ShouldBe(plans);
        }

        Planned(4).Plans.Select(p => (p.Location.Id, p.Building)).ShouldNotBe(Planned(15).Plans.Select(p => (p.Location.Id, p.Building)));
        Planned(15).Plans.Select(p => (p.Location.Id, p.Building)).ShouldNotBe(Planned(12345).Plans.Select(p => (p.Location.Id, p.Building)));
    }

    [Test]
    public void EveryDistrictHasALocationAndTheCountFits()
    {
        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            List<SpecialPlan> plans = Planned(seed).Plans;
            plans.Count.ShouldBeInRange(14, 42);
            plans.Select(p => p.Location.Id).Distinct().Count().ShouldBe(plans.Count);
            foreach (District district in Enum.GetValues<District>())
            {
                plans.ShouldContain(p => city.DistrictOf(city.Buildings[p.Building].Street) == district, $"{seed} {district}");
            }
        }
    }

    [Test]
    public void LocationsKeepToTheirBuildings()
    {
        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            (List<SpecialPlan> plans, HashSet<int> excluded) = Planned(seed);
            plans.Select(p => p.Building).Distinct().Count().ShouldBe(plans.Count);
            foreach (SpecialPlan plan in plans)
            {
                BuildingInfo building = city.Buildings[plan.Building];
                building.IsManor.ShouldBeFalse();
                excluded.Contains(plan.Building).ShouldBeFalse();
                city.DistrictOf(building.Street).ShouldBe(plan.Location.District);
                building.FrontGate.ShouldBeGreaterThanOrEqualTo(0);
                building.Rooms.ShouldNotBeEmpty();
                plan.Zone.ShouldBe(building.Rooms[0]);
            }

            int onKind = plans.Count(p => p.Location.Kinds.Contains(city.Buildings[p.Building].Type));
            onKind.ShouldBeGreaterThanOrEqualTo((plans.Count * 3) / 4, $"seed {seed}");
        }
    }

    [Test]
    public void LocationsAreSpacedOnTheSameStreet()
    {
        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            List<BuildingInfo> taken = Planned(seed).Plans.Select(p => city.Buildings[p.Building]).ToList();
            int close = 0;
            foreach (IGrouping<int, BuildingInfo> street in taken.GroupBy(b => b.Street))
            {
                List<BuildingInfo> list = street.OrderBy(b => b.CenterX).ToList();
                for (int i = 1; i < list.Count; i++)
                {
                    close += list[i].CenterX - list[i - 1].CenterX < PlaceRules.MinGap ? 1 : 0;
                }
            }

            close.ShouldBe(0, $"seed {seed}");
        }
    }

    [Test]
    public void ThePersonStandsOnTheEntryFloorAndTheDoorIsReachable()
    {
        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            foreach (SpecialPlan plan in Planned(seed).Plans)
            {
                BuildingInfo building = city.Buildings[plan.Building];
                ZoneInfo room = city.Zones[plan.Zone];
                room.CanStandBody(plan.Position).ShouldBeTrue($"{seed} {plan.Location.Key}");
                plan.Position.X.ShouldBeInRange(0f, room.Width);
                city.Zones[building.Street].Gates.ShouldContain(g => g.Id == building.FrontGate, plan.Location.Key);
                room.Gates.ShouldNotBeEmpty(plan.Location.Key);
            }
        }
    }

    [Test]
    public void SpecialBuildingsAreTheOnesTheWorldKeepsEmpty()
    {
        foreach (int seed in seeds)
        {
            List<SpecialPlan> plans = Planned(seed).Plans;
            HashSet<int> empty = SpecialPlanner.Buildings(plans);
            empty.Count.ShouldBe(plans.Count);
            empty.ShouldBe(plans.Select(p => p.Building), ignoreOrder: true);
        }
    }

    [Test]
    public void EveryTreeValidatesAndHasItsVoice()
    {
        foreach (SpecialLocation location in SpecialCatalog.All)
        {
            DialogueTree tree = DialogueCatalog.All[location.TreeKey];
            tree.Validate().ShouldBeEmpty(location.Key);
            DialogueCatalog.For(Speaker(location)).ShouldBe(tree);
            DialogueSession session = new(tree, Context(location));
            session.Text.ShouldNotBeNullOrWhiteSpace();
            session.Options.ShouldNotBeEmpty();
            session.Options.ShouldContain(o => o.Enabled);
        }
    }

    [Test]
    public void EveryTreeCanBeWalkedToItsEnd()
    {
        foreach (SpecialLocation location in SpecialCatalog.All)
        {
            foreach (int trust in new[] { 0, 3 })
            {
                DialogueSession session = new(DialogueCatalog.All[location.TreeKey], Context(location, trust, visits: trust));
                int steps = 0;
                while (!session.Ended && steps++ < 40)
                {
                    int next = session.Options.ToList().FindIndex(o => o.Enabled);
                    next.ShouldBeGreaterThanOrEqualTo(0);
                    session.Choose(session.Options.Count - 1 >= 0 && session.Options[^1].Enabled && steps > 6 ? session.Options.Count - 1 : next);
                }

                session.Ended.ShouldBeTrue($"{location.Key} {trust}");
            }
        }
    }

    [Test]
    public void ServiceItemsExistAndDealsKeepTheirMargin()
    {
        foreach (string item in PlaceOffers.Items())
        {
            ItemCatalog.Exists(item).ShouldBeTrue(item);
        }

        foreach (SpecialService service in Enum.GetValues<SpecialService>())
        {
            foreach (PlaceOffer offer in PlaceOffers.Stock(service).Concat(PlaceOffers.Buys(service)))
            {
                PlaceRules.KeepsMargin(offer.Give, offer.GiveCount, offer.Pay, offer.Ask(false), false).ShouldBeTrue($"{service} {offer.Key}");
                PlaceRules.KeepsMargin(offer.Give, offer.GiveCount, offer.Pay, offer.Ask(true), true).ShouldBeTrue($"{service} {offer.Key} friend");
                offer.Ask(true).ShouldBeLessThanOrEqualTo(offer.Ask(false));
                offer.Ask(false).ShouldBeInRange(1, PlaceRules.MaxAsk);
                offer.Cap.ShouldBeInRange(1, 5);
                offer.Give.ShouldNotBe(offer.Pay);
            }

            (string item, int count, string hint) = PlaceOffers.Gift(service);
            (item.Length > 0 || hint.Length > 0).ShouldBeTrue(service.ToString());
            (item.Length > 0 ? ItemValues.Of(item) * count : 0).ShouldBeLessThanOrEqualTo(20);
        }
    }

    [Test]
    public void EveryDealInATreeKeepsItsMargin()
    {
        foreach (SpecialLocation location in SpecialCatalog.All)
        {
            foreach (DialogueNode node in DialogueCatalog.All[location.TreeKey].Nodes)
            {
                foreach (DialogueChoice choice in node.Choices)
                {
                    List<DialogueEffect> takes = choice.Effects.Where(e => e.Kind == DialogueEffectKind.Take).ToList();
                    List<DialogueEffect> gives = choice.Effects.Where(e => e.Kind == DialogueEffectKind.Give).ToList();
                    if (takes.Count == 1 && gives.Count == 1 && choice.Effects.Any(e => e.Kind == DialogueEffectKind.Use) && takes[0].Arg != gives[0].Arg)
                    {
                        float paid = ItemValues.Of(takes[0].Arg) * takes[0].Amount;
                        float got = ItemValues.Of(gives[0].Arg) * gives[0].Amount;
                        paid.ShouldBeGreaterThanOrEqualTo(got * (1f + PlaceRules.FriendMargin) - 0.01f, $"{location.Key}: {choice.Text}");
                    }
                }
            }
        }
    }

    [Test]
    public void NoServiceGivesAMilestoneItem()
    {
        HashSet<string> milestone = [.. EconomyPlan.Milestones.SelectMany(m => m.Purchases)];
        foreach (SpecialLocation location in SpecialCatalog.All)
        {
            foreach (DialogueEffect effect in AllEffects(DialogueCatalog.All[location.TreeKey]).Where(e => e.Kind is DialogueEffectKind.Give or DialogueEffectKind.Swap))
            {
                milestone.ShouldNotContain(effect.Arg);
                ItemCatalog.Exists(effect.Kind == DialogueEffectKind.Give ? effect.Arg : effect.Arg2).ShouldBeTrue(location.Key);
            }
        }
    }

    [Test]
    public void ADealIsLimitedPerDayAndNeedsItsTrust()
    {
        SpecialLocation doctor = SpecialCatalog.All.First(l => l.Service == SpecialService.Doctor);
        DialogueTree tree = DialogueCatalog.All[doctor.TreeKey];
        DialogueNode deals = tree.Find("svc.stock") ?? tree.Find("svc")!;
        List<string> low = Offered(tree, Context(doctor, trust: 0));
        List<string> friend = Offered(tree, Context(doctor, trust: PlaceRules.FriendTrust));
        friend.Count.ShouldBeGreaterThan(low.Count);

        PlaceOffer bandage = PlaceOffers.Stock(SpecialService.Doctor).First(o => o.Key == "bandage");
        Dictionary<string, int> spent = new() { [bandage.Key] = bandage.Cap };
        Offered(tree, Context(doctor, uses: spent)).Count.ShouldBeLessThan(low.Count);
        deals.ShouldNotBeNull();
    }

    // Texts of the enabled choices of every node of a tree under a context.
    private static List<string> Offered(DialogueTree tree, DialogueContext context)
        => tree.Nodes.SelectMany(n => n.Choices).Where(c => c.Effects.Any(e => e.Kind == DialogueEffectKind.Use) && (c.When?.Invoke(context) ?? true) && (c.Needs?.Invoke(context) ?? true)).Select(c => c.Text).ToList();

    [Test]
    public void ADealRunsThroughTheHostWithItsCostAndCount()
    {
        SpecialLocation cook = SpecialCatalog.All.First(l => l.Service == SpecialService.Cook);
        DialogueTree tree = DialogueCatalog.All[cook.TreeKey];
        DialogueChoice meal = tree.Nodes.SelectMany(n => n.Choices).First(c => c.Effects.Any(e => e.Kind == DialogueEffectKind.Give && e.Arg == "meal"));
        PlaceOffer offer = PlaceOffers.Stock(SpecialService.Cook).First(o => o.Key == "meal");
        RecordingHost host = new();
        foreach (DialogueEffect effect in meal.Effects)
        {
            DialogueEffects.Apply(effect, cook.SpeakerId, host);
        }

        host.Calls.ShouldContain($"use {cook.SpeakerId} meal");
        host.Calls.ShouldContain($"take beans {offer.Ask(false)}");
        host.Calls.ShouldContain($"give {cook.SpeakerId} meal 1");
    }

    [Test]
    public void ServiceEffectsReachTheHost()
    {
        RecordingHost host = new();
        DialogueEffect[] effects = [Fx.Use("a"), Fx.Cure(), Fx.Repair(), Fx.Mend(50), Fx.Mod("scope"), Fx.Rest(), Fx.Buff(PlaceBuffKind.Hearty), Fx.Wager("scrap", 2), Fx.Care()];
        foreach (DialogueEffect effect in effects)
        {
            DialogueEffects.Apply(effect, -100, host);
        }

        host.Calls.ShouldBe(["use -100 a", "cure", "repair 100", "mend 50", "mod scope", "rest", "buff Hearty", "wager -100 scrap 2", "care"]);
        effects.Count(e => e.IsHostState).ShouldBe(3);
        foreach (DialogueEffect effect in effects)
        {
            DialogueEffect.Decode(effect.Kind.ToString(), effect.Encode()).ShouldBe(effect);
        }
    }

    [Test]
    public void ClosedServicesAreSaidAndNotOffered()
    {
        SpecialLocation marshal = SpecialCatalog.All.First(l => l.Service == SpecialService.Marshal);
        DialogueTree tree = DialogueCatalog.All[marshal.TreeKey];
        DialogueSession open = new(tree, Context(marshal, reputation: marshal.Rule.Reputation));
        DialogueSession shut = new(tree, Context(marshal, reputation: 0));
        open.Options.Count(o => o.Enabled).ShouldBeGreaterThanOrEqualTo(shut.Options.Count(o => o.Enabled));
        SpecialLocation oracle = SpecialCatalog.All.First(l => l.Service == SpecialService.Oracle);
        PlaceRules.LocationOf(oracle.SpeakerId).ShouldBe(oracle.Id);
        Req.Open(oracle.Rule)(Context(oracle, day: 1)).ShouldBe(oracle.Rule.FromDay <= 1);
        Req.Open(oracle.Rule)(Context(oracle, day: 9)).ShouldBeTrue();
    }

    [Test]
    public void TheDiceAreFixedByTheWorld()
    {
        List<bool> first = Enumerable.Range(0, 40).Select(i => PlaceRules.WagerWon(5, -103, 4, i)).ToList();
        first.ShouldBe(Enumerable.Range(0, 40).Select(i => PlaceRules.WagerWon(5, -103, 4, i)).ToList());
        first.Count(w => w).ShouldBeInRange(8, 28);
        PlaceRules.WagerWon(5, -103, 4, 0).ShouldBe(PlaceRules.WagerWon(5, -103, 4, 0));
    }

    [Test]
    public void PricesFollowItemValues()
    {
        PlaceRules.Ask("bandage", 2, "cloth", false).ShouldBeGreaterThanOrEqualTo(PlaceRules.Ask("bandage", 2, "cloth", true));
        PlaceRules.Ask("soda", 1, "scrap", false).ShouldBeGreaterThanOrEqualTo(1);
        PlaceRules.Ask("medkit", 40, "scrap", false).ShouldBe(PlaceRules.MaxAsk);
        PlaceRules.Repaired(3, 10, 50).ShouldBe(8);
        PlaceRules.Repaired(9, 10, 100).ShouldBe(10);
        PlaceRules.Wear(5, 10).ShouldBe(0.5f);
        PlaceRules.Wear(5, 0).ShouldBe(0f);
        PlaceRules.HealthFactor(PlaceBuffKind.Steady).ShouldBeGreaterThan(1f);
        PlaceRules.HealthFactor(PlaceBuffKind.Hearty).ShouldBe(1f);
        PlaceRules.StaminaFactor(PlaceBuffKind.Hearty).ShouldBeGreaterThan(1f);
    }

    [Test]
    public void ABuffRunsOutAndClears()
    {
        PlaceBuffs buffs = new();
        buffs.Active.ShouldBeFalse();
        buffs.Start(PlaceBuffKind.Steady, PlaceRules.BuffSeconds);
        buffs.Active.ShouldBeTrue();
        buffs.Health.ShouldBeGreaterThan(1f);
        buffs.Stamina.ShouldBe(1f);
        buffs.Tick(PlaceRules.BuffSeconds - 1f);
        buffs.Active.ShouldBeTrue();
        buffs.Tick(2f);
        buffs.Active.ShouldBeFalse();
        buffs.Health.ShouldBe(1f);
        buffs.Start(PlaceBuffKind.Hearty, PlaceRules.BuffSeconds);
        buffs.Clear();
        buffs.Active.ShouldBeFalse();
    }

    [Test]
    public void UsesAreCountedPerDayAndSaved()
    {
        DialogueState state = new();
        string key = PlaceRules.UseKey(-100, "mod");
        state.Used(key, 3).ShouldBe(0);
        state.Use(key, 3);
        state.Use(key, 3);
        state.Used(key, 3).ShouldBe(2);
        state.Used(key, 4).ShouldBe(0);
        state.UsesOn(-100, 3)["mod"].ShouldBe(2);
        state.UsesOn(-100, 4).ShouldBeEmpty();

        DialogueState loaded = new();
        loaded.Load(state.ToData());
        loaded.Used(key, 3).ShouldBe(2);
        loaded.ToData().Uses.ShouldBe(state.ToData().Uses);

        DialogueState old = new();
        old.Load(new DialogueData());
        old.Used(key, 3).ShouldBe(0);
    }

    [Test]
    public void KnownPlacesAreKeptAsHeardRumors()
    {
        SpecialLocation location = SpecialCatalog.All[3];
        RumorBook book = new();
        book.Add(location.RumorKey, 12, RumorCatalog.Told).ShouldBeTrue();
        book.Add(location.RumorKey, 12, RumorCatalog.Told).ShouldBeFalse();
        RumorCatalog.IsPlace(location.RumorKey).ShouldBeTrue();
        RumorCatalog.IsPlace("loot").ShouldBeFalse();
        RumorCatalog.Entry(book.Heard[0], "Midtown").ShouldContain(location.Name);
        book.Relabel(location.RumorKey, RumorCatalog.Met).ShouldBeTrue();
        RumorCatalog.Entry(book.Heard[0], "Midtown").ShouldContain($"Met {location.Character.Name} at {location.Name}");
        RumorCatalog.Rank(RumorCatalog.Met).ShouldBeGreaterThan(RumorCatalog.Rank(RumorCatalog.Seen));
        RumorCatalog.Rank(RumorCatalog.Seen).ShouldBeGreaterThan(RumorCatalog.Rank(RumorCatalog.Told));
    }

    [Test]
    public void DiscoveryUnlocksTheMapThroughAPlace()
    {
        Discovery found = new();
        DiscoveryRules.TabUnlocked(MenuTab.Locations, found).ShouldBeFalse();
        found.Raise(DiscoveryFlag.SpecialPlace);
        DiscoveryRules.TabUnlocked(MenuTab.Locations, found).ShouldBeTrue();
    }

    private sealed class RecordingHost : IDialogueHost
    {
        public List<string> Calls { get; } = [];

        public void Take(string item, int count) => Calls.Add($"take {item} {count}");

        public void Give(int speaker, string item, int count) => Calls.Add($"give {speaker} {item} {count}");

        public void Xp(SkillKind kind, int amount) => Calls.Add($"xp {kind} {amount}");

        public void Heal(float amount) => Calls.Add($"heal {amount}");

        public void Trust(int speaker, int amount) => Calls.Add($"trust {speaker} {amount}");

        public void Reputation(int amount) => Calls.Add($"rep {amount}");

        public void SetFlag(string flag) => Calls.Add($"flag {flag}");

        public void Recruit(int speaker) => Calls.Add($"recruit {speaker}");

        public void OpenTrade() => Calls.Add("trade");

        public void OpenPanel(PanelKind kind, IReadOnlyList<string> nodes) => Calls.Add($"panel {kind} {string.Join(',', nodes)}");

        public void OpenBoard() => Calls.Add("board");

        public void AskRequest(int speaker) => Calls.Add($"ask {speaker}");

        public void Reveal(string rumor) => Calls.Add($"reveal {rumor}");

        public void ShowHint(string id) => Calls.Add($"hint {id}");

        public void SetRole(int speaker, SurvivorRole role) => Calls.Add($"role {speaker} {role}");

        public void SetHold(bool hold) => Calls.Add($"hold {hold}");

        public void Use(int speaker, string key) => Calls.Add($"use {speaker} {key}");

        public void Cure() => Calls.Add("cure");

        public void Repair(int percent) => Calls.Add($"repair {percent}");

        public void Mend(int percent) => Calls.Add($"mend {percent}");

        public void FitMod(string mod) => Calls.Add($"mod {mod}");

        public void Rest() => Calls.Add("rest");

        public void Buff(PlaceBuffKind kind) => Calls.Add($"buff {kind}");

        public void Wager(int speaker, string item, int count) => Calls.Add($"wager {speaker} {item} {count}");

        public void CareForDog() => Calls.Add("care");
    }

    [Test]
    public void TheFifthWaveAddsFourPlacesWithTheirOwnServicesGreetingsAndVests()
    {
        (string Key, int Id, District District, SpecialService Service)[] wave =
        [
            ("surplus", 22, District.Military, SpecialService.Quartermaster),
            ("chandlery", 23, District.Waterfront, SpecialService.Chandler),
            ("locksmith", 24, District.Midtown, SpecialService.Locksmith),
            ("lamps", 25, District.OldTown, SpecialService.Lamplighter),
        ];
        foreach ((string key, int id, District district, SpecialService service) in wave)
        {
            SpecialLocation location = SpecialCatalog.Find(key)!;
            location.Id.ShouldBe(id);
            location.District.ShouldBe(district);
            location.Service.ShouldBe(service);
            location.Character.Look.Vest.ShouldBeGreaterThan(0, key);
            PlaceGreetings.Of(key).ShouldNotBeNull(key);
            PlaceOffers.Stock(service).Count.ShouldBeGreaterThan(0, key);
            PlaceOffers.Gift(service).Item.ShouldNotBeEmpty(key);
            DialogueCatalog.All[location.TreeKey].Nodes.ShouldContain(n => n.Id == "svc.stock", key);
        }

        Enum.GetValues<SpecialService>().Take(22).Last().ShouldBe(SpecialService.Trapper, "earlier services keep their numbers");
        SpecialCatalog.All.Count.ShouldBe(42);
    }
}
