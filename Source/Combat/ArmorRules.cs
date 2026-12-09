namespace Markwardt.ZombieSurvival;

/// <summary>The pure rules of worn armor: the pieces, how they add up and how they wear out.</summary>
public static class ArmorRules
{
    /// <summary>The most damage all worn armor together can stop.</summary>
    public static readonly float MaxReduction = 0.55f;

    /// <summary>The most damage armor merely carried in the bag can stop, as before.</summary>
    public static readonly float MaxBagReduction = 0.25f;

    /// <summary>Gets every wearable piece. The old body armors keep their old numbers.</summary>
    public static IReadOnlyList<ArmorDef> All { get; } =
    [
        new("bikehelmet", ArmorSlot.Head, 0.08f, 60, 1),
        new("hockeymask", ArmorSlot.Head, 0.12f, 70, 2),
        new("riothelmet", ArmorSlot.Head, 0.20f, 110, 3),
        new("leatherjacket", ArmorSlot.Body, 0.10f, 70, 1),
        new("bodyarmor", ArmorSlot.Body, 0.15f, 100, 2),
        new("motojacket", ArmorSlot.Body, 0.18f, 90, 3),
        new("flakvest", ArmorSlot.Body, 0.20f, 110, 4),
        new("riotgear", ArmorSlot.Body, 0.20f, 130, 5),
        new("steelplate", ArmorSlot.Body, 0.25f, 150, 6),
        new("platecarrier", ArmorSlot.Body, 0.28f, 140, 7),
        new("hardhat", ArmorSlot.Head, 0.10f, 80, 5),
        new("gasmask", ArmorSlot.Head, 0.07f, 70, 4),
        new("armyhelmet", ArmorSlot.Head, 0.16f, 100, 15),
        new("hivis", ArmorSlot.Body, 0.06f, 50, 8),
        new("hazmat", ArmorSlot.Body, 0.14f, 120, 30),
        new("quiltedcoat", ArmorSlot.Body, 0.12f, 80, 22),
        new("weldingmask", ArmorSlot.Head, 0.15f, 85, 14),
        new("scrapcuirass", ArmorSlot.Body, 0.24f, 130, 10),
        new("firecoat", ArmorSlot.Body, 0.16f, 105, 33),
        new("leatherapron", ArmorSlot.Body, 0.11f, 75, 14),
        new("pothelm", ArmorSlot.Head, 0.13f, 90, 6),
        new("ringvest", ArmorSlot.Body, 0.21f, 120, 9),
        new("woolcap", ArmorSlot.Head, 0.04f, 45, 7),
        new("sunhat", ArmorSlot.Head, 0.02f, 35, 8),
        new("leatherhood", ArmorSlot.Head, 0.09f, 70, 11),
        new("sallet", ArmorSlot.Head, 0.18f, 100, 12),
        new("oilskin", ArmorSlot.Body, 0.07f, 60, 39),
        new("woolcoat", ArmorSlot.Body, 0.09f, 65, 21),
        new("huntingcloak", ArmorSlot.Body, 0.05f, 50, 35),
        new("concealvest", ArmorSlot.Body, 0.17f, 95, 32),
        new("brigandine", ArmorSlot.Body, 0.26f, 140, 37),
        new("tireplate", ArmorSlot.Body, 0.22f, 160, 38),
        new("motohelmet", ArmorSlot.Head, 0.14f, 85, 13),
        new("bandana", ArmorSlot.Head, 0.02f, 32, 9),
        new("balaclava", ArmorSlot.Head, 0.03f, 35, 10),
        new("bomberjacket", ArmorSlot.Body, 0.12f, 75, 19),
        new("lifevest", ArmorSlot.Body, 0.08f, 55, 12),
        new("paddedvest", ArmorSlot.Body, 0.19f, 120, 29),
    ];

    /// <summary>Returns the armor definition of an item, or null when it cannot be worn.</summary>
    public static ArmorDef? Of(string itemId)
        => All.FirstOrDefault(a => a.Id == itemId);

    /// <summary>Returns whether an item can be worn.</summary>
    public static bool IsWearable(string itemId)
        => Of(itemId) != null;

    /// <summary>Returns the share of damage stopped: the worn pieces add up, plus the best passive piece carried in the bag that cannot be worn, never more than the cap.</summary>
    public static float Total(IEnumerable<ItemStack?> worn, IEnumerable<ItemStack?> bag)
    {
        float wornSum = worn.Where(s => s != null && Of(s.Id) != null).Sum(s => Of(s!.Id)!.Reduction);
        float passive = Math.Clamp(bag.Where(s => s != null && Of(s.Id) == null).Select(s => s!.Def.DamageReduction).DefaultIfEmpty(0f).Max(), 0f, MaxBagReduction);
        return Math.Clamp(wornSum + passive, 0f, MaxReduction);
    }

    /// <summary>Returns the durability a piece of armor starts with.</summary>
    public static int StartDurability(string itemId)
        => Of(itemId)?.Durability ?? 0;

    /// <summary>Returns how much durability a piece loses when it takes part in stopping a hit: about its own share of the damage, at least one.</summary>
    public static int WearFor(float damage, float reduction)
        => Math.Max(1, (int)MathF.Ceiling(damage * reduction * 0.8f));

    /// <summary>Wears down every worn piece for a hit of the given raw damage; returns the pieces after the hit with broken ones as null, and the ids of the ones that broke.</summary>
    public static (ItemStack?[] Worn, List<string> Broken) Absorb(IReadOnlyList<ItemStack?> worn, float damage, float wearFactor = 1f)
    {
        ItemStack?[] after = new ItemStack?[worn.Count];
        List<string> broken = [];
        for (int i = 0; i < worn.Count; i++)
        {
            ItemStack? piece = worn[i];
            ArmorDef? def = piece == null ? null : Of(piece.Id);
            if (piece == null || def == null)
            {
                continue;
            }

            int left = piece.Durability - Math.Max(1, (int)MathF.Round(WearFor(damage, def.Reduction) * wearFactor));
            if (left <= 0)
            {
                broken.Add(piece.Id);
            }
            else
            {
                after[i] = piece with { Durability = left };
            }
        }

        return (after, broken);
    }

    /// <summary>Returns the index of the worn slot a piece goes in.</summary>
    public static int IndexOf(ArmorSlot slot)
        => (int)slot;

    /// <summary>Returns the shape number worn on the head, or zero for none.</summary>
    public static int HeadLook(IReadOnlyList<ItemStack?> worn)
        => LookOf(worn, ArmorSlot.Head);

    /// <summary>Returns the shape number worn on the body, or zero for none.</summary>
    public static int BodyLook(IReadOnlyList<ItemStack?> worn)
        => LookOf(worn, ArmorSlot.Body);

    private static int LookOf(IReadOnlyList<ItemStack?> worn, ArmorSlot slot)
    {
        int index = IndexOf(slot);
        return index < worn.Count && worn[index] is { } piece && Of(piece.Id) is { } def && def.Slot == slot ? def.Look : 0;
    }
}
