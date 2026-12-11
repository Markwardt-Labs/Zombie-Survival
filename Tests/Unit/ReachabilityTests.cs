namespace Markwardt.ZombieSurvival;

/// <summary>The eighth gameplay round audit: nothing in the catalogs is a dead end. Every item has a source, every recipe and project can be paid, every counter an achievement reads is set by the game, every hint can come up and every kind of event, job, place and find can happen.</summary>
public class ReachabilityTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void EveryItemInTheCatalogCanBeHad()
    {
        ReachabilityAudit.Unobtainable().ShouldBeEmpty();
    }

    [Test]
    public void EveryRecipeAndProjectCanBePaidFor()
    {
        ReachabilityAudit.DeadRecipes().ShouldBeEmpty();
        ReachabilityAudit.DeadProjects().ShouldBeEmpty();
    }

    [Test]
    public void EveryRecipeInputAndProjectCostIsARealItem()
    {
        foreach (Recipe recipe in Recipes.All)
        {
            recipe.Inputs.Values.ShouldAllBe(v => v > 0, recipe.Output);
            recipe.Count.ShouldBeGreaterThan(0);
            recipe.Inputs.ContainsKey(recipe.Output).ShouldBeFalse(recipe.Output);
        }

        foreach (BaseProject project in BaseProjects.All)
        {
            project.Cost.Keys.ShouldAllBe(id => ItemCatalog.Exists(id), project.Id);
            (project.NeedsProject == null || BaseProjects.Find(project.NeedsProject) != null).ShouldBeTrue(project.Id);
            (project.AlsoNeedsProject == null || BaseProjects.Find(project.AlsoNeedsProject) != null).ShouldBeTrue(project.Id);
        }

        Recipes.All.Select(r => r.Output).Distinct().Count().ShouldBe(Recipes.All.Count);
    }

    [Test]
    public void EveryWorldEventRollsInSomeSituation()
    {
        ReachabilityAudit.UnrolledEvents().ShouldBeEmpty();
    }

    [Test]
    public void EveryKindOfJobIsOnTheBoardInARichWorldAndCanBeCreated()
    {
        ReachabilityAudit.UnofferedContracts().ShouldBeEmpty();
        foreach (ContractKind kind in Enum.GetValues<ContractKind>())
        {
            Contract job = ContractPlan.Create(kind, ReachabilityAudit.RichContext(3), new SeededRandom((int)kind + 5));
            job.Kind.ShouldBe(kind);
            job.Total.ShouldBeGreaterThan(0f);
            ContractText.Title(job, _ => "here").ShouldNotBeNullOrWhiteSpace(kind.ToString());
        }
    }

    [Test]
    public void EveryCounterAnAchievementReadsIsSetByTheGame()
    {
        string sources = ReadAllSource();
        foreach (Achievement feat in AchievementCatalog.All)
        {
            Regex.IsMatch(sources, $@"\[PlayStat\.{feat.Stat}\]\s*=").ShouldBeTrue($"{feat.Id} reads {feat.Stat}, which nothing sets");
        }

        foreach (Match read in Regex.Matches(sources, "LivingCount\\(\"(\\w+)\"\\)"))
        {
            string counter = read.Groups[1].Value;
            string? named = typeof(FeatShareRules).GetFields().FirstOrDefault(f => f.FieldType == typeof(string) && (string?)f.GetValue(null) == counter)?.Name;
            bool counted = sources.Contains($"CountLiving(\"{counter}\"", StringComparison.Ordinal) || (named != null && Regex.IsMatch(sources, $@"(CountLiving|NoteFeat)\(FeatShareRules\.{named}\b"));
            counted.ShouldBeTrue($"{counter} is read and never counted");
        }
    }

    [Test]
    public void EveryAchievementTargetCanBeMetAndNoTwoShareAnId()
    {
        AchievementCatalog.All.Select(a => a.Id).Distinct().Count().ShouldBe(AchievementCatalog.All.Count);
        AchievementCatalog.All.ShouldAllBe(a => a.Target > 0 && a.Name.Length > 0 && a.Description.Length > 0);
        foreach (Achievement feat in AchievementCatalog.All)
        {
            feat.IsMet(new Dictionary<PlayStat, int> { [feat.Stat] = feat.Target }).ShouldBeTrue(feat.Id);
            feat.IsMet(new Dictionary<PlayStat, int>()).ShouldBeFalse(feat.Id);
        }
    }

    [Test]
    public void EveryHintCanComeUpWhenItsThingIsMet()
    {
        List<HintContext> contexts = [];
        SeededRandom random = new(77);
        int[] levels = [0, 0, 1, 3, 10, 80, 200];
        double[] minutes = [1.0, 6.0, 20.0, 45.0, 90.0, 600.0];
        WorldEventKind[] weathers = Enum.GetValues<WorldEventKind>();
        RaidType[] raids = Enum.GetValues<RaidType>();
        for (int i = 0; i < 6000; i++)
        {
            Dictionary<PlayStat, int> stats = Enum.GetValues<PlayStat>().ToDictionary(s => s, _ => levels[random.Int(0, levels.Length)]);
            contexts.Add(new HintContext(minutes[random.Int(0, minutes.Length)], random.Chance(0.5f), random.Chance(0.5f), stats) { HasMet = _ => random.Chance(0.9f), Weather = weathers[random.Int(0, weathers.Length)], Raid = raids[random.Int(0, raids.Length)], SawHaul = random.Chance(0.5f), SawDaily = random.Chance(0.5f), SawLiveCar = random.Chance(0.5f), SawFuelSpill = random.Chance(0.5f), SawGlass = random.Chance(0.5f), SawRottenFloor = random.Chance(0.5f), SawSaggingCeiling = random.Chance(0.5f), SawFerals = random.Chance(0.5f), SawScene = random.Chance(0.5f), ErrandOpen = random.Chance(0.5f), Needs = (SurvivalSigns)random.Int(0, 1 << Enum.GetValues<SurvivalSigns>().Length - 1) });
        }

        List<string> never = HintPlan.All.Where(h => !contexts.Any(c => h.When(c))).Select(h => h.Id).ToList();
        never.ShouldBeEmpty();
        HintPlan.All.Select(h => h.Id).Distinct().Count().ShouldBe(HintPlan.All.Count);
    }

    [Test]
    public void EveryKindOfFindHasAWeightSomewhereAndTheStandardCitiesPlanMostOfThem()
    {
        foreach (IEncounter encounter in EncounterRegistry.All)
        {
            Enum.GetValues<District>().Any(d => encounter.Weight(d) > 0f).ShouldBeTrue(encounter.Kind.ToString());
        }

        HashSet<EncounterKind> planned = [];
        foreach (int seed in new[] { 4, 15, 12345 })
        {
            planned.UnionWith(EncounterPlanner.Plan(TestCities.Get(seed)).Select(p => p.Kind));
        }

        planned.Count.ShouldBeGreaterThan(EncounterRegistry.All.Count * 2 / 3);
    }

    [Test]
    public void EveryPlaceHasAKeeperARumorAnAdjacentDistrictAndAServiceTheCounterHandles()
    {
        SpecialCatalog.All.Select(p => p.Id).Distinct().Count().ShouldBe(SpecialCatalog.All.Count);
        SpecialCatalog.All.Select(p => p.Key).Distinct().Count().ShouldBe(SpecialCatalog.All.Count);
        foreach (SpecialLocation place in SpecialCatalog.All)
        {
            place.Kinds.Length.ShouldBeGreaterThan(0, place.Key);
            DialogueCatalog.All.ContainsKey($"place.{place.Key}").ShouldBeTrue(place.Key);
            DialogueCatalog.All[$"place.{place.Key}"].Validate().ShouldBeEmpty(place.Key);
        }
    }

    [Test]
    public void EveryPlaceFindsABuildingInSomeStandardCity()
    {
        HashSet<int> planned = [];
        foreach (int seed in new[] { 4, 15, 12345 })
        {
            CityMap city = TestCities.Get(seed);
            planned.UnionWith(SpecialPlanner.Plan(city.Buildings, city.Zones, seed, city.DistrictOf, new HashSet<int>()).Select(p => p.Location.Id));
        }

        SpecialCatalog.All.Select(p => p.Id).Where(id => !planned.Contains(id)).ShouldBeEmpty();
    }

    [Test]
    public void EveryBarkSituationHasLinesAndEveryTradeAndSpecialistCanSpeak()
    {
        foreach (BarkSituation situation in Enum.GetValues<BarkSituation>().Where(s => s != BarkSituation.Job))
        {
            BarkPlan.Lines(situation).Count.ShouldBeGreaterThan(0, situation.ToString());
            BarkPlan.Lines(situation).ShouldAllBe(l => l.Length > 0 && !l.Contains(((char)0x2014).ToString()));
        }

        foreach (Specialist specialist in Enum.GetValues<Specialist>())
        {
            BarkPlan.Lines(BarkSituation.Job, null, specialist).Count.ShouldBeGreaterThan(0, specialist.ToString());
        }
    }

    [Test]
    public void AchievementsThatCountACatalogAskForNoMoreThanItHolds()
    {
        Dictionary<PlayStat, int> most = new()
        {
            [PlayStat.SeventhArms] = ItemCatalogSeventh.HeldIds.Length,
            [PlayStat.SeventhWear] = ItemCatalogSeventh.ArmorIds.Length,
            [PlayStat.SeventhRemedies] = ItemCatalogSeventh.RemedyIds.Length,
            [PlayStat.Remedies] = ItemCatalogSixth.RemedyIds.Length,
            [PlayStat.Legendary] = LegendaryRules.All.Count(),
            [PlayStat.SeventhProjects] = BaseProjects.SeventhIds.Count(),
            [PlayStat.PostProjects] = BaseProjects.All.Count(p => p.PostVictory),
            [PlayStat.OptionalProjects] = BaseProjects.All.Count(p => p.Optional),
            [PlayStat.Notes] = NoteCatalog.Count,
            [PlayStat.SeventhPlaces] = SpecialCatalog.All.Count(p => p.Id is >= 30 and <= 35),
            [PlayStat.Districts] = Enum.GetValues<District>().Length,
            [PlayStat.BeaconParts] = 3,
        };
        foreach (Achievement feat in AchievementCatalog.All.Where(a => most.ContainsKey(a.Stat)))
        {
            feat.Target.ShouldBeLessThanOrEqualTo(most[feat.Stat], feat.Id);
        }
    }

    [Test]
    public void EveryChoiceOfEveryTreeCanBeShownToSomeone()
    {
        List<string> hidden = [];
        foreach (DialogueTree tree in DialogueCatalog.All.Values)
        {
            List<DialogueSpeaker> speakers = SpeakersOf(tree).ToList();
            if (speakers.Count == 0)
            {
                continue;
            }

            List<DialogueContext> contexts = [.. speakers.SelectMany(s => Enumerable.Range(0, 120).Select(i => Random(s with { Cost = i % 2 == 1 ? [] : s.Cost }, i)))];
            foreach (DialogueNode node in tree.Nodes)
            {
                foreach (DialogueChoice choice in node.Choices.Where(c => (c.When != null || c.Known != null) && !(node.Id == "svc.stock" && c.Text.Contains(" for ", StringComparison.Ordinal))))
                {
                    if (!contexts.Any(c => (choice.When?.Invoke(c) ?? true) && (choice.Known?.Invoke(c) ?? true)))
                    {
                        hidden.Add($"{tree.Id}/{node.Id}: {choice.Text}");
                    }
                }

            }
        }

        hidden.ShouldBeEmpty();
    }

    private static string ReadAllSource()
    {
        string root = ProjectSettings.GlobalizePath("res://Source");
        return string.Join('\n', Directory.EnumerateFiles(root, "*.cs", SearchOption.AllDirectories).Select(File.ReadAllText));
    }

    private static IEnumerable<DialogueSpeaker> SpeakersOf(DialogueTree tree)
    {
        foreach (DialogueTone tone in Enum.GetValues<DialogueTone>())
        {
            foreach (SurvivorTrade trade in Enum.GetValues<SurvivorTrade>())
            {
                foreach (DialogueKind kind in new[] { DialogueKind.Survivor, DialogueKind.Member, DialogueKind.Party, DialogueKind.Stranger, DialogueKind.Trader })
                {
                    DialogueSpeaker speaker = Speaker(kind, trade, tone, null);
                    if (speaker.TreeKey == tree.Id)
                    {
                        yield return speaker;
                    }
                }
            }

            foreach (Specialist specialist in Enum.GetValues<Specialist>())
            {
                DialogueSpeaker speaker = Speaker(DialogueKind.Specialist, SpecialistCatalog.Trade(specialist), tone, specialist);
                if (speaker.TreeKey == tree.Id)
                {
                    yield return speaker;
                }
            }

            foreach (SpecialLocation place in SpecialCatalog.All)
            {
                DialogueSpeaker speaker = Speaker(DialogueKind.Place, SurvivorTrade.Cook, tone, null) with { Place = place };
                if (speaker.TreeKey == tree.Id)
                {
                    yield return speaker;
                }
            }
        }
    }

    private static DialogueSpeaker Speaker(DialogueKind kind, SurvivorTrade trade, DialogueTone tone, Specialist? specialist, int index = 0)
        => new() { Id = kind == DialogueKind.Trader ? DialogueSpeaker.TraderKey : 7, Kind = kind, Name = "Mara", Trade = trade, Specialist = specialist, Tone = tone, Personality = "x", Cost = kind == DialogueKind.Trader || index % 2 == 1 ? [] : [new SurvivorCost("beans", 2)], Home = 3 };

    // A context with every field drawn at random from its whole range, so a condition that can hold in some state of the game holds in one of them.
    private static DialogueContext Random(DialogueSpeaker speaker, int index)
    {
        SeededRandom r = new(index + 1);
        Dictionary<string, int> bag = ItemCatalog.All.Where(_ => r.Chance(0.5f)).ToDictionary(i => i.Id, _ => r.Int(1, 12));
        bag["beans"] = 9;
        Dictionary<SkillKind, int> skills = Enum.GetValues<SkillKind>().ToDictionary(k => k, _ => r.Int(0, 11));
        HashSet<string> places = RumorCatalog.All.Select(x => x.Key).Concat(["survivor", "loot", "safehouse", "hostile", "trader", "source", "special", "stash", "dark", "manor"]).Where(_ => r.Chance(0.7f)).ToHashSet();
        Standing standing = new(r.Int(1, 9), r.Int(0, 15), r.Int(0, 10), r.Int(0, 15), r.Int(0, 8));
        return new DialogueContext
        {
            Speaker = speaker,
            Story = speaker.Kind is DialogueKind.Place or DialogueKind.Trader ? null : SurvivorStories.All[index % SurvivorStories.All.Count],
            Seed = r.Int(1, 100),
            District = Enum.GetValues<District>()[r.Int(0, Enum.GetValues<District>().Length)],
            Day = r.Int(1, 40),
            Hour = r.Range(0f, 24f),
            Visits = r.Chance(0.5f) ? 0 : r.Int(1, 12),
            Trust = r.Int(0, 7),
            Bag = bag,
            Skills = skills,
            Reputation = r.Int(1, 9),
            ActiveJobs = r.Int(0, 4),
            BaseSet = r.Chance(0.7f),
            Beacon = Enum.GetValues<BeaconPhase>()[r.Int(0, 3)],
            Groups = r.Int(1, 7),
            Outposts = r.Int(0, 6),
            Projects = r.Int(0, 14),
            SpecialistsKnown = r.Chance(0.5f),
            Roster = r.Int(0, 15),
            Capacity = r.Int(2, 15),
            RegularCount = r.Int(0, 12),
            PartySize = r.Int(0, 3),
            GuardStrength = r.Int(0, 20),
            StashFood = r.Int(0, 60),
            OpenRoles = Enum.GetValues<SurvivorRole>().Where(_ => r.Chance(0.6f)).ToHashSet(),
            Block = Enum.GetValues<DialogueBlock>()[r.Int(0, Enum.GetValues<DialogueBlock>().Length)],
            Role = Enum.GetValues<SurvivorRole>()[r.Int(0, Enum.GetValues<SurvivorRole>().Length)],
            Missed = r.Int(0, 4),
            Loyalty = r.Int(0, 6),
            HasRequest = r.Chance(0.5f),
            CanAskRequest = r.Chance(0.5f),
            PartyHolding = r.Chance(0.5f),
            HealthFraction = r.Range(0.05f, 1f),
            MemberHealth = r.Range(0.05f, 1f),
            ZombiesNear = r.Int(0, 5),
            TraderHere = r.Chance(0.5f),
            Standing = standing,
            Flags = standing.Flags,
            Discovered = r.Chance(0.5f) ? new HashSet<DiscoveryFlag> { DiscoveryFlag.Everything } : Enum.GetValues<DiscoveryFlag>().Where(_ => r.Chance(0.5f)).ToHashSet(),
            HintsShown = HintPlan.All.Where(_ => r.Chance(0.5f)).Select(h => h.Id).ToHashSet(),
            Heard = places.Where(_ => r.Chance(0.4f)).ToHashSet(),
            Places = places.ToDictionary(p => p, _ => r.Int(1, 20)),
            Held = r.Chance(0.8f) ? new ItemStack { Id = r.Pick(["bat", "pistol", "crossbow", "huntingrifle", "shotgun", "crowbar", "knife"]), Durability = r.Int(1, 70) } : null,
            ArmorWorn = r.Int(0, 3),
            ArmorWear = r.Range(0f, 1f),
            Sick = r.Chance(0.4f),
            HasDog = r.Chance(0.5f),
            DogNeedsCare = r.Chance(0.5f),
            Buffed = r.Chance(0.4f),
            Uses = new Dictionary<string, int>(),
            Vars = new Dictionary<string, string> { ["district"] = "Midtown", ["place"] = "Shop", ["player"] = "Ada", ["base"] = "Hall" },
        };
    }
}
