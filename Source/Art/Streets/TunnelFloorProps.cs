namespace Markwardt.ZombieSurvival;

/// <summary>Painters of the things that stand on the floor of each kind of tunnel: stone coffins, candle shrines and bone carts in the catacombs, pumps and drifting rubbish in the sewers, and abandoned luggage on the subway platforms.</summary>
internal static class TunnelFloorProps
{
    /// <summary>Maps prop ids to their painters.</summary>
    public static readonly Dictionary<string, Action<PixelCanvas, RandomNumberGenerator, int>> Painters = new()
    {
        ["tomb_sarcophagus"] = Sarcophagus,
        ["candle_shrine"] = Shrine,
        ["bone_cart"] = BoneCart,
        ["sluice_pump"] = Pump,
        ["drift_junk"] = Drift,
        ["platform_luggage"] = Luggage,
    };

    private static readonly StreetRamp stone = StreetRamp.Hex(0x8a8070);

    private static readonly StreetRamp bone = StreetRamp.Hex(0xb8ac8c);

    private static int Ground(PixelCanvas c)
        => c.Height - 2;

    private static void Candle(PixelCanvas c, int x, int foot, int height)
    {
        c.Rect(x, foot - height, 2, height, StreetPalette.Hex(0xd8d0b8));
        c.Set(x, foot - height - 2, StreetPalette.Hex(0xf0a838));
        c.Set(x, foot - height - 1, StreetPalette.Hex(0xfff0a0));
    }

    private static void Skull(PixelCanvas c, int x, int y)
    {
        c.Ellipse(x, y, 9, 7, bone.Mid);
        c.Rect(x + 2, y + 6, 5, 2, bone.Dark);
        c.Rect(x + 2, y + 3, 2, 2, StreetPalette.Soot);
        c.Rect(x + 5, y + 3, 2, 2, StreetPalette.Soot);
        c.Rect(x + 3, y + 1, 3, 1, bone.Light);
    }

    private static void Sarcophagus(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = Ground(c);
        int w = c.Width;
        StreetPaint.Slab(c, 4, gy - 4, w - 8, 5, stone);
        StreetPaint.Slab(c, 7, gy - 18, w - 14, 15, stone);
        for (int x = 12; x < w - 18; x += 14)
        {
            c.Frame(x, gy - 15, 10, 9, stone.Deep);
            c.Rect(x + 4, gy - 13, 2, 5, stone.Dark);
        }

        if (seed % 3 == 0)
        {
            // The lid has been levered off and lies against it.
            c.Rect(9, gy - 21, w - 18, 4, StreetPalette.Hex(0x14110f));
            c.Polygon([new(w - 40, gy - 22), new(w - 4, gy - 8), new(w - 8, gy - 2), new(w - 44, gy - 17)], stone.Mid);
            c.Line(w - 40, gy - 22, w - 4, gy - 8, stone.Light);
            Skull(c, 16, gy - 26);
        }
        else
        {
            // A sleeper carved on the lid.
            StreetPaint.Slab(c, 3, gy - 23, w - 6, 6, stone);
            StreetPaint.Disc(c, 9, gy - 29, 10, 8, stone);
            StreetPaint.Puff(c, 36, gy - 24, 19, 3, stone);
            c.Rect(55, gy - 28, 5, 5, stone.Mid);
            c.Rect(27, gy - 29, 7, 3, stone.Light);
        }

        StreetPaint.Crack(c, r.RandiRange(14, w - 20), gy - 17, 12, stone.Deep, r);
        StreetPaint.Blotch(c, r.RandiRange(10, w - 12), gy - 2, 9, 4, StreetPalette.Leaf.Dark, r, 1.2f);
        c.Outline(StreetPalette.Outline);
    }

    private static void Shrine(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = Ground(c);
        StreetPaint.Slab(c, 3, gy - 8, 30, 9, stone);
        StreetPaint.Slab(c, 8, gy - 15, 20, 7, stone);
        if (seed % 2 == 0)
        {
            StreetPaint.Slab(c, 16, gy - 36, 4, 21, StreetPalette.WoodDark);
            StreetPaint.Slab(c, 10, gy - 31, 16, 4, StreetPalette.WoodDark);
        }
        else
        {
            // A small framed likeness among the flames.
            StreetPaint.Slab(c, 11, gy - 32, 14, 17, StreetPalette.Wood);
            c.Rect(13, gy - 30, 10, 13, StreetPalette.Hex(0xb8ac94));
            c.Ellipse(15, gy - 28, 6, 6, StreetPalette.Hex(0x6a5040));
            c.Rect(14, gy - 22, 8, 5, StreetPalette.Hex(0x4a3a40));
        }

        Candle(c, 5, gy - 8, r.RandiRange(4, 8));
        Candle(c, 10, gy - 15, r.RandiRange(3, 6));
        Candle(c, 24, gy - 15, r.RandiRange(4, 8));
        Candle(c, 29, gy - 8, r.RandiRange(3, 7));
        Skull(c, 13, gy - 15);
        c.Rect(7, gy - 1, 4, 1, StreetPalette.Hex(0xd8d0b8));
        c.Rect(23, gy - 1, 6, 1, StreetPalette.Hex(0x8a3a3a));
        c.Outline(StreetPalette.Outline);
    }

    private static void BoneCart(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = Ground(c);
        int w = c.Width;
        // Long bones and skulls heaped above the sides of a handcart.
        for (int i = 0; i < 22; i++)
        {
            int x = r.RandiRange(7, w - 22);
            int y = gy - r.RandiRange(15, 23);
            int rise = r.RandiRange(-4, 4);
            c.Line(x, y, x + 11, y + rise, i % 2 == 0 ? bone.Mid : bone.Dark, 2);
            c.Rect(x - 1, y - 1, 2, 3, bone.Light);
            c.Rect(x + 11, y + rise - 1, 2, 3, bone.Light);
        }

        Skull(c, 12 + (seed % 3 * 4), gy - 28);
        Skull(c, 31, gy - 25);
        StreetPaint.Boards(c, 4, gy - 17, w - 16, 11, StreetPalette.WoodGrey, r, false);
        StreetPaint.Slab(c, 3, gy - 18, w - 14, 3, StreetPalette.WoodDark);
        c.Line(w - 12, gy - 14, w - 1, gy - 20, StreetPalette.Wood.Mid, 2);
        StreetPaint.Disc(c, 8, gy - 12, 13, 13, StreetPalette.WoodDark);
        StreetPaint.Disc(c, 12, gy - 8, 5, 5, StreetPalette.Iron);
        StreetPaint.Disc(c, w - 27, gy - 12, 13, 13, StreetPalette.WoodDark);
        StreetPaint.Disc(c, w - 23, gy - 8, 5, 5, StreetPalette.Iron);
        c.Outline(StreetPalette.Outline);
    }

    private static void Pump(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = Ground(c);
        StreetRamp body = seed % 2 == 0 ? StreetRamp.Hex(0x4a6a5a) : StreetRamp.Hex(0x8a6a2a);
        StreetPaint.Slab(c, 2, gy - 5, 48, 6, StreetPalette.IronDark);
        StreetPaint.HCyl(c, 6, gy - 22, 24, 17, body);
        for (int x = 10; x < 28; x += 4)
        {
            c.Rect(x, gy - 22, 1, 17, body.Deep);
        }

        StreetPaint.Disc(c, 28, gy - 24, 20, 20, body);
        StreetPaint.Disc(c, 34, gy - 18, 8, 8, StreetPalette.Steel);
        StreetPaint.Cyl(c, 36, 1, 7, gy - 24, StreetPalette.Rust);
        StreetPaint.Slab(c, 34, 8, 11, 3, StreetPalette.Iron);
        StreetPaint.Disc(c, 10, gy - 34, 11, 11, StreetPalette.Steel);
        c.Ellipse(12, gy - 32, 7, 7, StreetPalette.Hex(0xd8d0b8));
        c.Line(15, gy - 29, 17, gy - 31, StreetPalette.RedLight);
        c.Rect(15, gy - 24, 2, 3, StreetPalette.Iron.Dark);
        StreetPaint.Blotch(c, 12 + r.RandiRange(0, 26), gy - 8, 7, 5, StreetPalette.Rust.Mid, r, 1.1f);
        c.Outline(StreetPalette.Outline);
    }

    private static void Drift(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = c.Height - 1;
        int w = c.Width;
        Color ripple = new(0.5f, 0.68f, 0.66f, 0.55f);
        for (int i = 0; i < 12; i++)
        {
            c.Rect(r.RandiRange(0, w - 14), gy - r.RandiRange(0, 4), r.RandiRange(6, 13), 1, ripple);
        }

        // A bottle, a plank, a crate lid or a shoe riding low.
        StreetPaint.HCyl(c, 8, gy - 6, 11, 4, StreetRamp.Hex(0x5a8a5a));
        c.Rect(19, gy - 5, 3, 2, StreetPalette.Hex(0xc8c0a0));
        StreetPaint.Slab(c, 28 + (seed % 3 * 4), gy - 5, 24, 3, StreetPalette.WoodGrey);
        if (seed % 2 == 0)
        {
            StreetPaint.Puff(c, 62, gy - 4, 7, 3, StreetRamp.Hex(0x7a5a8a));
            c.Rect(66, gy - 7, 3, 2, StreetPalette.Hex(0xc8c0a0));
        }
        else
        {
            StreetPaint.Slab(c, 58, gy - 8, 12, 7, StreetPalette.Wood);
            c.Line(59, gy - 7, 68, gy - 3, StreetPalette.WoodDark.Mid);
        }
    }

    private static void Luggage(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = Ground(c);
        int[] paints = [0x7a4a30, 0x3a5a7a, 0x6a2a34, 0x4a6a48, 0x8a7a40, 0x44424c];
        void Case(int x, int y, int w, int h, int paint)
        {
            StreetRamp ramp = StreetRamp.Hex(paints[paint % paints.Length]);
            StreetPaint.Slab(c, x, y, w, h, ramp);
            c.Rect(x + (w / 2) - 3, y - 3, 6, 1, StreetPalette.IronDark.Mid);
            c.Rect(x + (w / 2) - 3, y - 2, 1, 2, StreetPalette.IronDark.Mid);
            c.Rect(x + (w / 2) + 2, y - 2, 1, 2, StreetPalette.IronDark.Mid);
            c.Rect(x + 3, y + 1, 2, h - 2, ramp.Deep);
            c.Rect(x + w - 5, y + 1, 2, h - 2, ramp.Deep);
        }

        Case(2, gy - 13, 22, 14, seed);
        Case(25, gy - 18, 18, 19, seed + 1);
        Case(6, gy - 24, 17, 11, seed + 2);

        // One burst open, its clothes spilled across the platform.
        Case(44, gy - 8, 15, 9, seed + 3);
        c.Polygon([new(43, gy - 9), new(47, gy - 19), new(60, gy - 17), new(58, gy - 9)], StreetRamp.Hex(paints[(seed + 3) % paints.Length]).Dark);
        c.Line(46, gy - 8, 56, gy - 11, StreetPalette.Hex(0xc8c0ac), 3);
        c.Line(52, gy - 7, 62, gy - 1, StreetPalette.Hex(0x7a4a5a), 3);
        c.Rect(r.RandiRange(28, 36), gy - 14, 5, 4, StreetPalette.Hex(0xc8c0ac));
        c.Outline(StreetPalette.Outline);
    }
}
