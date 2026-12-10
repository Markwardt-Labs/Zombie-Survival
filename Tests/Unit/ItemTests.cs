namespace Markwardt.ZombieSurvival;

public class ItemTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void AddingStacksAndRemoving()
    {
        Inventory bag = new();
        bag.Add("bandage", 8).ShouldBe(0);
        bag.CountOf("bandage").ShouldBe(8);
        bag.Slots.Count(s => s != null).ShouldBe(2);
        bag.Remove("bandage", 3).ShouldBeTrue();
        bag.CountOf("bandage").ShouldBe(5);
        bag.Remove("bandage", 9).ShouldBeFalse();
    }

    [Test]
    public void FullBagReturnsLeftovers()
    {
        Inventory bag = new();
        for (int i = 0; i < Inventory.SlotCount; i++)
        {
            bag.Add("bat", 1);
        }

        bag.Add("bandage", 2).ShouldBe(2);
    }

    [Test]
    public void PressingAWeaponSlotHoldsItAndPressingAgainPutsItAway()
    {
        Inventory bag = new();
        bag.Add("bat");
        bag.Add("axe");
        bag.Add("bandage");
        bag.Equipped.ShouldBeNull();
        bag.Equip(0);
        bag.Equipped!.Id.ShouldBe("bat");
        bag.Equip(1);
        bag.Equipped!.Id.ShouldBe("axe");
        bag.Slots[0]!.Id.ShouldBe("bat");
        bag.Equip(2);
        bag.Equipped!.Id.ShouldBe("axe");
        bag.Equip(1);
        bag.Equipped.ShouldBeNull();
        bag.HeldSlot.ShouldBe(-1);
    }

    [Test]
    public void HeldWeaponsWearOutAndLeaveTheirSlot()
    {
        Inventory bag = new();
        bag.Add("bat");
        bag.Add("axe");
        bag.Equip(1);
        for (int i = 0; i < ItemCatalog.Get("axe").Durability - 1; i++)
        {
            bag.Wear().ShouldBeFalse();
        }

        bag.Wear().ShouldBeTrue();
        bag.Equipped.ShouldBeNull();
        bag.Slots[1].ShouldBeNull();
        bag.Slots[0]!.Id.ShouldBe("bat");
        bag.Add("bandage");
        bag.Equipped.ShouldBeNull();
    }

    [Test]
    public void DiscardingTheHeldWeaponDoesNotHoldWhatComesNext()
    {
        Inventory bag = new();
        bag.Add("bat");
        bag.Equip(0);
        bag.Slots[0] = null;
        bag.Add("axe");
        bag.Equipped.ShouldBeNull();
    }

    [Test]
    public void InventorySurvivesSaving()
    {
        Inventory bag = new();
        bag.Add("crowbar");
        bag.Equip(0);
        bag.Add("beans", 4);
        string json = JsonSerializer.Serialize(bag.ToData());
        Inventory loaded = new();
        loaded.Load(JsonSerializer.Deserialize<InventoryData>(json)!);
        loaded.Equipped!.Id.ShouldBe("crowbar");
        loaded.CountOf("beans").ShouldBe(4);
    }

    [Test]
    public void OlderSavesWithAWeaponOutsideTheBagStillHoldIt()
    {
        InventoryData data = new() { Slots = [ItemStack.Create("beans", 2)], Equipped = ItemStack.Create("axe") };
        Inventory loaded = new();
        loaded.Load(data);
        loaded.Equipped!.Id.ShouldBe("axe");
        loaded.CountOf("beans").ShouldBe(2);
    }

    [Test]
    public void LootIsDeterministicAndSensible()
    {
        foreach (ContainerKind kind in Enum.GetValues<ContainerKind>().Where(k => k != ContainerKind.None))
        {
            List<(string Id, int Count)> a = LootTable.Roll(SeededRandom.From(1, 2, 3), kind, BuildingType.Clinic);
            List<(string Id, int Count)> b = LootTable.Roll(SeededRandom.From(1, 2, 3), kind, BuildingType.Clinic);
            a.ShouldBe(b);
            foreach ((string id, int count) in a)
            {
                ItemCatalog.Exists(id).ShouldBeTrue();
                count.ShouldBeGreaterThan(0);
            }
        }

        int medicine = 0;
        for (int i = 0; i < 300; i++)
        {
            medicine += LootTable.Roll(new SeededRandom(i), ContainerKind.Medical, BuildingType.Clinic).Count(l => ItemCatalog.Get(l.Id).Kind == ItemKind.Medicine);
        }

        medicine.ShouldBeGreaterThan(200);
    }

    [Test]
    public void QuickHealPicksTheEverydayRemedyThenMedicineThenFoodAndNothingRisky()
    {
        Inventory bag = new();
        QuickHealRules.Pick(bag.Slots).ShouldBe(-1);
        bag.Add("hardcider");
        bag.Add("dentedcan");
        QuickHealRules.Pick(bag.Slots).ShouldBe(-1);
        bag.Add("sardines");
        QuickHealRules.Pick(bag.Slots).ShouldBe(2);
        bag.Add("pocketaid");
        QuickHealRules.Pick(bag.Slots).ShouldBe(3);
        bag.Add("bandage");
        QuickHealRules.Pick(bag.Slots).ShouldBe(4);
    }
}
