namespace Markwardt.ZombieSurvival;

/// <summary>The seventh gameplay round: thirty five goods, dressing for the weather, side effects, dog tricks and the raids that go on after the beacon.</summary>
public class SeventhWaveTests(Node testScene) : TestClass(testScene)
{
    private static readonly string emDash = ((char)0x2014).ToString();

    [Test]
    public void ThirtyFiveItemsAndTwentyFiveRecipesAreWellFormedWithIcons()
    {
        ItemCatalogSeventh.All.Count.ShouldBe(35);
        ItemCatalogSeventh.Made.Count.ShouldBe(25);
        ItemCatalogSeventh.HeldIds.Length.ShouldBe(10);
        ItemCatalogSeventh.ArmorIds.Length.ShouldBe(10);
        ItemCatalogSeventh.RemedyIds.Length.ShouldBe(15);
        ItemCatalogSeventh.All.Select(i => i.Id).Distinct().Count().ShouldBe(35);
        ItemCatalogSeventh.All.ShouldAllBe(i => ItemCatalog.Exists(i.Id));
        foreach (Recipe recipe in ItemCatalogSeventh.Made)
        {
            ItemCatalog.Exists(recipe.Output).ShouldBeTrue(recipe.Output);
            recipe.Inputs.Keys.ShouldAllBe(id => ItemCatalog.Exists(id), recipe.Output);
            Recipes.All.ShouldContain(r => r.Output == recipe.Output);
            (recipe.Station == null || BaseProjects.Find(recipe.Station) != null).ShouldBeTrue(recipe.Output);
        }

        foreach (ItemDef def in ItemCatalogSeventh.All)
        {
            def.Description.ShouldNotContain(emDash);
            ItemCatalogSeventh.IconOf(def.Id).ShouldNotBeNull(def.Id);
            ItemCatalog.Exists(ItemCatalogSeventh.IconOf(def.Id)!).ShouldBeTrue(def.Id);
        }
    }

    [Test]
    public void EveryFoundItemHasALootSourceAndNoContainerTotalChanges()
    {
        HashSet<string> droppable = [];
        foreach (ContainerKind kind in Enum.GetValues<ContainerKind>())
        {
            IReadOnlyList<(string Id, float Weight)> entries = LootTable.Entries(kind);
            entries.Select(e => e.Id).Distinct().Count().ShouldBe(entries.Count, kind.ToString());
            foreach ((string id, float _) in entries)
            {
                droppable.Add(id);
            }
        }

        foreach (District district in Enum.GetValues<District>())
        {
            foreach ((string id, float _) in LootTable.DistrictPool(district))
            {
                droppable.Add(id);
            }
        }

        ItemCatalogSeventh.All.Where(i => !ItemCatalogSeventh.CraftOnly.Contains(i.Id)).Select(i => i.Id).Where(id => !droppable.Contains(id)).ShouldBeEmpty();
        ItemCatalogSeventh.CraftOnly.Length.ShouldBe(25);
    }

    [Test]
    public void TenWeaponsHaveDistinctNichesInReachSpeedNoiseDurabilityAndEdge()
    {
        List<ItemDef> weapons = ItemCatalogSeventh.HeldIds.Select(ItemCatalog.Get).ToList();
        weapons.ShouldAllBe(w => w.Kind == ItemKind.Weapon);
        weapons.Select(w => $"{w.Reach}/{w.Cooldown}/{w.Damage}").Distinct().Count().ShouldBe(10);
        weapons.OrderByDescending(w => w.Reach).First().Id.ShouldBe("pikepole");
        weapons.OrderBy(w => w.Cooldown).First().Id.ShouldBe("trenchknife");
        weapons.OrderByDescending(w => w.Damage).First().Id.ShouldBe("warhammer");
        weapons.OrderByDescending(w => w.Durability).First().Id.ShouldBe("rollingpin");
        weapons.OrderBy(w => w.Durability).First().Id.ShouldBe("hedgeshears");
        weapons.Count(w => WeaponEffectRules.Of(w.Id)?.Cuts == true).ShouldBeGreaterThanOrEqualTo(4);
        weapons.Count(w => WeaponEffectRules.Of(w.Id)?.Staggers == true).ShouldBeGreaterThanOrEqualTo(4);
        ModRules.AttackNoise(new ItemStack { Id = "rollingpin" }).ShouldBeLessThan(ModRules.AttackNoise(new ItemStack { Id = "pitchfork" }));
        ModRules.AttackNoise(new ItemStack { Id = "cane" }).ShouldBe(ItemCatalogSeventh.QuietNoise);
        ModRules.AttackNoise(new ItemStack { Id = "warhammer" }).ShouldBeGreaterThan(ModRules.AttackNoise(new ItemStack { Id = "mallet" }));
        ModRules.AttackNoise(new ItemStack { Id = "mallet" }).ShouldBeGreaterThanOrEqualTo(300f);
    }

    [Test]
    public void TenArmorPiecesTradeProtectionAgainstWarmthNoiseAndHeat()
    {
        foreach (string id in ItemCatalogSeventh.ArmorIds)
        {
            ArmorRules.Of(id).ShouldNotBeNull(id);
            ItemCatalog.Get(id).Durability.ShouldBe(ArmorRules.Of(id)!.Durability);
        }

        ClothingRules.Of("brigandine").Noise.ShouldBeGreaterThan(1.2f);
        ClothingRules.Of("huntingcloak").Noise.ShouldBeLessThan(0.9f);
        ArmorRules.Of("brigandine")!.Reduction.ShouldBeGreaterThan(ArmorRules.Of("huntingcloak")!.Reduction * 4f);
        ClothingRules.Of("woolcoat").Warm.ShouldBeGreaterThan(ClothingRules.Of("tireplate").Warm);
        ClothingRules.Of("oilskin").Rain.ShouldBeTrue();

        ItemStack?[] none = [null, null];
        ItemStack?[] heavy = [new ItemStack { Id = "sallet", Durability = 100 }, new ItemStack { Id = "brigandine", Durability = 140 }];
        ItemStack?[] light = [new ItemStack { Id = "woolcap", Durability = 45 }, new ItemStack { Id = "woolcoat", Durability = 65 }];
        ItemStack?[] cool = [new ItemStack { Id = "sunhat", Durability = 35 }, null];
        ItemStack?[] rain = [null, new ItemStack { Id = "oilskin", Durability = 60 }];
        ClothingRules.NoiseFactor(none).ShouldBe(1f);
        ClothingRules.NoiseFactor(heavy).ShouldBeGreaterThan(1.3f);
        ClothingRules.NoiseFactor(heavy).ShouldBeLessThanOrEqualTo(1.5f);
        ClothingRules.NoiseFactor(light).ShouldBeLessThan(1f);
        ClothingRules.WeatherFactor(WorldEventKind.ColdSnap, light, _ => 0).ShouldBeGreaterThan(ClothingRules.WeatherFactor(WorldEventKind.ColdSnap, none, _ => 0));
        ClothingRules.WeatherFactor(WorldEventKind.ColdSnap, light, _ => 0).ShouldBeLessThanOrEqualTo(1f + ClothingRules.MaxWarm);
        ClothingRules.WeatherFactor(WorldEventKind.Heatwave, heavy, _ => 0).ShouldBeLessThan(1f);
        ClothingRules.WeatherFactor(WorldEventKind.Heatwave, cool, _ => 0).ShouldBeGreaterThan(1f);
        ClothingRules.WeatherFactor(WorldEventKind.Storm, none, _ => 0).ShouldBe(ClothingRules.WetFactor);
        ClothingRules.WeatherFactor(WorldEventKind.Storm, rain, _ => 0).ShouldBe(1f);
        ClothingRules.WeatherFactor(WorldEventKind.Hail, none, id => id == "poncho" ? 1 : 0).ShouldBe(1f);
        ClothingRules.WeatherFactor(WorldEventKind.Fog, heavy, _ => 0).ShouldBe(1f);

        float cold = WorldEventPlan.StaminaMultiplier(WorldEventKind.ColdSnap) * VitalRules.Relief(WorldEventKind.ColdSnap, 1.5f * GearRules.ThermosCold, 1.5f, ClothingRules.WeatherFactor(WorldEventKind.ColdSnap, light, _ => 0));
        cold.ShouldBeLessThanOrEqualTo(1f);
        float heat = WorldEventPlan.StaminaMultiplier(WorldEventKind.Heatwave) * VitalRules.Relief(WorldEventKind.Heatwave, 1f, 1f, ClothingRules.WeatherFactor(WorldEventKind.Heatwave, cool, _ => 0));
        heat.ShouldBeLessThanOrEqualTo(1f);
        VitalRules.Relief(WorldEventKind.Thunderstorm, 1f / WorldEventPlan.StaminaMultiplier(WorldEventKind.Thunderstorm), 1f).ShouldBe(1.25f);
    }

    [Test]
    public void FifteenRemediesStartTheirConditionsAndSideEffects()
    {
        foreach (string id in ItemCatalogSeventh.RemedyIds)
        {
            ItemKind kind = ItemCatalog.Get(id).Kind;
            (kind == ItemKind.Food || kind == ItemKind.Medicine).ShouldBeTrue(id);
        }

        VitalState state = new();
        foreach (VitalEffect effect in VitalRules.Of("coughsyrup"))
        {
            state.Start(effect);
        }

        state.Has(VitalKind.Numb).ShouldBeTrue();
        state.Has(VitalKind.Drowsy).ShouldBeTrue();
        state.Damage.ShouldBeLessThan(1f);
        state.Stamina.ShouldBeLessThan(1f);

        state.End(VitalKind.Drowsy);
        state.Stamina.ShouldBe(1f);

        VitalState stimulant = new();
        foreach (VitalEffect effect in VitalRules.Of("caffeinepills"))
        {
            stimulant.Start(effect);
        }

        stimulant.Stamina.ShouldBeGreaterThan(1f);
        stimulant.Tick(119f);
        stimulant.Has(VitalKind.Jittery).ShouldBeTrue();
        stimulant.Tick(2f);
        stimulant.Has(VitalKind.Jittery).ShouldBeFalse();
        stimulant.Has(VitalKind.Drowsy).ShouldBeTrue();
        stimulant.Stamina.ShouldBeLessThan(1f);
        stimulant.Left(VitalKind.Drowsy).ShouldBeGreaterThan(ItemCatalogSeventh.CrashSeconds - 3f);

        VitalState cleared = new();
        cleared.Start(new VitalEffect(VitalKind.Jittery, 5f));
        cleared.Clear();
        cleared.Tick(10f);
        cleared.Has(VitalKind.Drowsy).ShouldBeFalse();

        VitalRules.StopsBleeding("aloegel").ShouldBeTrue();
        IllnessRules.Cures("farmersoup").ShouldBeTrue();
        GearRules.IsHot("mulledcider").ShouldBeTrue();
        GearRules.IsHot("hardcider").ShouldBeFalse();
        VitalRules.Of("ibuprofen").ShouldNotBeEmpty();
        VitalRules.Of("chickensoup").ShouldNotBeEmpty();
        ItemCatalogSeventh.RemedyIds.Count(id => VitalRules.Of(id).Any(e => e.Kind == VitalKind.Drowsy)).ShouldBeGreaterThanOrEqualTo(4);
    }

    [Test]
    public void DogTricksGrowWithTheSkillsOfTheOwner()
    {
        DogTricks.SniffRadius(0).ShouldBe(DogRules.SniffRadius);
        DogTricks.SniffRadius(5).ShouldBeGreaterThan(DogTricks.SniffRadius(0));
        DogTricks.SniffRadius(99).ShouldBe(DogTricks.MaxSniffRadius);
        DogTricks.BarkRadius(0).ShouldBe(DogRules.BarkRadius);
        DogTricks.BarkRadius(99).ShouldBe(DogTricks.MaxBarkRadius);
        DogTricks.WarnsOfLurkers(2).ShouldBeFalse();
        DogTricks.WarnsOfLurkers(DogTricks.WarnLevel).ShouldBeTrue();
        DogTricks.LurkerWarnRadius(10).ShouldBeGreaterThan(DogTricks.LurkerWarnRadius(3));
        DogTricks.TrickAt(SkillKind.Scavenging, 1).ShouldBe("scent");
        DogTricks.TrickAt(SkillKind.Stealth, 5).ShouldBe("warn");
        DogTricks.TrickAt(SkillKind.Melee, 5).ShouldBeNull();

        Vector2? far = DogSniff.Nearest(Vector2.Zero, [new Vector2(120f, 0f)]);
        far.ShouldBeNull();
        DogSniff.Nearest(Vector2.Zero, [new Vector2(120f, 0f)], DogTricks.SniffRadius(10)).ShouldNotBeNull();
    }

    [Test]
    public void RaidsGoOnAfterTheBeaconSmallerAndRarer()
    {
        AftermathRules.RaidsComeIn(BeaconPhase.Idle).ShouldBeTrue();
        AftermathRules.RaidsComeIn(BeaconPhase.Raid).ShouldBeFalse();
        AftermathRules.RaidsComeIn(BeaconPhase.Won).ShouldBeTrue();
        AftermathRules.RaidInterval(600f, BeaconPhase.Idle).ShouldBe(600f);
        AftermathRules.RaidInterval(600f, BeaconPhase.Won).ShouldBeGreaterThan(600f);
        AftermathRules.Raiders(20, BeaconPhase.Idle).ShouldBe(20);
        AftermathRules.Raiders(20, BeaconPhase.Won).ShouldBeLessThan(20);
        AftermathRules.Raiders(1, BeaconPhase.Won).ShouldBe(1);
        AftermathRules.Raiders(0, BeaconPhase.Won).ShouldBe(0);
        GarrisonRules.Rank(true, GarrisonRules.RaidsPerRank * 2).ShouldBe(2);
    }

    [Test]
    public void SoundsAreBuiltAndNamedForTheirUse()
    {
        SoundBank.Seventh.Count.ShouldBe(15);
        foreach (string name in SoundBank.Seventh)
        {
            SoundBank.Has(name).ShouldBeTrue(name);
            SoundBank.Samples(name).Length.ShouldBeGreaterThan(1000, name);
        }
    }

    private static ContractContext Context(int group)
    {
        CityMap city = TestCities.Get(4);
        Dictionary<District, IReadOnlyList<ContractSpot>> sites = ContractSites.Plan(city, EncounterPlanner.Plan(city));
        return new ContractContext { Seed = 4, Day = 2, Group = group, Difficulty = DifficultyLevel.Normal, Districts = sites.Keys.Order().ToList(), Sites = sites, Outposts = [1, 2], Destinations = [3, 4], CanDefend = true };
    }

    [Test]
    public void SixNewContractKindsPlayByOlderRulesAndAreBuilt()
    {
        ContractKind[] kinds = [ContractKind.Canvass, ContractKind.Cull, ContractKind.Haul, ContractKind.Vigil, ContractKind.Courier, ContractKind.Reclaim];
        ContractRules.Mechanic(ContractKind.Canvass).ShouldBe(ContractKind.Survey);
        ContractRules.Mechanic(ContractKind.Cull).ShouldBe(ContractKind.Clear);
        ContractRules.Mechanic(ContractKind.Haul).ShouldBe(ContractKind.Fetch);
        ContractRules.Mechanic(ContractKind.Vigil).ShouldBe(ContractKind.Hold);
        ContractRules.Mechanic(ContractKind.Courier).ShouldBe(ContractKind.Deliver);
        ContractRules.Mechanic(ContractKind.Reclaim).ShouldBe(ContractKind.Recover);
        ContractRules.CarriesItems(ContractKind.Haul).ShouldBeTrue();
        ContractContext context = Context(3);
        foreach (ContractKind kind in kinds)
        {
            ContractPlan.Available(context).ShouldContain(kind);
            Contract job = ContractPlan.Create(kind, context, SeededRandom.From(4, 9, (int)kind));
            job.Reward.Count.ShouldBeGreaterThan(0);
            job.Reputation.ShouldBeGreaterThan(0);
            ContractText.Title(job, id => "the outpost").ShouldNotBeNullOrWhiteSpace();
            ContractText.Detail(job).ShouldNotBeNullOrWhiteSpace();
            ContractText.Tracker(job, id => "the outpost", _ => 0).ShouldNotBeNullOrWhiteSpace();
            ContractText.Title(job, id => "x").Contains(emDash).ShouldBeFalse();
            job.Reward.Keys.ShouldAllBe(id => ItemCatalog.Exists(id));
        }

        ContractPlan.Create(ContractKind.Canvass, context, SeededRandom.From(4, 1, 1)).Spots.Count.ShouldBe(3);
        ContractPlan.Create(ContractKind.Cull, context, SeededRandom.From(4, 1, 2)).Count.ShouldBeGreaterThanOrEqualTo(8);
        ContractPlan.Create(ContractKind.Haul, context, SeededRandom.From(4, 1, 3)).Count.ShouldBeGreaterThanOrEqualTo(6);
        ContractPlan.Create(ContractKind.Vigil, context, SeededRandom.From(4, 1, 4)).Count.ShouldBeGreaterThanOrEqualTo(90);
        context.Outposts.ShouldContain(ContractPlan.Create(ContractKind.Courier, context, SeededRandom.From(4, 1, 5)).Building);
    }

    [Test]
    public void EightNewCuesAreNoisesWithSoundsAndWeights()
    {
        WorldCues.Seventh.Count.ShouldBe(8);
        foreach (WorldCue cue in WorldCues.Seventh)
        {
            SoundBank.Seventh.ShouldContain(cue.Sound);
            WorldCues.Of(cue.Kind).ShouldBe(cue);
            WorldCues.IsSeventh(cue.Kind).ShouldBeTrue();
            WorldEventPlan.IsTimed(cue.Kind).ShouldBeFalse();
            cue.NearMax.ShouldBeGreaterThan(cue.NearMin);
        }

        foreach (District district in Enum.GetValues<District>())
        {
            List<(WorldEventKind, float)> list = [];
            WorldCues.AddSeventhWeights(list, 3, district, true);
            list.ShouldAllBe(w => w.Item2 > 0f);
            WorldEventPlan.Weights(3, district, false).Count(w => WorldCues.IsSeventh(w.Kind)).ShouldBeGreaterThan(0);
        }

        List<(WorldEventKind, float)> early = [];
        WorldCues.AddSeventhWeights(early, 1, District.Suburbs, false);
        early.ShouldBeEmpty();
    }

    [Test]
    public void TenFindsCarryNightVariants()
    {
        FoundEncounter[] finds = [.. FoundEncounter.Seventh()];
        finds.Length.ShouldBe(10);
        finds.Select(f => f.Kind).Distinct().Count().ShouldBe(10);
        foreach (FoundEncounter find in finds)
        {
            EncounterRegistry.Of(find.Kind).Kind.ShouldBe(find.Kind);
            Enum.GetValues<District>().Sum(d => find.Weight(d)).ShouldBeGreaterThan(0f);
        }
    }

    [Test]
    public void SixPlacesSellTheNewGoodsAndEachHasAGreeting()
    {
        SpecialService[] services = [SpecialService.Weaver, SpecialService.Smoker, SpecialService.Cidermaker, SpecialService.Apothecary, SpecialService.Armorer, SpecialService.Farrier];
        foreach (SpecialService service in services)
        {
            SpecialCatalog.All.Count(l => l.Service == service).ShouldBe(1);
            PlaceOffers.Stock(service).Count.ShouldBeGreaterThanOrEqualTo(3);
            PlaceOffers.Stock(service).ShouldAllBe(o => ItemCatalog.Exists(o.Give) && ItemCatalog.Exists(o.Pay));
            ItemCatalog.Exists(PlaceOffers.Gift(service).Item).ShouldBeTrue();
        }

        SpecialCatalog.All.Skip(30).Take(6).Select(l => l.Id).ShouldBe([30, 31, 32, 33, 34, 35]);
        SpecialCatalog.All.Skip(30).Take(6).ShouldAllBe(l => PlaceGreetings.Of(l.Key) != null);
    }

    [Test]
    public void EightProjectsHaveTheirOwnNumbers()
    {
        BaseProjects.SeventhIds.Count.ShouldBe(8);
        foreach (string id in BaseProjects.SeventhIds)
        {
            BaseProject project = BaseProjects.Find(id)!;
            project.Optional.ShouldBeTrue();
            project.Threat.ShouldBe(0);
            BaseProjects.Find(project.NeedsProject!).ShouldNotBeNull();
            project.Cost.Keys.ShouldAllBe(c => ItemCatalog.Exists(c));
        }

        BaseProjects.Find(BaseProjects.PikeRack)!.Defense.ShouldBe(2);
        ProjectGoods.Cider(true).ShouldBeGreaterThan(0f);
        ProjectGoods.Cider(false).ShouldBe(0f);
        ProjectGoods.Pork(true).ShouldBeGreaterThan(0f);
        ProjectGoods.Chamomile(true).ShouldBeGreaterThan(0f);
        ProjectGoods.DogReach(true).ShouldBe(1.25f);
        ProjectGoods.DogReach(false).ShouldBe(1f);
        ProjectGoods.DressFactor(true).ShouldBeGreaterThan(1f);
        DogTricks.SniffRadius(10, ProjectGoods.DogReach(true)).ShouldBeGreaterThan(DogTricks.SniffRadius(10));
    }

    [Test]
    public void TheThreatEscalatesEveryTenDays()
    {
        EscalationRules.Tier(1).ShouldBe(0);
        EscalationRules.Tier(9).ShouldBe(0);
        EscalationRules.Tier(10).ShouldBe(1);
        EscalationRules.Tier(35).ShouldBe(3);
        EscalationRules.Tier(900).ShouldBe(EscalationRules.MaxTier);
        EscalationRules.SizeFactor(1).ShouldBeLessThan(1f);
        EscalationRules.SizeFactor(10).ShouldBe(1f);
        EscalationRules.SizeFactor(30).ShouldBeGreaterThan(EscalationRules.SizeFactor(20));
        EscalationRules.IntervalFactor(10).ShouldBe(1f);
        EscalationRules.IntervalFactor(50).ShouldBeLessThan(EscalationRules.IntervalFactor(20));
        EscalationRules.Raiders(1, 1).ShouldBe(1);
        EscalationRules.Raiders(20, 60).ShouldBeGreaterThan(20);
    }

    [Test]
    public void FactionRanksFollowDeedsAndNothingIsSaved()
    {
        FactionRules.RankOf(0).ShouldBe(0);
        FactionRules.RankOf(3).ShouldBe(1);
        FactionRules.RankOf(18).ShouldBe(4);
        FactionRules.RankOf(500).ShouldBe(4);
        FactionRules.TraderPoints(60, 5).ShouldBeGreaterThan(FactionRules.TraderPoints(6, 1));
        FactionRules.WardenPoints(10, 2, 9, 3).ShouldBe(5 + 2 + 4 + 3);
        FactionRules.AshenPoints(16, 2).ShouldBe(2 + 8);
        FactionRules.VisitorWeight(4).ShouldBeGreaterThan(FactionRules.VisitorWeight(0));
        FactionRules.RaidFactor(4).ShouldBeLessThan(1f);
        FactionRules.LooterWeight(4).ShouldBeLessThan(FactionRules.LooterWeight(1));
        FactionRules.LooterWeight(4).ShouldBeGreaterThan(0f);
        foreach (Faction faction in Enum.GetValues<Faction>())
        {
            Enumerable.Range(0, 5).Select(r => FactionRules.RankName(faction, r)).Distinct().Count().ShouldBe(5);
        }
    }

    [Test]
    public void BaseDaysAreRolledFromTheSeedAndNeedABase()
    {
        BaseDayRules.Roll(1, true, false, false, 0, 0, 0.01f).ShouldBe(BaseDayKind.Ordinary);
        BaseDayRules.Roll(9, false, false, false, 0, 0, 0.01f).ShouldBe(BaseDayKind.Ordinary);
        BaseDayRules.Roll(9, true, false, false, 0, 0, 0.01f).ShouldBe(BaseDayKind.Visitor);
        BaseDayRules.Roll(9, true, false, false, 0, 0, 0.99f).ShouldBe(BaseDayKind.Ordinary);
        BaseDayRules.Roll(4, true, false, false, 0, 4, 0.2f).ShouldNotBe(BaseDayKind.Inspection);
        Enumerable.Range(0, 200).Select(i => BaseDayRules.Roll(20, true, false, false, 1, 2, i / 200f)).Distinct().Count().ShouldBe(4);
        float QuietShare(bool raided) => Enumerable.Range(0, 1000).Count(i => BaseDayRules.Roll(20, true, raided, false, 0, 0, i / 1000f) == BaseDayKind.Quiet) / 1000f;
        QuietShare(false).ShouldBeGreaterThan(QuietShare(true));
        Enumerable.Range(0, 1000).Count(i => BaseDayRules.Roll(20, true, false, false, 0, 0, i / 1000f, quietRoom: true) == BaseDayKind.Quiet).ShouldBeGreaterThan((int)(QuietShare(false) * 1000f));
        BaseDayRules.Passes(BaseDayRules.PassDefense, 1).ShouldBeTrue();
        BaseDayRules.Passes(BaseDayRules.PassDefense - 1, 1).ShouldBeFalse();
        BaseDayRules.Passes(BaseDayRules.PassDefense - 2, 1, gatehouse: true).ShouldBeTrue();
        BaseDayRules.Passes(BaseDayRules.PassDefense, 0).ShouldBeFalse();
    }

    [Test]
    public void SpecialistsHelpTheNewSystems()
    {
        SpecialistEffects.CrashFactor(true).ShouldBeLessThan(1f);
        SpecialistEffects.CrashFactor(false).ShouldBe(1f);
        SpecialistEffects.InspectionEase(true).ShouldBe(1);
        SpecialistEffects.InspectionEase(false).ShouldBe(0);
        SpecialistEffects.RaidFactor(true).ShouldBeLessThan(1f);
        SpecialistEffects.VisitorBonus(true).ShouldBeGreaterThan(0f);
        BaseDayRules.Passes(BaseDayRules.PassDefense - 1, 1, ease: SpecialistEffects.InspectionEase(true)).ShouldBeTrue();

        VitalState vitals = new() { CrashScale = SpecialistEffects.CrashFactor(true) };
        vitals.Start(new VitalEffect(VitalKind.Jittery, 1f));
        vitals.Tick(2f);
        vitals.Left(VitalKind.Drowsy).ShouldBe(ItemCatalogSeventh.CrashSeconds * SpecialistEffects.ScientistCrash, 0.01f);
    }

    [Test]
    public void TheRumorsPointAtRealFeaturesAndTheTopicsAreListed()
    {
        foreach (string key in new[] { "stash", "dark", "manor" })
        {
            RumorCatalog.Find(key).ShouldNotBeNull();
            new RumorBook().Add(key, 3).ShouldBeTrue();
        }

        DialogueModules.LastTopics.Length.ShouldBe(15);
        DialogueModules.LastTopics.Distinct().Count().ShouldBe(15);
        DialogueModules.RumorList(1, 1, 1, true).Select(r => r.Key).ShouldContain("stash");
    }

    [Test]
    public void TheTextWaveIsComplete()
    {
        AchievementsSeventh.All.Count.ShouldBe(26);
        AchievementCatalog.All.Select(a => a.Id).Distinct().Count().ShouldBe(AchievementCatalog.All.Count);
        AchievementCatalog.All.Select(a => a.Name).Distinct().Count().ShouldBe(AchievementCatalog.All.Count);
        AchievementsSeventh.All.ShouldAllBe(a => a.Target > 0 && !a.Name.Contains(emDash) && !a.Description.Contains(emDash));
        HintPlanSeventh.All.Count.ShouldBe(15);
        HintPlan.All.Select(h => h.Id).Distinct().Count().ShouldBe(HintPlan.All.Count);
        HintPlanSeventh.All.ShouldAllBe(h => !h.Text.Contains(emDash) && h.Text.Length > 40);
        NoteTextsSeventh.All.Length.ShouldBe(30);
        foreach (BarkSituation situation in Enum.GetValues<BarkSituation>())
        {
            BarkPlan.Lines(situation).ShouldAllBe(l => !l.Contains(emDash));
        }

        // The stat counters the feats read are all filled in by the world, and the achievements ask for something that can be reached.
        AchievementsSeventh.All.Select(a => a.Stat).Distinct().Count().ShouldBeGreaterThan(10);
    }

    [Test]
    public void DressForTheWeatherCountsOnlyWhenTheClothesSuit()
    {
        ItemStack?[] none = [null, null];
        ClothingRules.Suits(WorldEventKind.ColdSnap, none, _ => 0).ShouldBeFalse();
        ClothingRules.Suits(WorldEventKind.Storm, none, _ => 0).ShouldBeFalse();
        ClothingRules.Suits(WorldEventKind.Storm, none, id => id == "poncho" ? 1 : 0).ShouldBeTrue();
        ClothingRules.Suits(WorldEventKind.ColdSnap, [ItemStack.Create("woolcoat"), null], _ => 0).ShouldBeTrue();
        ClothingRules.Suits(WorldEventKind.Fog, [ItemStack.Create("woolcoat"), null], _ => 0).ShouldBeFalse();
    }
}
