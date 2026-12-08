namespace Markwardt.ZombieSurvival;

/// <summary>The named weapons of the city: eleven plain weapons that people made their own. Each is better than the ordinary one it grew from by a little (a longer reach, a steadier edge, a quicker swing, more rounds in the cylinder) and none does anything a weapon could not do. They are found only in a secret stash, as a gift of a place that trusts the players, or on a named guardian, and are not in <see cref="ItemCatalog.All"/>, loot or trade.</summary>
public static class ItemCatalogLegendary
{
    private static readonly Dictionary<string, ItemDef> items = Build();

    /// <summary>Gets every named weapon.</summary>
    public static IReadOnlyCollection<ItemDef> All => items.Values;

    /// <summary>Returns whether an id is a named weapon.</summary>
    public static bool Has(string id)
        => items.ContainsKey(id);

    /// <summary>Looks one up; unknown ids throw.</summary>
    public static ItemDef Get(string id)
        => items[id];

    private static Dictionary<string, ItemDef> Build()
    {
        ItemDef[] list =
        [
            new() { Id = "marshalrevolver", Name = "The Marshal's Revolver", Kind = ItemKind.Weapon, Style = WeaponStyle.Pistol, Damage = 46, Reach = 28, Cooldown = 0.5f, Knockback = 40, Durability = 160, Description = "Six rounds of 9mm in a cylinder kept oiled for thirty years. Cobb carried it on the old road and gave it to the ones who held it with him. It lands where you look." },
            new() { Id = "stationaxe", Name = "Station Fire Axe", Kind = ItemKind.Weapon, Style = WeaponStyle.FireAxe, Damage = 46, Reach = 38, Cooldown = 0.88f, Knockback = 130, Durability = 150, Description = "Red paint worn down to the steel, a station number cut into the haft. It was behind glass for forty years and never broken. Now it is." },
            new() { Id = "nailbat", Name = "Dolores", Kind = ItemKind.Weapon, Style = WeaponStyle.Bat, Damage = 29, Reach = 35, Cooldown = 0.5f, Knockback = 85, Durability = 120, Description = "A bat with eleven nails driven in a spiral and a name burned into the handle by a girl in the Training Hall. She said everything needs a name to keep it honest." },
            new() { Id = "callowayrifle", Name = "Calloway's Deer Rifle", Kind = ItemKind.Weapon, Style = WeaponStyle.Rifle, Damage = 68, Reach = 30, Cooldown = 1f, Knockback = 60, Durability = 170, Description = "A bolt rifle with a walnut stock and a scope that was never touched after he zeroed it. Five rounds, and the bullet goes through the first one." },
            new() { Id = "odessacleaver", Name = "Odessa's Cleaver", Kind = ItemKind.Weapon, Style = WeaponStyle.Cleaver, Damage = 34, Reach = 27, Cooldown = 0.4f, Knockback = 45, Durability = 150, Description = "A butcher's cleaver, sharpened every morning for twenty years on the same stone. It goes through a rib like a carrot, she says, and she has proved it." },
            new() { Id = "ferrymanhook", Name = "Ferryman's Hook", Kind = ItemKind.Weapon, Style = WeaponStyle.Pipe, Damage = 30, Reach = 49, Cooldown = 0.62f, Knockback = 95, Durability = 140, Description = "A long boat hook with a brass tip, used to pull barges to the pier and, lately, the dead off it. The longest reach of any plain weapon in the city." },
            new() { Id = "governorsabre", Name = "The Governor's Sabre", Kind = ItemKind.Weapon, Style = WeaponStyle.Machete, Damage = 38, Reach = 44, Cooldown = 0.44f, Knockback = 55, Durability = 130, Description = "A parade sabre that hung in a glass case in Old Town and was kept honed by someone nobody remembers. Light, quick and still a little vain." },
            new() { Id = "bullsledge", Name = "Old Bull's Sledge", Kind = ItemKind.Weapon, Style = WeaponStyle.FireAxe, Damage = 54, Reach = 37, Cooldown = 1.05f, Knockback = 170, Durability = 160, Description = "The sledge of the brute that held the first source. The handle is bound with strips of a policeman's belt. It knocks a walker clean over the hood of a car." },
            new() { Id = "sergeantknife", Name = "Sergeant's Trench Knife", Kind = ItemKind.Weapon, Style = WeaponStyle.Knife, Damage = 23, Reach = 27, Cooldown = 0.26f, Knockback = 30, Durability = 170, Description = "A knuckle guard and a blade the length of a hand, taken off a soldier that never lay down. It is the quickest thing a person can hold." },
            new() { Id = "wardenhalberd", Name = "Warden's Halberd", Kind = ItemKind.Weapon, Style = WeaponStyle.FireAxe, Damage = 50, Reach = 47, Cooldown = 1f, Knockback = 140, Durability = 170, Description = "Eight feet of ash and a blade the keeper of the alarm hardware carried on his rounds. It reaches farther than anything that swings, and it is not quick." },
            new() { Id = "revenantblade", Name = "Revenant's Edge", Kind = ItemKind.Weapon, Style = WeaponStyle.Machete, Damage = 36, Reach = 41, Cooldown = 0.42f, Knockback = 50, Durability = 140, Description = "A long grey blade pulled out of the pale armored thing that kept getting up. It has never needed sharpening. Nobody can say why." },
        ];
        return list.ToDictionary(i => i.Id);
    }
}
