namespace Markwardt.ZombieSurvival;

/// <summary>The items that only the planned districts hold: hospital supplies, army gear, factory parts, dock gear and Old Town relics, with a few weapons of rising power in each.</summary>
public static class ItemCatalogDistricts
{
    /// <summary>Gets every district item.</summary>
    public static IReadOnlyList<ItemDef> All { get; } =
    [
        new() { Id = "ivbag", Name = "IV Bag", Kind = ItemKind.Medicine, MaxStack = 3, Description = "Restores 50 health.", Heal = 50 },
        new() { Id = "antibiotics", Name = "Antibiotics", Kind = ItemKind.Medicine, MaxStack = 3, Description = "Restores 35 health and some stamina and cures sickness.", Heal = 35, Stamina = 40 },
        new() { Id = "syringekit", Name = "Syringe Kit", Kind = ItemKind.Material, MaxStack = 4, Description = "Sterile needles and vials." },
        new() { Id = "labsample", Name = "Lab Sample", Kind = ItemKind.Material, MaxStack = 4, Description = "A sealed tube from a research freezer." },
        new() { Id = "scalpel", Name = "Scalpel", Kind = ItemKind.Weapon, Description = "Tiny, fast and very sharp.", Style = WeaponStyle.Knife, Damage = 16, Reach = 20, Cooldown = 0.22f, Knockback = 10, Durability = 45 },
        new() { Id = "bonesaw", Name = "Bone Saw", Kind = ItemKind.Weapon, Description = "Surgical steel with a serrated edge.", Style = WeaponStyle.Cleaver, Damage = 34, Reach = 27, Cooldown = 0.6f, Knockback = 60, Durability = 60 },

        new() { Id = "rationpack", Name = "Ration Pack", Kind = ItemKind.Food, MaxStack = 4, Description = "Restores 30 health and plenty of stamina.", Heal = 30, Stamina = 50 },
        new() { Id = "combatknife", Name = "Combat Knife", Kind = ItemKind.Weapon, Description = "Military issue, full tang.", Style = WeaponStyle.Knife, Damage = 20, Reach = 24, Cooldown = 0.32f, Knockback = 30, Durability = 90 },
        new() { Id = "entrenching", Name = "Entrenching Tool", Kind = ItemKind.Weapon, Description = "A folding spade with a keen edge.", Style = WeaponStyle.HockeyStick, Damage = 34, Reach = 38, Cooldown = 0.68f, Knockback = 90, Durability = 110 },
        new() { Id = "halligan", Name = "Halligan Bar", Kind = ItemKind.Weapon, Description = "A breaching bar with an adze and a fork.", Style = WeaponStyle.Crowbar, Damage = 38, Reach = 34, Cooldown = 0.72f, Knockback = 100, Durability = 170 },
        new() { Id = "fieldradio", Name = "Field Radio", Kind = ItemKind.Gadget, MaxStack = 2, Description = "A rugged military set, still working. A marshal takes one as evidence and puts in a good word for it." },
        new() { Id = "flakvest", Name = "Flak Vest", Kind = ItemKind.Gadget, MaxStack = 1, Description = "Wear it on the body: stops 20 percent of the damage you take.", DamageReduction = 0.2f },
        new() { Id = "flashbang", Name = "Flashbang", Kind = ItemKind.Gadget, MaxStack = 4, Description = "Use it to throw it ahead. A white flash leaves the dead around it reeling and blind to you for a few seconds." },
        new() { Id = "tacflashlight", Name = "Tactical Flashlight", Kind = ItemKind.Tool, MaxStack = 1, Durability = 450, Description = "A hard anodized lamp with a strong lens. {flashlight} switches it on or off; it throws light farther than a plain flashlight and a battery lasts half again as long in it." },

        new() { Id = "steelpipe", Name = "Steel Pipe", Kind = ItemKind.Weapon, Description = "Thick wall and a long swing.", Style = WeaponStyle.Pipe, Damage = 30, Reach = 34, Cooldown = 0.62f, Knockback = 95, Durability = 170 },
        new() { Id = "impacthammer", Name = "Impact Hammer", Kind = ItemKind.Weapon, Description = "A factory press hammer on a long haft. Slow and deafening.", Style = WeaponStyle.FireAxe, Damage = 62, Reach = 35, Cooldown = 1.25f, Knockback = 190, Durability = 85, Loudness = 400 },
        new() { Id = "weldingtorch", Name = "Welding Torch", Kind = ItemKind.Material, MaxStack = 2, Description = "A cutting torch with its hose and tips." },
        new() { Id = "ballbearings", Name = "Ball Bearings", Kind = ItemKind.Material, MaxStack = 10, Description = "Polished steel balls in a tin." },
        new() { Id = "hydraulicfluid", Name = "Hydraulic Fluid", Kind = ItemKind.Material, MaxStack = 6, Description = "Clear oil for presses and rams." },
        new() { Id = "circuitboard", Name = "Circuit Board", Kind = ItemKind.Material, MaxStack = 8, Description = "A controller board from a machine line." },

        new() { Id = "waders", Name = "Waders", Kind = ItemKind.Gadget, MaxStack = 1, Description = "Carried in the bag, they stop 10 percent of the damage you take.", DamageReduction = 0.1f },
        new() { Id = "waterfilter", Name = "Water Filter", Kind = ItemKind.Material, MaxStack = 2, Description = "A ceramic filter cartridge." },
        new() { Id = "dockrope", Name = "Dock Rope", Kind = ItemKind.Material, MaxStack = 6, Description = "Salt stiff mooring line." },
        new() { Id = "boathook", Name = "Boat Hook", Kind = ItemKind.Weapon, Description = "A long pole with a steel hook.", Style = WeaponStyle.Crowbar, Damage = 28, Reach = 42, Cooldown = 0.6f, Knockback = 75, Durability = 120 },
        new() { Id = "harpoon", Name = "Harpoon", Kind = ItemKind.Weapon, Description = "Long and barbed. It holds a zombie at a distance.", Style = WeaponStyle.HockeyStick, Damage = 38, Reach = 48, Cooldown = 0.8f, Knockback = 100, Durability = 95 },

        new() { Id = "relic", Name = "Relic Coin", Kind = ItemKind.Material, MaxStack = 10, Description = "An old gold coin that collectors prize." },
        new() { Id = "oldkey", Name = "Old Key", Kind = ItemKind.Gadget, MaxStack = 3, Description = "Heavy iron with an ornate bow." },
        new() { Id = "parchmentmap", Name = "Parchment Map", Kind = ItemKind.Gadget, MaxStack = 3, Description = "A hand drawn plan of the old city." },
        new() { Id = "oillantern", Name = "Oil Lantern", Kind = ItemKind.Gadget, MaxStack = 2, Description = "Use it to set it down lit. It lights the ground around it and wandering dead drift toward it. Pick it up again when you leave." },
        new() { Id = "ornatedagger", Name = "Ornate Dagger", Kind = ItemKind.Weapon, Description = "A guild dagger with a jeweled hilt.", Style = WeaponStyle.Knife, Damage = 21, Reach = 24, Cooldown = 0.34f, Knockback = 25, Durability = 75 },
        new() { Id = "sabre", Name = "Ceremonial Sabre", Kind = ItemKind.Weapon, Description = "Parade steel that was never meant to be this sharp.", Style = WeaponStyle.Machete, Damage = 37, Reach = 42, Cooldown = 0.5f, Knockback = 60, Durability = 110 },
    ];

    /// <summary>Returns the items a district rewards, in rising order of worth, used by the loot tables and tests.</summary>
    public static IReadOnlyList<string> Of(District district)
        => district switch
        {
            District.Medical => ["ivbag", "antibiotics", "syringekit", "labsample", "scalpel", "bonesaw"],
            District.Military => ["rationpack", "combatknife", "entrenching", "halligan", "fieldradio", "flakvest", "flashbang", "tacflashlight"],
            District.Industrial => ["steelpipe", "impacthammer", "weldingtorch", "ballbearings", "hydraulicfluid", "circuitboard"],
            District.Waterfront => ["waders", "waterfilter", "dockrope", "boathook", "harpoon"],
            District.OldTown => ["relic", "oldkey", "parchmentmap", "oillantern", "ornatedagger", "sabre"],
            _ => [],
        };
}
