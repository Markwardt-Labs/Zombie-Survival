namespace Markwardt.ZombieSurvival;

/// <summary>Muted dusk palettes for the facade parts.</summary>
internal static class FacadeColors
{
    private static readonly string[] walls =
    [
        "b8aa8a", "8e9c7c", "7c93a6", "b09a52", "9c6858", "8d8b9c", "6f958f", "b99a98", "8a6c54", "b09b78",
        "75808c", "a5a56c", "c4a283", "aeb0a4", "8a8094", "a8806a",
    ];

    private static readonly string[] bricks = ["8e4e3e", "7a4638", "9a5c44", "a8764e", "6a4034", "8a5a52", "b0956a", "5e4a4a"];

    private static readonly string[] roofs = ["4c5160", "8a4338", "4f6b55", "5e4636", "6a6a70", "9a5a3c", "57687a", "3f4452", "7a5d3a"];

    private static readonly string[] doors = ["8a3a36", "3f6a58", "3a5578", "6a4a32", "b08a3a", "35363f", "7a5a8a", "a05a30"];

    private static readonly string[] trims = ["d6ccb4", "e0dccc", "b8b4a4", "54463c", "3c4452", "c8c0a0", "8a7e6c"];

    private static readonly (string, string)[] awnings =
    [
        ("a8443c", "d8ccb0"), ("3f6a58", "d8ccb0"), ("3a5578", "d8ccb0"), ("b8963c", "e0d8bc"), ("6a4a8a", "cfc4b0"), ("b8683c", "d8ccb0"), ("44424a", "b8b4a4"),
    ];

    public static readonly Color GlassDark = new(0.1f, 0.12f, 0.17f);

    public static readonly Color GlassDeep = new(0.07f, 0.08f, 0.12f);

    public static readonly Color Sky = new(0.36f, 0.43f, 0.54f);

    public static readonly Color SkyLight = new(0.52f, 0.6f, 0.7f);

    public static readonly Color Warm = new(0.96f, 0.78f, 0.38f);

    public static readonly Color WarmDeep = new(0.78f, 0.5f, 0.24f);

    public static readonly Color Metal = new(0.5f, 0.54f, 0.58f);

    public static Color Wall(FacadeContext f)
        => Jitter(f, Color.FromHtml(f.Pick(walls)));

    public static Color Brick(FacadeContext f)
        => Jitter(f, Color.FromHtml(f.Pick(bricks)));

    public static Color Roof(FacadeContext f)
        => Jitter(f, Color.FromHtml(f.Pick(roofs)));

    public static Color Door(FacadeContext f)
        => Jitter(f, Color.FromHtml(f.Pick(doors)));

    public static Color Trim(FacadeContext f)
        => Jitter(f, Color.FromHtml(f.Pick(trims)));

    public static (Color A, Color B) Awning(FacadeContext f)
    {
        (string a, string b) = f.Pick(awnings);
        return (Jitter(f, Color.FromHtml(a)), Color.FromHtml(b));
    }

    public static Color Wood(FacadeContext f)
        => Jitter(f, Color.FromHtml(f.Pick("7a5a40", "6a4c38", "8a6a48", "5e4636")));

    public static Color Neon(FacadeContext f)
        => Color.FromHtml(f.Pick("ff5a6a", "5ad8ff", "ffb040", "7aff9a", "ff70d0", "b080ff"));

    private static Color Jitter(FacadeContext f, Color color)
    {
        float dv = f.Float(-0.04f, 0.04f);
        Color c = new(color.R + dv, color.G + dv + f.Float(-0.015f, 0.015f), color.B + dv + f.Float(-0.015f, 0.015f));
        return c.Mixed(new Color(0.5f, 0.5f, 0.6f), 0.06f);
    }
}
