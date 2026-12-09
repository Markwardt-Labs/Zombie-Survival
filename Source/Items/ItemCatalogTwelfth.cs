namespace Markwardt.ZombieSurvival;

/// <summary>The twelfth wave of goods: ten branded twins of the plain pantry and medicine kinds, each with the stats of the item it copies (beans, fruit, water, soda, bar, soup, jerky, bandage, painkillers), so they bring no new rule and no new pace. They differ in how they look on the shelf, in the bag and in the hand. Each takes its loot weight from its plain twin in the same table, so a container's total weight and the economy stay as they were.</summary>
public static class ItemCatalogTwelfth
{
    /// <summary>The ids of the foods and drinks of this wave.</summary>
    public static readonly string[] FoodIds = ["harborbeans", "orchardpeaches", "springwater", "fizzcola", "gingerale", "granolabar", "chowdertin", "beefstick"];

    /// <summary>The ids of the medicines of this wave.</summary>
    public static readonly string[] MedicineIds = ["pocketaid", "aspirin"];

    /// <summary>The ids of every item of this wave.</summary>
    public static readonly string[] Ids = [.. FoodIds, .. MedicineIds];

    /// <summary>Gets every item of this group.</summary>
    public static IReadOnlyList<ItemDef> All { get; } =
    [
        new() { Id = "harborbeans", Name = "Harbor Brand Beans", Kind = ItemKind.Food, MaxStack = 6, Description = "Beans in tomato sauce from a cannery on the water, with a blue paper label. Restores 12 health.", Heal = 12 },
        new() { Id = "orchardpeaches", Name = "Orchard Peaches", Kind = ItemKind.Food, MaxStack = 6, Description = "Peach halves in syrup, from a tin with a faded orchard on it. Restores 14 health.", Heal = 14 },
        new() { Id = "springwater", Name = "Spring Water", Kind = ItemKind.Food, MaxStack = 6, Description = "A blue capped bottle with a mountain on the label. Restores stamina.", Stamina = 70 },
        new() { Id = "fizzcola", Name = "Fizz Cola", Kind = ItemKind.Food, MaxStack = 6, Description = "A glass bottle of dark cola with a red label, flat but sweet. Restores stamina.", Stamina = 40 },
        new() { Id = "gingerale", Name = "Ginger Ale", Kind = ItemKind.Food, MaxStack = 6, Description = "A green can of pale, sharp ginger ale. Restores stamina.", Stamina = 40 },
        new() { Id = "granolabar", Name = "Granola Bar", Kind = ItemKind.Food, MaxStack = 6, Description = "Oats and honey in a green wrapper. Restores 6 health and stamina.", Heal = 6, Stamina = 50 },
        new() { Id = "chowdertin", Name = "Clam Chowder", Kind = ItemKind.Food, MaxStack = 6, Description = "A cream label with a blue clam on it. Restores 18 health and some stamina.", Heal = 18, Stamina = 10 },
        new() { Id = "beefstick", Name = "Smoked Beef Stick", Kind = ItemKind.Food, MaxStack = 6, Description = "A greasy red stick in a crimped wrapper. Restores 10 health and some stamina.", Heal = 10, Stamina = 20 },
        new() { Id = "pocketaid", Name = "Pocket First Aid Tin", Kind = ItemKind.Medicine, MaxStack = 6, Description = "A flat tin with a green cross, holding two plasters and a square of gauze. Restores 25 health.", Heal = 25 },
        new() { Id = "aspirin", Name = "Aspirin Tub", Kind = ItemKind.Medicine, MaxStack = 4, Description = "A white tub of chalky tablets with a blue lid. Restores 15 health and stamina.", Heal = 15, Stamina = 60 },
    ];

    /// <summary>Returns the extra loot of a kind of container: each entry takes its weight from its plain twin in the same table, so a container's total weight stays as it was.</summary>
    public static IReadOnlyList<(string Id, float Weight, string Takes)> Swaps(ContainerKind kind)
        => kind switch
        {
            ContainerKind.Fridge => [("springwater", 0.2f, "water"), ("fizzcola", 0.2f, "soda"), ("gingerale", 0.15f, "soda")],
            ContainerKind.Cabinet => [("harborbeans", 0.2f, "beans"), ("chowdertin", 0.15f, "soup"), ("pocketaid", 0.2f, "bandage")],
            ContainerKind.Shelf => [("harborbeans", 0.2f, "beans"), ("orchardpeaches", 0.2f, "fruit"), ("granolabar", 0.2f, "bar"), ("fizzcola", 0.2f, "soda")],
            ContainerKind.Counter => [("beefstick", 0.2f, "jerky"), ("chowdertin", 0.15f, "soup"), ("granolabar", 0.2f, "bar")],
            ContainerKind.Locker => [("granolabar", 0.2f, "bar"), ("springwater", 0.2f, "water")],
            ContainerKind.Medical => [("aspirin", 0.2f, "painkillers"), ("pocketaid", 0.2f, "bandage")],
            ContainerKind.Drawers => [("aspirin", 0.1f, "painkillers"), ("granolabar", 0.1f, "bar")],
            ContainerKind.Desk => [("granolabar", 0.1f, "bar"), ("aspirin", 0.1f, "painkillers")],
            ContainerKind.Vending => [("fizzcola", 0.3f, "soda"), ("gingerale", 0.2f, "soda"), ("granolabar", 0.3f, "bar"), ("springwater", 0.2f, "water")],
            ContainerKind.Luggage => [("springwater", 0.1f, "water")],
            ContainerKind.Kiosk => [("fizzcola", 0.2f, "soda")],
            _ => [],
        };

    /// <summary>Returns the weights a district's own pool trades, like <see cref="Swaps"/>.</summary>
    public static IReadOnlyList<(string Id, float Weight, string Takes)> DistrictSwaps(District district)
        => [];
}
