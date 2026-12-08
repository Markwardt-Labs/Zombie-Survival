namespace Markwardt.ZombieSurvival;

public class FieldContentTests(Node testScene) : TestClass(testScene)
{
    private static readonly int[] seeds = [4, 15, 12345];

    private static readonly ContractKind[] newKinds = [ContractKind.Recover, ContractKind.Hold, ContractKind.Sweep, ContractKind.Rush];

    private static readonly EncounterKind[] newEncounters = [EncounterKind.FloodedUnderpass, EncounterKind.SchoolBus, EncounterKind.Musician, EncounterKind.Mechanic, EncounterKind.BakeSale];

    private static ContractContext Context(int seed, int day = 0, int group = 2, DifficultyLevel difficulty = DifficultyLevel.Normal)
    {
        CityMap city = TestCities.Get(seed);
        Dictionary<District, IReadOnlyList<ContractSpot>> sites = ContractSites.Plan(city, EncounterPlanner.Plan(city));
        return new ContractContext { Seed = seed, Day = day, Group = group, Difficulty = difficulty, Districts = sites.Keys.Order().ToList(), Sites = sites, Outposts = [1], Destinations = [2], CanDefend = true };
    }

    [Test]
    public void EveryFieldItemHasAnIconAValueAndASourceAndTheCatalogStaysUnique()
    {
        ItemCatalogField.All.Count.ShouldBeInRange(18, 30);
        HashSet<string> droppable = [];
        foreach (ContainerKind kind in Enum.GetValues<ContainerKind>())
        {
            foreach ((string id, float _) in LootTable.Entries(kind))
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

        foreach (ItemDef def in ItemCatalogField.All)
        {
            ItemCatalog.Exists(def.Id).ShouldBeTrue(def.Id);
            ItemIcons.Icon(def.Id).Width.ShouldBeGreaterThan(0, def.Id);
            ItemValues.Of(def.Id).ShouldBeInRange(ItemValues.Min, ItemValues.Max);
            def.Description.ShouldNotBeEmpty(def.Id);
            (droppable.Contains(def.Id) || Recipes.All.Any(r => r.Output == def.Id) || ItemCatalogField.CraftOnly.Contains(def.Id)).ShouldBeTrue($"{def.Id} has a source");
        }

        ItemCatalog.All.Select(i => i.Id).Distinct().Count().ShouldBe(ItemCatalog.All.Count);
        ItemCatalogField.CraftOnly.ShouldAllBe(id => Recipes.All.Any(r => r.Output == id));
        foreach (string id in new[] { "repairkit", "patchkit", "binoculars", "compass" })
        {
            ItemCatalog.Exists(id).ShouldBeTrue(id);
        }
    }

    [Test]
    public void FieldRecipesUseRealItemsAndStations()
    {
        foreach (Recipe recipe in ItemCatalogField.Made)
        {
            ItemCatalog.Exists(recipe.Output).ShouldBeTrue(recipe.Output);
            recipe.Inputs.Keys.ShouldAllBe(id => ItemCatalog.Exists(id), recipe.Output);
            (recipe.Station == null || BaseProjects.Find(recipe.Station) != null).ShouldBeTrue(recipe.Output);
            Recipes.All.Count(r => r.Output == recipe.Output).ShouldBe(1, recipe.Output);
        }
    }

    [Test]
    public void FieldRulesRepairPatchAndRestWithinTheirLimits()
    {
        FieldRules.Restored(10, 100, FieldRules.RepairShare, false).ShouldBe(10 + 45);
        FieldRules.Restored(10, 100, FieldRules.RepairShare, true).ShouldBeGreaterThan(FieldRules.Restored(10, 100, FieldRules.RepairShare, false));
        FieldRules.Restored(90, 100, FieldRules.RepairShare, true).ShouldBe(100);
        FieldRules.BenchScrap(true).ShouldBeLessThan(FieldRules.BenchScrap(false));
        FieldRules.CanRest(500f, 0f, true).ShouldBeTrue();
        FieldRules.CanRest(100f, 0f, true).ShouldBeFalse();
        FieldRules.CanRest(500f, 20f, true).ShouldBeFalse();
        FieldRules.CanRest(500f, 0f, false).ShouldBeFalse();
        FieldRules.Scan(0, 0).ShouldContain("Nothing");
        FieldRules.Scan(0, 3).ShouldContain("east");
        FieldRules.Scan(20, 1).ShouldContain("crowd");
        FieldRules.Direction(0f).ShouldBe("east");
        FieldRules.Reading(null, null).ShouldContain("wanders");
    }

    [Test]
    public void ThreeNewBaseProjectsAreOptionalAndHaveRealEffects()
    {
        foreach (string id in new[] { BaseProjects.RepairRack, BaseProjects.Kennel, BaseProjects.BunkRoom })
        {
            BaseProject? project = BaseProjects.Find(id);
            project.ShouldNotBeNull(id);
            project.Cost.Keys.ShouldAllBe(item => ItemCatalog.Exists(item), id);
        }

        DogRules.Defense(2, true).ShouldBe(DogRules.Defense(2, false) * 2);
        SurvivorRoster.BunkCapacity.ShouldBe(2);
    }

    [Test]
    public void NewContractKindsAreBuiltValidAndDeterministic()
    {
        foreach (int seed in seeds)
        {
            ContractContext context = Context(seed);
            ContractPlan.Available(context).ShouldContain(ContractKind.Rush);
            foreach (ContractKind kind in newKinds)
            {
                Contract job = ContractPlan.Create(kind, context, SeededRandom.From(seed, 3, (int)kind));
                Contract again = ContractPlan.Create(kind, context, SeededRandom.From(seed, 3, (int)kind));
                job.Kind.ShouldBe(kind);
                job.Reward.Count.ShouldBeGreaterThan(0);
                job.Reward.Keys.ShouldAllBe(id => ItemCatalog.Exists(id), kind.ToString());
                job.Reputation.ShouldBeGreaterThan(0);
                job.Left.ShouldBe(job.Total);
                string.Join(",", job.Reward).ShouldBe(string.Join(",", again.Reward));
                job.Seed.ShouldBe(again.Seed);
                ContractText.Title(job, id => $"Place {id}").ShouldNotBeEmpty();
                ContractText.Detail(job).ShouldNotBeEmpty();
                ContractText.Tracker(job, id => $"Place {id}", _ => 0).ShouldNotBeEmpty();
                ContractText.Short(job, id => $"Place {id}").ShouldNotBeEmpty();
                ContractText.RewardLine(job).ShouldContain("reputation");
                if (kind is ContractKind.Recover or ContractKind.Hold)
                {
                    job.Spots.Count.ShouldBe(1);
                }

                if (kind is ContractKind.Hold or ContractKind.Sweep or ContractKind.Rush)
                {
                    job.Goal.ShouldBe(job.Count);
                }
            }
        }

        ((byte)ContractKind.Recover).ShouldBe((byte)8);
        ((byte)ContractKind.Rush).ShouldBe((byte)11);
    }

    [Test]
    public void RushOrdersAreShortAndCarryItemsLikeAFetch()
    {
        ContractContext context = Context(4);
        Contract rush = ContractPlan.Create(ContractKind.Rush, context, SeededRandom.From(4, 9));
        Contract fetch = ContractPlan.Create(ContractKind.Fetch, context, SeededRandom.From(4, 9));
        rush.Total.ShouldBeLessThan(fetch.Total);
        ContractRules.CarriesItems(ContractKind.Rush).ShouldBeTrue();
        ContractRules.CarriesItems(ContractKind.Fetch).ShouldBeTrue();
        ContractRules.CarriesItems(ContractKind.Hold).ShouldBeFalse();
        rush.Ready.ShouldBeFalse();
        ContractText.Tracker(rush, id => $"Place {id}", _ => 99).ShouldContain("hand in");
        Contract hold = new() { Kind = ContractKind.Hold, Count = 40, Progress = 40 };
        hold.Ready.ShouldBeTrue();
    }

    [Test]
    public void ThreeNewWorldEventsAreDefinedTimedOrInstantAndGated()
    {
        ((byte)WorldEventKind.DogPack).ShouldBe((byte)13);
        ((byte)WorldEventKind.PowerOutage).ShouldBe((byte)14);
        ((byte)WorldEventKind.TradersCaravan).ShouldBe((byte)15);
        WorldEventPlan.IsTimed(WorldEventKind.PowerOutage).ShouldBeTrue();
        WorldEventPlan.IsTimed(WorldEventKind.DogPack).ShouldBeFalse();
        WorldEventPlan.IsTimed(WorldEventKind.TradersCaravan).ShouldBeFalse();
        WorldEventPlan.IsWeather(WorldEventKind.PowerOutage).ShouldBeTrue();
        WorldEventPlan.FromId(WorldEventPlan.Id(WorldEventKind.PowerOutage)).ShouldBe(WorldEventKind.PowerOutage);
        WorldEventPlan.FromId("DogPack").ShouldBe(WorldEventKind.None);
        IEnumerable<WorldEventKind> early = WorldEventPlan.Weights(1, District.Suburbs, false).Select(w => w.Kind);
        early.ShouldNotContain(WorldEventKind.DogPack);
        early.ShouldNotContain(WorldEventKind.PowerOutage);
        early.ShouldNotContain(WorldEventKind.TradersCaravan);
        IEnumerable<WorldEventKind> later = WorldEventPlan.Weights(3, District.Midtown, false).Select(w => w.Kind);
        later.ShouldContain(WorldEventKind.DogPack);
        later.ShouldContain(WorldEventKind.PowerOutage);
        later.ShouldContain(WorldEventKind.TradersCaravan);
        WorldEventPlan.Weights(3, District.Midtown, true).Select(w => w.Kind).ShouldNotContain(WorldEventKind.TradersCaravan);
        WorldEventPlan.FencePowered(WorldEventKind.PowerOutage, false).ShouldBeFalse();
        WorldEventPlan.FencePowered(WorldEventKind.PowerOutage, true).ShouldBeTrue();
        WorldEventPlan.FencePowered(WorldEventKind.Storm, false).ShouldBeTrue();
        WorldEventPlan.TraderStay(true).ShouldBeGreaterThan(WorldEventPlan.TraderStay(false));
        WorldEventPlan.MaxPackDogs.ShouldBeInRange(2, 4);
        MenuHeader.WeatherText(WorldEventKind.PowerOutage).ShouldNotBeEmpty();
    }

    [Test]
    public void NewEncountersPlanDeterministicallyAndOfferTheirAction()
    {
        HashSet<EncounterKind> seen = [];
        foreach (int seed in seeds)
        {
            List<EncounterPlan> first = EncounterPlanner.Plan(TestCities.Get(seed));
            List<EncounterPlan> second = EncounterPlanner.Plan(TestCities.Get(seed));
            string.Join("|", first.Select(p => $"{p.Key}{p.Kind}{p.Anchor}{p.Seed}")).ShouldBe(string.Join("|", second.Select(p => $"{p.Key}{p.Kind}{p.Anchor}{p.Seed}")));
            foreach (EncounterPlan plan in first.Where(p => newEncounters.Contains(p.Kind)))
            {
                seen.Add(plan.Kind);
                IEncounter rules = EncounterRegistry.Of(plan.Kind);
                plan.Spots.Count.ShouldBeGreaterThan(0);
                EncounterWho carrying = new(plan.Spots[0].Point, id => id is "bar" or "nails" or "cloth" or "bottle" or "scrap" or "water" or "tape" or "crowbar" or "rope" ? 9 : 0);
                EncounterAction? action = rules.Interact(plan, new EncounterState(plan, []), carrying);
                action.ShouldNotBeNull($"{plan.Kind}");
                action.Prompt.ShouldNotBeEmpty();
                EncounterBlockers.Of(plan, new EncounterState(plan, [])).ShouldNotBeNull();
            }
        }

        seen.Count.ShouldBeGreaterThanOrEqualTo(2, string.Join(",", seen));
        EncounterRegistry.All.Select(e => e.Kind).Distinct().Count().ShouldBe(EncounterRegistry.All.Count);
        ((byte)EncounterKind.BakeSale).ShouldBe((byte)21);
        EncounterRegistry.All.Count.ShouldBe(Enum.GetValues<EncounterKind>().Length);
    }

    [Test]
    public void NewEncountersGiveRealRewardsOnTheHost()
    {
        foreach (EncounterKind kind in newEncounters)
        {
            EncounterPlan plan = new()
            {
                Key = EncounterKeys.Of(1, 0),
                Kind = kind,
                Zone = 1,
                Index = 0,
                District = District.Suburbs,
                Anchor = new Vector2(500f, 200f),
                Seed = 77,
            };
            IEncounter rules = EncounterRegistry.Of(kind);
            typeof(EncounterBase).GetMethod("Layout", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.Invoke(rules, [plan, SeededRandom.From(1, 2)]);
            HashSet<string> keys = [];
            EncounterState state = new(plan, keys);
            Host host = new(keys);
            rules.Act(host, plan, state, 1, "take").ShouldBeTrue(kind.ToString());
            host.Gave.ShouldNotBeEmpty(kind.ToString());
            host.Gave.ShouldAllBe(g => ItemCatalog.Exists(g.Id) && g.Count > 0, kind.ToString());
            state.Done.ShouldBeTrue(kind.ToString());
            rules.Act(host, plan, state, 1, "take").ShouldBeFalse(kind.ToString());
        }

        NoteCatalog.IsNote(SchoolBusEncounter.NoteOf(new EncounterPlan { Key = "k", Kind = EncounterKind.SchoolBus, Zone = 1, Index = 0, District = District.Suburbs, Anchor = default, Seed = 5 })).ShouldBeTrue();
    }

    [Test]
    public void FifteenNewAchievementsAreUniqueAndReachable()
    {
        AchievementCatalog.All.Select(a => a.Id).Distinct().Count().ShouldBe(AchievementCatalog.All.Count);
        AchievementCatalog.All.Select(a => a.Name).Distinct().Count().ShouldBe(AchievementCatalog.All.Count);
        string[] added = ["spit_take", "sapper_down", "contractor", "reliable_hand", "pack_leader", "horde_breaker", "exterminator", "hoarder", "master_craftsman", "seasoned", "trailblazer", "right_hand", "apprentice", "handyman", "green_thumb"];
        foreach (string id in added)
        {
            AchievementCatalog.Find(id).ShouldNotBeNull(id);
        }

        AchievementCatalog.Find("complete_collection")!.Target.ShouldBe(Enum.GetValues<ZombieKind>().Length);
        Dictionary<PlayStat, int> rich = Enum.GetValues<PlayStat>().ToDictionary(s => s, _ => 100000);
        AchievementCatalog.Unlockable(new HashSet<string>(), rich).Count.ShouldBe(AchievementCatalog.All.Count);
        AchievementCatalog.Unlockable(new HashSet<string>(), new Dictionary<PlayStat, int> { [PlayStat.SpittersKilled] = 10 }).Select(a => a.Id).ShouldBe(["spit_take"]);
    }

    [Test]
    public void FifteenNewHintsWaitForTheirTrigger()
    {
        string[] ids = ["spitter", "sapper", "outage", "repairkit", "patchkit", "binoculars", "fieldcompass", "bedroll", "cookpot", "thermos", "whetstone", "dogbiscuit", "rushorders", "strays", "caravan"];
        foreach (string id in ids)
        {
            Hint? hint = HintPlan.Find(id);
            hint.ShouldNotBeNull(id);
            hint.Text.ShouldNotContain(((char)8212).ToString());
            hint.When(new HintContext(0, false, false, new Dictionary<PlayStat, int>())).ShouldBeFalse($"{id} says nothing in the first minute");
        }

        HintPlan.Find("outage")!.When(new HintContext(10, false, false, new Dictionary<PlayStat, int>()) { Weather = WorldEventKind.PowerOutage }).ShouldBeTrue();
        HintPlan.Find("spitter")!.When(new HintContext(10, false, false, new Dictionary<PlayStat, int> { [PlayStat.SpittersKilled] = 1 })).ShouldBeTrue();
        HintPlan.Find("repairkit")!.When(new HintContext(10, false, false, new Dictionary<PlayStat, int>()) { HasMet = id => id == "repairkit" }).ShouldBeTrue();
    }

    [Test]
    public void FieldSoundsExistAndPlaceGreetingsCoverEverySpecialPlace()
    {
        foreach (string name in SoundBank.Field)
        {
            SoundBank.Has(name).ShouldBeTrue(name);
            SoundBank.Samples(name).Length.ShouldBeGreaterThan(1000, name);
        }

        SoundBank.Field.Count.ShouldBeGreaterThanOrEqualTo(14);
        foreach (SpecialLocation location in SpecialCatalog.All)
        {
            PlaceGreetings.Lines? lines = PlaceGreetings.Of(location.Key);
            lines.ShouldNotBeNull(location.Key);
            foreach (string line in new[] { lines.First, lines.Return, lines.Trusting, lines.Friend })
            {
                line.Length.ShouldBeGreaterThan(20, location.Key);
                line.ShouldNotContain(((char)8212).ToString());
            }

            lines.First.ShouldNotBe(location.Character.Voice.First);
            lines.Return.ShouldNotBe(location.Character.Voice.Back);
        }

        PlaceGreetings.Keys.Count.ShouldBe(SpecialCatalog.All.Count);
    }

    [Test]
    public void ThereAreFifteenMoreLoreTopicsAndAboutSixtyMoreBarks()
    {
        DialogueTree tree = DialogueCatalog.All.First(t => t.Key.StartsWith("survivor.", StringComparison.Ordinal)).Value;
        tree.Nodes.Any(n => n.Id == "lore.more").ShouldBeTrue();
        string[] topics = ["local", "rivals", "cooking", "dead", "acid", "doors", "omens", "dogs", "repairs", "jobs", "caravan", "power", "morale", "tide", "sirens"];
        foreach (string topic in topics)
        {
            tree.Nodes.Any(n => n.Id == $"lore.{topic}").ShouldBeTrue(topic);
        }

        BarkPlan.Lines(BarkSituation.Outage).Count.ShouldBeGreaterThanOrEqualTo(5);
        Enum.GetValues<BarkSituation>().Where(s => s != BarkSituation.Job).ShouldAllBe(s => BarkPlan.Lines(s).Count >= 5);
    }

    [Test]
    public void NewNotesAreAppendedWithTheSchoolDrawingsFirst()
    {
        NoteTextsField.All.Length.ShouldBe(40);
        NoteCatalog.Count.ShouldBe(106 + 40 + 30 + 30 + 30 + 30 + 30 + 30 + 30);
        NoteCatalog.Get(SchoolBusEncounter.FirstDrawingNote).Title.ShouldBe("Crayon bus drawing");
        NoteCatalog.IdOf(145).ShouldBe("note146");
        NoteCatalog.IndexOf("note146").ShouldBe(145);
        NoteCatalog.IndexOf("note357").ShouldBe(-1);
    }

    private sealed class Host(HashSet<string> keys) : IEncounterHost
    {
        public int Group => 2;

        public List<(string Id, int Count)> Gave { get; } = [];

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
        {
        }

        public void SpawnRaiders(int zone, IReadOnlyList<Vector2> at)
        {
        }

        public void PlaceStash(int zone, Vector2 around, int seed)
        {
        }

        public void Reveal(int peer, int zone, Vector2 from)
        {
        }

        public void Morale()
        {
        }

        public bool PlayerNear(int zone, Vector2 position, float radius)
            => false;
    }
}
