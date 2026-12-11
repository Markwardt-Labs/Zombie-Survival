namespace Markwardt.ZombieSurvival;

/// <summary>Painters of the things that stand on a roof: air conditioners, vents, tanks, masts, skylights, lockers, crates and the odd camp.</summary>
internal static class RoofProps
{
    /// <summary>Maps prop ids to their painters.</summary>
    public static readonly Dictionary<string, Action<PixelCanvas, RandomNumberGenerator, int>> Painters = new()
    {
        ["roof_ac"] = AirConditioner,
        ["roof_vent"] = Vent,
        ["roof_skylight"] = Skylight,
        ["roof_water_tank"] = WaterTank,
        ["roof_antenna"] = Antenna,
        ["roof_dish"] = Dish,
        ["roof_chimney"] = Chimney,
        ["roof_cables"] = Cables,
        ["roof_tarp"] = Tarp,
        ["roof_bedroll"] = Bedroll,
        ["roof_chair"] = LawnChair,
        ["roof_locker"] = Locker,
        ["roof_crate"] = SupplyCrate,
    };

    // Thin runs of rust weeping from a bolt, on the painted pixels only.
    private static void Streaks(PixelCanvas c, int x, int y, RandomNumberGenerator r)
    {
        c.Rect(x, y, 2, 1, StreetPalette.RustDeep.Mid);
        for (int i = 0; i < 3; i++)
        {
            int column = x + r.RandiRange(-1, 3);
            int length = r.RandiRange(3, 9);
            for (int row = 1; row <= length; row++)
            {
                if (c.Get(column, y + row).A > 0.5f)
                {
                    c.Set(column, y + row, StreetPalette.Rust.Mid.WithAlpha(0.75f * (1f - (row / (length + 2f)))));
                }
            }
        }
    }

    public static void AirConditioner(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = c.Height - 2;
        StreetRamp body = seed % 2 == 0 ? StreetRamp.Hex(0x8a8e94) : StreetRamp.Hex(0x9a9686);
        StreetPaint.Slab(c, 2, 12, 42, gy - 11, body);
        c.Rect(2, 5, 42, 8, body.Light);
        c.Rect(2, 12, 42, 1, body.Dark);
        StreetPaint.Disc(c, 7, 5, 14, 7, StreetPalette.IronDark);
        c.Line(9, 8, 19, 8, StreetPalette.Steel.Mid);
        c.Line(14, 6, 14, 10, StreetPalette.Steel.Mid);
        StreetPaint.Disc(c, 25, 5, 14, 7, StreetPalette.IronDark);
        c.Line(27, 8, 37, 8, StreetPalette.Steel.Mid);
        c.Line(32, 6, 32, 10, StreetPalette.Steel.Mid);
        for (int y = 17; y < gy - 3; y += 3)
        {
            c.Rect(6, y, 34, 1, body.Deep);
        }

        c.Rect(40, 14, 3, 3, StreetPalette.RedLight);
        c.Line(3, gy - 4, 1, gy - 4, StreetPalette.Rust.Light);
        StreetPaint.Slab(c, 0, gy - 1, 46, 2, StreetPalette.Concrete);
        Streaks(c, 12 + r.RandiRange(0, 16), gy - 14, r);
        c.Outline(StreetPalette.Outline);
    }

    public static void Vent(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        _ = seed;
        int gy = c.Height - 2;
        StreetPaint.Cyl(c, 8, 10, 10, gy - 10, StreetPalette.Steel);
        c.Rect(7, 14, 12, 2, StreetPalette.Iron.Dark);
        c.Rect(7, 22, 12, 2, StreetPalette.Iron.Dark);
        StreetPaint.Poly(c, [new Vector2I(3, 10), new Vector2I(22, 10), new Vector2I(13, 3)], 1, StreetPalette.Iron);
        c.Rect(4, 10, 18, 2, StreetPalette.IronDark.Dark);
        StreetPaint.Slab(c, 4, gy - 2, 18, 3, StreetPalette.Concrete);
        StreetPaint.Blotch(c, 12, gy - 10, 3, 5, StreetPalette.Rust.Mid, r, 1f);
        c.Outline(StreetPalette.Outline);
    }

    public static void Skylight(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        _ = seed;
        int gy = c.Height - 2;
        StreetPaint.Slab(c, 2, 6, 52, gy - 5, StreetPalette.Concrete);
        c.Rect(6, 9, 44, gy - 11, StreetPalette.Glass.Dark);
        c.Rect(6, 9, 44, 1, StreetPalette.Steel.Dark);
        for (int x = 18; x < 50; x += 14)
        {
            c.Rect(x, 9, 1, gy - 11, StreetPalette.Steel.Mid);
        }

        c.Line(8, gy - 5, 16, 11, StreetPalette.Glass.Glint);
        c.Line(22, gy - 5, 30, 11, StreetPalette.Glass.Light);
        StreetPaint.Crack(c, 36, 11, 8, StreetPalette.Soot, r, 1, 1);
        c.Outline(StreetPalette.Outline);
    }

    public static void WaterTank(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        _ = seed;
        int gy = c.Height - 2;
        for (int x = 10; x <= 44; x += 17)
        {
            StreetPaint.Slab(c, x, 58, 4, gy - 57, StreetPalette.Iron);
        }

        c.Line(12, 60, 46, gy - 4, StreetPalette.Iron.Dark);
        c.Line(46, 60, 12, gy - 4, StreetPalette.Iron.Dark);
        StreetPaint.Slab(c, 6, 56, 46, 4, StreetPalette.IronDark);
        StreetPaint.Cyl(c, 8, 18, 42, 38, StreetPalette.Wood);
        for (int x = 11; x < 48; x += 5)
        {
            c.Rect(x, 18, 1, 38, StreetPalette.WoodDark.Dark);
        }

        foreach (int y in new[] { 22, 34, 46, 53 })
        {
            c.Rect(8, y, 42, 2, StreetPalette.Iron.Dark);
            c.Rect(8, y, 42, 1, StreetPalette.Steel.Mid);
        }

        StreetPaint.Poly(c, [new Vector2I(5, 19), new Vector2I(53, 19), new Vector2I(29, 4)], 1, StreetPalette.WoodDark);
        c.Rect(28, 1, 2, 4, StreetPalette.Iron.Dark);
        c.Line(46, 24, 52, 54, StreetPalette.Steel.Mid);
        Streaks(c, 16 + r.RandiRange(0, 18), 36, r);
        c.Outline(StreetPalette.Outline);
    }

    public static void Antenna(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        _ = r;
        _ = seed;
        int gy = c.Height - 2;
        StreetPaint.Slab(c, 3, gy - 4, 10, 5, StreetPalette.Concrete);
        c.Rect(7, 3, 2, gy - 6, StreetPalette.Steel.Mid);
        c.Rect(7, 3, 1, gy - 6, StreetPalette.Steel.Light);
        foreach ((int y, int half) in new[] { (8, 6), (18, 5), (28, 4), (38, 3) })
        {
            c.Rect(8 - half, y, half * 2, 1, StreetPalette.Steel.Mid);
            c.Rect(8 - half, y - 1, 1, 3, StreetPalette.Steel.Light);
            c.Rect(7 + half, y - 1, 1, 3, StreetPalette.Steel.Light);
        }

        c.Line(8, 12, 1, gy - 5, StreetPalette.Iron.Mid);
        c.Line(8, 12, 14, gy - 5, StreetPalette.Iron.Mid);
        c.Rect(6, 1, 4, 2, StreetPalette.RedLight);
        c.Outline(StreetPalette.Outline);
    }

    /// <summary>A mast the wind has taken: a jagged stump on its footing and the rest lying beside it, its crossbars still standing off it.</summary>
    public static PixelCanvas FallenMast(int seed)
    {
        // Wide enough that the footing stays under the middle, where the collider is.
        PixelCanvas c = new(84, 20);
        bool right = seed != 0;
        int mid = c.Width / 2;
        int gy = c.Height - 2;
        int At(int along)
            => right ? mid + along : mid - 1 - along;

        StreetPaint.Slab(c, mid - 5, gy - 4, 10, 5, StreetPalette.Concrete);
        c.Line(mid, gy - 4, mid, gy - 12, StreetPalette.Steel.Mid, 2);
        c.Line(mid, gy - 12, At(3), gy - 15, StreetPalette.Steel.Light);
        c.Line(At(6), gy - 3, At(39), gy - 1, StreetPalette.Steel.Mid, 2);
        c.Line(At(6), gy - 3, At(39), gy - 1, StreetPalette.Steel.Light);
        foreach ((int along, int length) in new[] { (13, 12), (21, 10), (28, 8), (34, 6) })
        {
            c.Line(At(along), gy - 2, At(along + 3), gy - 2 - length, StreetPalette.Steel.Light);
            c.Line(At(along), gy - 1, At(along - 3), gy + 1, StreetPalette.Steel.Dark);
        }

        c.Rect(Math.Min(At(39), At(41)), gy - 2, 3, 3, StreetPalette.RedLight.Darkened(0.4f));
        c.Line(mid, gy - 10, At(18), gy - 2, StreetPalette.Iron.Mid);
        c.Outline(StreetPalette.Outline);
        return c;
    }

    public static void Dish(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        _ = seed;
        int gy = c.Height - 2;
        StreetPaint.Slab(c, 8, gy - 3, 20, 4, StreetPalette.Concrete);
        StreetPaint.Cyl(c, 16, 20, 5, gy - 22, StreetPalette.Iron);
        c.Ellipse(4, 2, 28, 22, StreetPalette.Steel.Dark);
        c.Ellipse(4, 2, 26, 20, StreetPalette.Steel.Light);
        c.Ellipse(8, 5, 18, 14, StreetPalette.Steel.Mid);
        c.Line(18, 12, 28, 3, StreetPalette.Iron.Mid);
        c.Rect(27, 1, 3, 3, StreetPalette.Iron.Dark);
        Streaks(c, 9, 13, r);
        c.Outline(StreetPalette.Outline);
    }

    public static void Chimney(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        _ = seed;
        int gy = c.Height - 2;
        StreetPaint.Slab(c, 3, 8, 22, gy - 7, StreetPalette.Brick);
        for (int y = 12; y < gy - 2; y += 4)
        {
            c.Rect(4, y, 20, 1, StreetPalette.Brick.Dark);
            int offset = (y / 4 % 2) * 5;
            for (int x = 4 + offset; x < 24; x += 10)
            {
                c.Rect(x, y + 1, 1, 3, StreetPalette.Brick.Dark);
            }
        }

        StreetPaint.Slab(c, 1, 4, 26, 5, StreetPalette.Concrete);
        c.Rect(5, 5, 18, 2, StreetPalette.Soot);
        StreetPaint.Slab(c, 0, gy - 2, 28, 3, StreetPalette.Concrete);
        StreetPaint.Blotch(c, 12, 20, 4, 8, StreetPalette.Soot, r, 1f);
        c.Outline(StreetPalette.Outline);
    }

    public static void Cables(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        _ = seed;
        for (int i = 0; i < 3; i++)
        {
            int y = 1 + (i * 2);
            int sag = r.RandiRange(1, 2);
            for (int x = 1; x < c.Width - 1; x++)
            {
                int dy = (int)MathF.Round(MathF.Sin(x / (float)c.Width * MathF.PI) * sag);
                c.Set(x, y + dy, i == 1 ? StreetPalette.Iron.Mid : StreetPalette.Soot);
            }
        }
    }

    public static void Tarp(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        StreetRamp cloth = seed % 2 == 0 ? StreetRamp.Hex(0x3e6a9a) : StreetRamp.Hex(0x6a7a58);
        c.Ellipse(0, 1, c.Width, c.Height - 2, cloth.Dark);
        c.Ellipse(1, 1, c.Width - 3, c.Height - 4, cloth.Mid);
        c.Line(6, 5, 20, 3, cloth.Light);
        c.Line(26, 7, 42, 4, cloth.Dark);
        foreach (int x in new[] { 6, c.Width - 8 })
        {
            c.Rect(x, c.Height - 5, 4, 3, StreetPalette.Brick.Mid);
        }

        StreetPaint.Blotch(c, 30, 5, 4, 2, StreetPalette.Soot, r, 1f);
    }

    public static void Bedroll(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        _ = r;
        StreetRamp bag = seed % 2 == 0 ? StreetRamp.Hex(0x5a6a42) : StreetRamp.Hex(0x7a4a3a);
        StreetPaint.Slab(c, 1, 2, c.Width - 2, c.Height - 3, StreetRamp.Hex(0x3a3a40));
        StreetPaint.Slab(c, 4, 3, c.Width - 10, c.Height - 5, bag);
        c.Rect(c.Width - 12, 3, 8, c.Height - 6, StreetPalette.Cloth.Light);
        c.Rect(12, 4, 1, c.Height - 7, bag.Dark);
        c.Rect(24, 4, 1, c.Height - 7, bag.Dark);
    }

    public static void LawnChair(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        _ = r;
        int gy = c.Height - 2;
        StreetRamp web = seed % 2 == 0 ? StreetRamp.Hex(0x4a7a9a) : StreetRamp.Hex(0x9a5a3a);
        c.Line(4, gy - 14, 6, 3, StreetPalette.Steel.Mid, 2);
        c.Line(19, gy - 14, 21, 3, StreetPalette.Steel.Mid, 2);
        for (int y = 5; y < gy - 12; y += 3)
        {
            c.Rect(5, y, 15, 2, y % 2 == 0 ? web.Mid : StreetPalette.Cloth.Light);
        }

        for (int y = gy - 12; y < gy - 8; y += 2)
        {
            c.Rect(4, y, 16, 1, y % 4 == 0 ? web.Light : web.Mid);
        }

        c.Line(5, gy - 9, 4, gy, StreetPalette.Steel.Dark, 2);
        c.Line(19, gy - 9, 20, gy, StreetPalette.Steel.Dark, 2);
        c.Outline(StreetPalette.Outline);
    }

    public static void Locker(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        _ = seed;
        int gy = c.Height - 2;
        StreetRamp metal = StreetRamp.Hex(0x5a6e60);
        StreetPaint.Slab(c, 2, 2, 20, gy - 1, metal);
        c.Rect(11, 3, 1, gy - 3, metal.Deep);
        for (int y = 6; y < 14; y += 2)
        {
            c.Rect(4, y, 6, 1, metal.Deep);
            c.Rect(13, y, 6, 1, metal.Deep);
        }

        c.Rect(9, 24, 1, 5, StreetPalette.Steel.Light);
        c.Rect(13, 24, 1, 5, StreetPalette.Steel.Light);
        c.Rect(9, 30, 5, 3, StreetPalette.Hex(0xc8a838));
        StreetPaint.Slab(c, 0, gy - 2, 24, 3, StreetPalette.Concrete);
        Streaks(c, 4, gy - 15, r);
        c.Outline(StreetPalette.Outline);
    }

    public static void SupplyCrate(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        _ = seed;
        int gy = c.Height - 2;
        StreetPaint.Boards(c, 2, 4, 34, gy - 4, StreetPalette.WoodGrey, r, false);
        StreetPaint.Slab(c, 2, 4, 34, 3, StreetPalette.Wood);
        StreetPaint.Slab(c, 2, gy - 3, 34, 4, StreetPalette.Wood);
        StreetPaint.Slab(c, 2, 4, 4, gy - 4, StreetPalette.WoodDark);
        StreetPaint.Slab(c, 32, 4, 4, gy - 4, StreetPalette.WoodDark);
        c.Line(6, gy - 4, 32, 7, StreetPalette.WoodDark.Mid, 2);
        c.Rect(14, 11, 10, 6, StreetPalette.Hex(0xd8d0b0));
        c.Rect(16, 13, 6, 1, StreetPalette.Soot);
        c.Rect(16, 15, 4, 1, StreetPalette.Soot);
        c.Rect(25, gy - 10, 5, 1, StreetPalette.RedLight);
        c.Rect(27, gy - 12, 1, 5, StreetPalette.RedLight);
        c.Outline(StreetPalette.Outline);
    }
}
