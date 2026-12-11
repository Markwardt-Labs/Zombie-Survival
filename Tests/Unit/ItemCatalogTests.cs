namespace Markwardt.ZombieSurvival;

public class ItemCatalogTests(Node testScene) : TestClass(testScene)
{
    private static readonly string[] originalIds =
    [
        "bat", "crowbar", "knife", "machete", "axe", "pipe", "pan", "hockey", "cleaver", "bandage", "medkit", "painkillers",
        "beans", "water", "bar", "soda", "planks", "scrap", "nails", "battery", "flashlight", "cloth",
    ];

    private static byte[] Pixels(string id)
        => ItemIcons.Icon(id).Image.GetData();

    [Test]
    public void CatalogHoldsTheOriginalItemsAndPlentyMore()
    {
        foreach (string id in originalIds)
        {
            ItemCatalog.Exists(id).ShouldBeTrue();
        }

        ItemCatalog.All.Count.ShouldBeGreaterThanOrEqualTo(originalIds.Length + 40);
    }

    [Test]
    public void IdsAreUniqueAndMatchTheirLookup()
    {
        ItemCatalog.All.Select(i => i.Id).Distinct().Count().ShouldBe(ItemCatalog.All.Count);
        foreach (ItemDef def in ItemCatalog.All)
        {
            ItemCatalog.Get(def.Id).ShouldBeSameAs(def);
            def.Id.ShouldNotBeNullOrWhiteSpace();
        }
    }

    [Test]
    public void EveryItemIsNamedAndDescribed()
    {
        foreach (ItemDef def in ItemCatalog.All)
        {
            def.Name.ShouldNotBeNullOrWhiteSpace();
            def.Description.ShouldNotBeNullOrWhiteSpace();
            def.Name.ShouldNotContain("\u2014");
            def.Description.ShouldNotContain("\u2014");
        }

        ItemCatalog.All.Select(i => i.Name).Distinct().Count().ShouldBe(ItemCatalog.All.Count);
    }

    [Test]
    public void EveryItemHasAStackSize()
    {
        foreach (ItemDef def in ItemCatalog.All)
        {
            def.MaxStack.ShouldBeGreaterThanOrEqualTo(1);
            if (def.IsWeapon || def.IsTool)
            {
                def.MaxStack.ShouldBe(1);
            }
        }
    }

    [Test]
    public void EveryWeaponHasCombatStats()
    {
        List<ItemDef> weapons = ItemCatalog.All.Where(i => i.IsWeapon).ToList();
        weapons.Count.ShouldBeGreaterThanOrEqualTo(20);
        foreach (ItemDef weapon in weapons)
        {
            weapon.Damage.ShouldBeGreaterThan(0f);
            weapon.Reach.ShouldBeGreaterThan(0f);
            weapon.Cooldown.ShouldBeGreaterThan(0f);
            weapon.Durability.ShouldBeGreaterThan(0);
            weapon.Style.ShouldNotBe(WeaponStyle.None);
        }
    }

    [Test]
    public void UsableItemsDoSomething()
    {
        foreach (ItemDef def in ItemCatalog.All.Where(i => i.IsUsable))
        {
            (def.Heal > 0f || def.Stamina > 0f).ShouldBeTrue();
            def.Heal.ShouldBeLessThanOrEqualTo(PlayerActor.MaxHealth);
            def.Stamina.ShouldBeLessThanOrEqualTo(PlayerActor.MaxStamina);
        }
    }

    [Test]
    public void EveryItemHasItsOwnDrawnIcon()
    {
        byte[] fallback = Pixels("no-such-item");
        HashSet<string> seen = [];
        foreach (ItemDef def in ItemCatalog.All)
        {
            string iconId = LegendaryRules.IconOf(def.Id);
            PixelCanvas icon = ItemIcons.Icon(iconId);
            int opaque = 0;
            for (int y = 0; y < icon.Height; y++)
            {
                for (int x = 0; x < icon.Width; x++)
                {
                    if (icon.Get(x, y).A > 0f)
                    {
                        opaque++;
                    }
                }
            }

            opaque.ShouldBeGreaterThan(30, def.Id);
            Pixels(iconId).SequenceEqual(fallback).ShouldBeFalse(def.Id);
            if (iconId == def.Id)
            {
                seen.Add(Convert.ToHexString(Pixels(def.Id))).ShouldBeTrue($"{def.Id} duplicates another icon");
            }
        }
    }

    [Test]
    public void EveryLootEntryIsARealItem()
    {
        foreach (ContainerKind kind in Enum.GetValues<ContainerKind>())
        {
            foreach (string id in LootTable.Entries(kind).Select(e => e.Id))
            {
                ItemCatalog.Exists(id).ShouldBeTrue($"{kind} lists unknown item {id}");
            }

            LootTable.Entries(kind).Select(e => e.Id).Distinct().Count().ShouldBe(LootTable.Entries(kind).Count, $"{kind} repeats an item");
            LootTable.Entries(kind).ShouldAllBe(e => e.Weight > 0f);
        }
    }

    [Test]
    public void EveryNewItemCanBeFound()
    {
        HashSet<string> droppable = [];
        foreach (ContainerKind kind in Enum.GetValues<ContainerKind>())
        {
            foreach ((string id, float _) in LootTable.Entries(kind))
            {
                droppable.Add(id);
            }
        }

        List<string> missing = [];
        foreach (ItemDef def in ItemCatalog.All.Where(i => ItemCatalogHeavy.All.All(h => h.Id != i.Id) && ItemCatalogGadgets.All.All(g => g.Id != i.Id) && ItemCatalogTrade.All.All(t => t.Id != i.Id) && ItemCatalogForage.All.All(f => f.Id != i.Id) && ItemCatalogHarvest.All.All(h => h.Id != i.Id) && ItemCatalogCooking.All.All(c => c.Id != i.Id) && !ItemCatalogExpanded.CraftOnly.Contains(i.Id) && !ItemCatalogField.CraftOnly.Contains(i.Id) && !ItemCatalogFourth.CraftOnly.Contains(i.Id) && !ItemCatalogFifth.CraftOnly.Contains(i.Id) && !ItemCatalogSixth.CraftOnly.Contains(i.Id) && !ItemCatalogSeventh.CraftOnly.Contains(i.Id) && !ItemCatalogNinth.CraftOnly.Contains(i.Id)))
        {
            if (!droppable.Contains(def.Id))
            {
                missing.Add(def.Id);
            }
        }

        missing.ShouldBeEmpty($"no loot source: {string.Join(", ", missing)}");

        foreach (ItemDef def in ItemCatalogHeavy.All)
        {
            Recipes.All.Any(r => r.Output == def.Id).ShouldBeTrue($"{def.Id} is only made at the base");
        }
    }

    [Test]
    public void JunkIsCommonAndWeaponsAndMedicineAreRare()
    {
        int materials = 0;
        int weapons = 0;
        int medicine = 0;
        int total = 0;
        for (int i = 0; i < 400; i++)
        {
            foreach (ContainerKind kind in Enum.GetValues<ContainerKind>().Where(k => k != ContainerKind.None))
            {
                foreach ((string id, int _) in LootTable.Roll(new SeededRandom((i * 31) + (int)kind), kind, BuildingType.Office))
                {
                    ItemDef def = ItemCatalog.Get(id);
                    total++;
                    materials += def.Kind == ItemKind.Material ? 1 : 0;
                    weapons += def.IsWeapon ? 1 : 0;
                    medicine += def.Kind == ItemKind.Medicine ? 1 : 0;
                }
            }
        }

        materials.ShouldBeGreaterThan(weapons * 2);
        materials.ShouldBeGreaterThan(medicine);
        weapons.ShouldBeLessThan(total / 8);
    }

    [Test]
    public void BuildingsFavorTheirOwnGoods()
    {
        int FuelFound(BuildingType building)
        {
            int found = 0;
            for (int i = 0; i < 600; i++)
            {
                found += LootTable.Roll(new SeededRandom(i), ContainerKind.Trunk, building).Count(l => l.Id == "fuel");
            }

            return found;
        }

        FuelFound(BuildingType.Garage).ShouldBeGreaterThan(FuelFound(BuildingType.Office));
    }
}
