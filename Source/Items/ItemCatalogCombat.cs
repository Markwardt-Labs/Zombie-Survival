namespace Markwardt.ZombieSurvival;

/// <summary>The firearms and bows, their ammunition and the wearable armor.</summary>
public static class ItemCatalogCombat
{
    /// <summary>Gets every item of this group.</summary>
    public static IReadOnlyList<ItemDef> All { get; } =
    [
        new() { Id = "crossbow", Name = "Crossbow", Kind = ItemKind.Weapon, Description = "Silent. Fires one bolt, then needs a reload.", Style = WeaponStyle.Crossbow, Damage = 40, Reach = 300, Cooldown = 1.2f, Knockback = 60, Durability = 120 },
        new() { Id = "pistol", Name = "Pistol", Kind = ItemKind.Weapon, Description = "Ten rounds of 9mm. Loud: it draws the dead.", Style = WeaponStyle.Pistol, Damage = 22, Reach = 240, Cooldown = 0.32f, Knockback = 25, Durability = 220, Loudness = 320 },
        new() { Id = "revolver", Name = "Revolver", Kind = ItemKind.Weapon, Description = "Six heavy rounds. Slow to reload and very loud.", Style = WeaponStyle.Pistol, Damage = 38, Reach = 260, Cooldown = 0.62f, Knockback = 45, Durability = 200, Loudness = 380 },
        new() { Id = "huntingrifle", Name = "Hunting Rifle", Kind = ItemKind.Weapon, Description = "Long range, and the bullet goes through the first zombie.", Style = WeaponStyle.Rifle, Damage = 60, Reach = 360, Cooldown = 1.1f, Knockback = 70, Durability = 180, Loudness = 420 },
        new() { Id = "shotgun", Name = "Shotgun", Kind = ItemKind.Weapon, Description = "Six pellets in a cone that can hit three zombies. Weak at range.", Style = WeaponStyle.Shotgun, Damage = 48, Reach = 150, Cooldown = 0.9f, Knockback = 110, Durability = 170, Loudness = 400 },
        new() { Id = "assaultrifle", Name = "Assault Rifle", Kind = ItemKind.Weapon, Description = "Thirty rounds, fast fire, deafening.", Style = WeaponStyle.Rifle, Damage = 20, Reach = 330, Cooldown = 0.11f, Knockback = 20, Durability = 320, Loudness = 420 },
        new() { Id = "bolt", Name = "Crossbow Bolts", Kind = ItemKind.Material, MaxStack = 12, Description = "Steel tipped bolts for a crossbow." },
        new() { Id = "ammo_9mm", Name = "Pistol Rounds", Kind = ItemKind.Material, MaxStack = 30, Description = "9mm rounds for pistols and revolvers." },
        new() { Id = "ammo_shell", Name = "Shotgun Shells", Kind = ItemKind.Material, MaxStack = 12, Description = "Red shells packed with pellets." },
        new() { Id = "ammo_rifle", Name = "Rifle Rounds", Kind = ItemKind.Material, MaxStack = 30, Description = "Long rounds for hunting and assault rifles." },
        new() { Id = "bikehelmet", Name = "Bike Helmet", Kind = ItemKind.Gadget, MaxStack = 1, Durability = 60, Description = "Wear it on the head: stops 8 percent of the damage you take." },
        new() { Id = "hockeymask", Name = "Hockey Mask", Kind = ItemKind.Gadget, MaxStack = 1, Durability = 70, Description = "Wear it on the head: stops 12 percent of the damage you take." },
        new() { Id = "riothelmet", Name = "Riot Helmet", Kind = ItemKind.Gadget, MaxStack = 1, Durability = 110, Description = "Wear it on the head: stops 20 percent of the damage you take." },
        new() { Id = "leatherjacket", Name = "Leather Jacket", Kind = ItemKind.Gadget, MaxStack = 1, Durability = 70, Description = "Wear it on the body: stops 10 percent of the damage you take." },
        new() { Id = "motojacket", Name = "Motorcycle Jacket", Kind = ItemKind.Gadget, MaxStack = 1, Durability = 90, Description = "Wear it on the body: stops 18 percent of the damage you take." },
        new() { Id = "platecarrier", Name = "Plate Carrier", Kind = ItemKind.Gadget, MaxStack = 1, Durability = 140, Description = "Wear it on the body: stops 28 percent of the damage you take." },
    ];

    /// <summary>Returns the recipes that make the items of this group at a base.</summary>
    public static IReadOnlyList<Recipe> Made { get; } =
    [
        new() { Output = "crossbow", Inputs = new() { ["planks"] = 2, ["springs"] = 2, ["rope"] = 1, ["scrap"] = 2 } },
        new() { Output = "bolt", Count = 4, Inputs = new() { ["scrap"] = 1, ["nails"] = 2, ["planks"] = 1 } },
        new() { Output = "pistol", Station = BaseProjects.Armory, Source = SourceKind.LightWeapons, Inputs = new() { ["scrap"] = 6, ["springs"] = 2, ["gears"] = 2, ["tape"] = 1 } },
        new() { Output = "revolver", Station = BaseProjects.Armory, Source = SourceKind.LightWeapons, Inputs = new() { ["scrap"] = 8, ["springs"] = 3, ["gears"] = 3, ["fittings"] = 2 } },
        new() { Output = "ammo_9mm", Count = 12, Station = BaseProjects.Armory, Source = SourceKind.LightWeapons, Inputs = new() { ["scrap"] = 3, ["gunpowder"] = 1 } },
        new() { Output = "huntingrifle", Station = BaseProjects.Armory, Source = SourceKind.LightWeapons, Inputs = new() { ["steelpipe"] = 1, ["planks"] = 2, ["springs"] = 2, ["gears"] = 2, ["tape"] = 1 } },
        new() { Output = "shotgun", Station = BaseProjects.HeavyArmory, Source = SourceKind.HeavyWeapons, Inputs = new() { ["steelpipe"] = 1, ["scrap"] = 6, ["springs"] = 2, ["planks"] = 2, ["gears"] = 2 } },
        new() { Output = "assaultrifle", Station = BaseProjects.HeavyArmory, Source = SourceKind.HeavyWeapons, Engineers = 1, Inputs = new() { ["steelpipe"] = 2, ["gears"] = 4, ["springs"] = 4, ["sheet"] = 2, ["circuitboard"] = 1 } },
        new() { Output = "ammo_shell", Count = 6, Station = BaseProjects.HeavyArmory, Source = SourceKind.HeavyWeapons, Inputs = new() { ["scrap"] = 3, ["gunpowder"] = 2, ["cloth"] = 1 } },
        new() { Output = "ammo_rifle", Count = 10, Station = BaseProjects.HeavyArmory, Source = SourceKind.HeavyWeapons, Inputs = new() { ["scrap"] = 4, ["gunpowder"] = 2 } },
        new() { Output = "bikehelmet", Inputs = new() { ["scrap"] = 2, ["cloth"] = 2, ["tape"] = 1 } },
        new() { Output = "leatherjacket", Inputs = new() { ["cloth"] = 8, ["rope"] = 1 } },
        new() { Output = "hockeymask", Station = BaseProjects.Workbench, Inputs = new() { ["scrap"] = 2, ["cloth"] = 1, ["tape"] = 2 } },
        new() { Output = "motojacket", Station = BaseProjects.Armory, Source = SourceKind.LightWeapons, Inputs = new() { ["cloth"] = 6, ["sheet"] = 1, ["tape"] = 2 } },
        new() { Output = "riothelmet", Station = BaseProjects.Armory, Source = SourceKind.LightWeapons, Inputs = new() { ["sheet"] = 2, ["cloth"] = 2, ["tape"] = 1 } },
        new() { Output = "platecarrier", Station = BaseProjects.Armory, Source = SourceKind.LightWeapons, Inputs = new() { ["sheet"] = 4, ["cloth"] = 6, ["tape"] = 3, ["scrap"] = 4 } },
    ];

    /// <summary>Returns the items a kind of container can hold, with weights that keep guns rare: a few firearms, the odd box of ammunition and some clothes that protect.</summary>
    public static IReadOnlyList<(string Id, float Weight)> Loot(ContainerKind kind)
        => kind switch
        {
            ContainerKind.Armory => [("pistol", 0.35f), ("revolver", 0.12f), ("shotgun", 0.1f), ("ammo_9mm", 0.7f), ("ammo_shell", 0.25f), ("riothelmet", 0.2f), ("crossbow", 0.1f), ("bolt", 0.2f)],
            ContainerKind.Locker => [("pistol", 0.08f), ("ammo_9mm", 0.25f), ("bikehelmet", 0.35f), ("hockeymask", 0.15f), ("riothelmet", 0.1f), ("crossbow", 0.04f), ("bolt", 0.1f)],
            ContainerKind.Safe => [("pistol", 0.35f), ("revolver", 0.3f), ("huntingrifle", 0.12f), ("ammo_9mm", 0.7f), ("ammo_rifle", 0.3f), ("ammo_shell", 0.15f)],
            ContainerKind.Trunk => [("huntingrifle", 0.05f), ("shotgun", 0.04f), ("ammo_rifle", 0.12f), ("ammo_shell", 0.12f), ("bolt", 0.1f), ("leatherjacket", 0.12f), ("bikehelmet", 0.12f)],
            ContainerKind.Wardrobe => [("leatherjacket", 0.5f), ("motojacket", 0.15f), ("bikehelmet", 0.1f), ("hockeymask", 0.06f)],
            ContainerKind.Crate => [("ammo_shell", 0.1f), ("ammo_9mm", 0.1f), ("bolt", 0.2f), ("ammo_rifle", 0.08f)],
            ContainerKind.Tools => [("bolt", 0.2f), ("crossbow", 0.04f), ("bikehelmet", 0.1f)],
            ContainerKind.Cabinet => [("hockeymask", 0.04f), ("ammo_9mm", 0.1f)],
            ContainerKind.Drawers => [("ammo_9mm", 0.1f)],
            _ => [],
        };

    /// <summary>Returns the extra loot the Military Reserve holds: its rifles, rounds and the heavy gear.</summary>
    public static IReadOnlyList<(string Id, float Weight)> MilitaryLoot { get; } =
        [("assaultrifle", 0.25f), ("ammo_rifle", 1.6f), ("ammo_shell", 0.7f), ("ammo_9mm", 1.2f), ("shotgun", 0.2f), ("huntingrifle", 0.25f), ("pistol", 0.3f), ("revolver", 0.15f), ("platecarrier", 0.18f), ("riothelmet", 0.25f), ("motojacket", 0.2f)];
}
