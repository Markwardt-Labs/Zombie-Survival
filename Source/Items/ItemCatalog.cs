namespace Markwardt.ZombieSurvival;

/// <summary>Every item in the game.</summary>
public static class ItemCatalog
{
    private static readonly Dictionary<string, ItemDef> items = Build();

    /// <summary>Gets all items.</summary>
    public static IReadOnlyCollection<ItemDef> All => items.Values;

    /// <summary>Looks an item up by id; unknown ids throw.</summary>
    public static ItemDef Get(string id)
        => items.TryGetValue(id, out ItemDef? def) ? def : ItemCatalogLegendary.Has(id) ? ItemCatalogLegendary.Get(id) : ItemCatalogNotes.Get(id);

    /// <summary>Returns whether the id is a known item, including the found notes and the keepsake that <see cref="All"/> does not list.</summary>
    public static bool Exists(string id)
        => items.ContainsKey(id) || ItemCatalogNotes.Has(id) || ItemCatalogLegendary.Has(id);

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
            new() { Id = "bandage", Name = "Bandage", Kind = ItemKind.Medicine, MaxStack = 6, Description = "Restores 25 health and stops bleeding.", Heal = 25 },
            new() { Id = "medkit", Name = "Medkit", Kind = ItemKind.Medicine, MaxStack = 3, Description = "Restores 70 health, stops bleeding and cures sickness.", Heal = 70 },
            new() { Id = "painkillers", Name = "Painkillers", Kind = ItemKind.Medicine, MaxStack = 4, Description = "Restores 15 health and stamina.", Heal = 15, Stamina = 60 },
            new() { Id = "beans", Name = "Canned Beans", Kind = ItemKind.Food, MaxStack = 6, Description = "Restores 12 health.", Heal = 12 },
            new() { Id = "water", Name = "Water Bottle", Kind = ItemKind.Food, MaxStack = 6, Description = "Restores stamina.", Stamina = 70 },
            new() { Id = "bar", Name = "Energy Bar", Kind = ItemKind.Food, MaxStack = 6, Description = "Restores 6 health and stamina.", Heal = 6, Stamina = 50 },
            new() { Id = "soda", Name = "Soda", Kind = ItemKind.Food, MaxStack = 6, Description = "Restores stamina.", Stamina = 40 },
            new() { Id = "planks", Name = "Planks", Kind = ItemKind.Material, MaxStack = 20, Description = "Barricades and repairs." },
            new() { Id = "scrap", Name = "Scrap Metal", Kind = ItemKind.Material, MaxStack = 20, Description = "Reinforcement material." },
            new() { Id = "nails", Name = "Nails", Kind = ItemKind.Material, MaxStack = 30, Description = "Holds things together." },
            new() { Id = "battery", Name = "Batteries", Kind = ItemKind.Material, MaxStack = 6, Description = "Charged cells. A flashlight eats one every five minutes." },
            new() { Id = "flashlight", Name = "Flashlight", Kind = ItemKind.Tool, MaxStack = 1, Durability = 300, Description = "Battery powered. {flashlight} switches it on or off. Loads a fresh battery by itself when it runs flat." },
            new() { Id = "cloth", Name = "Cloth", Kind = ItemKind.Material, MaxStack = 20, Description = "Rags and fabric." },
            new() { Id = "baton", Name = "Telescopic Baton", Kind = ItemKind.Weapon, Description = "Snaps out to a short steel club.", Style = WeaponStyle.Pipe, Damage = 13, Reach = 28, Cooldown = 0.35f, Knockback = 55, Durability = 70 },
            new() { Id = "policebaton", Name = "Police Nightstick", Kind = ItemKind.Weapon, Description = "Side handle, hard plastic.", Style = WeaponStyle.Pipe, Damage = 15, Reach = 30, Cooldown = 0.42f, Knockback = 65, Durability = 90 },
            new() { Id = "sledge", Name = "Sledgehammer", Kind = ItemKind.Weapon, Description = "Crushes anything, slowly.", Style = WeaponStyle.FireAxe, Damage = 46, Reach = 34, Cooldown = 1.1f, Knockback = 160, Durability = 90 },
            new() { Id = "spikedbat", Name = "Spiked Bat", Kind = ItemKind.Weapon, Description = "A bat with nails driven through it.", Style = WeaponStyle.Bat, Damage = 26, Reach = 34, Cooldown = 0.6f, Knockback = 80, Durability = 60 },
            new() { Id = "shovel", Name = "Shovel", Kind = ItemKind.Weapon, Description = "Long handle, flat steel edge.", Style = WeaponStyle.HockeyStick, Damage = 21, Reach = 38, Cooldown = 0.75f, Knockback = 85, Durability = 85 },
            new() { Id = "wrench", Name = "Pipe Wrench", Kind = ItemKind.Weapon, Description = "Cast iron jaws. Hard to break.", Style = WeaponStyle.Crowbar, Damage = 19, Reach = 28, Cooldown = 0.55f, Knockback = 65, Durability = 120 },
            new() { Id = "tireiron", Name = "Tire Iron", Kind = ItemKind.Weapon, Description = "Light and quick.", Style = WeaponStyle.Crowbar, Damage = 17, Reach = 30, Cooldown = 0.5f, Knockback = 55, Durability = 100 },
            new() { Id = "katana", Name = "Katana", Kind = ItemKind.Weapon, Description = "Razor sharp and balanced.", Style = WeaponStyle.Machete, Damage = 30, Reach = 40, Cooldown = 0.48f, Knockback = 50, Durability = 75 },
            new() { Id = "riotshield", Name = "Riot Shield", Kind = ItemKind.Weapon, Description = "Shoves the dead back hard.", Style = WeaponStyle.FryingPan, Damage = 9, Reach = 24, Cooldown = 0.5f, Knockback = 170, Durability = 160 },
            new() { Id = "golfclub", Name = "Golf Club", Kind = ItemKind.Weapon, Description = "Light with a decent reach.", Style = WeaponStyle.HockeyStick, Damage = 14, Reach = 40, Cooldown = 0.5f, Knockback = 45, Durability = 45 },
            new() { Id = "hatchet", Name = "Hatchet", Kind = ItemKind.Weapon, Description = "Small, handy and sharp.", Style = WeaponStyle.Cleaver, Damage = 25, Reach = 27, Cooldown = 0.6f, Knockback = 50, Durability = 60 },
            new() { Id = "screwdriver", Name = "Screwdriver", Kind = ItemKind.Weapon, Description = "Poor, but better than fists.", Style = WeaponStyle.Knife, Damage = 9, Reach = 20, Cooldown = 0.28f, Knockback = 15, Durability = 40 },
            new() { Id = "hammer", Name = "Claw Hammer", Kind = ItemKind.Weapon, Description = "Handy for nails and skulls.", Style = WeaponStyle.Crowbar, Damage = 17, Reach = 24, Cooldown = 0.5f, Knockback = 60, Durability = 100 },
            new() { Id = "antiseptic", Name = "Antiseptic", Kind = ItemKind.Medicine, MaxStack = 4, Description = "Restores 20 health and cures sickness.", Heal = 20 },
            new() { Id = "splint", Name = "Splint", Kind = ItemKind.Medicine, MaxStack = 3, Description = "Restores 40 health.", Heal = 40 },
            new() { Id = "adrenaline", Name = "Adrenaline Shot", Kind = ItemKind.Medicine, MaxStack = 3, Description = "Refills stamina at once.", Stamina = 100 },
            new() { Id = "energydrink", Name = "Energy Drink", Kind = ItemKind.Food, MaxStack = 4, Description = "Restores a lot of stamina.", Stamina = 80 },
            new() { Id = "soup", Name = "Canned Soup", Kind = ItemKind.Food, MaxStack = 6, Description = "Restores 18 health and some stamina.", Heal = 18, Stamina = 10 },
            new() { Id = "jerky", Name = "Beef Jerky", Kind = ItemKind.Food, MaxStack = 6, Description = "Restores 10 health and some stamina.", Heal = 10, Stamina = 20 },
            new() { Id = "fruit", Name = "Canned Fruit", Kind = ItemKind.Food, MaxStack = 6, Description = "Restores 14 health.", Heal = 14 },
            new() { Id = "meal", Name = "Cooked Meal", Kind = ItemKind.Food, MaxStack = 3, Description = "Restores 35 health and some stamina.", Heal = 35, Stamina = 30 },
            new() { Id = "cleanwater", Name = "Clean Water", Kind = ItemKind.Food, MaxStack = 6, Description = "Restores stamina.", Stamina = 80 },
            new() { Id = "purified", Name = "Purified Water", Kind = ItemKind.Food, MaxStack = 4, Description = "Restores 10 health and plenty of stamina.", Heal = 10, Stamina = 100 },
            new() { Id = "tea", Name = "Herbal Tea", Kind = ItemKind.Food, MaxStack = 6, Description = "Restores 8 health and some stamina.", Heal = 8, Stamina = 45 },
            new() { Id = "wire", Name = "Wire", Kind = ItemKind.Material, MaxStack = 20, Description = "A coil of copper wire." },
            new() { Id = "tape", Name = "Duct Tape", Kind = ItemKind.Material, MaxStack = 10, Description = "Fixes nearly everything." },
            new() { Id = "rope", Name = "Rope", Kind = ItemKind.Material, MaxStack = 10, Description = "Strong and long." },
            new() { Id = "glue", Name = "Glue", Kind = ItemKind.Material, MaxStack = 8, Description = "Sticks fast." },
            new() { Id = "gears", Name = "Gears", Kind = ItemKind.Material, MaxStack = 15, Description = "Salvaged machine parts." },
            new() { Id = "springs", Name = "Springs", Kind = ItemKind.Material, MaxStack = 15, Description = "Coiled steel." },
            new() { Id = "fittings", Name = "Pipe Fittings", Kind = ItemKind.Material, MaxStack = 15, Description = "Elbows and flanges." },
            new() { Id = "electronics", Name = "Electronics", Kind = ItemKind.Material, MaxStack = 10, Description = "Circuit boards and chips." },
            new() { Id = "fuel", Name = "Fuel Can", Kind = ItemKind.Material, MaxStack = 3, Description = "Petrol. Handle with care." },
            new() { Id = "chemicals", Name = "Chemicals", Kind = ItemKind.Material, MaxStack = 6, Description = "Unlabeled and probably unsafe." },
            new() { Id = "sheet", Name = "Metal Sheet", Kind = ItemKind.Material, MaxStack = 10, Description = "Corrugated and heavy." },
            new() { Id = "bricks", Name = "Bricks", Kind = ItemKind.Material, MaxStack = 20, Description = "Solid building blocks." },
            new() { Id = "sandbags", Name = "Sandbags", Kind = ItemKind.Material, MaxStack = 10, Description = "Heavy and stubborn." },
            new() { Id = "bottle", Name = "Empty Bottle", Kind = ItemKind.Material, MaxStack = 10, Description = "Glass, with a good neck." },
            new() { Id = "alcohol", Name = "Strong Spirits", Kind = ItemKind.Material, MaxStack = 6, Description = "Burns going down and going up." },
            new() { Id = "lockpick", Name = "Lockpick Set", Kind = ItemKind.Gadget, MaxStack = 1, Description = "Thin steel picks for stubborn locks." },
            new() { Id = "mapfragment", Name = "Map Fragment", Kind = ItemKind.Gadget, MaxStack = 5, Description = "Torn scrap of a street map." },
            new() { Id = "radiopart", Name = "Radio Part", Kind = ItemKind.Gadget, MaxStack = 5, Description = "A tuner and speaker from a field radio." },
            new() { Id = "whistle", Name = "Whistle", Kind = ItemKind.Gadget, MaxStack = 1, Description = "Shrill. Draws the dead to the sound." },
            new() { Id = "flare", Name = "Flare", Kind = ItemKind.Gadget, MaxStack = 4, Description = "Burns bright red and draws attention." },
            new() { Id = "firecracker", Name = "Firecrackers", Kind = ItemKind.Gadget, MaxStack = 8, Description = "Loud bangs to lure the dead away." },
        ];
        return list.Concat(ItemCatalogHeavy.All).Concat(ItemCatalogDistricts.All).Concat(ItemCatalogGadgets.All).Concat(ItemCatalogTrade.All).Concat(ItemCatalogCombat.All).Concat(ItemCatalogForage.All).Concat(ItemCatalogHarvest.All).Concat(ItemCatalogExpanded.All).Concat(ItemCatalogField.All).Concat(ItemCatalogFourth.All).Concat(ItemCatalogFifth.All).Concat(ItemCatalogSixth.All).Concat(ItemCatalogSeventh.All).Concat(ItemCatalogNinth.All).Concat(ItemCatalogTenth.All).Concat(ItemCatalogEleventh.All).Concat(ItemCatalogTwelfth.All).Concat(ItemCatalogThirteenth.All).Concat(ItemCatalogGarden.All).Concat(ItemCatalogSignal.All).Concat(ItemCatalogCooking.All).ToDictionary(i => i.Id);
    }
}
