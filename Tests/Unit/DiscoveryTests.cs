namespace Markwardt.ZombieSurvival;

public class DiscoveryTests(Node testScene) : TestClass(testScene)
{
    private static readonly string note = NoteCatalog.IdOf(2);

    private static string Names(IEnumerable<MenuTab> tabs)
        => string.Join(',', tabs);

    private static bool Known(Recipe recipe, Discovery found, bool station = true, bool source = true)
        => DiscoveryRules.RecipeKnown(recipe, found.HasSeen, _ => station, _ => source);

    [Test]
    public void ANewPlayerSeesOnlyCharacterInventoryAndSettings()
    {
        Discovery found = new();
        Names(DiscoveryRules.VisibleTabs(found)).ShouldBe("Character,Inventory,Settings");
        DiscoveryRules.VisibleSections(found).ShouldBeEmpty();
        found.Flags.ShouldBeEmpty();
        found.HasSeen("cloth").ShouldBeFalse();
    }

    [Test]
    public void EachTabAppearsOnlyAfterItsEvent()
    {
        (MenuTab Tab, DiscoveryFacts Facts)[] cases =
        [
            (MenuTab.Crafting, new DiscoveryFacts { RecipeKnown = true }),
            (MenuTab.Skills, new DiscoveryFacts { SkillXp = 8 }),
            (MenuTab.Journal, new DiscoveryFacts { NotesRead = 1 }),
            (MenuTab.Journal, new DiscoveryFacts { Requests = 1 }),
            (MenuTab.Journal, new DiscoveryFacts { Broadcasts = 1 }),
            (MenuTab.Journal, new DiscoveryFacts { Awards = 1 }),
            (MenuTab.Journal, new DiscoveryFacts { Hints = 1 }),
            (MenuTab.Journal, new DiscoveryFacts { Contracts = true }),
            (MenuTab.Locations, new DiscoveryFacts { InBuilding = true }),
            (MenuTab.Locations, new DiscoveryFacts { Tracking = true }),
            (MenuTab.Locations, new DiscoveryFacts { Located = true }),
            (MenuTab.People, new DiscoveryFacts { Roster = 1 }),
            (MenuTab.Base, new DiscoveryFacts { BaseSet = true }),
            (MenuTab.Base, new DiscoveryFacts { InBuilding = true }),
        ];
        foreach ((MenuTab tab, DiscoveryFacts facts) in cases)
        {
            Discovery found = new();
            DiscoveryRules.TabUnlocked(tab, found).ShouldBeFalse($"{tab} before");
            found.Observe(facts);
            DiscoveryRules.TabUnlocked(tab, found).ShouldBeTrue($"{tab} after {facts}");
            DiscoveryRules.VisibleTabs(found).ShouldContain(tab);
        }
    }

    [Test]
    public void KillsAndSearchesShowStatsButNotTheJournalTab()
    {
        Discovery found = new();
        found.Observe(new DiscoveryFacts { Kills = 1, Searched = 3 });
        DiscoveryRules.SectionUnlocked(2, found).ShouldBeTrue();
        DiscoveryRules.TabUnlocked(MenuTab.Journal, found).ShouldBeFalse();
    }

    [Test]
    public void EveryJournalPageAppearsWithItsContentOnly()
    {
        (int Section, DiscoveryFacts Facts)[] cases =
        [
            (0, new DiscoveryFacts { Requests = 1 }),
            (1, new DiscoveryFacts { NotesRead = 1 }),
            (2, new DiscoveryFacts { Searched = 1 }),
            (3, new DiscoveryFacts { Awards = 1 }),
            (4, new DiscoveryFacts { Hints = 1 }),
            (5, new DiscoveryFacts { Broadcasts = 1 }),
            (6, new DiscoveryFacts { Contracts = true }),
        ];
        foreach ((int section, DiscoveryFacts facts) in cases)
        {
            Discovery found = new();
            DiscoveryRules.SectionUnlocked(section, found).ShouldBeFalse();
            found.Observe(facts);
            DiscoveryRules.SectionUnlocked(section, found).ShouldBeTrue();
            DiscoveryRules.VisibleSections(found).ShouldBe([section]);
        }

        Discovery picked = new();
        picked.SeeItem(note);
        DiscoveryRules.SectionUnlocked(1, picked).ShouldBeTrue("a note in the bag shows the notes page");
        Discovery kills = new();
        kills.Observe(new DiscoveryFacts { Kills = 1, NotesRead = 1, Awards = 1 });
        DiscoveryRules.VisibleSections(kills).ShouldBe([1, 2, 3]);
    }

    [Test]
    public void RaisingIsIdempotentAndNewTabsAreMarkedUntilVisited()
    {
        Discovery found = new();
        int version = found.Version;
        found.Raise(DiscoveryFlag.Skills).ShouldBeTrue();
        found.Raise(DiscoveryFlag.Skills).ShouldBeFalse();
        found.Version.ShouldBe(version + 1);
        found.IsFresh(MenuTab.Skills).ShouldBeTrue();
        found.Visit(MenuTab.Skills);
        found.IsFresh(MenuTab.Skills).ShouldBeFalse();
        found.Raise(DiscoveryFlag.Notes);
        found.Raise(DiscoveryFlag.Radio);
        found.IsFresh(MenuTab.Journal).ShouldBeTrue();
        found.Visit(MenuTab.Journal);
        found.Raise(DiscoveryFlag.Awards);
        found.IsFresh(MenuTab.Journal).ShouldBeFalse("the tab was visited and is not new again for a second page");
        Discovery quiet = new();
        quiet.Backfill(new DiscoveryFacts { BaseSet = true, Roster = 2 });
        quiet.IsFresh(MenuTab.Base).ShouldBeFalse();
        quiet.IsFresh(MenuTab.People).ShouldBeFalse();
    }

    [Test]
    public void BackfillFromARichSaveUnlocksEverythingItImplies()
    {
        Discovery found = new();
        found.Backfill(new DiscoveryFacts
        {
            BaseSet = true,
            InBuilding = true,
            Outposts = true,
            NotesRead = 5,
            Roster = 3,
            Party = true,
            SkillXp = 900,
            Requests = 4,
            Broadcasts = 9,
            Awards = 6,
            Hints = 7,
            Contracts = true,
            Kills = 80,
            Searched = 40,
            Crafted = 12,
            Projects = 3,
            PlaySeconds = 7200,
            Items = ["cloth", "pistol", "flashlight", "planks", "bandage"],
        });
        Names(DiscoveryRules.VisibleTabs(found)).ShouldBe(string.Join(',', MenuTabs.Order));
        DiscoveryRules.VisibleSections(found).Count.ShouldBe(7);
        foreach (DiscoveryFlag flag in new[] { DiscoveryFlag.Sprint, DiscoveryFlag.Brace, DiscoveryFlag.Party, DiscoveryFlag.Flashlight, DiscoveryFlag.Reload, DiscoveryFlag.Barricade, DiscoveryFlag.Heal, DiscoveryFlag.Items })
        {
            found.Has(flag).ShouldBeTrue(flag.ToString());
        }

        found.HasSeen("cloth").ShouldBeTrue();
        MenuTab.Character.ShouldBe(MenuTabs.Order[0]);
    }

    [Test]
    public void BackfillFromAnEmptySaveUnlocksNothing()
    {
        Discovery found = new();
        found.Backfill(new DiscoveryFacts());
        found.Flags.ShouldBeEmpty();
        found.ItemCount.ShouldBe(0);
        Names(DiscoveryRules.VisibleTabs(found)).ShouldBe("Character,Inventory,Settings");
        Discovery young = new();
        young.Backfill(new DiscoveryFacts { PlaySeconds = 20 });
        young.Has(DiscoveryFlag.Sprint).ShouldBeFalse("a young game does not assume the keys are known");
    }

    [Test]
    public void DiscoveryRoundTripsAndAnOldSaveLoadsWithoutIt()
    {
        Discovery found = new();
        found.Raise(DiscoveryFlag.Skills);
        found.SeeItem("cloth");
        found.SeeItem(note);
        PlayerSave save = new() { Discovery = found.ToData() };
        PlayerSave back = JsonSerializer.Deserialize<PlayerSave>(JsonSerializer.Serialize(save))!;
        back.Discovery.ShouldNotBeNull();
        Discovery loaded = new();
        loaded.Load(back.Discovery);
        loaded.Has(DiscoveryFlag.Skills).ShouldBeTrue();
        loaded.Has(DiscoveryFlag.Notes).ShouldBeTrue();
        loaded.HasSeen("cloth").ShouldBeTrue();
        loaded.HasSeen("scrap").ShouldBeFalse();
        PlayerSave old = JsonSerializer.Deserialize<PlayerSave>("{\"Health\":55,\"Tracking\":\"Food\"}")!;
        old.Discovery.ShouldBeNull();
        Discovery fresh = new();
        fresh.Load(old.Discovery);
        fresh.Flags.ShouldBeEmpty();
        Discovery unknown = new();
        unknown.Load(new DiscoveryData { Flags = ["Skills", "Nonsense", "Everything"] });
        unknown.Flags.Count.ShouldBe(1);
    }

    [Test]
    public void TheLocationsTabIsNamedWithoutACountAndComesBackAsNewWhenSomethingIsFoundUntilItIsOpened()
    {
        MenuTabs.Title(MenuTab.Locations).ShouldBe("Locations");
        MenuTabs.Hotkey(MenuTab.Locations).ShouldBe("survey");
        Discovery found = new();
        found.Mark(MenuTab.Locations);
        found.IsFresh(MenuTab.Locations).ShouldBeFalse();
        found.Observe(new DiscoveryFacts { Located = true });
        found.IsFresh(MenuTab.Locations).ShouldBeTrue();
        found.Visit(MenuTab.Locations);
        found.IsFresh(MenuTab.Locations).ShouldBeFalse();
        found.Mark(MenuTab.Locations);
        found.IsFresh(MenuTab.Locations).ShouldBeTrue();
    }

    [Test]
    public void AnOldSaveWithTheMapFlagStillShowsTheLocationsTab()
    {
        Discovery found = new();
        found.Load(new DiscoveryData { Flags = ["Map", "Skills"] });
        found.Has(DiscoveryFlag.Locations).ShouldBeTrue();
        DiscoveryRules.TabUnlocked(MenuTab.Locations, found).ShouldBeTrue();
        found.ToData().Flags.ShouldContain("Locations");
        found.ToData().Flags.ShouldNotContain("Map");
    }

    [Test]
    public void DepartedClientsKeepTheirDiscovery()
    {
        PlayerSave before = new() { Discovery = new DiscoveryData { Flags = ["Skills"] } };
        PlayerSave left = PlayerSave.Departed(before, null, [], [], 80f, 1, Vector2.Zero, -1);
        left.Discovery.ShouldBe(before.Discovery);
    }

    [Test]
    public void ItemsRaiseTheFlagsOfTheirMechanic()
    {
        Discovery found = new();
        found.SeeItem("scrap");
        found.Has(DiscoveryFlag.Items).ShouldBeTrue();
        found.Has(DiscoveryFlag.Flashlight).ShouldBeFalse();
        found.SeeItem("flashlight");
        found.SeeItem("planks");
        found.SeeItem("pistol");
        found.SeeItem("bandage");
        found.SeeItem(note);
        foreach (DiscoveryFlag flag in new[] { DiscoveryFlag.Flashlight, DiscoveryFlag.Barricade, DiscoveryFlag.Reload, DiscoveryFlag.Heal, DiscoveryFlag.Notes })
        {
            found.Has(flag).ShouldBeTrue(flag.ToString());
        }

        found.SeeItem("scrap").ShouldBeFalse();
    }

    [Test]
    public void ARecipeIsListedOnlyOnceItsIngredientsWereHeld()
    {
        Recipe bandage = Recipes.Find("bandage")!;
        Discovery found = new();
        Known(bandage, found).ShouldBeFalse();
        found.SeeItem("cloth");
        Known(bandage, found).ShouldBeTrue();
        Recipe splint = Recipes.Find("splint")!;
        Known(splint, found).ShouldBeFalse();
        found.SeeItems(["planks", "tape"]);
        Known(splint, found).ShouldBeTrue();
    }

    [Test]
    public void AStationOrSourceRecipeNeedsItsRevealToo()
    {
        Recipe meal = Recipes.Find("meal")!;
        Discovery found = new();
        found.SeeItems(["beans", "water"]);
        Known(meal, found, station: false).ShouldBeFalse();
        Known(meal, found, station: true).ShouldBeTrue();
        Recipe rifle = Recipes.Find("huntingrifle")!;
        found.SeeItems(rifle.Inputs.Keys);
        rifle.Source.ShouldNotBeNull();
        Known(rifle, found, station: true, source: false).ShouldBeFalse();
        Known(rifle, found, station: true, source: true).ShouldBeTrue();
        Discovery everything = new();
        everything.UnlockAll();
        Known(rifle, everything).ShouldBeTrue();
    }

    [Test]
    public void AKnownRecipeWithMissingItemsIsListedGreyedAndAnUnknownOneIsAbsent()
    {
        Discovery found = new();
        found.SeeItem("cloth");
        IReadOnlyList<Recipe> listed = DiscoveryRules.KnownRecipes(Recipes.All, found.HasSeen, _ => true, _ => true);
        listed.ShouldContain(r => r.Output == "bandage");
        listed.ShouldNotContain(r => r.Output == "splint");
        listed.Count.ShouldBeLessThan(Recipes.All.Count / 2);
        IReadOnlyList<CraftEntry> entries = CraftingModel.Build(listed, _ => "Missing materials", _ => 0);
        entries.ShouldAllBe(e => e.State == CraftState.Missing);
        entries.First(e => e.Recipe.Output == "bandage").Lines.ShouldAllBe(l => l.Have == 0);
        CraftingModel.Reason(entries[0]).ShouldBe("Short of materials");
    }

    [Test]
    public void FiltersAppearOnlyForALongList()
    {
        DiscoveryRules.ShowFilters(3).ShouldBeFalse();
        DiscoveryRules.ShowFilters(DiscoveryRules.FilterThreshold).ShouldBeFalse();
        DiscoveryRules.ShowFilters(DiscoveryRules.FilterThreshold + 1).ShouldBeTrue();
    }

    [Test]
    public void ProjectsAndModsAppearWhenTheirSourceIsKnown()
    {
        BaseProject project = BaseProjects.All.First(p => p.NeedsProject != null);
        HashSet<string> built = [];
        DiscoveryRules.ProjectRevealed(project, _ => true, built.Contains).ShouldBeFalse("it follows a project that is not built");
        built.Add(project.NeedsProject!);
        if (project.AlsoNeedsProject != null)
        {
            built.Add(project.AlsoNeedsProject);
        }

        DiscoveryRules.ProjectRevealed(project, _ => true, built.Contains).ShouldBeTrue();
        DiscoveryRules.ProjectRevealed(project, _ => false, built.Contains).ShouldBeFalse();
        built.Add(project.Id);
        DiscoveryRules.ProjectRevealed(project, _ => false, built.Contains).ShouldBeTrue("a built project is always listed");
        WeaponMod mod = ModRules.All[0];
        Discovery found = new();
        DiscoveryRules.ModKnown(mod, found.HasSeen, _ => true).ShouldBeFalse();
        found.SeeItems(mod.Cost.Keys);
        DiscoveryRules.ModKnown(mod, found.HasSeen, _ => true).ShouldBeTrue();
    }

    [Test]
    public void LockedTabsHaveHotkeysThatDoNothing()
    {
        Discovery found = new();
        foreach (MenuTab tab in MenuTabs.Order.Where(t => MenuTabs.Hotkey(t) != null))
        {
            DiscoveryRules.TabUnlocked(tab, found).ShouldBe(tab == MenuTab.Inventory, tab.ToString());
        }

        IReadOnlyList<MenuTab> shown = DiscoveryRules.VisibleTabs(found);
        MenuTabs.Step(MenuTab.Inventory, 1, shown).ShouldBe(MenuTab.Settings);
        MenuTabs.Step(MenuTab.Settings, 1, shown).ShouldBe(MenuTab.Character);
        MenuTabs.Step(MenuTab.Character, -1, shown).ShouldBe(MenuTab.Settings);
        MenuTabs.Step(MenuTab.Journal, 1, shown).ShouldBe(MenuTab.Character, "a tab that is not shown steps to the first");
        MenuMemory.Reset();
        MenuMemory.Remember(MenuTab.Crafting);
        MenuMemory.Opening(shown).ShouldBe(MenuTab.Character);
        MenuMemory.Remember(MenuTab.Inventory);
        MenuMemory.Opening(shown).ShouldBe(MenuTab.Inventory);
        MenuMemory.Reset();
    }

    [Test]
    public void TheHintLinesListOnlyUnlockedKeys()
    {
        string Label(string action) => action switch { "interact" => "G", "move_up" => "W", "move_left" => "A", "move_down" => "S", "move_right" => "D", _ => "Z" };
        Discovery found = new();
        string start = string.Join('\n', KeyBindings.PauseHints(Label, action => DiscoveryRules.ActionUnlocked(action, found)));
        start.ShouldContain("Move  WASD");
        start.ShouldContain("Interact  G");
        start.ShouldContain("Open or close door  Z");
        start.ShouldContain("Inventory  Z");
        start.ShouldContain("Pause  Esc");
        foreach (string hidden in new[] { "Sprint", "Flashlight", "Barricade", "Push furniture", "Heal", "Items", "Map", "People", "Skills", "Journal", "Reload", "Party" })
        {
            start.ShouldNotContain(hidden);
        }

        found.Raise(DiscoveryFlag.Sprint);
        found.Raise(DiscoveryFlag.Skills);
        found.SeeItem("flashlight");
        string later = string.Join('\n', KeyBindings.PauseHints(Label, action => DiscoveryRules.ActionUnlocked(action, found)));
        later.ShouldContain("Sprint  Z");
        later.ShouldContain("Skills  Z");
        later.ShouldContain("Flashlight  Z");
        later.ShouldContain("Items  1 to 8");
        later.ShouldNotContain("Journal");
        KeyBindings.PauseHints(Label).Count.ShouldBeGreaterThan(5);
        string.Join('\n', KeyBindings.PauseHints(Label)).ShouldContain("Journal  Z");
    }

    [Test]
    public void LabelsNameNoTotalBeforeDiscovery()
    {
        for (int section = 0; section < 7; section++)
        {
            JournalSections.Name(section).ShouldNotContain("/");
            JournalSections.Name(section).ShouldNotContain(" of ");
            JournalSections.Name(section).Any(char.IsDigit).ShouldBeFalse();
            JournalPage.Label(section).ShouldBe(JournalSections.Name(section));
        }

        ProgressStats progress = new();
        IReadOnlyList<(string Label, string Value)> empty = StatsRows.Build(new Dictionary<PlayStat, int>(), progress, 12.0, "Normal");
        empty.Select(r => r.Label).ShouldBe(["Play time", "Difficulty"]);
        StatsRows.Record(new Dictionary<PlayStat, int>(), progress, 12.0).ShouldBeEmpty();
        Dictionary<PlayStat, int> stats = new() { [PlayStat.Kills] = 4, [PlayStat.ElitesKilled] = 1, [PlayStat.Notes] = 2, [PlayStat.Districts] = 3, [PlayStat.Survivors] = 1 };
        progress.AddKill(ZombieKind.Walker);
        IReadOnlyList<(string Label, string Value)> rows = StatsRows.Build(stats, progress, 300.0, "Hard");
        rows.Select(r => r.Label).ShouldBe(["Play time", "Zombies put down", "Guardians killed", "Survivors recruited", "Notes read", "Districts visited", "Difficulty"]);
        rows.ShouldAllBe(r => !r.Value.Contains(" of ", StringComparison.Ordinal) && !r.Value.Contains('/'));
        StatsRows.Record(stats, progress, 300.0).Select(r => r.Label).ShouldBe(["Zombies put down", "Play time"]);
        PeopleText.SurvivorsHeader(2, 5, false).ShouldBe("Survivors  2");
        PeopleText.SurvivorsHeader(2, 5, true).ShouldBe("Survivors  2 of 5");
        PeopleText.SpecialistsHeader(1).ShouldNotContain(" of ");
        PeopleText.Effects(0, 0, 0, 0, 0f, 90.0).ShouldBeEmpty();
        PeopleText.Effects(2, 0, 0, 0, 0f, 90.0).ShouldBe("Guard strength 2");
        CraftingModel.StatusText(true, true, 3).ShouldNotContain(" of ");
        CraftingModel.StatusText(false, false, 0).ShouldContain("base");
        ContractText.Counters(0, 0, 0, 0).ShouldBeEmpty();
        ContractText.Counters(1, 0, 2, 0).ShouldBe("Active jobs 1    Given up 2");
        ContractRules.ShownLevels(1).ShouldBe(2);
        ContractRules.ShownLevels(ContractRules.MaxLevel).ShouldBe(ContractRules.MaxLevel);
        SaveSummary.Line(new SaveData { PlayTime = 3725, Upgrades = ["a", "b"], ManorReached = true, HordesSurvived = 5 }).ShouldBe("Day 1   01:02:05");
    }

    [Test]
    public void SkillsShowOnceTrainedAndListOnlyTheNextPerk()
    {
        SkillRules.Shown(0).ShouldBeFalse();
        SkillRules.Shown(2).ShouldBeTrue();
        SkillRules.ShownPerks(SkillKind.Melee, 0).Count.ShouldBe(1);
        SkillRules.ShownPerks(SkillKind.Melee, 2).Count.ShouldBe(1);
        SkillRules.ShownPerks(SkillKind.Melee, 3).Count.ShouldBe(2);
        SkillRules.ShownPerks(SkillKind.Melee, 3)[0].Level.ShouldBe(3);
        SkillRules.ShownPerks(SkillKind.Melee, 10).Count.ShouldBe(4);
    }

    [Test]
    public void DifficultyDescriptionsHideLaterMechanics()
    {
        foreach (DifficultyRules rules in DifficultyRules.All)
        {
            rules.Description.ShouldNotContain("raid", Case.Insensitive);
            rules.Description.ShouldNotContain("survivors", Case.Insensitive);
        }
    }

    [Test]
    public void TheNinthRoundShowsItselfOnlyAfterItsThingsAreMet()
    {
        Discovery fresh = new();
        foreach (Recipe recipe in ItemCatalogNinth.Made)
        {
            Known(recipe, fresh).ShouldBeFalse(recipe.Output);
            Discovery partly = new();
            partly.SeeItems(recipe.Inputs.Keys.Skip(1));
            Known(recipe, partly).ShouldBeFalse(recipe.Output);
            Discovery full = new();
            full.SeeItems(recipe.Inputs.Keys);
            Known(recipe, full).ShouldBeTrue(recipe.Output);
            Known(recipe, full, station: false).ShouldBe(recipe.Station == null, recipe.Output);
        }

        HintContext nothing = new(0.2, false, false, new Dictionary<PlayStat, int>());
        HintPlanNinth.All.ShouldAllBe(h => !h.When(nothing), "no hint of the ninth round before anything is met");
        HintContext cooking = new(30, false, false, new Dictionary<PlayStat, int>()) { HasMet = id => id == "campstove" };
        HintPlanNinth.All.Where(h => h.When(cooking)).Select(h => h.Id).ShouldBe(["campstove"]);
    }
}
