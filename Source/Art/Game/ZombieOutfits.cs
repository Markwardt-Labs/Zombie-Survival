namespace Markwardt.ZombieSurvival;

/// <summary>The clothes zombies of each district wear on top of their random look: scrubs and lab coats in the Medical District, camouflage and gear in the Military Reserve, hi-vis vests and hard hats in the Industrial Zone, wet suits on the Waterfront, waistcoats and bowlers in Old Town and office suits downtown. A zombie variant is a base look 0 to 4 plus five times its outfit, so outfit 0 is exactly the ordinary look.</summary>
public static class ZombieOutfits
{
    /// <summary>The number of outfits, the ordinary clothes included.</summary>
    public static readonly int Count = 7;

    private static readonly string[] names = ["Civilian", "Scrubs", "Uniform", "HiVis", "Wetsuit", "OldTime", "Suit"];

    /// <summary>Gets the name of an outfit.</summary>
    public static string Name(int outfit)
        => names[Math.Clamp(outfit, 0, Count - 1)];

    /// <summary>Combines an outfit and one of the five base looks into a zombie variant.</summary>
    public static int Variant(int outfit, int look)
        => (Math.Clamp(outfit, 0, Count - 1) * 5) + (((look % 5) + 5) % 5);

    /// <summary>Returns the outfit of a variant.</summary>
    public static int OutfitOf(int variant)
        => Math.Clamp(variant / 5, 0, Count - 1);

    /// <summary>Returns the base look of a variant.</summary>
    public static int LookOf(int variant)
        => ((variant % 5) + 5) % 5;

    /// <summary>Returns whether a kind of zombie wears the clothes of its district: the ordinary people, not the armored, charred or monstrous kinds.</summary>
    public static bool Wears(ZombieKind kind)
        => kind is ZombieKind.Walker or ZombieKind.Runner or ZombieKind.Crawler or ZombieKind.Brute;

    /// <summary>Picks the outfit of a new zombie of a district from a roll between 0 and 1: about half of a district's walkers wear its clothes.</summary>
    public static int Roll(District district, ZombieKind kind, float roll)
    {
        if (!Wears(kind))
        {
            return 0;
        }

        (int outfit, float share) = district switch
        {
            District.Midtown => (6, 0.25f),
            District.Downtown => (6, 0.45f),
            District.Medical => (1, 0.55f),
            District.Military => (2, 0.55f),
            District.Industrial => (3, 0.55f),
            District.Waterfront => (4, 0.5f),
            District.OldTown => (5, 0.55f),
            _ => (0, 0f),
        };
        return roll < share ? outfit : 0;
    }

    /// <summary>Dresses a random zombie look in an outfit: clothes colors, vest or coat, hat or hard hat. The hair and skin stay.</summary>
    public static FigureLook Dress(FigureLook look, int outfit)
    {
        int flavor = Math.Abs(look.Seed) % 3;
        return outfit switch
        {
            1 => look with { Outfit = 1, Shirt = new Color(0.2f, 0.66f, 0.66f), Pants = new Color(0.18f, 0.58f, 0.6f), Vest = flavor == 0 ? 12 : 0, Headwear = flavor == 1 ? 2 : 0, Accessory = 0 },
            2 => look with { Outfit = 2, Shirt = new Color(0.36f, 0.4f, 0.24f), Pants = new Color(0.32f, 0.36f, 0.22f), Vest = flavor == 2 ? 7 : 4, Accessory = flavor == 1 ? 0 : 3, Headwear = 0 },
            3 => look with { Outfit = 3, Shirt = new Color(0.6f, 0.6f, 0.58f), Pants = new Color(0.2f, 0.24f, 0.32f), Vest = 8, Accessory = flavor == 2 ? 0 : 2, Headwear = 0 },
            4 => look with { Outfit = 4, Shirt = new Color(0.1f, 0.13f, 0.18f), Pants = new Color(0.1f, 0.13f, 0.18f), Vest = 9, Accessory = flavor == 0 ? 1 : 0, Headwear = 0 },
            5 => look with { Outfit = 5, Shirt = new Color(0.82f, 0.8f, 0.7f), Pants = new Color(0.28f, 0.22f, 0.18f), Vest = 10, Accessory = 0, Headwear = flavor == 0 ? 3 : flavor == 1 ? 1 : 0 },
            6 => look with { Outfit = 6, Shirt = new Color(0.82f, 0.82f, 0.8f), Pants = new Color(0.18f, 0.18f, 0.22f), Vest = 11, Accessory = 0, Headwear = 0 },
            _ => look,
        };
    }
}
