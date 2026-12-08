namespace Markwardt.ZombieSurvival;

/// <summary>The tenth content round: six small finds, ten finds, eight world cues and their scenes, fifteen sounds and the achievements, hints, notes, topics and barks that go with them.</summary>
public class TenthWaveTests(Node testScene) : TestClass(testScene)
{
    private static readonly string emDash = ((char)0x2014).ToString();

    [Test]
    public void SixSmallFindsAreWellFormedAndKeepTheirPromises()
    {
        ItemCatalogTenth.All.Count.ShouldBe(6);
        ItemCatalogTenth.All.Select(i => i.Id).Distinct().Count().ShouldBe(6);
        ItemCatalogTenth.All.Select(i => i.Id).ShouldBe(ItemCatalogTenth.Ids, ignoreOrder: true);
        ItemCatalogTenth.All.ShouldAllBe(i => ItemCatalog.Exists(i.Id));
        foreach (ItemDef def in ItemCatalogTenth.All)
        {
            def.Description.ShouldNotBeEmpty();
            def.Description.ShouldNotContain(emDash);
        }

        foreach (string id in ItemCatalogTenth.FoodIds)
        {
            ItemCatalog.Get(id).Kind.ShouldBe(ItemKind.Food);
            ItemCatalog.Get(id).IsUsable.ShouldBeTrue(id);
        }

        ItemCatalogTenth.ToolIds.ShouldAllBe(id => ItemCatalog.Get(id).Kind == ItemKind.Gadget);
        VitalRules.Of("cordial").ShouldContain(e => e.Kind == VitalKind.Steady);
        VitalRules.Of("jamjar").ShouldBeEmpty();
    }

    [Test]
    public void EveryNewItemDropsAndEverySwapTakesFromAnEntryThatExists()
    {
        HashSet<string> droppable = [];
        List<string> missing = [];
        foreach (ContainerKind kind in Enum.GetValues<ContainerKind>())
        {
            IReadOnlyList<(string Id, float Weight)> entries = LootTable.Entries(kind);
            entries.Select(e => e.Id).Distinct().Count().ShouldBe(entries.Count, kind.ToString());
            droppable.UnionWith(entries.Select(e => e.Id));
            foreach ((string id, float weight, string takes) in ItemCatalogTenth.Swaps(kind))
            {
                if (!entries.Any(e => e.Id == id))
                {
                    missing.Add($"{kind}:{id}(takes {takes})");
                }

                weight.ShouldBeInRange(0.01f, 0.2f);
            }
        }

        foreach (District district in Enum.GetValues<District>())
        {
            droppable.UnionWith(LootTable.DistrictPool(district).Select(e => e.Id));
        }

        missing.ShouldBeEmpty();
        droppable.UnionWith(FoundEncounter.AllLootItems());
        ItemCatalogTenth.Ids.Where(id => !droppable.Contains(id)).ShouldBeEmpty();
    }

    [Test]
    public void TenFindsAreRealWithSoundsAndAreBuiltOnTopOfTheOlderOnes()
    {
        FoundEncounter[] finds = [.. FoundEncounter.Tenth()];
        finds.Length.ShouldBe(10);
        finds.Select(f => f.Kind).Distinct().Count().ShouldBe(10);
        foreach (FoundEncounter find in finds)
        {
            EncounterRegistry.Of(find.Kind).Kind.ShouldBe(find.Kind);
            ((int)find.Kind).ShouldBeGreaterThanOrEqualTo((int)EncounterKind.MovingBoxes);
            Enum.GetValues<District>().Sum(d => find.Weight(d)).ShouldBeGreaterThan(0f);
        }

        FoundEncounter.AllLootItems().ShouldAllBe(id => ItemCatalog.Exists(id));
        HashSet<EncounterKind> kinds = [];
        foreach (int seed in new[] { 4, 15, 12345 })
        {
            List<EncounterPlan> plans = EncounterPlanner.Plan(TestCities.Get(seed));
            kinds.UnionWith(plans.Where(p => p.Kind >= EncounterKind.MovingBoxes).Select(p => p.Kind));
            plans.Select(p => p.Key).Distinct().Count().ShouldBe(plans.Count);
        }

        kinds.Count.ShouldBeGreaterThanOrEqualTo(3);
    }

    [Test]
    public void EightCuesAreNoisesWithSoundsScenesAndWeights()
    {
        WorldCues.Tenth.Count.ShouldBe(8);
        List<WorldSceneKind> scenes = [];
        foreach (WorldCue cue in WorldCues.Tenth)
        {
            SoundBank.Tenth.ShouldContain(cue.Sound);
            WorldCues.Of(cue.Kind).ShouldBe(cue);
            WorldCues.IsTenth(cue.Kind).ShouldBeTrue();
            WorldEventPlan.IsTimed(cue.Kind).ShouldBeFalse();
            cue.NearMax.ShouldBeGreaterThan(cue.NearMin);
            WorldSceneRules.OfEvent(cue.Kind).ShouldNotBe(WorldSceneKind.None);
            scenes.Add(WorldSceneRules.OfEvent(cue.Kind));
        }

        scenes.Distinct().Count().ShouldBe(8);
        scenes.Concat(WorldCues.All.Concat(WorldCues.Seventh).Concat(WorldCues.Ninth).Select(c => WorldSceneRules.OfEvent(c.Kind))).Distinct().Count().ShouldBe(scenes.Count + WorldCues.All.Count + WorldCues.Seventh.Count + WorldCues.Ninth.Count);
        foreach (WorldSceneKind scene in scenes)
        {
            WorldSceneRules.SecondsOf(scene).ShouldBeGreaterThan(0.5f);
            WorldSceneRules.YOf(WorldSceneRules.AnchorOf(scene)).ShouldBeInRange(0f, CityMap.FloorBottom);
        }

        WorldSceneRules.IsLight(WorldSceneKind.BarrelFlare).ShouldBeTrue();
        WorldSceneRules.IsLight(WorldSceneKind.LampBuzz).ShouldBeTrue();
        WorldSceneRules.IsLight(WorldSceneKind.KettleSteam).ShouldBeFalse();

        HashSet<WorldEventKind> seen = [];
        foreach (District district in Enum.GetValues<District>())
        {
            foreach (bool night in new[] { false, true })
            {
                List<(WorldEventKind, float)> list = [];
                WorldCues.AddTenthWeights(list, 4, district, night);
                list.ShouldAllBe(w => w.Item2 > 0f);
                seen.UnionWith(list.Select(w => w.Item1));
            }
        }

        seen.Count.ShouldBe(8);
        List<(WorldEventKind, float)> early = [];
        WorldCues.AddTenthWeights(early, 1, District.Suburbs, false);
        early.ShouldBeEmpty();
        WorldEventPlan.Weights(3, District.Midtown, true).Count(w => WorldCues.IsTenth(w.Kind)).ShouldBeGreaterThan(0);
    }

    [Test]
    public void FifteenSoundsAreBuiltAndAllEightCuesUseTheirOwn()
    {
        SoundBank.Tenth.Count.ShouldBe(15);
        SoundBank.Tenth.Distinct().Count().ShouldBe(15);
        foreach (string name in SoundBank.Tenth)
        {
            SoundBank.Has(name).ShouldBeTrue(name);
            SoundBank.Samples(name).Length.ShouldBeGreaterThan(1000, name);
        }

        WorldCues.Tenth.Select(c => c.Sound).Distinct().Count().ShouldBe(8);
    }

    [Test]
    public void TheAchievementsBarksNotesHintsAndTopicsAreWellFormed()
    {
        AchievementsTenth.All.Count.ShouldBe(20);
        AchievementCatalog.All.Select(a => a.Id).Distinct().Count().ShouldBe(AchievementCatalog.All.Count);
        AchievementCatalog.All.Select(a => a.Name).Distinct().Count().ShouldBe(AchievementCatalog.All.Count);
        AchievementsTenth.All.ShouldAllBe(a => a.Target > 0 && !a.Name.Contains(emDash) && !a.Description.Contains(emDash));
        AchievementsTenth.All.Select(a => a.Stat).ShouldContain(PlayStat.TenthCues);
        AchievementsTenth.All.Select(a => a.Stat).ShouldContain(PlayStat.TenthUsed);
        AchievementsTenth.All.Select(a => a.Stat).ShouldContain(PlayStat.TenthFinds);

        HintPlanTenth.All.Count.ShouldBe(15);
        HintPlan.All.Select(h => h.Id).Distinct().Count().ShouldBe(HintPlan.All.Count);
        HintPlanTenth.All.ShouldAllBe(h => !h.Text.Contains(emDash) && h.Text.Length > 40);

        NoteTextsTenth.All.Length.ShouldBe(30);
        NoteTextsTenth.All.Select(n => n.Title).Distinct().Count().ShouldBe(30);
        NoteTextsTenth.All.ShouldAllBe(n => !n.Text.Contains(emDash) && !n.Title.Contains(emDash) && n.Text.Length > 60);
        NoteTexts.All.Select(n => n.Title).Distinct().Count().ShouldBe(NoteTexts.All.Length);

        DialogueModules.TenthTopics.Length.ShouldBe(15);
        DialogueModules.TenthTopics.Distinct().Count().ShouldBe(15);
        foreach (string topic in DialogueModules.TenthTopics)
        {
            DialogueCatalog.All.Values.Any(t => t.Find($"lore.{topic}") != null).ShouldBeTrue(topic);
        }

        DialogueCatalog.All.Values.Any(t => t.Find("lore.tenth") != null).ShouldBeTrue();
        BarkPlan.Lines(BarkSituation.Idle).ShouldContain("Is that a kettle, or am I hearing things?");
        BarkPlan.Lines(BarkSituation.RaidSwarm).ShouldContain("Mind the boxes, they are hiding in them!");
        foreach (BarkSituation situation in Enum.GetValues<BarkSituation>())
        {
            BarkPlan.Lines(situation).ShouldAllBe(l => !l.Contains(emDash));
        }
    }
}
