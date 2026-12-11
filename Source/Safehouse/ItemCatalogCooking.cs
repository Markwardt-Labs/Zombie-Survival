namespace Markwardt.ZombieSurvival;

/// <summary>The items only a campfire gives: the eel roasted on a stick and what is left of a dish that burned.</summary>
public static class ItemCatalogCooking
{
    /// <summary>The id of a burnt dish.</summary>
    public static readonly string Charred = "charredfood";

    /// <summary>Gets every item of this group.</summary>
    public static IReadOnlyList<ItemDef> All { get; } =
    [
        new() { Id = "roasteel", Name = "Roast Eel", Kind = ItemKind.Food, MaxStack = 4, Description = "Blistered over a campfire until the skin cracks. Restores 28 health and some stamina.", Heal = 28, Stamina = 22 },
        new() { Id = "charredfood", Name = "Charred Scraps", Kind = ItemKind.Food, MaxStack = 6, Description = "Left on the fire too long. Black outside and not much within. Restores 3 health.", Heal = 3 },
    ];

    /// <summary>Gets the dishes of this group that count as hot food.</summary>
    public static readonly string[] HotFood = ["roasteel"];
}
