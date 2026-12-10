namespace Markwardt.ZombieSurvival;

/// <summary>The pure rules of weapon mods: which exist, which fit, what they cost, and how they change damage, knockback, durability, range, magazine and noise. The mods of a weapon are the comma separated ids in <see cref="ItemStack.Mods"/>.</summary>
public static class ModRules
{
    /// <summary>Gets the most mods one weapon can carry.</summary>
    public static readonly int MaxMods = 2;

    public static readonly string Sharpened = "sharpened";

    public static readonly string Weighted = "weighted";

    public static readonly string Reinforced = "reinforced";

    public static readonly string Suppressor = "suppressor";

    public static readonly string Extended = "extended";

    public static readonly string Scope = "scope";

    public static readonly string Spiked = "spiked";

    /// <summary>Gets every mod.</summary>
    public static IReadOnlyList<WeaponMod> All { get; } =
    [
        new() { Id = "sharpened", Name = "Sharpened", Description = "Melee damage +15 percent.", Melee = true, Cost = new() { ["scrap"] = 3, ["tape"] = 1 } },
        new() { Id = "weighted", Name = "Weighted", Description = "Melee knockback +40 percent.", Melee = true, Cost = new() { ["bricks"] = 2, ["tape"] = 2 } },
        new() { Id = "spiked", Name = "Spiked Grip", Description = "Melee damage +10 percent.", Melee = true, Cost = new() { ["nails"] = 8, ["tape"] = 1 } },
        new() { Id = "reinforced", Name = "Reinforced", Description = "Durability +40 percent.", Melee = true, Ranged = true, Cost = new() { ["sheet"] = 1, ["tape"] = 2 } },
        new() { Id = "suppressor", Name = "Suppressor", Description = $"A shot draws wanderers from only {InventoryModel.Meters(RangedRules.LureRadius(RangedRules.SuppressedNoise))} away.", Ranged = true, Station = BaseProjects.Armory, Cost = new() { ["fittings"] = 2, ["cloth"] = 3, ["tape"] = 1 } },
        new() { Id = "extended", Name = "Extended Magazine", Description = "Magazine +50 percent.", Ranged = true, Station = BaseProjects.Armory, Cost = new() { ["springs"] = 2, ["scrap"] = 3, ["tape"] = 1 } },
        new() { Id = "scope", Name = "Scope", Description = "Range +30 percent.", Ranged = true, Station = BaseProjects.Workbench, Cost = new() { ["electronics"] = 1, ["fittings"] = 1, ["glue"] = 1 } },
    ];

    /// <summary>Returns a mod by id, or null.</summary>
    public static WeaponMod? Find(string id)
        => All.FirstOrDefault(m => m.Id == id);

    /// <summary>Splits a stored mod list into ids, dropping unknown ones and repeats.</summary>
    public static List<string> Parse(string? mods)
        => string.IsNullOrEmpty(mods) ? [] : mods.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Where(m => Find(m) != null).Distinct().Take(MaxMods).ToList();

    /// <summary>Returns whether a mod list holds a mod.</summary>
    public static bool Has(string? mods, string id)
        => Parse(mods).Contains(id);

    /// <summary>Returns the names of the mods of a weapon, for the item panel.</summary>
    public static string Describe(string? mods)
        => string.Join(", ", Parse(mods).Select(m => Find(m)!.Name));

    /// <summary>Returns why a mod cannot be fitted to a weapon right now, or null when it can. The caller passes what the base has built and what the bag holds.</summary>
    public static string? Blocker(ItemStack? weapon, WeaponMod mod, Func<string, bool> hasProject, Func<string, int> have)
    {
        if (weapon == null || !weapon.Def.IsWeapon)
        {
            return "Hold a weapon first";
        }

        bool ranged = RangedRules.IsRanged(weapon.Id);
        if (ranged ? !mod.Ranged : !mod.Melee)
        {
            return ranged ? "Not for guns and bows" : "Only for guns and bows";
        }

        List<string> mods = Parse(weapon.Mods);
        if (mods.Contains(mod.Id))
        {
            return "Already fitted";
        }

        if (mods.Count >= MaxMods)
        {
            return "Two mods at most";
        }

        if (mod.Station != null && !hasProject(mod.Station))
        {
            return $"Needs the {BaseProjects.Find(mod.Station)?.Name ?? mod.Station}";
        }

        return mod.Cost.All(c => have(c.Key) >= c.Value) ? null : "Missing materials";
    }

    /// <summary>Returns the weapon with a mod fitted. A reinforced weapon also gains the extra durability at once.</summary>
    public static ItemStack Apply(ItemStack weapon, WeaponMod mod)
    {
        List<string> mods = Parse(weapon.Mods);
        if (mods.Contains(mod.Id) || mods.Count >= MaxMods)
        {
            return weapon;
        }

        mods.Add(mod.Id);
        ItemStack fitted = weapon with { Mods = string.Join(',', mods) };
        return mod.Id == Reinforced ? fitted with { Durability = weapon.Durability + (int)MathF.Round(weapon.Def.Durability * 0.4f) } : fitted;
    }

    /// <summary>Returns the melee damage factor of a mod list.</summary>
    public static float MeleeDamage(string? mods)
        => (Has(mods, Sharpened) ? 1.15f : 1f) * (Has(mods, Spiked) ? 1.1f : 1f);

    /// <summary>Returns the knockback factor of a mod list.</summary>
    public static float Knockback(string? mods)
        => Has(mods, Weighted) ? 1.4f : 1f;

    /// <summary>Returns the most durability a weapon can have, with its mods.</summary>
    public static int MaxDurability(ItemStack weapon)
        => (int)MathF.Round(weapon.Def.Durability * (Has(weapon.Mods, Reinforced) ? 1.4f : 1f));

    /// <summary>Returns the range factor of a mod list.</summary>
    public static float Range(string? mods)
        => Has(mods, Scope) ? 1.3f : 1f;

    /// <summary>Returns the magazine size of a firearm with its mods.</summary>
    public static int Magazine(RangedSpec spec, string? mods)
        => Has(mods, Extended) ? (int)MathF.Round(spec.Magazine * 1.5f) : spec.Magazine;

    /// <summary>Returns the noise radius of a shot with a mod list: a suppressor brings a loud weapon down, never a silent one up.</summary>
    public static float ShotNoise(RangedSpec spec, string? mods)
        => spec.Silent ? 0f : Has(mods, Suppressor) ? Math.Min(spec.Noise, RangedRules.SuppressedNoise) : spec.Noise;

    /// <summary>Returns the noise a swing or shot of a weapon makes: melee is at least the usual swing noise or the weapon's own loudness, a gun is its shot noise.</summary>
    public static float AttackNoise(ItemStack? weapon)
    {
        if (weapon != null && RangedRules.Of(weapon.Id) is { } spec)
        {
            return ShotNoise(spec, weapon.Mods);
        }

        if (weapon != null && Array.IndexOf(ItemCatalogSeventh.QuietIds, weapon.Id) >= 0)
        {
            return ItemCatalogSeventh.QuietNoise;
        }

        return Math.Max(240f, weapon?.Def.Loudness ?? 0f);
    }

    /// <summary>Joins a weapon id and its mods into the one string that travels with an attack, such as <c>bat+sharpened</c>.</summary>
    public static string Encode(ItemStack? weapon)
        => weapon == null ? string.Empty : string.IsNullOrEmpty(weapon.Mods) ? weapon.Id : $"{weapon.Id}+{weapon.Mods}";

    /// <summary>Splits the string made by <see cref="Encode"/> back into the weapon id and its mods.</summary>
    public static (string Id, string Mods) Split(string encoded)
    {
        int at = encoded.IndexOf('+', StringComparison.Ordinal);
        return at < 0 ? (encoded, string.Empty) : (encoded[..at], encoded[(at + 1)..]);
    }
}
