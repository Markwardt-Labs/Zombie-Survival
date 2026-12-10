namespace Markwardt.ZombieSurvival;

internal static partial class TunnelWallArt
{
    // l light, b bone, d shade, k socket. Two turns of a skull: facing out and looking aside.
    private static readonly string[][] skulls =
    [
        [
            "...lllll...",
            ".llllllbbb.",
            "llllllbbbbb",
            "llbbbbbbbbd",
            "lkkkbbbkkkd",
            "bkkkblbkkkd",
            ".bbbkkkbbd.",
            "..lblblbd..",
            "..kbkbkbk..",
        ],
        [
            "..llllll...",
            ".lllllbbbb.",
            "llllbbbbbbd",
            "lbbbbbbbbdd",
            "kkbbbkkkbdd",
            "kkbbbkkkbd.",
            "bbkkbbbbdd.",
            ".lblbbbdd..",
            ".kbkbk.....",
        ],
        [
            "...........",
            "....llll...",
            "..llllbbbb.",
            ".llbbbbbbbb",
            ".bbbbbbbkkb",
            "bbkbbbbkkkd",
            "bkkkbbbbkkd",
            ".bbbbbbbdd.",
            "..dddddd...",
        ],
    ];

    private static void Stamp(PixelCanvas c, string[] shape, int x, int y, bool flip)
    {
        for (int row = 0; row < shape.Length; row++)
        {
            for (int col = 0; col < shape[row].Length; col++)
            {
                char mark = shape[row][flip ? shape[row].Length - 1 - col : col];
                if (mark != '.')
                {
                    c.Set(x + col, y + row, mark switch { 'l' => bone.Light, 'b' => bone.Mid, 'd' => bone.Dark, _ => dark });
                }
            }
        }
    }

    // The hollow every loculus is cut as: an arched or square recess with a lit sill.
    private static void Recess(PixelCanvas c, bool arched)
    {
        int w = c.Width;
        int h = c.Height;
        Color deep = StreetPalette.Hex(0x14110f);
        if (arched)
        {
            c.Ellipse(1, 0, w - 2, 18, stone.Dark);
            c.Rect(1, 9, w - 2, h - 9, stone.Dark);
            c.Ellipse(3, 2, w - 6, 16, deep);
            c.Rect(3, 10, w - 6, h - 13, deep);
        }
        else
        {
            c.Rect(1, 1, w - 2, h - 1, stone.Dark);
            c.Rect(3, 3, w - 6, h - 6, deep);
        }

        c.Rect(0, h - 3, w, 2, stone.Light);
        c.Rect(0, h - 1, w, 1, stone.Deep);
    }

    private static void Cobweb(PixelCanvas c, int x, int y, int dir)
    {
        Color web = new(0.78f, 0.76f, 0.7f, 0.45f);
        c.Line(x, y, x + (dir * 10), y, web);
        c.Line(x, y, x, y + 10, web);
        c.Line(x, y, x + (dir * 8), y + 8, web);
        c.Line(x + (dir * 7), y, x + (dir * 4), y + 4, web);
        c.Line(x + (dir * 4), y + 4, x, y + 7, web);
    }

    private static void Skulls(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        Recess(c, seed % 2 == 0);
        int floor = c.Height - 3;
        int count = 2 + (seed % 2);
        if (seed == 3)
        {
            // One skull alone, with a stub of candle beside it.
            Stamp(c, skulls[0], 7, floor - 9, false);
            c.Rect(22, floor - 7, 3, 7, paper);
            c.Set(23, floor - 9, StreetPalette.Hex(0xf0b040));
            c.Set(23, floor - 8, StreetPalette.Hex(0xf8e090));
            return;
        }

        Stamp(c, skulls[r.RandiRange(0, 2)], 5, floor - 9, false);
        Stamp(c, skulls[r.RandiRange(0, 2)], 16, floor - 9, r.Randf() < 0.5f);
        if (count > 2 || seed == 0)
        {
            Stamp(c, skulls[r.RandiRange(0, 1)], 10, floor - 17, r.Randf() < 0.5f);
        }
    }

    private static void Bones(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        Recess(c, seed % 3 == 0);
        int floor = c.Height - 3;
        // Long bones stacked end on, a skull set among them.
        int skullX = seed % 2 == 0 ? 11 : -20;
        for (int row = 0; row < 4; row++)
        {
            int y = floor - 5 - (row * 5);
            for (int x = 4 + (row % 2 * 2); x < c.Width - 7; x += 5)
            {
                if ((row is 1 or 2 && x > skullX - 5 && x < skullX + 11) || (row == 3 && r.Randf() < 0.6f))
                {
                    continue;
                }

                c.Ellipse(x, y, 5, 5, r.Randf() < 0.5f ? bone.Mid : bone.Dark);
                c.Set(x + 1, y + 1, bone.Light);
                c.Set(x + 2, y + 2, bone.Deep);
            }
        }

        if (skullX > 0)
        {
            Stamp(c, skulls[0], skullX, floor - 14, false);
        }
    }

    private static void Urns(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        Recess(c, true);
        int floor = c.Height - 3;
        StreetRamp clay = seed % 2 == 0 ? StreetRamp.Hex(0x8a5438) : StreetRamp.Hex(0x6a6a52);
        StreetPaint.Disc(c, 6, floor - 14, 11, 13, clay);
        c.Rect(9, floor - 17, 5, 4, clay.Mid);
        c.Rect(8, floor - 18, 7, 2, clay.Light);
        c.Rect(7, floor - 9, 9, 1, clay.Deep);
        if (seed < 2)
        {
            StreetPaint.Disc(c, 18, floor - 9, 8, 9, clay);
            c.Rect(20, floor - 11, 4, 3, clay.Mid);
        }
        else
        {
            // Dry flowers in a jar.
            c.Rect(19, floor - 7, 6, 7, StreetPalette.Glass.Mid);
            c.Line(21, floor - 7, 18, floor - 17, StreetPalette.BarkDead.Light);
            c.Line(22, floor - 7, 25, floor - 15, StreetPalette.BarkDead.Light);
            c.Rect(17, floor - 19, 3, 3, StreetPalette.Hex(0x8a3a3a));
            c.Rect(24, floor - 17, 3, 3, StreetPalette.Hex(0xa08a4a));
        }

        if (r.Randf() < 0.5f)
        {
            Cobweb(c, c.Width - 4, 8, -1);
        }
    }

    private static void SealedSlab(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int w = c.Width;
        int h = c.Height;
        StreetRamp slab = StreetRamp.Hex(0x847a68);
        c.Rect(0, 0, w, h, stone.Dark);
        StreetPaint.Slab(c, 2, 2, w - 4, h - 4, slab);
        Color cut = slab.Deep;
        if (seed % 2 == 0)
        {
            c.Rect((w / 2) - 1, 5, 2, 13, cut);
            c.Rect((w / 2) - 5, 8, 10, 2, cut);
        }
        else
        {
            c.Ellipse((w / 2) - 5, 5, 10, 10, cut);
            c.Ellipse((w / 2) - 3, 7, 6, 6, slab.Mid);
        }

        // Rows of lettering worn past reading.
        for (int y = h - 10; y < h - 4; y += 3)
        {
            for (int x = 6; x < w - 8; x += r.RandiRange(3, 5))
            {
                c.Rect(x, y, r.RandiRange(1, 3), 1, cut);
            }
        }

        if (seed >= 2)
        {
            StreetPaint.Crack(c, r.RandiRange(4, 12), 3, 22, dark, r, 1, 1);
        }

        StreetPaint.Blotch(c, r.RandiRange(6, w - 6), h - 4, 6, 4, StreetPalette.Leaf.Deep, r, 1.2f);
    }

    private static void EmptyNiche(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        Recess(c, seed % 2 == 0);
        int floor = c.Height - 3;
        Cobweb(c, 4, 6, 1);
        if (seed % 2 == 1)
        {
            Cobweb(c, c.Width - 5, 6, -1);
        }

        for (int i = 0; i < 9; i++)
        {
            c.Rect(r.RandiRange(5, c.Width - 9), floor - r.RandiRange(1, 3), r.RandiRange(1, 4), 1, bone.Dark);
        }

        if (seed >= 2)
        {
            Stamp(c, skulls[2], r.RandiRange(6, 14), floor - 9, r.Randf() < 0.5f);
        }
    }

    private static void Shroud(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        Recess(c, false);
        int floor = c.Height - 3;
        int w = c.Width;
        bool flip = seed % 2 == 1;
        // A body wound in cloth: head, chest, knees and feet, tied round.
        c.Ellipse(flip ? w - 19 : 7, floor - 13, 12, 11, shroud.Mid);
        c.Ellipse(flip ? w - 42 : 16, floor - 12, 26, 12, shroud.Mid);
        c.Ellipse(flip ? 14 : 34, floor - 10, 18, 9, shroud.Mid);
        c.Ellipse(flip ? 7 : w - 17, floor - 11, 10, 9, shroud.Dark);
        c.Rect(12, floor - 5, w - 24, 4, shroud.Dark);
        for (int x = 18; x < w - 12; x += 11)
        {
            c.Line(x, floor - 11, x + r.RandiRange(-2, 2), floor - 1, shroud.Deep);
        }

        c.Rect(flip ? w - 17 : 9, floor - 12, 7, 2, shroud.Light);
        c.Rect(flip ? w - 38 : 20, floor - 11, 14, 2, shroud.Light);
        if (seed >= 2)
        {
            // The cloth has rotted open over the face.
            Stamp(c, skulls[0], flip ? w - 18 : 7, floor - 12, false);
        }
    }

    private static void Crypt(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        Recess(c, false);
        int floor = c.Height - 3;
        int w = c.Width;
        // A rusted grate over a heap of bones.
        for (int i = 0; i < 26; i++)
        {
            int x = r.RandiRange(5, w - 16);
            int y = floor - r.RandiRange(2, 8);
            c.Line(x, y, x + r.RandiRange(6, 11), y + r.RandiRange(-3, 3), r.Randf() < 0.5f ? bone.Dark : bone.Mid);
        }

        Stamp(c, skulls[seed % 3], 14, floor - 13, false);
        Stamp(c, skulls[(seed + 1) % 3], w - 24, floor - 10, true);
        for (int x = 7; x < w - 4; x += 8)
        {
            int top = seed >= 2 && x > 28 && x < 40 ? 15 : 3;
            c.Rect(x, top, 2, c.Height - 6 - top, StreetPalette.Rust.Dark);
            c.Rect(x, top, 1, c.Height - 6 - top, StreetPalette.Rust.Mid);
        }

        c.Rect(3, 9, w - 6, 2, StreetPalette.Rust.Dark);
    }

    private static void Tomb(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int w = c.Width;
        int h = c.Height;
        StreetRamp rim = StreetRamp.Hex(0x8a8070);
        // A tall carved arch with a stone coffin set into it.
        c.Ellipse(2, 0, w - 4, 52, rim.Mid);
        c.Rect(2, 26, w - 4, h - 26, rim.Mid);
        c.Ellipse(11, 9, w - 22, 40, StreetPalette.Hex(0x17130f));
        c.Rect(11, 29, w - 22, h - 29, StreetPalette.Hex(0x17130f));
        for (int i = 1; i < 8; i++)
        {
            float a = Mathf.Pi + (i * Mathf.Pi / 8f);
            c.Line((w / 2) + (int)(MathF.Cos(a) * 28f), 29 + (int)(MathF.Sin(a) * 20f), (w / 2) + (int)(MathF.Cos(a) * 36f), 27 + (int)(MathF.Sin(a) * 26f), rim.Deep);
        }

        StreetPaint.Slab(c, 0, 40, 11, 5, rim);
        StreetPaint.Slab(c, w - 11, 40, 11, 5, rim);
        for (int y = 54; y < h - 6; y += 14)
        {
            c.Rect(2, y, 9, 1, rim.Deep);
            c.Rect(w - 11, y, 9, 1, rim.Deep);
        }

        // A relief over the coffin: cross, or a winged skull.
        if (seed % 2 == 0)
        {
            StreetPaint.Slab(c, (w / 2) - 3, 18, 6, 30, stone);
            StreetPaint.Slab(c, (w / 2) - 11, 26, 22, 6, stone);
        }
        else
        {
            c.Polygon([new(w / 2 - 6, 30), new(14, 20), new(18, 34), new(w / 2 - 6, 36)], stone.Mid);
            c.Polygon([new(w / 2 + 6, 30), new(w - 14, 20), new(w - 18, 34), new(w / 2 + 6, 36)], stone.Mid);
            Stamp(c, skulls[0], (w / 2) - 5, 27, false);
        }

        int top = h - 38;
        StreetPaint.Slab(c, 9, top, w - 18, 9, rim);
        StreetPaint.Slab(c, 14, top + 9, w - 28, 25, stone);
        for (int x = 20; x < w - 22; x += 13)
        {
            c.Frame(x, top + 14, 9, 14, stone.Deep);
        }

        StreetPaint.Slab(c, 9, h - 5, w - 18, 5, rim);
        if (seed >= 2)
        {
            // The lid has been pushed aside.
            c.Rect(w - 30, top, 18, 9, StreetPalette.Hex(0x17130f));
            c.Line(w - 30, top, w - 26, top + 8, rim.Light);
            Stamp(c, skulls[1], w - 26, top - 6, false);
        }
        else
        {
            foreach (int x in new[] { 16, w - 20 })
            {
                c.Rect(x, top - 7, 3, 7, paper);
                c.Set(x + 1, top - 9, StreetPalette.Hex(0xf0b040));
                c.Set(x + 1, top - 8, StreetPalette.Hex(0xf8e090));
            }
        }

        StreetPaint.Blotch(c, r.RandiRange(4, 10), r.RandiRange(50, h - 12), 6, 8, StreetPalette.Leaf.Deep, r, 1.2f);
    }

    private static void Angel(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int w = c.Width;
        int h = c.Height;
        StreetRamp carved = StreetRamp.Hex(0x92897a);
        // A stone figure with folded wings standing on a bracket.
        c.Polygon([new(w / 2 - 4, 26), new(3, 14), new(2, 52), new(10, 72), new(w / 2 - 2, 54)], carved.Dark);
        c.Polygon([new(w / 2 + 4, 26), new(w - 3, 14), new(w - 2, 52), new(w - 10, 72), new(w / 2 + 2, 54)], carved.Dark);
        for (int y = 24; y < 62; y += 7)
        {
            c.Line(5, y, 13, y + 6, carved.Mid);
            c.Line(w - 6, y, w - 14, y + 6, carved.Mid);
        }

        c.Polygon([new(w / 2 - 6, 24), new(w / 2 + 6, 24), new(w / 2 + 12, h - 14), new(w / 2 - 12, h - 14)], carved.Mid);
        for (int x = (w / 2) - 7; x <= (w / 2) + 7; x += 5)
        {
            c.Line(x, 46, x + ((x - (w / 2)) / 3), h - 15, carved.Dark);
        }

        StreetPaint.Disc(c, (w / 2) - 6, 11, 12, 13, carved);
        if (seed % 2 == 0)
        {
            // Head bowed, hands together.
            c.Rect((w / 2) - 4, 18, 8, 2, carved.Dark);
            c.Rect((w / 2) - 3, 32, 6, 9, carved.Light);
            c.Rect(w / 2, 32, 1, 9, carved.Deep);
        }
        else
        {
            // The head is gone and lies at the foot.
            for (int y = 8; y < 22; y++)
            {
                for (int x = (w / 2) - 7; x < (w / 2) + 7; x++)
                {
                    c.Put(x, y, new Color(0f, 0f, 0f, 0f));
                }
            }

            StreetPaint.Disc(c, (w / 2) + 7, h - 12, 11, 10, carved);
        }

        StreetPaint.Slab(c, (w / 2) - 16, h - 14, 32, 6, stone);
        StreetPaint.Slab(c, (w / 2) - 8, h - 8, 16, 8, stone);
        c.Outline(StreetPalette.Hex(0x1a1612));
        StreetPaint.Blotch(c, r.RandiRange(12, w - 12), r.RandiRange(40, h - 24), 4, 10, StreetPalette.Leaf.Dark, r, 1.2f);
    }

    /// <summary>Paints the pillar of a kind of tunnel at the size of the <c>tunnel_pillar</c> prop: a tiled steel column, a brick pier, a banded concrete column or a carved stone column.</summary>
    public static PixelCanvas Pillar(AccessType access, int look)
    {
        StreetPropDef def = StreetPropCatalog.Get("tunnel_pillar");
        PixelCanvas c = new(def.Width, def.Height);
        RandomNumberGenerator r = StreetPalette.Random(9400 + ((int)access * 13) + look);
        int w = c.Width;
        int gy = c.Height - 2;
        switch (access)
        {
            case AccessType.Subway:
                {
                    StreetRamp steel = StreetRamp.Hex(look % 2 == 0 ? 0x3e5a58 : 0x5a3e3a);
                    StreetPaint.Slab(c, 5, 2, w - 10, gy - 2, steel);
                    c.Rect(8, 2, 1, gy - 2, steel.Dark);
                    c.Rect(w - 9, 2, 1, gy - 2, steel.Dark);
                    for (int y = 6; y < gy - 36; y += 9)
                    {
                        c.Set(6, y, steel.Glint);
                        c.Set(w - 7, y, steel.Glint);
                    }

                    // Tiles clad the foot where people leaned.
                    for (int y = gy - 34; y < gy - 8; y += 6)
                    {
                        for (int x = 3; x < w - 4; x += 6)
                        {
                            StreetPaint.Slab(c, x, y, 5, 5, StreetRamp.Of(r.Randf() < 0.15f ? StreetPalette.Hex(0x55525a) : StreetPalette.Hex(0xa8aca0)));
                        }
                    }

                    StreetPaint.Slab(c, 1, gy - 8, w - 2, 9, StreetPalette.IronDark);
                    StreetPaint.Slab(c, 1, 0, w - 2, 5, StreetPalette.IronDark);
                    break;
                }

            case AccessType.Sewer:
                {
                    for (int y = 2; y < gy; y += 6)
                    {
                        int shift = (y / 6 % 2) * 4;
                        for (int x = 3 - shift; x < w - 3; x += 9)
                        {
                            int from = Math.Max(3, x);
                            int to = Math.Min(w - 3, x + 8);
                            if (to - from > 1)
                            {
                                StreetPaint.Slab(c, from, y, to - from, 5, StreetRamp.Of(StreetPalette.Hex(0x74503e).Lightened(r.RandfRange(0f, 0.12f))));
                            }
                        }
                    }

                    StreetPaint.Slab(c, 1, 0, w - 2, 7, stone);
                    StreetPaint.Slab(c, 1, gy - 10, w - 2, 11, stone);
                    StreetPaint.Blotch(c, 8, gy - 14, 6, 12, StreetPalette.Leaf.Dark, r, 1.2f);
                    break;
                }

            case AccessType.LargeSewer:
                {
                    StreetPaint.Cyl(c, 3, 2, w - 6, gy - 2, StreetRamp.Hex(0x6a6c72));
                    for (int y = gy - 30; y < gy - 14; y += 4)
                    {
                        c.Rect(3, y, w - 6, 2, y / 4 % 2 == 0 ? StreetPalette.Hex(0xc8a840) : StreetPalette.Soot);
                    }

                    StreetPaint.Slab(c, 1, 0, w - 2, 6, StreetPalette.IronDark);
                    StreetPaint.Slab(c, 1, gy - 8, w - 2, 9, StreetPalette.IronDark);
                    c.Rect(3, gy - 13, w - 6, 5, new Color(0.18f, 0.26f, 0.14f, 0.7f));
                    StreetPaint.Crack(c, 8, 20, 18, StreetPalette.Soot, r);
                    break;
                }

            default:
                {
                    StreetPaint.Cyl(c, 4, 8, w - 8, gy - 16, StreetRamp.Hex(0x847a68));
                    for (int x = 7; x < w - 5; x += 4)
                    {
                        c.Rect(x, 14, 1, gy - 30, new Color(0f, 0f, 0f, 0.28f));
                    }

                    StreetPaint.Slab(c, 0, 0, w, 5, StreetRamp.Hex(0x92897a));
                    StreetPaint.Slab(c, 2, 5, w - 4, 6, StreetRamp.Hex(0x847a68));
                    StreetPaint.Slab(c, 2, gy - 12, w - 4, 6, StreetRamp.Hex(0x847a68));
                    StreetPaint.Slab(c, 0, gy - 6, w, 7, StreetRamp.Hex(0x92897a));
                    if (look % 3 == 1)
                    {
                        Stamp(c, skulls[0], (w / 2) - 5, 44, false);
                    }

                    StreetPaint.Crack(c, 9, 24, 30, StreetPalette.Hex(0x2a241e), r);
                    break;
                }
        }

        c.Outline(StreetPalette.Outline);
        return c;
    }
}
