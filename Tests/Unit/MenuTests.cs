namespace Markwardt.ZombieSurvival;

public class MenuTests(Node testScene) : TestClass(testScene)
{
    private static readonly CityMap city = TestCities.Get(15);

    [Test]
    public void EveryZoneOfTheCityHasARealDistrictAndPlace()
    {
        foreach (ZoneInfo zone in city.Zones)
        {
            MenuHeaderInfo info = MenuHeader.Describe(city, zone.Id, 9.5f, 3, WorldEventKind.None);
            info.District.ShouldNotBeNullOrWhiteSpace();
            info.Place.ShouldNotBeNullOrWhiteSpace();
            info.Clock.ShouldBe("09:30");
        }
    }

    [Test]
    public void StreetsNameTheirDistrict()
    {
        MenuHeader.Describe(city, 0, 12f, 1, WorldEventKind.None).District.ShouldBe(city.Info(city.Zones[0].District)!.Name);
        MenuHeader.Describe(city, CityMap.StreetCount - 1, 12f, 1, WorldEventKind.None).District.ShouldBe("Residential Suburbs");
        foreach (District district in new[] { District.Downtown, District.Medical, District.Military, District.Industrial, District.Waterfront, District.OldTown })
        {
            MenuHeader.Describe(city, CityMap.StreetZoneOf(district), 12f, 1, WorldEventKind.None).District.ShouldBe(city.Info(district)!.Name);
        }
    }

    [Test]
    public void TunnelsShowWhatKindTheyAre()
    {
        MenuHeader.Describe(city, city.TunnelInto(District.Downtown), 1f, 1, WorldEventKind.None).District.ShouldBe("Subway Tunnel");
        MenuHeader.Describe(city, city.TunnelInto(District.Military), 1f, 1, WorldEventKind.None).District.ShouldBe("Sewers");
        MenuHeader.Describe(city, city.TunnelInto(District.Industrial), 1f, 1, WorldEventKind.None).District.ShouldBe("Sewers");
        MenuHeader.Describe(city, city.TunnelInto(District.Waterfront), 1f, 1, WorldEventKind.None).District.ShouldBe("Large Sewer");
        MenuHeader.Describe(city, city.TunnelInto(District.OldTown), 1f, 1, WorldEventKind.None).District.ShouldBe("Catacombs");
        MenuHeader.Describe(city, city.TunnelInto(District.Downtown), 1f, 1, WorldEventKind.None).Place.ShouldContain("Downtown");
    }

    [Test]
    public void RoomsTakeTheDistrictOfTheirStreetAndNameTheBuilding()
    {
        foreach (ZoneInfo room in city.Zones.Where(z => z.IsRoom).Take(60))
        {
            BuildingInfo building = city.Buildings[room.BuildingId];
            int street = building.IsManor ? city.Manor.StreetZone : building.Street;
            MenuHeaderInfo info = MenuHeader.Describe(city, room.Id, 20f, 2, WorldEventKind.None);
            info.District.ShouldBe(MenuHeader.DistrictName(city, city.Zones[street].District));
            info.Place.ShouldContain(building.Name);
        }

        ZoneInfo manor = city.Zones.First(z => z.IsRoom && city.Buildings[z.BuildingId].IsManor);
        MenuHeader.Describe(city, manor.Id, 20f, 2, WorldEventKind.None).Place.ShouldContain("Manor");
    }

    [Test]
    public void TheYardNamesItsDistrict()
    {
        MenuHeaderInfo info = MenuHeader.Describe(city, city.Manor.YardZone, 7f, 4, WorldEventKind.None);
        info.District.ShouldBe(MenuHeader.DistrictName(city, city.Zones[city.Manor.YardZone].District));
        info.Place.ShouldNotBeNullOrWhiteSpace();
    }

    [Test]
    public void WeatherClockAndDayAreFormatted()
    {
        MenuHeader.WeatherText(WorldEventKind.Storm).ShouldBe("Storm");
        MenuHeader.WeatherText(WorldEventKind.ColdSnap).ShouldBe("Cold snap");
        MenuHeader.WeatherText(WorldEventKind.Blackout).ShouldBe("Blackout");
        MenuHeader.WeatherText(WorldEventKind.Convoy).ShouldBe(string.Empty);
        MenuHeader.ClockText(0f).ShouldBe("00:00");
        MenuHeader.ClockText(23.99f).ShouldBe("23:59");
        MenuHeader.ClockText(13.25f).ShouldBe("13:15");
        MenuHeader.Describe(city, 0, 1f, 0, WorldEventKind.Storm).Day.ShouldBe(1);
        MenuHeader.Describe(city, 0, 1f, 5, WorldEventKind.Storm).Weather.ShouldBe("Storm");
    }

    [Test]
    public void TabsRunInOrderAndWrap()
    {
        MenuTabs.Order.Count.ShouldBe(9);
        MenuTabs.Order[0].ShouldBe(MenuTab.Character);
        MenuTabs.Order[^1].ShouldBe(MenuTab.Settings);
        MenuTabs.Step(MenuTab.Character, -1).ShouldBe(MenuTab.Settings);
        MenuTabs.Step(MenuTab.Settings, 1).ShouldBe(MenuTab.Character);
        MenuTabs.Step(MenuTab.Inventory, 2).ShouldBe(MenuTab.Skills);
        MenuTabs.Step(MenuTab.Skills, -10).ShouldBe(MenuTabs.Step(MenuTab.Skills, -1));
        MenuTabs.FromIndex(99).ShouldBe(MenuTab.Character);
        MenuTabs.FromIndex(4).ShouldBe(MenuTab.Journal);
    }

    [Test]
    public void TheMenuRemembersTheLastTab()
    {
        MenuMemory.Reset();
        MenuMemory.Opening().ShouldBe(MenuTab.Character);
        MenuMemory.Remember(MenuTab.Crafting);
        MenuMemory.Opening().ShouldBe(MenuTab.Crafting);
        MenuMemory.Remember(MenuTab.Locations);
        MenuMemory.Last.ShouldBe(MenuTab.Locations);
        MenuMemory.Reset();
        MenuMemory.Last.ShouldBeNull();
    }

    [Test]
    public void KeyHintsFollowTheBindingsAndTheSetting()
    {
        Func<string, string> labels = name => name == "inventory" ? "Q" : name.ToUpperInvariant();
        MenuTabs.Hint(MenuTab.Inventory, labels, true).ShouldBe("Q");
        MenuTabs.Hint(MenuTab.Skills, labels, true).ShouldBe("SKILLS");
        MenuTabs.Hint(MenuTab.Inventory, labels, false).ShouldBe(string.Empty);
        MenuTabs.Hint(MenuTab.Crafting, labels, true).ShouldBe(string.Empty);
        MenuTabs.Hotkey(MenuTab.Locations).ShouldBe("survey");
        MenuTabs.Hotkey(MenuTab.Base).ShouldBe("base");
        KeyBindings.Catalog.First(a => a.Name == "base").Defaults.ShouldBe(new[] { Key.H });
        KeyBindings.Catalog.Select(a => a.Defaults.Where(k => k != Key.None)).SelectMany(k => k).Count(k => k == Key.H).ShouldBe(1, "no other action uses H");
        foreach (string action in MenuTabs.Order.Select(MenuTabs.Hotkey).OfType<string>())
        {
            KeyBindings.Catalog.ShouldContain(a => a.Name == action);
        }
    }

    [Test]
    public void TheFrameAlwaysFitsTheScreen()
    {
        Vector2 screen = new(640f, 360f);
        foreach (float factor in new[] { 1f, 1.25f, 1.5f })
        {
            MenuFit fit = MenuLayout.Fit(screen, factor);
            (fit.Size * fit.Scale).X.ShouldBeLessThanOrEqualTo(screen.X - (MenuLayout.Margin.X * 2f) + 0.01f);
            (fit.Size * fit.Scale).Y.ShouldBeLessThanOrEqualTo(screen.Y - (MenuLayout.Margin.Y * 2f) + 0.01f);
            fit.Position.X.ShouldBeGreaterThanOrEqualTo(0f);
            fit.Position.Y.ShouldBeGreaterThanOrEqualTo(0f);
            fit.Scale.ShouldBe(factor);
        }

        MenuLayout.Fit(screen, 1f).Compact.ShouldBeFalse();
        MenuLayout.Fit(screen, 1.5f).Compact.ShouldBeTrue();
        MenuLayout.Fit(screen, 1.25f).Compact.ShouldBeTrue();
        MenuLayout.PageWidth(100f).ShouldBeGreaterThan(0f);
        MenuLayout.Fit(Vector2.Zero, 1f).Size.ShouldBe(Vector2.Zero);
    }

    [Test]
    public void SharedBuildersShrinkToThePageWidth()
    {
        MenuMetrics.Fit(540f).ShouldBe(540f);
        MenuMetrics.PageWidth = 400f;
        try
        {
            MenuMetrics.Fit(540f).ShouldBe(400f - MenuMetrics.ScrollBarWidth - MenuMetrics.PageInset);
            MenuMetrics.Fit(300f).ShouldBe(300f);
        }
        finally
        {
            MenuMetrics.PageWidth = 0f;
        }
    }

    [Test]
    public void RecipesAreGroupedByWhatTheyMake()
    {
        IReadOnlyList<CraftEntry> entries = CraftingModel.Build(Recipes.All, _ => "Only at the base", _ => 0);
        entries.Count.ShouldBe(Recipes.All.Count);
        CraftingModel.CategoryOf(Recipes.Find("bandage")!).ShouldBe("Medicine");
        CraftingModel.CategoryOf(Recipes.Find("meal")!).ShouldBe("Food and drink");
        CraftingModel.CategoryOf(Recipes.Find("spikedbat")!).ShouldBe("Weapons");
        CraftingModel.CategoryOf(Recipes.Find("bodyarmor")!).ShouldBe("Armor");
        CraftingModel.CategoryOf(Recipes.Find("rope")!).ShouldBe("Materials");
        IReadOnlyList<CraftGroup> groups = CraftingModel.Group(entries, new CraftFilter());
        groups.Select(g => g.Category).ShouldBe(CraftingModel.Categories.Where(c => entries.Any(e => e.Category == c)).ToList());
        groups.Sum(g => g.Entries.Count).ShouldBe(entries.Count);
    }

    [Test]
    public void AvailabilityComesFromTheBlocker()
    {
        CraftingModel.StateOf(null).ShouldBe(CraftState.Ready);
        CraftingModel.StateOf("Missing materials").ShouldBe(CraftState.Missing);
        CraftingModel.StateOf("Only at the base").ShouldBe(CraftState.Locked);
        CraftingModel.StateOf("Needs the Workbench").ShouldBe(CraftState.Locked);
        Recipe bandage = Recipes.Find("bandage")!;
        IReadOnlyList<CraftEntry> entries = CraftingModel.Build([bandage], _ => "Missing materials", _ => 1);
        entries[0].Lines.Single().ShouldBe(new CraftLine("cloth", "Cloth", 1, 3));
        entries[0].Lines.Single().Enough.ShouldBeFalse();
        CraftingModel.Reason(entries[0]).ShouldBe("Short of materials");
        CraftingModel.Reason(CraftingModel.Build([bandage], _ => null, _ => 9)[0]).ShouldBeNull();
        CraftingModel.StationName(Recipes.Find("meal")!).ShouldNotBeNull();
        CraftingModel.StationName(bandage).ShouldBeNull();
    }

    [Test]
    public void FiltersNarrowTheListAndPutWhatCanBeMadeFirst()
    {
        IReadOnlyList<CraftEntry> entries = CraftingModel.Build(Recipes.All, recipe => recipe.Output == "bandage" ? null : recipe.Output == "splint" ? "Missing materials" : "Only at the base", _ => 0);
        IReadOnlyList<CraftGroup> medicine = CraftingModel.Group(entries, new CraftFilter("Medicine"));
        medicine.Count.ShouldBe(1);
        medicine[0].Entries[0].Recipe.Output.ShouldBe("bandage");
        medicine[0].Entries[1].State.ShouldBe(CraftState.Missing);
        medicine[0].Entries.Select(e => e.State).ShouldBe(medicine[0].Entries.Select(e => e.State).Order());
        IReadOnlyList<CraftGroup> ready = CraftingModel.Group(entries, new CraftFilter(null, true));
        ready.Sum(g => g.Entries.Count).ShouldBe(1);
        CraftingModel.ReadyCount(entries).ShouldBe(1);
        IReadOnlyList<CraftGroup> usingCloth = CraftingModel.Group(entries, new CraftFilter(null, false, "cloth"));
        usingCloth.SelectMany(g => g.Entries).ShouldAllBe(e => e.Recipe.Output == "cloth" || e.Lines.Any(l => l.Id == "cloth"));
        usingCloth.SelectMany(g => g.Entries).Count().ShouldBeGreaterThan(3);
        CraftingModel.Group(entries, new CraftFilter("Nothing")).ShouldBeEmpty();
    }

    [Test]
    public void TheBagGridHasEightQuickSlots()
    {
        Inventory bag = new();
        bag.Add("bat");
        bag.Add("bandage", 3);
        bag.Equip(0);
        IReadOnlyList<BagCell> cells = InventoryModel.Cells(bag);
        cells.Count.ShouldBe(Inventory.SlotCount);
        cells.Count(c => c.Quick).ShouldBe(8);
        cells[0].Held.ShouldBeTrue();
        cells[0].QuickNumber.ShouldBe(1);
        cells[8].Quick.ShouldBeFalse();
        InventoryModel.Used(bag).ShouldBe(2);
        InventoryModel.Heading(bag).ShouldBe("Bag  2 / 16");
    }

    [Test]
    public void TheMainButtonSaysWhatItDoes()
    {
        InventoryModel.Verb(ItemStack.Create("bat"), false).ShouldBe("Equip");
        InventoryModel.Verb(ItemStack.Create("bat"), true).ShouldBe("Put away");
        InventoryModel.Verb(ItemStack.Create("bandage"), false).ShouldBe("Use");
        InventoryModel.Verb(ItemStack.Create("flashlight"), false).ShouldBe("Switch");
        InventoryModel.Verb(ItemStack.Create(ArmorRules.All[0].Id), false).ShouldBe("Wear");
        InventoryModel.Verb(ItemStack.Create("note01"), false).ShouldBe("Read");
        InventoryModel.CountText(ItemStack.Create("bandage", 4)).ShouldBe("4");
        InventoryModel.CountText(ItemStack.Create("bat")).ShouldBe(string.Empty);
        InventoryModel.Condition(ItemStack.Create("bat")).ShouldBe(1f);
        InventoryModel.Condition(ItemStack.Create("bandage")).ShouldBeNull();
    }

    [Test]
    public void ItemsMoveToQuickSlotsAndTheHeldWeaponFollows()
    {
        Inventory bag = new();
        bag.Add("bandage", 2);
        bag.Slots[10] = ItemStack.Create("bat");
        bag.Equip(10);
        bag.HeldSlot.ShouldBe(10);
        InventoryModel.MoveToQuick(bag, 10, 3).ShouldBeTrue();
        bag.Slots[2]!.Id.ShouldBe("bat");
        bag.HeldSlot.ShouldBe(2);
        bag.Equipped!.Id.ShouldBe("bat");
        InventoryModel.MoveToQuick(bag, 2, 1).ShouldBeTrue();
        bag.Slots[0]!.Id.ShouldBe("bat");
        bag.Slots[2]!.Id.ShouldBe("bandage");
        bag.Slots[10].ShouldBeNull();
        bag.HeldSlot.ShouldBe(0);
        InventoryModel.MoveToQuick(bag, 0, 1).ShouldBeFalse();
        InventoryModel.MoveToQuick(bag, 5, 2).ShouldBeFalse();
        InventoryModel.MoveToQuick(bag, 0, 9).ShouldBeFalse();
        bag.Swap(0, 99).ShouldBeFalse();
    }

    [Test]
    public void StatusesDescribeWhatIsWrong()
    {
        CharacterModel.Statuses(false, 0f, 1f).Single().Severity.ShouldBe(StatusSeverity.Good);
        IReadOnlyList<StatusLine> bad = CharacterModel.Statuses(true, 12.2f, 0.2f);
        bad.Select(s => s.Name).ShouldBe(["Sick", "Badly hurt"]);
        bad[0].Text.ShouldContain("13");
        bad.ShouldAllBe(s => s.Text.Length > 20);
        CharacterModel.Statuses(false, 0f, 0.5f).Single().Name.ShouldBe("Wounded");
        CharacterModel.HealthWord(1f).ShouldBe("Healthy");
        CharacterModel.HealthWord(0.7f).ShouldBe("Bruised");
        CharacterModel.HealthWord(0.3f).ShouldBe("Wounded");
        CharacterModel.HealthWord(0.1f).ShouldBe("Critical");
    }

    [Test]
    public void BarSegmentsRoundUpAndStayInRange()
    {
        CharacterModel.Segments(0f, 10).ShouldBe(0);
        CharacterModel.Segments(0.01f, 10).ShouldBe(1);
        CharacterModel.Segments(0.5f, 10).ShouldBe(5);
        CharacterModel.Segments(1f, 10).ShouldBe(10);
        CharacterModel.Segments(7f, 10).ShouldBe(10);
        CharacterModel.Segments(-1f, 10).ShouldBe(0);
        CharacterModel.LookSummary(new SurvivorLook { Female = true, HairStyle = 2, Headwear = 1 }).ShouldBe("Female, long hair, cap");
    }

    [Test]
    public void ADraftChangesNothingUntilItIsApplied()
    {
        SurvivorLook look = new SurvivorLook { Shirt = 2, Helmet = 1, Vest = 3 }.Normalized();
        AppearanceDraft draft = new(look);
        draft.Dirty.ShouldBeFalse();
        draft.Result().ShouldBeNull();
        draft.Set(look with { Shirt = 5, Female = true });
        draft.Dirty.ShouldBeTrue();
        draft.Result()!.Shirt.ShouldBe(5);
        draft.Result()!.Female.ShouldBeTrue();
        draft.Result()!.Helmet.ShouldBe(0);
        draft.Revert();
        draft.Dirty.ShouldBeFalse();
        draft.Current.Shirt.ShouldBe(2);
        draft.Set(look with { Shirt = 999 });
        draft.Current.Shirt.ShouldBeInRange(0, SurvivorLook.Shirts.Length - 1);
        draft.Set(look with { Helmet = 0, Vest = 0 });
        draft.Dirty.ShouldBeFalse();
    }

    [Test]
    public void AChosenLookSurvivesTheNetworkEncoding()
    {
        AppearanceDraft draft = new(new SurvivorLook());
        draft.Set(new SurvivorLook { Female = true, Skin = 4, HairStyle = 5, HairColor = 3, Shirt = 7, Pant = 2, Headwear = 2 });
        SurvivorLook sent = SurvivorLook.Decode(draft.Result()!.Encode());
        sent.ShouldBe(draft.Result()!);
    }
}
