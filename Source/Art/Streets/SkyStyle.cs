namespace Markwardt.ZombieSurvival;

/// <summary>The palette and features of one painted sky.</summary>
internal sealed record SkyStyle
{
    public required Color[] Bands { get; init; }

    public required Color[] Skyline { get; init; }

    public required Color Rim { get; init; }

    public int Stars { get; init; }

    public bool Moon { get; init; }

    public int SunX { get; init; }

    public int SunY { get; init; }

    public Color SunColor { get; init; } = Colors.White;

    public int Clouds { get; init; } = 10;

    public Color CloudLight { get; init; } = StreetPalette.Hex(0xf0a070);

    public float CloudLightAmount { get; init; } = 0.4f;

    public Color CloudShade { get; init; } = StreetPalette.Hex(0x2a1e44);

    public float CloudShadeAmount { get; init; } = 0.5f;

    /// <summary>Gets how solid the clouds are. At night they are a veil, so a cloud crossing the moon does not slice it with black bars.</summary>
    public float CloudAlpha { get; init; } = 1f;

    /// <summary>Gets whether the gradient is blended smoothly between bands instead of being dithered in steps; dawn and dusk are smooth.</summary>
    public bool Smooth { get; init; }

    /// <summary>Returns the style of a phase in a district: dawn and dusk take the district's palette (<see cref="SkyPalettes"/>), night and day are shared.</summary>
    public static SkyStyle For(SkyPhase phase, District district)
        => SkyPalettes.Apply(For(phase), phase, district);

    public static SkyStyle For(SkyPhase phase)
        => phase switch
        {
            SkyPhase.Night => new SkyStyle
            {
                Bands = Hexes(0x04050c, 0x070a16, 0x0a0e20, 0x0e142c, 0x131a36, 0x182040, 0x1d264a, 0x222c52, 0x283258, 0x2e3a60),
                Skyline = Hexes(0x1a2038, 0x10152a, 0x080b18),
                Rim = StreetPalette.Hex(0x5a6aa0),
                Stars = 90,
                Moon = true,
                Clouds = 6,
                CloudLight = StreetPalette.Hex(0x6a78b0),
                CloudLightAmount = 0.3f,
                CloudShade = StreetPalette.Hex(0x04050c),
                CloudShadeAmount = 0.4f,
                CloudAlpha = 0.55f,
            },
            SkyPhase.Dawn => new SkyStyle
            {
                Smooth = true,
                Bands = Hexes(0x26346a, 0x34447c, 0x4a5a8c, 0x6a6c9a, 0x8a7ca0, 0xb08aa0, 0xd0969a, 0xe8a894, 0xf4bc94, 0xfad0a0),
                Skyline = Hexes(0x7a6a8c, 0x5a4e74, 0x3a3258),
                Rim = StreetPalette.Hex(0xffc890),
                Stars = 14,
                SunX = 140,
                SunY = 128,
                SunColor = StreetPalette.Hex(0xffd890),
                CloudLight = StreetPalette.Hex(0xffc8a0),
                CloudLightAmount = 0.5f,
                CloudShade = StreetPalette.Hex(0x4a4478),
                CloudShadeAmount = 0.45f,
            },
            SkyPhase.Day => new SkyStyle
            {
                Bands = Hexes(0x3c78c8, 0x4686d2, 0x5694da, 0x66a2e0, 0x78b0e6, 0x8cbcea, 0x9ec8ee, 0xb0d2f0, 0xc2dcf2, 0xd2e6f4),
                Skyline = Hexes(0x92a8c8, 0x7a90b4, 0x62789c),
                Rim = StreetPalette.Hex(0xe8f0ff),
                SunX = 470,
                SunY = 36,
                SunColor = StreetPalette.Hex(0xfff0b0),
                Clouds = 12,
                CloudLight = StreetPalette.Hex(0xffffff),
                CloudLightAmount = 0.75f,
                CloudShade = StreetPalette.Hex(0x7a96c0),
                CloudShadeAmount = 0.35f,
            },
            _ => new SkyStyle
            {
                Smooth = true,
                Bands = Hexes(0x120f2c, 0x1c1740, 0x2c1f54, 0x442a64, 0x62306a, 0x8a3a68, 0xb04a62, 0xd06a52, 0xe8884a, 0xf0a85a),
                Skyline = Hexes(0x5e3458, 0x3a2446, 0x1e1828),
                Rim = StreetPalette.Hex(0xf0905a),
                Stars = 22,
                SunX = 520,
                SunY = 140,
                SunColor = StreetPalette.Hex(0xffb060),
            },
        };

    private static Color[] Hexes(params int[] values)
        => values.Select(StreetPalette.Hex).ToArray();
}
