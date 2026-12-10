namespace Markwardt.ZombieSurvival;

/// <summary>The items of fishing, foraging and snaring: the rod and the snare, plants, fish and small game, and what is cooked from them.</summary>
public static class ItemCatalogForage
{
    /// <summary>The id of the fishing rod.</summary>
    public static readonly string Rod = "fishingrod";

    /// <summary>The id of the snare.</summary>
    public static readonly string Snare = "snare";

    /// <summary>Gets every item of this group.</summary>
    public static IReadOnlyList<ItemDef> All { get; } =
    [
        new() { Id = "fishingrod", Name = "Fishing Rod", Kind = ItemKind.Gadget, MaxStack = 1, Description = "A bent rod with line and hook. Cast it at the edge of still water to fish." },
        new() { Id = "snare", Name = "Snare", Kind = ItemKind.Gadget, MaxStack = 3, Description = "A wire loop on a stake. Use it at the edge of a street to set it, then check it later for small game." },
        new() { Id = "berries", Name = "Wild Berries", Kind = ItemKind.Food, MaxStack = 8, Description = "Sweet and a little sour. Restores 6 health and some stamina.", Heal = 6, Stamina = 15 },
        new() { Id = "herbs", Name = "Wild Herbs", Kind = ItemKind.Medicine, MaxStack = 8, Description = "Bitter leaves from the gardens. Restores 8 health, and goes into stews.", Heal = 8 },
        new() { Id = "mushroom", Name = "Unknown Mushroom", Kind = ItemKind.Food, MaxStack = 6, Description = "Nobody can say what it is. Eaten raw it often makes you sick; a kitchen makes it safe.", Heal = 5, Stamina = 8 },
        new() { Id = "fish", Name = "Fresh Fish", Kind = ItemKind.Food, MaxStack = 6, Description = "Caught today. Restores 8 health; raw it can upset the stomach, so cook it.", Heal = 8 },
        new() { Id = "cookedfish", Name = "Grilled Fish", Kind = ItemKind.Food, MaxStack = 4, Description = "Crisp skin and white meat. Restores 28 health and some stamina.", Heal = 28, Stamina = 20 },
        new() { Id = "rabbit", Name = "Small Game", Kind = ItemKind.Food, MaxStack = 4, Description = "A rabbit, or a fat rat. Restores 10 health; raw it can upset the stomach, so cook it.", Heal = 10 },
        new() { Id = "cookedrabbit", Name = "Roast Rabbit", Kind = ItemKind.Food, MaxStack = 3, Description = "Roasted with herbs. Restores 32 health and some stamina.", Heal = 32, Stamina = 25 },
        new() { Id = "mushroomstew", Name = "Mushroom Stew", Kind = ItemKind.Food, MaxStack = 4, Description = "Cooked through and safe. Restores 30 health and some stamina.", Heal = 30, Stamina = 25 },
    ];

    /// <summary>Returns the recipes that make the items of this group at a base. The stew needs the kitchen.</summary>
    public static IReadOnlyList<Recipe> Made { get; } =
    [
        new() { Output = "fishingrod", Inputs = new() { ["planks"] = 1, ["wire"] = 1, ["cloth"] = 1 } },
        new() { Output = "snare", Inputs = new() { ["wire"] = 2, ["nails"] = 2, ["planks"] = 1 } },
        new() { Output = "cookedfish", Inputs = new() { ["fish"] = 1 } },
        new() { Output = "cookedrabbit", Inputs = new() { ["rabbit"] = 1, ["herbs"] = 1 } },
        new() { Output = "mushroomstew", Count = 2, Station = BaseProjects.Kitchen, Inputs = new() { ["mushroom"] = 2, ["herbs"] = 1, ["cleanwater"] = 1 } },
    ];

    /// <summary>Returns the extra loot of a container kind: a rod and a snare turn up now and then where tools and tackle lie.</summary>
    public static IReadOnlyList<(string Id, float Weight)> Loot(ContainerKind kind)
        => kind switch
        {
            ContainerKind.Tools => [("fishingrod", 0.5f), ("snare", 0.4f)],
            ContainerKind.Trunk => [("fishingrod", 0.35f), ("snare", 0.2f)],
            ContainerKind.Crate => [("snare", 0.15f)],
            _ => [],
        };
}
