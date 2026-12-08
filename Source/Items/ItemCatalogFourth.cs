namespace Markwardt.ZombieSurvival;

/// <summary>The fourth wave of goods: a family of thrown weapons, two bows, a glass trap and a fire trap, four melee weapons with an edge or a stagger, a repair kit ladder, and thirteen remedies, drinks and meals with simple effects (stopping a bleed, a slow heal, a second wind, warmth, steadier nerves). Everything is appended to the older catalogs, loot takes its weight from older minor entries (never materials the campaign is paid with) and every item but the unlabeled can has a recipe.</summary>
public static class ItemCatalogFourth
{
    /// <summary>The ids of the thrown weapons: used from the bag, they fly along the lane and are spent.</summary>
    public static readonly string[] ThrownIds = ["throwingknife", "throwingaxe", "javelin", "bolas"];

    /// <summary>The ids of the melee weapons with a special edge.</summary>
    public static readonly string[] EdgedIds = ["boningknife", "bicyclechain", "quarterstaff", "ironmace"];

    /// <summary>The ids of the foods and drinks that count as hot for the cooking pot.</summary>
    public static readonly string[] HotFood = ["chickensoup", "hotcocoa", "willowtea", "gingertea"];

    /// <summary>The ids of the repair kits, from the weakest to the strongest, for the weapon in hand.</summary>
    public static readonly string[] WeaponKits = ["quickpatch", "repairkit", "masterkit"];

    /// <summary>The ids of the kits that mend worn armor, from the weakest to the strongest.</summary>
    public static readonly string[] ArmorKits = ["patchkit", "tailorkit"];

    /// <summary>Gets every item of this group.</summary>
    public static IReadOnlyList<ItemDef> All { get; } =
    [
        new() { Id = "throwingknife", Name = "Throwing Knife", Kind = ItemKind.Gadget, MaxStack = 8, Description = "Use it to throw it along the lane at the first zombie ahead. Light, quiet and it leaves a bleeding cut. Spent when thrown." },
        new() { Id = "throwingaxe", Name = "Throwing Axe", Kind = ItemKind.Gadget, MaxStack = 4, Description = "Use it to throw it at the first zombie ahead. It hits hard and rocks the target back on its heels. Spent when thrown." },
        new() { Id = "javelin", Name = "Javelin", Kind = ItemKind.Gadget, MaxStack = 4, Description = "A sharpened shaft with a long throw. It goes through the first zombie and into the next. Spent when thrown." },
        new() { Id = "bolas", Name = "Bolas", Kind = ItemKind.Gadget, MaxStack = 4, Description = "Weighted cord that ties up legs. It barely hurts, but up to two zombies stand tangled for a few seconds. Spent when thrown." },
        new() { Id = "bow", Name = "Hunting Bow", Kind = ItemKind.Weapon, Description = "Silent and light. Fires one arrow, then needs a reload.", Style = WeaponStyle.Crossbow, Damage = 26, Reach = 280, Cooldown = 0.8f, Knockback = 35, Durability = 110 },
        new() { Id = "compoundbow", Name = "Compound Bow", Kind = ItemKind.Weapon, Description = "Silent with a long draw. The arrow goes through the first zombie.", Style = WeaponStyle.Crossbow, Damage = 34, Reach = 330, Cooldown = 0.95f, Knockback = 45, Durability = 140 },
        new() { Id = "arrow", Name = "Arrows", Kind = ItemKind.Material, MaxStack = 15, Description = "Straight shafts with steel heads, for a bow." },
        new() { Id = "glasstrap", Name = "Glass Trap", Kind = ItemKind.Gadget, MaxStack = 3, Description = "Use it to scatter broken glass on a bottle rack of wire. A zombie that steps on it bleeds and stumbles. Breaks when it goes off." },
        new() { Id = "firetrap", Name = "Fire Trap", Kind = ItemKind.Gadget, MaxStack = 2, Description = "Use it to set a jar of fuel on a tripwire. A zombie that trips it is caught in a burst of flame. Burns away when it goes off." },
        new() { Id = "boningknife", Name = "Boning Knife", Kind = ItemKind.Weapon, Description = "Thin, curved and wicked. Every cut keeps bleeding for a few seconds.", Style = WeaponStyle.Knife, Damage = 12, Reach = 22, Cooldown = 0.28f, Knockback = 20, Durability = 55 },
        new() { Id = "bicyclechain", Name = "Bicycle Chain", Kind = ItemKind.Weapon, Description = "Heavy links on a rag grip. Lashes open a cut and sometimes knocks the target off balance.", Style = WeaponStyle.Pipe, Damage = 15, Reach = 36, Cooldown = 0.5f, Knockback = 40, Durability = 60 },
        new() { Id = "quarterstaff", Name = "Quarterstaff", Kind = ItemKind.Weapon, Description = "Seasoned ash, taller than you. Long reach, and a hard knock to the knees staggers the dead.", Style = WeaponStyle.HockeyStick, Damage = 14, Reach = 44, Cooldown = 0.52f, Knockback = 75, Durability = 95 },
        new() { Id = "ironmace", Name = "Iron Mace", Kind = ItemKind.Weapon, Description = "A flanged head on a short haft. Slow, and the dead reel for a moment after a hit.", Style = WeaponStyle.Bat, Damage = 25, Reach = 30, Cooldown = 0.75f, Knockback = 90, Durability = 90 },
        new() { Id = "quickpatch", Name = "Tape Patch", Kind = ItemKind.Gadget, MaxStack = 6, Description = "Use it to wrap the weapon in your hand: it regains 20 percent of its condition. Works anywhere, and does the job barely." },
        new() { Id = "masterkit", Name = "Armorer's Kit", Kind = ItemKind.Gadget, MaxStack = 2, Description = "Use it to put the weapon in your hand nearly right again: it regains 80 percent of its condition. Works anywhere." },
        new() { Id = "tailorkit", Name = "Tailor's Kit", Kind = ItemKind.Gadget, MaxStack = 2, Description = "Use it to restack the padding and stitching of what you wear: each worn piece regains 75 percent of its condition." },
        new() { Id = "pressuredressing", Name = "Pressure Dressing", Kind = ItemKind.Medicine, MaxStack = 4, Description = "A thick pad and a strap. Stops a bleed at once and restores 18 health.", Heal = 18 },
        new() { Id = "tourniquet", Name = "Tourniquet", Kind = ItemKind.Medicine, MaxStack = 3, Description = "Cinch it and the bleeding stops. Restores only 4 health.", Heal = 4 },
        new() { Id = "clottingpowder", Name = "Clotting Powder", Kind = ItemKind.Medicine, MaxStack = 3, Description = "Pour it into a wound: the bleed stops and you will not bleed again for a minute and a half. Restores 6 health.", Heal = 6 },
        new() { Id = "willowtea", Name = "Willow Bark Tea", Kind = ItemKind.Food, MaxStack = 4, Description = "Bitter and hot. Restores 6 health, some stamina, and mends you slowly for 20 seconds.", Heal = 6, Stamina = 15 },
        new() { Id = "salttabs", Name = "Salt Tablets", Kind = ItemKind.Medicine, MaxStack = 6, Description = "Staves off the shakes of a long day. Restores some stamina, and your breath comes back faster for two minutes.", Stamina = 25 },
        new() { Id = "hotcocoa", Name = "Hot Cocoa", Kind = ItemKind.Food, MaxStack = 4, Description = "Sweet and scalding. Restores 8 health and stamina, and keeps the cold off for three minutes.", Heal = 8, Stamina = 30 },
        new() { Id = "gingertea", Name = "Ginger Tea", Kind = ItemKind.Food, MaxStack = 4, Description = "Settles a sour stomach. Restores 10 health and some stamina and cures sickness.", Heal = 10, Stamina = 30 },
        new() { Id = "iodine", Name = "Iodine Swab", Kind = ItemKind.Medicine, MaxStack = 4, Description = "Brown and stinging. Cleans a wound so it stops bleeding and cures sickness. Restores 12 health.", Heal = 12 },
        new() { Id = "chickensoup", Name = "Chicken Soup", Kind = ItemKind.Food, MaxStack = 3, Description = "A pot of it, for a bad day. Restores 22 health, cures sickness and steadies the nerves for a minute and a half.", Heal = 22, Stamina = 15 },
        new() { Id = "moonshine", Name = "Moonshine", Kind = ItemKind.Food, MaxStack = 3, Description = "Clear and rough. Steadies the nerves for two minutes. It is not always clean.", Stamina = 10 },
        new() { Id = "dentedcan", Name = "Dented Can", Kind = ItemKind.Food, MaxStack = 6, Description = "The label is gone and the seam bulges. Restores 18 health, if it agrees with you.", Heal = 18 },
        new() { Id = "glucose", Name = "Glucose Gel", Kind = ItemKind.Medicine, MaxStack = 4, Description = "A sticky sachet. Restores a lot of stamina and your breath comes back faster for a minute.", Stamina = 55 },
        new() { Id = "hardtack", Name = "Hardtack", Kind = ItemKind.Food, MaxStack = 8, Description = "Flour and water baked until it could stop a bullet. Restores 6 health and plenty of stamina.", Heal = 6, Stamina = 40 },
    ];

    /// <summary>Returns the recipes of this group; every item above can be made.</summary>
    public static IReadOnlyList<Recipe> Made { get; } =
    [
        new() { Output = "throwingknife", Count = 3, Station = BaseProjects.Workbench, Inputs = new() { ["scrap"] = 3, ["tape"] = 1 } },
        new() { Output = "throwingaxe", Count = 2, Station = BaseProjects.Workbench, Inputs = new() { ["scrap"] = 4, ["planks"] = 1, ["tape"] = 1 } },
        new() { Output = "javelin", Count = 2, Inputs = new() { ["planks"] = 2, ["scrap"] = 1, ["tape"] = 1 } },
        new() { Output = "bolas", Count = 2, Inputs = new() { ["rope"] = 1, ["bottle"] = 1, ["cloth"] = 1 } },
        new() { Output = "bow", Inputs = new() { ["planks"] = 2, ["rope"] = 1, ["tape"] = 1 } },
        new() { Output = "compoundbow", Station = BaseProjects.Workbench, Inputs = new() { ["scrap"] = 3, ["springs"] = 2, ["rope"] = 2, ["gears"] = 2 } },
        new() { Output = "arrow", Count = 5, Inputs = new() { ["planks"] = 1, ["scrap"] = 1, ["cloth"] = 1 } },
        new() { Output = "glasstrap", Inputs = new() { ["glass"] = 2, ["wire"] = 1, ["bottle"] = 1 } },
        new() { Output = "firetrap", Station = BaseProjects.Workbench, Inputs = new() { ["bottle"] = 1, ["kerosene"] = 1, ["wire"] = 2, ["springs"] = 1 } },
        new() { Output = "boningknife", Station = BaseProjects.Workbench, Inputs = new() { ["scrap"] = 2, ["leather"] = 1, ["tape"] = 1 } },
        new() { Output = "bicyclechain", Inputs = new() { ["scrap"] = 4, ["rubber"] = 1, ["cloth"] = 1 } },
        new() { Output = "quarterstaff", Inputs = new() { ["planks"] = 3, ["tape"] = 1, ["rubber"] = 1 } },
        new() { Output = "ironmace", Station = BaseProjects.Armory, Inputs = new() { ["scrap"] = 6, ["planks"] = 1, ["nails"] = 3 } },
        new() { Output = "quickpatch", Count = 2, Inputs = new() { ["tape"] = 1, ["cloth"] = 1 } },
        new() { Output = "masterkit", Station = BaseProjects.Armory, Inputs = new() { ["repairkit"] = 1, ["gears"] = 1, ["glue"] = 1, ["leather"] = 1 } },
        new() { Output = "tailorkit", Station = BaseProjects.Workbench, Inputs = new() { ["sewingkit"] = 1, ["leather"] = 2, ["cloth"] = 3 } },
        new() { Output = "pressuredressing", Count = 2, Inputs = new() { ["cloth"] = 3, ["tape"] = 1, ["bandage"] = 1 } },
        new() { Output = "tourniquet", Inputs = new() { ["cloth"] = 1, ["rope"] = 1, ["planks"] = 1 } },
        new() { Output = "clottingpowder", Station = BaseProjects.Infirmary, Inputs = new() { ["chemicals"] = 1, ["herbs"] = 1, ["cloth"] = 1 } },
        new() { Output = "willowtea", Count = 2, Station = BaseProjects.Kitchen, Inputs = new() { ["herbs"] = 2, ["cleanwater"] = 1 } },
        new() { Output = "salttabs", Count = 3, Station = BaseProjects.Infirmary, Inputs = new() { ["chemicals"] = 1, ["vitamins"] = 1 } },
        new() { Output = "hotcocoa", Count = 2, Station = BaseProjects.Kitchen, Inputs = new() { ["coffee"] = 1, ["bar"] = 1, ["cleanwater"] = 1 } },
        new() { Output = "gingertea", Count = 2, Station = BaseProjects.Kitchen, Inputs = new() { ["tea"] = 1, ["herbs"] = 1 } },
        new() { Output = "iodine", Count = 2, Inputs = new() { ["alcohol"] = 1, ["chemicals"] = 1, ["cloth"] = 1 } },
        new() { Output = "chickensoup", Station = BaseProjects.Kitchen, Inputs = new() { ["soup"] = 1, ["rabbit"] = 1, ["herbs"] = 1 } },
        new() { Output = "moonshine", Count = 2, Station = BaseProjects.Kitchen, Inputs = new() { ["alcohol"] = 1, ["bread"] = 1, ["copper"] = 1 } },
        new() { Output = "glucose", Count = 2, Station = BaseProjects.Infirmary, Inputs = new() { ["honey"] = 1, ["cleanwater"] = 1, ["vitamins"] = 1 } },
        new() { Output = "hardtack", Count = 4, Station = BaseProjects.Kitchen, Inputs = new() { ["bread"] = 2, ["cleanwater"] = 1 } },
    ];

    /// <summary>Returns the ids that only a recipe makes, with no loot table listing them: no tin of this wave is ever found as is.</summary>
    public static readonly string[] CraftOnly = ["glasstrap", "throwingaxe", "javelin", "bolas", "compoundbow", "firetrap", "bicyclechain", "ironmace", "masterkit", "tailorkit", "willowtea", "hotcocoa", "gingertea", "chickensoup", "hardtack", "clottingpowder", "salttabs"];

    /// <summary>Returns the ordinary item whose icon an item of this wave shows, or null when it has its own.</summary>
    public static string? IconOf(string id)
        => id switch
        {
            "throwingknife" => "scalpel",
            "throwingaxe" => "hatchet",
            "javelin" => "spear",
            "bolas" => "rope",
            "bow" => "crossbow",
            "compoundbow" => "pistolcrossbow",
            "arrow" => "bolt",
            "glasstrap" => "caltrops",
            "firetrap" => "molotov",
            "boningknife" => "combatknife",
            "bicyclechain" => "pipe",
            "quarterstaff" => "walkingstick",
            "ironmace" => "maul",
            "quickpatch" => "tape",
            "masterkit" => "repairkit",
            "tailorkit" => "patchkit",
            "pressuredressing" => "gauze",
            "tourniquet" => "bandage",
            "clottingpowder" => "vitamins",
            "willowtea" => "tea",
            "salttabs" => "painkillers",
            "hotcocoa" => "coffee",
            "gingertea" => "tea",
            "iodine" => "antiseptic",
            "chickensoup" => "soup",
            "moonshine" => "alcohol",
            "dentedcan" => "beans",
            "glucose" => "energydrink",
            "hardtack" => "crackers",
            _ => null,
        };

    /// <summary>Returns the extra loot of a kind of container: each entry takes its weight from an older minor entry of the same table, never from a material the campaign is paid with, so a container's total weight and the economy stay as they were.</summary>
    public static IReadOnlyList<(string Id, float Weight, string Takes)> Swaps(ContainerKind kind)
        => kind switch
        {
            ContainerKind.Fridge => [("dentedcan", 0.3f, "soda"), ("moonshine", 0.05f, "energydrink")],
            ContainerKind.Cabinet => [("pressuredressing", 0.2f, "bandage"), ("iodine", 0.2f, "antiseptic"), ("tourniquet", 0.08f, "whistle"), ("dentedcan", 0.3f, "water")],
            ContainerKind.Drawers => [("tourniquet", 0.08f, "bar"), ("quickpatch", 0.2f, "firecracker"), ("salttabs", 0.1f, "painkillers")],
            ContainerKind.Shelf => [("dentedcan", 0.4f, "soda"), ("hardtack", 0.3f, "energydrink"), ("quickpatch", 0.1f, "bottle")],
            ContainerKind.Desk => [("salttabs", 0.1f, "painkillers"), ("boningknife", 0.05f, "cleaver"), ("quickpatch", 0.1f, "energydrink")],
            ContainerKind.Medical => [("pressuredressing", 0.5f, "bandage"), ("iodine", 0.4f, "antiseptic"), ("tourniquet", 0.25f, "water"), ("glucose", 0.15f, "painkillers")],
            ContainerKind.Tools => [("quickpatch", 0.3f, "screwdriver"), ("masterkit", 0.04f, "wrench"), ("bicyclechain", 0.05f, "shovel"), ("ironmace", 0.04f, "hammer")],
            ContainerKind.Crate => [("arrow", 0.2f, "firecracker"), ("javelin", 0.04f, "shovel")],
            ContainerKind.Locker => [("bow", 0.05f, "baton"), ("arrow", 0.2f, "whistle"), ("quarterstaff", 0.08f, "hockey"), ("throwingknife", 0.15f, "golfclub"), ("tourniquet", 0.1f, "cleanwater")],
            ContainerKind.Register => [("dentedcan", 0.2f, "energydrink")],
            ContainerKind.Wardrobe => [("quarterstaff", 0.05f, "golfclub"), ("tailorkit", 0.03f, "mapfragment")],
            ContainerKind.Safe => [("compoundbow", 0.04f, "riotshield"), ("clottingpowder", 0.15f, "antiseptic"), ("glucose", 0.2f, "painkillers"), ("moonshine", 0.1f, "purified")],
            ContainerKind.Counter => [("dentedcan", 0.3f, "soda"), ("boningknife", 0.2f, "cleaver"), ("hardtack", 0.2f, "tea")],
            ContainerKind.Armory => [("bow", 0.1f, "baton"), ("arrow", 0.3f, "flare"), ("throwingaxe", 0.05f, "spikedbat"), ("ironmace", 0.05f, "riotshield"), ("clottingpowder", 0.1f, "bandage")],
            ContainerKind.Lab => [("iodine", 0.4f, "antiseptic"), ("salttabs", 0.3f, "painkillers"), ("clottingpowder", 0.2f, "bandage")],
            ContainerKind.Trunk => [("bow", 0.06f, "shovel"), ("arrow", 0.2f, "flare"), ("quickpatch", 0.2f, "jerky"), ("dentedcan", 0.2f, "water")],
            ContainerKind.Vehicle => [("quickpatch", 0.15f, "bottle"), ("tourniquet", 0.08f, "bandage")],
            ContainerKind.Dumpster => [("dentedcan", 0.3f, "beans")],
            ContainerKind.Vending => [("hardtack", 0.3f, "crackers")],
            ContainerKind.Luggage => [("moonshine", 0.05f, "jerky"), ("hardtack", 0.2f, "crackers")],
            ContainerKind.MilitaryCrate => [("tourniquet", 0.2f, "bandage"), ("glucose", 0.2f, "painkillers"), ("masterkit", 0.05f, "jerky")],
            ContainerKind.Maintenance => [("quickpatch", 0.2f, "screwdriver")],
            ContainerKind.CrashCart => [("pressuredressing", 0.3f, "bandage"), ("tourniquet", 0.2f, "water")],
            _ => [],
        };

    /// <summary>Returns the weights a district's own pool trades, like <see cref="Swaps"/>.</summary>
    public static IReadOnlyList<(string Id, float Weight, string Takes)> DistrictSwaps(District district)
        => district switch
        {
            District.Downtown => [("salttabs", 0.15f, "painkillers"), ("quickpatch", 0.15f, "energydrink")],
            District.Medical => [("pressuredressing", 0.4f, "bandage"), ("iodine", 0.3f, "antiseptic"), ("tourniquet", 0.25f, "adrenaline"), ("clottingpowder", 0.2f, "purified")],
            District.Military => [("compoundbow", 0.05f, "flakvest"), ("throwingknife", 0.2f, "flashbang"), ("masterkit", 0.1f, "jerky"), ("tourniquet", 0.25f, "bandage"), ("arrow", 0.2f, "flare")],
            District.Industrial => [("bicyclechain", 0.1f, "pipe"), ("ironmace", 0.08f, "pipe")],
            District.Waterfront => [("bolas", 0.2f, "cleanwater"), ("javelin", 0.1f, "harpoon"), ("hardtack", 0.3f, "cleanwater")],
            District.OldTown => [("tailorkit", 0.1f, "sewingkit"), ("quarterstaff", 0.1f, "tea"), ("moonshine", 0.15f, "alcohol"), ("hardtack", 0.2f, "tea")],
            _ => [],
        };
}
