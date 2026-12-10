namespace Markwardt.ZombieSurvival;

/// <summary>Draws the enemy survivors with the ordinary character figure art in their own gear: a dark jacket, maroon trousers and a maroon beanie, and for a leader a dark red jacket and cap under a fur collar and a spiked shoulder plate.</summary>
public static class HostileArt
{
    /// <summary>The number of different faces and builds.</summary>
    public static readonly int Variants = 6;

    private static readonly Color[] jackets = [new(0.17f, 0.17f, 0.2f), new(0.23f, 0.19f, 0.16f), new(0.13f, 0.17f, 0.15f)];

    private static readonly Color maroon = new(0.3f, 0.04f, 0.06f);

    /// <summary>Returns the look of a hostile of a rank and variant; with a district the band wears what its district has: bandanas and leather in Midtown, jackets and glasses Downtown, scrubs and hockey masks in the Medical District, military surplus, hi-vis workwear in the Industrial Zone, a pirate's bandana and waistcoat on the Waterfront and hooded coats in Old Town. The Suburbs and no district give the plain raider.</summary>
    public static FigureLook Look(HostileKind kind, int variant, District? district = null, int worn = 0)
    {
        HostileGang gang = HostileGangs.Of(variant);
        int plain = HostileGangs.Plain(variant);
        FigureLook look = Worn(district is { } d ? Gear(Styled(Look(kind, plain), d, kind), d, kind, plain) : Plain(kind, plain), kind, worn);
        return (gang == HostileGang.None ? look : Dressed(look, gang, kind)) with { Chief = kind == HostileKind.Leader };
    }

    // The gear of a gang goes over the look of the district: the same faces and builds, a different crew by its vest, hat and mask.
    private static FigureLook Dressed(FigureLook look, HostileGang gang, HostileKind kind)
    {
        bool leader = kind == HostileKind.Leader;
        return gang switch
        {
            HostileGang.Toll => look with { Vest = 8, Accessory = 2, Helmet = 0, Headwear = 0, Pack = 0, Pants = new Color(0.16f, 0.17f, 0.22f), Shirt = new Color(0.3f, 0.3f, 0.34f) },
            HostileGang.Poachers => look with { Vest = 1, Accessory = 4, Helmet = 0, Headwear = 0, Pack = 1, Pants = new Color(0.26f, 0.24f, 0.16f), Shirt = new Color(0.32f, 0.34f, 0.2f) },
            HostileGang.Burners => look with { Vest = 3, Accessory = 1, Helmet = 0, Headwear = 0, Pack = 2, Pants = new Color(0.12f, 0.12f, 0.14f), Shirt = new Color(0.14f, 0.13f, 0.13f) },
            HostileGang.Wardens => look with { Vest = 12, Accessory = 0, Helmet = 3, Headwear = 0, Pack = leader ? 2 : 0, Pants = new Color(0.62f, 0.64f, 0.66f), Shirt = new Color(0.78f, 0.8f, 0.82f) },
            HostileGang.Butchers => look with { Vest = 52, Accessory = leader ? 14 : 0, Helmet = leader ? 0 : 2, Headwear = 0, Pack = 0, Pants = new Color(0.2f, 0.18f, 0.18f), Shirt = new Color(0.8f, 0.77f, 0.7f) },
            HostileGang.Wreckers => look with { Vest = 53, Accessory = 0, Helmet = 16, Headwear = 0, Pack = leader ? 2 : 0, Pants = new Color(0.14f, 0.18f, 0.24f), Shirt = new Color(0.22f, 0.3f, 0.36f) },
            HostileGang.Convicts => look with { Vest = 54, Accessory = leader ? 4 : 0, Helmet = 0, Headwear = leader ? 0 : 2, Pack = 0, HairStyle = leader ? 8 : 0, Pants = new Color(0.86f, 0.42f, 0.1f), Shirt = new Color(0.86f, 0.42f, 0.1f) },
            HostileGang.Harvesters => look with { Vest = 55, Accessory = leader ? 7 : 0, Helmet = 17, Headwear = 0, Pack = 0, Pants = new Color(0.34f, 0.27f, 0.17f), Shirt = new Color(0.5f, 0.36f, 0.2f) },
            _ => look,
        };
    }

    /// <summary>Returns how threadbare the enemy looks once the player has freed some of its camps: 0 untouched, 1 after the first camp or two, 2 after three or more.</summary>
    public static int WearTier(int campsFreed)
        => campsFreed >= 3 ? 2 : campsFreed >= 1 ? 1 : 0;

    // Camps freed cost the enemy its stores: the packs go first, then the helmets and vests, and the clothes fade. A leader keeps its coat.
    private static FigureLook Worn(FigureLook look, HostileKind kind, int worn)
    {
        if (worn <= 0)
        {
            return look;
        }

        FigureLook thin = look with { Pack = 0, Shirt = look.Shirt.Shadowed(0.14f * worn) };
        return worn >= 2 && kind != HostileKind.Leader ? thin with { Helmet = 0, Vest = 0 } : thin;
    }

    private static FigureLook Styled(FigureLook look, District district, HostileKind kind)
    {
        bool leader = kind == HostileKind.Leader;
        FigureLook styled = district switch
        {
            District.Midtown => look with { Accessory = 4, Vest = 3 },
            District.Downtown => look with { Headwear = 2, Accessory = SurvivorLook.GlassesAccessory, Vest = 1 },
            District.Medical => look with { Shirt = new Color(0.2f, 0.55f, 0.55f), Pants = new Color(0.18f, 0.48f, 0.5f), Vest = 15, Helmet = leader ? 0 : 2, Headwear = 0 },
            District.Military => look with { Shirt = new Color(0.34f, 0.38f, 0.24f), Pants = new Color(0.3f, 0.34f, 0.22f), Vest = leader ? 4 : 2, Accessory = 3, Headwear = 0 },
            District.Industrial => look with { Pants = new Color(0.16f, 0.2f, 0.3f), Vest = 8, Accessory = 2, Headwear = 0 },
            District.Waterfront => look with { Shirt = new Color(0.86f, 0.84f, 0.76f), Pants = new Color(0.14f, 0.18f, 0.28f), Vest = 10, Accessory = 4, Headwear = 0 },
            District.OldTown => look with { Vest = 22, Accessory = 9, Headwear = 0 },
            _ => look,
        };
        return leader && district != District.Suburbs ? styled with { Pack = 2 } : styled;
    }

    // The seventh round: five more gear sets per district (vest, extra, mask, pack and the colors of the band), picked by the variant, so the faces of one band wear different kit. Variant 0 keeps the set above. A leader keeps its own vest and mask.
    private static readonly Dictionary<District, (Color Faction, (int Vest, int Accessory, int Helmet, int Pack)[] Sets)> gear = new()
    {
        [District.Midtown] = (new Color(0.5f, 0.1f, 0.1f), [(11, 4, 0, 0), (3, 4, 3, 0), (1, 0, 1, 1), (3, 9, 0, 0), (5, 4, 2, 0)]),
        [District.Downtown] = (new Color(0.2f, 0.2f, 0.26f), [(1, 6, 0, 0), (9, 6, 0, 0), (5, 10, 0, 2), (1, 6, 0, 1), (11, 6, 3, 0)]),
        [District.Medical] = (new Color(0.16f, 0.5f, 0.5f), [(15, 0, 2, 0), (12, 0, 2, 1), (15, 0, 1, 0), (12, 6, 0, 0), (9, 0, 2, 2)]),
        [District.Military] = (new Color(0.34f, 0.38f, 0.24f), [(2, 3, 0, 1), (4, 3, 3, 0), (2, 1, 0, 2), (4, 3, 1, 1), (6, 3, 3, 0)]),
        [District.Industrial] = (new Color(0.62f, 0.34f, 0.12f), [(8, 2, 0, 0), (8, 1, 0, 1), (10, 2, 1, 0), (8, 2, 0, 2), (1, 1, 3, 0)]),
        [District.Waterfront] = (new Color(0.22f, 0.32f, 0.5f), [(10, 4, 0, 0), (10, 6, 0, 1), (1, 4, 0, 0), (10, 0, 1, 2), (5, 4, 0, 0)]),
        [District.OldTown] = (new Color(0.36f, 0.26f, 0.18f), [(22, 9, 0, 0), (22, 9, 0, 1), (1, 9, 0, 2), (22, 4, 0, 0), (11, 9, 3, 0)]),
    };

    private static FigureLook Gear(FigureLook look, District district, HostileKind kind, int variant)
    {
        int set = Wrap(variant) - 1;
        if (set < 0 || !gear.TryGetValue(district, out (Color Faction, (int Vest, int Accessory, int Helmet, int Pack)[] Sets) entry))
        {
            return look;
        }

        (int vest, int accessory, int helmet, int pack) = entry.Sets[set % entry.Sets.Length];
        Color shirt = look.Shirt.Mixed(entry.Faction, 0.5f);
        shirt = set % 2 == 0 ? shirt.Lightened(0.05f * set) : shirt.Shadowed(0.06f * set);
        if (kind == HostileKind.Leader)
        {
            return look with { Accessory = accessory, Pack = Math.Max(look.Pack, pack) };
        }

        return look with { Vest = vest, Accessory = accessory, Helmet = helmet, Pack = pack, Shirt = shirt, Headwear = accessory == 0 && helmet == 0 ? 2 : 0 };
    }

    private static FigureLook Plain(HostileKind kind, int variant)
    {
        SeededRandom random = SeededRandom.From(variant, 61, (int)kind);
        bool leader = kind == HostileKind.Leader;
        return FigureLook.Survivor(
            leader ? new Color(0.36f, 0.08f, 0.08f) : jackets[Math.Abs(variant) % jackets.Length],
            leader ? new Color(0.14f, 0.12f, 0.12f) : maroon,
            random.Pick([0, 1, 4, 6]),
            SurvivorLook.HairColors[random.Int(0, SurvivorLook.HairColors.Length)],
            SurvivorLook.Skins[random.Int(0, SurvivorLook.Skins.Length)],
            kind != HostileKind.Leader && random.Chance(0.3f)) with
        {
            Headwear = leader ? 1 : 2,
            Seed = variant,
        };
    }

    /// <summary>Returns the animation frames of a hostile, with their weapon in hand.</summary>
    public static FigureFrames Frames(HostileKind kind, int variant)
        => ArtLibrary.Hostile(kind, variant);

    /// <summary>Paints the frames of a hostile to images without touching a texture, so it can run on a worker thread.</summary>
    public static FigureSheet.Painted Paint(HostileKind kind, int variant, District? district = null, int worn = 0)
    {
        int wrapped = Wrap(variant);
        int joined = HostileGangs.Join(wrapped, HostileGangs.Of(variant));
        string item = HostileStats.WeaponItem(kind, joined);
        WeaponStyle style = ItemCatalog.Get(item).Style;
        return FigureSheet.Paint(Look(kind, joined, district, worn), Enum.Parse<FigureWeapon>(style.ToString()), WeaponLooks.Of(item));
    }

    /// <summary>Returns what the swings of a hostile are painted from.</summary>
    public static GestureSource Gestures(HostileKind kind, int variant, District? district = null, int worn = 0)
    {
        int joined = HostileGangs.Join(Wrap(variant), HostileGangs.Of(variant));
        string item = HostileStats.WeaponItem(kind, joined);
        return new GestureSource(Key(kind, variant, district, worn), () => Look(kind, joined, district, worn), Enum.Parse<FigureWeapon>(ItemCatalog.Get(item).Style.ToString()), WeaponLooks.Of(item));
    }

    /// <summary>Returns the key the frames of a hostile are cached under.</summary>
    public static string Key(HostileKind kind, int variant, District? district = null, int worn = 0)
        => $"h{kind}:{Wrap(variant)}{(HostileGangs.Of(variant) == HostileGang.None ? string.Empty : $":g{(int)HostileGangs.Of(variant)}")}{(district is { } d && d != District.Suburbs ? $":{d}" : string.Empty)}{(worn > 0 ? $":w{worn}" : string.Empty)}";

    private static int Wrap(int variant)
        => variant < 0 ? ((variant % Variants) + Variants) % Variants : (HostileGangs.Plain(variant) % Variants);
}
