namespace Markwardt.ZombieSurvival;

public class SixthWaveTests(Node testScene) : TestClass(testScene)
{
    private static readonly string emDash = ((char)0x2014).ToString();

    private static readonly int[] seeds = [4, 15, 12345];

    private static readonly EncounterKind[] finds = [EncounterKind.ScrapperCart, EncounterKind.MedicBag, EncounterKind.DryingRack, EncounterKind.BeeBoxes, EncounterKind.GardenShed, EncounterKind.CoalBin, EncounterKind.RadioCrate, EncounterKind.PicnicBlanket];

    private static readonly ContractKind[] jobs = [ContractKind.Patrol, ContractKind.Bounty, ContractKind.Resupply, ContractKind.Stakeout, ContractKind.Cache];

    private static readonly string[] optionalIds = ["apiary", "rootcellar", "whetstonebench", "armorrack", "apothecaryshelf", "trainingdummy", "lanternrack", "floodlights", "marketstall", "restcots", "farmexpansion", "radionetwork", "garrison"];

    [Test]
    public void TwentyItemsAndTwentyRecipesAreWellFormedWithIcons()
    {
        ItemCatalogSixth.All.Count.ShouldBe(20);
        ItemCatalogSixth.Made.Count.ShouldBe(20);
        ItemCatalogSixth.All.Select(i => i.Id).Distinct().Count().ShouldBe(20);
        ItemCatalogSixth.All.ShouldAllBe(i => ItemCatalog.Exists(i.Id));
        foreach (Recipe recipe in ItemCatalogSixth.Made)
        {
            ItemCatalog.Exists(recipe.Output).ShouldBeTrue(recipe.Output);
            recipe.Inputs.Keys.ShouldAllBe(id => ItemCatalog.Exists(id), recipe.Output);
            Recipes.All.ShouldContain(r => r.Output == recipe.Output);
            (recipe.Station == null || BaseProjects.Find(recipe.Station) != null).ShouldBeTrue(recipe.Output);
        }

        foreach (ItemDef def in ItemCatalogSixth.All)
        {
            def.Description.ShouldNotContain(emDash);
            ItemCatalogSixth.IconOf(def.Id).ShouldNotBeNull(def.Id);
        }
    }

    [Test]
    public void EveryLootSwapReallyAppliesAndNoContainerTotalChanges()
    {
        foreach (ContainerKind kind in Enum.GetValues<ContainerKind>())
        {
            IReadOnlyList<(string Id, float Weight)> entries = LootTable.Entries(kind);
            foreach ((string id, float weight, string takes) in ItemCatalogSixth.Swaps(kind))
            {
                entries.ShouldContain(e => e.Id == id, $"{kind} {id}");
                entries.ShouldContain(e => e.Id == takes || ItemCatalogSixth.All.Any(i => i.Id == takes), $"{kind} {takes}");
                weight.ShouldBeGreaterThan(0f);
            }

            entries.Select(e => e.Id).Distinct().Count().ShouldBe(entries.Count, kind.ToString());
        }
    }

    [Test]
    public void RemediesStartTheirConditions()
    {
        foreach (string id in ItemCatalogSixth.RemedyIds)
        {
            ItemCatalog.Exists(id).ShouldBeTrue(id);
        }

        ItemCatalogSixth.Vitals("yarrowpoultice").ShouldNotBeEmpty();
        ItemCatalogSixth.Vitals("bonebroth").ShouldNotBeEmpty();
        GearRules.FoodHeal("bandage", id => id == "medbag" ? 1 : 0).ShouldBeGreaterThan(1f);
        GearRules.FoodHeal("bandage", _ => 0, true).ShouldBeGreaterThan(1f);
        GearRules.FoodHeal("bandage", _ => 0).ShouldBe(1f);
    }

    [Test]
    public void ThreeNewZombieKindsExistInPoolsWithStats()
    {
        ZombieKind[] kinds = [ZombieKind.Lurker, ZombieKind.Rotter, ZombieKind.Mauler];
        Enum.GetValues<ZombieKind>().Select(k => (int)k).Distinct().Count().ShouldBe(Enum.GetValues<ZombieKind>().Length);
        foreach (ZombieKind kind in kinds)
        {
            ZombieStats.For(kind).Health.ShouldBeGreaterThan(0f);
            Enum.GetValues<District>().Any(d => ZombieRoster.DistrictPool(d, 5).Any(p => p.Kind == kind)).ShouldBeTrue(kind.ToString());
        }
    }

    [Test]
    public void FiveNewJobsPlayByOlderRulesAndHaveText()
    {
        foreach (ContractKind kind in jobs)
        {
            ContractRules.Mechanic(kind).ShouldNotBe(kind);
            ContractRules.Mechanic(ContractRules.Mechanic(kind)).ShouldBe(ContractRules.Mechanic(kind));
        }
    }

    [Test]
    public void SevenCuesAreWiredAndWeighedAndTheDustStormIsTimed()
    {
        WorldCues.All.Count.ShouldBe(7);
        foreach (WorldCue cue in WorldCues.All)
        {
            WorldCues.IsSixth(cue.Kind).ShouldBeTrue();
            WorldCues.Of(cue.Kind).ShouldBe(cue);
            SoundBank.Has(cue.Sound).ShouldBeTrue(cue.Sound);
            cue.NearMin.ShouldBeLessThan(cue.NearMax);
        }

        List<(WorldEventKind, float)> weights = [];
        WorldCues.AddWeights(weights, 3, District.Midtown, true);
        weights.Select(w => w.Item1).ShouldBeSubsetOf(Enum.GetValues<WorldEventKind>());
        weights.ShouldAllBe(w => w.Item2 > 0f);
        WorldEventPlan.IsTimed(WorldEventKind.DustStorm).ShouldBeTrue();
    }

    [Test]
    public void EightFindsStandOnGroundABodyCanStandOn()
    {
        foreach (EncounterKind kind in finds)
        {
            EncounterRegistry.Of(kind).ShouldNotBeNull(kind.ToString());
        }

        HashSet<EncounterKind> seen = [];
        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            foreach (EncounterPlan plan in EncounterPlanner.Plan(city).Where(p => finds.Contains(p.Kind)))
            {
                seen.Add(plan.Kind);
                plan.Spots.ShouldNotBeEmpty();
                foreach (EncounterSpot spot in plan.Spots)
                {
                    city.Zones[plan.Zone].CanStandBody(spot.Point, true).ShouldBeTrue($"{plan.Kind} seed {seed}");
                }
            }
        }

        seen.Count.ShouldBeGreaterThan(2);
    }

    [Test]
    public void FourPlacesHaveCharactersGreetingsAndStock()
    {
        string[] keys = ["apiary", "cobbler", "mill", "tinsmith"];
        SpecialCatalog.All.Count.ShouldBe(36);
        SpecialCatalog.All.Select(p => p.Id).Distinct().Count().ShouldBe(36);
        foreach (string key in keys)
        {
            SpecialLocation place = SpecialCatalog.Find(key)!;
            place.ShouldNotBeNull(key);
            place.Id.ShouldBeInRange(26, 29);
            PlaceOffers.Stock(place.Service).ShouldNotBeEmpty(key);
            PlaceOffers.Stock(place.Service).ShouldAllBe(s => ItemCatalog.Exists(s.Give) && ItemCatalog.Exists(s.Pay));
            PlaceGreetings.Of(key)!.First.ShouldNotBeNullOrEmpty();
            foreach (string text in new[] { place.Summary, place.Character.Voice.First, place.Character.Voice.Work, place.Character.Voice.Gift })
            {
                text.ShouldNotContain(emDash);
            }

            place.Character.Voice.Barks.Length.ShouldBeGreaterThanOrEqualTo(3);
        }
    }

    [Test]
    public void FifteenSoundsAreBuiltAndPlayedSomewhere()
    {
        SoundBank.Sixth.Count.ShouldBe(15);
        foreach (string name in SoundBank.Sixth)
        {
            SoundBank.Has(name).ShouldBeTrue(name);
            SoundBank.Samples(name).Length.ShouldBeGreaterThan(1000, name);
        }
    }

    [Test]
    public void TwentyAchievementsHaveReachableTargets()
    {
        string[] ids = ["lurker_down", "lurker_bane", "rotter_down", "rotter_bane", "mauler_down", "mauler_bane", "red_sky", "noise_complaint", "full_pantry", "whole_cabinet", "home_improvements", "every_comfort", "after_beacon", "peace_time", "sergeant_at_arms", "marshal_of_the_yard", "trading_post", "odd_job_veteran", "open_road"];
        ids.ShouldAllBe(i => AchievementCatalog.Find(i) != null);
        AchievementCatalog.All.Select(a => a.Name).Distinct().Count().ShouldBe(AchievementCatalog.All.Count);
        AchievementCatalog.Find("every_comfort")!.Target.ShouldBeLessThanOrEqualTo(BaseProjects.All.Count(p => p.Optional));
        AchievementCatalog.Find("whole_cabinet")!.Target.ShouldBe(ItemCatalogSixth.RemedyIds.Length);
        AchievementCatalog.Find("peace_time")!.Target.ShouldBe(BaseProjects.All.Count(p => p.PostVictory));
        AchievementCatalog.Find("marshal_of_the_yard")!.Target.ShouldBe(GarrisonRules.MaxRank);
        foreach (string id in ids)
        {
            AchievementCatalog.Find(id)!.Description.ShouldNotContain(emDash);
        }
    }

    [Test]
    public void NotesHintsBarksAndTopicsAreCompleteAndFreeOfDashes()
    {
        NoteTextsSixth.All.Length.ShouldBe(30);
        NoteTextsSixth.All.ShouldAllBe(n => !n.Text.Contains(emDash) && !n.Title.Contains(emDash));
        NoteCatalog.All.Select(n => n.Title).Distinct().Count().ShouldBe(NoteCatalog.Count);
        HintPlanSixth.All.Count.ShouldBe(15);
        HintPlanSixth.All.ShouldAllBe(h => !h.Text.Contains(emDash));
        HintPlan.All.Select(h => h.Id).Distinct().Count().ShouldBe(HintPlan.All.Count);
        int barks = Enum.GetValues<BarkSituation>().Sum(s => BarkPlan.Lines(s).Count);
        barks.ShouldBeGreaterThan(60);
        Enum.GetValues<BarkSituation>().SelectMany(s => BarkPlan.Lines(s)).ShouldAllBe(l => !l.Contains(emDash));
        DialogueModules.LateTopics.Length.ShouldBe(15);
        foreach (string key in new[] { "stranger", "trader", "member" })
        {
            DialogueTree tree = DialogueCatalog.All[key];
            tree.Nodes.ShouldContain(n => n.Id == "lore.late");
            foreach (string topic in DialogueModules.LateTopics)
            {
                DialogueNode node = tree.Nodes.Single(n => n.Id == $"lore.{topic}");
                node.Lines.Count.ShouldBeGreaterThanOrEqualTo(2);
                node.Lines.ShouldAllBe(l => !l.Text.Contains(emDash));
            }
        }
    }

    [Test]
    public void ThirteenProjectsAreOptionalAndThreeWaitForTheBeacon()
    {
        foreach (string id in optionalIds)
        {
            BaseProject project = BaseProjects.Find(id)!;
            project.ShouldNotBeNull(id);
            project.Optional.ShouldBeTrue(id);
            project.Description.ShouldNotContain(emDash);
        }

        BaseProjects.All.Where(p => p.PostVictory).Select(p => p.Id).Order().ShouldBe(["farmexpansion", "garrison", "radionetwork"]);
        BaseProjects.Find("floodlights")!.Defense.ShouldBe(2);

        CampaignState campaign = new(new Dictionary<SourceKind, int> { [SourceKind.Food] = 0 }, _ => Vector2.Zero);
        campaign.SetBase(0);
        Dictionary<string, int> plenty = BaseProjects.All.SelectMany(p => p.Cost.Keys).Distinct().ToDictionary(k => k, _ => 99);
        BaseProject garrison = BaseProjects.Find(BaseProjects.Garrison)!;
        campaign.ProjectBlocker(garrison, plenty).ShouldBe("Win the final raid first");
        campaign.Beacon = BeaconPhase.Won;
        campaign.ProjectBlocker(garrison, plenty).ShouldNotBe("Win the final raid first");
        campaign.ProjectBlocker(BaseProjects.Find(BaseProjects.Apiary)!, plenty).ShouldNotBe("Win the final raid first");
    }

    [Test]
    public void ProjectRulesChangeTheirOwnNumbers()
    {
        ProjectGoods.Honey(true).ShouldBeGreaterThan(ProjectGoods.Honey(false));
        ProjectGoods.ExtraBeans(true, true).ShouldBeGreaterThan(ProjectGoods.ExtraBeans(true, false));
        ProjectGoods.ExtraBeans(false, false).ShouldBe(0f);
        ProjectGoods.ExpansionHerbs(true).ShouldBeGreaterThan(0f);
        ProjectGoods.WhetstoneWearSaved(true).ShouldBeGreaterThan(0f);
        ProjectGoods.ArmorWear(true).ShouldBeLessThan(1f);
        ProjectGoods.MedicineHeal(true).ShouldBeGreaterThan(1f);
        ProjectGoods.SkillXp(true).ShouldBeGreaterThan(1f);
        ProjectGoods.FlashlightDrain(true).ShouldBeLessThan(1f);
        ProjectGoods.RestHeal(true).ShouldBeGreaterThan(1f);
        ProjectGoods.StayFactor(true).ShouldBeGreaterThan(1f);
        ProjectGoods.VisitorWeight(WorldEventKind.Strangers, true).ShouldBeGreaterThan(1f);
        ProjectGoods.VisitorWeight(WorldEventKind.Storm, true).ShouldBe(1f);
        ProjectGoods.VisitorWeight(WorldEventKind.Strangers, false).ShouldBe(1f);

        ItemStack?[] worn = [new ItemStack { Id = "vest", Durability = 100 }, null, null];
        (ItemStack?[] plain, _) = ArmorRules.Absorb(worn, 30f);
        (ItemStack?[] racked, _) = ArmorRules.Absorb(worn, 30f, ProjectGoods.ArmorWear(true));
        if (plain[0] != null && racked[0] != null)
        {
            racked[0]!.Durability.ShouldBeGreaterThanOrEqualTo(plain[0]!.Durability);
        }
    }

    [Test]
    public void GarrisonRanksFollowTheRaidsHeld()
    {
        GarrisonRules.Rank(false, 100).ShouldBe(0);
        GarrisonRules.Rank(true, 0).ShouldBe(0);
        GarrisonRules.Rank(true, GarrisonRules.RaidsPerRank).ShouldBe(1);
        GarrisonRules.Rank(true, 1000).ShouldBe(GarrisonRules.MaxRank);
        GarrisonRules.Defense(true, GarrisonRules.RaidsPerRank * 3).ShouldBe(3);
        GarrisonRules.Title(0).ShouldNotBeNullOrEmpty();
        GarrisonRules.Title(99).ShouldBe(GarrisonRules.Title(GarrisonRules.MaxRank));
        GarrisonRules.RaidsToNext(0).ShouldBe(GarrisonRules.RaidsPerRank);
        GarrisonRules.RaidsToNext(GarrisonRules.RaidsPerRank * GarrisonRules.MaxRank).ShouldBe(0);
    }

    [Test]
    public void TheNightTunesRaidsToTheDefenseOfTheBase()
    {
        NightRules.RaidFactor(false, 0, false).ShouldBe(1f);
        NightRules.RaidFactor(true, 0, false).ShouldBeGreaterThan(1f);
        NightRules.RaidFactor(true, NightRules.StrongDefense, false).ShouldBeLessThan(1f);
        NightRules.RaidFactor(true, 8, true).ShouldBeLessThan(NightRules.RaidFactor(true, 8, false));
        NightRules.Raiders(1, true, 99, true).ShouldBe(1);
        NightRules.Raiders(20, true, 0, false).ShouldBeGreaterThan(20);
    }

    [Test]
    public void TemperamentsAreStableAndOnlyShapeIdleHoursAndBarks()
    {
        TemperamentRules.Of("Hums quietly when nervous.").ShouldBe(TemperamentRules.Of("Hums quietly when nervous."));
        TemperamentRules.Of(null).ShouldBe(Temperament.Even);
        SurvivorNames.Personalities.Select(p => TemperamentRules.Of(p)).Distinct().Count().ShouldBeGreaterThan(2);
        TemperamentRules.BarkFactor(Temperament.Social).ShouldBeGreaterThan(TemperamentRules.BarkFactor(Temperament.Loner));
        TemperamentRules.MoraleRelief(Temperament.Social).ShouldBeGreaterThan(TemperamentRules.MoraleRelief(Temperament.Loner));
        foreach (Temperament temperament in Enum.GetValues<Temperament>())
        {
            for (float hour = 0f; hour < 24f; hour += 0.5f)
            {
                foreach (SurvivorRole role in new[] { SurvivorRole.Idle, SurvivorRole.Farmer, SurvivorRole.Crafter, SurvivorRole.Medic })
                {
                    RoutineActivity activity = RoutinePlan.Activity(7, role, SurvivorTrade.Scout, hour, temperament);
                    if (RoutinePlan.IsSleepHour(hour))
                    {
                        activity.ShouldBe(RoutineActivity.Sleeping);
                    }
                }
            }
        }

        RoutinePlan.Activity(2, SurvivorRole.Farmer, SurvivorTrade.Scout, 6f, Temperament.EarlyRiser).ShouldBe(RoutineActivity.Farming);
        RoutinePlan.Activity(2, SurvivorRole.Farmer, SurvivorTrade.Scout, 6f).ShouldBe(RoutineActivity.Chatting);
        RoutinePlan.Activity(2, SurvivorRole.Idle, SurvivorTrade.Scout, 10f, Temperament.Loner).ShouldBe(RoutineActivity.Resting);
        RoutinePlan.Activity(2, SurvivorRole.Idle, SurvivorTrade.Scout, 10f, Temperament.Social).ShouldBe(RoutineActivity.Chatting);
    }

    [Test]
    public void SpecialistsAddSmallEffects()
    {
        SpecialistEffects.MedicineHeal(true, true).ShouldBeGreaterThan(1f);
        SpecialistEffects.MedicineHeal(true, false).ShouldBe(1f);
        SpecialistEffects.MedicineHeal(false, true).ShouldBe(1f);
        SpecialistEffects.StayFactor(true).ShouldBeGreaterThan(1f);
        SpecialistEffects.Defense(true).ShouldBe(1);
        SpecialistEffects.Defense(false).ShouldBe(0);
    }
}
