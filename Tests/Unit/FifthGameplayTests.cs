namespace Markwardt.ZombieSurvival;

public class FifthGameplayTests(Node testScene) : TestClass(testScene)
{
    private static readonly string emDash = ((char)0x2014).ToString();

    private static readonly ContractKind[] newKinds = [ContractKind.Scout, ContractKind.Nest, ContractKind.Strip, ContractKind.Medevac, ContractKind.Chaperone];

    private static ContractContext Context(int seed, int group = 3)
    {
        CityMap city = TestCities.Get(seed);
        Dictionary<District, IReadOnlyList<ContractSpot>> sites = ContractSites.Plan(city, EncounterPlanner.Plan(city));
        return new ContractContext
        {
            Seed = seed,
            Day = 5,
            Group = group,
            Difficulty = DifficultyLevel.Normal,
            Districts = sites.Keys.Order().ToList(),
            Sites = sites,
            Outposts = [1, 2],
            Destinations = [3, 4],
            CanDefend = true,
        };
    }

    [Test]
    public void AThrownWeaponOnlyHitsTheFirstTargetAheadAndNeverOneBehind()
    {
        RangedSpec sling = RangedRules.All.First(s => s.Id == "slingshot");
        sling.Ammo.ShouldBe("slingstone");
        sling.Silent.ShouldBeTrue();
        List<ShotHit> ahead = RangedRules.Resolve(sling, sling.Range, 1f, [new ShotTarget(1, 90f, 4f)], new SeededRandom(1));
        ahead.Count.ShouldBe(1);
        RangedRules.Resolve(sling, sling.Range, 1f, [new ShotTarget(1, -90f, 4f)], new SeededRandom(1)).ShouldBeEmpty();
    }

    [Test]
    public void RecoveryOfThrownWeaponsAndAmmoFollowsItsChanceAndTheSkillBonus()
    {
        foreach (string id in new[] { "throwingknife", "throwingaxe", "javelin", "darts", "castnet" })
        {
            ThrowRules.RecoveryChance(id).ShouldBeInRange(0.2f, 0.7f);
            ThrowRules.Recovered(id, 0f, 0f).ShouldBeTrue(id);
            ThrowRules.Recovered(id, 0f, 0.999f).ShouldBeFalse(id);
        }

        ThrowRules.Recovered("darts", 0.2f, ThrowRules.RecoveryChance("darts") + 0.1f).ShouldBeTrue();
        ThrowRules.Recovered("darts", 0f, ThrowRules.RecoveryChance("darts") + 0.1f).ShouldBeFalse();
        RangedRules.RecoveryChance("arrow").ShouldBeGreaterThan(RangedRules.RecoveryChance("bolt"));
        RangedRules.Recovered("arrow", 0f, 0f).ShouldBeTrue();
        RangedRules.Recovered("arrow", 0f, 0.99f).ShouldBeFalse();
        RangedRules.Recovered("pistolammo", 0f, 0f).ShouldBeFalse();
        SkillRules.RecoveryBonus(10).ShouldBeGreaterThan(SkillRules.RecoveryBonus(0));
        ThrowRules.Of("darts")!.Effect.Cuts.ShouldBeTrue();
        ThrowRules.Of("castnet")!.RootSeconds.ShouldBeGreaterThan(2f);
        foreach (ThrowSpec spec in ThrowRules.All)
        {
            SoundBank.Has(ThrowRules.SoundOf(spec.Id)).ShouldBeTrue(spec.Id);
        }
    }

    [Test]
    public void TheTrapShedAndMechanicsRaiseTheLimitOnTheHostRoster()
    {
        TrapRoster roster = new();
        for (int i = 0; i < TrapRules.MaxPerPlayer; i++)
        {
            roster.Place(TrapKind.Bear, 1, new Vector2(i * 30f, 100f), 5).ShouldNotBeNull();
        }

        roster.Place(TrapKind.Bear, 1, new Vector2(500f, 100f), 5).ShouldBeNull();
        roster.Place(TrapKind.Bear, 1, new Vector2(500f, 100f), 5, shed: true).ShouldNotBeNull();
        roster.Place(TrapKind.Bear, 1, new Vector2(530f, 100f), 5, shed: true).ShouldNotBeNull();
        roster.Place(TrapKind.Bear, 1, new Vector2(560f, 100f), 5, shed: true).ShouldBeNull();
        roster.Place(TrapKind.Bear, 1, new Vector2(560f, 100f), 5, shed: true, extra: 1).ShouldNotBeNull();
        TrapRules.CanPlace(TrapRules.MaxPerPlayer, false, 1).ShouldBeTrue();
        TrapRules.CanPlace(TrapRules.MaxPerPlayer, false, 0).ShouldBeFalse();
        SkillRules.TrapAllowance(10).ShouldBeGreaterThan(SkillRules.TrapAllowance(0));
    }

    [Test]
    public void TheNewSkillsHavePerksAndTheirNumbersGrowWithLevel()
    {
        Enum.GetValues<SkillKind>().ShouldContain(SkillKind.Marksmanship);
        Enum.GetValues<SkillKind>().ShouldContain(SkillKind.Mechanics);
        SkillRules.RangedDamage(10).ShouldBeGreaterThan(SkillRules.RangedDamage(0));
        SkillRules.ReloadTime(10).ShouldBeLessThan(SkillRules.ReloadTime(0));
        SkillRules.RangeFactor(10).ShouldBeGreaterThan(SkillRules.RangeFactor(0));
        SkillRules.TrapDamage(10).ShouldBeGreaterThan(SkillRules.TrapDamage(0));
        SkillRules.TrapHold(10).ShouldBeGreaterThan(SkillRules.TrapHold(0));
        SkillRules.TrapSalvage(10).ShouldBeGreaterThan(SkillRules.TrapSalvage(0));
        SkillRules.KitBonus(10).ShouldBeGreaterThan(SkillRules.KitBonus(0));
        SkillRules.RangedDamage(0).ShouldBe(1f);
        SkillRules.ReloadTime(0).ShouldBe(1f);
    }

    [Test]
    public void FiveNewContractKindsUseOldMechanicsHaveTextAndCanBeOffered()
    {
        ContractRules.Mechanic(ContractKind.Scout).ShouldBe(ContractKind.Survey);
        ContractRules.Mechanic(ContractKind.Nest).ShouldBe(ContractKind.Sweep);
        ContractRules.Mechanic(ContractKind.Strip).ShouldBe(ContractKind.Salvage);
        ContractRules.Mechanic(ContractKind.Medevac).ShouldBe(ContractKind.Deliver);
        ContractRules.Mechanic(ContractKind.Chaperone).ShouldBe(ContractKind.Escort);
        ContractRules.Mechanic(ContractKind.Hunt).ShouldBe(ContractKind.Hunt);
        HashSet<ContractKind> offered = [];
        foreach (int seed in new[] { 4, 15, 12345 })
        {
            ContractContext context = Context(seed);
            offered.UnionWith(ContractPlan.Available(context));
            foreach (ContractKind kind in ContractPlan.Available(context).Where(newKinds.Contains))
            {
                Contract job = ContractPlan.Create(kind, context, new SeededRandom(seed + 9));
                job.Kind.ShouldBe(kind);
                job.Mechanic.ShouldBe(ContractRules.Mechanic(kind));
                ContractText.KindName(kind).ShouldNotBeEmpty();
                ContractText.Title(job, _ => "the place").ShouldNotContain(emDash);
                ContractText.Detail(job).ShouldNotContain(emDash);
                ContractText.Tracker(job, _ => "the place", _ => 0).ShouldNotContain(emDash);
                ContractText.Short(job, _ => "the place").ShouldNotBeEmpty();
                ContractPlan.DaysOf(kind, context).ShouldBeGreaterThan(0f);
            }
        }

        newKinds.Count(offered.Contains).ShouldBeGreaterThanOrEqualTo(4);
        ContractPlan.Available(Context(4, 1)).ShouldNotContain(ContractKind.Chaperone);
    }

    [Test]
    public void TheCourierPostAndTheJobSlotsRaiseTheContractLimits()
    {
        ProjectGoods.JobSlots(true).ShouldBeGreaterThan(ProjectGoods.JobSlots(false));
        ProjectGoods.CourierDays(true).ShouldBeGreaterThan(0f);
        ContractState state = new();
        state.Slots = ProjectGoods.JobSlots(true);
        state.Slots.ShouldBe(ProjectGoods.JobSlots(false) + 1);
        foreach (string id in new[] { BaseProjects.Forge, BaseProjects.Loom, BaseProjects.CourierPost })
        {
            BaseProject project = BaseProjects.Find(id)!;
            project.Optional.ShouldBeTrue(id);
            BaseProjects.Find(project.NeedsProject!).ShouldNotBeNull(id);
            project.Cost.Keys.ShouldAllBe(i => ItemCatalog.Exists(i), id);
        }
    }

    [Test]
    public void TheNewZombieKindsHaveStatsPoolsLooksAndTints()
    {
        ZombieStats prowler = ZombieStats.For(ZombieKind.Prowler);
        ZombieStats sludge = ZombieStats.For(ZombieKind.Sludge);
        prowler.Speed.ShouldBeGreaterThan(ZombieStats.For(ZombieKind.Walker).Speed);
        prowler.Health.ShouldBeLessThan(ZombieStats.For(ZombieKind.Walker).Health);
        sludge.Speed.ShouldBeLessThan(ZombieStats.For(ZombieKind.Walker).Speed);
        sludge.Health.ShouldBeGreaterThan(ZombieStats.For(ZombieKind.Walker).Health);
        ZombieRoster.LookKind(ZombieKind.Prowler).ShouldBe(ZombieKind.Runner);
        ZombieRoster.LookKind(ZombieKind.Sludge).ShouldBe(ZombieKind.Walker);
        ZombieRoster.Tint(ZombieKind.Prowler).ShouldNotBe(ZombieRoster.Tint(ZombieKind.Runner));
        ZombieRoster.Tint(ZombieKind.Sludge).ShouldNotBe(ZombieRoster.Tint(ZombieKind.Walker));
        ZombieRoster.UnlockGroup(ZombieKind.Prowler).ShouldBeGreaterThan(2);
        ZombieRoster.UnlockGroup(ZombieKind.Sludge).ShouldBeGreaterThan(2);
        ZombieRoster.DistrictPool(District.Downtown, 5).Select(p => p.Kind).ShouldContain(ZombieKind.Prowler);
        ZombieRoster.DistrictPool(District.Medical, 5).Select(p => p.Kind).ShouldContain(ZombieKind.Sludge);
        ZombieRoster.DistrictPool(District.Suburbs, 1).Select(p => p.Kind).ShouldNotContain(ZombieKind.Prowler);
        ZombieRoster.DistrictPool(District.Suburbs, 1).Select(p => p.Kind).ShouldNotContain(ZombieKind.Sludge);
        ((int)ZombieKind.Prowler).ShouldBe(20);
        ((int)ZombieKind.Sludge).ShouldBe(21);
    }

    [Test]
    public void ZombieBehaviourAndStealthRulesAreBoundedAndPointTheRightWay()
    {
        ZombieBehaviorRules.WoundScent(100f, 100f).ShouldBe(1f);
        ZombieBehaviorRules.WoundScent(10f, 100f).ShouldBeGreaterThan(1f);
        ZombieBehaviorRules.WoundScent(0f, 100f).ShouldBeLessThanOrEqualTo(1f + ZombieBehaviorRules.ScentMost + 0.001f);
        ZombieBehaviorRules.KindNotice(ZombieKind.Prowler, true).ShouldBeGreaterThan(1f);
        ZombieBehaviorRules.KindNotice(ZombieKind.Prowler, false).ShouldBeLessThan(1f);
        ZombieBehaviorRules.KindNotice(ZombieKind.Walker, true).ShouldBe(1f);
        ZombieBehaviorRules.WanderPace(true, true).ShouldBeGreaterThan(ZombieBehaviorRules.WanderPace(false, true));
        ZombieBehaviorRules.MayCall(0f).ShouldBeFalse();
        ZombieBehaviorRules.MayCall(ZombieBehaviorRules.BashAlertCooldown + 1f).ShouldBeTrue();
        ZombieBehaviorRules.FireShy(Vector2.Zero, Vector2.Right, []).ShouldBe(Vector2.Right);
        Vector2 away = ZombieBehaviorRules.FireShy(Vector2.Zero, Vector2.Right, [new Vector2(40f, 0f)]);
        away.X.ShouldBeLessThan(1f);
        ZombieBehaviorRules.FireShy(Vector2.Zero, Vector2.Right, [new Vector2(900f, 0f)]).ShouldBe(Vector2.Right);

        StealthRules.NoticeFactor(true, true, false, false, true, false).ShouldBeLessThan(StealthRules.NoticeFactor(true, true, false, false, false, true));
        StealthRules.NoticeFactor(true, true, true, false, false, true).ShouldBeGreaterThan(StealthRules.NoticeFactor(true, true, false, false, false, true));
        StealthRules.NoticeFactor(true, true, false, true, false, true).ShouldBeGreaterThan(StealthRules.NoticeFactor(true, true, false, false, false, true));
        StealthRules.NoticeFactor(false, true, false, false, false, true).ShouldBe(1f);
        StealthRules.StepNoise(true, false).ShouldBeLessThan(StealthRules.StepNoise(false, true));
        List<int> followers = ZombieBehaviorRules.PackFollowers([], [], () => 0f);
        followers.ShouldBeEmpty();
    }

    [Test]
    public void TheFifteenNewWeaponsAndArmorHaveRecipesIconsAndDistinctNiches()
    {
        ItemCatalogFifth.All.Count.ShouldBe(15);
        ItemCatalogFifth.All.Select(i => i.Id).Distinct().Count().ShouldBe(15);
        foreach (ItemDef def in ItemCatalogFifth.All)
        {
            ItemCatalog.Exists(def.Id).ShouldBeTrue(def.Id);
            ItemCatalog.All.Count(i => i.Id == def.Id).ShouldBe(1, def.Id);
            Recipes.All.ShouldContain(r => r.Output == def.Id, def.Id);
        }

        ItemCatalogFifth.Made.Count.ShouldBe(15);
        foreach (Recipe recipe in ItemCatalogFifth.Made)
        {
            recipe.Inputs.Keys.ShouldAllBe(i => ItemCatalog.Exists(i), recipe.Output);
        }

        foreach (string id in ItemCatalogFifth.MeleeIds)
        {
            ItemCatalog.Get(id).IsWeapon.ShouldBeTrue(id);
        }

        foreach (string id in new[] { "billhook", "stunprod", "sap", "falchion", "fellingaxe" })
        {
            WeaponEffectRules.Of(id).ShouldNotBeNull(id);
        }

        foreach (string id in ItemCatalogFifth.ArmorIds)
        {
            ArmorRules.Of(id).ShouldNotBeNull(id);
        }

        foreach (string id in ItemCatalogFifth.ThrownIds)
        {
            ThrowRules.IsThrown(id).ShouldBeTrue(id);
        }

        RangedRules.Of("slingshot").ShouldNotBeNull();
        ItemCatalogFifth.CraftOnly.ShouldAllBe(id => ItemCatalog.Exists(id));
    }

    [Test]
    public void NewLootOnlyTakesWeightFromOlderEntriesAndNeverFromMaterials()
    {
        HashSet<string> fresh = [.. ItemCatalogFifth.All.Select(i => i.Id)];
        string[] materials = ["scrap", "planks", "nails", "cloth", "wire", "gears", "tape", "rope", "sheet", "electronics", "fittings", "springs", "battery", "bricks", "fuel", "chemicals"];
        foreach (ContainerKind kind in Enum.GetValues<ContainerKind>())
        {
            foreach ((string id, float weight, string takes) in ItemCatalogFifth.Swaps(kind))
            {
                weight.ShouldBeGreaterThan(0f);
                fresh.ShouldContain(id);
                fresh.ShouldNotContain(takes);
                materials.ShouldNotContain(takes);
                ItemCatalog.Exists(takes).ShouldBeTrue(takes);
            }
        }

        foreach (District district in Enum.GetValues<District>())
        {
            foreach ((string id, float weight, string takes) in ItemCatalogFifth.DistrictSwaps(district))
            {
                weight.ShouldBeGreaterThan(0f);
                fresh.ShouldContain(id);
                materials.ShouldNotContain(takes);
            }
        }
    }

    [Test]
    public void SixNewEncountersAreRegisteredAndOfferRealItems()
    {
        EncounterKind[] kinds = [EncounterKind.ForgeCart, EncounterKind.SeamstressTrunk, EncounterKind.KidsFort, EncounterKind.DeadDrop, EncounterKind.FishermansBucket, EncounterKind.HerbalistCart];
        foreach (EncounterKind kind in kinds)
        {
            IEncounter rules = EncounterRegistry.Of(kind);
            rules.Kind.ShouldBe(kind);
            rules.Name.ShouldNotBeEmpty();
            rules.Name.ShouldNotContain(emDash);
            Enum.GetValues<District>().Any(d => rules.Weight(d) > 0f).ShouldBeTrue(kind.ToString());
        }

        FoundEncounter.Fifth().Count().ShouldBe(6);
    }

    [Test]
    public void SixNewWorldEventsAreWeightedTimedOrInstantAndSafeToDraw()
    {
        WorldEventKind[] kinds = [WorldEventKind.SmokePall, WorldEventKind.Windstorm, WorldEventKind.BellsToll, WorldEventKind.WallCollapse, WorldEventKind.GeneratorHum, WorldEventKind.CarrionCrows];
        WorldEventPlan.IsTimed(WorldEventKind.SmokePall).ShouldBeTrue();
        WorldEventPlan.IsTimed(WorldEventKind.Windstorm).ShouldBeTrue();
        WorldEventPlan.IsWeather(WorldEventKind.Windstorm).ShouldBeTrue();
        WorldEventPlan.Duration(WorldEventKind.Windstorm).ShouldBeGreaterThan(60f);
        WorldEventPlan.DetectMultiplier(WorldEventKind.SmokePall).ShouldBeLessThan(1f);
        WorldEventPlan.DetectMultiplier(WorldEventKind.Windstorm).ShouldBeLessThan(1f);
        WeatherRules.FireFactor(WorldEventKind.Windstorm).ShouldBeLessThan(1f);
        WeatherRules.NoiseFactor(WorldEventKind.Windstorm).ShouldBeLessThan(1f);
        WorldEventPlan.Weights(1, District.Suburbs, false).Select(w => w.Kind).ShouldNotContain(WorldEventKind.GeneratorHum);
        HashSet<WorldEventKind> seen = [];
        foreach (District district in Enum.GetValues<District>())
        {
            foreach (bool night in new[] { false, true })
            {
                IReadOnlyList<(WorldEventKind Kind, float Weight)> weights = WorldEventPlan.Weights(3, district, night);
                weights.ShouldAllBe(w => w.Weight > 0f);
                seen.UnionWith(weights.Select(w => w.Kind));
            }
        }

        kinds.ShouldAllBe(k => seen.Contains(k), "every new event can be drawn somewhere");
    }

    [Test]
    public void TheNewWordsAreCountedDistinctAndFreeOfDashes()
    {
        NoteTextsFifth.All.Length.ShouldBe(30);
        NoteTextsFifth.All.Select(n => n.Title).Distinct().Count().ShouldBe(30);
        NoteTextsFifth.All.ShouldAllBe(n => !n.Text.Contains(emDash) && !n.Title.Contains(emDash) && n.Text.Length > 40);
        HintPlanFifth.All.Count.ShouldBe(15);
        HintPlanFifth.All.ShouldAllBe(h => !h.Text.Contains(emDash) && h.Text.Length > 20);
        HintPlan.All.Select(h => h.Id).Distinct().Count().ShouldBe(HintPlan.All.Count);
        foreach (BarkSituation situation in Enum.GetValues<BarkSituation>())
        {
            BarkPlan.Lines(situation).ShouldAllBe(l => !l.Contains(emDash));
        }

        SoundBank.Fifth.Count.ShouldBe(15);
        SoundBank.Fifth.ShouldAllBe(s => SoundBank.Has(s));
        foreach (string name in SoundBank.Fifth)
        {
            SoundBank.Samples(name).Length.ShouldBeGreaterThan(1000, name);
        }

        DialogueModules.WildTopics.Length.ShouldBe(15);
        foreach (string key in new[] { "stranger", "trader", "member" })
        {
            DialogueTree tree = DialogueCatalog.All[key];
            tree.Nodes.ShouldContain(n => n.Id == "lore.wild");
            foreach (string topic in DialogueModules.WildTopics)
            {
                DialogueNode node = tree.Nodes.Single(n => n.Id == $"lore.{topic}");
                node.Lines.Count.ShouldBeGreaterThanOrEqualTo(2);
                node.Lines.ShouldAllBe(l => !l.Text.Contains(emDash));
            }
        }
    }

    [Test]
    public void TwentyNewAchievementsHaveUniqueIdsAndReachableTargets()
    {
        string[] ids = ["retriever", "arrow_wallet", "never_buy_ammo", "prowler_down", "prowler_bane", "sludge_down", "sludge_bane", "trap_baron", "trap_empire", "bleed_out_hundred", "howler_silence", "ripper_ruin", "steady_hand", "dead_eye", "gear_head", "master_mechanic", "odd_jobs", "jack_of_jobs", "something_in_air", "city_talks"];
        ids.Length.ShouldBe(20);
        ids.ShouldAllBe(i => AchievementCatalog.Find(i) != null);
        AchievementCatalog.All.Select(a => a.Id).Distinct().Count().ShouldBe(AchievementCatalog.All.Count);
        AchievementCatalog.All.Select(a => a.Name).Distinct().Count().ShouldBe(AchievementCatalog.All.Count);
        AchievementCatalog.All.ShouldAllBe(a => !a.Name.Contains(emDash) && !a.Description.Contains(emDash));
        Dictionary<PlayStat, int> stats = new() { [PlayStat.Recovered] = 25, [PlayStat.MarksLevel] = 10 };
        List<string> unlocked = AchievementCatalog.Unlockable(new HashSet<string>(), stats).Select(a => a.Id).ToList();
        unlocked.ShouldContain("arrow_wallet");
        unlocked.ShouldContain("dead_eye");
        unlocked.ShouldNotContain("never_buy_ammo");
    }
}
