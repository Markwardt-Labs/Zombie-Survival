namespace Markwardt.ZombieSurvival;

/// <summary>The mid game variety: more melee weapons, three more firearms, clothing and weather gear, preserved and cooked food, herbal and field medicine, raw materials and throwables. Everything here is appended to the older catalogs, so no id changes.</summary>
public static class ItemCatalogExpanded
{
    /// <summary>The ids of the bag gear: carried in the bag, it changes one thing about how the player copes (see <see cref="GearRules"/>).</summary>
    public static readonly string[] GearIds = ["poncho", "wintercoat", "canteen", "workgloves", "boots"];

    /// <summary>The ids of the items that only a recipe makes, so no loot table lists them.</summary>
    public static readonly string[] CraftOnly = ["spear", "stew", "chili", "smokedfish", "treatedwater", "caltrops", "pistolcrossbow", "hazmat"];

    /// <summary>Gets every item of this group.</summary>
    public static IReadOnlyList<ItemDef> All { get; } =
    [
        new() { Id = "spear", Name = "Sharpened Spear", Kind = ItemKind.Weapon, Description = "A broom handle with a blade lashed on. Long reach, brittle.", Style = WeaponStyle.HockeyStick, Damage = 24, Reach = 48, Cooldown = 0.7f, Knockback = 70, Durability = 50 },
        new() { Id = "rebarclub", Name = "Rebar Club", Kind = ItemKind.Weapon, Description = "A length of reinforcing rod with a taped grip. Ugly and sturdy.", Style = WeaponStyle.Pipe, Damage = 23, Reach = 34, Cooldown = 0.6f, Knockback = 85, Durability = 120 },
        new() { Id = "pickaxe", Name = "Pickaxe", Kind = ItemKind.Weapon, Description = "Swings slowly and goes through anything. Also pries locks.", Style = WeaponStyle.Crowbar, Damage = 36, Reach = 34, Cooldown = 0.85f, Knockback = 80, Durability = 130 },
        new() { Id = "cricketbat", Name = "Cricket Bat", Kind = ItemKind.Weapon, Description = "Flat willow face and a long handle. Quick for its reach.", Style = WeaponStyle.Bat, Damage = 20, Reach = 36, Cooldown = 0.5f, Knockback = 80, Durability = 75 },
        new() { Id = "maul", Name = "Splitting Maul", Kind = ItemKind.Weapon, Description = "Built for logs. Slow and it ends arguments.", Style = WeaponStyle.FireAxe, Damage = 44, Reach = 35, Cooldown = 1.0f, Knockback = 130, Durability = 85 },
        new() { Id = "kukri", Name = "Kukri", Kind = ItemKind.Weapon, Description = "A curved knife that chops like a hatchet and swings like a knife.", Style = WeaponStyle.Machete, Damage = 26, Reach = 30, Cooldown = 0.42f, Knockback = 45, Durability = 70 },

        new() { Id = "pistolcrossbow", Name = "Pistol Crossbow", Kind = ItemKind.Weapon, Description = "Silent and short. One bolt, then a reload.", Style = WeaponStyle.Crossbow, Damage = 28, Reach = 220, Cooldown = 0.7f, Knockback = 40, Durability = 110 },
        new() { Id = "sawedoff", Name = "Sawed-Off Shotgun", Kind = ItemKind.Weapon, Description = "Two shells and a wide, short blast. Deafening.", Style = WeaponStyle.Shotgun, Damage = 45, Reach = 110, Cooldown = 0.7f, Knockback = 120, Durability = 120, Loudness = 420 },
        new() { Id = "smg", Name = "Machine Pistol", Kind = ItemKind.Weapon, Description = "Twenty five rounds of 9mm in a burst. Eats ammunition.", Style = WeaponStyle.Pistol, Damage = 13, Reach = 200, Cooldown = 0.08f, Knockback = 10, Durability = 260, Loudness = 360 },

        new() { Id = "hardhat", Name = "Hard Hat", Kind = ItemKind.Gadget, MaxStack = 1, Durability = 80, Description = "Wear it on the head: stops 10 percent of the damage you take." },
        new() { Id = "gasmask", Name = "Gas Mask", Kind = ItemKind.Gadget, MaxStack = 1, Durability = 70, Description = "Wear it on the head: stops 7 percent of the damage you take and halves the harm of gas, fire and poison." },
        new() { Id = "armyhelmet", Name = "Army Helmet", Kind = ItemKind.Gadget, MaxStack = 1, Durability = 100, Description = "Wear it on the head: stops 16 percent of the damage you take." },
        new() { Id = "hivis", Name = "Hi-Vis Vest", Kind = ItemKind.Gadget, MaxStack = 1, Durability = 50, Description = "Wear it on the body: stops 6 percent of the damage you take. Thin, but it is something." },
        new() { Id = "hazmat", Name = "Hazmat Suit", Kind = ItemKind.Gadget, MaxStack = 1, Durability = 120, Description = "Wear it on the body: stops 14 percent of the damage you take and halves the harm of gas, fire and poison." },

        new() { Id = "poncho", Name = "Rain Poncho", Kind = ItemKind.Gadget, MaxStack = 1, Description = "Carried in the bag, it keeps a thunderstorm from sapping your stamina." },
        new() { Id = "wintercoat", Name = "Winter Coat", Kind = ItemKind.Gadget, MaxStack = 1, Description = "Carried in the bag, it halves what a cold snap does to your stamina." },
        new() { Id = "canteen", Name = "Canteen", Kind = ItemKind.Gadget, MaxStack = 1, Description = "Carried in the bag, it halves what a heatwave does to your stamina." },
        new() { Id = "workgloves", Name = "Work Gloves", Kind = ItemKind.Gadget, MaxStack = 1, Description = "Carried in the bag, they make searching 10 percent faster." },
        new() { Id = "boots", Name = "Sturdy Boots", Kind = ItemKind.Gadget, MaxStack = 1, Description = "Carried in the bag, they make your steps 8 percent quieter." },

        new() { Id = "coffee", Name = "Instant Coffee", Kind = ItemKind.Food, MaxStack = 6, Description = "A jar of grounds and a tin cup. Restores 4 health and a lot of stamina.", Heal = 4, Stamina = 55 },
        new() { Id = "chili", Name = "Hot Chili", Kind = ItemKind.Food, MaxStack = 4, Description = "Beans, herbs and heat. Restores 26 health.", Heal = 26 },
        new() { Id = "tuna", Name = "Canned Tuna", Kind = ItemKind.Food, MaxStack = 6, Description = "Oily and filling. Restores 16 health and some stamina.", Heal = 16, Stamina = 10 },
        new() { Id = "crackers", Name = "Crackers", Kind = ItemKind.Food, MaxStack = 8, Description = "Dry and salty. Restores 5 health and some stamina.", Heal = 5, Stamina = 28 },
        new() { Id = "bread", Name = "Stale Bread", Kind = ItemKind.Food, MaxStack = 4, Description = "Hard crust, soft middle if you are lucky. Restores 11 health and some stamina.", Heal = 11, Stamina = 12 },
        new() { Id = "stew", Name = "Hearty Stew", Kind = ItemKind.Food, MaxStack = 3, Description = "A hot bowl with real meat in it. Restores 42 health and some stamina.", Heal = 42, Stamina = 25 },
        new() { Id = "smokedfish", Name = "Smoked Fish", Kind = ItemKind.Food, MaxStack = 6, Description = "Keeps for weeks. Restores 24 health and some stamina.", Heal = 24, Stamina = 30 },
        new() { Id = "treatedwater", Name = "Treated Water", Kind = ItemKind.Food, MaxStack = 6, Description = "Dirty water with a tablet in it. Safe to drink and restores plenty of stamina.", Stamina = 70 },

        new() { Id = "gauze", Name = "Sterile Gauze", Kind = ItemKind.Medicine, MaxStack = 4, Description = "Clean wraps for a deep wound. Restores 32 health and stops bleeding.", Heal = 32 },
        new() { Id = "herbalsalve", Name = "Herbal Salve", Kind = ItemKind.Medicine, MaxStack = 4, Description = "Crushed herbs in spirits. Restores 28 health, stops bleeding and cures sickness.", Heal = 28 },
        new() { Id = "sutures", Name = "Suture Kit", Kind = ItemKind.Medicine, MaxStack = 2, Description = "Curved needle and thread. Restores 58 health and stops bleeding.", Heal = 58 },
        new() { Id = "vitamins", Name = "Vitamins", Kind = ItemKind.Medicine, MaxStack = 6, Description = "A bottle of chalky tablets. Restores 6 health and some stamina.", Heal = 6, Stamina = 35 },

        new() { Id = "leather", Name = "Leather Scraps", Kind = ItemKind.Material, MaxStack = 10, Description = "Cut from old couches and coats." },
        new() { Id = "glass", Name = "Glass Shards", Kind = ItemKind.Material, MaxStack = 10, Description = "Sharp and clear. Watch your fingers." },
        new() { Id = "copper", Name = "Copper Tubing", Kind = ItemKind.Material, MaxStack = 12, Description = "Soft, bright and easy to bend." },
        new() { Id = "kerosene", Name = "Kerosene", Kind = ItemKind.Material, MaxStack = 3, Description = "Lamp oil. Burns hot and smells worse." },
        new() { Id = "gunpowder", Name = "Gunpowder", Kind = ItemKind.Material, MaxStack = 6, Description = "Black grains in a tin. Keep it away from sparks." },
        new() { Id = "sewingkit", Name = "Sewing Kit", Kind = ItemKind.Material, MaxStack = 3, Description = "Needles, thread and a thimble." },
        new() { Id = "puritabs", Name = "Water Tablets", Kind = ItemKind.Material, MaxStack = 8, Description = "A strip of chlorine tablets for dirty water." },

        new() { Id = "molotov", Name = "Molotov Cocktail", Kind = ItemKind.Gadget, MaxStack = 4, Description = "Use it to throw it ahead. It bursts into a patch of fire that burns for seven seconds and hurts the dead standing in it." },
        new() { Id = "smokebomb", Name = "Smoke Bomb", Kind = ItemKind.Gadget, MaxStack = 4, Description = "Use it to throw it ahead. The thick smoke makes the dead around it lose track of you." },
        new() { Id = "caltrops", Name = "Caltrops", Kind = ItemKind.Gadget, MaxStack = 4, Description = "Use it to scatter them at your feet. A zombie that steps on them is held for a moment and hurt a little." },
    ];

    /// <summary>Returns the recipes that make the items of this group and the new cooking and tailoring at a base.</summary>
    public static IReadOnlyList<Recipe> Made { get; } =
    [
        new() { Output = "spear", Inputs = new() { ["planks"] = 2, ["scrap"] = 2, ["tape"] = 1 } },
        new() { Output = "gauze", Count = 2, Inputs = new() { ["cloth"] = 2, ["antiseptic"] = 1 } },
        new() { Output = "herbalsalve", Inputs = new() { ["herbs"] = 2, ["cloth"] = 1, ["alcohol"] = 1 } },
        new() { Output = "treatedwater", Count = 2, Inputs = new() { ["water"] = 2, ["puritabs"] = 1 } },
        new() { Output = "molotov", Inputs = new() { ["bottle"] = 1, ["kerosene"] = 1, ["cloth"] = 1 } },
        new() { Output = "caltrops", Count = 2, Inputs = new() { ["nails"] = 8, ["wire"] = 1 } },
        new() { Output = "poncho", Inputs = new() { ["cloth"] = 6, ["tape"] = 1 } },
        new() { Output = "canteen", Inputs = new() { ["scrap"] = 3, ["cloth"] = 1, ["tape"] = 1 } },
        new() { Output = "workgloves", Inputs = new() { ["leather"] = 2, ["cloth"] = 1 } },
        new() { Output = "boots", Inputs = new() { ["leather"] = 3, ["rope"] = 1, ["glue"] = 1 } },
        new() { Output = "hardhat", Inputs = new() { ["scrap"] = 3, ["cloth"] = 1, ["tape"] = 1 } },
        new() { Output = "hivis", Inputs = new() { ["cloth"] = 5, ["tape"] = 1 } },
        new() { Output = "gasmask", Station = BaseProjects.Workbench, Inputs = new() { ["cloth"] = 2, ["glass"] = 2, ["tape"] = 2, ["scrap"] = 1 } },
        new() { Output = "wintercoat", Inputs = new() { ["leather"] = 4, ["cloth"] = 6, ["sewingkit"] = 1 } },
        new() { Output = "rebarclub", Station = BaseProjects.Workbench, Inputs = new() { ["scrap"] = 4, ["tape"] = 2 } },
        new() { Output = "maul", Station = BaseProjects.Workbench, Inputs = new() { ["planks"] = 2, ["scrap"] = 4, ["nails"] = 4, ["tape"] = 1 } },
        new() { Output = "pickaxe", Station = BaseProjects.Workbench, Inputs = new() { ["planks"] = 1, ["scrap"] = 5, ["fittings"] = 1, ["tape"] = 1 } },
        new() { Output = "pistolcrossbow", Station = BaseProjects.Workbench, Inputs = new() { ["springs"] = 2, ["scrap"] = 3, ["wire"] = 1, ["tape"] = 1 } },
        new() { Output = "gunpowder", Count = 2, Station = BaseProjects.Armory, Source = SourceKind.LightWeapons, Inputs = new() { ["chemicals"] = 1, ["cloth"] = 1 } },
        new() { Output = "smokebomb", Count = 2, Station = BaseProjects.Armory, Source = SourceKind.LightWeapons, Inputs = new() { ["chemicals"] = 1, ["cloth"] = 2, ["gunpowder"] = 1 } },
        new() { Output = "sawedoff", Station = BaseProjects.Armory, Source = SourceKind.LightWeapons, Inputs = new() { ["steelpipe"] = 1, ["springs"] = 2, ["planks"] = 1, ["tape"] = 1 } },
        new() { Output = "armyhelmet", Station = BaseProjects.Armory, Source = SourceKind.LightWeapons, Inputs = new() { ["scrap"] = 3, ["sheet"] = 1, ["cloth"] = 2, ["tape"] = 1 } },
        new() { Output = "smg", Station = BaseProjects.HeavyArmory, Source = SourceKind.HeavyWeapons, Engineers = 1, Inputs = new() { ["steelpipe"] = 1, ["gears"] = 3, ["springs"] = 3, ["sheet"] = 1, ["scrap"] = 4, ["copper"] = 2 } },
        new() { Output = "stew", Count = 2, Station = BaseProjects.Kitchen, Inputs = new() { ["beans"] = 2, ["jerky"] = 1, ["herbs"] = 1 } },
        new() { Output = "chili", Count = 2, Station = BaseProjects.Kitchen, Inputs = new() { ["beans"] = 2, ["herbs"] = 1, ["water"] = 1 } },
        new() { Output = "smokedfish", Count = 2, Station = BaseProjects.Smokehouse, Inputs = new() { ["fish"] = 2 } },
        new() { Output = "sutures", Count = 2, Station = BaseProjects.Infirmary, Inputs = new() { ["syringekit"] = 1, ["cloth"] = 2, ["alcohol"] = 1 } },
        new() { Output = "hazmat", Station = BaseProjects.Laboratory, Inputs = new() { ["cloth"] = 8, ["tape"] = 3, ["glue"] = 2, ["chemicals"] = 1 } },
    ];

    /// <summary>Returns the extra loot of a kind of container: each entry takes its weight from an older entry of the same table (the third value), never from the materials the campaign is paid with, so the total weight of a container and the supply of the economy do not change.</summary>
    public static IReadOnlyList<(string Id, float Weight, string Takes)> Swaps(ContainerKind kind)
        => kind switch
        {
            ContainerKind.Fridge => [("tuna", 0.8f, "soda"), ("bread", 0.5f, "water"), ("crackers", 0.4f, "bar")],
            ContainerKind.Cabinet => [("tuna", 0.5f, "beans"), ("crackers", 0.4f, "bar"), ("gauze", 0.2f, "bandage"), ("vitamins", 0.2f, "painkillers"), ("sewingkit", 0.15f, "glue"), ("puritabs", 0.2f, "tea"), ("herbalsalve", 0.1f, "tea")],
            ContainerKind.Drawers => [("sewingkit", 0.3f, "knife"), ("puritabs", 0.2f, "bar"), ("vitamins", 0.2f, "painkillers"), ("gauze", 0.2f, "bandage"), ("copper", 0.3f, "screwdriver")],
            ContainerKind.Shelf => [("tuna", 0.8f, "soda"), ("crackers", 0.6f, "bar"), ("coffee", 0.5f, "water"), ("bread", 0.3f, "fruit"), ("puritabs", 0.2f, "tea")],
            ContainerKind.Desk => [("coffee", 0.4f, "energydrink"), ("crackers", 0.3f, "bar"), ("cricketbat", 0.08f, "golfclub"), ("copper", 0.2f, "screwdriver")],
            ContainerKind.Medical => [("gauze", 0.8f, "bandage"), ("vitamins", 0.5f, "painkillers"), ("puritabs", 0.3f, "water"), ("sutures", 0.12f, "splint"), ("herbalsalve", 0.2f, "painkillers")],
            ContainerKind.Tools => [("kerosene", 0.4f, "glue"), ("copper", 1.2f, "tape"), ("glass", 0.6f, "screwdriver"), ("rebarclub", 0.4f, "pipe"), ("maul", 0.15f, "sledge"), ("pickaxe", 0.2f, "shovel"), ("workgloves", 0.3f, "hammer"), ("hardhat", 0.1f, "wrench"), ("kukri", 0.05f, "hatchet")],
            ContainerKind.Crate => [("copper", 0.5f, "tape"), ("glass", 0.4f, "beans"), ("leather", 0.4f, "beans"), ("gunpowder", 0.12f, "firecracker"), ("rebarclub", 0.15f, "pipe"), ("hivis", 0.1f, "crowbar")],
            ContainerKind.Locker => [("cricketbat", 0.2f, "hockey"), ("tuna", 0.2f, "bar"), ("hardhat", 0.12f, "flashlight"), ("boots", 0.1f, "bat"), ("hivis", 0.1f, "bar"), ("armyhelmet", 0.04f, "golfclub"), ("coffee", 0.2f, "energydrink")],
            ContainerKind.Register => [("crackers", 0.3f, "bar"), ("coffee", 0.2f, "energydrink")],
            ContainerKind.Wardrobe => [("leather", 0.5f, "bandage"), ("boots", 0.1f, "bat"), ("wintercoat", 0.04f, "katana"), ("poncho", 0.05f, "golfclub"), ("sewingkit", 0.15f, "tape")],
            ContainerKind.Safe => [("kukri", 0.25f, "machete"), ("sutures", 0.2f, "splint"), ("gunpowder", 0.3f, "purified"), ("sawedoff", 0.12f, "axe"), ("vitamins", 0.2f, "painkillers")],
            ContainerKind.Bookcase => [("leather", 0.2f, "bar"), ("coffee", 0.1f, "tea")],
            ContainerKind.Counter => [("coffee", 0.6f, "tea"), ("bread", 0.6f, "fruit"), ("crackers", 0.4f, "soda"), ("tuna", 0.4f, "beans")],
            ContainerKind.Armory => [("gunpowder", 0.5f, "tape"), ("smokebomb", 0.2f, "firecracker"), ("armyhelmet", 0.1f, "riotshield"), ("molotov", 0.1f, "flare")],
            ContainerKind.Lab => [("puritabs", 0.5f, "purified"), ("vitamins", 0.4f, "painkillers"), ("glass", 0.4f, "alcohol"), ("gauze", 0.3f, "bandage")],
            ContainerKind.Trunk => [("poncho", 0.08f, "water"), ("canteen", 0.08f, "water"), ("boots", 0.08f, "jerky"), ("wintercoat", 0.04f, "water"), ("kerosene", 0.3f, "tape"), ("cricketbat", 0.1f, "shovel"), ("copper", 0.3f, "jerky"), ("pickaxe", 0.1f, "shovel")],
            ContainerKind.Vehicle => [("kerosene", 0.1f, "tape"), ("hivis", 0.12f, "tireiron"), ("coffee", 0.2f, "water"), ("canteen", 0.05f, "water"), ("crackers", 0.2f, "jerky")],
            ContainerKind.Mailbox => [("crackers", 0.3f, "soda")],
            ContainerKind.Dumpster => [("glass", 0.5f, "beans"), ("leather", 0.4f, "tape"), ("copper", 0.3f, "tape")],
            ContainerKind.Vending => [("crackers", 1.2f, "bar"), ("coffee", 0.3f, "tea")],
            ContainerKind.Cargo => [("copper", 0.4f, "tape"), ("hivis", 0.1f, "crowbar"), ("hardhat", 0.1f, "tape"), ("glass", 0.3f, "tape")],
            ContainerKind.Luggage => [("leather", 0.5f, "water"), ("vitamins", 0.2f, "painkillers"), ("crackers", 0.3f, "bar"), ("poncho", 0.08f, "flashlight")],
            ContainerKind.Kiosk => [("coffee", 0.3f, "soda"), ("crackers", 0.3f, "bar"), ("copper", 0.2f, "mapfragment")],
            ContainerKind.StreetLocker => [("cricketbat", 0.1f, "hockey"), ("hivis", 0.1f, "bandage"), ("boots", 0.05f, "water")],
            ContainerKind.MilitaryCrate => [("gunpowder", 0.3f, "tape"), ("armyhelmet", 0.06f, "bar"), ("smokebomb", 0.2f, "flare"), ("puritabs", 0.3f, "water"), ("canteen", 0.1f, "water")],
            ContainerKind.CrashCart => [("gauze", 0.6f, "bandage"), ("vitamins", 0.3f, "painkillers"), ("puritabs", 0.2f, "purified")],
            ContainerKind.Maintenance => [("copper", 0.5f, "screwdriver"), ("workgloves", 0.2f, "tape"), ("hardhat", 0.1f, "flashlight"), ("kerosene", 0.1f, "pipe"), ("hivis", 0.1f, "hammer")],
            ContainerKind.Reliquary => [("leather", 0.2f, "bandage"), ("kerosene", 0.1f, "alcohol")],
            _ => [],
        };

    /// <summary>Returns the weights a district's own pool trades: the new items of its streets replace part of an older entry of the pool, so the pool keeps its total.</summary>
    public static IReadOnlyList<(string Id, float Weight, string Takes)> DistrictSwaps(District district)
        => district switch
        {
            District.Downtown => [("coffee", 0.4f, "energydrink"), ("copper", 0.4f, "mapfragment"), ("hivis", 0.1f, "painkillers")],
            District.Medical => [("gauze", 0.4f, "bandage"), ("sutures", 0.15f, "ivbag"), ("vitamins", 0.3f, "purified"), ("puritabs", 0.3f, "adrenaline"), ("herbalsalve", 0.2f, "antiseptic"), ("gasmask", 0.1f, "scalpel")],
            District.Military => [("armyhelmet", 0.1f, "flakvest"), ("smg", 0.08f, "pistol"), ("kukri", 0.2f, "combatknife"), ("smokebomb", 0.4f, "flare"), ("canteen", 0.15f, "jerky"), ("gunpowder", 0.4f, "flashbang"), ("puritabs", 0.3f, "bandage")],
            District.Industrial => [("pickaxe", 0.25f, "steelpipe"), ("rebarclub", 0.4f, "pipe"), ("hardhat", 0.3f, "ballbearings"), ("workgloves", 0.3f, "ballbearings"), ("copper", 0.6f, "hydraulicfluid"), ("kerosene", 0.2f, "hydraulicfluid"), ("hivis", 0.2f, "ballbearings"), ("maul", 0.12f, "weldingtorch")],
            District.Waterfront => [("poncho", 0.2f, "cleanwater"), ("boots", 0.2f, "cleanwater"), ("smokedfish", 0.4f, "cleanwater"), ("tuna", 0.4f, "cleanwater"), ("canteen", 0.1f, "flare")],
            District.OldTown => [("leather", 0.5f, "tea"), ("sewingkit", 0.3f, "alcohol"), ("wintercoat", 0.06f, "ornatedagger"), ("kukri", 0.1f, "sabre")],
            _ => [],
        };
}
