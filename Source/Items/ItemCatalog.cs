namespace Markwardt.ZombieSurvival;

/// <summary>Every item in the game.</summary>
public static class ItemCatalog
{
    private static readonly Dictionary<string, ItemDef> items = Build();

    /// <summary>Gets all items.</summary>
    public static IReadOnlyCollection<ItemDef> All => items.Values;

    /// <summary>Looks an item up by id; unknown ids throw.</summary>
    public static ItemDef Get(string id)
        => items[id];

    /// <summary>Returns whether the id is a known item.</summary>
    public static bool Exists(string id)
        => items.ContainsKey(id);

    private static Dictionary<string, ItemDef> Build()
    {
        List<ItemDef> list =
        [
            new() { Id = "bat", Name = "Baseball Bat", Kind = ItemKind.Weapon, Description = "Solid wood. Good knockback.", Style = WeaponStyle.Bat, Damage = 18, Reach = 34, Cooldown = 0.55f, Knockback = 90, Durability = 70 },
            new() { Id = "crowbar", Name = "Crowbar", Kind = ItemKind.Weapon, Description = "Heavy steel hook.", Style = WeaponStyle.Crowbar, Damage = 22, Reach = 32, Cooldown = 0.62f, Knockback = 70, Durability = 110 },
            new() { Id = "knife", Name = "Kitchen Knife", Kind = ItemKind.Weapon, Description = "Quick but short.", Style = WeaponStyle.Knife, Damage = 11, Reach = 22, Cooldown = 0.3f, Knockback = 25, Durability = 45 },
            new() { Id = "machete", Name = "Machete", Kind = ItemKind.Weapon, Description = "Long, sharp and fast.", Style = WeaponStyle.Machete, Damage = 24, Reach = 36, Cooldown = 0.5f, Knockback = 55, Durability = 65 },
            new() { Id = "axe", Name = "Fire Axe", Kind = ItemKind.Weapon, Description = "Slow, brutal.", Style = WeaponStyle.FireAxe, Damage = 40, Reach = 36, Cooldown = 0.95f, Knockback = 120, Durability = 80 },
            new() { Id = "pipe", Name = "Lead Pipe", Kind = ItemKind.Weapon, Description = "Dense and dependable.", Style = WeaponStyle.Pipe, Damage = 20, Reach = 33, Cooldown = 0.6f, Knockback = 80, Durability = 100 },
            new() { Id = "pan", Name = "Frying Pan", Kind = ItemKind.Weapon, Description = "Rings like a bell.", Style = WeaponStyle.FryingPan, Damage = 14, Reach = 27, Cooldown = 0.45f, Knockback = 100, Durability = 90 },
            new() { Id = "hockey", Name = "Hockey Stick", Kind = ItemKind.Weapon, Description = "Long reach.", Style = WeaponStyle.HockeyStick, Damage = 16, Reach = 42, Cooldown = 0.58f, Knockback = 60, Durability = 55 },
            new() { Id = "cleaver", Name = "Meat Cleaver", Kind = ItemKind.Weapon, Description = "Chops deep.", Style = WeaponStyle.Cleaver, Damage = 27, Reach = 25, Cooldown = 0.52f, Knockback = 40, Durability = 50 },
            new() { Id = "bandage", Name = "Bandage", Kind = ItemKind.Medicine, MaxStack = 6, Description = "Restores 25 health.", Heal = 25 },
            new() { Id = "medkit", Name = "Medkit", Kind = ItemKind.Medicine, MaxStack = 3, Description = "Restores 70 health.", Heal = 70 },
            new() { Id = "painkillers", Name = "Painkillers", Kind = ItemKind.Medicine, MaxStack = 4, Description = "Restores 15 health and stamina.", Heal = 15, Stamina = 60 },
            new() { Id = "beans", Name = "Canned Beans", Kind = ItemKind.Food, MaxStack = 6, Description = "Restores 12 health.", Heal = 12 },
            new() { Id = "water", Name = "Water Bottle", Kind = ItemKind.Food, MaxStack = 6, Description = "Restores stamina.", Stamina = 70 },
            new() { Id = "bar", Name = "Energy Bar", Kind = ItemKind.Food, MaxStack = 6, Description = "Restores 6 health and stamina.", Heal = 6, Stamina = 50 },
            new() { Id = "soda", Name = "Soda", Kind = ItemKind.Food, MaxStack = 6, Description = "Restores stamina.", Stamina = 40 },
            new() { Id = "planks", Name = "Planks", Kind = ItemKind.Material, MaxStack = 20, Description = "Barricades and repairs." },
            new() { Id = "scrap", Name = "Scrap Metal", Kind = ItemKind.Material, MaxStack = 20, Description = "Reinforcement material." },
            new() { Id = "nails", Name = "Nails", Kind = ItemKind.Material, MaxStack = 30, Description = "Holds things together." },
            new() { Id = "battery", Name = "Batteries", Kind = ItemKind.Material, MaxStack = 6, Description = "Charged cells. A flashlight eats one every five minutes." },
            new() { Id = "flashlight", Name = "Flashlight", Kind = ItemKind.Tool, MaxStack = 1, Durability = 300, Description = "Battery powered. F switches it on or off. Loads a fresh battery by itself when it runs flat." },
            new() { Id = "cloth", Name = "Cloth", Kind = ItemKind.Material, MaxStack = 20, Description = "Rags and fabric." },
        ];
        return list.ToDictionary(i => i.Id);
    }
}
