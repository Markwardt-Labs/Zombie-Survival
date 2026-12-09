namespace Markwardt.ZombieSurvival;

/// <summary>The pure rules for showing fitted weapon mods: a bit mask of the mods of a weapon, the pieces each mod paints onto the weapon in the hand, and the packing of weapon code and mask into the look code and the 16 wire bits that peers receive.</summary>
public static class ModLook
{
    /// <summary>The first bit of the condition of a weapon in a look code, above the seven bits of the mod mask.</summary>
    public static readonly int ConditionShift = 23;

    /// <summary>Gets the most weapon items the wire can number (nine bits).</summary>
    public static readonly int MaxCodes = 0x1FF;

    /// <summary>Returns the bit mask of the mods in a stored mod list, one bit per mod in the order of <see cref="ModRules.All"/>.</summary>
    public static int Mask(string? mods)
    {
        int mask = 0;
        foreach (string id in ModRules.Parse(mods))
        {
            int at = IndexOf(id);
            if (at >= 0)
            {
                mask |= 1 << at;
            }
        }

        return mask;
    }

    /// <summary>Returns the stored mod list of a mask, the inverse of <see cref="Mask"/> for at most two mods.</summary>
    public static string Ids(int mask)
        => string.Join(',', ModRules.All.Where((_, i) => (mask & (1 << i)) != 0).Select(m => m.Id).Take(ModRules.MaxMods));

    /// <summary>Returns the look code of a weapon item and its mods: the item code in the low 16 bits and the mod mask above.</summary>
    public static int Combine(int code, int mask)
        => code <= 0 ? 0 : (code & 0xFFFF) | ((mask & 0x7F) << 16);

    /// <summary>Returns the look code of a held stack, with its mods.</summary>
    public static int Of(ItemStack? stack)
        => stack is null ? 0 : Combine(WeaponLooks.Code(stack.Def.Id), Mask(stack.Mods));

    /// <summary>Returns the look code of a held stack with the condition of a melee weapon above the mods: the stage of wear in two bits and a bit for fresh blood. Guns and tools keep the plain code.</summary>
    public static int Of(ItemStack? stack, bool bloody)
    {
        int look = Of(stack);
        if (stack is null || look <= 0 || RangedRules.IsRanged(stack.Def.Id) || stack.Def.Durability <= 0)
        {
            return look;
        }

        int wear = stack.Durability <= 0 ? 0 : FigureTellRules.WearStage(stack.Durability / (float)Math.Max(1, ModRules.MaxDurability(stack)));
        return WithCondition(look, wear, bloody);
    }

    /// <summary>Returns a look code with the wear stage (0 to 3) and the blood bit set above the mods.</summary>
    public static int WithCondition(int look, int wear, bool bloody)
        => look <= 0 ? 0 : (look & ~(7 << ConditionShift)) | ((wear & 3) << ConditionShift) | (bloody ? 4 << ConditionShift : 0);

    /// <summary>Returns the stage of wear, from 0 to 3, in a look code.</summary>
    public static int WearOf(int look)
        => (look >> ConditionShift) & 3;

    /// <summary>Returns whether a look code shows fresh blood.</summary>
    public static bool BloodyOf(int look)
        => ((look >> (ConditionShift + 2)) & 1) != 0;

    /// <summary>Returns the pieces the condition of a look code paints onto a melee weapon: nicks for the first stage, a crack for the second, both for the third, and a smear for blood.</summary>
    public static WeaponParts ConditionParts(int look)
        => WearOf(look) switch { 1 => WeaponParts.Worn, 2 => WeaponParts.Battered, 3 => WeaponParts.Worn | WeaponParts.Battered, _ => WeaponParts.None } | (BloodyOf(look) ? WeaponParts.Bloodied : WeaponParts.None);

    /// <summary>Returns the weapon item code of a look code.</summary>
    public static int CodeOf(int look)
        => look & 0xFFFF;

    /// <summary>Returns the mod mask of a look code.</summary>
    public static int MaskOf(int look)
        => (look >> 16) & 0x7F;

    /// <summary>Packs a look code into the sixteen bits of the state packets: nine for the item code, seven for the mods.</summary>
    public static int ToWire(int look)
        => CodeOf(look) > MaxCodes ? 0 : (CodeOf(look) & MaxCodes) | (MaskOf(look) << 9);

    /// <summary>Unpacks the sixteen wire bits into a look code.</summary>
    public static int FromWire(int wire)
        => Combine(wire & MaxCodes, (wire >> 9) & 0x7F);

    /// <summary>Returns the pieces the mods of a mask paint onto a weapon: a scope, a muzzle can, a long magazine, a sharpened edge, a lead weight, bands, and studs on the grip.</summary>
    public static WeaponParts Parts(int mask)
    {
        WeaponParts parts = WeaponParts.None;
        foreach (string id in Ids(mask).Split(',', StringSplitOptions.RemoveEmptyEntries))
        {
            parts |= id switch
            {
                "scope" => WeaponParts.Scope | WeaponParts.Fitted,
                "suppressor" => WeaponParts.Suppressor | WeaponParts.Fitted,
                "extended" => WeaponParts.LongMagazine | WeaponParts.Fitted,
                "sharpened" => WeaponParts.Sharpened,
                "weighted" => WeaponParts.Weighted,
                "reinforced" => WeaponParts.Reinforced,
                "spiked" => WeaponParts.GripStuds,
                _ => WeaponParts.None,
            };
        }

        return parts;
    }

    private static int IndexOf(string id)
    {
        for (int i = 0; i < ModRules.All.Count; i++)
        {
            if (ModRules.All[i].Id == id)
            {
                return i;
            }
        }

        return -1;
    }
}
