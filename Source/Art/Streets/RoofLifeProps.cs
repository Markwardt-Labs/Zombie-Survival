namespace Markwardt.ZombieSurvival;

/// <summary>Painters of the things that show how people used the roofs: solar panels, ducting, planter beds, a pigeon coop, a barbecue, a deck chair under a parasol, clustered flues, a survivor's lean to and a stack of tyres ready to be lit.</summary>
internal static class RoofLifeProps
{
    /// <summary>Maps prop ids to their painters.</summary>
    public static readonly Dictionary<string, Action<PixelCanvas, RandomNumberGenerator, int>> Painters = new()
    {
        ["roof_solar"] = Solar,
        ["roof_duct"] = Duct,
        ["roof_garden"] = Garden,
        ["roof_coop"] = Coop,
        ["roof_grill"] = Grill,
        ["roof_lounge"] = Lounge,
        ["roof_pipes"] = Flues,
        ["roof_lean_to"] = LeanTo,
        ["roof_tyres"] = Tyres,
    };

    private static int Ground(PixelCanvas c)
        => c.Height - 2;

    private static void Solar(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = Ground(c);
        int broken = r.RandiRange(0, 2);
        for (int i = 0; i < 3; i++)
        {
            int x = 2 + (i * 28);
            c.Rect(x + 4, gy - 10, 2, 10, StreetPalette.Iron.Mid);
            c.Rect(x + 20, gy - 22, 2, 22, StreetPalette.Iron.Dark);
            c.Polygon([new(x, gy - 8), new(x + 6, gy - 28), new(x + 28, gy - 28), new(x + 22, gy - 8)], StreetPalette.Steel.Light);
            c.Polygon([new(x + 2, gy - 10), new(x + 7, gy - 26), new(x + 26, gy - 26), new(x + 21, gy - 10)], StreetPalette.Hex(0x1f3358));
            for (int k = 1; k < 3; k++)
            {
                c.Line(x + 7 + (k * 6), gy - 26, x + 2 + (k * 6), gy - 11, StreetPalette.Hex(0x4a6a9a));
            }

            c.Line(x + 5, gy - 18, x + 23, gy - 18, StreetPalette.Hex(0x4a6a9a));
            c.Line(x + 6, gy - 14, x + 12, gy - 25, new Color(0.8f, 0.9f, 1f, 0.5f));
            if (i == broken && seed % 3 != 0)
            {
                StreetPaint.Crack(c, x + 12, gy - 23, 14, StreetPalette.Steel.Glint, r, 1, 1);
                StreetPaint.Crack(c, x + 18, gy - 22, 8, StreetPalette.Soot, r, -1, 1);
            }
        }

        c.Rect(4, gy - 2, c.Width - 8, 2, StreetPalette.Rubber.Mid);
        c.Outline(StreetPalette.Outline);
    }

    private static void Duct(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = Ground(c);
        int w = c.Width;
        StreetRamp tin = seed % 2 == 0 ? StreetRamp.Hex(0x8e949c) : StreetRamp.Hex(0x9a9a8c);
        foreach (int x in new[] { 10, 44, 66 })
        {
            StreetPaint.Slab(c, x, gy - 7, 6, 8, StreetPalette.IronDark);
        }

        // The long run, its rise at the right and the cowl facing down.
        StreetPaint.Slab(c, 2, gy - 22, w - 22, 16, tin);
        c.Rect(2, gy - 22, w - 22, 4, tin.Light);
        StreetPaint.Slab(c, w - 24, gy - 32, 18, 33, tin);
        StreetPaint.Slab(c, w - 28, gy - 33, 26, 7, StreetRamp.Of(tin.Dark));
        for (int x = 16; x < w - 26; x += 16)
        {
            StreetPaint.Slab(c, x, gy - 24, 3, 19, StreetRamp.Of(tin.Dark));
        }

        c.Rect(w - 21, gy - 18, 12, 10, StreetPalette.Soot);
        for (int y = gy - 17; y < gy - 9; y += 3)
        {
            c.Rect(w - 21, y, 12, 1, tin.Mid);
        }

        // A dent and a seam come open.
        int dent = r.RandiRange(24, w - 40);
        c.Ellipse(dent, gy - 17, 9, 6, tin.Dark);
        c.Line(dent + 1, gy - 12, dent + 7, gy - 16, tin.Glint);
        c.Outline(StreetPalette.Outline);
    }

    private static void Garden(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = Ground(c);
        int w = c.Width;
        StreetPaint.Boards(c, 2, gy - 12, w - 4, 13, StreetPalette.Wood, r, false);
        StreetPaint.Slab(c, 1, gy - 13, w - 2, 3, StreetPalette.WoodDark);
        c.Rect(4, gy - 15, w - 8, 2, StreetPalette.Hex(0x3a2a1e));
        for (int x = 24; x < w - 8; x += 26)
        {
            StreetPaint.Slab(c, x, gy - 13, 3, 14, StreetPalette.WoodDark);
        }

        int bed = 0;
        for (int x = 5; x < w - 10; x += 12)
        {
            bed++;
            switch ((bed + seed) % 3)
            {
                case 0:
                    // Tomatoes tied to a cane.
                    c.Rect(x + 4, gy - 33, 1, 19, StreetPalette.Wood.Light);
                    StreetPaint.Puff(c, x + 4, gy - 22, 6, 8, StreetPalette.Leaf);
                    c.Rect(x + 2, gy - 25, 2, 2, StreetPalette.RedLight);
                    c.Rect(x + 6, gy - 20, 2, 2, StreetPalette.RedLight);
                    c.Rect(x + 3, gy - 17, 2, 2, StreetPalette.Hex(0xc8702a));
                    break;
                case 1:
                    // Cabbages gone to leaf.
                    StreetPaint.Puff(c, x + 4, gy - 18, 6, 5, StreetRamp.Hex(0x6a8a5a));
                    c.Rect(x + 3, gy - 20, 3, 2, StreetPalette.Hex(0xa8c088));
                    break;
                default:
                    // Dry stalks nobody watered.
                    for (int k = 0; k < 4; k++)
                    {
                        c.Line(x + 2 + (k * 2), gy - 15, x + r.RandiRange(0, 8), gy - r.RandiRange(21, 28), StreetPalette.Hex(0x9a8450));
                    }

                    break;
            }
        }

        c.Outline(StreetPalette.Outline);
    }

    private static void Coop(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = Ground(c);
        StreetRamp boards = seed % 2 == 0 ? StreetRamp.Hex(0x8a6a48) : StreetRamp.Hex(0x6a7a78);
        foreach (int x in new[] { 6, 42 })
        {
            StreetPaint.Slab(c, x, gy - 11, 4, 12, StreetPalette.WoodDark);
        }

        StreetPaint.Boards(c, 3, gy - 36, 46, 26, boards, r, true);
        c.Polygon([new(0, gy - 35), new(8, gy - 45), new(44, gy - 45), new(51, gy - 35)], StreetPalette.RustDeep.Mid);
        c.Line(8, gy - 45, 44, gy - 45, StreetPalette.Rust.Light);
        c.Rect(0, gy - 36, 52, 2, StreetPalette.RustDeep.Dark);

        // The wire front, torn, with feathers caught in it.
        c.Rect(8, gy - 31, 22, 17, StreetPalette.Hex(0x1c1820));
        for (int x = 10; x < 30; x += 4)
        {
            c.Rect(x, gy - 31, 1, x == 18 ? 6 : 17, StreetPalette.Steel.Mid);
        }

        c.Rect(8, gy - 23, 8, 1, StreetPalette.Steel.Mid);
        c.Rect(34, gy - 30, 9, 11, StreetPalette.Hex(0x1c1820));
        c.Rect(32, gy - 19, 14, 2, StreetPalette.Wood.Light);
        for (int i = 0; i < 6; i++)
        {
            c.Rect(r.RandiRange(8, 43), gy - (r.RandiRange(0, 14) % 2), 3, 1, StreetPalette.Hex(0xd8d4cc));
        }

        c.Outline(StreetPalette.Outline);
    }

    private static void Grill(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = Ground(c);
        StreetRamp drum = seed % 2 == 0 ? StreetRamp.Hex(0x3a3a46) : StreetRamp.Hex(0x7a2e28);
        c.Line(8, gy - 14, 4, gy, StreetPalette.Iron.Mid, 2);
        c.Line(20, gy - 14, 24, gy, StreetPalette.Iron.Mid, 2);
        StreetPaint.Slab(c, 3, gy - 22, 22, 10, drum);
        c.Rect(3, gy - 23, 22, 2, StreetPalette.Steel.Mid);
        // The lid stands open behind it.
        StreetPaint.Disc(c, 4, gy - 33, 20, 12, drum);
        c.Rect(7, gy - 25, 5, 2, StreetPalette.RustDeep.Light);
        c.Rect(15, gy - 25, 7, 2, StreetPalette.Soot);

        // A folding table with tins and bottles left on it.
        c.Line(32, gy - 13, 50, gy, StreetPalette.Steel.Dark);
        c.Line(50, gy - 13, 32, gy, StreetPalette.Steel.Dark);
        StreetPaint.Slab(c, 29, gy - 15, 25, 3, StreetPalette.Wood);
        for (int x = 31; x < 50; x += 7)
        {
            if (r.Randf() < 0.5f)
            {
                c.Rect(x, gy - 24, 3, 9, StreetPalette.Hex(0x4a7a52));
                c.Rect(x + 1, gy - 27, 1, 3, StreetPalette.Hex(0x4a7a52));
                c.Set(x, gy - 23, StreetPalette.Hex(0xa8d0a8));
            }
            else
            {
                StreetPaint.Cyl(c, x, gy - 20, 5, 5, StreetPalette.Steel);
                c.Rect(x, gy - 19, 5, 2, StreetPalette.RedLight);
            }
        }

        c.Outline(StreetPalette.Outline);
    }

    private static void Lounge(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = Ground(c);
        StreetRamp canvas = (seed % 3) switch { 0 => StreetRamp.Hex(0xb04438), 1 => StreetRamp.Hex(0x3a6c8c), _ => StreetRamp.Hex(0x4c7c4c) };
        StreetRamp white = StreetRamp.Hex(0xc8c4b4);
        c.Rect(43, 12, 2, gy - 12, StreetPalette.Steel.Mid);
        StreetPaint.Slab(c, 38, gy - 3, 12, 4, StreetPalette.Concrete);
        // A faded parasol with two panels left and a rib bare.
        for (int i = 0; i < 4; i++)
        {
            if (i == 3 && seed % 2 == 1)
            {
                c.Line(44, 6, 59, 17, StreetPalette.Steel.Light);
                continue;
            }

            c.Polygon([new(44, 4), new(27 + (i * 8), 17), new(36 + (i * 8), 18)], (i % 2 == 0 ? canvas : white).Mid);
            c.Line(44, 4, 27 + (i * 8), 17, (i % 2 == 0 ? canvas : white).Light);
        }

        c.Rect(43, 1, 2, 4, StreetPalette.Steel.Light);

        // A deck chair with a book face down on it.
        c.Line(6, gy - 26, 18, gy - 8, StreetPalette.Wood.Light, 2);
        c.Line(18, gy - 8, 32, gy - 11, StreetPalette.Wood.Light, 2);
        c.Polygon([new(5, gy - 24), new(9, gy - 27), new(21, gy - 10), new(17, gy - 8)], canvas.Mid);
        c.Polygon([new(17, gy - 10), new(31, gy - 13), new(31, gy - 10), new(18, gy - 7)], canvas.Dark);
        c.Line(12, gy - 12, 8, gy, StreetPalette.Wood.Dark, 2);
        c.Line(26, gy - 10, 30, gy, StreetPalette.Wood.Dark, 2);
        c.Rect(21, gy - 14, 8, 3, white.Mid);
        c.Rect(24, gy - 15, 2, 2, canvas.Deep);
        if (r.Randf() < 0.6f)
        {
            StreetPaint.Cyl(c, 52, gy - 7, 4, 8, StreetRamp.Hex(0x5a7a4a));
        }

        c.Outline(StreetPalette.Outline);
    }

    private static void Flues(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = Ground(c);
        StreetPaint.Slab(c, 1, gy - 6, 38, 7, StreetPalette.Concrete);
        int[] heights = [28, 38, 20];
        for (int i = 0; i < 3; i++)
        {
            int x = 4 + (i * 12);
            int h = heights[(i + seed) % 3];
            StreetPaint.Cyl(c, x, gy - 5 - h, 7, h, i == 1 ? StreetPalette.Rust : StreetPalette.Steel);
            c.Rect(x - 1, gy - 5 - (h / 2), 9, 2, StreetPalette.IronDark.Mid);
            StreetPaint.Slab(c, x - 2, gy - 8 - h, 11, 3, StreetPalette.IronDark);
        }

        StreetPaint.Blotch(c, 8 + r.RandiRange(0, 20), gy - 3, 7, 3, StreetPalette.Soot, r, 1f);
        c.Outline(StreetPalette.Outline);
    }

    private static void LeanTo(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = Ground(c);
        StreetRamp tarp = (seed % 3) switch { 0 => StreetRamp.Hex(0x3a6a8a), 1 => StreetRamp.Hex(0x5a6a42), _ => StreetRamp.Hex(0x9a6a2a) };
        // The dark under the sheet, with a mattress, a lamp and bottles.
        c.Polygon([new(6, gy), new(12, gy - 24), new(58, gy - 30), new(62, gy)], new Color(0.07f, 0.06f, 0.09f, 0.85f));
        StreetPaint.Slab(c, 12, gy - 7, 36, 7, StreetRamp.Hex(0xa8a08c));
        c.Rect(15, gy - 10, 10, 4, StreetPalette.Hex(0xd0ccc0));
        c.Rect(26, gy - 9, 20, 3, StreetPalette.Hex(0x7a4a4a));
        c.Rect(52, gy - 10, 5, 10, StreetPalette.Iron.Mid);
        c.Rect(53, gy - 8, 3, 5, StreetPalette.Hex(0xe0a848));
        c.Rect(51, gy - 12, 7, 2, StreetPalette.Iron.Dark);
        StreetPaint.Slab(c, 6, gy - 27, 3, 28, StreetPalette.Wood);
        StreetPaint.Slab(c, 61, gy - 33, 3, 34, StreetPalette.Wood);
        c.Polygon([new(2, gy - 25), new(65, gy - 37), new(67, gy - 29), new(4, gy - 18)], tarp.Mid);
        c.Line(2, gy - 25, 65, gy - 37, tarp.Glint);
        c.Line(4, gy - 18, 67, gy - 29, tarp.Deep);
        for (int x = 16; x < 60; x += 14)
        {
            c.Line(x, gy - 27 - (x / 6), x + 4, gy - 20 - (x / 6), tarp.Dark);
        }

        c.Rect(r.RandiRange(18, 44), gy - 31, 7, 5, tarp.Light);
        c.Outline(StreetPalette.Outline);
    }

    private static void Tyres(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = Ground(c);
        void Tyre(int x, int y)
        {
            StreetPaint.Disc(c, x, y, 20, 10, StreetPalette.Rubber);
            c.Ellipse(x + 5, y + 2, 10, 4, StreetPalette.Soot);
            c.Rect(x + 3, y + 8, 14, 1, StreetPalette.Rubber.Light);
        }

        Tyre(1, gy - 10);
        Tyre(21, gy - 10);
        Tyre(11, gy - 17);
        if (seed % 2 == 0)
        {
            Tyre(10, gy - 24);
        }

        // Rags soaked and a can standing ready.
        c.Line(14, gy - 20, 24, gy - 12, StreetPalette.Cloth.Light, 2);
        StreetPaint.Slab(c, 32, gy - 20, 9, 11, StreetRamp.Hex(0xa8342c));
        c.Rect(34, gy - 23, 4, 3, StreetPalette.Iron.Dark);
        c.Rect(r.RandiRange(33, 36), gy - 17, 4, 4, StreetPalette.Hex(0xd8b040));
        c.Outline(StreetPalette.Outline);
    }
}
