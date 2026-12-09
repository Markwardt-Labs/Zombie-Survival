namespace Markwardt.ZombieSurvival;

/// <summary>Painters of the round thirteen roof props that match the roof dressing of the facades: a helipad with its H and a crashed helicopter, a sandbag nest, a clothes line, a dish array, a flagpole, a radar dish, a blank hotel sign frame, a row of skylights, a brazier, rain barrels and a home made wind turbine. Marks and signs are shapes, never lettering.</summary>
internal static class RoofWorkProps
{
    /// <summary>Maps prop ids to their painters.</summary>
    public static readonly Dictionary<string, Action<PixelCanvas, RandomNumberGenerator, int>> Painters = new()
    {
        ["roof_helipad"] = Helipad,
        ["roof_heli_wreck"] = HeliWreck,
        ["roof_sniper_nest"] = SniperNest,
        ["roof_clothesline"] = Clothesline,
        ["roof_dish_array"] = DishArray,
        ["roof_flagpole"] = Flagpole,
        ["roof_radar"] = Radar,
        ["roof_hotel_frame"] = HotelFrame,
        ["roof_skylight_row"] = SkylightRow,
        ["roof_brazier"] = Brazier,
        ["roof_barrels"] = RainBarrels,
        ["roof_turbine"] = Turbine,
    };

    private static int Ground(PixelCanvas c)
        => c.Height - 2;

    private static void Base(PixelCanvas c, int x, int w)
        => StreetPaint.Slab(c, x, c.Height - 3, w, 3, StreetPalette.Concrete);

    public static void Helipad(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        _ = s;
        int w = c.Width;
        int h = c.Height;
        c.Ellipse(0, 0, w, h, StreetPalette.Concrete.Dark);
        c.Ellipse(1, 0, w - 2, h - 2, StreetPalette.Concrete.Mid);
        c.Ellipse(8, 3, w - 16, h - 8, StreetPalette.Hex(0xd8b21c));
        c.Ellipse(10, 4, w - 20, h - 10, StreetPalette.IronDark.Mid);
        Color white = StreetPalette.Hex(0xe8e8e0);
        int cx = w / 2;
        int cy = h / 2 - 1;
        c.Rect(cx - 9, cy - 6, 3, 12, white);
        c.Rect(cx + 6, cy - 6, 3, 12, white);
        c.Rect(cx - 9, cy - 1, 18, 3, white);
        StreetPaint.Blotch(c, cx - 22, cy + 2, 8, 3, StreetPalette.Soot, r, 1f);
        c.Rect(w / 3, h - 1, w / 3, 1, StreetPalette.Concrete.Dark);
    }

    public static void HeliWreck(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        int o = 12;
        StreetRamp body = StreetRamp.Hex(s % 2 == 0 ? 0x5a6a4a : 0x8a8a90);
        StreetPaint.Poly(c, [new Vector2I(o + 6, gy - 2), new Vector2I(o + 40, gy - 2)], 2, StreetPalette.IronDark);
        c.Line(o + 12, gy - 2, o + 14, gy - 12, StreetPalette.IronDark.Mid);
        c.Line(o + 34, gy - 2, o + 32, gy - 12, StreetPalette.IronDark.Mid);
        c.Ellipse(o + 6, gy - 28, 36, 20, body.Mid);
        c.Ellipse(o + 8, gy - 26, 14, 11, StreetPalette.Glass.Dark);
        c.Line(o + 10, gy - 24, o + 16, gy - 19, StreetPalette.Glass.Glint);
        c.Polygon([new Vector2I(o + 38, gy - 22), new Vector2I(o + 56, gy - 28), new Vector2I(o + 57, gy - 24), new Vector2I(o + 40, gy - 14)], body.Dark);
        c.Line(o + 56, gy - 28, o + 58, gy - 38, body.Deep, 2);
        c.Line(o + 24, gy - 30, o + 2, gy - 25, StreetPalette.Soot, 2);
        c.Line(o + 24, gy - 30, o + 46, gy - 33, StreetPalette.Soot, 2);
        c.Rect(o + 22, gy - 33, 4, 4, StreetPalette.IronDark.Mid);
        StreetPaint.Blotch(c, o + 22, gy - 14, 14, 6, StreetPalette.Soot, r, 1f);
        Base(c, o + 4, 38);
        c.Outline(StreetPalette.Outline);
    }

    public static void SniperNest(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        _ = s;
        int gy = Ground(c);
        StreetRamp bag = StreetRamp.Hex(0x8a8068);
        for (int row = 0; row < 3; row++)
        {
            for (int i = 0; i < 5; i++)
            {
                int x = 1 + (i * 12) + (row % 2 * 6);
                if (x + 12 > c.Width - 1 || (row == 1 && i == 2))
                {
                    continue;
                }

                StreetPaint.Slab(c, x, gy - 7 - (row * 6), 12, 6, StreetRamp.Of(bag.Mid.Darkened(row * 0.06f)));
            }
        }

        c.Rect(4, gy - 36, 2, 20, StreetPalette.WoodDark.Mid);
        c.Rect(c.Width - 7, gy - 36, 2, 20, StreetPalette.WoodDark.Mid);
        c.Polygon([new Vector2I(1, gy - 24), new Vector2I(c.Width - 2, gy - 24), new Vector2I(c.Width - 5, gy - 36), new Vector2I(4, gy - 36)], StreetPalette.Hex(0x4a5a3e));
        c.Line(4, gy - 36, c.Width - 5, gy - 36, StreetPalette.Hex(0x6a7a5a));
        StreetPaint.Stroke(c, 22, gy - 14, 44, gy - 17, 2, StreetPalette.IronDark);
        c.Rect(46, gy - 7, 6, 4, StreetPalette.Rust.Mid);
        StreetPaint.Blotch(c, 30, gy - 8, 12, 4, StreetPalette.Soot.WithAlpha(0.5f), r, 1f);
        Base(c, 0, c.Width);
        c.Outline(StreetPalette.Outline);
    }

    public static void Clothesline(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        foreach (int x in new[] { 1, c.Width - 4 })
        {
            StreetPaint.Cyl(c, x, 6, 3, gy - 6, StreetPalette.Iron);
            c.Rect(x - 1, gy - 2, 5, 3, StreetPalette.Concrete.Mid);
        }

        c.Line(3, 8, c.Width - 4, 9, StreetPalette.Soot);
        Color[] cloth = [StreetPalette.Hex(0xd8d4c4), StreetPalette.Hex(0xb8584a), StreetPalette.Hex(0x4a78a0), StreetPalette.Hex(0xe0c050), StreetPalette.Hex(0x58886a)];
        for (int i = 0; i < 6; i++)
        {
            int x = 6 + (i * 10);
            Color color = cloth[(i + s) % cloth.Length];
            int drop = 10 + ((i * 7) % 3 * 4) + r.RandiRange(0, 2);
            c.Rect(x, 9, 8, drop, color);
            c.Rect(x, 9, 8, 1, color.Lightened(0.3f));
            c.Rect(x + 6, 10, 2, drop - 1, color.Shadowed(0.25f));
        }

        c.Outline(StreetPalette.Outline);
    }

    public static void DishArray(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        _ = s;
        int gy = Ground(c);
        foreach ((int x, int y, int d) in new[] { (2, 8, 20), (18, 14, 18) })
        {
            StreetPaint.Cyl(c, x + (d / 2) - 1, y + d - 4, 3, gy - y - d + 4, StreetPalette.Iron);
            c.Ellipse(x, y, d, d - 4, StreetPalette.Steel.Dark);
            c.Ellipse(x, y, d - 2, d - 6, StreetPalette.Steel.Light);
            c.Ellipse(x + 3, y + 3, d - 8, d - 12, StreetPalette.Steel.Mid);
            c.Line(x + (d / 2), y + (d / 2) - 2, x + d - 2, y - 2, StreetPalette.Iron.Mid);
        }

        StreetPaint.Blotch(c, 10, 16, 4, 3, StreetPalette.Rust.Mid, r, 1f);
        Base(c, 8, 26);
        c.Outline(StreetPalette.Outline);
    }

    public static void Flagpole(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        _ = r;
        _ = s;
        int gy = Ground(c);
        StreetPaint.Slab(c, 7, gy - 3, 10, 4, StreetPalette.Concrete);
        StreetPaint.Cyl(c, 11, 4, 2, gy - 4, StreetPalette.Steel);
        c.Rect(10, 1, 4, 3, StreetPalette.Hex(0xd8b21c));
        c.Rect(13, 6, 10, 3, StreetPalette.RedLight);
        c.Rect(13, 9, 9, 3, StreetPalette.Hex(0xe0e0d8));
        c.Rect(13, 12, 8, 3, StreetPalette.RedLight);
        c.Rect(20, 7, 3, 7, StreetPalette.RedLight.Shadowed(0.3f));
        c.Outline(StreetPalette.Outline);
    }

    public static void Radar(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        _ = s;
        int gy = Ground(c);
        StreetPaint.Slab(c, 8, gy - 14, 34, 15, StreetPalette.IronDark);
        c.Rect(10, gy - 10, 8, 6, StreetPalette.Soot);
        c.Rect(32, gy - 10, 6, 3, StreetPalette.RedLight.Shadowed(0.3f));
        StreetPaint.Cyl(c, 22, gy - 28, 6, 15, StreetPalette.Steel);
        c.Ellipse(2, 2, 46, 24, StreetPalette.Steel.Dark);
        c.Ellipse(3, 2, 43, 21, StreetPalette.Steel.Light);
        c.Ellipse(8, 7, 33, 13, StreetPalette.Steel.Dark);
        c.Rect(24, 1, 3, 12, StreetPalette.Iron.Mid);
        c.Rect(22, 0, 7, 2, StreetPalette.RedLight);
        StreetPaint.Blotch(c, 14, gy - 8, 7, 4, StreetPalette.Rust.Mid, r, 1f);
        c.Outline(StreetPalette.Outline);
    }

    public static void HotelFrame(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        _ = r;
        int gy = Ground(c);
        foreach (int x in new[] { 8, c.Width - 12 })
        {
            StreetPaint.Cyl(c, x, 28, 4, gy - 28, StreetPalette.IronDark);
        }

        StreetPaint.Slab(c, 2, 2, c.Width - 4, 28, StreetRamp.Hex(0x22304a));
        c.Frame(4, 4, c.Width - 8, 24, StreetPalette.Hex(0x7a7458));
        for (int x = 7; x < c.Width - 7; x += 5)
        {
            c.Set(x, 5, StreetPalette.Hex(0xa09a70));
            c.Set(x, 26, StreetPalette.Hex(0xa09a70));
        }

        Color bar = StreetPalette.Hex(s % 2 == 0 ? 0xc0b890 : 0xa0b0b8);
        c.Rect(10, 10, c.Width - 20, 4, bar);
        c.Rect(14, 17, c.Width - 36, 3, bar.Shadowed(0.3f));
        c.Rect(c.Width - 18, 17, 6, 3, bar.Shadowed(0.3f));
        c.Rect(4, gy - 2, 12, 3, StreetPalette.Concrete.Mid);
        c.Rect(c.Width - 16, gy - 2, 12, 3, StreetPalette.Concrete.Mid);
        c.Outline(StreetPalette.Outline);
    }

    public static void SkylightRow(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        _ = s;
        int gy = Ground(c);
        for (int i = 0; i < 3; i++)
        {
            int x = 1 + (i * 26);
            StreetPaint.Slab(c, x, gy - 5, 25, 6, StreetPalette.Concrete);
            c.Polygon([new Vector2I(x + 2, gy - 5), new Vector2I(x + 6, gy - 20), new Vector2I(x + 19, gy - 20), new Vector2I(x + 23, gy - 5)], StreetPalette.Glass.Dark);
            c.Line(x + 7, gy - 18, x + 11, gy - 7, StreetPalette.Glass.Glint);
            c.Rect(x + 12, gy - 20, 2, 15, StreetPalette.Steel.Dark);
            if (i == 1)
            {
                StreetPaint.Crack(c, x + 15, gy - 19, 9, StreetPalette.Soot, r, 1, 1);
            }
        }

        c.Outline(StreetPalette.Outline);
    }

    public static void Brazier(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        _ = s;
        int gy = Ground(c);
        StreetPaint.Cyl(c, 4, gy - 14, 16, 14, StreetPalette.Rust);
        c.Rect(4, gy - 14, 16, 1, StreetPalette.Steel.Light);
        c.Rect(5, gy - 8, 14, 1, StreetPalette.RustDeep.Mid);
        c.Rect(7, gy - 5, 3, 3, StreetPalette.Soot);
        c.Polygon([new Vector2I(6, gy - 14), new Vector2I(12, gy - 30), new Vector2I(18, gy - 14)], StreetPalette.Hex(0xe0701c));
        c.Polygon([new Vector2I(9, gy - 14), new Vector2I(12, gy - 24), new Vector2I(15, gy - 14)], StreetPalette.Hex(0xffd04a));
        StreetPaint.Blotch(c, 12, gy - 6, 4, 3, StreetPalette.Soot, r, 1f);
        Base(c, 2, 20);
        c.Outline(StreetPalette.Outline);
    }

    public static void RainBarrels(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        for (int i = 0; i < 2; i++)
        {
            StreetRamp color = StreetRamp.Hex(i == 0 ? 0x3a5a78 : (s % 2 == 0 ? 0x7a4a34 : 0x4a6a4a));
            int x = 1 + (i * 17);
            StreetPaint.Cyl(c, x, gy - 20, 15, 21, color);
            c.Rect(x, gy - 14, 15, 1, color.Deep);
            c.Rect(x, gy - 6, 15, 1, color.Deep);
            c.Rect(x, gy - 20, 15, 1, StreetPalette.Steel.Light);
            c.Rect(x + 3, gy - 19, 9, 2, StreetPalette.Hex(0x1e3a50));
        }

        c.Polygon([new Vector2I(4, gy - 26), new Vector2I(12, gy - 26), new Vector2I(9, gy - 20), new Vector2I(7, gy - 20)], StreetPalette.Steel.Mid);
        StreetPaint.Blotch(c, 16, gy - 8, 6, 3, StreetPalette.Rust.Mid, r, 1f);
        Base(c, 0, c.Width);
        c.Outline(StreetPalette.Outline);
    }

    public static void Turbine(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        _ = r;
        _ = s;
        int gy = Ground(c);
        Base(c, 4, 22);
        StreetPaint.Cyl(c, 14, 14, 3, gy - 14, StreetPalette.Steel);
        c.Line(15, gy - 4, 6, gy - 1, StreetPalette.Iron.Mid);
        c.Line(15, gy - 4, 24, gy - 1, StreetPalette.Iron.Mid);
        StreetPaint.Slab(c, 11, 9, 9, 6, StreetRamp.Hex(0x8a8e94));
        Color blade = StreetPalette.Hex(0xd0d0c8);
        c.Line(15, 11, 3, 3, blade, 2);
        c.Line(15, 11, 27, 17, blade, 2);
        c.Line(15, 11, 17, 0, blade, 2);
        c.Rect(14, 10, 3, 3, StreetPalette.IronDark.Dark);
        c.Outline(StreetPalette.Outline);
    }
}
