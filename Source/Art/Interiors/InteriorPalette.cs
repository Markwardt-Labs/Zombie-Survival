namespace Markwardt.ZombieSurvival;

/// <summary>Colors and seeded color choices shared by the interior art.</summary>
internal static class InteriorPalette
{
    public static readonly Color Outline = Hex(0x231b27);
    public static readonly Color Dust = Hex(0xb5ab98);
    public static readonly Color Stain = Hex(0x3a2a24);
    public static readonly Color Blood = Hex(0x6a1f24);

    public static readonly InteriorMat Steel = InteriorMat.Hex(0x7f8996);
    public static readonly InteriorMat DarkSteel = InteriorMat.Hex(0x4c525e);
    public static readonly InteriorMat Enamel = InteriorMat.Hex(0xc4c6c0);
    public static readonly InteriorMat Plastic = InteriorMat.Hex(0x3b3e48);
    public static readonly InteriorMat Brass = InteriorMat.Hex(0xb48d45);
    public static readonly InteriorMat Glass = InteriorMat.Hex(0x7da0b0);
    public static readonly InteriorMat Concrete = InteriorMat.Hex(0x8a8a8c);
    public static readonly InteriorMat Cardboard = InteriorMat.Hex(0xa0804f);
    public static readonly InteriorMat Rubber = InteriorMat.Hex(0x2d2d34);
    public static readonly InteriorMat Leaf = InteriorMat.Hex(0x4f7140);

    public static readonly Color[] WoodColors =
    [
        Hex(0x8a6240), Hex(0x5f4030), Hex(0xa2804f), Hex(0x76412f), Hex(0x6d5a40), Hex(0x9a7a58),
    ];

    public static readonly Color[] FabricColors =
    [
        Hex(0x4f6f78), Hex(0x76404a), Hex(0x6b6d45), Hex(0x9a8042), Hex(0x434e72), Hex(0x77777e), Hex(0x8a6a4a), Hex(0x55704f), Hex(0x6c4f72),
    ];

    public static readonly Color[] PaintColors =
    [
        Hex(0x9aa7a0), Hex(0xb5a98a), Hex(0x8d9bb0), Hex(0xaa8c86), Hex(0x9bb095), Hex(0xb8b09c), Hex(0x8f8aa6),
    ];

    public static readonly Color[] BookColors =
    [
        Hex(0x8a3434), Hex(0x3a5a8a), Hex(0x4f7a4a), Hex(0xb89a48), Hex(0x6a4a7a), Hex(0x2f4a52), Hex(0xa8683a), Hex(0xc4b896), Hex(0x6a2a3a),
    ];

    public static readonly Color[] LabelColors =
    [
        Hex(0xb8483a), Hex(0xd0a83c), Hex(0x4a78b0), Hex(0x5a9a5a), Hex(0xe0d8c0), Hex(0xc07a38), Hex(0x8a5aa8),
    ];

    public static Color Hex(int rgb)
        => new(((rgb >> 16) & 255) / 255f, ((rgb >> 8) & 255) / 255f, (rgb & 255) / 255f);

    public static RandomNumberGenerator Random(int seed, int salt = 0)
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

    public static T Pick<T>(RandomNumberGenerator random, T[] items)
        => items[random.RandiRange(0, items.Length - 1)];

    public static InteriorMat WoodMat(RandomNumberGenerator random)
        => InteriorMat.From(Vary(Pick(random, WoodColors), random, 0.05f));

    public static InteriorMat FabricMat(RandomNumberGenerator random)
        => InteriorMat.From(Vary(Pick(random, FabricColors), random, 0.05f));

    public static Color Vary(Color color, RandomNumberGenerator random, float amount)
    {
        float shift = random.RandfRange(-amount, amount);
        return shift >= 0f ? color.Highlighted(shift) : color.Shadowed(-shift);
    }
}
