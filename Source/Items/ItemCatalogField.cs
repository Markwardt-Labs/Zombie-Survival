namespace Markwardt.ZombieSurvival;

/// <summary>The second wave of mid game goods: field kits that repair weapons and armor, a pair of scouting tools, a bedroll, camp gear, three more blades, plain cooked and canned food, two remedies and dog biscuits. Everything is appended to the older catalogs, so no id changes, and loot takes its weight from older entries.</summary>
public static class ItemCatalogField
{
    /// <summary>The ids of the bag gear of this group: carried in the bag, each changes one small thing (see <see cref="GearRules"/>).</summary>
    public static readonly string[] GearIds = ["cookpot", "thermos", "whetstone"];

    /// <summary>The ids of the items that only a recipe makes, so no loot table lists them.</summary>
    public static readonly string[] CraftOnly = ["charcoal", "porridge", "broth", "trailmix", "dogbiscuit"];

    /// <summary>Gets every item of this group.</summary>
    public static IReadOnlyList<ItemDef> All { get; } =
    [
        new() { Id = "repairkit", Name = "Weapon Repair Kit", Kind = ItemKind.Gadget, MaxStack = 3, Description = "Use it to patch the weapon in your hand: it regains 45 percent of its condition. Works anywhere." },
        new() { Id = "patchkit", Name = "Armor Patch Kit", Kind = ItemKind.Gadget, MaxStack = 3, Description = "Use it to mend what you wear: each worn piece regains 40 percent of its condition." },
        new() { Id = "binoculars", Name = "Binoculars", Kind = ItemKind.Gadget, MaxStack = 1, Description = "Use them to look along the street. You say what you can make out, and on which side." },
        new() { Id = "compass", Name = "Compass", Kind = ItemKind.Gadget, MaxStack = 1, Description = "Use it to read the needle toward the place you are tracking. The needle only knows the direction." },
        new() { Id = "bedroll", Name = "Bedroll", Kind = ItemKind.Gadget, MaxStack = 2, Description = "Use it to roll it out where no zombie is near. {interact} at it rests (a third of your health and your breath back) and you wake there after dying; {secondary} rolls it up. A zombie that finds it tears it apart." },
        new() { Id = "cookpot", Name = "Cooking Pot", Kind = ItemKind.Gadget, MaxStack = 1, Description = "Carried in the bag, hot food heals a fifth more." },
        new() { Id = "thermos", Name = "Thermos", Kind = ItemKind.Gadget, MaxStack = 1, Description = "Carried in the bag, it takes a quarter of the bite out of a cold snap." },
        new() { Id = "whetstone", Name = "Whetstone", Kind = ItemKind.Gadget, MaxStack = 1, Description = "Carried in the bag, your weapons lose condition 15 percent less often." },

        new() { Id = "tarp", Name = "Oiled Tarp", Kind = ItemKind.Material, MaxStack = 6, Description = "Stiff canvas that sheds rain. Shelter, bedding and rain gear are made of it." },
        new() { Id = "charcoal", Name = "Charcoal", Kind = ItemKind.Material, MaxStack = 10, Description = "Black lumps from a fire that was let burn down. Burns hot and clean." },
        new() { Id = "rubber", Name = "Rubber Strips", Kind = ItemKind.Material, MaxStack = 10, Description = "Cut from old tires. Good for grips, seals and soles." },

        new() { Id = "sickle", Name = "Sickle", Kind = ItemKind.Weapon, Description = "A curved blade that comes around quick.", Style = WeaponStyle.Cleaver, Damage = 19, Reach = 31, Cooldown = 0.4f, Knockback = 35, Durability = 55 },
        new() { Id = "tomahawk", Name = "Tomahawk", Kind = ItemKind.Weapon, Description = "Light, balanced and happy to bite.", Style = WeaponStyle.Cleaver, Damage = 27, Reach = 29, Cooldown = 0.5f, Knockback = 55, Durability = 70 },
        new() { Id = "walkingstick", Name = "Walking Stick", Kind = ItemKind.Weapon, Description = "Long and thin. Keeps them at arm's length, barely hurts them.", Style = WeaponStyle.HockeyStick, Damage = 11, Reach = 46, Cooldown = 0.45f, Knockback = 50, Durability = 80 },

        new() { Id = "peanutbutter", Name = "Peanut Butter", Kind = ItemKind.Food, MaxStack = 4, Description = "A jar nobody could finish. Restores 20 health and some stamina.", Heal = 20, Stamina = 15 },
        new() { Id = "trailmix", Name = "Trail Mix", Kind = ItemKind.Food, MaxStack = 8, Description = "Nuts, raisins and sugar. Restores 7 health and a lot of stamina.", Heal = 7, Stamina = 42 },
        new() { Id = "porridge", Name = "Bread Porridge", Kind = ItemKind.Food, MaxStack = 4, Description = "Stale bread boiled soft. Restores 24 health and some stamina.", Heal = 24, Stamina = 20 },
        new() { Id = "broth", Name = "Herb Broth", Kind = ItemKind.Food, MaxStack = 4, Description = "Thin and hot. Restores 20 health and plenty of stamina.", Heal = 20, Stamina = 35 },
        new() { Id = "honey", Name = "Honey", Kind = ItemKind.Food, MaxStack = 3, Description = "A jar from somebody's hive. Restores 15 health and some stamina.", Heal = 15, Stamina = 20 },

        new() { Id = "poultice", Name = "Herb Poultice", Kind = ItemKind.Medicine, MaxStack = 3, Description = "Crushed leaves bound in cloth. Restores 34 health.", Heal = 34 },
        new() { Id = "tonic", Name = "Bitter Tonic", Kind = ItemKind.Medicine, MaxStack = 3, Description = "Herbs, tea and spirits. Restores 14 health and cures sickness.", Heal = 14 },

        new() { Id = "dogbiscuit", Name = "Dog Biscuit", Kind = ItemKind.Food, MaxStack = 8, Description = "Baked hard and dull. A hungry dog takes it from your hand. Restores 4 health.", Heal = 4 },
    ];

    /// <summary>Returns the recipes of this group.</summary>
    public static IReadOnlyList<Recipe> Made { get; } =
    [
        new() { Output = "repairkit", Station = BaseProjects.Workbench, Inputs = new() { ["scrap"] = 3, ["tape"] = 1, ["glue"] = 1 } },
        new() { Output = "patchkit", Inputs = new() { ["cloth"] = 3, ["leather"] = 1, ["tape"] = 1 } },
        new() { Output = "compass", Station = BaseProjects.Workbench, Inputs = new() { ["glass"] = 1, ["copper"] = 1, ["scrap"] = 1 } },
        new() { Output = "binoculars", Station = BaseProjects.Workbench, Inputs = new() { ["glass"] = 2, ["scrap"] = 2, ["tape"] = 2, ["leather"] = 1 } },
        new() { Output = "bedroll", Inputs = new() { ["tarp"] = 1, ["cloth"] = 4, ["rope"] = 1 } },
        new() { Output = "tarp", Inputs = new() { ["cloth"] = 3, ["tape"] = 1 } },
        new() { Output = "charcoal", Count = 2, Station = BaseProjects.Kitchen, Inputs = new() { ["planks"] = 3 } },
        new() { Output = "cookpot", Station = BaseProjects.Kitchen, Inputs = new() { ["scrap"] = 3, ["fittings"] = 1 } },
        new() { Output = "thermos", Inputs = new() { ["scrap"] = 2, ["glass"] = 1, ["cloth"] = 1 } },
        new() { Output = "whetstone", Inputs = new() { ["bricks"] = 1, ["scrap"] = 1 } },
        new() { Output = "sickle", Station = BaseProjects.Workbench, Inputs = new() { ["scrap"] = 3, ["planks"] = 1, ["tape"] = 1 } },
        new() { Output = "walkingstick", Inputs = new() { ["planks"] = 2, ["rubber"] = 1, ["tape"] = 1 } },
        new() { Output = "trailmix", Count = 2, Station = BaseProjects.Kitchen, Inputs = new() { ["bar"] = 1, ["fruit"] = 1 } },
        new() { Output = "porridge", Count = 2, Station = BaseProjects.Kitchen, Inputs = new() { ["bread"] = 1, ["cleanwater"] = 1 } },
        new() { Output = "broth", Count = 2, Station = BaseProjects.Kitchen, Inputs = new() { ["jerky"] = 1, ["herbs"] = 1, ["water"] = 1 } },
        new() { Output = "poultice", Inputs = new() { ["herbs"] = 2, ["cloth"] = 1, ["charcoal"] = 1 } },
        new() { Output = "tonic", Inputs = new() { ["herbs"] = 1, ["tea"] = 1, ["alcohol"] = 1 } },
        new() { Output = "dogbiscuit", Count = 3, Station = BaseProjects.Kitchen, Inputs = new() { ["jerky"] = 1, ["bread"] = 1 } },
    ];

    /// <summary>Returns the foods that count as hot food for the cooking pot.</summary>
    public static readonly string[] HotFood = ["meal", "soup", "stew", "chili", "smokedfish", "cookedfish", "cookedrabbit", "mushroomstew", "porridge", "broth"];

    /// <summary>Returns the extra loot of a kind of container: each entry takes its weight from an older entry of the same table (the third value), never from the materials the campaign is paid with, so the total weight of a container and the supply of the economy do not change.</summary>
    public static IReadOnlyList<(string Id, float Weight, string Takes)> Swaps(ContainerKind kind)
        => kind switch
        {
            ContainerKind.Fridge => [("peanutbutter", 0.3f, "fruit"), ("honey", 0.12f, "meal")],
            ContainerKind.Cabinet => [("peanutbutter", 0.4f, "soup"), ("poultice", 0.15f, "tea"), ("tonic", 0.1f, "alcohol"), ("thermos", 0.08f, "pan"), ("compass", 0.05f, "whistle")],
            ContainerKind.Drawers => [("compass", 0.1f, "mapfragment"), ("patchkit", 0.12f, "knife")],
            ContainerKind.Shelf => [("peanutbutter", 0.5f, "soup"), ("trailmix", 0.5f, "energydrink"), ("honey", 0.2f, "fruit")],
            ContainerKind.Desk => [("binoculars", 0.05f, "cleaver"), ("compass", 0.1f, "mapfragment")],
            ContainerKind.Medical => [("poultice", 0.3f, "water"), ("tonic", 0.15f, "tape")],
            ContainerKind.Tools => [("repairkit", 0.6f, "hammer"), ("whetstone", 0.3f, "screwdriver"), ("rubber", 0.4f, "tireiron"), ("tomahawk", 0.1f, "hatchet"), ("sickle", 0.15f, "hatchet"), ("walkingstick", 0.1f, "axe")],
            ContainerKind.Crate => [("tarp", 0.4f, "bottle"), ("rubber", 0.3f, "bottle")],
            ContainerKind.Locker => [("binoculars", 0.05f, "whistle"), ("patchkit", 0.12f, "baton"), ("whetstone", 0.1f, "golfclub")],
            ContainerKind.Wardrobe => [("tarp", 0.2f, "bat"), ("patchkit", 0.12f, "golfclub")],
            ContainerKind.Safe => [("binoculars", 0.1f, "radiopart"), ("honey", 0.15f, "purified")],
            ContainerKind.Counter => [("peanutbutter", 0.4f, "pan"), ("trailmix", 0.3f, "knife"), ("cookpot", 0.1f, "pan")],
            ContainerKind.Armory => [("binoculars", 0.15f, "flare"), ("repairkit", 0.3f, "hatchet"), ("patchkit", 0.3f, "rope")],
            ContainerKind.Trunk => [("repairkit", 0.3f, "tireiron"), ("bedroll", 0.2f, "water"), ("tarp", 0.3f, "rope"), ("compass", 0.1f, "flare"), ("binoculars", 0.08f, "flare"), ("thermos", 0.1f, "cleanwater")],
            ContainerKind.Vehicle => [("compass", 0.08f, "mapfragment"), ("repairkit", 0.1f, "wrench"), ("rubber", 0.3f, "bottle")],
            ContainerKind.Dumpster => [("rubber", 0.3f, "bottle"), ("charcoal", 0.2f, "bar")],
            ContainerKind.Vending => [("trailmix", 0.8f, "bar")],
            ContainerKind.Luggage => [("bedroll", 0.15f, "jerky"), ("compass", 0.1f, "mapfragment"), ("binoculars", 0.06f, "flashlight")],
            ContainerKind.Kiosk => [("compass", 0.15f, "mapfragment")],
            ContainerKind.StreetLocker => [("whetstone", 0.05f, "golfclub")],
            ContainerKind.MilitaryCrate => [("binoculars", 0.2f, "flare"), ("compass", 0.2f, "rationpack"), ("repairkit", 0.2f, "tape"), ("patchkit", 0.2f, "rope")],
            ContainerKind.Maintenance => [("repairkit", 0.3f, "hammer"), ("whetstone", 0.2f, "screwdriver"), ("rubber", 0.3f, "flashlight")],
            ContainerKind.Cargo => [("tarp", 0.15f, "crowbar")],
            _ => [],
        };

    /// <summary>Returns the weights a district's own pool trades, like <see cref="Swaps"/>.</summary>
    public static IReadOnlyList<(string Id, float Weight, string Takes)> DistrictSwaps(District district)
        => district switch
        {
            District.Downtown => [("binoculars", 0.08f, "painkillers"), ("compass", 0.1f, "mapfragment")],
            District.Medical => [("poultice", 0.3f, "bandage"), ("tonic", 0.2f, "antiseptic")],
            District.Military => [("binoculars", 0.2f, "flashbang"), ("compass", 0.2f, "tacflashlight"), ("repairkit", 0.25f, "combatknife"), ("patchkit", 0.2f, "sandbags")],
            District.Industrial => [("repairkit", 0.3f, "weldingtorch"), ("rubber", 0.5f, "ballbearings"), ("whetstone", 0.2f, "circuitboard")],
            District.Waterfront => [("tarp", 0.4f, "rope"), ("thermos", 0.1f, "dockrope"), ("binoculars", 0.1f, "flare")],
            District.OldTown => [("compass", 0.1f, "mapfragment"), ("honey", 0.3f, "tea")],
            _ => [],
        };
}
