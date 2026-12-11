namespace Markwardt.ZombieSurvival;

/// <summary>The fifth wave of goods: seven melee weapons with a distinct niche (a cutting hook, an armor breaker, a stun rod, a long spear, a quick sap, a heavy cut and a felling axe), a sling with its stones, thrown darts and a cast net, and four armor pieces. Recipes need the new Forge and Loom as well as the older stations. Loot takes weight from older minor entries only, so container totals do not change.</summary>
public static class ItemCatalogFifth
{
    /// <summary>The ids of the melee weapons of this wave.</summary>
    public static readonly string[] MeleeIds = ["billhook", "warpick", "stunprod", "boarspear", "sap", "falchion", "fellingaxe"];

    /// <summary>The ids of the armor pieces of this wave.</summary>
    public static readonly string[] ArmorIds = ["quiltedcoat", "weldingmask", "scrapcuirass", "firecoat"];

    /// <summary>The ids of the thrown weapons of this wave.</summary>
    public static readonly string[] ThrownIds = ["darts", "castnet"];

    /// <summary>Gets every item of this group.</summary>
    public static IReadOnlyList<ItemDef> All { get; } =
    [
        new() { Id = "billhook", Name = "Billhook", Kind = ItemKind.Weapon, Description = "A curved hedge blade on a short haft. The hook bites deep and a zombie it catches keeps bleeding.", Style = WeaponStyle.Cleaver, Damage = 21, Reach = 30, Cooldown = 0.55f, Knockback = 45, Durability = 70 },
        new() { Id = "warpick", Name = "War Pick", Kind = ItemKind.Weapon, Description = "A spike on an iron shaft. Slow, and every blow goes through helmets and riot gear that turn aside lighter weapons.", Style = WeaponStyle.Crowbar, Damage = 29, Reach = 28, Cooldown = 0.72f, Knockback = 25, Durability = 120 },
        new() { Id = "stunprod", Name = "Stun Prod", Kind = ItemKind.Weapon, Description = "A cattle prod with a car battery's worth of wire. It does little harm, but the dead jerk and stand still for a moment.", Style = WeaponStyle.Pipe, Damage = 8, Reach = 34, Cooldown = 0.38f, Knockback = 10, Durability = 130 },
        new() { Id = "boarspear", Name = "Boar Spear", Kind = ItemKind.Weapon, Description = "A broad blade and a crossbar on a long shaft. Only a pike pole reaches farther, and it holds them off.", Style = WeaponStyle.HockeyStick, Damage = 19, Reach = 54, Cooldown = 0.78f, Knockback = 65, Durability = 75 },
        new() { Id = "sap", Name = "Lead Sap", Kind = ItemKind.Weapon, Description = "A sock full of shot. Quick and quiet, and a knock to the head makes the dead stagger.", Style = WeaponStyle.Knife, Damage = 9, Reach = 20, Cooldown = 0.22f, Knockback = 15, Durability = 90 },
        new() { Id = "falchion", Name = "Falchion", Kind = ItemKind.Weapon, Description = "A heavy single edged blade. It cuts deeper than a machete and sometimes leaves a bleed.", Style = WeaponStyle.Machete, Damage = 29, Reach = 35, Cooldown = 0.62f, Knockback = 60, Durability = 85 },
        new() { Id = "fellingaxe", Name = "Felling Axe", Kind = ItemKind.Weapon, Description = "A lumberjack's axe with a long haft. Slow and hard, and a blow rocks the target back on its heels.", Style = WeaponStyle.FireAxe, Damage = 38, Reach = 38, Cooldown = 1.0f, Knockback = 110, Durability = 85 },
        new() { Id = "slingshot", Name = "Sling", Kind = ItemKind.Weapon, Description = "A strap of leather and rubber. Silent and cheap to feed, but it hits lightly and does not reach far. Fires one stone, then needs a reload.", Style = WeaponStyle.Crossbow, Damage = 11, Reach = 190, Cooldown = 0.5f, Knockback = 20, Durability = 90 },
        new() { Id = "slingstone", Name = "Sling Stones", Kind = ItemKind.Material, MaxStack = 20, Description = "Smooth round stones, picked to fit a sling." },
        new() { Id = "darts", Name = "Nail Darts", Kind = ItemKind.Gadget, MaxStack = 10, Description = "Use it to throw a dart along the lane at the first zombie ahead. Light and quiet; the nail leaves a thin cut. Some can be picked up again." },
        new() { Id = "castnet", Name = "Cast Net", Kind = ItemKind.Gadget, MaxStack = 3, Description = "Use it to throw a weighted net along the lane. It does no harm, but up to three zombies stand tangled for a few seconds." },
        new() { Id = "quiltedcoat", Name = "Quilted Coat", Kind = ItemKind.Gadget, MaxStack = 1, Durability = 80, Description = "Wear it on the body: stops 12 percent of the damage you take. Layers of cloth and batting, light and warm." },
        new() { Id = "weldingmask", Name = "Welding Mask", Kind = ItemKind.Gadget, MaxStack = 1, Durability = 85, Description = "Wear it on the head: stops 15 percent of the damage you take. A dark hinged visor over a steel hood." },
        new() { Id = "scrapcuirass", Name = "Scrap Cuirass", Kind = ItemKind.Gadget, MaxStack = 1, Durability = 130, Description = "Wear it on the body: stops 24 percent of the damage you take. Beaten sheet and old plates riveted over cloth." },
        new() { Id = "firecoat", Name = "Firefighter Coat", Kind = ItemKind.Gadget, MaxStack = 1, Durability = 105, Description = "Wear it on the body: stops 16 percent of the damage you take. Heavy canvas with reflective bands that halves the harm of fire." },
    ];

    /// <summary>Returns the recipes of this group; every item above can be made.</summary>
    public static IReadOnlyList<Recipe> Made { get; } =
    [
        new() { Output = "billhook", Station = BaseProjects.Forge, Inputs = new() { ["scrap"] = 5, ["planks"] = 1, ["nails"] = 2 } },
        new() { Output = "warpick", Station = BaseProjects.Forge, Inputs = new() { ["scrap"] = 6, ["planks"] = 1, ["tape"] = 1 } },
        new() { Output = "falchion", Station = BaseProjects.Forge, Inputs = new() { ["scrap"] = 5, ["leather"] = 1, ["tape"] = 1 } },
        new() { Output = "fellingaxe", Station = BaseProjects.Forge, Inputs = new() { ["scrap"] = 7, ["planks"] = 2, ["rope"] = 1 } },
        new() { Output = "scrapcuirass", Station = BaseProjects.Forge, Inputs = new() { ["scrap"] = 8, ["sheet"] = 2, ["cloth"] = 2, ["rope"] = 1 } },
        new() { Output = "weldingmask", Station = BaseProjects.Forge, Inputs = new() { ["sheet"] = 1, ["glass"] = 1, ["cloth"] = 2, ["scrap"] = 2 } },
        new() { Output = "firecoat", Station = BaseProjects.Loom, Inputs = new() { ["cloth"] = 6, ["sheet"] = 1, ["tape"] = 1 } },
        new() { Output = "quiltedcoat", Station = BaseProjects.Loom, Inputs = new() { ["cloth"] = 7, ["rope"] = 1 } },
        new() { Output = "castnet", Station = BaseProjects.Loom, Inputs = new() { ["rope"] = 3, ["cloth"] = 1, ["scrap"] = 1 } },
        new() { Output = "stunprod", Station = BaseProjects.Workbench, Inputs = new() { ["scrap"] = 3, ["battery"] = 1, ["wire"] = 2, ["tape"] = 1 } },
        new() { Output = "boarspear", Inputs = new() { ["planks"] = 2, ["scrap"] = 3, ["rope"] = 1 } },
        new() { Output = "sap", Inputs = new() { ["cloth"] = 2, ["scrap"] = 3, ["tape"] = 1 } },
        new() { Output = "slingshot", Inputs = new() { ["planks"] = 1, ["rubber"] = 1, ["tape"] = 1 } },
        new() { Output = "slingstone", Count = 6, Inputs = new() { ["bricks"] = 1 } },
        new() { Output = "darts", Count = 6, Inputs = new() { ["nails"] = 3, ["cloth"] = 1 } },
    ];

    /// <summary>Returns the ids that only a recipe makes, with no loot table listing them.</summary>
    public static readonly string[] CraftOnly = ["warpick", "stunprod", "scrapcuirass", "slingstone"];

    /// <summary>Returns the extra loot of a kind of container: each entry takes its weight from an older minor entry of the same table, never from a material the campaign is paid with, so a container's total weight and the economy stay as they were.</summary>
    public static IReadOnlyList<(string Id, float Weight, string Takes)> Swaps(ContainerKind kind)
        => kind switch
        {
            ContainerKind.Tools => [("billhook", 0.06f, "hatchet"), ("boarspear", 0.04f, "shovel"), ("fellingaxe", 0.05f, "pipe"), ("weldingmask", 0.05f, "wrench"), ("castnet", 0.04f, "tireiron")],
            ContainerKind.Locker => [("sap", 0.12f, "golfclub"), ("darts", 0.12f, "baton")],
            ContainerKind.Drawers => [("sap", 0.05f, "firecracker"), ("darts", 0.1f, "lockpick")],
            ContainerKind.Desk => [("darts", 0.08f, "golfclub")],
            ContainerKind.Wardrobe => [("quiltedcoat", 0.06f, "golfclub")],
            ContainerKind.Armory => [("sap", 0.1f, "whistle"), ("falchion", 0.03f, "spikedbat")],
            ContainerKind.Crate => [("slingshot", 0.04f, "shovel")],
            ContainerKind.Trunk => [("slingshot", 0.05f, "flare")],
            ContainerKind.Vehicle => [("firecoat", 0.04f, "bottle")],
            ContainerKind.Maintenance => [("firecoat", 0.04f, "screwdriver")],
            ContainerKind.Counter => [("billhook", 0.05f, "hatchet")],
            _ => [],
        };

    /// <summary>Returns the weights a district's own pool trades, like <see cref="Swaps"/>.</summary>
    public static IReadOnlyList<(string Id, float Weight, string Takes)> DistrictSwaps(District district)
        => district switch
        {
            District.Industrial => [("fellingaxe", 0.05f, "pipe"), ("weldingmask", 0.05f, "flare")],
            District.Military => [("falchion", 0.05f, "flashbang"), ("castnet", 0.05f, "flare")],
            District.Waterfront => [("castnet", 0.08f, "cleanwater"), ("slingshot", 0.05f, "harpoon")],
            District.OldTown => [("falchion", 0.04f, "sewingkit"), ("boarspear", 0.06f, "tea")],
            _ => [],
        };
}
