namespace Markwardt.ZombieSurvival;

/// <summary>Painters of the sixth round street props for the outer districts: army crates, wire, a field kitchen and a radio mast, gas racks, a welding cart, a boiler and a portal crane, harbour buoys, a boat trailer, a piling for gulls and oyster barrels, a horse trough, an anvil and a notice post.</summary>
internal static class StreetSeventhFarProps
{
    /// <summary>Maps prop ids to their painters.</summary>
    public static readonly Dictionary<string, Action<PixelCanvas, RandomNumberGenerator, int>> Painters = new()
    {
        ["ammo_crates"] = AmmoCrates,
        ["barbed_coil"] = BarbedCoil,
        ["field_kitchen"] = FieldKitchen,
        ["radio_mast"] = RadioMast,
        ["gas_cylinder_rack"] = GasCylinderRack,
        ["welding_cart"] = WeldingCart,
        ["boiler_tank"] = BoilerTank,
        ["portal_crane"] = PortalCrane,
        ["buoy_pile"] = BuoyPile,
        ["trailered_boat"] = BoatTrailer,
        ["piling_gulls"] = PilingGulls,
        ["oyster_barrels"] = OysterBarrels,
        ["water_trough"] = WaterTrough,
        ["anvil_forge"] = AnvilForge,
        ["notice_post"] = NoticePost,
    };

    private static int Ground(PixelCanvas c)
        => c.Height - 1;

    private static void Wheel(PixelCanvas c, int cx, int gy, int d)
    {
        c.Ellipse(cx - (d / 2), gy - d + 1, d, d, StreetPalette.Soot);
        c.Ellipse(cx - (d / 2) + 2, gy - d + 3, d - 4, d - 4, StreetPalette.Steel.Dark);
        c.Set(cx - 1, gy - (d / 2), StreetPalette.Steel.Light);
    }

    public static void AmmoCrates(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp olive = StreetRamp.Hex(s == 2 ? 0x5a5a3a : 0x4a5a3a);
        StreetRamp wood = StreetPalette.Wood;
        foreach ((int x, int y, int w, int h, bool green) in new[] { (2, 0, 26, 16, true), (30, 0, 20, 12, false), (10, 16, 24, 14, false), (2, 16, 0, 0, true) })
        {
            if (w == 0)
            {
                continue;
            }

            StreetPaint.Slab(c, x, gy - y - h + 1, w, h, green ? olive : wood);
            c.Rect(x + 2, gy - y - h + 4, w - 4, 1, (green ? olive : wood).Dark);
            c.Rect(x + (w / 2) - 3, gy - y - h + 6, 6, 3, green ? StreetPalette.Hex(0xe0c860) : StreetPalette.Hex(0x2a2a2a));
            c.Rect(x + 2, gy - y - 3, 2, 2, StreetPalette.Steel.Mid);
        }

        c.Rect(36, gy - 24, 8, 8, wood.Mid);
        c.Rect(36, gy - 24, 8, 1, wood.Light);
        c.Outline(StreetPalette.Outline);
    }

    public static void BarbedCoil(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        for (int x = 4; x < 56; x += 5)
        {
            int rise = 18 + ((x / 5 + s) % 3);
            c.Line(x, gy - 3, x + 7, gy - rise, StreetPalette.Steel.Mid, 1);
            c.Line(x + 7, gy - rise, x + 12, gy - 3, StreetPalette.Steel.Dark, 1);
            c.Set(x + 7, gy - rise - 1, StreetPalette.Steel.Light);
            c.Set(x + 3, gy - (rise / 2) - 1, StreetPalette.Steel.Light);
        }

        c.Rect(2, gy - 2, 66, 1, StreetPalette.Steel.Dark);
        c.Rect(2, gy - 11, 66, 1, StreetPalette.Steel.Dark);
        c.Rect(2, gy - 3, 3, 4, StreetPalette.IronDark.Mid);
        c.Rect(62, gy - 3, 3, 4, StreetPalette.IronDark.Mid);
        c.Rect(2, gy - 12, 2, 12, StreetPalette.IronDark.Mid);
        c.Rect(62, gy - 12, 2, 12, StreetPalette.IronDark.Mid);
        c.Outline(StreetPalette.Outline);
    }

    public static void FieldKitchen(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp olive = StreetRamp.Hex(0x56603e);
        StreetPaint.Slab(c, 4, gy - 28, 50, 28, olive);
        c.Rect(6, gy - 26, 46, 3, olive.Light);
        for (int i = 0; i < 3; i++)
        {
            StreetPaint.Cyl(c, 8 + (i * 15), gy - 36, 12, 9, StreetPalette.Steel);
            c.Rect(8 + (i * 15), gy - 36, 12, 2, StreetPalette.Steel.Light);
        }

        StreetPaint.Cyl(c, 44, gy - 46, 5, 14, StreetPalette.IronDark);
        c.Rect(10, gy - 18, 8, 12, StreetPalette.Soot);
        c.Rect(11, gy - 12, 6, 5, StreetPalette.Hex(0xd86a28));
        c.Rect(22, gy - 18, 28, 2, olive.Dark);
        PixelText.Draw(c, "MESS", 24, gy - 14, StreetPalette.Hex(0xd8d0a8));
        Wheel(c, 14, gy, 8);
        Wheel(c, 44, gy, 8);
        c.Outline(StreetPalette.Outline);
    }

    public static void RadioMast(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetPaint.Slab(c, 10, gy - 8, 14, 8, StreetPalette.Concrete);
        for (int y = gy - 8; y > gy - 90; y -= 6)
        {
            c.Line(15, y, 20, y - 6, StreetPalette.Steel.Mid, 1);
            c.Line(20, y, 15, y - 6, StreetPalette.Steel.Mid, 1);
        }

        c.Rect(14, gy - 92, 2, 84, StreetPalette.Steel.Light);
        c.Rect(20, gy - 92, 2, 84, StreetPalette.Steel.Dark);
        c.Rect(8, gy - 96, 22, 2, StreetPalette.Steel.Mid);
        c.Rect(12, gy - 100, 14, 2, StreetPalette.Steel.Mid);
        c.Line(16, gy - 90, 2, gy - 4, StreetPalette.Steel.Dark, 1);
        c.Line(20, gy - 90, 34, gy - 4, StreetPalette.Steel.Dark, 1);
        c.Rect(17, gy - 104, 3, 5, StreetPalette.Steel.Light);
        StreetPaint.Slab(c, 22, gy - 24, 10, 16, StreetRamp.Hex(0x56603e));
        c.Outline(StreetPalette.Outline);
    }

    public static void GasCylinderRack(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        Color[] paints = [StreetPalette.Hex(0xb83a30), StreetPalette.Hex(0x3a5a9a), StreetPalette.Hex(0xd8d4c8), StreetPalette.Hex(0x3a8a4a)];
        for (int i = 0; i < 5; i++)
        {
            StreetRamp paint = StreetRamp.Of(paints[(i + s) % paints.Length]);
            int x = 3 + (i * 9);
            int y = gy - 24;
            StreetPaint.Cyl(c, x, y + 4, 8, 20, paint);
            c.Ellipse(x, y, 8, 8, paint.Mid);
            c.Rect(x + 3, y - 3, 2, 3, StreetPalette.Steel.Dark);
        }

        c.Rect(1, gy - 12, 47, 2, StreetPalette.IronDark.Mid);
        c.Rect(1, gy - 24, 47, 1, StreetPalette.IronDark.Mid);
        c.Rect(1, gy - 24, 2, 24, StreetPalette.IronDark.Mid);
        c.Rect(46, gy - 24, 2, 24, StreetPalette.IronDark.Mid);
        c.Outline(StreetPalette.Outline);
    }

    public static void WeldingCart(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetPaint.Cyl(c, 6, gy - 32, 7, 26, StreetRamp.Hex(0x3a6a9a));
        c.Ellipse(6, gy - 35, 7, 6, StreetPalette.Hex(0x3a6a9a));
        StreetPaint.Cyl(c, 15, gy - 28, 6, 22, StreetRamp.Hex(0xb83a30));
        c.Ellipse(15, gy - 31, 6, 5, StreetPalette.Hex(0xb83a30));
        c.Rect(3, gy - 6, 22, 3, StreetPalette.IronDark.Mid);
        c.Line(20, gy - 22, 30, gy - 8, StreetPalette.Rubber.Mid, 1);
        c.Line(21, gy - 22, 31, gy - 8, StreetPalette.Rubber.Mid, 1);
        c.Rect(28, gy - 9, 5, 3, StreetPalette.Steel.Mid);
        c.Line(3, gy - 30, 3, gy - 6, StreetPalette.IronDark.Mid, 1);
        c.Line(3, gy - 30, 7, gy - 30, StreetPalette.IronDark.Mid, 1);
        Wheel(c, 8, gy, 7);
        Wheel(c, 22, gy, 7);
        c.Outline(StreetPalette.Outline);
    }

    public static void BoilerTank(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp tank = StreetRamp.Hex(s switch { 0 => 0x6a6a72, 1 => 0x6a4a3a, _ => 0x5a6a62 });
        StreetPaint.Slab(c, 4, gy - 6, 50, 6, StreetPalette.Concrete);
        StreetPaint.HCyl(c, 4, gy - 40, 50, 34, tank);
        for (int x = 14; x < 52; x += 12)
        {
            c.Rect(x, gy - 40, 1, 34, tank.Deep);
            for (int y = gy - 38; y < gy - 8; y += 5)
            {
                c.Set(x + 2, y, tank.Light);
            }
        }

        StreetPaint.Cyl(c, 42, gy - 60, 7, 22, StreetPalette.IronDark);
        c.Rect(41, gy - 62, 9, 3, StreetPalette.IronDark.Light);
        c.Ellipse(14, gy - 34, 8, 8, StreetPalette.Hex(0xe8e0c8));
        c.Ellipse(15, gy - 33, 6, 6, StreetPalette.Soot);
        c.Line(18, gy - 30, 16, gy - 33, StreetPalette.RedLight, 1);
        c.Rect(26, gy - 22, 10, 10, StreetPalette.IronDark.Mid);
        c.Rect(28, gy - 20, 6, 6, StreetPalette.Soot);
        c.Outline(StreetPalette.Outline);
    }

    public static void PortalCrane(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp yellow = StreetRamp.Hex(s == 1 ? 0xc84a2a : 0xd8a830);
        foreach (int x in new[] { 6, 78 })
        {
            c.Rect(x, gy - 90, 5, 86, yellow.Mid);
            c.Rect(x, gy - 90, 1, 86, yellow.Light);
            c.Rect(x + 4, gy - 90, 1, 86, yellow.Dark);
            c.Rect(x - 2, gy - 4, 9, 4, StreetPalette.IronDark.Mid);
            for (int y = gy - 84; y < gy - 8; y += 12)
            {
                c.Line(x + 2, y, x + 2 + ((y / 12) % 2 == 0 ? 6 : -6), y + 12, yellow.Dark, 1);
            }
        }

        StreetPaint.Slab(c, 2, gy - 98, 86, 8, yellow);
        c.Rect(30, gy - 106, 28, 8, StreetPalette.IronDark.Mid);
        StreetPaint.Slab(c, 32, gy - 100, 24, 10, StreetRamp.Hex(0x5a5a62));
        c.Rect(36, gy - 98, 6, 4, StreetPalette.Glass.Mid);
        c.Rect(44, gy - 90, 1, 28, StreetPalette.Steel.Dark);
        c.Rect(42, gy - 62, 6, 4, StreetPalette.Steel.Mid);
        c.Rect(43, gy - 58, 4, 4, StreetPalette.IronDark.Mid);
        c.Rect(44, gy - 108, 1, 2, StreetPalette.RedLight);
        c.Outline(StreetPalette.Outline);
    }

    public static void BuoyPile(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        Color[] paints = [StreetPalette.Hex(0xc03a2c), StreetPalette.Hex(0xe0b030), StreetPalette.Hex(0xd8d4c8), StreetPalette.Hex(0x3a6aa8)];
        foreach ((int x, int y, int d) in new[] { (2, 0, 16), (20, 0, 14), (10, 12, 14), (26, 10, 10) })
        {
            StreetRamp paint = StreetRamp.Of(paints[(x + s) % paints.Length]);
            StreetPaint.Disc(c, x, gy - y - d + 1, d, d, paint);
            c.Rect(x + (d / 2) - 1, gy - y - d - 1, 2, 3, StreetPalette.Steel.Mid);
            c.Rect(x + 1, gy - y - (d / 2) - 1, d - 2, 2, StreetPalette.Hex(0xe8e0d0).WithAlpha(0.8f));
        }

        c.Line(6, gy - 16, 30, gy - 4, StreetPalette.Hex(0xb8a070), 1);
        c.Outline(StreetPalette.Outline);
    }

    public static void BoatTrailer(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp hull = StreetRamp.Of(StreetPalette.CarPaints[(s * 4) % StreetPalette.CarPaints.Length]);
        c.Polygon([new(10, gy - 32), new(70, gy - 32), new(88, gy - 40), new(80, gy - 20), new(14, gy - 20)], hull.Mid);
        c.Polygon([new(10, gy - 32), new(70, gy - 32), new(72, gy - 28), new(12, gy - 28)], hull.Light);
        c.Rect(14, gy - 22, 66, 2, hull.Dark);
        c.Rect(30, gy - 38, 22, 6, StreetPalette.Glass.Dark);
        c.Rect(31, gy - 37, 20, 4, StreetPalette.Glass.Mid);
        c.Rect(6, gy - 19, 78, 4, StreetPalette.IronDark.Mid);
        c.Rect(35, gy - 17, 19, 7, StreetPalette.IronDark.Dark);
        c.Line(84, gy - 16, 98, gy - 10, StreetPalette.IronDark.Mid, 2);
        c.Rect(96, gy - 12, 4, 4, StreetPalette.Steel.Mid);
        c.Rect(26, gy - 18, 3, 8, StreetPalette.IronDark.Mid);
        c.Rect(60, gy - 18, 3, 8, StreetPalette.IronDark.Mid);
        Wheel(c, 38, gy, 12);
        Wheel(c, 50, gy, 12);
        c.Outline(StreetPalette.Outline);
    }

    public static void PilingGulls(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        for (int i = 0; i < 3; i++)
        {
            int x = 3 + (i * 10);
            int top = gy - 36 - (i % 2 * 6);
            StreetPaint.Cyl(c, x, top, 7, gy - top + 1, StreetPalette.WoodGrey);
            c.Rect(x, top, 7, 2, StreetPalette.WoodGrey.Light);
            c.Rect(x, gy - 14, 7, 1, StreetPalette.WoodDark.Mid);
            if ((i + s) % 3 != 2)
            {
                Gull(c, x + 3, top - 1);
            }
        }

        c.Line(6, gy - 22, 26, gy - 18, StreetPalette.Hex(0xb8a070), 1);
        c.Outline(StreetPalette.Outline);
    }

    private static void Gull(PixelCanvas c, int x, int y)
    {
        c.Ellipse(x - 3, y - 5, 7, 5, StreetPalette.Hex(0xe8e8e4));
        c.Rect(x - 3, y - 3, 4, 2, StreetPalette.Hex(0xa8acb4));
        c.Ellipse(x + 2, y - 8, 4, 4, StreetPalette.Hex(0xf0f0ec));
        c.Set(x + 5, y - 6, StreetPalette.Hex(0xe0a030));
        c.Set(x + 3, y - 7, StreetPalette.Soot);
    }

    public static void OysterBarrels(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        for (int i = 0; i < 3; i++)
        {
            int x = 2 + (i * 14);
            int h = i == 1 ? 28 : 24;
            StreetPaint.Cyl(c, x, gy - h, 13, h + 1, StreetPalette.Wood);
            c.Rect(x, gy - h + 4, 13, 2, StreetPalette.IronDark.Mid);
            c.Rect(x, gy - 6, 13, 2, StreetPalette.IronDark.Mid);
            c.Ellipse(x, gy - h - 2, 13, 5, StreetPalette.Wood.Light);
            c.Ellipse(x + 2, gy - h - 1, 9, 3, StreetPalette.Hex(0x7a8a78));
            for (int k = 0; k < 6; k++)
            {
                c.Set(x + 3 + r.RandiRange(0, 7), gy - h - 1 + r.RandiRange(0, 2), StreetPalette.Hex(0xc8c4b4));
            }
        }

        c.Outline(StreetPalette.Outline);
    }

    public static void WaterTrough(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp stone = StreetRamp.Hex(s == 1 ? 0x7a7a70 : 0x8a8a88);
        StreetPaint.Slab(c, 3, gy - 22, 44, 22, stone);
        c.Rect(6, gy - 20, 38, 6, StreetPalette.Hex(0x3a5a6a));
        c.Rect(6, gy - 20, 38, 1, StreetPalette.Hex(0x7aa0b0));
        c.Rect(6, gy - 14, 38, 1, stone.Dark);
        for (int i = 0; i < 4; i++)
        {
            c.Rect(8 + (i * 9), gy - 12, 5, 1, stone.Dark);
        }

        c.Rect(2, gy - 24, 3, 3, stone.Light);
        c.Rect(45, gy - 24, 3, 3, stone.Light);
        c.Rect(18, gy - 17, 6, 1, StreetPalette.Hex(0x8ab4c0));
        c.Outline(StreetPalette.Outline);
    }

    public static void AnvilForge(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetPaint.Cyl(c, 6, gy - 14, 14, 14, StreetPalette.WoodDark);
        c.Rect(6, gy - 14, 14, 1, StreetPalette.WoodDark.Light);
        c.Polygon([new(2, gy - 22), new(26, gy - 22), new(22, gy - 16), new(6, gy - 16)], StreetPalette.IronDark.Mid);
        c.Rect(2, gy - 22, 24, 2, StreetPalette.Steel.Mid);
        c.Polygon([new(26, gy - 22), new(32, gy - 21), new(26, gy - 19)], StreetPalette.IronDark.Mid);
        c.Rect(8, gy - 16, 10, 2, StreetPalette.IronDark.Dark);
        StreetPaint.Slab(c, 36, gy - 20, 24, 20, StreetRamp.Hex(0x7a4a3a));
        c.Rect(38, gy - 22, 20, 4, StreetPalette.Soot);
        c.Rect(40, gy - 22, 16, 2, StreetPalette.Hex(s == 1 ? 0xf0b040 : 0xe87a28));
        c.Rect(46, gy - 26, 4, 5, StreetPalette.IronDark.Mid);
        c.Rect(6, gy - 24, 2, 5, StreetPalette.Hex(0x4a3a2a));
        c.Outline(StreetPalette.Outline);
    }

    public static void NoticePost(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetPaint.Cyl(c, 18, gy - 60, 4, 60, StreetPalette.WoodDark);
        StreetPaint.Slab(c, 3, gy - 66, 34, 36, StreetPalette.Wood);
        c.Rect(5, gy - 64, 30, 32, StreetPalette.WoodDark.Mid);
        Color[] paper = [StreetPalette.Hex(0xe0d8b8), StreetPalette.Hex(0xd8c898), StreetPalette.Hex(0xe8e0d0)];
        for (int i = 0; i < 6; i++)
        {
            int x = 7 + ((i % 3) * 10);
            int y = gy - 62 + ((i / 3) * 15);
            c.Rect(x, y, 8, 12, paper[(i + s) % 3]);
            c.Rect(x, y, 8, 1, paper[(i + s) % 3].Lightened(0.2f));
            for (int k = 0; k < 3; k++)
            {
                c.Rect(x + 1, y + 3 + (k * 3), 6, 1, StreetPalette.Hex(0x6a6258));
            }

            c.Set(x + 3, y, StreetPalette.RedLight);
        }

        c.Rect(10, gy - 4, 20, 4, StreetPalette.WoodDark.Mid);
        c.Outline(StreetPalette.Outline);
    }
}
