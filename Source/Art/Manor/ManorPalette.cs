namespace Markwardt.ZombieSurvival;

/// <summary>Shared colors of the manor art.</summary>
internal static class ManorPalette
{
    public static readonly Color Outline = Hex(0x1c1620);
    public static readonly Color OutlineWarm = Hex(0x2a1a16);

    public static readonly Color Stone = Hex(0x8c8579);
    public static readonly Color StoneLight = Hex(0xb3aa98);
    public static readonly Color StoneDark = Hex(0x5f5b60);
    public static readonly Color StoneDeep = Hex(0x3e3c4a);
    public static readonly Color Mortar = Hex(0x4b4752);

    public static readonly Color Brick = Hex(0x93503f);
    public static readonly Color BrickLight = Hex(0xb06a4d);
    public static readonly Color BrickDark = Hex(0x683431);
    public static readonly Color BrickMortar = Hex(0x7a6460);

    public static readonly Color Slate = Hex(0x48506a);
    public static readonly Color SlateLight = Hex(0x6a7490);
    public static readonly Color SlateDark = Hex(0x2d3248);
    public static readonly Color SlateDeep = Hex(0x1f2234);
    public static readonly Color Moss = Hex(0x56703f);

    public static readonly Color Wood = Hex(0x6b432a);
    public static readonly Color WoodLight = Hex(0x93633b);
    public static readonly Color WoodDark = Hex(0x43281c);
    public static readonly Color WoodDeep = Hex(0x2b1a15);

    public static readonly Color Plaster = Hex(0xc2b08c);
    public static readonly Color PlasterDark = Hex(0x9d8c70);

    public static readonly Color Iron = Hex(0x3b3b4a);
    public static readonly Color IronLight = Hex(0x6a6a7e);
    public static readonly Color IronDark = Hex(0x24242f);
    public static readonly Color IronDeepGap = Hex(0x17161e);

    public static readonly Color Brass = Hex(0xd0a24a);
    public static readonly Color BrassDark = Hex(0x8a6428);

    public static readonly Color Leaf = Hex(0x3c5a34);
    public static readonly Color LeafLight = Hex(0x6a8a48);
    public static readonly Color LeafDark = Hex(0x24382a);
    public static readonly Color Grass = Hex(0x4a6038);

    public static readonly Color Glow = Hex(0xffd978);
    public static readonly Color GlowWarm = Hex(0xf2a03c);
    public static readonly Color GlowDeep = Hex(0xb8602a);
    public static readonly Color GlowDim = Hex(0x7a3a26);

    public static readonly Color Fabric = Hex(0x6c2230);
    public static readonly Color FabricLight = Hex(0x92384a);
    public static readonly Color FabricDark = Hex(0x461622);

    public static Color Hex(int rgb)
        => new(((rgb >> 16) & 255) / 255f, ((rgb >> 8) & 255) / 255f, (rgb & 255) / 255f);

    /// <summary>Random tone variation: positive values brighten and warm, negative values darken and cool.</summary>
    public static Color Vary(Color color, RandomNumberGenerator random, float amount)
    {
        float value = (random.Randf() - 0.5f) * 2f * amount;
        return value >= 0f ? color.Highlighted(value) : color.Shadowed(-value);
    }

    public static RandomNumberGenerator Random(int seed)
        => new() { Seed = (ulong)seed };
}
