namespace Markwardt.ZombieSurvival;

/// <summary>Draws the enemy survivors with the ordinary character figure art in their own gear: a dark jacket, maroon trousers and a maroon beanie, and for a leader a dark red jacket and cap.</summary>
public static class HostileArt
{
    /// <summary>The number of different faces and builds.</summary>
    public static readonly int Variants = 6;

    private static readonly Color[] jackets = [new(0.17f, 0.17f, 0.2f), new(0.23f, 0.19f, 0.16f), new(0.13f, 0.17f, 0.15f)];

    private static readonly Color maroon = new(0.3f, 0.04f, 0.06f);

    /// <summary>Returns the look of a hostile of a rank and variant; with a district the band wears what its district has: bandanas and leather in Midtown, jackets and glasses Downtown, scrubs and hockey masks in the Medical District, military surplus, hi-vis workwear in the Industrial Zone, a pirate's bandana and waistcoat on the Waterfront and hooded coats in Old Town. The Suburbs and no district give the plain raider.</summary>
    public static FigureLook Look(HostileKind kind, int variant, District? district = null)
        => district is { } d ? Styled(Look(kind, variant), d, kind) : Plain(kind, variant);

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
    public static FigureSheet.Painted Paint(HostileKind kind, int variant, District? district = null)
    {
        int wrapped = Wrap(variant);
        WeaponStyle style = ItemCatalog.Get(HostileStats.WeaponItem(kind, wrapped)).Style;
        return FigureSheet.Paint(Look(kind, wrapped, district), Enum.Parse<FigureWeapon>(style.ToString()));
    }

    /// <summary>Returns the key the frames of a hostile are cached under.</summary>
    public static string Key(HostileKind kind, int variant, District? district = null)
        => $"h{kind}:{Wrap(variant)}{(district is { } d && d != District.Suburbs ? $":{d}" : string.Empty)}";

    private static int Wrap(int variant)
        => ((variant % Variants) + Variants) % Variants;
}
