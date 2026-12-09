namespace Markwardt.ZombieSurvival;

/// <summary>The look of one alley: the junk on each side, how the far end closes, the light beyond and the ground. Every combination of the choices has its own key.</summary>
internal readonly record struct AlleyStyle(int Left, int Right, int Far, int Tint, int Floor)
{
    public static readonly int Count = 4 * 4 * 4 * 4 * 3;

    private static readonly (int Glow, int Deep)[] tints =
    [
        (0xa8c0f0, 0x2c3e6a),
        (0xc8ccd0, 0x484e5a),
        (0xb4d4b0, 0x2c5238),
        (0xf0bcc0, 0x58304a),
    ];

    /// <summary>Gets a number below <see cref="Count"/> that identifies the style.</summary>
    public int Key => Left + (4 * (Right + (4 * (Far + (4 * (Tint + (4 * Floor)))))));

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
        int left = k % 4;
        k /= 4;
        int right = k % 4;
        k /= 4;
        int far = k % 4;
        k /= 4;
        int tint = k % 4;
        k /= 4;
        return new AlleyStyle(left, right, far, tint, k % 3);
    }
}
