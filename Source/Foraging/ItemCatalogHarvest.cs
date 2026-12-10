namespace Markwardt.ZombieSurvival;

/// <summary>The items of the wider harvest: what the new plants, the water and the snares give, what is cooked from it and the feather lure.</summary>
public static class ItemCatalogHarvest
{
    /// <summary>The id of the feather lure, which makes fish bite sooner while it is in the bag.</summary>
    public static readonly string Lure = "fishinglure";

    /// <summary>Gets every item of this group.</summary>
    public static IReadOnlyList<ItemDef> All { get; } =
    [
        new() { Id = "onion", Name = "Wild Onion", Kind = ItemKind.Food, MaxStack = 8, Description = "Sharp enough to water the eyes. Restores 4 health and some stamina, and goes into the pot.", Heal = 4, Stamina = 8 },
        new() { Id = "apple", Name = "Windfall Apple", Kind = ItemKind.Food, MaxStack = 8, Description = "Small, spotted and sweet. Restores 8 health and some stamina.", Heal = 8, Stamina = 18 },
        new() { Id = "nettles", Name = "Nettle Tops", Kind = ItemKind.Food, MaxStack = 8, Description = "Young leaves that still sting. Restores 2 health; they are better in a soup.", Heal = 2 },
        new() { Id = "eel", Name = "River Eel", Kind = ItemKind.Food, MaxStack = 4, Description = "Only bites after dark. Restores 10 health; raw it can upset the stomach, so smoke it.", Heal = 10 },
        new() { Id = "crayfish", Name = "Crayfish", Kind = ItemKind.Food, MaxStack = 6, Description = "Still waving its claws. Restores 4 health; raw it often makes you sick, so boil it.", Heal = 4 },
        new() { Id = "pigeon", Name = "Wood Pigeon", Kind = ItemKind.Food, MaxStack = 4, Description = "A plump bird from the snare. Restores 8 health; raw it can upset the stomach, so roast it.", Heal = 8 },
        new() { Id = "feathers", Name = "Feathers", Kind = ItemKind.Material, MaxStack = 20, Description = "A fist of grey and white feathers. Ties into a fishing lure." },
        new() { Id = "fishinglure", Name = "Feather Lure", Kind = ItemKind.Gadget, MaxStack = 1, Description = "Carried in the bag, fish bite a third sooner and less junk comes up." },
        new() { Id = "smokedeel", Name = "Smoked Eel", Kind = ItemKind.Food, MaxStack = 4, Description = "Dark, rich and keeping. Restores 34 health and some stamina.", Heal = 34, Stamina = 25 },
        new() { Id = "boiledcrayfish", Name = "Boiled Crayfish", Kind = ItemKind.Food, MaxStack = 4, Description = "A red heap of tails and claws. Restores 26 health and some stamina.", Heal = 26, Stamina = 30 },
        new() { Id = "roastpigeon", Name = "Roast Pigeon", Kind = ItemKind.Food, MaxStack = 3, Description = "Roasted on a bed of wild onion. Restores 30 health and some stamina.", Heal = 30, Stamina = 25 },
        new() { Id = "bakedapple", Name = "Baked Apples", Kind = ItemKind.Food, MaxStack = 4, Description = "Soft, brown and hot. Restores 22 health and a lot of stamina.", Heal = 22, Stamina = 40 },
        new() { Id = "nettlesoup", Name = "Nettle Soup", Kind = ItemKind.Food, MaxStack = 4, Description = "Green, thick and warming. Restores 24 health and some stamina.", Heal = 24, Stamina = 30 },
    ];

    /// <summary>Gets the dishes of this group that count as hot food.</summary>
    public static readonly string[] HotFood = ["smokedeel", "boiledcrayfish", "roastpigeon", "bakedapple", "nettlesoup"];

    /// <summary>Gets the recipes of this group.</summary>
    public static IReadOnlyList<Recipe> Made { get; } =
    [
        new() { Output = "fishinglure", Inputs = new() { ["feathers"] = 3, ["wire"] = 1 } },
        new() { Output = "roastpigeon", Inputs = new() { ["pigeon"] = 1, ["onion"] = 1 } },
        new() { Output = "smokedeel", Station = BaseProjects.Smokehouse, Inputs = new() { ["eel"] = 1 } },
        new() { Output = "boiledcrayfish", Station = BaseProjects.Kitchen, Inputs = new() { ["crayfish"] = 2, ["cleanwater"] = 1 } },
        new() { Output = "bakedapple", Station = BaseProjects.Kitchen, Inputs = new() { ["apple"] = 2 } },
        new() { Output = "nettlesoup", Count = 2, Station = BaseProjects.Kitchen, Inputs = new() { ["nettles"] = 2, ["onion"] = 1, ["cleanwater"] = 1 } },
    ];
}
