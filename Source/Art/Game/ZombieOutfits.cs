namespace Markwardt.ZombieSurvival;

/// <summary>The clothes zombies of each district wear on top of their random look: scrubs and lab coats in the Medical District, camouflage and gear in the Military Reserve, hi-vis vests and hard hats in the Industrial Zone, wet suits on the Waterfront, waistcoats and bowlers in Old Town and office suits downtown. The fourth round adds police, chefs, mechanics, hazmat crews, janitors, tourists, athletes and nurses, rolled in a band of the roll above the district's own share so the first seven outfits come out exactly as before. A zombie variant is a base look 0 to 4 plus five times its outfit, so outfit 0 is exactly the ordinary look.</summary>
public static class ZombieOutfits
{
    /// <summary>The number of outfits, the ordinary clothes included.</summary>
    public static readonly int Count = 15;

    private static readonly string[] names = ["Civilian", "Scrubs", "Uniform", "HiVis", "Wetsuit", "OldTime", "Suit", "Police", "Chef", "Mechanic", "Hazmat", "Janitor", "Tourist", "Athlete", "Nurse"];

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

        (int outfit, float share, float extra, int[] pool) picked = district switch
        {
            District.Midtown => (6, 0.25f, 0.3f, [7, 8, 11, 12, 13]),
            District.Downtown => (6, 0.45f, 0.25f, [7, 8, 11, 12]),
            District.Medical => (1, 0.55f, 0.3f, [14, 10, 11]),
            District.Military => (2, 0.55f, 0.25f, [10, 7]),
            District.Industrial => (3, 0.55f, 0.3f, [9, 11, 10]),
            District.Waterfront => (4, 0.5f, 0.3f, [8, 12, 9]),
            District.OldTown => (5, 0.55f, 0.25f, [8, 12, 11]),
            _ => (0, 0.4f, 0.2f, [9, 13, 12, 14]),
        };
        (int outfit, float share, float extra, int[] pool) = picked;
        if (roll < share && district != District.Suburbs)
        {
            return outfit;
        }

        return roll >= share && roll < share + extra ? pool[Math.Clamp((int)((roll - share) / extra * pool.Length), 0, pool.Length - 1)] : 0;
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
            7 => look with { Outfit = 7, Shirt = new Color(0.14f, 0.2f, 0.36f), Pants = new Color(0.1f, 0.13f, 0.22f), Vest = 27, Accessory = flavor == 2 ? 0 : 11, Headwear = 0 },
            8 => look with { Outfit = 8, Shirt = new Color(0.94f, 0.94f, 0.9f), Pants = flavor == 0 ? new Color(0.26f, 0.26f, 0.3f) : new Color(0.5f, 0.5f, 0.52f), Vest = 28, Accessory = flavor == 1 ? 0 : 12, Headwear = 0 },
            9 => look with { Outfit = 9, Shirt = new Color(0.28f, 0.4f, 0.58f), Pants = new Color(0.26f, 0.37f, 0.54f), Vest = 29, Accessory = 0, Headwear = flavor == 0 ? 1 : 0 },
            10 => look with { Outfit = 10, Shirt = new Color(0.88f, 0.8f, 0.18f), Pants = new Color(0.84f, 0.76f, 0.16f), Vest = 30, Accessory = 13, Headwear = 0 },
            11 => look with { Outfit = 11, Shirt = new Color(0.4f, 0.46f, 0.4f), Pants = new Color(0.36f, 0.42f, 0.38f), Vest = 31, Accessory = 0, Headwear = flavor == 1 ? 2 : 0 },
            12 => look with { Outfit = 12, Shirt = new Color(0.2f, 0.62f, 0.6f), Pants = new Color(0.78f, 0.7f, 0.5f), Vest = 32, Accessory = flavor == 0 ? 7 : flavor == 1 ? 6 : 0, Headwear = 0 },
            13 => look with { Outfit = 13, Shirt = new Color(0.72f, 0.16f, 0.18f), Pants = new Color(0.18f, 0.2f, 0.3f), Vest = 33, Accessory = flavor == 2 ? 0 : 14, Headwear = 0 },
            14 => look with { Outfit = 14, Shirt = new Color(0.9f, 0.92f, 0.94f), Pants = new Color(0.86f, 0.88f, 0.9f), Vest = 34, Accessory = flavor == 1 ? 0 : 15, Headwear = 0 },
            _ => look,
        };
    }
}
