namespace Markwardt.ZombieSurvival;

/// <summary>The ninth wave of goods: eight melee weapons, six pieces of armor and clothing and six pieces of bag gear, then four raw ingredients, eleven cooked dishes and five remedies. Cooking turns a raw ingredient into a safer and stronger dish (<see cref="FoodRules"/>). Loot takes weight from older minor entries only, so container totals do not change.</summary>
public static class ItemCatalogNinth
{
    /// <summary>The ids of the weapons of this wave.</summary>
    public static readonly string[] HeldIds = ["bayonet", "cudgel", "meathook", "skillet", "tentpole", "gaffhook", "bushknife", "lugwrench"];

    /// <summary>The ids of the armor and clothing pieces of this wave.</summary>
    public static readonly string[] ArmorIds = ["motohelmet", "bandana", "balaclava", "bomberjacket", "lifevest", "paddedvest"];

    /// <summary>The ids of the bag gear of this wave.</summary>
    public static readonly string[] GearIds = ["feltsocks", "gripwrap", "recipecards", "handwarmers", "umbrella", "campstove"];

    /// <summary>The ids of the raw ingredients of this wave.</summary>
    public static readonly string[] RawIds = ["eggs", "potatoes", "flour", "rawbacon"];

    /// <summary>The ids of the cooked dishes of this wave.</summary>
    public static readonly string[] DishIds = ["friedeggs", "bakedpotato", "pancakes", "friedbacon", "friedmushrooms", "berrycompote", "fishcakes", "rabbitpie", "bakedbeans", "potatosoup", "hashbrowns"];

    /// <summary>The ids of the remedies of this wave.</summary>
    public static readonly string[] RemedyIds = ["ointment", "feverbrew", "poppytea", "honeylozenge", "nettletea"];

    /// <summary>The ids of the foods and drinks of this wave that count as hot for the cooking pot.</summary>
    public static readonly string[] HotFood = ["friedeggs", "bakedpotato", "pancakes", "friedbacon", "friedmushrooms", "fishcakes", "rabbitpie", "bakedbeans", "potatosoup", "hashbrowns", "feverbrew", "poppytea", "nettletea"];

    /// <summary>The share of footstep noise the felt socks take away, on top of the boots.</summary>
    public static readonly float SocksNoise = 0.06f;

    /// <summary>The share of weapon wear the grip wrap saves, on top of the whetstone.</summary>
    public static readonly float WrapWear = 0.1f;

    /// <summary>The extra chance that crafting keeps its materials with the recipe cards carried.</summary>
    public static readonly float CardsSave = 0.04f;

    /// <summary>The factor on breath recovery that the hand warmers give back of a cold snap.</summary>
    public static readonly float WarmersCold = 1.15f;

    /// <summary>The extra share of health hot food gives with a camp stove in the bag.</summary>
    public static readonly float StoveHeal = 0.1f;

    /// <summary>Gets every item of this group.</summary>
    public static IReadOnlyList<ItemDef> All { get; } =
    [
        new() { Id = "bayonet", Name = "Bayonet", Kind = ItemKind.Weapon, Description = "A long knife with a ring for a rifle barrel. Quick, and it reaches a little past a kitchen blade.", Style = WeaponStyle.Knife, Damage = 15, Reach = 30, Cooldown = 0.32f, Knockback = 14, Durability = 90 },
        new() { Id = "cudgel", Name = "Cudgel", Kind = ItemKind.Weapon, Description = "A knotted length of oak. It hits no harder than a bat, shoves hard and takes as much abuse as anything.", Style = WeaponStyle.Bat, Damage = 16, Reach = 30, Cooldown = 0.5f, Knockback = 75, Durability = 170 },
        new() { Id = "meathook", Name = "Meat Hook", Kind = ItemKind.Weapon, Description = "A butcher's hook on a short handle. It tears, so the wound keeps bleeding, but the point bends if you lean on it.", Style = WeaponStyle.Cleaver, Damage = 22, Reach = 28, Cooldown = 0.62f, Knockback = 20, Durability = 55 },
        new() { Id = "skillet", Name = "Cast Iron Skillet", Kind = ItemKind.Weapon, Description = "Seasoned black iron. Slow to bring round, it rocks the dead on their heels and is very hard to break.", Style = WeaponStyle.FryingPan, Damage = 20, Reach = 27, Cooldown = 0.7f, Knockback = 110, Durability = 120 },
        new() { Id = "tentpole", Name = "Tent Pole", Kind = ItemKind.Weapon, Description = "Three jointed aluminium sections. Light, long and brittle: it keeps them at arm's length and little more.", Style = WeaponStyle.HockeyStick, Damage = 12, Reach = 52, Cooldown = 0.7f, Knockback = 30, Durability = 50 },
        new() { Id = "gaffhook", Name = "Gaff Hook", Kind = ItemKind.Weapon, Description = "A fisherman's hook on a long handle. It reaches a long way, and the barb leaves a cut that bleeds.", Style = WeaponStyle.Pipe, Damage = 19, Reach = 46, Cooldown = 0.85f, Knockback = 40, Durability = 75 },
        new() { Id = "bushknife", Name = "Bush Knife", Kind = ItemKind.Weapon, Description = "A wide, heavy blade for cutting trail. A solid chop that sometimes leaves a cut.", Style = WeaponStyle.Machete, Damage = 26, Reach = 34, Cooldown = 0.58f, Knockback = 40, Durability = 70 },
        new() { Id = "lugwrench", Name = "Lug Wrench", Kind = ItemKind.Weapon, Description = "A cross of steel from a trunk. Quick and cheap, with a short reach and nothing special about it.", Style = WeaponStyle.Crowbar, Damage = 14, Reach = 27, Cooldown = 0.36f, Knockback = 30, Durability = 110 },
        new() { Id = "motohelmet", Name = "Motorcycle Helmet", Kind = ItemKind.Gadget, MaxStack = 1, Durability = 85, Description = "Wear it on the head: stops 14 percent of the damage you take. A full shell with a visor, and a little warm and loud." },
        new() { Id = "bandana", Name = "Bandana", Kind = ItemKind.Gadget, MaxStack = 1, Durability = 32, Description = "Wear it on the head: stops 2 percent of the damage you take. A knotted square of cotton that keeps the sun and the sweat out of your eyes, takes the edge off gas, and makes no sound." },
        new() { Id = "balaclava", Name = "Balaclava", Kind = ItemKind.Gadget, MaxStack = 1, Durability = 35, Description = "Wear it on the head: stops 3 percent of the damage you take, and gives back a fifth of the stamina a cold snap takes. Takes the edge off gas. Knitted and quiet." },
        new() { Id = "bomberjacket", Name = "Bomber Jacket", Kind = ItemKind.Gadget, MaxStack = 1, Durability = 75, Description = "Wear it on the body: stops 12 percent of the damage you take, and keeps a good part of a cold snap off. A little warm in the heat." },
        new() { Id = "lifevest", Name = "Life Vest", Kind = ItemKind.Gadget, MaxStack = 1, Durability = 55, Description = "Wear it on the body: stops 8 percent of the damage you take, and its plastic skin keeps the rain off. Buoyant and bright, and no use against anything sharp." },
        new() { Id = "paddedvest", Name = "Padded Vest", Kind = ItemKind.Gadget, MaxStack = 1, Durability = 120, Description = "Wear it on the body: stops 19 percent of the damage you take. Layers of quilted canvas and cut plastic: strong, hot and stiff, and it rustles with every step." },
        new() { Id = "feltsocks", Name = "Felt Socks", Kind = ItemKind.Gadget, MaxStack = 1, Description = "Carry them in the bag: your steps make 6 percent less noise, on top of boots. Thick wool felt that deadens a heel." },
        new() { Id = "gripwrap", Name = "Grip Wrap", Kind = ItemKind.Gadget, MaxStack = 1, Description = "Carry it in the bag: your weapons wear 10 percent more slowly, on top of a whetstone. Tape and leather round every handle." },
        new() { Id = "recipecards", Name = "Recipe Cards", Kind = ItemKind.Gadget, MaxStack = 1, Description = "Carry them in the bag: crafting keeps the materials 4 percent more often. Stiff cards with every step written out and every quantity underlined." },
        new() { Id = "handwarmers", Name = "Hand Warmers", Kind = ItemKind.Gadget, MaxStack = 1, Description = "Carry them in the bag: a cold snap takes 15 percent less of your breath. Little bags of glowing charcoal for the pockets." },
        new() { Id = "umbrella", Name = "Umbrella", Kind = ItemKind.Gadget, MaxStack = 1, Description = "Carry it in the bag: rain no longer slows your breath, just as a poncho does. Black, bent, and it works." },
        new() { Id = "campstove", Name = "Camp Stove", Kind = ItemKind.Gadget, MaxStack = 1, Description = "Carry it in the bag: hot food heals a tenth more, and a few simple dishes can be cooked on it without a kitchen. A folding burner and a tin of fuel tablets." },
        new() { Id = "eggs", Name = "Eggs", Kind = ItemKind.Food, MaxStack = 6, Description = "A paper tray of eggs. Eaten raw they are mostly slime and a risk of sickness. Fry or bake them. Restores 3 health.", Heal = 3 },
        new() { Id = "potatoes", Name = "Potatoes", Kind = ItemKind.Food, MaxStack = 8, Description = "Hard, dirty and sprouting. Raw they are poor eating. Baked they are a meal. Restores 4 health.", Heal = 4 },
        new() { Id = "flour", Name = "Flour", Kind = ItemKind.Material, MaxStack = 10, Description = "A paper sack of white flour, dry enough to keep. It is only worth something once it is cooked." },
        new() { Id = "rawbacon", Name = "Raw Bacon", Kind = ItemKind.Food, MaxStack = 4, Description = "Pale streaks of pink. Eaten raw it makes people sick. Fry it. Restores 5 health.", Heal = 5 },
        new() { Id = "friedeggs", Name = "Fried Eggs", Kind = ItemKind.Food, MaxStack = 4, Description = "Crisp edges, soft yolks. Restores 12 health and a good deal of stamina.", Heal = 12, Stamina = 20 },
        new() { Id = "bakedpotato", Name = "Baked Potato", Kind = ItemKind.Food, MaxStack = 4, Description = "Split open and steaming. Restores 14 health and plenty of stamina.", Heal = 14, Stamina = 25 },
        new() { Id = "pancakes", Name = "Pancakes", Kind = ItemKind.Food, MaxStack = 6, Description = "A stack of thin cakes, still hot. Restores 18 health and a lot of stamina.", Heal = 18, Stamina = 30 },
        new() { Id = "friedbacon", Name = "Fried Bacon", Kind = ItemKind.Food, MaxStack = 4, Description = "Crackling and salty. Restores 14 health and some stamina.", Heal = 14, Stamina = 18 },
        new() { Id = "friedmushrooms", Name = "Fried Mushrooms", Kind = ItemKind.Food, MaxStack = 4, Description = "Browned in their own water. Cooked through, they cannot make you sick. Restores 16 health and a little stamina.", Heal = 16, Stamina = 10 },
        new() { Id = "berrycompote", Name = "Berry Compote", Kind = ItemKind.Food, MaxStack = 4, Description = "Berries stewed down with honey in a jar. Restores 12 health and a lot of stamina.", Heal = 12, Stamina = 30 },
        new() { Id = "fishcakes", Name = "Fish Cakes", Kind = ItemKind.Food, MaxStack = 4, Description = "Flaked fish and mashed potato, fried gold. Restores 34 health and some stamina.", Heal = 34, Stamina = 20 },
        new() { Id = "rabbitpie", Name = "Rabbit Pie", Kind = ItemKind.Food, MaxStack = 3, Description = "A flour crust over rabbit and herbs. Restores 38 health and some stamina, and mends you slowly for ten seconds.", Heal = 38, Stamina = 15 },
        new() { Id = "bakedbeans", Name = "Baked Beans", Kind = ItemKind.Food, MaxStack = 6, Description = "Beans slow cooked with herbs until they fall apart. Restores 18 health and some stamina.", Heal = 18, Stamina = 10 },
        new() { Id = "potatosoup", Name = "Potato Soup", Kind = ItemKind.Food, MaxStack = 4, Description = "Thick, hot and plain. Restores 22 health and some stamina, and keeps the cold off for a minute and a half.", Heal = 22, Stamina = 12 },
        new() { Id = "hashbrowns", Name = "Hash Browns", Kind = ItemKind.Food, MaxStack = 4, Description = "Shredded potato and bacon fried flat. Restores 20 health and stamina, and your breath comes back faster for 45 seconds.", Heal = 20, Stamina = 25 },
        new() { Id = "ointment", Name = "Healing Ointment", Kind = ItemKind.Medicine, MaxStack = 4, Description = "Herbs and honey in a pot of wax. Restores 14 health, and a wound dressed with it does not start bleeding again for forty seconds.", Heal = 14 },
        new() { Id = "feverbrew", Name = "Fever Brew", Kind = ItemKind.Food, MaxStack = 4, Description = "A bitter, steaming cup of herbs. Cures sickness and keeps the cold off for a minute. Restores 6 health.", Heal = 6 },
        new() { Id = "poppytea", Name = "Poppy Tea", Kind = ItemKind.Food, MaxStack = 3, Description = "Hot, bitter and strong. Dulls the hits you take for two minutes (15 percent less) and leaves you drowsy for one. Restores 5 health.", Heal = 5 },
        new() { Id = "honeylozenge", Name = "Honey Lozenge", Kind = ItemKind.Medicine, MaxStack = 8, Description = "A hard drop of honey and herbs. Restores a little stamina and steadies the nerves for 45 seconds. Restores 2 health.", Heal = 2, Stamina = 20 },
        new() { Id = "nettletea", Name = "Nettle Tea", Kind = ItemKind.Food, MaxStack = 4, Description = "Green and gentle. Keeps the cold off for a minute and a half and brings your breath back faster for half a minute. Cures sickness. Restores 4 health.", Heal = 4 },
    ];

    /// <summary>Returns the recipes of this group: 33 of the 40 items can be made, and the others are found.</summary>
    public static IReadOnlyList<Recipe> Made { get; } =
    [
        new() { Output = "bayonet", Station = BaseProjects.Forge, Inputs = new() { ["scrap"] = 3, ["tape"] = 1 } },
        new() { Output = "meathook", Station = BaseProjects.Forge, Inputs = new() { ["scrap"] = 4, ["rope"] = 1 } },
        new() { Output = "tentpole", Station = BaseProjects.Workbench, Inputs = new() { ["planks"] = 2, ["tape"] = 1, ["rope"] = 1 } },
        new() { Output = "gaffhook", Station = BaseProjects.Workbench, Inputs = new() { ["pipe"] = 1, ["scrap"] = 2, ["nails"] = 1 } },
        new() { Output = "bushknife", Station = BaseProjects.Forge, Inputs = new() { ["scrap"] = 4, ["leather"] = 1, ["tape"] = 1 } },
        new() { Output = "lugwrench", Station = BaseProjects.Workbench, Inputs = new() { ["scrap"] = 3, ["tape"] = 1 } },
        new() { Output = "bandana", Station = BaseProjects.Loom, Inputs = new() { ["cloth"] = 1 } },
        new() { Output = "balaclava", Station = BaseProjects.Loom, Inputs = new() { ["cloth"] = 2 } },
        new() { Output = "bomberjacket", Station = BaseProjects.Loom, Inputs = new() { ["cloth"] = 4, ["leather"] = 2 } },
        new() { Output = "lifevest", Station = BaseProjects.Loom, Inputs = new() { ["cloth"] = 2, ["tarp"] = 1, ["rope"] = 1 } },
        new() { Output = "paddedvest", Station = BaseProjects.Loom, Inputs = new() { ["cloth"] = 5, ["leather"] = 1, ["tape"] = 1 } },
        new() { Output = "feltsocks", Station = BaseProjects.Loom, Inputs = new() { ["cloth"] = 2 } },
        new() { Output = "gripwrap", Station = BaseProjects.Workbench, Inputs = new() { ["tape"] = 2, ["leather"] = 1 } },
        new() { Output = "recipecards", Inputs = new() { ["leather"] = 1, ["glue"] = 1 } },
        new() { Output = "handwarmers", Count = 2, Inputs = new() { ["charcoal"] = 2, ["cloth"] = 1 } },
        new() { Output = "umbrella", Station = BaseProjects.Workbench, Inputs = new() { ["tarp"] = 1, ["pipe"] = 1, ["wire"] = 1 } },
        new() { Output = "campstove", Station = BaseProjects.Workbench, Inputs = new() { ["scrap"] = 4, ["fuel"] = 1 } },
        new() { Output = "friedeggs", Station = BaseProjects.Kitchen, Inputs = new() { ["eggs"] = 1 } },
        new() { Output = "bakedpotato", Station = BaseProjects.Kitchen, Inputs = new() { ["potatoes"] = 1 } },
        new() { Output = "friedbacon", Station = BaseProjects.Kitchen, Inputs = new() { ["rawbacon"] = 1 } },
        new() { Output = "friedmushrooms", Station = BaseProjects.Kitchen, Inputs = new() { ["mushroom"] = 1 } },
        new() { Output = "berrycompote", Count = 2, Station = BaseProjects.Kitchen, Inputs = new() { ["berries"] = 2, ["honey"] = 1 } },
        new() { Output = "pancakes", Count = 2, Station = BaseProjects.Kitchen, Inputs = new() { ["flour"] = 1, ["eggs"] = 1 } },
        new() { Output = "fishcakes", Count = 2, Station = BaseProjects.Kitchen, Inputs = new() { ["fish"] = 1, ["potatoes"] = 1 } },
        new() { Output = "rabbitpie", Station = BaseProjects.Kitchen, Inputs = new() { ["rabbit"] = 1, ["flour"] = 1, ["herbs"] = 1 } },
        new() { Output = "bakedbeans", Count = 2, Station = BaseProjects.Kitchen, Inputs = new() { ["beans"] = 2, ["herbs"] = 1 } },
        new() { Output = "potatosoup", Count = 2, Station = BaseProjects.Kitchen, Inputs = new() { ["potatoes"] = 2, ["cleanwater"] = 1, ["herbs"] = 1 } },
        new() { Output = "hashbrowns", Count = 2, Station = BaseProjects.Kitchen, Inputs = new() { ["potatoes"] = 2, ["rawbacon"] = 1 } },
        new() { Output = "ointment", Count = 2, Station = BaseProjects.Infirmary, Inputs = new() { ["herbs"] = 2, ["honey"] = 1 } },
        new() { Output = "feverbrew", Count = 2, Station = BaseProjects.Kitchen, Inputs = new() { ["herbs"] = 2, ["cleanwater"] = 1 } },
        new() { Output = "poppytea", Station = BaseProjects.Kitchen, Inputs = new() { ["herbs"] = 3, ["cleanwater"] = 1 } },
        new() { Output = "honeylozenge", Count = 3, Inputs = new() { ["honey"] = 1, ["herbs"] = 1 } },
        new() { Output = "nettletea", Count = 2, Station = BaseProjects.Kitchen, Inputs = new() { ["herbs"] = 1, ["cleanwater"] = 1 } },
    ];

    /// <summary>Returns the ids that only a recipe makes, with no loot table listing them.</summary>
    public static readonly string[] CraftOnly = [.. Made.Select(r => r.Output)];

    /// <summary>Returns the conditions an item of this wave starts when it is eaten or used.</summary>
    public static IReadOnlyList<VitalEffect> Vitals(string item)
        => item switch
        {
            "rabbitpie" => [new(VitalKind.Mending, 10f, 0.7f)],
            "potatosoup" => [new(VitalKind.Warm, 90f)],
            "hashbrowns" => [new(VitalKind.Rested, 45f)],
            "ointment" => [new(VitalKind.Clotted, 40f)],
            "feverbrew" => [new(VitalKind.Warm, 60f)],
            "poppytea" => [new(VitalKind.Numb, 120f), new(VitalKind.Drowsy, 60f)],
            "honeylozenge" => [new(VitalKind.Steady, 45f)],
            "nettletea" => [new(VitalKind.Warm, 90f), new(VitalKind.Rested, 30f)],
            _ => [],
        };

    /// <summary>Returns the extra loot of a kind of container: each entry takes its weight from an older minor entry of the same table, never from a material the campaign is paid with, so a container's total weight and the economy stay as they were. Only the seven items that are found, not made, appear here.</summary>
    public static IReadOnlyList<(string Id, float Weight, string Takes)> Swaps(ContainerKind kind)
        => kind switch
        {
            ContainerKind.Fridge => [("eggs", 0.3f, "soda"), ("potatoes", 0.15f, "soda"), ("rawbacon", 0.2f, "jerky")],
            ContainerKind.Counter => [("skillet", 0.1f, "pan"), ("eggs", 0.2f, "soda"), ("flour", 0.15f, "hardtack"), ("rawbacon", 0.15f, "smokedsausage")],
            ContainerKind.Cabinet => [("skillet", 0.08f, "pan"), ("flour", 0.2f, "peanutbutter")],
            ContainerKind.Shelf => [("potatoes", 0.2f, "soda"), ("flour", 0.15f, "oatcake")],
            ContainerKind.Locker => [("cudgel", 0.06f, "pickhandle"), ("motohelmet", 0.08f, "bikehelmet")],
            ContainerKind.Trunk => [("cudgel", 0.05f, "hammer"), ("motohelmet", 0.06f, "bikehelmet")],
            ContainerKind.Wardrobe => [("motohelmet", 0.03f, "bikehelmet")],
            _ => [],
        };

    /// <summary>Returns the weights a district's own pool trades, like <see cref="Swaps"/>.</summary>
    public static IReadOnlyList<(string Id, float Weight, string Takes)> DistrictSwaps(District district)
        => district switch
        {
            District.Military => [("motohelmet", 0.05f, "riothelmet")],
            _ => [],
        };
}
