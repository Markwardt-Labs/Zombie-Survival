namespace Markwardt.ZombieSurvival;

/// <summary>The look of one alley: its wall material, the junk along each wall, what hangs overhead, how the far end closes, the light beyond and the ground. Every combination of the choices has its own key.</summary>
internal readonly record struct AlleyStyle(int Wall, int Left, int Right, int Header, int Far, int Tint, int Floor)
{
    public static readonly int Count = 5 * 4 * 4 * 4 * 4 * 4 * 3;

    private static readonly Color[][] tones =
    [
        BackdropPalette.BrickTones,
        [BackdropPalette.Hex(0x34282e), BackdropPalette.Hex(0x3a2c32), BackdropPalette.Hex(0x2e2429), BackdropPalette.Hex(0x40322e)],
        [BackdropPalette.Hex(0x5c5e66), BackdropPalette.Hex(0x52545c), BackdropPalette.Hex(0x666870), BackdropPalette.Hex(0x4a4c54)],
        [BackdropPalette.Hex(0x7a6a58), BackdropPalette.Hex(0x72624f), BackdropPalette.Hex(0x827260), BackdropPalette.Hex(0x6a5c4c)],
        [BackdropPalette.Hex(0x3e4c64), BackdropPalette.Hex(0x384560), BackdropPalette.Hex(0x46546c), BackdropPalette.Hex(0x344058)],
    ];

    private static readonly Color[] joints =
    [
        BackdropPalette.Mortar,
        BackdropPalette.Hex(0x1c171c),
        BackdropPalette.Hex(0x34353c),
        BackdropPalette.Hex(0x5a4c3e),
        BackdropPalette.Hex(0x222a3a),
    ];

    private static readonly (int Glow, int Deep)[] tints =
    [
        (0xa8c0f0, 0x2c3e6a),
        (0xc8ccd0, 0x484e5a),
        (0xb4d4b0, 0x2c5238),
        (0xf0bcc0, 0x58304a),
    ];

    /// <summary>Gets a number below <see cref="Count"/> that identifies the style.</summary>
    public int Key => Wall + (5 * (Left + (4 * (Right + (4 * (Header + (4 * (Far + (4 * (Tint + (4 * Floor)))))))))));

    /// <summary>Gets the brick, block or paint tones of the walls.</summary>
    public Color[] Tones => tones[Wall];

    /// <summary>Gets the color of the joints between bricks or blocks.</summary>
    public Color Joint => joints[Wall];

    /// <summary>Gets the daylight color beyond the far end.</summary>
    public Color Glow => BackdropPalette.Hex(tints[Tint].Glow);

    /// <summary>Gets the dark edge of the daylight beyond the far end.</summary>
    public Color GlowDeep => BackdropPalette.Hex(tints[Tint].Deep);

    /// <summary>Returns the style of an alley from any number, such as the id of its gate.</summary>
    public static AlleyStyle Of(int seed)
        => FromKey(FacadeCanvas.Hash(seed, 91, 17) % Count);

    /// <summary>Returns the style with the given key.</summary>
    public static AlleyStyle FromKey(int key)
    {
        int k = key;
        int wall = k % 5;
        k /= 5;
        int left = k % 4;
        k /= 4;
        int right = k % 4;
        k /= 4;
        int header = k % 4;
        k /= 4;
        int far = k % 4;
        k /= 4;
        int tint = k % 4;
        k /= 4;
        return new AlleyStyle(wall, left, right, header, far, tint, k % 3);
    }

    /// <summary>Picks a wall tone for a noise value.</summary>
    public Color Tone(float noise)
        => Tones[Math.Min(Tones.Length - 1, (int)(noise * Tones.Length))];
}
