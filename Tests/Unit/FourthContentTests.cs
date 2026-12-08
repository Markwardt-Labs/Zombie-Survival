namespace Markwardt.ZombieSurvival;

public class FourthContentTests(Node testScene) : TestClass(testScene)
{
    private static readonly string emDash = ((char)0x2014).ToString();

    [Test]
    public void TheNewGoodsAreRealHaveRecipesAndIconsThroughTheirAliases()
    {
        ItemCatalogFourth.All.Count.ShouldBe(29);
        ItemCatalogFourth.All.Select(i => i.Id).Distinct().Count().ShouldBe(29);
        foreach (ItemDef def in ItemCatalogFourth.All)
        {
            ItemCatalog.Exists(def.Id).ShouldBeTrue(def.Id);
            ItemCatalog.All.Count(i => i.Id == def.Id).ShouldBe(1, def.Id);
            (def.Id == "dentedcan" || Recipes.All.Any(r => r.Output == def.Id)).ShouldBeTrue($"{def.Id} has no recipe");
        }

        foreach (Recipe recipe in ItemCatalogFourth.Made)
        {
            recipe.Inputs.Keys.ShouldAllBe(i => ItemCatalog.Exists(i), recipe.Output);
        }

        foreach (string id in ItemCatalogFourth.All.Select(i => i.Id))
        {
            string? alias = ItemCatalogFourth.IconOf(id);
            if (alias != null)
            {
                ItemCatalog.Exists(alias).ShouldBeTrue($"{id} aliases {alias}");
                ItemCatalogFourth.All.ShouldNotContain(i => i.Id == alias);
            }
        }
    }

    [Test]
    public void NewLootOnlyTakesWeightFromOlderEntriesAndNeverFromMaterials()
    {
        HashSet<string> fresh = [.. ItemCatalogFourth.All.Select(i => i.Id)];
        string[] materials = ["scrap", "planks", "nails", "cloth", "wire", "gears", "tape", "rope", "sheet", "electronics", "fittings", "springs", "battery", "bricks", "fuel", "chemicals"];
        foreach (ContainerKind kind in Enum.GetValues<ContainerKind>())
        {
            foreach ((string id, float weight, string takes) in ItemCatalogFourth.Swaps(kind))
            {
                fresh.ShouldContain(id);
                weight.ShouldBeGreaterThan(0f);
                fresh.ShouldNotContain(takes);
                materials.ShouldNotContain(takes);
            }
        }

        foreach (District district in Enum.GetValues<District>())
        {
            foreach ((string id, float _, string takes) in ItemCatalogFourth.DistrictSwaps(district))
            {
                fresh.ShouldContain(id);
                materials.ShouldNotContain(takes);
            }
        }
    }

    [Test]
    public void ThrownWeaponsAndBowsHaveSpecsThatMatchTheirItems()
    {
        ThrowRules.All.Count.ShouldBe(4);
        foreach (ThrowSpec spec in ThrowRules.All)
        {
            ItemCatalog.Exists(spec.Id).ShouldBeTrue(spec.Id);
            ThrowRules.IsThrown(spec.Id).ShouldBeTrue();
            SoundBank.Has(ThrowRules.SoundOf(spec.Id)).ShouldBeTrue(spec.Id);
            spec.Range.ShouldBeInRange(150f, 320f);
        }

        ThrowRules.IsThrown("bat").ShouldBeFalse();
        ThrowRules.Of("bolas")!.RootSeconds.ShouldBeGreaterThan(2f);
        ThrowRules.Of("throwingknife")!.Effect.Cuts.ShouldBeTrue();
        ThrowRules.Of("throwingaxe")!.Effect.Staggers.ShouldBeTrue();
        RangedRules.All.First(s => s.Id == "bow").Silent.ShouldBeTrue();
        RangedRules.All.First(s => s.Id == "compoundbow").Pierce.ShouldBeGreaterThan(0);
        RangedRules.All.First(s => s.Id == "bow").Ammo.ShouldBe("arrow");
    }

    [Test]
    public void CutsAndStaggersFollowTheirRollsAndToughness()
    {
        foreach (string id in ItemCatalogFourth.EdgedIds)
        {
            WeaponEffectRules.Of(id).ShouldNotBeNull(id);
        }

        MeleeEffect knife = WeaponEffectRules.Of("boningknife")!.Value;
        WeaponEffectRules.Cuts(knife, 0f).ShouldBeTrue();
        WeaponEffectRules.Cuts(knife, 1f).ShouldBeFalse();
        MeleeEffect staff = WeaponEffectRules.Of("quarterstaff")!.Value;
        WeaponEffectRules.Stagger(staff, 0f, false, false, 0f).ShouldBeGreaterThan(0f);
        WeaponEffectRules.Stagger(staff, 0f, true, false, 0f).ShouldBe(WeaponEffectRules.Stagger(staff, 0f, false, false, 0f) * 0.5f);
        WeaponEffectRules.Stagger(staff, 1f, false, true, 0f).ShouldBe(0f);
        WeaponEffectRules.Stagger(staff, 0.9f, false, false, 0.99f).ShouldBe(0f);
        (float rate, float seconds) = WeaponEffectRules.Merge(3f, 2f, 9f, 5f);
        rate.ShouldBe(WeaponEffectRules.MaxBleedRate);
        seconds.ShouldBe(5f);
    }

    [Test]
    public void ConditionsStartTickAndEndAsTheyShould()
    {
        VitalState state = new();
        state.Bleeding.ShouldBeFalse();
        state.Bleed(2f, 3f).ShouldBeTrue();
        state.Tick(1f).ShouldBe(-2f, 0.001f);
        state.Bind().ShouldBeTrue();
        state.Bind().ShouldBeFalse();
        state.Start(new VitalEffect(VitalKind.Clotted, 10f));
        state.Bleed(2f, 3f).ShouldBeFalse();
        state.Start(new VitalEffect(VitalKind.Mending, 5f, 1f));
        state.Tick(2f).ShouldBe(2f, 0.001f);
        state.Start(new VitalEffect(VitalKind.Steady, 5f));
        state.Damage.ShouldBe(1f - VitalRules.SteadyShare, 0.001f);
        state.Start(new VitalEffect(VitalKind.Warm, 5f));
        state.Cold.ShouldBe(VitalRules.WarmRelief);
        state.Start(new VitalEffect(VitalKind.Rested, 5f));
        state.Stamina.ShouldBe(VitalRules.RestedStamina);
        state.Tick(10f);
        state.Has(VitalKind.Warm).ShouldBeFalse();
        state.Damage.ShouldBe(1f);
        state.Start(new VitalEffect(VitalKind.Warm, 5f));
        state.Clear();
        state.Has(VitalKind.Warm).ShouldBeFalse();
    }

    [Test]
    public void ItemsStartTheirConditionsAndRipperClawsBleedMost()
    {
        VitalRules.Of("hotcocoa").ShouldContain(e => e.Kind == VitalKind.Warm);
        VitalRules.Of("chickensoup").ShouldContain(e => e.Kind == VitalKind.Steady);
        VitalRules.Of("willowtea").ShouldContain(e => e.Kind == VitalKind.Mending);
        VitalRules.Of("clottingpowder").ShouldContain(e => e.Kind == VitalKind.Clotted);
        VitalRules.Of("bat").ShouldBeEmpty();
        foreach (string id in new[] { "pressuredressing", "tourniquet", "gauze", "bandage", "iodine" })
        {
            VitalRules.StopsBleeding(id).ShouldBeTrue(id);
        }

        VitalRules.BleedChance(ZombieKind.Ripper).ShouldBeGreaterThan(VitalRules.BleedChance(ZombieKind.Stalker));
        VitalRules.BleedChance(ZombieKind.Brute).ShouldBe(0f);
        VitalRules.BleedFor(10f, 10).ShouldBeLessThan(VitalRules.BleedFor(10f, 0));
        VitalRules.Relief(WorldEventKind.ColdSnap, 1.5f, 1.5f).ShouldBe(2f);
        VitalRules.Relief(WorldEventKind.Storm, 1.5f, 1.5f).ShouldBe(1.5f);
        VitalRules.Word(VitalKind.Bleeding).ShouldNotBeEmpty();
        VitalRules.Word(VitalKind.Warm).ShouldBeEmpty();
    }

    [Test]
    public void TheHowlerAndTheRipperAreDefinedWithTheirOwnLooksAndPlaces()
    {
        ZombieStats howler = ZombieStats.For(ZombieKind.Howler);
        howler.Standoff.ShouldBeGreaterThan(100f);
        ZombieStats.For(ZombieKind.Ripper).Speed.ShouldBeGreaterThan(ZombieStats.For(ZombieKind.Walker).Speed);
        ZombieRoster.LookKind(ZombieKind.Howler).ShouldBe(ZombieKind.Screamer);
        ZombieRoster.LookKind(ZombieKind.Ripper).ShouldBe(ZombieKind.Walker);
        ZombieRoster.Tint(ZombieKind.Howler).ShouldNotBe(ZombieRoster.Tint(ZombieKind.Screamer));
        ZombieRoster.Tint(ZombieKind.Ripper).ShouldNotBe(ZombieRoster.Tint(ZombieKind.Walker));
        ZombieRoster.OutfitOf(ZombieKind.Ripper).ShouldNotBeNull();
        ZombieRoster.UnlockGroup(ZombieKind.Howler).ShouldBeGreaterThan(1);
        ZombieRoster.UnlockGroup(ZombieKind.Ripper).ShouldBeGreaterThan(1);
        ZombieRoster.DistrictPool(District.Downtown, 5).Select(p => p.Kind).ShouldContain(ZombieKind.Howler);
        ZombieRoster.DistrictPool(District.Waterfront, 5).Select(p => p.Kind).ShouldContain(ZombieKind.Ripper);
        ZombieRoster.DistrictPool(District.Suburbs, 1).Select(p => p.Kind).ShouldNotContain(ZombieKind.Howler);
        ((int)ZombieKind.Howler).ShouldBe(18);
        ((int)ZombieKind.Ripper).ShouldBe(19);
    }

    [Test]
    public void SixNewWorldEventsAreAppendedAndKeepTheirPlace()
    {
        ((int)WorldEventKind.Hail).ShouldBe(19);
        ((int)WorldEventKind.HowlerCall).ShouldBe(24);
        WorldEventPlan.IsTimed(WorldEventKind.Hail).ShouldBeTrue();
        WorldEventPlan.IsTimed(WorldEventKind.BrightMoon).ShouldBeTrue();
        foreach (WorldEventKind kind in new[] { WorldEventKind.CarAlarm, WorldEventKind.GunfireAfar, WorldEventKind.RoadsideStash, WorldEventKind.HowlerCall })
        {
            WorldEventPlan.IsTimed(kind).ShouldBeFalse(kind.ToString());
        }

        WorldEventPlan.DetectMultiplier(WorldEventKind.Hail).ShouldBeLessThan(1f);
        WorldEventPlan.DetectMultiplier(WorldEventKind.BrightMoon).ShouldBeGreaterThan(1f);
        WorldEventPlan.Rains(WorldEventKind.Hail).ShouldBeTrue();
        WorldEventPlan.IsWeather(WorldEventKind.BrightMoon).ShouldBeTrue();
        WorldEventPlan.Weights(1, District.Suburbs, false).Select(w => w.Kind).ShouldNotContain(WorldEventKind.Hail);
        WorldEventPlan.Weights(3, District.Midtown, false).Select(w => w.Kind).ShouldContain(WorldEventKind.Hail);
        WorldEventPlan.Weights(3, District.Midtown, false).Select(w => w.Kind).ShouldNotContain(WorldEventKind.BrightMoon);
        WorldEventPlan.Weights(3, District.Midtown, true).Select(w => w.Kind).ShouldContain(WorldEventKind.BrightMoon);
        WorldEventPlan.Weights(3, District.Midtown, true).Select(w => w.Kind).ShouldNotContain(WorldEventKind.Hail);
        WorldEventPlan.Weights(3, District.Suburbs, false).Select(w => w.Kind).ShouldNotContain(WorldEventKind.HowlerCall);
        WorldEventPlan.Weights(3, District.Downtown, true).Select(w => w.Kind).ShouldContain(WorldEventKind.HowlerCall);
        WorldEventPlan.Weights(3, District.Downtown, true).ShouldAllBe(w => w.Weight > 0f);
        WeatherRules.FireFactor(WorldEventKind.Hail).ShouldBeLessThan(1f);
        WeatherRules.NoiseFactor(WorldEventKind.Hail).ShouldBeLessThan(1f);
        WeatherRules.NoiseFactor(WorldEventKind.None).ShouldBe(1f);
        WeatherRules.StaminaUse(WorldEventKind.ColdSnap, "hotcocoa").ShouldBeGreaterThan(1f);
        WeatherRules.StaminaUse(WorldEventKind.Heatwave, "water").ShouldBeGreaterThan(1f);
    }

    [Test]
    public void SixNewEncountersWorkWithTheDayAndTheNightAndTheirBags()
    {
        EncounterKind[] kinds = [EncounterKind.ArcherBlind, EncounterKind.Well, EncounterKind.SoupCart, EncounterKind.Cyclist, EncounterKind.NightWatcher, EncounterKind.Bleeding];
        foreach (EncounterKind kind in kinds)
        {
            IEncounter rules = EncounterRegistry.Of(kind);
            rules.Kind.ShouldBe(kind);
            Enum.GetValues<District>().Any(d => rules.Weight(d) > 0f).ShouldBeTrue(kind.ToString());
        }

        EncounterPlan plan = FirstPlan(EncounterKind.SoupCart);
        IEncounter cart = EncounterRegistry.Of(EncounterKind.SoupCart);
        EncounterState state = new(plan, []);
        Vector2 stand = plan.Spots[0].Point;
        EncounterWho night = new(stand, _ => 9, null, true);
        EncounterWho day = night with { Night = false };
        cart.Interact(plan, state, night)!.Step.ShouldBe(string.Empty);
        cart.Interact(plan, state, day)!.Step.ShouldBe("take");

        EncounterPlan watch = FirstPlan(EncounterKind.NightWatcher);
        IEncounter watcher = EncounterRegistry.Of(EncounterKind.NightWatcher);
        Vector2 at = watch.Spots[0].Point;
        watcher.Interact(watch, new EncounterState(watch, []), new EncounterWho(at, id => id == "hotcocoa" ? 1 : 0, null, false))!.Step.ShouldBe(string.Empty);
        watcher.Interact(watch, new EncounterState(watch, []), new EncounterWho(at, id => id == "hotcocoa" ? 1 : 0, null, true))!.Step.ShouldBe("tell");
        watcher.Interact(watch, new EncounterState(watch, []), new EncounterWho(at, _ => 0, null, true))!.Step.ShouldBe(string.Empty);

        EncounterPlan hurt = FirstPlan(EncounterKind.Bleeding);
        IEncounter traveler = EncounterRegistry.Of(EncounterKind.Bleeding);
        Vector2 near = hurt.Spots[0].Point;
        traveler.Interact(hurt, new EncounterState(hurt, []), new EncounterWho(near, id => id == "tourniquet" ? 1 : 0))!.PayItem.ShouldBe("tourniquet");
        traveler.Interact(hurt, new EncounterState(hurt, []), new EncounterWho(near, _ => 0))!.Step.ShouldBe(string.Empty);

        EncounterPlan well = FirstPlan(EncounterKind.Well);
        IEncounter spring = EncounterRegistry.Of(EncounterKind.Well);
        Vector2 rim = well.Spots[0].Point;
        spring.Interact(well, new EncounterState(well, []), new EncounterWho(rim, id => id == "bottle" ? 2 : 0))!.PayItem.ShouldBe("bottle");
        spring.Interact(well, new EncounterState(well, []), new EncounterWho(rim, _ => 0))!.Step.ShouldBe(string.Empty);
    }

    [Test]
    public void TheNewPlacesAreCompleteAndTheirDealsKeepTheirMargin()
    {
        string[] keys = ["fletcher", "bitterleaf", "cutlery", "teahouse", "netloft"];
        SpecialCatalog.All.Count.ShouldBe(22);
        foreach (string key in keys)
        {
            SpecialLocation location = SpecialCatalog.Find(key)!;
            location.ShouldNotBeNull(key);
            location.Id.ShouldBeGreaterThanOrEqualTo(17);
            PlaceGreetings.Of(key).ShouldNotBeNull(key);
            DialogueCatalog.All.ContainsKey(location.TreeKey).ShouldBeTrue(key);
            PlaceOffers.Stock(location.Service).ShouldNotBeEmpty(key);
            PlaceOffers.Gift(location.Service).Item.ShouldNotBeEmpty(key);
            location.Character.Voice.Chat.Length.ShouldBe(3);
            PlaceOffers.Stock(location.Service).ShouldAllBe(o => PlaceRules.KeepsMargin(o.Give, o.GiveCount, o.Pay, o.Ask(false), false));
        }
    }

    [Test]
    public void ContractHuntsMarkTheirTargetFromTheSeedAndTheGroup()
    {
        ContractPlan.HuntTarget(123456, 1).ShouldBeEmpty();
        ContractPlan.HuntTarget(123456, 2).ShouldBeEmpty();
        HashSet<string> seen = [];
        for (int seed = 0; seed < 60; seed++)
        {
            seen.Add(ContractPlan.HuntTarget(seed, 5));
            ContractPlan.HuntTarget(seed, 3).ShouldNotBe("ripper");
        }

        seen.ShouldContain("howler");
        seen.ShouldContain("ripper");
        seen.ShouldContain(string.Empty);
        ContractPlan.HuntKind(new Contract { Kind = ContractKind.Hunt, Item = "ripper" }).ShouldBe(ZombieKind.Ripper);
        ContractPlan.HuntKind(new Contract { Kind = ContractKind.Hunt, Item = "howler" }).ShouldBe(ZombieKind.Howler);
        ContractPlan.HuntKind(new Contract { Kind = ContractKind.Hunt }).ShouldBe(ZombieKind.Brute);
        ContractText.Title(new Contract { Kind = ContractKind.Hunt, Item = "howler", District = District.Downtown }, _ => "x").ShouldContain("howler");
    }

    [Test]
    public void ThreeOptionalProjectsChangeTheirOwnNumbers()
    {
        foreach (string id in new[] { BaseProjects.TrapShed, BaseProjects.HearthRoom, BaseProjects.DressingStation })
        {
            BaseProject project = BaseProjects.Find(id)!;
            project.Optional.ShouldBeTrue(id);
            BaseProjects.Find(project.NeedsProject!).ShouldNotBeNull(id);
            project.Cost.Keys.ShouldAllBe(i => ItemCatalog.Exists(i), id);
        }

        TrapRules.CanPlace(6).ShouldBeFalse();
        TrapRules.CanPlace(6, true).ShouldBeTrue();
        TrapRules.CanPlace(8, true).ShouldBeFalse();
        ProjectGoods.TrapLimit(true).ShouldBe(TrapRules.MaxPerPlayer + 2);
        ProjectGoods.HearthFactor(true).ShouldBeGreaterThan(1f);
        ProjectGoods.HearthFactor(false).ShouldBe(1f);
        ProjectGoods.BleedFactor(true).ShouldBeLessThan(1f);
        ProjectGoods.BleedFactor(false).ShouldBe(1f);
    }

    [Test]
    public void TheNewWordsAreCountedDistinctAndFreeOfDashes()
    {
        NoteTextsFourth.All.Length.ShouldBe(30);
        NoteTextsFourth.All.Select(n => n.Title).Distinct().Count().ShouldBe(30);
        HintPlanFourth.All.Count.ShouldBe(15);
        HintPlanFourth.All.ShouldAllBe(h => !h.Text.Contains(emDash) && h.Text.Length > 20);
        HintPlan.All.Select(h => h.Id).Distinct().Count().ShouldBe(HintPlan.All.Count);
        SoundBank.Fourth.Count.ShouldBe(15);
        SoundBank.Fourth.ShouldAllBe(s => SoundBank.Has(s));
        foreach (string name in SoundBank.Fourth)
        {
            SoundBank.Samples(name).Length.ShouldBeGreaterThan(1000, name);
        }

        DialogueModules.DeepTopics.Length.ShouldBe(15);
        foreach (string key in new[] { "stranger", "trader", "member" })
        {
            DialogueTree tree = DialogueCatalog.All[key];
            tree.Nodes.ShouldContain(n => n.Id == "lore.deep");
            foreach (string topic in DialogueModules.DeepTopics)
            {
                DialogueNode node = tree.Nodes.Single(n => n.Id == $"lore.{topic}");
                node.Lines.Count.ShouldBeGreaterThanOrEqualTo(2);
                node.Lines.ShouldAllBe(l => !l.Text.Contains(emDash));
            }
        }

        string[] feats = ["complete_collection", "first_throw", "knife_thrower", "pitching_arm", "slow_leak", "thousand_cuts", "quiet_now", "hook_line", "trapper", "trap_line", "long_haul", "ultramarathon", "librarian", "mass_grave", "horde_hunter", "wall_of_the_city", "factory_floor", "city_planner", "pillar_of_town", "small_town", "town_fixer"];
        feats.ShouldAllBe(f => AchievementCatalog.Find(f) != null);
        AchievementCatalog.All.Select(a => a.Name).Distinct().Count().ShouldBe(AchievementCatalog.All.Count);
    }

    private static EncounterPlan FirstPlan(EncounterKind kind)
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
}
