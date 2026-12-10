namespace Markwardt.ZombieSurvival;

/// <summary>The thirteenth wave of goods: a pipe bomb that lies sputtering before it goes off and a nail gun that feeds on building nails and pins the dead to the ground.</summary>
public static class ItemCatalogThirteenth
{
    /// <summary>Gets every item of this group.</summary>
    public static IReadOnlyList<ItemDef> All { get; } =
    [
        new() { Id = "pipebomb", Name = "Pipe Bomb", Kind = ItemKind.Gadget, MaxStack = 3, Description = "Use it to throw it ahead. It lies hissing for a few seconds and draws the dead to it, then blows apart everything close. Very loud." },
        new() { Id = "nailgun", Name = "Nail Gun", Kind = ItemKind.Weapon, Description = "A builder's gas nailer fed with ordinary nails. It hits lightly and not far, but a hit nails the feet of the dead to the ground for a moment.", Style = WeaponStyle.Pistol, Damage = 12, Reach = 140, Cooldown = 0.4f, Knockback = 10, Durability = 200 },
    ];

    /// <summary>Returns the recipes of this group.</summary>
    public static IReadOnlyList<Recipe> Made { get; } =
    [
        new() { Output = "pipebomb", Station = BaseProjects.Workbench, Inputs = new() { ["fittings"] = 1, ["gunpowder"] = 2, ["nails"] = 4 } },
        new() { Output = "oillantern", Station = BaseProjects.Workbench, Inputs = new() { ["bottle"] = 1, ["scrap"] = 2, ["wire"] = 1 } },
        new() { Output = "nailgun", Station = BaseProjects.Workbench, Inputs = new() { ["scrap"] = 4, ["springs"] = 2, ["gears"] = 2, ["tape"] = 1 } },
    ];

    /// <summary>Returns the extra loot of a kind of container: each entry takes its weight from an older minor entry of the same table, so a container's total weight and the economy stay as they were.</summary>
    public static IReadOnlyList<(string Id, float Weight, string Takes)> Swaps(ContainerKind kind)
        => kind switch
        {
            ContainerKind.Tools => [("nailgun", 0.12f, "tireiron"), ("pipebomb", 0.08f, "wrench")],
            ContainerKind.Trunk => [("pipebomb", 0.08f, "flare")],
            ContainerKind.Armory => [("pipebomb", 0.12f, "firecracker")],
            _ => [],
        };

    /// <summary>Returns the weights a district's own pool trades, like <see cref="Swaps"/>.</summary>
    public static IReadOnlyList<(string Id, float Weight, string Takes)> DistrictSwaps(District district)
        => district switch
        {
            District.Military => [("pipebomb", 0.3f, "rationpack")],
            District.Industrial => [("nailgun", 0.12f, "steelpipe")],
            _ => [],
        };
}
