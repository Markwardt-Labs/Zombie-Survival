namespace Markwardt.ZombieSurvival;

/// <summary>The seventh wave of goods: ten melee weapons with a niche each (reach, speed, quiet, weight, a deep cut or a knock), ten clothing and armor pieces that trade protection against warmth, noise and heat, and fifteen foods and remedies whose conditions carry a side effect. Loot takes weight from older minor entries only, so container totals do not change.</summary>
public static class ItemCatalogSeventh
{
    /// <summary>The ids of the weapons of this wave.</summary>
    public static readonly string[] HeldIds = ["pitchfork", "tonfa", "warhammer", "poker", "rollingpin", "trenchknife", "mallet", "pikepole", "cane", "hedgeshears"];

    /// <summary>The ids of the armor and clothing pieces of this wave.</summary>
    public static readonly string[] ArmorIds = ["woolcap", "sunhat", "leatherhood", "sallet", "oilskin", "woolcoat", "huntingcloak", "concealvest", "brigandine", "tireplate"];

    /// <summary>The ids of the foods, drinks and remedies of this wave.</summary>
    public static readonly string[] RemedyIds = ["coughsyrup", "caffeinepills", "ibuprofen", "smellingsalts", "chamomile", "ginsengtea", "valerianroot", "aloegel", "pemmican", "cornbread", "venisonstew", "farmersoup", "mulledcider", "hardcider", "saltpork"];

    /// <summary>The ids of the foods and drinks of this wave that count as hot for the cooking pot.</summary>
    public static readonly string[] HotFood = ["venisonstew", "farmersoup", "mulledcider", "chamomile", "ginsengtea"];

    /// <summary>The ids of the weapons that swing quieter than the usual.</summary>
    public static readonly string[] QuietIds = ["rollingpin", "cane"];

    /// <summary>The noise of a swing of a quiet weapon, against the usual 240.</summary>
    public static readonly float QuietNoise = 150f;

    /// <summary>The seconds a stimulant's crash leaves the player drowsy.</summary>
    public static readonly float CrashSeconds = 45f;

    /// <summary>Gets every item of this group.</summary>
    public static IReadOnlyList<ItemDef> All { get; } =
    [
        new() { Id = "pitchfork", Name = "Pitchfork", Kind = ItemKind.Weapon, Description = "Three tines on a long ash handle. Reaches past a bat and its prongs leave a bleed, but it is slow to bring round.", Style = WeaponStyle.Pipe, Damage = 17, Reach = 42, Cooldown = 0.62f, Knockback = 24, Durability = 65 },
        new() { Id = "tonfa", Name = "Tonfa", Kind = ItemKind.Weapon, Description = "A side handle baton from a riot kit. Short and very quick, it rocks the dead on their heels and lasts a long time.", Style = WeaponStyle.Bat, Damage = 12, Reach = 25, Cooldown = 0.28f, Knockback = 35, Durability = 140 },
        new() { Id = "warhammer", Name = "War Hammer", Kind = ItemKind.Weapon, Description = "A forged head on an iron shaft. A slow, heavy blow that staggers almost anything, and it can be heard a long way off.", Style = WeaponStyle.FireAxe, Damage = 31, Reach = 33, Cooldown = 1.05f, Knockback = 70, Durability = 60, Loudness = 380 },
        new() { Id = "poker", Name = "Fireplace Poker", Kind = ItemKind.Weapon, Description = "A hooked iron rod from a hearth. Quick, with a fair reach and a thin cut, and it bends if you lean on it.", Style = WeaponStyle.Crowbar, Damage = 13, Reach = 34, Cooldown = 0.38f, Knockback = 22, Durability = 55 },
        new() { Id = "rollingpin", Name = "Rolling Pin", Kind = ItemKind.Weapon, Description = "Hardwood, worn smooth. It hits lightly and it hits fast, and it makes less noise than any other swing, so a fight at the door draws fewer of the dead.", Style = WeaponStyle.Bat, Damage = 9, Reach = 26, Cooldown = 0.3f, Knockback = 18, Durability = 160 },
        new() { Id = "trenchknife", Name = "Trench Knife", Kind = ItemKind.Weapon, Description = "A short blade with a knuckle guard. A very short reach and a very quick hand, and about half the hits leave a cut.", Style = WeaponStyle.Knife, Damage = 14, Reach = 18, Cooldown = 0.24f, Knockback = 8, Durability = 80 },
        new() { Id = "mallet", Name = "Wooden Mallet", Kind = ItemKind.Weapon, Description = "A carpenter's maul of beech. Cheap, tough and heavy: it knocks the dead back and often drops them, but every swing booms.", Style = WeaponStyle.Bat, Damage = 20, Reach = 28, Cooldown = 0.8f, Knockback = 60, Durability = 150, Loudness = 300 },
        new() { Id = "pikepole", Name = "Pike Pole", Kind = ItemKind.Weapon, Description = "A firefighter's hook on a long pole, the longest reach of any melee weapon. Slow and light in the blow, but it keeps them at the far end.", Style = WeaponStyle.Pipe, Damage = 14, Reach = 62, Cooldown = 1.1f, Knockback = 45, Durability = 90 },
        new() { Id = "cane", Name = "Weighted Cane", Kind = ItemKind.Weapon, Description = "A walking cane with a lead core. Light, quick and quiet, it keeps its edge for ever and it is no use against a crowd.", Style = WeaponStyle.HockeyStick, Damage = 10, Reach = 30, Cooldown = 0.32f, Knockback = 20, Durability = 110 },
        new() { Id = "hedgeshears", Name = "Hedge Shears", Kind = ItemKind.Weapon, Description = "Long blades on a pair of handles. They cut deep and the cut runs, but the pivot works loose after a few fights.", Style = WeaponStyle.Cleaver, Damage = 24, Reach = 24, Cooldown = 0.85f, Knockback = 12, Durability = 40 },
        new() { Id = "woolcap", Name = "Wool Cap", Kind = ItemKind.Gadget, MaxStack = 1, Durability = 45, Description = "Wear it on the head: stops 4 percent of the damage you take, and gives back a quarter of the stamina a cold snap takes. Quiet, warm and no help against a blow." },
        new() { Id = "sunhat", Name = "Straw Sun Hat", Kind = ItemKind.Gadget, MaxStack = 1, Durability = 35, Description = "Wear it on the head: stops 2 percent of the damage you take, and takes the edge off a heat wave. A wide brim and nothing else." },
        new() { Id = "leatherhood", Name = "Leather Hood", Kind = ItemKind.Gadget, MaxStack = 1, Durability = 70, Description = "Wear it on the head: stops 9 percent of the damage you take. Boiled leather laced under the chin, a little warm and quiet to wear." },
        new() { Id = "sallet", Name = "Steel Sallet", Kind = ItemKind.Gadget, MaxStack = 1, Durability = 100, Description = "Wear it on the head: stops 18 percent of the damage you take. A beaten steel helm: good protection, but it rings on every step and is hot in summer." },
        new() { Id = "oilskin", Name = "Oilskin Coat", Kind = ItemKind.Gadget, MaxStack = 1, Durability = 60, Description = "Wear it on the body: stops 7 percent of the damage you take, and keeps the rain off so a storm no longer slows your breath. A little warm, and it does not tear easily." },
        new() { Id = "woolcoat", Name = "Wool Coat", Kind = ItemKind.Gadget, MaxStack = 1, Durability = 65, Description = "Wear it on the body: stops 9 percent of the damage you take, and gives back half of what a cold snap takes from your breath. Close and hot in a heat wave." },
        new() { Id = "huntingcloak", Name = "Hunting Cloak", Kind = ItemKind.Gadget, MaxStack = 1, Durability = 50, Description = "Wear it on the body: stops 5 percent of the damage you take. Soft and dull in color, it quiets your steps and keeps a little cold off." },
        new() { Id = "concealvest", Name = "Concealed Vest", Kind = ItemKind.Gadget, MaxStack = 1, Durability = 95, Description = "Wear it on the body: stops 17 percent of the damage you take. Woven plates under a plain shirt: no noise, a little heat." },
        new() { Id = "brigandine", Name = "Brigandine", Kind = ItemKind.Gadget, MaxStack = 1, Durability = 140, Description = "Wear it on the body: stops 26 percent of the damage you take. Small plates riveted between layers of leather: the best protection of the lot, and loud and hot." },
        new() { Id = "tireplate", Name = "Tire Plate", Kind = ItemKind.Gadget, MaxStack = 1, Durability = 160, Description = "Wear it on the body: stops 22 percent of the damage you take. Cut tire rubber bound with rope. It takes a great many blows, but it creaks and sweats." },
        new() { Id = "coughsyrup", Name = "Cough Syrup", Kind = ItemKind.Medicine, MaxStack = 4, Description = "Thick, sweet and sticky. Dulls the hits you take for a minute (15 percent less) and leaves you drowsy for a minute and a half, so your breath comes back slower. Restores 4 health.", Heal = 4 },
        new() { Id = "caffeinepills", Name = "Caffeine Pills", Kind = ItemKind.Medicine, MaxStack = 6, Description = "A bottle of small white pills. Restores stamina and your breath comes back faster for two minutes, then comes a crash that leaves you drowsy for 45 seconds.", Stamina = 40 },
        new() { Id = "ibuprofen", Name = "Ibuprofen", Kind = ItemKind.Medicine, MaxStack = 6, Description = "Eases the sting of a wound for 75 seconds, so hits take 15 percent less. Restores 6 health, with no side effects.", Heal = 6 },
        new() { Id = "smellingsalts", Name = "Smelling Salts", Kind = ItemKind.Medicine, MaxStack = 4, Description = "A sharp sniff that clears the head. Restores some stamina, steadies the nerves for half a minute and ends any drowsiness.", Stamina = 25 },
        new() { Id = "chamomile", Name = "Chamomile Tea", Kind = ItemKind.Food, MaxStack = 4, Description = "A hot, pale cup. Steadies the nerves for a minute and makes you a little drowsy for half of one. Restores 5 health.", Heal = 5 },
        new() { Id = "ginsengtea", Name = "Ginseng Tea", Kind = ItemKind.Food, MaxStack = 4, Description = "Bitter and hot. Restores stamina and your breath comes back faster for a hundred seconds, and you feel jittery for forty. The jitters end in a crash.", Stamina = 35 },
        new() { Id = "valerianroot", Name = "Valerian Root", Kind = ItemKind.Medicine, MaxStack = 4, Description = "Chewed or steeped. Mends you for 20 seconds and puts you into a heavy drowsiness for a minute and a half, so use it at the base, not in the street. Restores 8 health.", Heal = 8 },
        new() { Id = "aloegel", Name = "Aloe Gel", Kind = ItemKind.Medicine, MaxStack = 4, Description = "Cool and clear. Closes a bleed, keeps a wound from bleeding again for half a minute and mends you slowly for ten seconds. Restores 10 health.", Heal = 10 },
        new() { Id = "pemmican", Name = "Pemmican", Kind = ItemKind.Food, MaxStack = 6, Description = "Dried meat pounded with fat and berries. Keeps for years. Restores 16 health and some stamina, and your breath comes back faster for a minute.", Heal = 16, Stamina = 25 },
        new() { Id = "cornbread", Name = "Cornbread", Kind = ItemKind.Food, MaxStack = 8, Description = "A yellow loaf, crumbly and warm. Restores 8 health and a good deal of stamina.", Heal = 8, Stamina = 35 },
        new() { Id = "venisonstew", Name = "Game Stew", Kind = ItemKind.Food, MaxStack = 3, Description = "Hot meat and beans in thick gravy. Restores 26 health and some stamina, and mends you slowly for twelve seconds.", Heal = 26, Stamina = 15 },
        new() { Id = "farmersoup", Name = "Farmer's Soup", Kind = ItemKind.Food, MaxStack = 4, Description = "Beans, herbs and a ladle of hot water. Restores 15 health and some stamina, cures sickness and keeps the cold off for two minutes.", Heal = 15, Stamina = 10 },
        new() { Id = "mulledcider", Name = "Mulled Cider", Kind = ItemKind.Food, MaxStack = 3, Description = "Warm, spiced and strong. Keeps the cold off for two and a half minutes and steadies the nerves for 40 seconds, and makes you drowsy for 25. Restores 6 health and some stamina.", Heal = 6, Stamina = 20 },
        new() { Id = "hardcider", Name = "Hard Cider", Kind = ItemKind.Food, MaxStack = 4, Description = "A bottle of dry, sharp cider. Steadies the nerves for a minute and a half, and leaves you drowsy for 50 seconds. Restores 3 health.", Heal = 3, Stamina = 10 },
        new() { Id = "saltpork", Name = "Salt Pork", Kind = ItemKind.Food, MaxStack = 5, Description = "A slab cured in brine, tough and very salty. Restores 14 health and some stamina, and keeps for months.", Heal = 14, Stamina = 20 },
    ];

    /// <summary>Returns the recipes of this group: 25 of the 35 items can be made, and the others are found.</summary>
    public static IReadOnlyList<Recipe> Made { get; } =
    [
        new() { Output = "pitchfork", Station = BaseProjects.Forge, Inputs = new() { ["scrap"] = 3, ["planks"] = 2, ["tape"] = 1 } },
        new() { Output = "tonfa", Station = BaseProjects.Workbench, Inputs = new() { ["planks"] = 2, ["scrap"] = 2, ["rubber"] = 1 } },
        new() { Output = "warhammer", Station = BaseProjects.Forge, Inputs = new() { ["scrap"] = 6, ["planks"] = 2, ["springs"] = 1 } },
        new() { Output = "poker", Station = BaseProjects.Forge, Inputs = new() { ["scrap"] = 2, ["tape"] = 1 } },
        new() { Output = "trenchknife", Station = BaseProjects.Forge, Inputs = new() { ["scrap"] = 3, ["leather"] = 1, ["tape"] = 1 } },
        new() { Output = "mallet", Inputs = new() { ["planks"] = 3, ["nails"] = 2, ["rope"] = 1 } },
        new() { Output = "pikepole", Station = BaseProjects.Workbench, Inputs = new() { ["planks"] = 3, ["scrap"] = 2, ["nails"] = 2, ["rope"] = 1 } },
        new() { Output = "woolcap", Station = BaseProjects.Loom, Inputs = new() { ["cloth"] = 3 } },
        new() { Output = "sunhat", Station = BaseProjects.Loom, Inputs = new() { ["cloth"] = 2, ["rope"] = 1 } },
        new() { Output = "leatherhood", Station = BaseProjects.Loom, Inputs = new() { ["leather"] = 2, ["cloth"] = 1 } },
        new() { Output = "sallet", Station = BaseProjects.Forge, Inputs = new() { ["scrap"] = 5, ["leather"] = 1, ["tape"] = 1 } },
        new() { Output = "oilskin", Station = BaseProjects.Loom, Inputs = new() { ["cloth"] = 3, ["tarp"] = 1, ["glue"] = 1 } },
        new() { Output = "woolcoat", Station = BaseProjects.Loom, Inputs = new() { ["cloth"] = 5, ["leather"] = 1 } },
        new() { Output = "brigandine", Station = BaseProjects.Forge, Inputs = new() { ["scrap"] = 6, ["leather"] = 3, ["cloth"] = 2, ["nails"] = 2 } },
        new() { Output = "tireplate", Station = BaseProjects.Workbench, Inputs = new() { ["rubber"] = 4, ["scrap"] = 2, ["rope"] = 2 } },
        new() { Output = "pemmican", Count = 2, Station = BaseProjects.Smokehouse, Inputs = new() { ["jerky"] = 2, ["honey"] = 1, ["berries"] = 1 } },
        new() { Output = "venisonstew", Station = BaseProjects.Kitchen, Inputs = new() { ["rabbit"] = 1, ["cleanwater"] = 1, ["herbs"] = 1, ["beans"] = 1 } },
        new() { Output = "farmersoup", Count = 2, Station = BaseProjects.Kitchen, Inputs = new() { ["beans"] = 2, ["cleanwater"] = 1, ["herbs"] = 1 } },
        new() { Output = "mulledcider", Station = BaseProjects.Kitchen, Inputs = new() { ["fruit"] = 2, ["honey"] = 1, ["cleanwater"] = 1 } },
        new() { Output = "cornbread", Count = 2, Station = BaseProjects.Kitchen, Inputs = new() { ["porridge"] = 2, ["honey"] = 1 } },
        new() { Output = "saltpork", Count = 2, Station = BaseProjects.Smokehouse, Inputs = new() { ["rabbit"] = 1, ["salttabs"] = 1 } },
        new() { Output = "chamomile", Count = 2, Inputs = new() { ["herbs"] = 2, ["cleanwater"] = 1 } },
        new() { Output = "ginsengtea", Station = BaseProjects.Kitchen, Inputs = new() { ["herbs"] = 1, ["tea"] = 1, ["honey"] = 1 } },
        new() { Output = "valerianroot", Station = BaseProjects.Infirmary, Inputs = new() { ["herbs"] = 3, ["cleanwater"] = 1, ["honey"] = 1 } },
        new() { Output = "aloegel", Station = BaseProjects.Infirmary, Inputs = new() { ["herbs"] = 2, ["cleanwater"] = 1, ["cloth"] = 1 } },
    ];

    /// <summary>Returns the ids that only a recipe makes, with no loot table listing them.</summary>
    public static readonly string[] CraftOnly = [.. Made.Select(r => r.Output)];

    /// <summary>Returns the ordinary item an item of this wave is modeled on, or null when it has none; every item has its own drawn icon in <see cref="ItemIcons"/>.</summary>
    public static string? IconOf(string id)
        => id switch
        {
            "pitchfork" => "spear",
            "tonfa" => "baton",
            "warhammer" => "sledge",
            "poker" => "crowbar",
            "rollingpin" => "cricketbat",
            "trenchknife" => "combatknife",
            "mallet" => "hammer",
            "pikepole" => "boathook",
            "cane" => "walkingstick",
            "hedgeshears" => "cleaver",
            "woolcap" => "hardhat",
            "sunhat" => "bikehelmet",
            "leatherhood" => "hockeymask",
            "sallet" => "armyhelmet",
            "oilskin" => "poncho",
            "woolcoat" => "wintercoat",
            "huntingcloak" => "quiltedcoat",
            "concealvest" => "bodyarmor",
            "brigandine" => "scrapcuirass",
            "tireplate" => "steelplate",
            "coughsyrup" => "tonic",
            "caffeinepills" => "vitamins",
            "ibuprofen" => "painkillers",
            "smellingsalts" => "iodine",
            "chamomile" => "tea",
            "ginsengtea" => "gingertea",
            "valerianroot" => "herbalsalve",
            "aloegel" => "poultice",
            "pemmican" => "jerky",
            "cornbread" => "bread",
            "venisonstew" => "stew",
            "farmersoup" => "soup",
            "mulledcider" => "hotcocoa",
            "hardcider" => "moonshine",
            "saltpork" => "tuna",
            _ => null,
        };

    /// <summary>Returns the conditions an item of this wave starts when it is eaten or used. Stimulants end in a crash (see <see cref="VitalState"/>), the others state their own side effect.</summary>
    public static IReadOnlyList<VitalEffect> Vitals(string item)
        => item switch
        {
            "coughsyrup" => [new(VitalKind.Numb, 60f), new(VitalKind.Drowsy, 90f)],
            "caffeinepills" => [new(VitalKind.Jittery, 120f)],
            "ibuprofen" => [new(VitalKind.Numb, 75f)],
            "smellingsalts" => [new(VitalKind.Steady, 30f)],
            "chamomile" => [new(VitalKind.Steady, 60f), new(VitalKind.Drowsy, 30f)],
            "ginsengtea" => [new(VitalKind.Rested, 100f), new(VitalKind.Jittery, 40f)],
            "valerianroot" => [new(VitalKind.Mending, 20f, 0.8f), new(VitalKind.Drowsy, 90f)],
            "aloegel" => [new(VitalKind.Clotted, 30f), new(VitalKind.Mending, 10f, 0.5f)],
            "pemmican" => [new(VitalKind.Rested, 60f)],
            "venisonstew" => [new(VitalKind.Mending, 12f, 0.7f)],
            "farmersoup" => [new(VitalKind.Warm, 120f)],
            "mulledcider" => [new(VitalKind.Warm, 150f), new(VitalKind.Steady, 40f), new(VitalKind.Drowsy, 25f)],
            "hardcider" => [new(VitalKind.Steady, 90f), new(VitalKind.Drowsy, 50f)],
            _ => [],
        };

    /// <summary>Returns the extra loot of a kind of container: each entry takes its weight from an older minor entry of the same table, never from a material the campaign is paid with, so a container's total weight and the economy stay as they were. Only the ten items that are found, not made, appear here.</summary>
    public static IReadOnlyList<(string Id, float Weight, string Takes)> Swaps(ContainerKind kind)
        => kind switch
        {
            ContainerKind.Counter => [("rollingpin", 0.12f, "pan"), ("hardcider", 0.1f, "soda")],
            ContainerKind.Cabinet => [("rollingpin", 0.1f, "knife"), ("coughsyrup", 0.1f, "tea"), ("chemicals", 0.3f, "knife")],
            ContainerKind.Wardrobe => [("cane", 0.1f, "golfclub"), ("huntingcloak", 0.08f, "bat")],
            ContainerKind.Bookcase => [("cane", 0.1f, "scrap")],
            ContainerKind.Tools => [("hedgeshears", 0.06f, "hatchet")],
            ContainerKind.Trunk => [("hedgeshears", 0.05f, "shovel"), ("huntingcloak", 0.05f, "water")],
            ContainerKind.Armory => [("concealvest", 0.08f, "whistle")],
            ContainerKind.Locker => [("concealvest", 0.08f, "golfclub")],
            ContainerKind.Safe => [("concealvest", 0.12f, "purified")],
            ContainerKind.Medical => [("coughsyrup", 0.1f, "tape"), ("ibuprofen", 0.2f, "painkillers"), ("smellingsalts", 0.1f, "adrenaline")],
            ContainerKind.Lab => [("smellingsalts", 0.08f, "adrenaline")],
            ContainerKind.Desk => [("caffeinepills", 0.15f, "energydrink"), ("ibuprofen", 0.12f, "painkillers")],
            ContainerKind.Drawers => [("caffeinepills", 0.1f, "bar"), ("ibuprofen", 0.15f, "painkillers")],
            ContainerKind.Register => [("caffeinepills", 0.1f, "energydrink")],
            ContainerKind.Fridge => [("hardcider", 0.15f, "soda")],
            ContainerKind.Shelf => [("hardcider", 0.15f, "soda")],
            _ => [],
        };

    /// <summary>Returns the weights a district's own pool trades, like <see cref="Swaps"/>.</summary>
    public static IReadOnlyList<(string Id, float Weight, string Takes)> DistrictSwaps(District district)
        => district switch
        {
            District.OldTown => [("hardcider", 0.1f, "alcohol"), ("cane", 0.1f, "cloth")],
            District.Medical => [("ibuprofen", 0.2f, "painkillers"), ("coughsyrup", 0.1f, "bandage")],
            District.Military => [("concealvest", 0.05f, "sandbags")],
            _ => [],
        };

    /// <summary>Returns the shifts of weight inside a table that restore the pacing of the campaign: each moves weight from a minor entry to an entry that already exists in the table, so a container's total weight does not change.</summary>
    public static IReadOnlyList<(string Id, float Weight, string Takes)> Shifts(ContainerKind kind)
        => kind switch
        {
            ContainerKind.Tools => [("chemicals", 0.8f, "bricks")],
            _ => [],
        };
}
