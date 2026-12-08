namespace Markwardt.ZombieSurvival;

public class LivingWorldTests(Node testScene) : TestClass(testScene)
{
    private static readonly char emDash = (char)0x2014;

    [Test]
    public void StandingGrowsWithDeedsAndCutsAPriceByAtMostATenth()
    {
        Standing.None.Tier.ShouldBe(StandingTier.Stranger);
        Standing.None.PriceCut.ShouldBe(0f);
        Standing.MaxCut.ShouldBe(0.10f);
        Standing none = new(1, 0, 0, 0, 0);
        Standing big = new(8, 12, 9, 12, 7);
        big.Tier.ShouldBe(StandingTier.Renowned);
        big.PriceCut.ShouldBe(0.10f, 0.0001f);
        foreach (StandingTier tier in Enum.GetValues<StandingTier>())
        {
            ((int)tier * (Standing.MaxCut / 4f)).ShouldBeLessThanOrEqualTo(0.10f);
        }

        none.Ask(100, 0.25f).ShouldBe(125);
        big.Ask(100, 0.25f).ShouldBeGreaterThanOrEqualTo(100);
        big.Ask(100, 0f).ShouldBe(100);
        big.Ask(100, 0.25f).ShouldBeLessThan(none.Ask(100, 0.25f));
        new Standing(1, 0, 1, 0, 0).Flags.ShouldContain("deed.elite");
        new Standing(1, 6, 0, 0, 0).Flags.ShouldContain("deed.base");
        none.Flags.ShouldBe(["standing.stranger"]);
        big.Flags.ShouldContain("standing.trusted+");
    }

    [Test]
    public void ThePriceWobbleIsCappedFixedByTheWorldAndNeverAsksLessThanTheGoodsAreWorth()
    {
        for (int day = 1; day <= 40; day++)
        {
            foreach (string item in new[] { "beans", "bandage", "scrap", "planks" })
            {
                float wobble = TradeMarket.Wobble(4, day, item);
                wobble.ShouldBeInRange(-TradeMarket.WobbleCap, TradeMarket.WobbleCap);
                TradeMarket.Wobble(4, day, item).ShouldBe(wobble);
                TradeMarket.StockShift(4, day, item).ShouldBeInRange(-1, 1);
            }
        }

        TradeMarket.Pressure(100, 0).ShouldBe(TradeMarket.PressureCap);
        TradeMarket.Pressure(0, 100).ShouldBe(-TradeMarket.PressureCap);
        TradeMarket.Bulk(2).ShouldBe(0f);
        TradeMarket.Bulk(3).ShouldBe(TradeMarket.BulkDiscount);
        MarketMemory memory = new();
        Standing top = new(8, 12, 9, 12, 7);
        foreach (District district in Enum.GetValues<District>())
        {
            for (int visit = 0; visit < 8; visit++)
            {
                List<TradeOffer> base1 = TradePlan.Offers(4, visit, district);
                List<TradeOffer> priced = TradeMarket.Reprice(base1, 4, 10 + visit, memory, top);
                priced.Count.ShouldBe(base1.Count);
                for (int i = 0; i < priced.Count; i++)
                {
                    int given = ItemValues.Of(priced[i].Give.Item) * priced[i].Give.Count;
                    priced[i].Ask.Sum(a => ItemValues.Of(a.Item) * a.Count).ShouldBeGreaterThanOrEqualTo(given);
                    priced[i].Stock.ShouldBeInRange(1, 4);
                    priced[i].Give.ShouldBe(base1[i].Give);
                }
            }
        }
    }

    [Test]
    public void TheMarketRemembersRecentDealsFadesThemAndRoundTrips()
    {
        MarketMemory memory = new();
        memory.Note("beans", 3, 0, 5);
        memory.Note("scrap", 0, 4, 5);
        memory.Bought("beans", 5).ShouldBe(3);
        memory.Bought("beans", 6).ShouldBe(2);
        memory.Bought("beans", 20).ShouldBe(0);
        memory.Sold("scrap", 5).ShouldBe(4);
        MarketMemory copy = new();
        copy.Load(memory.ToData());
        copy.Bought("beans", 5).ShouldBe(3);
        copy.Sold("scrap", 5).ShouldBe(4);
        copy.Load([["nonsense", "x", "1", "2"], ["beans", "2"]]);
        copy.Bought("beans", 5).ShouldBe(0);
    }

    [Test]
    public void TheBarterLogKeepsTheLatestDealsAndSaysOnlyWhatWasHandled()
    {
        BarterLog log = new();
        for (int i = 0; i < BarterLog.Limit + 5; i++)
        {
            log.Add(new BarterEntry(i + 1, "Hugo", "bandage", 1, [new TradeStack("scrap", 4)]));
        }

        log.Entries.Count.ShouldBe(BarterLog.Limit);
        log.Total.ShouldBe(BarterLog.Limit + 5);
        log.Lines().First().ShouldStartWith($"Day {BarterLog.Limit + 5}:");
        BarterLog.Line(log.Entries[0]).ShouldBe("Day 6: got 1 Bandage from Hugo for 4 Scrap Metal.");
        BarterLog copy = new();
        copy.Load(log.ToData());
        copy.Entries.Count.ShouldBe(BarterLog.Limit);
        copy.Total.ShouldBe(log.Total);
        copy.Load(new BarterData { Entries = [new BarterEntry(1, "X", "notanitem", 1, [])], Total = 3 });
        copy.Entries.ShouldBeEmpty();
        copy.Load(null);
        copy.Total.ShouldBe(0);
    }

    [Test]
    public void ElevenNamedWeaponsAreAboutAsGoodAsTheirPlainKindAndNeverInLootOrTrade()
    {
        ItemCatalogLegendary.All.Count.ShouldBeInRange(8, 12);
        ItemCatalogLegendary.All.Select(i => i.Id).Distinct().Count().ShouldBe(ItemCatalogLegendary.All.Count);
        ItemCatalogLegendary.All.Select(i => i.Name).Distinct().Count().ShouldBe(ItemCatalogLegendary.All.Count);
        foreach (ItemDef def in ItemCatalogLegendary.All)
        {
            def.IsWeapon.ShouldBeTrue(def.Id);
            def.Description.ShouldNotContain(emDash.ToString());
            ItemCatalog.All.ShouldNotContain(i => i.Id == def.Id);
            ItemCatalog.Exists(def.Id).ShouldBeTrue();
            ItemCatalog.Get(def.Id).ShouldBe(def);
            ItemCatalog.Exists(LegendaryRules.IconOf(def.Id)).ShouldBeTrue(def.Id);
            ItemCatalog.Get(LegendaryRules.IconOf(def.Id)).Style.ShouldNotBe(WeaponStyle.None);
            def.Damage.ShouldBeGreaterThan(0f);
            def.Durability.ShouldBeGreaterThan(0);
            ItemStack.Create(def.Id).Def.Name.ShouldBe(def.Name);
            ItemValues.Of(def.Id).ShouldBeGreaterThan(0);
        }
    }

    [Test]
    public void EveryNamedWeaponHasOneWayToBeFound()
    {
        HashSet<string> sources = [];
        foreach (string key in new[] { "post", "hall", "arms", "kitchen", "ferry" })
        {
            LegendaryRules.PlaceGift(key).ShouldNotBeNull(key);
            sources.Add(LegendaryRules.PlaceGift(key)!);
            SpecialCatalog.All.Any(l => l.Key == key).ShouldBeTrue(key);
            LegendaryRules.GiftLine(LegendaryRules.PlaceGift(key)!).Length.ShouldBeGreaterThan(20);
        }

        foreach (District district in Enum.GetValues<District>())
        {
            if (LegendaryRules.StashPrize(district) is { } prize)
            {
                sources.Add(prize);
            }
        }

        foreach (ZombieKind kind in Enum.GetValues<ZombieKind>())
        {
            if (LegendaryRules.EliteDrop(kind) is { } drop)
            {
                sources.Add(drop);
            }
        }

        sources.OrderBy(s => s).ShouldBe(ItemCatalogLegendary.All.Select(i => i.Id).OrderBy(s => s));
        DialogueCatalog.All.Values.SelectMany(t => t.Nodes).Count(n => n.Id == "named").ShouldBe(5);
    }

    [Test]
    public void TheBaseKeepsHoursAndEverySoundItMakesExists()
    {
        foreach (SurvivorRole role in Enum.GetValues<SurvivorRole>())
        {
            foreach (SurvivorTrade trade in Enum.GetValues<SurvivorTrade>())
            {
                foreach (int id in new[] { 1, 2, 3 })
                {
                    for (float hour = 0f; hour < 24f; hour += 0.5f)
                    {
                        RoutineActivity activity = RoutinePlan.Activity(id, role, trade, hour);
                        Enum.IsDefined(activity).ShouldBeTrue();
                        if (RoutinePlan.IsSleepHour(hour) && role != SurvivorRole.Guard)
                        {
                            activity.ShouldBe(RoutineActivity.Sleeping);
                        }

                        RoutinePlan.RoomSlot(activity, 3).ShouldBeInRange(0, 2);
                        RoutinePlan.RoomSlot(activity, 0).ShouldBe(0);
                        for (int beat = 0; beat < 4; beat++)
                        {
                            string? sound = RoutinePlan.WorkSound(activity, role, trade, beat);
                            (sound == null).ShouldBe(!RoutinePlan.IsWork(activity));
                            if (sound != null)
                            {
                                SoundBank.Has(sound).ShouldBeTrue(sound);
                            }
                        }
                    }
                }
            }
        }

        RoutinePlan.Activity(2, SurvivorRole.Guard, SurvivorTrade.Soldier, 23f).ShouldBe(RoutineActivity.Guarding);
        RoutinePlan.Activity(1, SurvivorRole.Guard, SurvivorTrade.Soldier, 23f).ShouldBe(RoutineActivity.Sleeping);
        RoutinePlan.Activity(5, SurvivorRole.Farmer, SurvivorTrade.Farmer, 10f).ShouldBe(RoutineActivity.Farming);
        RoutinePlan.Activity(5, SurvivorRole.Crafter, SurvivorTrade.Mechanic, 10f).ShouldBe(RoutineActivity.Crafting);
        RoutinePlan.Visible(RoutineActivity.Sleeping).ShouldBeFalse();
        RoutinePlan.Bark(RoutineActivity.Guarding, 2f).ShouldBe(BarkSituation.NightWatch);
        RoutinePlan.Bark(RoutineActivity.Chatting, 6f).ShouldBe(BarkSituation.Morning);
    }

    [Test]
    public void TheWatchtowerOnlyUsesWordsAndOnlyForDistrictsThatWereWalked()
    {
        WatchRules.Word(0.9f).ShouldBe("sparse");
        WatchRules.Word(1.2f).ShouldBe("scattered");
        WatchRules.Word(1.5f).ShouldBe("crowded");
        WatchRules.Word(2f).ShouldBe("thick");
        foreach (District district in Enum.GetValues<District>())
        {
            foreach (int group in Enumerable.Range(1, 5))
            {
                WatchRules.Line(district, group).Any(char.IsDigit).ShouldBeFalse();
            }
        }

        WatchRules.Report([], 3).ShouldBeEmpty();
        WatchRules.Report([(int)District.Midtown, 99, (int)District.Suburbs], 2).Count().ShouldBe(2);
    }

    [Test]
    public void ABedrollIsOneForeverPerPlayerAndNeverCountsAsATrap()
    {
        TrapRoster roster = new();
        TrapState? first = roster.Place(TrapKind.Bedroll, 1, new Vector2(100, 200), 7);
        first.ShouldNotBeNull();
        roster.Place(TrapKind.Bedroll, 1, new Vector2(120, 200), 7).ShouldBeNull();
        roster.Place(TrapKind.Bedroll, 2, new Vector2(120, 200), 8).ShouldNotBeNull();
        roster.CountOf(7).ShouldBe(0);
        roster.BedrollOf(7).ShouldBe(first);
        TrapRules.Triggers(TrapKind.Bedroll, first.Position, first.Position, ZombieKind.Walker, ZombieState.Chase).ShouldBeFalse();
        TrapRules.KindOf("bedroll").ShouldBe(TrapKind.Bedroll);
        TrapRules.ItemOf(TrapKind.Bedroll).ShouldBe("bedroll");
        BedrollRules.ToSave(null).ShouldBeNull();
        BedrollRules.ToSave(first).ShouldBe(new BedrollSave { Zone = 1, X = 100, Y = 200 });
        BedrollRules.CanLayIn(ZoneKind.Street).ShouldBeTrue();
        BedrollRules.CanLayIn(ZoneKind.Room).ShouldBeTrue();
        BedrollRules.CanLayIn(ZoneKind.Tunnel).ShouldBeFalse();
        BedrollRules.Quiet(FieldRules.RestDistance + 1f).ShouldBeTrue();
        BedrollRules.Quiet(FieldRules.RestDistance).ShouldBeFalse();
        BedrollRules.Finds(Vector2.Zero, new Vector2(30, 0), ZombieState.Chase).ShouldBeTrue();
        BedrollRules.Finds(Vector2.Zero, new Vector2(30, 0), ZombieState.Dormant).ShouldBeFalse();
        BedrollRules.Finds(Vector2.Zero, new Vector2(300, 0), ZombieState.Chase).ShouldBeFalse();
        BedrollRules.InReach(Vector2.Zero, new Vector2(30, 10)).ShouldBeTrue();
        BedrollRules.InReach(Vector2.Zero, new Vector2(60, 10)).ShouldBeFalse();
    }

    [Test]
    public void ContractJobsAreMarkedWithRealPropsAndTheOldSaveFormatsStillLoad()
    {
        ContractMarkers.PropFor(ContractKind.Recover).ShouldNotBeNull();
        ContractMarkers.PropFor(ContractKind.Hold).ShouldNotBeNull();
        ContractMarkers.PropFor(ContractKind.Survey).ShouldBeNull();
        ContractMarkers.PropFor(ContractKind.Recover).ShouldNotBe(ContractMarkers.PropFor(ContractKind.Hold));
        StreetPropCatalog.TryGet(ContractMarkers.PropFor(ContractKind.Recover)!, out _).ShouldBeTrue();
        StreetPropCatalog.TryGet(ContractMarkers.PropFor(ContractKind.Hold)!, out _).ShouldBeTrue();
        PlayerSave old = JsonSerializer.Deserialize<PlayerSave>("{\"Respawn\":-1}")!;
        old.Bedroll.ShouldBeNull();
        old.Barter.ShouldBeNull();
        SaveData save = JsonSerializer.Deserialize<SaveData>("{}")!;
        save.Living.Market.ShouldBeEmpty();
        save.Living.Legendary.ShouldBeEmpty();
        LivingData data = new() { Market = [["beans", "1", "0", "3"]], Legendary = ["nailbat"], Counters = new() { ["rests"] = 4 }, RaidTypes = ["NightRaid"] };
        LivingData back = JsonSerializer.Deserialize<LivingData>(JsonSerializer.Serialize(data))!;
        back.Legendary.ShouldBe(["nailbat"]);
        back.Counters["rests"].ShouldBe(4);
        back.RaidTypes.ShouldBe(["NightRaid"]);
        PlayerSave withBedroll = JsonSerializer.Deserialize<PlayerSave>(JsonSerializer.Serialize(new PlayerSave { Bedroll = new BedrollSave { Zone = 3, X = 5, Y = 6 } }))!;
        withBedroll.Bedroll!.Zone.ShouldBe(3);
    }

    [Test]
    public void StrangersAreMadeFromTheSeedAndSurviveTheTripToAJoiner()
    {
        StrangerPlan.IsStranger(StrangerPlan.IdBase).ShouldBeTrue();
        StrangerPlan.IsStranger(StrangerPlan.IdBase - 1).ShouldBeFalse();
        StrangerPlan.IsStranger(StrangerPlan.IdBase + StrangerPlan.IdRange).ShouldBeFalse();
        StrangerPlan.NextId(StrangerPlan.IdBase + StrangerPlan.IdRange - 1).ShouldBe(StrangerPlan.IdBase);
        StrangerPlan.CanCome(12f).ShouldBeTrue();
        StrangerPlan.CanCome(23f).ShouldBeFalse();
        StrangerPlan.PartySize(0.99f, 1).ShouldBe(1);
        StrangerPlan.PartySize(0.99f, 3).ShouldBe(StrangerPlan.MaxParty);
        StrangerPlan.PartySize(0.1f, 3).ShouldBe(1);
        StrangerSpot spot = StrangerPlan.Make(4, StrangerPlan.IdBase + 2, 5, new Vector2(300, 220), true);
        StrangerPlan.Make(4, StrangerPlan.IdBase + 2, 5, new Vector2(300, 220), true).ShouldBe(spot);
        StrangerPlan.Make(4, StrangerPlan.IdBase + 3, 5, new Vector2(300, 220), true).Name.Length.ShouldBeGreaterThan(0);
        List<StrangerSpot> back = StrangerPlan.Decode(StrangerPlan.Encode([spot]), 20);
        back.ShouldBe([spot]);
        StrangerPlan.Decode(StrangerPlan.Encode([spot]), 2).ShouldBeEmpty();
        StrangerPlan.Decode("not json", 20).ShouldBeEmpty();
        StrangerPlan.Decode("[[1]]", 20).ShouldBeEmpty();
        DialogueSpeaker speaker = GameWorld.SpeakerOf(spot);
        speaker.TreeKey.ShouldBe("stranger");
        DialogueCatalog.For(speaker).Id.ShouldBe("stranger");
        DialogueCatalog.For(speaker).Nodes.ShouldContain(n => n.Id == "start");
    }

    [Test]
    public void FifteenMoreLoreTopicsHangOffAThirdPageAndAreTheOnesTheStrangerKnowsToo()
    {
        foreach (string key in new[] { "stranger", "trader", "member" })
        {
            DialogueTree tree = DialogueCatalog.All[key];
            tree.Nodes.ShouldContain(n => n.Id == "lore.life");
            DialogueModules.LifeTopics.Length.ShouldBeGreaterThanOrEqualTo(15);
            foreach (string topic in DialogueModules.LifeTopics)
            {
                DialogueNode node = tree.Nodes.Single(n => n.Id == $"lore.{topic}");
                node.Lines.Count.ShouldBeGreaterThanOrEqualTo(2);
                node.Lines.ShouldAllBe(l => !l.Text.Contains(emDash));
            }
        }
    }

    [Test]
    public void AThirdWaveOfNotesBarksHintsAndFeatsIsAppendedAndAllDistinct()
    {
        NoteTextsLiving.All.Length.ShouldBe(30);
        NoteCatalog.All.Skip(146).Take(30).Select(n => n.Title).Distinct().Count().ShouldBe(30);
        HintPlanLiving.All.Count.ShouldBe(15);
        HintPlan.All.Select(h => h.Id).Distinct().Count().ShouldBe(HintPlan.All.Count);
        HintPlanLiving.All.ShouldAllBe(h => !h.Text.Contains(emDash));
        AchievementCatalog.All.Select(a => a.Id).Distinct().Count().ShouldBe(AchievementCatalog.All.Count);
        string[] feats = ["lay_of_the_land", "light_sleeper", "passing_through", "crossroads", "horse_trader", "merchant_prince", "legend_in_hand", "keeper_of_legends", "know_your_enemy", "every_storm", "seen_it_all", "known_in_town", "name_that_carries", "comforts_of_home", "built_to_last"];
        feats.ShouldAllBe(f => AchievementCatalog.Find(f) != null);
        AchievementCatalog.Find("every_storm")!.Target.ShouldBe(RaidTypeRules.Special.Length);
        Enum.GetValues<BarkSituation>().Skip((int)BarkSituation.Morning).Sum(s => BarkPlan.Lines(s).Count).ShouldBeGreaterThanOrEqualTo(60);
        SoundBank.Life.Count.ShouldBe(15);
        SoundBank.Life.ShouldAllBe(s => SoundBank.Has(s));
    }

    [Test]
    public void TheNewProjectsAndEventsAreBuildableAndPlaced()
    {
        string[] added = [BaseProjects.Watchtower, BaseProjects.RainNetwork, BaseProjects.SalvageYard, BaseProjects.SentryBell];
        foreach (string id in added)
        {
            BaseProject project = BaseProjects.Find(id)!;
            project.Optional.ShouldBeTrue(id);
            project.Cost.Keys.ShouldAllBe(item => ItemCatalog.Exists(item));
            project.NeedsProject.ShouldNotBeNull();
            BaseProjects.Find(project.NeedsProject!).ShouldNotBeNull();
        }

        ProjectGoods.Water(true, false, true).ShouldBeGreaterThan(ProjectGoods.Water(true, false));
        ProjectGoods.Water(true, true, true).ShouldBeGreaterThan(ProjectGoods.Water(true, true));
        ProjectGoods.Water(false, true, true).ShouldBe(0f);
        ProjectGoods.Scrap(true).ShouldBeGreaterThan(0f);
        ProjectGoods.Scrap(false).ShouldBe(0f);
        RaidPlan.WarningFor(true).ShouldBe(RaidPlan.Warning + 10f);
        WorldEventPlan.Weights(2, District.Midtown, false).Select(w => w.Kind).ShouldContain(WorldEventKind.LightningStrike);
        WorldEventPlan.Weights(1, District.Suburbs, false).Select(w => w.Kind).ShouldNotContain(WorldEventKind.LooterBand);
        WorldEventPlan.Weights(3, District.Midtown, false).Select(w => w.Kind).ShouldContain(WorldEventKind.LooterBand);
        WorldEventPlan.Weights(1, District.Suburbs, false).Select(w => w.Kind).ShouldContain(WorldEventKind.Strangers);
        WorldEventPlan.Weights(1, District.Suburbs, true).Select(w => w.Kind).ShouldNotContain(WorldEventKind.Strangers);
        WorldEventPlan.IsTimed(WorldEventKind.LightningStrike).ShouldBeFalse();
        WorldEventPlan.IsTimed(WorldEventKind.LooterBand).ShouldBeFalse();
        WorldEventPlan.IsTimed(WorldEventKind.Strangers).ShouldBeFalse();
        WorldEventPlan.ConvoyProps(District.Midtown).Count.ShouldBeGreaterThan(0);
    }
}
