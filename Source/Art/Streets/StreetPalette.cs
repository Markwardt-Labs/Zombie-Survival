namespace Markwardt.ZombieSurvival;

/// <summary>Shared colors of the street art: a muted, cool toned city at dusk.</summary>
internal static class StreetPalette
{
    public static readonly Color Outline = Hex(0x1c1620);
    public static readonly Color OutlineWarm = Hex(0x2a1a16);
    public static readonly Color OutlineLeaf = Hex(0x16201a);

    public static readonly StreetRamp Iron = StreetRamp.Hex(0x4a4c5a);
    public static readonly StreetRamp IronDark = StreetRamp.Hex(0x303240);
    public static readonly StreetRamp Steel = StreetRamp.Hex(0x7a8090);
    public static readonly StreetRamp Rust = StreetRamp.Hex(0x8a4a2c);
    public static readonly StreetRamp RustDeep = StreetRamp.Hex(0x5a3224);
    public static readonly StreetRamp Wood = StreetRamp.Hex(0x7a5436);
    public static readonly StreetRamp WoodGrey = StreetRamp.Hex(0x76695c);
    public static readonly StreetRamp WoodDark = StreetRamp.Hex(0x4c3526);
    public static readonly StreetRamp Concrete = StreetRamp.Hex(0x8a8a90);
    public static readonly StreetRamp Brick = StreetRamp.Hex(0x8a4c3e);
    public static readonly StreetRamp Leaf = StreetRamp.Hex(0x4c6a3a);
    public static readonly StreetRamp LeafOlive = StreetRamp.Hex(0x7a7a3a);
    public static readonly StreetRamp LeafAutumn = StreetRamp.Hex(0xa8683a);
    public static readonly StreetRamp Bark = StreetRamp.Hex(0x7a4f32);
    public static readonly StreetRamp BarkDead = StreetRamp.Hex(0x5a4a4c);
    public static readonly StreetRamp Rubber = StreetRamp.Hex(0x2a2a32);
    public static readonly StreetRamp Glass = StreetRamp.Hex(0x4e6074);
    public static readonly StreetRamp Cloth = StreetRamp.Hex(0x8a7a5e);

    // Former lamp tones, now dull non-emissive greys: the city has no power.
    public static readonly Color Glow = Hex(0x7a7468);
    public static readonly Color GlowWarm = Hex(0x5e5650);
    public static readonly Color GlowDeep = Hex(0x3e3640);
    public static readonly Color RedLight = Hex(0xc03a34);
    public static readonly Color Soot = Hex(0x1e1c22);
    public static readonly Color Blood = Hex(0x7a1c22);

    public static readonly Color[] CarPaints =
    [
        Hex(0x8a3434), Hex(0x3a5882), Hex(0x3e6e66), Hex(0xb28e3e), Hex(0xb4b4ac), Hex(0x6c7078), Hex(0x486a40), Hex(0x34303e),
    ];

    public static Color Hex(int rgb)
        => new(((rgb >> 16) & 255) / 255f, ((rgb >> 8) & 255) / 255f, (rgb & 255) / 255f);

    public static RandomNumberGenerator Random(int seed)
        => new() { Seed = (ulong)seed };
}
