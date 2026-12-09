namespace Markwardt.ZombieSurvival;

/// <summary>The clothes zombies of each district wear on top of their random look: scrubs and lab coats in the Medical District, camouflage and gear in the Military Reserve, hi-vis vests and hard hats in the Industrial Zone, wet suits on the Waterfront, waistcoats and bowlers in Old Town and office suits downtown. The fourth round adds police, chefs, mechanics, hazmat crews, janitors, tourists, athletes and nurses, rolled in a band of the roll above the district's own share so the first seven outfits come out exactly as before. A zombie variant is a base look 0 to 4 plus five times its outfit, so outfit 0 is exactly the ordinary look.</summary>
public static class ZombieOutfits
{
    /// <summary>The number of outfits, the ordinary clothes included, before the decay looks of round eleven.</summary>
    public static readonly int Count = 32;

    /// <summary>The number of outfits with the decay looks (burnt, drowned, frozen, irradiated, quarryman and bride), which are the outfits from <see cref="Count"/> on. They change only how a zombie looks.</summary>
    public static readonly int Total = 38;

    private static readonly string[] names = ["Civilian", "Scrubs", "Uniform", "HiVis", "Wetsuit", "OldTime", "Suit", "Police", "Chef", "Mechanic", "Hazmat", "Janitor", "Tourist", "Athlete", "Nurse", "Guard", "Courier", "Student", "Cyclist", "Firefighter", "Clerk", "Baker", "Hiker", "Lifeguard", "Swimmer", "Rags", "Cleric", "Welder", "Pajamas", "Dockhand", "Officer", "Dealer", "Charred", "Waterlogged", "Frozen", "Irradiated", "Quarryman", "Bride"];

    /// <summary>Gets the name of an outfit.</summary>
    public static string Name(int outfit)
        => names[Math.Clamp(outfit, 0, Total - 1)];

    /// <summary>Combines an outfit and one of the five base looks into a zombie variant.</summary>
    public static int Variant(int outfit, int look)
        => (Math.Clamp(outfit, 0, Total - 1) * 5) + (((look % 5) + 5) % 5);

    /// <summary>Returns the outfit of a variant.</summary>
    public static int OutfitOf(int variant)
        => Math.Clamp(variant / 5, 0, Total - 1);

    /// <summary>Returns the base look of a variant.</summary>
    public static int LookOf(int variant)
        => ((variant % 5) + 5) % 5;

    /// <summary>Returns whether a kind of zombie wears the clothes of its district: the ordinary people, not the armored, charred or monstrous kinds.</summary>
    public static bool Wears(ZombieKind kind)
        => kind is ZombieKind.Walker or ZombieKind.Runner or ZombieKind.Crawler or ZombieKind.Brute;

    /// <summary>Picks the outfit of a new zombie of a district from a roll between 0 and 1: about half of a district's walkers wear its clothes.</summary>
    public static int Roll(District district, ZombieKind kind, float roll)
    {
        int outfit = RollEarlier(district, kind, roll);

        // The decay looks of round eleven only ever replace the ordinary clothes (outfit 0), on one roll in ten picked from the fraction of the roll itself, so every older outfit comes out as before.
        if (outfit == 0 && Wears(kind) && ((roll * 9973f) % 1f) < DecayShare)
        {
            int[] decayed = DecayPool(district);
            return decayed[Math.Clamp((int)(((roll * 7919f) % 1f) * decayed.Length), 0, decayed.Length - 1)];
        }

        return outfit;
    }

    /// <summary>The share of the ordinary looking zombies that wear a decay look instead.</summary>
    public static readonly float DecayShare = 0.12f;

    private static int RollEarlier(District district, ZombieKind kind, float roll)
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

        // The sixth round band sits above the older ones, so every roll that gave an outfit before gives the same one.
        if (roll >= share + extra && roll < share + extra + (district == District.Suburbs ? 0.14f : 0.1f))
        {
            int[] added = AddedPool(district);
            return added[Math.Clamp((int)((roll - share - extra) / (district == District.Suburbs ? 0.14f : 0.1f) * added.Length), 0, added.Length - 1)];
        }

        // The round ten band sits above the sixth round one (and stays under 0.98, so the top of the roll is still the ordinary look).
        float start = share + extra + (district == District.Suburbs ? 0.14f : 0.1f);
        float width = Math.Min(0.07f, 0.98f - start);
        if (width > 0f && roll >= start && roll < start + width)
        {
            int[] newest = NewestPool(district);
            return newest[Math.Clamp((int)((roll - start) / width * newest.Length), 0, newest.Length - 1)];
        }

        return roll >= share && roll < share + extra ? pool[Math.Clamp((int)((roll - share) / extra * pool.Length), 0, pool.Length - 1)] : 0;
    }

    private static int[] AddedPool(District district)
        => district switch
        {
            District.Midtown => [15, 16, 20, 17, 21],
            District.Downtown => [15, 20, 16, 21],
            District.Medical => [20, 15],
            District.Military => [15, 22],
            District.Industrial => [16, 19, 15],
            District.Waterfront => [21, 22, 16],
            District.OldTown => [21, 22, 20],
            _ => [17, 22, 16, 18],
        };

    private static int[] NewestPool(District district)
        => district switch
        {
            District.Midtown or District.Downtown => [31, 26, 28],
            District.Medical => [28, 25],
            District.Military => [30, 25],
            District.Industrial => [27, 29, 25],
            District.Waterfront => [23, 24, 29],
            District.OldTown => [26, 31, 25],
            _ => [28, 25, 24, 26],
        };

    private static int[] DecayPool(District district)
        => district switch
        {
            District.Midtown => [32, 37, 33],
            District.Downtown => [32, 37, 36],
            District.Medical => [35, 33, 37],
            District.Military => [35, 34, 32],
            District.Industrial => [36, 35, 32],
            District.Waterfront => [33, 33, 34],
            District.OldTown => [34, 37, 32],
            _ => [37, 34, 32, 36],
        };

    /// <summary>Returns whether an outfit is one of the decay looks of round eleven.</summary>
    public static bool IsDecay(int outfit)
        => outfit >= Count && outfit < Total;

    /// <summary>Returns the skin of a decay look, or null for the other outfits: charred black, waterlogged blue grey, frost white, a sickly glowing green or the plain skin of a quarryman and a bride.</summary>
    public static Color? DecaySkin(int outfit)
        => outfit switch
        {
            32 => new Color(0.17f, 0.13f, 0.11f),
            33 => new Color(0.56f, 0.68f, 0.72f),
            34 => new Color(0.84f, 0.9f, 0.95f),
            35 => new Color(0.7f, 0.82f, 0.3f),
            _ => null,
        };

    /// <summary>How many cosmetic styles each variant of an ordinary zombie is drawn in; style 0 is the variant's own look.</summary>
    public static readonly int Styles = 3;

    private static readonly Color[] styleShirts =
    [
        new(0.72f, 0.7f, 0.62f), new(0.2f, 0.22f, 0.26f), new(0.66f, 0.2f, 0.18f), new(0.16f, 0.4f, 0.62f), new(0.74f, 0.56f, 0.2f), new(0.22f, 0.46f, 0.28f),
        new(0.58f, 0.36f, 0.56f), new(0.78f, 0.44f, 0.24f), new(0.42f, 0.6f, 0.68f), new(0.5f, 0.12f, 0.2f), new(0.34f, 0.4f, 0.2f), new(0.82f, 0.62f, 0.62f),
    ];

    private static readonly Color[] stylePants =
    [
        new(0.2f, 0.3f, 0.5f), new(0.14f, 0.14f, 0.16f), new(0.62f, 0.54f, 0.36f), new(0.36f, 0.24f, 0.18f), new(0.5f, 0.52f, 0.54f), new(0.24f, 0.32f, 0.22f), new(0.44f, 0.18f, 0.18f),
    ];

    private static readonly Color[] styleHair =
    [
        new(0.12f, 0.1f, 0.1f), new(0.34f, 0.22f, 0.12f), new(0.66f, 0.54f, 0.28f), new(0.64f, 0.64f, 0.62f), new(0.56f, 0.24f, 0.1f), new(0.22f, 0.18f, 0.16f),
    ];

    /// <summary>Returns the cosmetic style of a zombie from its id, which every peer has, so a crowd of one variant does not look cloned. Only the ordinary people (<see cref="Wears"/>) have more than one.</summary>
    public static int StyleOf(int id, ZombieKind kind)
        => Wears(kind) ? Mix(id, kind, 29) % Styles : 0;

    /// <summary>Gives a dressed zombie look another head of hair and, for ordinary clothes, other colors; the clothes of a district keep their cut and hue but are grimier or faded and may have lost their hat.</summary>
    public static FigureLook Restyle(FigureLook look, int outfit, int style)
    {
        if (style <= 0)
        {
            return look;
        }

        SeededRandom random = SeededRandom.From(look.Seed, outfit, style, 91);
        FigureLook styled = look with
        {
            Hair = IsDecay(outfit) ? look.Hair : styleHair[random.Int(0, styleHair.Length)],
            HairStyle = random.Int(0, 8),
            Female = outfit == 37 || (look.Kind != FigureKind.Brute && random.Chance(0.5f)),
            Seed = look.Seed + (style * 311),
            Torn = Math.Min(2, look.Torn + (random.Chance(0.5f) ? 1 : 0)),
        };
        if (outfit == 0)
        {
            return styled with
            {
                Shirt = styleShirts[random.Int(0, styleShirts.Length)],
                Pants = stylePants[random.Int(0, stylePants.Length)],
                Headwear = look.Kind != FigureKind.Brute && random.Chance(0.25f) ? random.Int(1, 3) : 0,
                Pack = random.Chance(0.2f) ? 1 : 0,
            };
        }

        Color wash = style == 1 ? new Color(0.24f, 0.18f, 0.13f) : new Color(0.7f, 0.68f, 0.62f);
        float amount = style == 1 ? 0.34f : 0.26f;
        // Scrubs came in several colors and the army drew from more than one store.
        (Color shirt, Color pants) = (outfit, style) switch
        {
            (1, 1) => (new Color(0.24f, 0.42f, 0.7f), new Color(0.2f, 0.36f, 0.62f)),
            (1, _) => (new Color(0.56f, 0.34f, 0.5f), new Color(0.5f, 0.3f, 0.44f)),
            (2, 1) => (new Color(0.62f, 0.52f, 0.34f), new Color(0.54f, 0.45f, 0.3f)),
            (2, _) => (new Color(0.26f, 0.32f, 0.3f), new Color(0.2f, 0.25f, 0.24f)),
            _ => (look.Shirt, look.Pants),
        };
        return styled with
        {
            Shirt = look.Shirt == look.Skin ? look.Shirt : shirt.Lerp(wash, amount),
            Pants = pants.Lerp(wash, amount * 0.7f),
            Headwear = random.Chance(0.5f) ? 0 : look.Headwear,
        };
    }

    private static int Mix(int variant, ZombieKind kind, int salt)
    {
        uint h = ((uint)variant * 2654435761u) ^ ((uint)(((int)kind * 7) + salt) * 2246822519u);
        h ^= h >> 15;
        h *= 2654435769u;
        h ^= h >> 13;
        return (int)(h % 100u);
    }

    /// <summary>Returns the body build of a zombie from its variant and kind (see <see cref="FigureLook.Build"/>): about two in five walkers, runners and crawlers are lanky, stout or broad, one in eight of the rest is hunched (not crawlers) and one in eight small, and the others keep the ordinary body. The same for every peer.</summary>
    public static int BuildOf(int variant, ZombieKind kind)
    {
        if (kind is not (ZombieKind.Walker or ZombieKind.Runner or ZombieKind.Crawler))
        {
            return 0;
        }

        int roll = Mix(variant, kind, 3);
        if (roll < 58)
        {
            // Hunched and small bodies come out of the ordinary share from a second hash, so the lanky, stout and broad zombies stay as they were.
            int extra = Mix(variant, kind, 19);
            return extra < 14 && kind != ZombieKind.Crawler ? 4 : extra is >= 14 and < 26 ? 5 : 0;
        }

        return roll < 72 ? 1 : roll < 86 ? 2 : 3;
    }

    /// <summary>Returns how torn the clothes of a zombie are from its variant and kind: half are as drawn, a third have extra rips and the rest are shredded.</summary>
    public static int TornOf(int variant, ZombieKind kind)
    {
        if (!Wears(kind))
        {
            return 0;
        }

        if (OutfitOf(variant) is 25 or 32)
        {
            return 2;
        }

        int roll = Mix(variant, kind, 11);
        return roll < 50 ? 0 : roll < 82 ? 1 : 2;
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
            15 => look with { Outfit = 15, Shirt = new Color(0.2f, 0.24f, 0.3f), Pants = new Color(0.12f, 0.14f, 0.18f), Vest = 27, Accessory = 0, Headwear = flavor == 0 ? 0 : 1, Lanyard = true },
            16 => look with { Outfit = 16, Shirt = new Color(0.5f, 0.34f, 0.2f), Pants = new Color(0.2f, 0.2f, 0.24f), Vest = 0, Accessory = 0, Headwear = flavor == 2 ? 0 : 1, Pack = 1 },
            17 => look with { Outfit = 17, Shirt = flavor == 0 ? new Color(0.5f, 0.2f, 0.46f) : new Color(0.24f, 0.46f, 0.56f), Pants = new Color(0.28f, 0.34f, 0.5f), Vest = 0, Accessory = 0, Headwear = flavor == 1 ? 2 : 0, Pack = 1 },
            18 => look with { Outfit = 18, Shirt = new Color(0.2f, 0.62f, 0.7f), Pants = new Color(0.1f, 0.1f, 0.12f), Vest = 0, Accessory = flavor == 0 ? 1 : 0, Headwear = 0, Helmet = 1 },
            19 => look with { Outfit = 19, Shirt = new Color(0.14f, 0.14f, 0.16f), Pants = new Color(0.16f, 0.16f, 0.18f), Vest = 39, Accessory = 0, Headwear = 0, Helmet = 3 },
            20 => look with { Outfit = 20, Shirt = new Color(0.9f, 0.9f, 0.92f), Pants = new Color(0.4f, 0.42f, 0.46f), Vest = 0, Accessory = flavor == 2 ? 0 : 6, Headwear = 0, Lanyard = true },
            21 => look with { Outfit = 21, Shirt = new Color(0.9f, 0.86f, 0.78f), Pants = new Color(0.3f, 0.26f, 0.22f), Vest = 36, Accessory = 0, Headwear = flavor == 1 ? 1 : 0 },
            22 => look with { Outfit = 22, Shirt = new Color(0.86f, 0.5f, 0.2f), Pants = new Color(0.4f, 0.36f, 0.26f), Vest = flavor == 0 ? 35 : 0, Accessory = 0, Headwear = flavor == 2 ? 0 : 1, Pack = 1 },
            23 => look with { Outfit = 23, Shirt = new Color(0.86f, 0.18f, 0.16f), Pants = new Color(0.86f, 0.2f, 0.16f), Vest = 0, Accessory = flavor == 0 ? 22 : 0, Headwear = 0 },
            24 => look with { Outfit = 24, Shirt = look.Skin, Pants = flavor == 0 ? new Color(0.2f, 0.5f, 0.8f) : flavor == 1 ? new Color(0.9f, 0.5f, 0.2f) : new Color(0.3f, 0.7f, 0.5f), Vest = 0, Accessory = flavor == 2 ? 1 : 0, Headwear = 0 },
            25 => look with { Outfit = 25, Shirt = new Color(0.42f, 0.38f, 0.32f), Pants = new Color(0.28f, 0.25f, 0.22f), Vest = flavor == 0 ? 37 : 0, Accessory = 0, Headwear = flavor == 1 ? 2 : 0 },
            26 => look with { Outfit = 26, Shirt = new Color(0.1f, 0.1f, 0.12f), Pants = new Color(0.1f, 0.1f, 0.12f), Vest = flavor == 2 ? 0 : 18, Accessory = 0, Headwear = 0 },
            27 => look with { Outfit = 27, Shirt = new Color(0.44f, 0.46f, 0.5f), Pants = new Color(0.22f, 0.24f, 0.3f), Vest = 14, Accessory = flavor == 2 ? 0 : 25, Headwear = 0 },
            28 => look with { Outfit = 28, Shirt = new Color(0.62f, 0.72f, 0.86f), Pants = new Color(0.66f, 0.74f, 0.88f), Vest = flavor == 0 ? 18 : 0, Accessory = 0, Headwear = 0 },
            29 => look with { Outfit = 29, Shirt = new Color(0.3f, 0.36f, 0.44f), Pants = new Color(0.34f, 0.28f, 0.2f), Vest = flavor == 1 ? 39 : 40, Accessory = flavor == 2 ? 0 : 20, Headwear = 0 },
            30 => look with { Outfit = 30, Shirt = new Color(0.56f, 0.5f, 0.34f), Pants = new Color(0.3f, 0.28f, 0.2f), Vest = 27, Accessory = flavor == 2 ? 0 : 17, Headwear = 0, Lanyard = true },
            31 => look with { Outfit = 31, Shirt = new Color(0.86f, 0.84f, 0.78f), Pants = new Color(0.2f, 0.2f, 0.24f), Vest = 38, Accessory = flavor == 1 ? 0 : 23, Headwear = 0 },
            32 => look with { Outfit = 32, Shirt = new Color(0.2f, 0.16f, 0.14f), Pants = new Color(0.14f, 0.12f, 0.11f), Vest = 0, Accessory = 0, Headwear = 0, Hair = new Color(0.1f, 0.08f, 0.08f) },
            33 => look with { Outfit = 33, Shirt = new Color(0.22f, 0.36f, 0.36f), Pants = new Color(0.2f, 0.28f, 0.3f), Vest = flavor == 0 ? 45 : 0, Accessory = flavor == 1 ? 29 : 0, Headwear = 0, Hair = new Color(0.16f, 0.3f, 0.2f) },
            34 => look with { Outfit = 34, Shirt = new Color(0.76f, 0.82f, 0.9f), Pants = new Color(0.46f, 0.52f, 0.62f), Vest = flavor == 2 ? 50 : 40, Accessory = flavor == 1 ? 21 : 27, Headwear = 0, Hair = new Color(0.86f, 0.9f, 0.95f) },
            35 => look with { Outfit = 35, Shirt = new Color(0.58f, 0.66f, 0.26f), Pants = new Color(0.5f, 0.58f, 0.22f), Vest = 30, Accessory = flavor == 2 ? 0 : 13, Headwear = 0, Hair = new Color(0.4f, 0.5f, 0.18f) },
            36 => look with { Outfit = 36, Shirt = new Color(0.4f, 0.36f, 0.3f), Pants = new Color(0.3f, 0.28f, 0.24f), Vest = flavor == 1 ? 44 : 8, Accessory = 2, Headwear = 0, Pack = 1 },
            37 => look with { Outfit = 37, Shirt = new Color(0.9f, 0.88f, 0.84f), Pants = new Color(0.86f, 0.84f, 0.8f), Vest = 49, Accessory = 18, Headwear = 0, Female = true },
            _ => look,
        };
    }
}
