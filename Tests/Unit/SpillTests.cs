namespace Markwardt.ZombieSurvival;

public class SpillTests(Node testScene) : TestClass(testScene)
{
    private static Inventory Full(string id = "scrap")
    {
        Inventory bag = new();
        for (int i = 0; i < Inventory.SlotCount; i++)
        {
            bag.Slots[i] = ItemStack.Create(id, ItemCatalog.Get(id).MaxStack);
        }

        return bag;
    }

    private static int Lying(SpillState spills, string id)
        => spills.Bundles.SelectMany(b => b.Items).Where(s => s.Id == id).Sum(s => s.Count);

    [Test]
    public void ASingleItemGoesIntoTheBagAsItWasAndAFullBagHandsItBack()
    {
        ItemStack worn = new() { Id = "pistol", Durability = 7, Loaded = 3 };
        Inventory bag = new();
        bag.Put(worn).ShouldBe(0);
        bag.Slots[0].ShouldBe(worn);
        Full().Put(worn).ShouldBe(1);
        Full().RoomFor("pistol").ShouldBe(0);
        bag.RoomFor("pistol").ShouldBe(Inventory.SlotCount - 1);
    }

    [Test]
    public void AnOldSavesHeldWeaponBesideAFullBagIsHandedBack()
    {
        ItemStack bat = ItemStack.Create("bat");
        new Inventory().Load(Full().ToData() with { Equipped = bat }).ShouldBe([bat]);
        new Inventory().Load(new InventoryData { Equipped = bat }).ShouldBeEmpty();
    }

    [Test]
    public void LootStacksKeepEveryCountAndLeaveOutUnknownItems()
    {
        List<ItemStack> stacks = SpillState.Stacks([("scrap", 25), ("pistol", 2), ("no_such_item", 3), ("beans", 0)]);
        stacks.Select(s => (s.Id, s.Count)).ShouldBe([("scrap", 25), ("pistol", 1), ("pistol", 1)]);
    }

    [Test]
    public void CloseDropsShareABundleAndFarOrOtherZoneDropsDoNot()
    {
        SpillState spills = new();
        spills.Drop(1, new Vector2(100, 280), SpillState.Stacks([("scrap", 4)]));
        spills.Drop(1, new Vector2(110, 282), SpillState.Stacks([("scrap", 3), ("pistol", 1)]));
        spills.Drop(1, new Vector2(300, 280), SpillState.Stacks([("beans", 1)]));
        spills.Drop(2, new Vector2(100, 280), SpillState.Stacks([("beans", 1)]));
        spills.Bundles.Count.ShouldBe(3);
        spills.Bundles[0].Items.Select(s => (s.Id, s.Count)).ShouldBe([("scrap", 7), ("pistol", 1)]);
    }

    [Test]
    public void PickingUpTakesWhatFitsAndLeavesTheRestOnce()
    {
        SpillState spills = new();
        spills.Drop(0, Vector2.Zero, [.. SpillState.Stacks([("beans", 3)]), new ItemStack { Id = "pistol", Loaded = 5 }]);
        int id = spills.Bundles[0].Id;
        Inventory bag = Full();
        bag.Slots[0] = null;
        List<ItemStack> first = spills.Take(id, bag);
        first.Sum(s => s.Count).ShouldBeGreaterThan(0);
        Inventory second = Full();
        spills.Take(id, second).ShouldBeEmpty();
        (first.Where(s => s.Id == "beans").Sum(s => s.Count) + Lying(spills, "beans")).ShouldBe(3);
        spills.Take(id, new Inventory()).Count.ShouldBeGreaterThan(0);
        spills.Bundles.ShouldBeEmpty();
        spills.Take(id, new Inventory()).ShouldBeEmpty();
    }

    [Test]
    public void TwoPlayersGrabbingOneBundleGetItOnlyOnce()
    {
        SpillState spills = new();
        spills.Drop(0, Vector2.Zero, SpillState.Stacks([("scrap", 8)]));
        int id = spills.Bundles[0].Id;
        Inventory one = new();
        Inventory two = new();
        spills.Take(id, one);
        spills.Take(id, two);
        one.CountOf("scrap").ShouldBe(8);
        two.CountOf("scrap").ShouldBe(0);
    }

    [Test]
    public void LootOwedToAClientWhoLeavesIsInTheirBagOrLeftOver()
    {
        OwedLoot owed = new();
        int grant = owed.Add(7, SpillState.Stacks([("beans", 2)]));
        owed.Add(8, SpillState.Stacks([("scrap", 1)]));
        (InventoryData bag, List<ItemStack> over) = owed.Applied(7, new InventoryData());
        bag.Slots.Where(s => s != null).Sum(s => s!.Count).ShouldBe(2);
        over.ShouldBeEmpty();
        owed.Applied(7, Full().ToData()).Over.Select(s => (s.Id, s.Count)).ShouldBe([("beans", 2)]);
        owed.Settle(grant, 8).ShouldBeFalse();
        owed.Settle(grant, 7).ShouldBeTrue();
        owed.Settle(grant, 7).ShouldBeFalse();
        owed.Applied(7, new InventoryData()).Bag.Slots.ShouldAllBe(s => s == null);
        owed.Forget(8);
        owed.Applied(8, new InventoryData()).Bag.Slots.ShouldAllBe(s => s == null);
    }

    [Test]
    public void TheNumberOfBundlesStaysBoundedWithoutLosingWhatIsNearby()
    {
        SpillState spills = new();
        for (int i = 0; i < SpillState.MaxBundles + 30; i++)
        {
            spills.Drop(3, new Vector2(100 + (i * 50), 280), SpillState.Stacks([("scrap", 1)]));
        }

        spills.Bundles.Count.ShouldBe(SpillState.MaxBundles);
        Lying(spills, "scrap").ShouldBe(SpillState.MaxBundles + 30);
    }

    [Test]
    public void BundlesRoundTripThroughTheSaveAndOldSavesLoadWithNone()
    {
        SpillState spills = new();
        spills.Drop(2, new Vector2(40, 280), [new ItemStack { Id = "pistol", Durability = 9, Loaded = 4, Mods = "scope" }]);
        string json = JsonSerializer.Serialize(new SaveData { Spills = spills.ToData() });
        SaveData back = JsonSerializer.Deserialize<SaveData>(json)!;
        SpillState loaded = new();
        loaded.Load(back.Spills, 10);
        loaded.Bundles.Single().Items.Single().ShouldBe(spills.Bundles[0].Items[0]);
        loaded.Bundles[0].Position.ShouldBe(new Vector2(40, 280));
        loaded.Drop(5, Vector2.Zero, SpillState.Stacks([("beans", 1)]));
        loaded.Bundles.Select(b => b.Id).Distinct().Count().ShouldBe(2);
        JsonSerializer.Deserialize<SaveData>("{\"Seed\":4}")!.Spills.ShouldBeEmpty();
        loaded.Load(back.Spills, 2);
        loaded.Bundles.ShouldBeEmpty();
    }

    [Test]
    public void TheBundleLooksLikeWhatItHoldsAndEveryLookIsPainted()
    {
        SpillState.LookOf(SpillState.Stacks([("beans", 2)])).ShouldBe(SpillLook.Food);
        SpillState.LookOf(SpillState.Stacks([("ammo_9mm", 5), ("arrow", 2)])).ShouldBe(SpillLook.Ammo);
        SpillState.LookOf(SpillState.Stacks([("bat", 1)])).ShouldBe(SpillLook.Tools);
        SpillState.LookOf(SpillState.Stacks([("bandage", 1)])).ShouldBe(SpillLook.Medicine);
        SpillState.LookOf(SpillState.Stacks([("bandage", 1), ("beans", 1)])).ShouldBe(SpillLook.Mixed);
        foreach (SpillLook look in Enum.GetValues<SpillLook>())
        {
            PixelCanvas art = SpillArt.Paint(look);
            Enumerable.Range(0, art.Width).Count(x => art.Get(x, art.Height - 2).A > 0.5f).ShouldBeGreaterThan(6);
        }
    }
}
