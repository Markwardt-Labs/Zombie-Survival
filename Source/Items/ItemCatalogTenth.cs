namespace Markwardt.ZombieSurvival;

/// <summary>The tenth wave of goods: three foods, a cordial, a stick of chalk and a signal mirror. They bring no new rule: the foods and the cordial heal like their kind, the chalk and the mirror are small finds. Each takes its loot weight from an older minor entry, so no container's total changes.</summary>
public static class ItemCatalogTenth
{
    /// <summary>The ids of the foods of this wave.</summary>
    public static readonly string[] FoodIds = ["jamjar", "picklejar", "gingersnaps"];

    /// <summary>The ids of the keepsakes of this wave, kept and traded rather than used.</summary>
    public static readonly string[] ToolIds = ["chalk", "signalmirror"];

    /// <summary>The ids of every item of this wave.</summary>
    public static readonly string[] Ids = ["jamjar", "picklejar", "gingersnaps", "cordial", "chalk", "signalmirror"];

    /// <summary>Gets every item of this group.</summary>
    public static IReadOnlyList<ItemDef> All { get; } =
    [
        new() { Id = "jamjar", Name = "Jar of Jam", Kind = ItemKind.Food, MaxStack = 4, Description = "Plum jam under a square of cloth and a rubber band. Sweet, sticky and kind to an empty stomach. Restores 11 health and a lot of stamina.", Heal = 11, Stamina = 26 },
        new() { Id = "picklejar", Name = "Jar of Pickles", Kind = ItemKind.Food, MaxStack = 5, Description = "Cucumbers in sour brine, sealed with a bent lid. They keep for years. Restores 7 health and some stamina.", Heal = 7, Stamina = 14 },
        new() { Id = "gingersnaps", Name = "Ginger Snaps", Kind = ItemKind.Food, MaxStack = 8, Description = "A paper sleeve of hard, spiced biscuits. Barely a meal, but they get you up the next hill. Restores 4 health and a lot of stamina.", Heal = 4, Stamina = 30 },
        new() { Id = "cordial", Name = "Elderflower Cordial", Kind = ItemKind.Medicine, MaxStack = 4, Description = "A small bottle of pale, sweet syrup. Restores 10 health and some stamina, and steadies the nerves for forty seconds.", Heal = 10, Stamina = 12 },
        new() { Id = "chalk", Name = "Stick of Chalk", Kind = ItemKind.Gadget, MaxStack = 6, Description = "White chalk worn to a stub, the kind survivors mark doors and count days with. A trader will take it." },
        new() { Id = "signalmirror", Name = "Signal Mirror", Kind = ItemKind.Gadget, MaxStack = 1, Description = "A palm sized steel mirror with a sighting hole. It throws a spot of sun a mile; the dead never look up, but traders like it." },
    ];

    /// <summary>Returns the conditions an item of this wave starts when it is eaten or used.</summary>
    public static IReadOnlyList<VitalEffect> Vitals(string item)
        => item switch
        {
            "cordial" => [new(VitalKind.Steady, 40f)],
            _ => [],
        };

    /// <summary>Returns the extra loot of a kind of container: each entry takes its weight from an older minor entry of the same table, so a container's total weight and the economy stay as they were.</summary>
    public static IReadOnlyList<(string Id, float Weight, string Takes)> Swaps(ContainerKind kind)
        => kind switch
        {
            ContainerKind.Fridge => [("jamjar", 0.15f, "soda"), ("picklejar", 0.15f, "soda")],
            ContainerKind.Cabinet => [("jamjar", 0.1f, "peanutbutter"), ("gingersnaps", 0.12f, "beans")],
            ContainerKind.Shelf => [("picklejar", 0.12f, "soda"), ("gingersnaps", 0.1f, "oatcake")],
            ContainerKind.Counter => [("gingersnaps", 0.1f, "fruit"), ("cordial", 0.06f, "tea")],
            ContainerKind.Locker => [("chalk", 0.08f, "tape")],
            ContainerKind.Desk => [("chalk", 0.08f, "tea"), ("signalmirror", 0.03f, "mapfragment")],
            ContainerKind.Trunk => [("signalmirror", 0.04f, "hammer")],
            _ => [],
        };

    /// <summary>Returns the weights a district's own pool trades, like <see cref="Swaps"/>.</summary>
    public static IReadOnlyList<(string Id, float Weight, string Takes)> DistrictSwaps(District district)
        => [];
}
