namespace Markwardt.ZombieSurvival;

/// <summary>The ninth gameplay round: forty goods with cooking and spoilage.</summary>
public class NinthWaveTests(Node testScene) : TestClass(testScene)
{
    private static readonly string emDash = ((char)0x2014).ToString();

    [Test]
    public void FortyItemsAndThirtyThreeRecipesAreWellFormed()
    {
        ItemCatalogNinth.All.Count.ShouldBe(40);
        ItemCatalogNinth.Made.Count.ShouldBe(33);
        (ItemCatalogNinth.HeldIds.Length + ItemCatalogNinth.ArmorIds.Length + ItemCatalogNinth.GearIds.Length).ShouldBe(20);
        (ItemCatalogNinth.RawIds.Length + ItemCatalogNinth.DishIds.Length + ItemCatalogNinth.RemedyIds.Length).ShouldBe(20);
        ItemCatalogNinth.All.Select(i => i.Id).Distinct().Count().ShouldBe(40);
        ItemCatalogNinth.All.ShouldAllBe(i => ItemCatalog.Exists(i.Id));
        foreach (Recipe recipe in ItemCatalogNinth.Made)
        {
            ItemCatalog.Exists(recipe.Output).ShouldBeTrue(recipe.Output);
            recipe.Inputs.Keys.ShouldAllBe(id => ItemCatalog.Exists(id), recipe.Output);
            Recipes.All.ShouldContain(r => r.Output == recipe.Output);
            (recipe.Station == null || BaseProjects.Find(recipe.Station) != null).ShouldBeTrue(recipe.Output);
        }

        foreach (ItemDef def in ItemCatalogNinth.All)
        {
            def.Description.ShouldNotContain(emDash);
            def.Description.ShouldNotBeEmpty();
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

        ItemCatalogNinth.All.Where(i => !ItemCatalogNinth.CraftOnly.Contains(i.Id)).Select(i => i.Id).Where(id => !droppable.Contains(id)).ShouldBeEmpty();
        ItemCatalogNinth.CraftOnly.Length.ShouldBe(33);
    }

    [Test]
    public void EveryLootSwapTakesFromAnEntryThatExists()
    {
        foreach (ContainerKind kind in Enum.GetValues<ContainerKind>())
        {
            HashSet<string> ids = LootTable.Entries(kind).Select(e => e.Id).ToHashSet();
            foreach ((string id, float _, string takes) in ItemCatalogNinth.Swaps(kind))
            {
                ids.ShouldContain(id, $"{kind} {id} takes {takes}");
            }
        }
    }

    [Test]
    public void EightWeaponsHaveDistinctNichesAndTheEdgesTheyDescribe()
    {
        List<ItemDef> weapons = ItemCatalogNinth.HeldIds.Select(ItemCatalog.Get).ToList();
        weapons.ShouldAllBe(w => w.Kind == ItemKind.Weapon);
        weapons.Select(w => $"{w.Reach}/{w.Cooldown}/{w.Damage}").Distinct().Count().ShouldBe(8);
        WeaponEffectRules.Of("meathook")!.Value.Cuts.ShouldBeTrue();
        WeaponEffectRules.Of("gaffhook")!.Value.Cuts.ShouldBeTrue();
        WeaponEffectRules.Of("bushknife")!.Value.Cuts.ShouldBeTrue();
        WeaponEffectRules.Of("skillet")!.Value.Staggers.ShouldBeTrue();
        weapons.OrderBy(w => w.Durability).First().Id.ShouldBe("tentpole");
        weapons.OrderByDescending(w => w.Reach).First().Id.ShouldBe("tentpole");
        weapons.OrderByDescending(w => w.Knockback).First().Id.ShouldBe("skillet");
    }

    [Test]
    public void SixPiecesOfArmorAreWearableAndTradeProtectionForWarmthNoiseAndHeat()
    {
        foreach (string id in ItemCatalogNinth.ArmorIds)
        {
            ArmorRules.IsWearable(id).ShouldBeTrue(id);
            ArmorRules.Of(id)!.Durability.ShouldBe(ItemCatalog.Get(id).Durability, id);
        }

        ArmorRules.Of("paddedvest")!.Reduction.ShouldBeGreaterThan(ArmorRules.Of("bomberjacket")!.Reduction);
        ClothingRules.Of("lifevest").Rain.ShouldBeTrue();
        ClothingRules.Of("balaclava").Warm.ShouldBeGreaterThan(ClothingRules.Of("bandana").Warm);
        ClothingRules.Of("bandana").Cool.ShouldBeGreaterThan(0f);
        ClothingRules.Of("paddedvest").Noise.ShouldBeGreaterThan(1f);
        ClothingRules.Of("bomberjacket").Warm.ShouldBeGreaterThan(ClothingRules.Of("balaclava").Warm);
    }

    [Test]
    public void BagGearChangesExactlyOneThing()
    {
        GearRules.IsGear("feltsocks").ShouldBeTrue();
        GearRules.Noise(id => id == "feltsocks" ? 1 : 0).ShouldBe(1f - ItemCatalogNinth.SocksNoise, 0.0001f);
        GearRules.Noise(id => id is "feltsocks" or "boots" ? 1 : 0).ShouldBeLessThan(GearRules.Noise(id => id == "boots" ? 1 : 0));
        GearRules.WearSaved(id => id == "gripwrap" ? 1 : 0).ShouldBe(ItemCatalogNinth.WrapWear, 0.0001f);
        GearRules.WearSaved(id => id is "gripwrap" or "whetstone" ? 1 : 0).ShouldBe(ItemCatalogNinth.WrapWear + GearRules.WhetstoneWear, 0.0001f);
        GearRules.CraftSave(id => id == "recipecards" ? 1 : 0).ShouldBe(ItemCatalogNinth.CardsSave, 0.0001f);
        GearRules.WeatherRelief(WorldEventKind.ColdSnap, id => id == "handwarmers" ? 1 : 0).ShouldBe(ItemCatalogNinth.WarmersCold, 0.0001f);
        GearRules.WeatherRelief(WorldEventKind.ColdSnap, _ => 0).ShouldBe(1f);
        GearRules.WeatherRelief(WorldEventKind.Thunderstorm, id => id == "umbrella" ? 1 : 0).ShouldBeGreaterThan(1f);
        ClothingRules.WeatherFactor(WorldEventKind.Thunderstorm, [], id => id == "umbrella" ? 1 : 0).ShouldBe(1f);
        GearRules.FoodHeal("friedeggs", id => id == "campstove" ? 1 : 0).ShouldBe(1f + ItemCatalogNinth.StoveHeal, 0.0001f);
        GearRules.FoodHeal("friedeggs", _ => 0).ShouldBe(1f);
        GearRules.FoodHeal("ointment", id => id == "campstove" ? 1 : 0).ShouldBe(1f);
    }

    [Test]
    public void RawIngredientsMakeYouSickAndCookedDishesDoNot()
    {
        foreach (string raw in new[] { "eggs", "potatoes", "rawbacon" })
        {
            IllnessRules.SicknessChance(raw, true).ShouldBeGreaterThan(0f, raw);
            string cooked = FoodRules.CookedOf(raw)!;
            IllnessRules.SicknessChance(cooked, true).ShouldBe(0f, cooked);
            ItemCatalog.Get(cooked).Heal.ShouldBeGreaterThan(ItemCatalog.Get(raw).Heal, cooked);
            Recipes.All.Single(r => r.Output == cooked).Inputs.Keys.ShouldContain(raw);
        }

        FoodRules.CookedOf("mushroom").ShouldBe("friedmushrooms");
        FoodRules.CookedOf("beans").ShouldBeNull();
        IllnessRules.Cures("feverbrew").ShouldBeTrue();
        IllnessRules.SicknessChance("water", false).ShouldBe(IllnessRules.DirtyWaterChance);
    }

    [Test]
    public void PlainCookingNeedsAKitchenOrACampStove()
    {
        Recipe eggs = Recipes.All.Single(r => r.Output == "friedeggs");
        CampaignState empty = new(new Dictionary<SourceKind, int>(), id => new Vector2(id * 100f, 0));
        empty.SetBase(0);
        Recipes.Blocker(eggs, empty, 0, id => id == "campstove" ? 0 : 9).ShouldBe("Needs the Kitchen");
        Recipes.Blocker(eggs, empty, 0, id => id == "campstove" ? 1 : id == "eggs" ? 1 : 0).ShouldBeNull();
        Recipes.Blocker(eggs, empty, 0, id => id == "campstove" ? 1 : 0).ShouldBe("Missing materials");
        Recipe pie = Recipes.All.Single(r => r.Output == "rabbitpie");
        Recipes.Blocker(pie, empty, 0, id => id == "campstove" ? 1 : 9).ShouldBe("Needs the Kitchen");
        FoodRules.CooksOnStove("pancakes").ShouldBeFalse();
    }

    [Test]
    public void SpoilageIsDeterministicSlowedByStorageAndNeverTouchesFoodThatKeeps()
    {
        Dictionary<string, int> stash = new() { ["eggs"] = 20, ["rawbacon"] = 10, ["potatoes"] = 30, ["friedeggs"] = 10, ["beans"] = 99, ["jerky"] = 50, ["scrap"] = 40 };
        IReadOnlyList<(string Id, int Lost)> open = FoodRules.Spoilage(stash, false, false, false, 4, 12);
        open.ShouldBe(FoodRules.Spoilage(stash, false, false, false, 4, 12));
        open.Select(l => l.Id).ShouldNotContain("beans");
        open.Select(l => l.Id).ShouldNotContain("jerky");
        open.Select(l => l.Id).ShouldNotContain("scrap");
        int openTotal = Enumerable.Range(1, 60).Sum(d => FoodRules.Spoilage(stash, false, false, false, 4, d).Sum(l => l.Lost));
        int coldTotal = Enumerable.Range(1, 60).Sum(d => FoodRules.Spoilage(stash, true, false, false, 4, d).Sum(l => l.Lost));
        int cellarTotal = Enumerable.Range(1, 60).Sum(d => FoodRules.Spoilage(stash, false, true, false, 4, d).Sum(l => l.Lost));
        int bothTotal = Enumerable.Range(1, 60).Sum(d => FoodRules.Spoilage(stash, true, true, true, 4, d).Sum(l => l.Lost));
        coldTotal.ShouldBeLessThan(openTotal);
        cellarTotal.ShouldBeLessThan(openTotal);
        bothTotal.ShouldBeLessThan(coldTotal);
        FoodRules.Keeping("eggs", true, true, true).ShouldBeGreaterThanOrEqualTo(FoodRules.FloorFactor);
        FoodRules.Keeping("rawbacon", false, false, true).ShouldBeLessThan(FoodRules.Keeping("eggs", false, false, true));
        FoodRules.Spoiled("eggs", 1, 1f, 0.99f).ShouldBe(0);
        FoodRules.Spoiled("eggs", 1000, 1f, 0.5f).ShouldBeLessThanOrEqualTo(1000);
        FoodRules.Spoiled("eggs", 0, 1f, 0f).ShouldBe(0);
    }

    [Test]
    public void TheRemedyConditionsMatchWhatTheirTextsPromise()
    {
        VitalRules.Of("ointment").ShouldContain(e => e.Kind == VitalKind.Clotted);
        VitalRules.StopsBleeding("ointment").ShouldBeTrue();
        VitalRules.Of("poppytea").ShouldContain(e => e.Kind == VitalKind.Numb);
        VitalRules.Of("poppytea").ShouldContain(e => e.Kind == VitalKind.Drowsy);
        VitalRules.Of("honeylozenge").ShouldContain(e => e.Kind == VitalKind.Steady);
        VitalRules.Of("rabbitpie").ShouldContain(e => e.Kind == VitalKind.Mending);
        VitalRules.Of("potatosoup").ShouldContain(e => e.Kind == VitalKind.Warm);
        VitalRules.Of("hashbrowns").ShouldContain(e => e.Kind == VitalKind.Rested);
        foreach (string id in ItemCatalogNinth.HotFood)
        {
            GearRules.IsHot(id).ShouldBeTrue(id);
            ItemCatalog.Exists(id).ShouldBeTrue(id);
        }
    }

    [Test]
    public void ThreeNewZombieKindsHaveTheirOwnJobsAndNeverJoinTheGroupPool()
    {
        ZombieKind[] kinds = [ZombieKind.Swarmer, ZombieKind.Miasma, ZombieKind.Juggernaut];
        foreach (ZombieKind kind in kinds)
        {
            ZombieRoster.IsDistrictKind(kind).ShouldBeTrue();
            ZombieRoster.Pool(5).ShouldNotContain(kind);
            ZombieRoster.LookKind(kind).ShouldNotBe(kind);
            ZombieStats.For(kind).Health.ShouldBeGreaterThan(0f);
            Enum.GetValues<District>().Any(d => ZombieRoster.DistrictPool(d, 5).Any(p => p.Kind == kind)).ShouldBeTrue(kind.ToString());
        }

        ZombieStats.For(ZombieKind.Swarmer).Health.ShouldBeLessThan(ZombieStats.For(ZombieKind.Walker).Health);
        ZombieStats.For(ZombieKind.Swarmer).Speed.ShouldBeGreaterThan(ZombieRoster.PlayerWalk);
        ZombieStats.For(ZombieKind.Swarmer).Speed.ShouldBeLessThan(ZombieRoster.PlayerSprint);
        ZombieStats.For(ZombieKind.Miasma).Speed.ShouldBeLessThan(ZombieRoster.PlayerWalk);
        ZombieStats.For(ZombieKind.Juggernaut).Health.ShouldBeGreaterThan(ZombieStats.For(ZombieKind.Brute).Health);
        ZombieStats.For(ZombieKind.Juggernaut).Speed.ShouldBeLessThan(ZombieRoster.PlayerWalk);
        ZombieRoster.UnlockGroup(ZombieKind.Juggernaut).ShouldBe(5);
        ZombieRoster.Tint(ZombieKind.Miasma).ShouldNotBe(Colors.White);
    }

    [Test]
    public void OnlySwarmersComeInPacksOfThreeToFive()
    {
        for (int i = 0; i <= 20; i++)
        {
            ZombieRoster.PackSize(ZombieKind.Swarmer, i / 20f).ShouldBeInRange(3, 5);
        }

        ZombieRoster.PackSize(ZombieKind.Swarmer, 0f).ShouldBe(3);
        ZombieRoster.PackSize(ZombieKind.Swarmer, 1f).ShouldBe(5);
        foreach (ZombieKind kind in Enum.GetValues<ZombieKind>().Where(k => k != ZombieKind.Swarmer))
        {
            ZombieRoster.PackSize(kind, 0.5f).ShouldBe(1);
        }
    }

    private static ContractContext Context(int group)
    {
        CityMap city = TestCities.Get(4);
        Dictionary<District, IReadOnlyList<ContractSpot>> sites = ContractSites.Plan(city, EncounterPlanner.Plan(city));
        return new ContractContext { Seed = 4, Day = 2, Group = group, Difficulty = DifficultyLevel.Normal, Districts = sites.Keys.Order().ToList(), Sites = sites, Outposts = [1, 2], Destinations = [3, 4], CanDefend = true };
    }

    [Test]
    public void EightNewContractKindsPlayByOlderRulesAndAreBuilt()
    {
        ContractKind[] kinds = [ContractKind.RationRun, ContractKind.SupperRun, ContractKind.PantryReclaim, ContractKind.QuietWatch, ContractKind.KitchenCanvass, ContractKind.SwarmBounty, ContractKind.GasBounty, ContractKind.PlateBounty];
        ContractRules.Mechanic(ContractKind.RationRun).ShouldBe(ContractKind.Fetch);
        ContractRules.Mechanic(ContractKind.SupperRun).ShouldBe(ContractKind.Deliver);
        ContractRules.Mechanic(ContractKind.PantryReclaim).ShouldBe(ContractKind.Recover);
        ContractRules.Mechanic(ContractKind.QuietWatch).ShouldBe(ContractKind.Hold);
        ContractRules.Mechanic(ContractKind.KitchenCanvass).ShouldBe(ContractKind.Survey);
        ContractRules.Mechanic(ContractKind.GasBounty).ShouldBe(ContractKind.Hunt);
        ContractRules.CarriesItems(ContractKind.RationRun).ShouldBeTrue();
        ContractContext context = Context(5);
        foreach (ContractKind kind in kinds)
        {
            ContractPlan.Available(context).ShouldContain(kind);
            Contract job = ContractPlan.Create(kind, context, SeededRandom.From(4, 9, (int)kind));
            job.Reward.Count.ShouldBeGreaterThan(0);
            job.Reputation.ShouldBeGreaterThan(0);
            ContractText.KindName(kind).ShouldNotBe("Salvage");
            ContractText.Title(job, id => "the outpost").ShouldNotBeNullOrWhiteSpace();
            ContractText.Title(job, id => "the outpost").ShouldNotStartWith("Salvage the wreck");
            ContractText.Detail(job).ShouldNotStartWith("A wreck stands");
            ContractText.Tracker(job, id => "the outpost", _ => 0).ShouldNotStartWith("Contract: salvage");
            ContractText.Short(job, id => "the outpost").ShouldNotBe("salvage");
            (ContractText.Title(job, id => "x") + ContractText.Detail(job)).ShouldNotContain(emDash);
            job.Reward.Keys.ShouldAllBe(id => ItemCatalog.Exists(id));
        }

        ContractPlan.Create(ContractKind.RationRun, context, SeededRandom.From(4, 1, 1)).Count.ShouldBeGreaterThanOrEqualTo(4);
        ItemCatalogNinth.DishIds.ShouldContain(ContractPlan.Create(ContractKind.SupperRun, context, SeededRandom.From(4, 1, 2)).Item);
        context.Outposts.ShouldContain(ContractPlan.Create(ContractKind.SupperRun, context, SeededRandom.From(4, 1, 3)).Building);
        ContractPlan.Create(ContractKind.QuietWatch, context, SeededRandom.From(4, 1, 4)).Count.ShouldBeGreaterThanOrEqualTo(45);
        Contract canvass = ContractPlan.Create(ContractKind.KitchenCanvass, context, SeededRandom.From(4, 1, 5));
        canvass.Spots.Count.ShouldBe(Math.Min(3, context.Sites[canvass.District].Count));
        canvass.Spots.Count.ShouldBeGreaterThan(0);
        ContractPlan.HuntKind(ContractPlan.Create(ContractKind.SwarmBounty, context, SeededRandom.From(4, 1, 6))).ShouldBe(ZombieKind.Swarmer);
        ContractPlan.HuntKind(ContractPlan.Create(ContractKind.GasBounty, context, SeededRandom.From(4, 1, 7))).ShouldBe(ZombieKind.Miasma);
        ContractPlan.HuntKind(ContractPlan.Create(ContractKind.PlateBounty, context, SeededRandom.From(4, 1, 8))).ShouldBe(ZombieKind.Juggernaut);
        ContractPlan.Available(Context(1)).ShouldNotContain(ContractKind.SwarmBounty);
        ContractPlan.Available(Context(3)).ShouldNotContain(ContractKind.PlateBounty);
        ContractPlan.Available(Context(3)).ShouldNotContain(ContractKind.GasBounty);
    }

    [Test]
    public void TenNewCuesAreNoisesWithSoundsAndWeights()
    {
        WorldCues.Ninth.Count.ShouldBe(10);
        foreach (WorldCue cue in WorldCues.Ninth)
        {
            SoundBank.Ninth.ShouldContain(cue.Sound);
            WorldCues.Of(cue.Kind).ShouldBe(cue);
            WorldCues.IsNinth(cue.Kind).ShouldBeTrue();
            WorldEventPlan.IsTimed(cue.Kind).ShouldBeFalse();
            cue.NearMax.ShouldBeGreaterThan(cue.NearMin);
        }

        HashSet<WorldEventKind> seen = [];
        foreach (District district in Enum.GetValues<District>())
        {
            foreach (bool night in new[] { false, true })
            {
                List<(WorldEventKind, float)> list = [];
                WorldCues.AddNinthWeights(list, 4, district, night);
                list.ShouldAllBe(w => w.Item2 > 0f);
                seen.UnionWith(list.Select(w => w.Item1));
            }
        }

        seen.Count.ShouldBe(10);
        List<(WorldEventKind, float)> early = [];
        WorldCues.AddNinthWeights(early, 1, District.Suburbs, false);
        early.ShouldBeEmpty();
        WorldEventPlan.Weights(3, District.Waterfront, false).Count(w => WorldCues.IsNinth(w.Kind)).ShouldBeGreaterThan(0);
    }

    [Test]
    public void FifteenSoundsAreBuiltAndNamedForTheirUse()
    {
        SoundBank.Ninth.Count.ShouldBe(15);
        SoundBank.Ninth.Distinct().Count().ShouldBe(15);
        foreach (string name in SoundBank.Ninth)
        {
            SoundBank.Has(name).ShouldBeTrue(name);
            SoundBank.Samples(name).Length.ShouldBeGreaterThan(1000, name);
        }
    }

    [Test]
    public void TenFindsCarryNightVariantsAndOnlyGiveRealItems()
    {
        FoundEncounter[] finds = [.. FoundEncounter.Ninth()];
        finds.Length.ShouldBe(10);
        finds.Select(f => f.Kind).Distinct().Count().ShouldBe(10);
        foreach (FoundEncounter find in finds)
        {
            EncounterRegistry.Of(find.Kind).Kind.ShouldBe(find.Kind);
            Enum.GetValues<District>().Sum(d => find.Weight(d)).ShouldBeGreaterThan(0f);
        }

        IEnumerable<string> loot = FoundEncounter.AllLootItems();
        loot.ShouldAllBe(id => ItemCatalog.Exists(id));
    }

    [Test]
    public void SixPlacesSellTheNewGoodsAndEachHasAGreeting()
    {
        SpecialService[] services = [SpecialService.Greengrocer, SpecialService.Butcher, SpecialService.Outfitter, SpecialService.Healer, SpecialService.Cookhouse, SpecialService.Rider];
        foreach (SpecialService service in services)
        {
            SpecialCatalog.All.Count(l => l.Service == service).ShouldBe(1);
            PlaceOffers.Stock(service).Count.ShouldBeGreaterThanOrEqualTo(4);
            PlaceOffers.Stock(service).ShouldAllBe(o => ItemCatalog.Exists(o.Give) && ItemCatalog.Exists(o.Pay));
            ItemCatalog.Exists(PlaceOffers.Gift(service).Item).ShouldBeTrue();
        }

        SpecialCatalog.All.Skip(36).Select(l => l.Id).ShouldBe([36, 37, 38, 39, 40, 41]);
        SpecialCatalog.All.Skip(36).ShouldAllBe(l => PlaceGreetings.Of(l.Key) != null);
        SpecialCatalog.All.Skip(36).ShouldAllBe(l => DialogueCatalog.All.ContainsKey($"place.{l.Key}"));
        foreach (SpecialLocation place in SpecialCatalog.All.Skip(36))
        {
            DialogueCatalog.All[$"place.{place.Key}"].Validate().ShouldBeEmpty(place.Key);
            (place.Summary + place.Character.Voice.Work + place.Character.Voice.Past).ShouldNotContain(emDash);
        }

        PlaceOffers.Stock(SpecialService.Outfitter).Select(o => o.Give).ShouldContain("campstove");
        PlaceOffers.Stock(SpecialService.Cookhouse).Select(o => o.Give).ShouldContain("skillet");
    }

    [Test]
    public void TheFindsOfTheNinthRoundArePlannedOnTopWithoutMovingOlderOnes()
    {
        HashSet<EncounterKind> kinds = [];
        foreach (int seed in new[] { 4, 15, 12345 })
        {
            List<EncounterPlan> plans = EncounterPlanner.Plan(TestCities.Get(seed));
            kinds.UnionWith(plans.Where(p => p.Kind >= EncounterKind.EggBasket).Select(p => p.Kind));
            plans.Where(p => p.Kind >= EncounterKind.EggBasket).ShouldAllBe(p => !plans.Any(q => q != p && q.Zone == p.Zone && Math.Abs(q.Anchor.X - p.Anchor.X) < EncounterPlanner.ExtraClearance - 1f));
            plans.Select(p => p.Key).Distinct().Count().ShouldBe(plans.Count);
        }

        kinds.Count.ShouldBeGreaterThanOrEqualTo(3);
    }

    [Test]
    public void BondsAreSymmetricStableAndRoughlyTheStatedShare()
    {
        int friends = 0;
        int rivals = 0;
        int pairs = 0;
        for (int a = 1; a <= 40; a++)
        {
            for (int b = a + 1; b <= 40; b++)
            {
                Bond bond = RelationRules.Between(4, a, Temperament.Even, b, Temperament.Even);
                RelationRules.Between(4, b, Temperament.Even, a, Temperament.Even).ShouldBe(bond);
                RelationRules.Between(4, a, Temperament.Even, b, Temperament.Even).ShouldBe(bond);
                pairs++;
                friends += bond == Bond.Friends ? 1 : 0;
                rivals += bond == Bond.Rivals ? 1 : 0;
            }
        }

        RelationRules.Between(4, 3, Temperament.Even, 3, Temperament.Even).ShouldBe(Bond.None);
        (friends / (float)pairs).ShouldBeInRange(0.06f, 0.2f);
        (rivals / (float)pairs).ShouldBeInRange(0.03f, 0.14f);
        IReadOnlyList<(int A, int B, Bond Bond)> found = RelationRules.Pairs(4, [.. Enumerable.Range(1, 12).Select(i => (i, Temperament.Even))]);
        found.ShouldAllBe(p => p.A < p.B && p.Bond != Bond.None);
        found.ShouldBe(RelationRules.Pairs(4, [.. Enumerable.Range(1, 12).Reverse().Select(i => (i, Temperament.Even))]));

        int social = 0;
        int loners = 0;
        for (int a = 1; a <= 60; a++)
        {
            social += RelationRules.Between(9, a, Temperament.Social, a + 100, Temperament.Social) == Bond.Friends ? 1 : 0;
            loners += RelationRules.Between(9, a, Temperament.Loner, a + 100, Temperament.Even) == Bond.Friends ? 1 : 0;
        }

        social.ShouldBeGreaterThan(loners);
    }

    [Test]
    public void BondsOnlyReshapeIdleTalkAndRest()
    {
        RelationRules.Shape(RoutineActivity.Resting, true, false).ShouldBe(RoutineActivity.Chatting);
        RelationRules.Shape(RoutineActivity.Chatting, false, true).ShouldBe(RoutineActivity.Resting);
        RelationRules.Shape(RoutineActivity.Chatting, true, true).ShouldBe(RoutineActivity.Chatting);
        foreach (RoutineActivity activity in Enum.GetValues<RoutineActivity>().Where(a => a is not (RoutineActivity.Chatting or RoutineActivity.Resting)))
        {
            RelationRules.Shape(activity, true, true).ShouldBe(activity);
            RelationRules.Shape(activity, false, true).ShouldBe(activity);
        }

        for (int a = 1; a < 20; a++)
        {
            RelationRules.WeddingDay(4, a, a + 1).ShouldBeInRange(12, 52);
            RelationRules.WeddingDay(4, a, a + 1).ShouldBe(RelationRules.WeddingDay(4, a + 1, a));
        }
    }

    [Test]
    public void BaseEventsFollowTheirPriorityAndOnlyLiftTheMood()
    {
        BaseEventRules.Roll(4, 20, 5, 9, true, true, true, true).ShouldBe(BaseEventKind.Funeral);
        BaseEventRules.Roll(4, 20, 5, 9, false, true, true, true).ShouldBe(BaseEventKind.Wedding);
        BaseEventRules.Roll(4, 20, 2, 0, false, false, false, false).ShouldBe(BaseEventKind.None);
        BaseEventRules.Roll(4, 20, 5, 3, false, false, false, true).ShouldBe(BaseEventKind.None);
        int feasts = 0;
        int fights = 0;
        int tableFeasts = 0;
        int curtainFights = 0;
        for (int day = 1; day <= 400; day++)
        {
            feasts += BaseEventRules.Roll(4, day, 5, 9, false, false, false, false) == BaseEventKind.Feast ? 1 : 0;
            tableFeasts += BaseEventRules.Roll(4, day, 5, 9, false, false, false, true) == BaseEventKind.Feast ? 1 : 0;
            fights += BaseEventRules.Roll(4, day, 5, 9, false, false, true, false) == BaseEventKind.Fight ? 1 : 0;
            curtainFights += BaseEventRules.Roll(4, day, 5, 9, false, false, true, false, BaseEventRules.FightFactor(true, true)) == BaseEventKind.Fight ? 1 : 0;
        }

        feasts.ShouldBeGreaterThan(20);
        tableFeasts.ShouldBeGreaterThan(feasts);
        fights.ShouldBeGreaterThan(20);
        curtainFights.ShouldBeLessThan(fights);
        BaseEventRules.FightFactor(false, false).ShouldBe(1f);
        BaseEventRules.Relief(BaseEventKind.Fight, true, true).ShouldBe(0);
        BaseEventRules.Relief(BaseEventKind.Feast, false, true).ShouldBeGreaterThan(BaseEventRules.Relief(BaseEventKind.Feast, false, false));
        BaseEventRules.Relief(BaseEventKind.Funeral, true, false).ShouldBeGreaterThan(BaseEventRules.Relief(BaseEventKind.Funeral, false, false));
        foreach (BaseEventKind kind in new[] { BaseEventKind.Feast, BaseEventKind.Funeral, BaseEventKind.Fight, BaseEventKind.Wedding })
        {
            SoundBank.Has(BaseEventRules.Sound(kind)).ShouldBeTrue(kind.ToString());
            BarkPlan.Lines(BaseEventRules.Situation(kind)).Count.ShouldBeGreaterThanOrEqualTo(3);
        }

        BaseEventRules.IsDish("friedeggs").ShouldBeTrue();
        BaseEventRules.IsDish("eggs").ShouldBeFalse();
    }

    [Test]
    public void TheEightKitchenAndCompanyProjectsCanAllBeBuilt()
    {
        BaseProjects.NinthIds.Count.ShouldBe(8);
        foreach (string id in BaseProjects.NinthIds)
        {
            BaseProject project = BaseProjects.Find(id)!;
            project.Optional.ShouldBeTrue(id);
            project.Threat.ShouldBe(0, id);
            project.Cost.Keys.ShouldAllBe(item => ItemCatalog.Exists(item), id);
            ReachabilityAudit.Buildable.ShouldContain(id);
            (project.Name + project.Description).ShouldNotContain(emDash);
            (project.NeedsProject == null || BaseProjects.Find(project.NeedsProject) != null).ShouldBeTrue(id);
            project.Cost.Keys.ShouldNotContain("wire");
            project.Cost.Keys.ShouldNotContain("electronics");
        }

        NinthGoods.Eggs(true).ShouldBeGreaterThan(0f);
        NinthGoods.Eggs(false).ShouldBe(0f);
        NinthGoods.Potatoes(true).ShouldBeGreaterThan(0f);
        NinthGoods.Flour(true).ShouldBeGreaterThan(0f);
        NinthGoods.ColdKeeping(false, false, false).ShouldBeFalse();
        NinthGoods.ColdKeeping(false, true, false).ShouldBeTrue();
        NinthGoods.ColdKeeping(false, false, true).ShouldBeTrue();
        SpecialistEffects.KeepingFactor(true).ShouldBeLessThan(1f);
        SpecialistEffects.KeepingFactor(false).ShouldBe(1f);
        SpecialistEffects.FightFactor(true).ShouldBeLessThan(1f);
        SpecialistEffects.SpecialsBonus(true).ShouldBeGreaterThan(SpecialistEffects.SpecialsBonus(false));
        Dictionary<string, int> stash = new() { ["eggs"] = 40, ["rawbacon"] = 40, ["beans"] = 40 };
        int warm = FoodRules.Spoilage(stash, false, false, false, 4, 10).Sum(l => l.Lost);
        int cold = FoodRules.Spoilage(stash, NinthGoods.ColdKeeping(false, true, false), false, false, 4, 10).Sum(l => l.Lost);
        int careful = FoodRules.Spoilage(stash, false, false, false, 4, 10, SpecialistEffects.KeepingFactor(true)).Sum(l => l.Lost);
        cold.ShouldBeLessThan(warm);
        careful.ShouldBeLessThanOrEqualTo(warm);
    }

    [Test]
    public void TraderSpecialsComeFromTheRegionAndTurnOverWithTheDays()
    {
        foreach (District district in Enum.GetValues<District>())
        {
            TraderStock.Pool(district).Count.ShouldBe(3);
            TraderStock.Pool(district).ShouldAllBe(id => ItemCatalog.Exists(id));
            TraderStock.Pick(4, 1, district, 0, 1f).ShouldBeNull();
            TraderStock.Pick(4, 1, district, 5, 0f).ShouldBeNull();
            string? pick = TraderStock.Pick(4, 1, district, 5, 1f);
            pick.ShouldNotBeNull();
            TraderStock.Pool(district).ShouldContain(pick!);
            TraderStock.Pick(4, 1, district, 5, 1f).ShouldBe(pick);
            Enumerable.Range(1, 12).Select(d => TraderStock.Pick(4, 1, district, d, 1f)).Distinct().Count().ShouldBe(3);
            List<TradeOffer> offers = TradePlan.Offers(4, 1, district, 5, 1f);
            offers.Any(o => o.Give.Item == pick).ShouldBeTrue(district.ToString());
            offers.Select(o => o.Give.Item).Distinct().Count().ShouldBe(offers.Count);
            offers.Count.ShouldBeInRange(TradePlan.MinOffers, TradePlan.MaxOffers + 1);
            TradePlan.Offers(4, 1, district, 5, 1f).Select(o => o.Give.Item).ShouldBe(offers.Select(o => o.Give.Item));
            TradePlan.Offers(4, 1, district).Count.ShouldBeInRange(TradePlan.MinOffers, TradePlan.MaxOffers);
        }

        TraderStock.Chance(true, 0.15f).ShouldBeGreaterThan(TraderStock.Chance(false, 0f));
        TraderStock.All().Distinct().Count().ShouldBe(24);
    }

    [Test]
    public void TheSixthLevelPerksOfThreeSkillsAreSmallAndStack()
    {
        SkillRules.Herbwise(5).ShouldBe(1f);
        SkillRules.Herbwise(6).ShouldBeGreaterThan(1f);
        SkillRules.HomeCook(5).ShouldBe(1f);
        SkillRules.HomeCook(6).ShouldBeGreaterThan(1f);
        SkillRules.SearchTime(6).ShouldBeLessThan(SkillRules.SearchTime(5));
        SkillRules.PerkAt(SkillKind.Medicine, 6)!.Name.ShouldBe("Herbwise");
        SkillRules.PerkAt(SkillKind.Crafting, 6)!.Name.ShouldBe("Home Cook");
        SkillRules.PerkAt(SkillKind.Scavenging, 6)!.Name.ShouldBe("Sharp Nose");
        SkillRules.PerkAt(SkillKind.Melee, 6).ShouldBeNull();
        SkillRules.ShownPerks(SkillKind.Medicine, 5).Select(p => p.Level).ShouldBe([3, 5, 6]);
    }

    [Test]
    public void TheAchievementsBarksNotesHintsAndTopicsOfTheNinthRoundAreWellFormed()
    {
        AchievementsNinth.All.Count.ShouldBe(25);
        AchievementCatalog.All.Select(a => a.Id).Distinct().Count().ShouldBe(AchievementCatalog.All.Count);
        AchievementCatalog.All.Select(a => a.Name).Distinct().Count().ShouldBe(AchievementCatalog.All.Count);
        AchievementsNinth.All.ShouldAllBe(a => a.Target > 0 && !a.Name.Contains(emDash) && !a.Description.Contains(emDash));
        AchievementsNinth.All.Select(a => a.Stat).Distinct().Count().ShouldBeGreaterThan(12);

        BarkPlan.Lines(BarkSituation.Friends).Count.ShouldBeGreaterThanOrEqualTo(3);
        BarkPlan.Lines(BarkSituation.Rivals).Count.ShouldBeGreaterThanOrEqualTo(3);
        foreach (BarkSituation situation in Enum.GetValues<BarkSituation>())
        {
            BarkPlan.Lines(situation).ShouldAllBe(l => !l.Contains(emDash));
        }

        NoteTextsNinth.All.Length.ShouldBe(30);
        NoteTextsNinth.All.Select(n => n.Title).Distinct().Count().ShouldBe(30);
        NoteTextsNinth.All.ShouldAllBe(n => !n.Text.Contains(emDash) && !n.Title.Contains(emDash) && n.Text.Length > 60);
        NoteTexts.All.Select(n => n.Title).Distinct().Count().ShouldBe(NoteTexts.All.Length);
        HintPlanNinth.All.Count.ShouldBe(15);
        HintPlan.All.Select(h => h.Id).Distinct().Count().ShouldBe(HintPlan.All.Count);
        HintPlanNinth.All.ShouldAllBe(h => !h.Text.Contains(emDash) && h.Text.Length > 40);
        DialogueModules.NinthTopics.Length.ShouldBe(15);
        DialogueModules.NinthTopics.Distinct().Count().ShouldBe(15);
        foreach (string topic in DialogueModules.NinthTopics)
        {
            DialogueCatalog.All.Values.Any(t => t.Find($"lore.{topic}") != null).ShouldBeTrue(topic);
        }
    }

    [Test]
    public void TheNewZombieKindsAndCountersSurviveTheSaveRoundTrip()
    {
        ProgressStats stats = new();
        stats.AddKill(ZombieKind.Swarmer);
        stats.AddKill(ZombieKind.Miasma);
        stats.AddKill(ZombieKind.Juggernaut);
        stats.AddKill(ZombieKind.Juggernaut);
        string json = JsonSerializer.Serialize(stats.ToData());
        ProgressStats loaded = new();
        loaded.Load(JsonSerializer.Deserialize<ProgressData>(json)!);
        loaded.KindKills[ZombieKind.Swarmer].ShouldBe(1);
        loaded.KindKills[ZombieKind.Juggernaut].ShouldBe(2);
        ((int)ZombieKind.Swarmer).ShouldBe(25);
        ((int)BarkSituation.Rivals).ShouldBeGreaterThan((int)BarkSituation.Deeds);
        foreach (string id in ItemCatalogNinth.All.Select(i => i.Id))
        {
            InventoryData data = new() { Slots = [ItemStack.Create(id, 1)] };
            InventoryData back = JsonSerializer.Deserialize<InventoryData>(JsonSerializer.Serialize(data))!;
            back.Slots[0]!.Id.ShouldBe(id);
            ItemCatalog.Exists(back.Slots[0]!.Id).ShouldBeTrue(id);
        }
    }
}
