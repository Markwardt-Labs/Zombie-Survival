namespace Markwardt.ZombieSurvival;

/// <summary>The sixth wave of goods: a scything blade, a stagger club, bolt cutters, three armor pieces, a medic's bag and a tool roll (eight pieces of kit with a niche each), and twelve foods and remedies that start short conditions through <see cref="VitalRules"/>. Loot takes weight from older minor entries only, so container totals do not change.</summary>
public static class ItemCatalogSixth
{
    /// <summary>The ids of the melee weapons and tools of this wave that can be held.</summary>
    public static readonly string[] HeldIds = ["scythe", "pickhandle", "boltcutters"];

    /// <summary>The ids of the armor pieces of this wave.</summary>
    public static readonly string[] ArmorIds = ["leatherapron", "pothelm", "ringvest"];

    /// <summary>The ids of the pieces of bag gear of this wave.</summary>
    public static readonly string[] GearIds = ["medbag", "toolroll"];

    /// <summary>The ids of the foods and drinks of this wave that count as hot for the cooking pot.</summary>
    public static readonly string[] HotFood = ["bonebroth", "campcoffee", "elderberrycordial", "fishchowder"];

    /// <summary>The ids of the foods and remedies of this wave.</summary>
    public static readonly string[] RemedyIds = ["bonebroth", "yarrowpoultice", "elderberrycordial", "honeycake", "oatcake", "campcoffee", "smokedsausage", "charcoaltabs", "rehydration", "resinbalm", "peppermint", "fishchowder"];

    /// <summary>The factor on the healing of medicine while the medic's bag is carried.</summary>
    public static readonly float MedbagHeal = 1.15f;

    /// <summary>Gets every item of this group.</summary>
    public static IReadOnlyList<ItemDef> All { get; } =
    [
        new() { Id = "scythe", Name = "Scythe", Kind = ItemKind.Weapon, Description = "A curved field blade on a long snath. Slow, with the second longest reach of any blade, and it leaves a deep cut.", Style = WeaponStyle.HockeyStick, Damage = 23, Reach = 46, Cooldown = 0.88f, Knockback = 40, Durability = 70 },
        new() { Id = "pickhandle", Name = "Pick Handle", Kind = ItemKind.Weapon, Description = "A length of hickory, taped at the grip. Quick and cheap to keep, and a knock on the knee makes the dead stagger.", Style = WeaponStyle.Bat, Damage = 16, Reach = 31, Cooldown = 0.36f, Knockback = 50, Durability = 80 },
        new() { Id = "boltcutters", Name = "Bolt Cutters", Kind = ItemKind.Weapon, Description = "Long jaws on long handles. A poor weapon, but a padlock or a chain gives way to them in half the time of a crowbar.", Style = WeaponStyle.Crowbar, Damage = 11, Reach = 26, Cooldown = 0.6f, Knockback = 30, Durability = 120 },
        new() { Id = "leatherapron", Name = "Leather Apron", Kind = ItemKind.Gadget, MaxStack = 1, Durability = 75, Description = "Wear it on the body: stops 11 percent of the damage you take. A smith's apron, stiff and heavy, and it shrugs off teeth." },
        new() { Id = "pothelm", Name = "Pot Helm", Kind = ItemKind.Gadget, MaxStack = 1, Durability = 90, Description = "Wear it on the head: stops 13 percent of the damage you take. A cooking pot with a strap, dented in a fight or two already." },
        new() { Id = "ringvest", Name = "Ring Vest", Kind = ItemKind.Gadget, MaxStack = 1, Durability = 120, Description = "Wear it on the body: stops 21 percent of the damage you take. Hundreds of steel rings sewn onto leather, noisy and hot." },
        new() { Id = "medbag", Name = "Medic's Bag", Kind = ItemKind.Gadget, MaxStack = 1, Description = "Carry it in the bag: bandages, dressings and other medicine heal 15 percent more. Everything in its place, nothing left to hunt for." },
        new() { Id = "toolroll", Name = "Tool Roll", Kind = ItemKind.Gadget, MaxStack = 1, Description = "Carry it in the bag: crafting keeps the materials 5 percent more often. A canvas roll with a pocket for every file and punch." },
        new() { Id = "bonebroth", Name = "Bone Broth", Kind = ItemKind.Food, MaxStack = 4, Description = "Simmered for a day. Restores 20 health and some stamina, and mends you slowly for 15 seconds.", Heal = 20, Stamina = 15 },
        new() { Id = "yarrowpoultice", Name = "Yarrow Poultice", Kind = ItemKind.Medicine, MaxStack = 4, Description = "Crushed leaf in a cloth. Stops a bleed and keeps a wound from bleeding again for 45 seconds. Restores 12 health.", Heal = 12 },
        new() { Id = "elderberrycordial", Name = "Elderberry Cordial", Kind = ItemKind.Food, MaxStack = 3, Description = "Dark and sweet. Cures sickness and steadies the nerves for a minute. Restores 8 health and some stamina.", Heal = 8, Stamina = 20 },
        new() { Id = "honeycake", Name = "Honey Cake", Kind = ItemKind.Food, MaxStack = 6, Description = "Dense, sticky and gone in four bites. Restores 6 health and a lot of stamina, and your breath comes back faster for a minute and a half.", Heal = 6, Stamina = 45 },
        new() { Id = "oatcake", Name = "Oat Cake", Kind = ItemKind.Food, MaxStack = 8, Description = "A flat baked oat cake, dry but filling. Restores 10 health and some stamina, and your breath comes back faster for 40 seconds.", Heal = 10, Stamina = 30 },
        new() { Id = "campcoffee", Name = "Camp Coffee", Kind = ItemKind.Food, MaxStack = 4, Description = "Black, boiled in a tin. Restores plenty of stamina, your breath comes back faster for two minutes and the cold keeps off for a minute and a half.", Stamina = 55 },
        new() { Id = "smokedsausage", Name = "Smoked Sausage", Kind = ItemKind.Food, MaxStack = 4, Description = "Hard, salty and good for weeks. Restores 20 health and some stamina.", Heal = 20, Stamina = 10 },
        new() { Id = "charcoaltabs", Name = "Charcoal Tablets", Kind = ItemKind.Medicine, MaxStack = 6, Description = "Black and chalky. They soak up what turns the stomach and cure sickness. Restores 4 health.", Heal = 4 },
        new() { Id = "rehydration", Name = "Rehydration Salts", Kind = ItemKind.Medicine, MaxStack = 4, Description = "A sachet of salt and sugar in a bottle of water. Restores a lot of stamina and your breath comes back faster for three minutes. Restores 6 health.", Heal = 6, Stamina = 60 },
        new() { Id = "resinbalm", Name = "Resin Balm", Kind = ItemKind.Medicine, MaxStack = 3, Description = "Pine resin and beeswax. Closes a bleed, mends you slowly for 12 seconds and keeps the cold off for two minutes. Restores 14 health.", Heal = 14 },
        new() { Id = "peppermint", Name = "Peppermint Drops", Kind = ItemKind.Medicine, MaxStack = 8, Description = "A tin of white sweets. Steadies the nerves for 45 seconds. Restores 3 health.", Heal = 3 },
        new() { Id = "fishchowder", Name = "Fish Chowder", Kind = ItemKind.Food, MaxStack = 3, Description = "Thick, hot and salty. Restores 24 health and some stamina, and mends you slowly for ten seconds.", Heal = 24, Stamina = 15 },
    ];

    /// <summary>Returns the recipes of this group; every item above can be made.</summary>
    public static IReadOnlyList<Recipe> Made { get; } =
    [
        new() { Output = "scythe", Station = BaseProjects.Forge, Inputs = new() { ["scrap"] = 4, ["planks"] = 2, ["tape"] = 1 } },
        new() { Output = "pickhandle", Inputs = new() { ["planks"] = 2, ["nails"] = 2, ["tape"] = 1 } },
        new() { Output = "boltcutters", Station = BaseProjects.Workbench, Inputs = new() { ["scrap"] = 4, ["springs"] = 1, ["tape"] = 1 } },
        new() { Output = "leatherapron", Station = BaseProjects.Loom, Inputs = new() { ["leather"] = 3, ["cloth"] = 2 } },
        new() { Output = "pothelm", Inputs = new() { ["scrap"] = 3, ["cloth"] = 1, ["tape"] = 1 } },
        new() { Output = "ringvest", Station = BaseProjects.Forge, Inputs = new() { ["scrap"] = 7, ["wire"] = 3, ["cloth"] = 2, ["leather"] = 1 } },
        new() { Output = "medbag", Station = BaseProjects.Loom, Inputs = new() { ["cloth"] = 4, ["leather"] = 2, ["rope"] = 1 } },
        new() { Output = "toolroll", Station = BaseProjects.Loom, Inputs = new() { ["leather"] = 2, ["cloth"] = 2, ["tape"] = 1 } },
        new() { Output = "bonebroth", Count = 2, Station = BaseProjects.Kitchen, Inputs = new() { ["jerky"] = 1, ["cleanwater"] = 1, ["herbs"] = 1 } },
        new() { Output = "yarrowpoultice", Count = 2, Inputs = new() { ["herbs"] = 2, ["cloth"] = 1 } },
        new() { Output = "elderberrycordial", Station = BaseProjects.Kitchen, Inputs = new() { ["berries"] = 2, ["honey"] = 1, ["cleanwater"] = 1 } },
        new() { Output = "honeycake", Count = 2, Station = BaseProjects.Kitchen, Inputs = new() { ["honey"] = 1, ["bread"] = 1 } },
        new() { Output = "oatcake", Count = 3, Station = BaseProjects.Kitchen, Inputs = new() { ["porridge"] = 1, ["bread"] = 1 } },
        new() { Output = "campcoffee", Count = 2, Station = BaseProjects.Kitchen, Inputs = new() { ["coffee"] = 1, ["cleanwater"] = 1 } },
        new() { Output = "smokedsausage", Count = 2, Station = BaseProjects.Smokehouse, Inputs = new() { ["rabbit"] = 1, ["jerky"] = 1 } },
        new() { Output = "charcoaltabs", Count = 3, Inputs = new() { ["charcoal"] = 1, ["cloth"] = 1 } },
        new() { Output = "rehydration", Count = 2, Station = BaseProjects.Infirmary, Inputs = new() { ["salttabs"] = 1, ["cleanwater"] = 1, ["honey"] = 1 } },
        new() { Output = "resinbalm", Station = BaseProjects.Infirmary, Inputs = new() { ["herbs"] = 2, ["honey"] = 1, ["cloth"] = 1 } },
        new() { Output = "peppermint", Count = 3, Station = BaseProjects.Kitchen, Inputs = new() { ["herbs"] = 1, ["honey"] = 1 } },
        new() { Output = "fishchowder", Station = BaseProjects.Kitchen, Inputs = new() { ["fish"] = 1, ["cleanwater"] = 1, ["herbs"] = 1 } },
    ];

    /// <summary>Returns the ids that only a recipe makes, with no loot table listing them.</summary>
    public static readonly string[] CraftOnly = ["ringvest", "toolroll", "bonebroth", "elderberrycordial", "honeycake", "campcoffee", "rehydration", "resinbalm", "fishchowder", "charcoaltabs"];

    /// <summary>Returns the ordinary item an item of this wave is modeled on, or null when it has none; every item has its own drawn icon in <see cref="ItemIcons"/>.</summary>
    public static string? IconOf(string id)
        => id switch
        {
            "scythe" => "sickle",
            "pickhandle" => "cricketbat",
            "boltcutters" => "crowbar",
            "leatherapron" => "leatherjacket",
            "pothelm" => "hardhat",
            "ringvest" => "flakvest",
            "medbag" => "medkit",
            "toolroll" => "repairkit",
            "bonebroth" => "broth",
            "yarrowpoultice" => "poultice",
            "elderberrycordial" => "tonic",
            "honeycake" => "honey",
            "oatcake" => "porridge",
            "campcoffee" => "coffee",
            "smokedsausage" => "jerky",
            "charcoaltabs" => "charcoal",
            "rehydration" => "puritabs",
            "resinbalm" => "herbalsalve",
            "peppermint" => "vitamins",
            "fishchowder" => "stew",
            _ => null,
        };

    /// <summary>Returns the conditions an item of this wave starts when it is eaten or used.</summary>
    public static IReadOnlyList<VitalEffect> Vitals(string item)
        => item switch
        {
            "bonebroth" => [new(VitalKind.Mending, 15f, 0.8f)],
            "yarrowpoultice" => [new(VitalKind.Clotted, 45f)],
            "elderberrycordial" => [new(VitalKind.Steady, 60f)],
            "honeycake" => [new(VitalKind.Rested, 90f)],
            "oatcake" => [new(VitalKind.Rested, 40f)],
            "campcoffee" => [new(VitalKind.Rested, 120f), new(VitalKind.Warm, 90f)],
            "rehydration" => [new(VitalKind.Rested, 180f)],
            "resinbalm" => [new(VitalKind.Mending, 12f, 1f), new(VitalKind.Warm, 120f)],
            "peppermint" => [new(VitalKind.Steady, 45f)],
            "fishchowder" => [new(VitalKind.Mending, 10f, 0.6f)],
            _ => [],
        };

    /// <summary>Returns the extra loot of a kind of container: each entry takes its weight from an older minor entry of the same table, never from a material the campaign is paid with, so a container's total weight and the economy stay as they were.</summary>
    public static IReadOnlyList<(string Id, float Weight, string Takes)> Swaps(ContainerKind kind)
        => kind switch
        {
            ContainerKind.Tools => [("scythe", 0.05f, "hammer"), ("pickhandle", 0.1f, "wrench"), ("boltcutters", 0.05f, "tireiron")],
            ContainerKind.Locker => [("pickhandle", 0.12f, "hockey"), ("oatcake", 0.15f, "bar")],
            ContainerKind.Maintenance => [("boltcutters", 0.1f, "hammer")],
            ContainerKind.Counter => [("leatherapron", 0.1f, "pan"), ("pothelm", 0.06f, "cleaver"), ("smokedsausage", 0.3f, "jerky")],
            ContainerKind.Fridge => [("smokedsausage", 0.3f, "energydrink")],
            ContainerKind.Wardrobe => [("leatherapron", 0.1f, "bat")],
            ContainerKind.Cabinet => [("pothelm", 0.05f, "pan"), ("peppermint", 0.1f, "tea"), ("yarrowpoultice", 0.1f, "alcohol")],
            ContainerKind.Medical => [("medbag", 0.08f, "water"), ("yarrowpoultice", 0.2f, "water")],
            ContainerKind.CrashCart => [("medbag", 0.06f, "purified")],
            ContainerKind.Shelf => [("oatcake", 0.3f, "bar"), ("peppermint", 0.1f, "tea")],
            ContainerKind.Desk => [("oatcake", 0.15f, "bar"), ("peppermint", 0.1f, "tea")],
            ContainerKind.Register => [("oatcake", 0.2f, "bar")],
            ContainerKind.Vending => [("oatcake", 0.3f, "bar")],
            ContainerKind.Luggage => [("oatcake", 0.2f, "bar"), ("peppermint", 0.1f, "tea")],
            ContainerKind.Crate => [("scythe", 0.04f, "pipe")],
            ContainerKind.Trunk => [("scythe", 0.04f, "hammer")],
            ContainerKind.Armory => [("boltcutters", 0.05f, "hatchet"), ("pickhandle", 0.1f, "baton")],
            ContainerKind.Drawers => [("peppermint", 0.1f, "painkillers")],
            _ => [],
        };

    /// <summary>Returns the weights a district's own pool trades, like <see cref="Swaps"/>.</summary>
    public static IReadOnlyList<(string Id, float Weight, string Takes)> DistrictSwaps(District district)
        => district switch
        {
            District.Downtown => [("peppermint", 0.1f, "painkillers")],
            District.Medical => [("medbag", 0.1f, "bandage"), ("yarrowpoultice", 0.2f, "bandage")],
            District.Industrial => [("scythe", 0.05f, "pipe"), ("boltcutters", 0.1f, "pipe")],
            District.Waterfront => [("boltcutters", 0.08f, "flare")],
            District.OldTown => [("oatcake", 0.2f, "tea"), ("pothelm", 0.05f, "alcohol")],
            _ => [],
        };

    /// <summary>Returns the shifts of weight inside a table that restore the pacing of the campaign: each moves weight from a minor entry to an entry that already exists in the table, so a container's total weight does not change. They are the in place rebalance that goes with the new loot, kept apart so the economy report can be read against them.</summary>
    public static IReadOnlyList<(string Id, float Weight, string Takes)> Shifts(ContainerKind kind)
        => kind switch
        {
            ContainerKind.Lab => [("bottle", 0.4f, "splint")],
            ContainerKind.Cabinet => [("bottle", 0.3f, "screwdriver")],
            ContainerKind.Shelf => [("bottle", 0.3f, "soda")],
            ContainerKind.Crate => [("bottle", 0.4f, "sandbags"), ("wire", 0.3f, "firecracker"), ("planks", 0.4f, "glue")],
            ContainerKind.Trunk => [("bottle", 0.4f, "flare"), ("wire", 0.3f, "hammer"), ("planks", 0.3f, "sandbags")],
            ContainerKind.Tools => [("wire", 0.4f, "sandbags")],
            ContainerKind.Drawers => [("wire", 0.3f, "whistle")],
            _ => [],
        };
}
