namespace Markwardt.ZombieSurvival;

/// <summary>Paints the stall of the wandering trader: a striped awning on two poles over a shelf of goods, a counter drawn in front of the trader and a big backpack leaning at the side.</summary>
internal static class TraderArt
{
    /// <summary>The width of the stall image.</summary>
    public static readonly int StallWidth = 104;

    /// <summary>The height of the stall image.</summary>
    public static readonly int StallHeight = 70;

    /// <summary>The width of the counter image.</summary>
    public static readonly int CounterWidth = 64;

    /// <summary>The height of the counter image.</summary>
    public static readonly int CounterHeight = 16;

    private static readonly Dictionary<string, Texture2D> cache = [];

    /// <summary>Returns the back of the stall: poles, awning, shelf and backpack. Its foot is the middle of the bottom row.</summary>
    public static Texture2D Stall()
    {
        if (!cache.TryGetValue("stall", out Texture2D? texture))
        {
            texture = PaintStall().ToTexture();
            cache["stall"] = texture;
        }

        return texture;
    }

    /// <summary>Returns the goods tied up to leave: two roped sacks, a rolled awning cloth and a strapped crate. Its foot is the bottom row.</summary>
    public static Texture2D Bundles()
    {
        if (!cache.TryGetValue("bundles", out Texture2D? texture))
        {
            texture = PaintBundles().ToTexture();
            cache["bundles"] = texture;
        }

        return texture;
    }

    /// <summary>Paints the tied up goods.</summary>
    public static PixelCanvas PaintBundles()
    {
        PixelCanvas c = new(44, 24);
        Color edge = new(0.1f, 0.08f, 0.07f);
        Color sack = new(0.68f, 0.56f, 0.34f);
        Color rope = new(0.36f, 0.22f, 0.1f);
        Color cloth = new(0.69f, 0.23f, 0.18f);
        Color wood = new(0.5f, 0.34f, 0.2f);
        c.Ellipse(1, 18, 42, 6, new Color(0f, 0f, 0f, 0.28f));

        // The strapped crate with the rolled awning laid over it.
        c.Rect(18, 9, 24, 13, edge);
        c.Rect(19, 10, 22, 11, wood);
        c.Rect(19, 15, 22, 1, wood.Shadowed(0.3f));
        c.Rect(23, 10, 2, 11, rope);
        c.Rect(35, 10, 2, 11, rope);
        c.Rect(16, 3, 28, 8, edge);
        c.Rect(17, 4, 26, 6, cloth);
        for (int x = 21; x < 42; x += 7)
        {
            c.Rect(x, 4, 3, 6, new Color(0.88f, 0.82f, 0.66f));
        }

        c.Rect(26, 3, 1, 8, rope);
        c.Rect(37, 3, 1, 8, rope);

        // Two sacks with their necks tied.
        foreach ((int x, int y, int w, int h) in new[] { (1, 9, 13, 14), (11, 13, 12, 11) })
        {
            c.Ellipse(x, y, w, h, edge);
            c.Ellipse(x + 1, y + 1, w - 2, h - 2, sack);
            c.Rect(x + (w / 2) - 2, y - 3, 4, 4, edge);
            c.Rect(x + (w / 2) - 1, y - 2, 2, 3, sack);
            c.Rect(x + (w / 2) - 2, y, 4, 1, rope);
            c.Rect(x + 3, y + 4, 2, 4, sack.Lightened(0.25f));
        }

        return c;
    }

    /// <summary>Returns the counter that is drawn in front of the trader.</summary>
    public static Texture2D Counter()
    {
        if (!cache.TryGetValue("counter", out Texture2D? texture))
        {
            texture = PaintCounter().ToTexture();
            cache["counter"] = texture;
        }

        return texture;
    }

    /// <summary>Paints the back of the stall.</summary>
    public static PixelCanvas PaintStall()
    {
        PixelCanvas c = new(StallWidth, StallHeight);
        StreetRamp wood = StreetRamp.Hex(0x7a5634);
        StreetRamp red = StreetRamp.Hex(0xb03a2e);
        StreetRamp cream = StreetRamp.Hex(0xe0d2a8);
        int left = 16;
        int right = 74;
        c.Rect(left, 14, 3, StallHeight - 16, wood.Mid);
        c.Rect(left, 14, 1, StallHeight - 16, wood.Light);
        c.Rect(right, 14, 3, StallHeight - 16, wood.Mid);
        c.Rect(right + 2, 14, 1, StallHeight - 16, wood.Dark);
        c.Rect(left + 3, 36, right - left - 3, 2, wood.Dark);
        c.Rect(left + 3, 37, right - left - 3, 1, wood.Deep);
        for (int x = left + 4; x < right - 6; x += 9)
        {
            Goods(c, x, 28, x / 9);
        }

        for (int x = left - 6; x < right + 9; x++)
        {
            bool stripe = ((x - left + 6) / 6) % 2 == 0;
            StreetRamp band = stripe ? red : cream;
            int top = 6 + (Math.Abs(x - 50) / 12);
            c.Rect(x, top, 1, 8, band.Mid);
            c.Set(x, top, band.Light);
            int scallop = ((x - left + 6) % 6) switch { 0 or 5 => 1, 1 or 4 => 2, _ => 3 };
            c.Rect(x, top + 8, 1, scallop, band.Mid);
            c.Set(x, top + 7 + scallop, band.Dark);
        }

        c.Rect(left - 6, 5, right - left + 15, 1, wood.Deep);
        Lantern(c, right - 4, 26);
        Backpack(c, 84, StallHeight - 2);
        c.Outline(StreetPalette.OutlineWarm);
        return c;
    }

    /// <summary>Paints the counter that hides the lower body of the trader.</summary>
    public static PixelCanvas PaintCounter()
    {
        PixelCanvas c = new(CounterWidth, CounterHeight);
        StreetRamp wood = StreetRamp.Hex(0x8a6038);
        StreetRamp cloth = StreetRamp.Hex(0xb03a2e);
        c.Rect(2, 4, CounterWidth - 4, CounterHeight - 4, wood.Mid);
        c.Rect(2, 4, CounterWidth - 4, 1, wood.Light);
        c.Rect(2, CounterHeight - 2, CounterWidth - 4, 2, wood.Dark);
        for (int x = 8; x < CounterWidth - 6; x += 14)
        {
            c.Rect(x, 6, 1, CounterHeight - 8, wood.Dark);
        }

        c.Rect(4, 4, CounterWidth - 8, 3, cloth.Mid);
        for (int x = 4; x < CounterWidth - 4; x += 4)
        {
            c.Rect(x, 7, 2, 2, cloth.Dark);
        }

        Goods(c, 8, 3, 1);
        Goods(c, 44, 3, 2);
        c.Rect(26, 2, 8, 3, StreetPalette.Hex(0xc8b890));
        c.Rect(26, 2, 8, 1, StreetPalette.Hex(0xe8dcb4));
        c.Outline(StreetPalette.OutlineWarm);
        return c;
    }

    private static void Goods(PixelCanvas c, int x, int y, int variant)
    {
        StreetRamp tin = StreetRamp.Hex(variant % 2 == 0 ? 0xd8a93a : 0x5a8aa8);
        StreetRamp glass = StreetRamp.Hex(0x7fb08a);
        c.Rect(x, y - 5, 5, 6, tin.Mid);
        c.Rect(x, y - 5, 5, 1, tin.Light);
        c.Rect(x + 1, y - 3, 3, 1, tin.Deep);
        c.Rect(x + 7, y - 7, 3, 8, glass.Mid);
        c.Rect(x + 8, y - 9, 1, 2, glass.Dark);
        c.Set(x + 7, y - 6, glass.Glint);
        c.Rect(x + 12, y - 4, 4, 5, StreetPalette.Hex(0xb8a070));
        c.Rect(x + 12, y - 4, 4, 1, StreetPalette.Hex(0xd8c898));
    }

    private static void Lantern(PixelCanvas c, int x, int y)
    {
        c.Rect(x, 14, 1, y - 14, StreetPalette.Hex(0x3a3034));
        c.Rect(x - 2, y, 5, 6, StreetPalette.Hex(0x3a3034));
        c.Rect(x - 1, y + 1, 3, 4, StreetPalette.Hex(0xffc860));
        c.Set(x, y + 2, StreetPalette.Hex(0xfff0b0));
    }

    private static void Backpack(PixelCanvas c, int x, int bottom)
    {
        StreetRamp canvas = StreetRamp.Hex(0x6a7a48);
        StreetRamp strap = StreetRamp.Hex(0x4a3a2a);
        StreetRamp roll = StreetRamp.Hex(0x7a8a98);
        c.Rect(x, bottom - 28, 18, 28, canvas.Mid);
        c.Rect(x, bottom - 28, 18, 3, canvas.Light);
        c.Rect(x, bottom - 3, 18, 3, canvas.Dark);
        c.Rect(x + 15, bottom - 26, 3, 24, canvas.Dark);
        c.Rect(x + 2, bottom - 19, 14, 11, canvas.Dark);
        c.Rect(x + 3, bottom - 18, 12, 9, canvas.Mid);
        c.Rect(x + 3, bottom - 18, 12, 1, canvas.Light);
        c.Rect(x + 8, bottom - 13, 2, 3, StreetPalette.Hex(0xc8b890));
        c.Rect(x + 3, bottom - 24, 1, 14, strap.Mid);
        c.Rect(x + 14, bottom - 24, 1, 14, strap.Mid);
        c.Rect(x - 1, bottom - 35, 20, 8, roll.Mid);
        c.Rect(x - 1, bottom - 35, 20, 2, roll.Light);
        c.Rect(x - 1, bottom - 29, 20, 2, roll.Dark);
        c.Rect(x + 4, bottom - 35, 1, 8, strap.Dark);
        c.Rect(x + 13, bottom - 35, 1, 8, strap.Dark);
        c.Rect(x + 16, bottom - 12, 4, 5, StreetPalette.Hex(0x9a9aa4));
        c.Rect(x + 16, bottom - 12, 4, 1, StreetPalette.Hex(0xc8c8d0));
    }
}
