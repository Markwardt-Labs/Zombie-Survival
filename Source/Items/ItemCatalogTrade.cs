namespace Markwardt.ZombieSurvival;

/// <summary>The items of the wandering traders and the campfire: made at a base or bought, never looted.</summary>
public static class ItemCatalogTrade
{
    /// <summary>The id of the campfire kit.</summary>
    public static readonly string CampfireKit = "campfire_kit";

    /// <summary>Gets every item of this group.</summary>
    public static IReadOnlyList<ItemDef> All { get; } =
    [
        new() { Id = "campfire_kit", Name = "Campfire Kit", Kind = ItemKind.Gadget, MaxStack = 3, Description = "Planks, cloth and fuel in a bundle. Use it on an open street at night to light a fire that burns for six minutes, heals those beside it and keeps the dead out of its glare." },
    ];

    /// <summary>Returns the recipes that make the items of this group at a base.</summary>
    public static IReadOnlyList<Recipe> Made { get; } =
    [
        new() { Output = "campfire_kit", Inputs = new() { ["planks"] = 3, ["cloth"] = 2, ["fuel"] = 1 } },
    ];
}
