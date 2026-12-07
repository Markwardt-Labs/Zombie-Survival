namespace Markwardt.ZombieSurvival;

public class SpecialistTests(Node testScene) : TestClass(testScene)
{
    private static readonly int[] seeds = [1, 7, 42, 12345, 99999];

    private static SurvivorEncounter Meet(int id, Specialist? specialist = null, string? name = null)
        => new()
        {
            Id = id,
            Building = specialist == null ? -1 : id % 1000,
            Specialist = specialist,
            Zone = 0,
            Position = Vector2.Zero,
            Name = name ?? $"Person{id}",
            Trade = SurvivorTrade.Scout,
            Personality = "Quiet.",
            Look = new SurvivorLook(),
            Cost = [],
        };

    private static SurvivorEncounter Expert(Specialist specialist)
        => Meet(SpecialistCatalog.IdOf(specialist), specialist, SpecialistCatalog.Names(specialist)[0]);

    private static (SurvivorRoster Roster, CampaignState Campaign) Make(params SourceKind[] connected)
    {
        Dictionary<SourceKind, int> sites = [];
        List<Vector2> points = [new Vector2(0, 0)];
        foreach (SourceKind kind in connected)
        {
            sites[kind] = points.Count;
            points.Add(new Vector2(100f * points.Count, 0));
        }

        CampaignState campaign = new(sites, id => points[id]);
        campaign.SetBase(0);
        return (new SurvivorRoster(campaign), campaign);
    }

    private static string Describe(IEnumerable<SurvivorEncounter> encounters)
        => string.Join(";", encounters.Select(e => $"{e.Id}/{e.Building}/{e.Specialist}/{e.Name}/{e.Zone}/{e.Position}/{e.Look.Encode()}/{SurvivorCost.Describe(e.Cost)}/{e.Personality}"));

    [Test]
    public void OneOfEachKindIsPlannedInFourDifferentBuildingsOfTheOpenDistricts()
    {
        District[] allowed = [District.Suburbs, District.Midtown, District.Downtown];
        foreach (int seed in seeds)
        {
            CityMap city = CityMap.Generate(seed);
            List<SurvivorEncounter> plan = SpecialistPlanner.Plan(city.Buildings, city.Zones, seed, city.DistrictOf);
            plan.Select(e => e.Specialist).ShouldBe(Enum.GetValues<Specialist>().Select(s => (Specialist?)s));
            plan.Select(e => e.Building).Distinct().Count().ShouldBe(4);
            foreach (SurvivorEncounter encounter in plan)
            {
                encounter.Id.ShouldBe(SpecialistCatalog.IdOf(encounter.Specialist!.Value));
                SpecialistCatalog.IsSpecialistId(encounter.Id).ShouldBeTrue();
                BuildingInfo building = city.Buildings[encounter.Building];
                building.IsManor.ShouldBeFalse();
                allowed.ShouldContain(city.DistrictOf(building.Street));
                ZoneInfo zone = city.Zones[encounter.Zone];
                zone.IsRoom.ShouldBeTrue();
                zone.BuildingId.ShouldBe(encounter.Building);
                zone.CanStand(encounter.Position).ShouldBeTrue();
                encounter.Home.ShouldBe(encounter.Building);
                SpecialistCatalog.Names(encounter.Specialist.Value).ShouldContain(encounter.Name);
                SpecialistCatalog.Personalities(encounter.Specialist.Value).ShouldContain(encounter.Personality);
                encounter.Look.Accessory.ShouldBe(SpecialistCatalog.Accessory(encounter.Specialist.Value));
            }
        }
    }

    [Test]
    public void ThePlanIsDeterministicDiffersBetweenSeedsAndKeepsClearOfTheRegularSurvivors()
    {
        CityMap city = CityMap.Generate(42);
        string first = Describe(SpecialistPlanner.Plan(city.Buildings, city.Zones, 42, city.DistrictOf));
        Describe(SpecialistPlanner.Plan(city.Buildings, city.Zones, 42, city.DistrictOf)).ShouldBe(first);
        first.ShouldNotBeEmpty();
        CityMap other = CityMap.Generate(43);
        Describe(SpecialistPlanner.Plan(other.Buildings, other.Zones, 43, other.DistrictOf)).ShouldNotBe(first);
        HashSet<int> regular = SurvivorPlanner.Plan(city.Buildings, city.Zones, 42).Select(e => e.Id).ToHashSet();
        SpecialistPlanner.Plan(city.Buildings, city.Zones, 42, city.DistrictOf, regular).Select(e => e.Building).ShouldAllBe(b => !regular.Contains(b));
    }

    [Test]
    public void SpecialistsCostTwoOrThreeItemsAndSometimesAMedkitOrAdrenaline()
    {
        List<SurvivorEncounter> all = [];
        foreach (int seed in seeds.Concat(Enumerable.Range(200, 20)))
        {
            CityMap city = CityMap.Generate(seed);
            all.AddRange(SpecialistPlanner.Plan(city.Buildings, city.Zones, seed, city.DistrictOf));
        }

        all.All(e => e.Cost.Count == 2 && e.Cost.Sum(c => c.Count) is 2 or 3 && ItemCatalog.Exists(e.Cost[0].Item) && ItemCatalog.Exists(e.Cost[1].Item)).ShouldBeTrue();
        all.Count(e => e.Cost.Any(c => c.Item is "medkit" or "adrenaline")).ShouldBeGreaterThan(0);
        all.Count(e => e.Cost.All(c => c.Item is not ("medkit" or "adrenaline"))).ShouldBeGreaterThan(0);
        all.All(e => e.Cost.Count(c => c.Item is "medkit" or "adrenaline") <= 1).ShouldBeTrue();
    }

    [Test]
    public void SpecialistsAreOnlyFoundOnceTheCommunicationsSourceIsConnected()
    {
        (_, CampaignState closed) = Make();
        closed.SpecialistsKnown().ShouldBeFalse();
        (_, CampaignState open) = Make(SourceKind.Communications);
        open.SpecialistsKnown().ShouldBeTrue();
        float far = CampaignState.BaseRange + 200f;
        CampaignState distant = new(new Dictionary<SourceKind, int> { [SourceKind.Communications] = 1 }, id => new Vector2(id * far, 0));
        distant.SetBase(0);
        distant.SpecialistsKnown().ShouldBeFalse();
    }

    [Test]
    public void SpecialistsDoNotCountAgainstTheCapacityButEatAndLeaveLikeOthers()
    {
        (SurvivorRoster roster, _) = Make();
        roster.Add(Meet(1)).ShouldBeTrue();
        roster.Add(Meet(2)).ShouldBeTrue();
        roster.IsFull.ShouldBeTrue();
        roster.Add(Meet(3)).ShouldBeFalse();
        foreach (Specialist kind in Enum.GetValues<Specialist>())
        {
            roster.Add(Expert(kind)).ShouldBeTrue();
        }

        roster.Count.ShouldBe(6);
        roster.RegularCount.ShouldBe(2);
        roster.SpecialistCount.ShouldBe(4);
        roster.IsFull.ShouldBeTrue();
        roster.Add(Expert(Specialist.Scout)).ShouldBeFalse();
        MealResult meal = roster.Feed(new Dictionary<string, int> { ["beans"] = 3 });
        meal.Eaten.ShouldBe(new Dictionary<string, int> { ["beans"] = 3 });
        meal.Hungry.ShouldBeEmpty();
        Dictionary<string, int> none = [];
        roster.Feed(none).Hungry.Count.ShouldBe(6);
        roster.Feed(none).Hungry.Count.ShouldBe(6);
        roster.Feed(none).Left.Count.ShouldBe(6);
        roster.HasSpecialist(Specialist.Scientist).ShouldBeFalse();
        roster.Add(Expert(Specialist.Scientist)).ShouldBeFalse();
    }

    [Test]
    public void ASpecialistHasAFixedJobAndTheirKindIsKnown()
    {
        (SurvivorRoster roster, _) = Make(SourceKind.Food);
        roster.HasSpecialist(Specialist.Engineer).ShouldBeFalse();
        roster.Add(Expert(Specialist.Engineer));
        roster.HasSpecialist(Specialist.Engineer).ShouldBeTrue();
        roster.HasSpecialist(Specialist.Scientist).ShouldBeFalse();
        SurvivorMember member = roster.Find(SpecialistCatalog.IdOf(Specialist.Engineer))!;
        roster.TrySetRole(member.Id, SurvivorRole.Guard).ShouldBeFalse();
        roster.NextRole(member).ShouldBe(SurvivorRole.Idle);
        roster.IsWorking(member).ShouldBeTrue();
        roster.GuardStrength.ShouldBe(0);
        roster.Remove(member.Id).ShouldBeTrue();
        roster.HasSpecialist(Specialist.Engineer).ShouldBeFalse();
        roster.HasRecruited(member.Id).ShouldBeTrue();
        roster.Add(Expert(Specialist.Engineer)).ShouldBeFalse();
    }

    [Test]
    public void AnEngineerSpecialistCountsAsEngineerLevelTwoAndStacksWithWorkers()
    {
        (SurvivorRoster roster, _) = Make(SourceKind.Parts);
        roster.EngineerLevel.ShouldBe(0);
        roster.Add(Expert(Specialist.Engineer));
        roster.EngineerLevel.ShouldBe(2);
        roster.Add(Meet(1, null));
        roster.TrySetRole(1, SurvivorRole.Engineer).ShouldBeTrue();
        roster.EngineerLevel.ShouldBe(3);
    }

    [Test]
    public void TheInfirmaryDoublesTheMedics()
    {
        (SurvivorRoster roster, CampaignState campaign) = Make(SourceKind.Medicine);
        roster.Add(Meet(1));
        roster.TrySetRole(1, SurvivorRole.Medic).ShouldBeTrue();
        roster.MedicHealing.ShouldBe(1f);
        campaign.AddProject(BaseProjects.Infirmary);
        roster.MedicHealing.ShouldBe(2f);
    }

    [Test]
    public void SpecialistsRoundTripThroughJsonAsText()
    {
        (SurvivorRoster roster, _) = Make();
        roster.Add(Expert(Specialist.Demolitions));
        roster.Add(Meet(5));
        string json = JsonSerializer.Serialize(roster.ToData());
        json.ShouldContain("\"Demolitions\"");
        (SurvivorRoster loaded, _) = Make();
        loaded.Load(JsonSerializer.Deserialize<SurvivorData>(json)!);
        loaded.Count.ShouldBe(2);
        loaded.RegularCount.ShouldBe(1);
        loaded.HasSpecialist(Specialist.Demolitions).ShouldBeTrue();
        loaded.Find(5)!.Specialist.ShouldBeNull();
        loaded.HasRecruited(SpecialistCatalog.IdOf(Specialist.Demolitions)).ShouldBeTrue();
    }

    [Test]
    public void ProjectsReportTheSpecialistAndProjectTheyStillNeed()
    {
        CampaignState campaign = new(new Dictionary<SourceKind, int> { [SourceKind.Labs] = 0, [SourceKind.Parts] = 0, [SourceKind.HeavyIndustry] = 0 }, id => new Vector2(id * 100f, 0));
        campaign.SetBase(0);
        Dictionary<string, int> rich = ItemCatalog.All.ToDictionary(i => i.Id, _ => 99);
        BaseProject lab = BaseProjects.Find(BaseProjects.Laboratory)!;
        BaseProject handcar = BaseProjects.Find(BaseProjects.Handcar)!;
        BaseProject boatyard = BaseProjects.Find(BaseProjects.Boatyard)!;
        lab.NeedsSpecialist.ShouldBe(Specialist.Scientist);
        handcar.NeedsSpecialist.ShouldBe(Specialist.Engineer);
        campaign.ProjectBlocker(lab, rich, _ => false).ShouldBe("Needs a scientist");
        campaign.ProjectBlocker(handcar, rich, s => s == Specialist.Scientist).ShouldBe("Needs an engineer");
        campaign.ProjectBlocker(lab, rich).ShouldBe("Needs a scientist");
        campaign.ProjectBlocker(lab, rich, s => s == Specialist.Scientist).ShouldBeNull();
        campaign.ProjectBlocker(handcar, rich, s => s == Specialist.Engineer).ShouldBeNull();
        campaign.ProjectBlocker(boatyard, rich, _ => true).ShouldBe("Build the Foundry first");
        campaign.AddProject(BaseProjects.Foundry);
        campaign.ProjectBlocker(boatyard, rich, _ => true).ShouldBeNull();
        campaign.ProjectBlocker(boatyard, new Dictionary<string, int>(), _ => true).ShouldBe("Not enough in the storage");
        SpecialistCatalog.Needs(Specialist.Demolitions).ShouldBe("Needs a demolitions expert");
        SpecialistCatalog.Needs(Specialist.Scout).ShouldBe("Needs a scout");
    }

    [Test]
    public void TheGroupThreeToFiveProjectsHaveTheirSourcesDefenseAndThreat()
    {
        (string Id, SourceKind Source, int Defense, int Threat)[] expected =
        [
            (BaseProjects.ElectricFence, SourceKind.Power, 4, 1),
            (BaseProjects.Turret, SourceKind.Power, 5, 2),
            (BaseProjects.HeavyArmory, SourceKind.HeavyWeapons, 6, 3),
            (BaseProjects.BeaconTower, SourceKind.HeavyConstruction, 0, 4),
            (BaseProjects.SirenArray, SourceKind.AlarmHardware, 0, 4),
            (BaseProjects.BeaconLink, SourceKind.BeaconPower, 0, 4),
        ];
        foreach ((string id, SourceKind source, int defense, int threat) in expected)
        {
            BaseProject project = BaseProjects.Find(id)!;
            (project.Requires, project.Defense, project.Threat).ShouldBe((source, defense, threat));
        }

        BaseProjects.Find(BaseProjects.Generator)!.Requires.ShouldBe(SourceKind.Power);
        BaseProjects.Find(BaseProjects.Infirmary)!.Requires.ShouldBe(SourceKind.Medicine);
        BaseProjects.Find(BaseProjects.RadioRoom)!.Requires.ShouldBe(SourceKind.Communications);
        BaseProjects.Find(BaseProjects.Laboratory)!.Requires.ShouldBe(SourceKind.Labs);
        BaseProjects.Find(BaseProjects.Foundry)!.Requires.ShouldBe(SourceKind.HeavyIndustry);
        BaseProjects.Find(BaseProjects.Handcar)!.Requires.ShouldBe(SourceKind.Parts);
        BaseProjects.Find(BaseProjects.Boatyard)!.Requires.ShouldBe(SourceKind.HeavyIndustry);
        BaseProjects.Find(BaseProjects.BeaconTower)!.Cost.Values.Sum().ShouldBeGreaterThan(50);
        BaseProjects.PowerCount([BaseProjects.Generator, BaseProjects.Turret, BaseProjects.Kitchen]).ShouldBe(2);
        BaseProjects.HeavyCount([BaseProjects.Foundry, BaseProjects.Handcar]).ShouldBe(2);
        BaseProjects.BeaconCount([BaseProjects.SirenArray, BaseProjects.Palisade]).ShouldBe(1);
    }

    [Test]
    public void EveryPowerHasItsNumbersAndNoDownside()
    {
        ZombiePowers.All.Count.ShouldBe(8);
        ZombiePowers.All.Select(d => d.Power).Distinct().Count().ShouldBe(8);
        foreach (ZombiePowerDef def in ZombiePowers.All)
        {
            def.Cost.Keys.ShouldAllBe(id => ItemCatalog.Exists(id));
            def.Seconds.ShouldBeGreaterThan(0f);
            def.Name.ShouldNotContain("\u2014");
            def.Description.ShouldNotContain("\u2014");
        }

        IReadOnlySet<ZombiePower> none = new HashSet<ZombiePower>();
        (ZombiePowers.Health(none), ZombiePowers.Stamina(none), ZombiePowers.Noise(none), ZombiePowers.Damage(none)).ShouldBe((1f, 1f, 1f, 1f));
        (ZombiePowers.Detect(none), ZombiePowers.Search(none), ZombiePowers.Heal(none), ZombiePowers.Reach(none)).ShouldBe((1f, 1f, 1f, 0f));
        IReadOnlySet<ZombiePower> all = Enum.GetValues<ZombiePower>().ToHashSet();
        ZombiePowers.Health(all).ShouldBe(1.15f);
        ZombiePowers.Stamina(all).ShouldBeGreaterThan(1f);
        ZombiePowers.Noise(all).ShouldBeLessThan(1f);
        ZombiePowers.Damage(all).ShouldBe(1.1f, 0.0001f);
        ZombiePowers.Detect(all).ShouldBe(0.75f);
        ZombiePowers.Search(all).ShouldBeLessThan(1f);
        ZombiePowers.Heal(all).ShouldBe(1.2f);
        ZombiePowers.Reach(all).ShouldBe(8f);
    }

    [Test]
    public void ResearchNeedsTheLaboratoryAScientistAndPaymentThenGivesTheEffect()
    {
        CampaignState campaign = new(new Dictionary<SourceKind, int>(), id => new Vector2(id * 100f, 0));
        Dictionary<string, int> rich = ItemCatalog.All.ToDictionary(i => i.Id, _ => 99);
        campaign.ResearchBlocker(ZombiePower.ThickSkin, rich, _ => true).ShouldBe("Pick a base first");
        campaign.SetBase(0);
        campaign.ResearchBlocker(ZombiePower.ThickSkin, rich, _ => true).ShouldBe("Build the Laboratory first");
        campaign.AddProject(BaseProjects.Laboratory);
        campaign.ResearchBlocker(ZombiePower.ThickSkin, rich, _ => false).ShouldBe("Needs a scientist");
        campaign.ResearchBlocker(ZombiePower.ThickSkin, new Dictionary<string, int>(), _ => true).ShouldBe("Not enough in the storage");
        campaign.ResearchBlocker(ZombiePower.ThickSkin, rich, _ => true).ShouldBeNull();
        campaign.HealthMultiplier.ShouldBe(1f);
        campaign.StartResearch(ZombiePower.ThickSkin).ShouldBeTrue();
        campaign.StartResearch(ZombiePower.KeenEyes).ShouldBeFalse();
        campaign.ResearchBlocker(ZombiePower.KeenEyes, rich, _ => true).ShouldBe("Already researching Thick Skin");
        campaign.HealthMultiplier.ShouldBe(1f);
        campaign.ResearchProgress = 50f;
        campaign.FinishResearch().ShouldBe(ZombiePower.ThickSkin);
        campaign.Researching.ShouldBeNull();
        campaign.ResearchProgress.ShouldBe(0f);
        campaign.HealthMultiplier.ShouldBe(1.15f);
        campaign.ResearchBlocker(ZombiePower.ThickSkin, rich, _ => true).ShouldBe("Already researched");
        campaign.FinishResearch().ShouldBeNull();
        campaign.StartResearch(ZombiePower.ThickSkin).ShouldBeFalse();
        campaign.StartResearch(ZombiePower.StrongArms).ShouldBeTrue();
        campaign.FinishResearch();
        campaign.DamageMultiplier.ShouldBe(1.1f, 0.0001f);
        campaign.Powers.Count.ShouldBe(2);
    }

    [Test]
    public void ResearchStateSurvivesASaveAndASyncAndBadNamesAreDropped()
    {
        CampaignState campaign = new(new Dictionary<SourceKind, int>(), id => new Vector2(id * 100f, 0));
        campaign.SetBase(0);
        campaign.StartResearch(ZombiePower.QuickHands);
        campaign.FinishResearch();
        campaign.StartResearch(ZombiePower.KeenEyes);
        campaign.ResearchProgress = 33f;
        string json = JsonSerializer.Serialize(campaign.ToData());
        CampaignState loaded = new(new Dictionary<SourceKind, int>(), id => new Vector2(id * 100f, 0));
        loaded.Load(JsonSerializer.Deserialize<CampaignData>(json)!, 4);
        loaded.Powers.ShouldBe([ZombiePower.QuickHands]);
        loaded.Researching.ShouldBe(ZombiePower.KeenEyes);
        loaded.ResearchProgress.ShouldBe(33f);
        loaded.SearchMultiplier.ShouldBeLessThan(1f);
        loaded.Load(new CampaignData { Powers = ["Bogus", "ThickSkin"], Researching = "ThickSkin", ResearchProgress = 9f }, 4);
        loaded.Powers.ShouldBe([ZombiePower.ThickSkin]);
        loaded.Researching.ShouldBeNull();
        loaded.ResearchProgress.ShouldBe(0f);
    }

    [Test]
    public void ArmorInTheBagStopsDamageButTheBestPieceCountsAndItNeverExceedsAQuarter()
    {
        ItemCatalogHeavy.Reduction([null, null]).ShouldBe(0f);
        ItemCatalogHeavy.Reduction([ItemStack.Create("bandage")]).ShouldBe(0f);
        ItemCatalogHeavy.Reduction([ItemStack.Create("bodyarmor")]).ShouldBe(0.15f);
        ItemCatalogHeavy.Reduction([ItemStack.Create("bodyarmor"), ItemStack.Create("riotgear")]).ShouldBe(0.2f);
        ItemCatalogHeavy.Reduction([ItemStack.Create("steelplate"), ItemStack.Create("riotgear"), null]).ShouldBe(0.25f);
        ItemCatalog.Get("steelplate").DamageReduction.ShouldBe(0.25f);
        ItemCatalog.All.ShouldAllBe(i => i.DamageReduction <= ItemCatalogHeavy.MaxReduction);
    }

    [Test]
    public void TheChainsawIsALoudStrongTwoHandedWeaponAndTheHeavyItemsExist()
    {
        ItemDef saw = ItemCatalog.Get("chainsaw");
        saw.IsWeapon.ShouldBeTrue();
        saw.Style.ShouldBe(WeaponStyle.FireAxe);
        saw.Loudness.ShouldBeGreaterThan(240f);
        saw.Damage.ShouldBeGreaterThan(ItemCatalog.Get("axe").Damage);
        ItemCatalog.Get("bat").Loudness.ShouldBe(0f);
        ItemCatalogHeavy.All.Count.ShouldBeInRange(6, 10);
        ItemCatalogHeavy.All.ShouldAllBe(i => ItemCatalog.Exists(i.Id));
    }

    [Test]
    public void HeavyRecipesNeedTheirProjectsAndTheEngineerSpecialistHelps()
    {
        CampaignState campaign = new(new Dictionary<SourceKind, int>(), id => new Vector2(id * 100f, 0));
        campaign.SetBase(0);
        Recipe chainsaw = Recipes.Find("chainsaw")!;
        Recipes.Blocker(chainsaw, campaign, 2, _ => 9).ShouldBe("Needs the Heavy Armory");
        campaign.AddProject(BaseProjects.HeavyArmory);
        Recipes.Blocker(chainsaw, campaign, 0, _ => 9).ShouldBe("Needs an engineer working at the base");
        Recipes.Blocker(chainsaw, campaign, SpecialistCatalog.EngineerLevel, _ => 9).ShouldBeNull();
        Recipes.Find("steelplate")!.Station.ShouldBe(BaseProjects.Foundry);
        Recipes.Find("riotgear")!.Station.ShouldBe(BaseProjects.HeavyArmory);
        Recipes.Find("turretkit")!.Engineers.ShouldBe(2);
    }

    [Test]
    public void TheNewObjectivesFillTheTopTiersAndAreMeasuredByRealCounters()
    {
        List<Objective> upper = Objectives.All.Where(o => o.Tier is 5 or 6).ToList();
        upper.Count.ShouldBeGreaterThanOrEqualTo(14);
        upper.Select(o => o.Tier).Distinct().Order().ShouldBe([5, 6]);
        upper.ShouldAllBe(o => o.Target > 0 && o.Reward.Count > 0);
        HashSet<string> done = Objectives.All.Where(o => o.Tier <= 4).Select(o => o.Id).ToHashSet();
        Objectives.OpenTier(done).ShouldBe(5);
        foreach (Objective objective in Objectives.All.Where(o => o.Tier == 5))
        {
            done.Add(objective.Id);
        }

        Objectives.OpenTier(done).ShouldBe(6);
        Dictionary<ObjectiveStat, int> stats = new() { [ObjectiveStat.Specialists] = 1, [ObjectiveStat.Powers] = 4 };
        HashSet<string> tierFive = Objectives.All.Where(o => o.Tier <= 4).Select(o => o.Id).ToHashSet();
        Objectives.Met(tierFive, stats).Select(o => o.Id).ShouldBe(["spec1", "research1"], ignoreOrder: true);
        Objectives.Met(done, stats).Select(o => o.Id).ShouldBe(["research4"]);
        stats[ObjectiveStat.Powers] = 8;
        Objectives.Met(done, stats).Select(o => o.Id).ShouldBe(["research4", "research8"], ignoreOrder: true);
    }

    [Test]
    public void AccessoriesAreStoredWithTheLookButPlainLooksKeepTheirOldText()
    {
        SurvivorLook plain = new() { Shirt = 3, Female = true };
        plain.Encode().Split(',').Length.ShouldBe(7);
        SurvivorLook worn = plain with { Accessory = 2 };
        worn.Encode().ShouldEndWith(",2");
        SurvivorLook.Decode(worn.Encode()).Accessory.ShouldBe(2);
        SurvivorLook.Decode(plain.Encode()).Accessory.ShouldBe(0);
        SurvivorLook.Decode(worn.Encode()).ShouldBe(worn.Normalized());
        ArtLibrary.Survivor(worn, WeaponStyle.None).ShouldNotBeSameAs(ArtLibrary.Survivor(plain, WeaponStyle.None));
        foreach (Specialist kind in Enum.GetValues<Specialist>())
        {
            SurvivorLook look = SpecialistCatalog.Look(kind, SeededRandom.From(5, (int)kind));
            look.Accessory.ShouldBeInRange(1, 4);
            look.Headwear.ShouldBe(0);
        }

        Enum.GetValues<Specialist>().Select(SpecialistCatalog.Accessory).Distinct().Count().ShouldBe(4);
    }
}
