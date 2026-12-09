namespace Markwardt.ZombieSurvival;

public class ContentExpansionTests(Node testScene) : TestClass(testScene)
{
    private static readonly int[] seeds = [4, 15, 12345, 1, 2, 3, 5, 6, 7, 8, 9, 10, .. Enumerable.Range(11, 30)];

    private static readonly Dictionary<EncounterKind, EncounterPlan> found = [];

    private static EncounterPlan PlanOf(EncounterKind kind)
    {
        if (!found.TryGetValue(kind, out EncounterPlan? plan))
        {
            foreach (int seed in seeds)
            {
                plan = EncounterPlanner.Plan(TestCities.Get(seed)).FirstOrDefault(p => p.Kind == kind);
                if (plan != null)
                {
                    break;
                }
            }

            plan.ShouldNotBeNull($"{kind} is planned in one of the shared cities");
            found[kind] = plan;
        }

        return plan;
    }

    private static EncounterWho Who(EncounterPlan plan, Dictionary<string, int>? bag = null, string? held = null)
        => new(plan.Spots[0].Point, id => bag?.GetValueOrDefault(id) ?? 0, held);

    [Test]
    public void EveryExpandedItemHasAnIconAValueAndASource()
    {
        ItemCatalogExpanded.All.Count.ShouldBeInRange(25, 45);
        HashSet<string> droppable = [];
        foreach (ContainerKind kind in Enum.GetValues<ContainerKind>())
        {
            foreach ((string id, float _) in LootTable.Entries(kind))
            {
                droppable.Add(id);
            }
        }

        foreach (ItemDef def in ItemCatalogExpanded.All)
        {
            ItemCatalog.Exists(def.Id).ShouldBeTrue(def.Id);
            ItemIcons.Icon(def.Id).Width.ShouldBeGreaterThan(0, def.Id);
            ItemValues.Of(def.Id).ShouldBeInRange(ItemValues.Min, ItemValues.Max);
            def.Description.ShouldNotBeEmpty(def.Id);
            (droppable.Contains(def.Id) || Recipes.All.Any(r => r.Output == def.Id) || ItemCatalogExpanded.CraftOnly.Contains(def.Id)).ShouldBeTrue($"{def.Id} has a source");
        }

        ItemCatalog.All.Select(i => i.Id).Distinct().Count().ShouldBe(ItemCatalog.All.Count);
        ItemCatalogExpanded.CraftOnly.ShouldAllBe(id => Recipes.All.Any(r => r.Output == id));
    }

    [Test]
    public void EveryRecipeUsesRealItemsAndARealStationAndMakesAUniqueOutput()
    {
        Recipes.All.Count.ShouldBeGreaterThanOrEqualTo(ItemCatalogExpanded.Made.Count);
        Recipes.All.Select(r => r.Output).Distinct().Count().ShouldBe(Recipes.All.Count);
        foreach (Recipe recipe in Recipes.All)
        {
            ItemCatalog.Exists(recipe.Output).ShouldBeTrue(recipe.Output);
            recipe.Inputs.Keys.ShouldAllBe(id => ItemCatalog.Exists(id), recipe.Output);
            recipe.Inputs.Values.ShouldAllBe(count => count > 0);
            if (recipe.Station != null)
            {
                BaseProjects.All.Any(p => p.Id == recipe.Station).ShouldBeTrue($"{recipe.Output} station");
            }
        }

        ItemCatalogExpanded.Made.ShouldAllBe(r => ItemCatalog.Exists(r.Output));
    }

    [Test]
    public void OptionalProjectsStayOutOfPacingAndAreCostedFromItemValues()
    {
        List<BaseProject> optional = BaseProjects.All.Where(p => p.Optional).ToList();
        optional.Count.ShouldBeInRange(6, 60);
        foreach (BaseProject project in optional)
        {
            project.Cost.Keys.ShouldAllBe(id => ItemCatalog.Exists(id), project.Id);
            int value = project.Cost.Sum(c => ItemValues.Of(c.Key) * c.Value);
            value.ShouldBeInRange(15, 140, project.Id);
            (project.NeedsProject == null || BaseProjects.All.Any(p => p.Id == project.NeedsProject)).ShouldBeTrue(project.Id);
        }

        BaseProjects.All.Select(p => p.Id).Distinct().Count().ShouldBe(BaseProjects.All.Count);
    }

    [Test]
    public void ProjectGoodsAndGearFollowTheirRules()
    {
        ProjectGoods.Water(true, true).ShouldBeGreaterThan(ProjectGoods.Water(true, false));
        ProjectGoods.Water(false, true).ShouldBe(0f);
        ProjectGoods.Herbs(true).ShouldBeGreaterThan(0f);
        ProjectGoods.Herbs(false).ShouldBe(0f);
        ProjectGoods.ToolWallSave(true).ShouldBeGreaterThan(ProjectGoods.ToolWallSave(false));
        GearRules.SearchTime(id => id == "workgloves" ? 1 : 0).ShouldBeLessThan(1f);
        GearRules.SearchTime(_ => 0).ShouldBe(1f);
        GearRules.Noise(id => id == "boots" ? 1 : 0).ShouldBeLessThan(1f);
        GearRules.GasProtection(["gasmask", null]).ShouldBe(0.5f);
        GearRules.GasProtection(["hazmat"]).ShouldBe(0.5f);
        GearRules.GasProtection([null, "helmet"]).ShouldBe(0f);
        WorldEventPlan.StaminaMultiplier(WorldEventKind.Thunderstorm).ShouldBeLessThan(1f);
        (WorldEventPlan.StaminaMultiplier(WorldEventKind.Thunderstorm) * GearRules.WeatherRelief(WorldEventKind.Thunderstorm, id => id == "poncho" ? 1 : 0)).ShouldBe(1f, 0.001f);
        GearRules.WeatherRelief(WorldEventKind.Thunderstorm, _ => 0).ShouldBe(1f);
        GearRules.WeatherRelief(WorldEventKind.ColdSnap, id => id == "wintercoat" ? 1 : 0).ShouldBeGreaterThan(1f);
        GearRules.WeatherRelief(WorldEventKind.Fog, _ => 1).ShouldBe(1f);
        ItemCatalogExpanded.GearIds.ShouldAllBe(id => GearRules.IsGear(id));
    }

    [Test]
    public void TheNewEventsAreTimedWeatherOrOneOffsAndRoundTripTheirIds()
    {
        foreach (WorldEventKind kind in new[] { WorldEventKind.Fog, WorldEventKind.Heatwave, WorldEventKind.Thunderstorm })
        {
            WorldEventPlan.IsTimed(kind).ShouldBeTrue($"{kind}");
            WorldEventPlan.Duration(kind).ShouldBeGreaterThan(0f);
            WorldEventPlan.IsWeather(kind).ShouldBeTrue($"{kind}");
            WorldEventPlan.FromId(WorldEventPlan.Id(kind)).ShouldBe(kind);
        }

        WorldEventPlan.Rains(WorldEventKind.Thunderstorm).ShouldBeTrue();
        WorldEventPlan.Rains(WorldEventKind.Fog).ShouldBeFalse();
        WorldEventPlan.DetectMultiplier(WorldEventKind.Fog).ShouldBeLessThan(1f);
        WorldEventPlan.Gloom(WorldEventKind.Thunderstorm).ShouldBeGreaterThan(WorldEventPlan.Gloom(WorldEventKind.Fog));
        List<WorldEventKind> late = WorldEventPlan.Weights(3, District.Midtown, false).Select(w => w.Kind).ToList();
        late.ShouldContain(WorldEventKind.Airdrop);
        late.ShouldContain(WorldEventKind.Refugees);
        late.ShouldContain(WorldEventKind.Fog);
        WorldEventPlan.Weights(3, District.Midtown, true).Select(w => w.Kind).ShouldNotContain(WorldEventKind.Heatwave);
        WorldEventPlan.Weights(0, District.Midtown, false).Select(w => w.Kind).ShouldNotContain(WorldEventKind.Airdrop);
        ((byte)WorldEventKind.Fog).ShouldBe((byte)8);
        ((byte)WorldEventKind.Refugees).ShouldBe((byte)12);
    }

    [Test]
    public void AirdropsAndAbandonedBagsGiveDeterministicRealLoot()
    {
        for (int variant = 0; variant < 4; variant++)
        {
            List<(string Id, int Count)> drop = LootTable.Airdrop(new SeededRandom(7), District.Military, variant);
            drop.ShouldNotBeEmpty();
            drop.ShouldAllBe(s => ItemCatalog.Exists(s.Id) && s.Count > 0);
            LootTable.Airdrop(new SeededRandom(7), District.Military, variant).ShouldBe(drop);
            WorldEventPlan.AirdropName(variant).ShouldNotBeEmpty();
        }

        List<(string Id, int Count)> bag = LootTable.Belongings(new SeededRandom(3), District.Suburbs);
        bag.ShouldNotBeEmpty();
        bag.ShouldAllBe(s => ItemCatalog.Exists(s.Id) && s.Count > 0);
        LootTable.Belongings(new SeededRandom(3), District.Suburbs).ShouldBe(bag);
    }

    [Test]
    public void TheNewSoundsExistAndFootstepsFollowTheGround()
    {
        string[] names = ["step_concrete", "step_grass", "step_wood", "step_metal", "step_water", "birds_a", "birds_b", "crickets", "siren_far", "churchbell", "drip", "clank", "dog_far", "gust", "creak_a", "creak_b", "shot_sawedoff", "shot_smg", "fireburst", "smokepuff", "caltrops", "foghorn", "howl", "carhorn", "plane", "menu_open", "menu_close"];
        names.Length.ShouldBeGreaterThanOrEqualTo(20);
        names.ShouldAllBe(n => SoundBank.Has(n));
        AccentPlan.Step(ZoneKind.Room, AccessType.Street, District.Midtown).ShouldBe("step_wood");
        AccentPlan.Step(ZoneKind.Yard, AccessType.Street, District.Midtown).ShouldBe("step_grass");
        AccentPlan.Step(ZoneKind.Roof, AccessType.Street, District.Midtown).ShouldBe("step_metal");
        AccentPlan.Step(ZoneKind.Street, AccessType.Street, District.Suburbs).ShouldBe("step_grass");
        AccentPlan.Step(ZoneKind.Street, AccessType.Street, District.Downtown).ShouldBe("step_concrete");
        AccentPlan.Step(ZoneKind.Tunnel, AccessType.Sewer, District.Downtown).ShouldBe("step_water");
        AccentPlan.StepVolume(true, 1f).ShouldBeGreaterThan(AccentPlan.StepVolume(false, 1f));
        AccentPlan.StepVolume(false, 0.1f).ShouldBeGreaterThanOrEqualTo(0.04f);
        for (float roll = 0f; roll <= 1f; roll += 0.1f)
        {
            string? accent = AccentPlan.Accent(ZoneKind.Street, AccessType.Street, District.Suburbs, 7f, false, roll);
            accent.ShouldBe(AccentPlan.Accent(ZoneKind.Street, AccessType.Street, District.Suburbs, 7f, false, roll));
            if (accent != null)
            {
                SoundBank.Has(accent).ShouldBeTrue(accent);
            }
        }

        AccentPlan.NextAccent(0f).ShouldBe(AccentPlan.AccentMin);
        AccentPlan.NextAccent(1f).ShouldBe(AccentPlan.AccentMax);
    }

    [Test]
    public void ThrowablesAndCaltropsAreWiredIntoTheGadgets()
    {
        GadgetRules.ThrowKindOf("firecracker").ShouldBe(GadgetRules.ThrowFirecracker);
        GadgetRules.ThrowKindOf("flare").ShouldBe(GadgetRules.ThrowFlare);
        GadgetRules.ThrowKindOf("molotov").ShouldBe(GadgetRules.ThrowMolotov);
        GadgetRules.ThrowKindOf("smokebomb").ShouldBe(GadgetRules.ThrowSmoke);
        GadgetRules.ThrowKindOf("whistle").ShouldBe(-1);
        foreach (string id in new[] { "molotov", "smokebomb", "caltrops" })
        {
            GadgetRules.IsBagGadget(id).ShouldBeTrue(id);
        }

        TrapRules.KindOf("caltrops").ShouldBe(TrapKind.Caltrops);
        TrapRules.ItemOf(TrapKind.Caltrops).ShouldBe("caltrops");
        TrapRules.EffectOf(TrapKind.Caltrops).Damage.ShouldBeGreaterThan(0f);
        TrapRules.EffectOf(TrapKind.Caltrops).RootSeconds.ShouldBeGreaterThan(0f);
        TrapRules.EffectOf(TrapKind.Caltrops).Damage.ShouldBeLessThan(TrapRules.EffectOf(TrapKind.Bear).Damage);
        TrapArt.Get(TrapKind.Caltrops, false).GetWidth().ShouldBe(TrapArt.Width);
        TrapArt.Get(TrapKind.Caltrops, true).ShouldNotBeSameAs(TrapArt.Get(TrapKind.Caltrops, false));
    }

    [Test]
    public void TheNewPerksAndGearChangeTheNumbers()
    {
        SkillRules.WearSaved(2).ShouldBe(0f);
        SkillRules.WearSaved(3).ShouldBeGreaterThan(0f);
        SkillRules.SicknessFactor(3).ShouldBeLessThan(SkillRules.SicknessFactor(2));
        SkillRules.SearchTime(3).ShouldBeLessThan(SkillRules.SearchTime(2));
        SkillRules.ExtraItemChance(8).ShouldBeGreaterThan(SkillRules.ExtraItemChance(7));
        SkillRules.MeleeDamage(8).ShouldBeGreaterThan(SkillRules.MeleeDamage(7) + 0.04f);
        SkillRules.HideDistance(8).ShouldBeLessThan(SkillRules.HideDistance(7));
        SkillRules.DamageOverTime(8).ShouldBeLessThan(SkillRules.DamageOverTime(7));
        SkillRules.SaveChance(8).ShouldBeGreaterThan(SkillRules.SaveChance(7));
        LockRules.CanForceWith("pickaxe").ShouldBeTrue();
        LockRules.CanForceWith("rebarclub").ShouldBeTrue();
        IllnessRules.Cures("herbalsalve").ShouldBeTrue();
        RangedRules.All.Where(s => s.Silent).Select(s => s.Id).ShouldBe(["crossbow", "pistolcrossbow", "bow", "compoundbow", "slingshot"], true);
        RangedRules.All.First(s => s.Id == "sawedoff").Pellets.ShouldBeGreaterThan(1);
        RangedRules.All.First(s => s.Id == "smg").Cooldown.ShouldBeLessThan(RangedRules.All.First(s => s.Id == "pistol").Cooldown);
    }

    [Test]
    public void SevenMoreEncounterKindsExistAndStandInTheSharedCities()
    {
        Enum.GetValues<EncounterKind>().Length.ShouldBeGreaterThanOrEqualTo(82);
        EncounterPlanner.Plan(TestCities.Get(4)).Select(p => $"{p.Key}{p.Kind}").ShouldBe(EncounterPlanner.Plan(TestCities.Get(4)).Select(p => $"{p.Key}{p.Kind}"));
        foreach (EncounterKind kind in new[] { EncounterKind.Courier, EncounterKind.HunterCamp, EncounterKind.Checkpoint, EncounterKind.StuckSurvivor, EncounterKind.Campfire, EncounterKind.Graffiti, EncounterKind.Shopkeeper })
        {
            IEncounter rules = EncounterRegistry.Of(kind);
            rules.Kind.ShouldBe(kind);
            Enum.GetValues<District>().Any(d => rules.Weight(d) > 0f).ShouldBeTrue($"{kind}");
            EncounterPlan plan = PlanOf(kind);
            plan.Spots.ShouldNotBeEmpty();
        }
    }

    [Test]
    public void TheCourierTheCampTheGraffitiAndTheCampfireGiveWhatTheyPromise()
    {
        EncounterPlan courier = PlanOf(EncounterKind.Courier);
        EncounterRegistry.Of(EncounterKind.Courier).Interact(courier, new EncounterState(courier, []), Who(courier))!.Step.ShouldBe("take");
        HashSet<string> keys = [];
        Host host = new(keys);
        EncounterRegistry.Of(EncounterKind.Courier).Act(host, courier, new EncounterState(courier, keys), 1, "take").ShouldBeTrue();
        host.Gave.ShouldContain(g => g.Id == "mapfragment");
        EncounterRegistry.Of(EncounterKind.Courier).Interact(courier, new EncounterState(courier, keys), Who(courier)).ShouldBeNull();
        EncounterRegistry.Of(EncounterKind.Courier).Act(host, courier, new EncounterState(courier, keys), 1, "take").ShouldBeFalse();

        EncounterPlan camp = PlanOf(EncounterKind.HunterCamp);
        keys = [];
        host = new Host(keys);
        EncounterRegistry.Of(EncounterKind.HunterCamp).Act(host, camp, new EncounterState(camp, keys), 1, "take").ShouldBeTrue();
        host.Gave.ShouldContain(g => g.Id == "jerky");
        host.Gave.ShouldAllBe(g => ItemCatalog.Exists(g.Id));

        EncounterPlan wall = PlanOf(EncounterKind.Graffiti);
        keys = [];
        host = new Host(keys);
        EncounterRegistry.Of(EncounterKind.Graffiti).Act(host, wall, new EncounterState(wall, keys), 2, "take").ShouldBeTrue();
        host.Revealed.ShouldBe([2]);

        EncounterPlan fire = PlanOf(EncounterKind.Campfire);
        IEncounter campfire = EncounterRegistry.Of(EncounterKind.Campfire);
        campfire.Interact(fire, new EncounterState(fire, []), Who(fire))!.Step.ShouldBeEmpty();
        EncounterAction offer = campfire.Interact(fire, new EncounterState(fire, []), Who(fire, new Dictionary<string, int> { ["beans"] = 1 }))!;
        offer.Step.ShouldBe("take");
        offer.PayItem.ShouldBe("beans");
        keys = [];
        host = new Host(keys);
        campfire.Act(host, fire, new EncounterState(fire, keys), 1, "take").ShouldBeTrue();
        host.Revealed.ShouldBe([1]);
        host.Morales.ShouldBe(1);
    }

    [Test]
    public void TheCheckpointNeedsALockpickOrAPryToolAndTheStuckSurvivorDrawsZombies()
    {
        EncounterPlan plan = PlanOf(EncounterKind.Checkpoint);
        IEncounter rules = EncounterRegistry.Of(EncounterKind.Checkpoint);
        EncounterState state = new(plan, []);
        rules.Interact(plan, state, Who(plan))!.Step.ShouldBeEmpty();
        rules.Interact(plan, state, Who(plan, new Dictionary<string, int> { ["lockpick"] = 1 }))!.Step.ShouldBe("pick");
        rules.Interact(plan, state, Who(plan, held: "crowbar"))!.Step.ShouldBe("force");
        HashSet<string> keys = [];
        Host host = new(keys);
        rules.Act(host, plan, new EncounterState(plan, keys), 1, "pick").ShouldBeTrue();
        host.Gave.Count.ShouldBeGreaterThan(1);
        host.Zombies.ShouldBe(0);
        keys = [];
        host = new Host(keys);
        rules.Act(host, plan, new EncounterState(plan, keys), 1, "force").ShouldBeTrue();
        host.Zombies.ShouldBeGreaterThan(0);

        EncounterPlan car = PlanOf(EncounterKind.StuckSurvivor);
        keys = [];
        host = new Host(keys);
        EncounterRegistry.Of(EncounterKind.StuckSurvivor).Act(host, car, new EncounterState(car, keys), 1, "take").ShouldBeTrue();
        host.Zombies.ShouldBeGreaterThanOrEqualTo(2);
        host.Gave.ShouldNotBeEmpty();
        EncounterRegistry.Of(EncounterKind.StuckSurvivor).Draw(car, new EncounterState(car, keys)).Figures.ShouldBeEmpty();
    }

    [Test]
    public void TheShopkeeperSwapsOneThingForAnotherAndEveryOfferIsReal()
    {
        EncounterPlan plan = PlanOf(EncounterKind.Shopkeeper);
        (string pay, int payCount, string get, int getCount) = ShopkeeperEncounter.OfferOf(plan);
        ItemCatalog.Exists(pay).ShouldBeTrue();
        ItemCatalog.Exists(get).ShouldBeTrue();
        IEncounter rules = EncounterRegistry.Of(EncounterKind.Shopkeeper);
        rules.Interact(plan, new EncounterState(plan, []), Who(plan))!.Step.ShouldBeEmpty();
        EncounterAction action = rules.Interact(plan, new EncounterState(plan, []), Who(plan, new Dictionary<string, int> { [pay] = payCount }))!;
        action.PayItem.ShouldBe(pay);
        action.PayCount.ShouldBe(payCount);
        HashSet<string> keys = [];
        Host host = new(keys);
        rules.Act(host, plan, new EncounterState(plan, keys), 1, "take").ShouldBeTrue();
        host.Gave.ShouldBe([(get, getCount)]);
    }

    private sealed class Host(HashSet<string> keys) : IEncounterHost
    {
        public int Group { get; init; } = 2;

        public List<(string Id, int Count)> Gave { get; } = [];

        public List<int> Revealed { get; } = [];

        public int Morales { get; private set; }

        public int Zombies { get; private set; }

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
            => Zombies += count;

        public void SpawnRaiders(int zone, IReadOnlyList<Vector2> at)
        {
        }

        public void PlaceStash(int zone, Vector2 around, int seed)
        {
        }

        public void Reveal(int peer, int zone, Vector2 from)
            => Revealed.Add(peer);

        public void Morale()
            => Morales++;

        public bool PlayerNear(int zone, Vector2 position, float radius)
            => false;
    }
}
