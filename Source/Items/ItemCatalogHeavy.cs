namespace Markwardt.ZombieSurvival;

/// <summary>The items of the heavy and advanced base projects: the chainsaw, body armor and generator, turret and rail parts.</summary>
public static class ItemCatalogHeavy
{
    /// <summary>The most damage armor in the bag can stop.</summary>
    public static readonly float MaxReduction = 0.25f;

    public static IReadOnlyList<ItemDef> All { get; } =
    [
        new() { Id = "chainsaw", Name = "Chainsaw", Kind = ItemKind.Weapon, Description = "Two handed and very loud. Cuts through anything.", Style = WeaponStyle.FireAxe, Damage = 54, Reach = 34, Cooldown = 0.75f, Knockback = 110, Durability = 70, Loudness = 340 },
        new() { Id = "bodyarmor", Name = "Body Armor", Kind = ItemKind.Gadget, MaxStack = 1, Description = "Carried in the bag, it stops 15 percent of the damage you take.", DamageReduction = 0.15f },
        new() { Id = "riotgear", Name = "Riot Gear", Kind = ItemKind.Gadget, MaxStack = 1, Description = "Carried in the bag, it stops 20 percent of the damage you take.", DamageReduction = 0.2f },
        new() { Id = "steelplate", Name = "Steel Plate Armor", Kind = ItemKind.Gadget, MaxStack = 1, Description = "Carried in the bag, it stops 25 percent of the damage you take.", DamageReduction = 0.25f },
        new() { Id = "generatorpart", Name = "Generator Parts", Kind = ItemKind.Material, MaxStack = 4, Description = "A fuel generator's pistons and coils." },
        new() { Id = "turretkit", Name = "Turret Kit", Kind = ItemKind.Material, MaxStack = 2, Description = "A gun mount, servos and a sensor board." },
        new() { Id = "railoil", Name = "Rail Oil", Kind = ItemKind.Material, MaxStack = 6, Description = "Thick grease for handcar wheels." },
    ];

    /// <summary>Returns the share of damage stopped by the armor among bag slots: the best piece counts, they do not add up.</summary>
    public static float Reduction(IEnumerable<ItemStack?> slots)
        => Math.Clamp(slots.Where(s => s != null).Select(s => s!.Def.DamageReduction).DefaultIfEmpty(0f).Max(), 0f, MaxReduction);
}
