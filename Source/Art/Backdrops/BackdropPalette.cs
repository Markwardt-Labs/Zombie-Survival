namespace Markwardt.ZombieSurvival;

/// <summary>Five tones of one material, from the deepest shadow to a glint, lit from the upper left.</summary>
internal readonly record struct BackdropRamp(Color Deep, Color Dark, Color Mid, Color Light, Color Glint)
{
    public static BackdropRamp Of(Color mid)
        => new(mid.Shadowed(0.55f), mid.Shadowed(0.3f), mid, mid.Highlighted(0.2f), mid.Highlighted(0.42f));

    public static BackdropRamp Hex(int rgb)
        => Of(BackdropPalette.Hex(rgb));
}

/// <summary>Colors and seeded random helpers shared by the backdrop painters: a muted city at dusk.</summary>
internal static class BackdropPalette
{
    public static readonly Color Ink = Hex(0x1c1620);
    public static readonly Color InkWarm = Hex(0x2a1a16);
    public static readonly Color Mortar = Hex(0x2a2430);
    public static readonly Color Asphalt = Hex(0x2b2b33);
    public static readonly Color Soot = Hex(0x1e1c22);
    public static readonly Color Rubber = Hex(0x23232a);

    public static readonly BackdropRamp Iron = BackdropRamp.Hex(0x4a4c5a);
    public static readonly BackdropRamp IronDark = BackdropRamp.Hex(0x303240);
    public static readonly BackdropRamp Steel = BackdropRamp.Hex(0x7a8090);
    public static readonly BackdropRamp Rust = BackdropRamp.Hex(0x8a4a2c);
    public static readonly BackdropRamp Wood = BackdropRamp.Hex(0x7a5436);
    public static readonly BackdropRamp WoodGrey = BackdropRamp.Hex(0x76695c);
    public static readonly BackdropRamp WoodDark = BackdropRamp.Hex(0x4c3526);
    public static readonly BackdropRamp Concrete = BackdropRamp.Hex(0x7a7a82);
    public static readonly BackdropRamp ConcreteDark = BackdropRamp.Hex(0x5a5a64);
    public static readonly BackdropRamp BrickFace = BackdropRamp.Hex(0x8a4c3e);
    public static readonly BackdropRamp Plaster = BackdropRamp.Hex(0x5a5262);
    public static readonly BackdropRamp PlasterDark = BackdropRamp.Hex(0x433d4e);
    public static readonly BackdropRamp Green = BackdropRamp.Hex(0x3e5e50);
    public static readonly BackdropRamp Hazard = BackdropRamp.Hex(0xd8aa2c);

    // Former lamp tones, now dull non-emissive greys: the city has no power.
    public static readonly Color Glow = Hex(0x7a7468);
    public static readonly Color GlowWarm = Hex(0x5e5650);
    public static readonly Color GlowDeep = Hex(0x3e3640);
    public static readonly Color RedLight = Hex(0xc03a34);
    public static readonly Color GreenLight = Hex(0x4adc7a);
    public static readonly Color Moon = Hex(0x8aa0d0);
    public static readonly Color GlassDark = Hex(0x161b2a);
    public static readonly Color GlassDeep = Hex(0x0e111c);

    public static readonly Color[] BrickTones = [Hex(0x4a3a44), Hex(0x54424a), Hex(0x42343e), Hex(0x5a463e), Hex(0x403842), Hex(0x4e3c46)];

    public static Color Hex(int rgb)
        => new(((rgb >> 16) & 255) / 255f, ((rgb >> 8) & 255) / 255f, (rgb & 255) / 255f);

    public static RandomNumberGenerator Random(int seed, int salt)
    {
        ulong mixed = ((ulong)(uint)seed * 0x9E3779B97F4A7C15UL) ^ ((ulong)(uint)(salt + 1) * 0xC2B2AE3D27D4EB4FUL);
        mixed ^= mixed >> 29;
        mixed *= 0xBF58476D1CE4E5B9UL;
        mixed ^= mixed >> 32;
        RandomNumberGenerator random = new() { Seed = mixed };
        random.Randi();
        random.Randi();
        return random;
    }

    /// <summary>A repeatable 0..1 value for a cell, independent of any random stream.</summary>
    public static float Noise(int x, int y, int salt)
    {
        uint h = (uint)((x * 374761393) + (y * 668265263) + (salt * 1274126177));
        h = (h ^ (h >> 13)) * 1274126177u;
        h ^= h >> 16;
        return (h & 0xFFFF) / 65535f;
    }

    public static T Pick<T>(RandomNumberGenerator random, T[] items)
        => items[random.RandiRange(0, items.Length - 1)];
}
