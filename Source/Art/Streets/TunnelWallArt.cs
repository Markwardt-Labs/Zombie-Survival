namespace Markwardt.ZombieSurvival;

/// <summary>Paints the set pieces of the tunnel walls (<see cref="TunnelWall"/>) and the pillars of each kind of tunnel. Station names are the only lettering.</summary>
internal static partial class TunnelWallArt
{
    private static readonly Dictionary<string, Action<PixelCanvas, RandomNumberGenerator, int>> painters = new()
    {
        ["sub_vent"] = Vent,
        ["sub_junction"] = Junction,
        ["sub_sign"] = Sign,
        ["sub_map"] = Map,
        ["sub_posters"] = Posters,
        ["sub_clock"] = Clock,
        ["sub_broken"] = BrokenTiles,
        ["sub_door"] = ServiceDoor,
        ["sub_refuge"] = Refuge,
        ["sub_tag"] = Tag,
        ["sub_phone"] = Phone,
        ["sew_window"] = DrainWindow,
        ["sew_marks"] = ChalkMarks,
        ["sew_slime"] = Slime,
        ["sew_valve"] = Valve,
        ["sew_collapse"] = Collapse,
        ["sew_outfall"] = Outfall,
        ["sew_arch"] = BrickedArch,
        ["sew_ladder"] = Ladder,
        ["lsw_catwalk"] = Catwalk,
        ["lsw_hatch"] = Hatch,
        ["lsw_plate"] = Plate,
        ["lsw_rust"] = RustStreak,
        ["lsw_gauge"] = Gauge,
        ["lsw_sluice"] = Sluice,
        ["lsw_pipes"] = Pipes,
        ["cat_skulls"] = Skulls,
        ["cat_bones"] = Bones,
        ["cat_urns"] = Urns,
        ["cat_sealed"] = SealedSlab,
        ["cat_empty"] = EmptyNiche,
        ["cat_shroud"] = Shroud,
        ["cat_crypt"] = Crypt,
        ["cat_tomb"] = Tomb,
        ["cat_angel"] = Angel,
    };

    private static readonly string[] stations = ["CITY HALL", "MARKET ST", "RIVERSIDE", "UNION SQ", "OLD MILL", "CENTRAL", "HARBOR RD", "ELM PARK"];

    private static readonly Color[] inks = [StreetPalette.Hex(0xc2483e), StreetPalette.Hex(0x3f78b0), StreetPalette.Hex(0xd0a436), StreetPalette.Hex(0x4f9a62), StreetPalette.Hex(0x8a5aa0), StreetPalette.Hex(0xd47634)];

    private static readonly Color paper = StreetPalette.Hex(0xcfc8b4);

    private static readonly Color dark = StreetPalette.Hex(0x14121a);

    private static readonly StreetRamp stone = StreetRamp.Hex(0x6e6456);

    private static readonly StreetRamp bone = StreetRamp.Hex(0xb8ac8c);

    private static readonly StreetRamp shroud = StreetRamp.Hex(0x9a9078);

    /// <summary>Returns whether a wall piece has a painter.</summary>
    public static bool HasPainter(string id)
        => painters.ContainsKey(id);

    /// <summary>Paints one wall piece in one of its looks, deterministic for both.</summary>
    public static PixelCanvas Paint(string id, int look)
    {
        TunnelWallDef def = TunnelWall.Get(id);
        PixelCanvas canvas = new(def.Width, def.Height);
        int seed = look % TunnelWall.Variants;
        RandomNumberGenerator random = StreetPalette.Random(9100 + (id.Aggregate(17, (h, c) => (h * 31) + c) & 0xffff) + (seed * 977));
        painters[id](canvas, random, seed);
        return canvas;
    }

    private static void Text(PixelCanvas c, string text, int x, int y, Color color)
    {
        foreach (char letter in text)
        {
            if (PixelFont.Rows(letter) is { } rows)
            {
                for (int row = 0; row < rows.Length; row++)
                {
                    for (int col = 0; col < rows[row].Length; col++)
                    {
                        if (rows[row][col] == '#')
                        {
                            c.Set(x + col, y + row, color);
                        }
                    }
                }
            }

            x += PixelFont.GlyphWidth(letter) + 1;
        }
    }

    // ---- Subway ----

    private static void Vent(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        _ = seed;
        StreetPaint.Slab(c, 0, 0, c.Width, c.Height, StreetPalette.IronDark);
        for (int y = 3; y < c.Height - 3; y += 4)
        {
            c.Rect(3, y, c.Width - 6, 2, dark);
            c.Rect(3, y + 2, c.Width - 6, 1, StreetPalette.Steel.Dark);
        }

        foreach (int x in new[] { 1, c.Width - 3 })
        {
            c.Set(x, 1, StreetPalette.Steel.Light);
            c.Set(x, c.Height - 3, StreetPalette.Steel.Light);
        }

        StreetPaint.Blotch(c, r.RandiRange(8, c.Width - 8), c.Height - 5, 6, 4, StreetPalette.Soot, r, 1f);
    }

    private static void Junction(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        StreetRamp box = seed % 2 == 0 ? StreetRamp.Hex(0x6a7268) : StreetRamp.Hex(0x7a7a80);
        c.Line(8, 0, 8, 6, StreetPalette.Rubber.Mid, 2);
        c.Line(26, 0, 26, 6, StreetPalette.Rubber.Mid, 2);
        StreetPaint.Slab(c, 3, 5, 30, c.Height - 7, box);
        c.Rect(17, 6, 1, c.Height - 9, box.Deep);
        c.Rect(7, 10, 6, 4, StreetPalette.Hex(0xd0b030));
        c.Rect(9, 11, 2, 2, dark);
        c.Set(22, 11, StreetPalette.RedLight);
        c.Set(26, 11, StreetPalette.Hex(0x4f9a62));

        // A cable torn loose hangs from the side.
        c.Line(32, 10, 37, 15, StreetPalette.Rubber.Mid);
        c.Line(37, 15, 36 + r.RandiRange(-1, 2), c.Height - 1, StreetPalette.Rubber.Mid);
    }

    private static void Sign(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        Color enamel = (seed % 4) switch { 0 => StreetPalette.Hex(0x2a4a78), 1 => StreetPalette.Hex(0x2a5c48), 2 => StreetPalette.Hex(0x7a2e2c), _ => StreetPalette.Hex(0x34343e) };
        c.Rect(0, 0, c.Width, c.Height, StreetPalette.Steel.Dark);
        c.Rect(2, 2, c.Width - 4, c.Height - 4, enamel);
        c.Frame(3, 3, c.Width - 6, c.Height - 6, paper.Darkened(0.2f));
        string name = stations[(seed + r.RandiRange(0, stations.Length - 1)) % stations.Length];
        int width = (name.Sum(ch => PixelFont.GlyphWidth(ch) + 1) - 1);
        PixelCanvas small = new(width, PixelFont.Height);
        Text(small, name, 0, 0, paper);
        for (int y = 0; y < small.Height * 2; y++)
        {
            for (int x = 0; x < small.Width * 2; x++)
            {
                c.Set(((c.Width - (small.Width * 2)) / 2) + x, 6 + y, small.Get(x / 2, y / 2));
            }
        }

        // Chips of enamel and a streak of rust from a bolt.
        for (int i = 0; i < 4; i++)
        {
            c.Rect(r.RandiRange(4, c.Width - 8), r.RandiRange(2, 1) == 1 ? 3 : c.Height - 5, r.RandiRange(2, 4), 2, StreetPalette.RustDeep.Mid);
        }

        c.Rect(c.Width - 7, 4, 1, c.Height - 8, StreetPalette.Rust.Dark.WithAlpha(0.8f));
    }

    private static void Map(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        StreetPaint.Slab(c, 0, 0, c.Width, c.Height, StreetPalette.IronDark);
        c.Rect(3, 3, c.Width - 6, c.Height - 6, paper);
        c.Rect(3, 3, c.Width - 6, 6, StreetPalette.Hex(0x2a4a78));
        Text(c, "METRO", (c.Width - 19) / 2, 4, paper);
        // Three lines cross the city, each with its stations.
        for (int line = 0; line < 3; line++)
        {
            Color ink = inks[(seed + line) % inks.Length];
            int y0 = 13 + (line * 9) + r.RandiRange(0, 3);
            int bendX = r.RandiRange(18, c.Width - 22);
            int y1 = Math.Clamp(y0 + r.RandiRange(-12, 12), 13, c.Height - 8);
            c.Line(6, y0, bendX, y0, ink, 2);
            c.Line(bendX, y0, bendX + Math.Abs(y1 - y0), y1, ink, 2);
            c.Line(bendX + Math.Abs(y1 - y0), y1, c.Width - 7, y1, ink, 2);
            for (int x = 10; x < c.Width - 8; x += 12)
            {
                int y = x <= bendX ? y0 : x >= bendX + Math.Abs(y1 - y0) ? y1 : y0 + (int)((x - bendX) * Math.Sign(y1 - y0));
                c.Rect(x - 1, y - 1, 3, 3, dark);
                c.Set(x, y, paper);
            }
        }

        // Someone circled a way out in red and the glass is cracked across it.
        int cx = r.RandiRange(14, c.Width - 16);
        int cy = r.RandiRange(18, c.Height - 12);
        c.Frame(cx - 4, cy - 4, 9, 9, StreetPalette.RedLight);
        c.Line(c.Width - 4, 4, c.Width / 2, c.Height / 2, new Color(1f, 1f, 1f, 0.5f));
        c.Line(c.Width / 2, c.Height / 2, c.Width / 2 - 8, c.Height - 4, new Color(1f, 1f, 1f, 0.35f));
    }

    private static void Posters(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        for (int i = 0; i < 3; i++)
        {
            int x = i * 40;
            StreetPaint.Slab(c, x, 0, 36, c.Height, StreetPalette.IronDark);
            c.Rect(x + 2, 2, 32, c.Height - 4, paper.Darkened(r.RandfRange(0f, 0.15f)));
            Color ink = inks[(seed + (i * 2) + r.RandiRange(0, 1)) % inks.Length];
            switch ((seed + i) % 4)
            {
                case 0:
                    // A bottle on a field of colour.
                    c.Rect(x + 3, 3, 30, 28, ink);
                    c.Rect(x + 15, 7, 6, 5, paper);
                    c.Rect(x + 13, 12, 10, 18, paper);
                    c.Rect(x + 13, 18, 10, 5, ink.Darkened(0.4f));
                    break;
                case 1:
                    // A sunny hill: a holiday nobody will take.
                    c.Rect(x + 3, 3, 30, 24, StreetPalette.Hex(0x7ab0cc));
                    c.Ellipse(x + 21, 6, 9, 9, StreetPalette.Hex(0xe8c050));
                    c.Polygon([new(x + 3, 27), new(x + 14, 13), new(x + 26, 27)], ink.Darkened(0.2f));
                    c.Polygon([new(x + 14, 27), new(x + 26, 18), new(x + 33, 27)], StreetPalette.Hex(0x4f7a4a));
                    break;
                case 2:
                    // A face looking out of a film bill.
                    c.Rect(x + 3, 3, 30, 28, dark.Lightened(0.1f));
                    c.Ellipse(x + 10, 8, 16, 20, StreetPalette.Hex(0xc89470));
                    c.Rect(x + 10, 8, 16, 6, ink.Darkened(0.5f));
                    c.Rect(x + 14, 16, 3, 2, dark);
                    c.Rect(x + 21, 16, 3, 2, dark);
                    c.Rect(x + 15, 23, 7, 2, StreetPalette.Blood);
                    break;
                default:
                    // A health notice: a cross and a masked head.
                    c.Rect(x + 14, 6, 8, 20, StreetPalette.RedLight);
                    c.Rect(x + 8, 12, 20, 8, StreetPalette.RedLight);
                    break;
            }

            for (int line = 0; line < 3; line++)
            {
                c.Rect(x + 5, 33 + (line * 3), r.RandiRange(12, 26), 1, dark.Lightened(0.3f));
            }

            // A corner torn away to the paste beneath.
            if (r.Randf() < 0.7f)
            {
                int w = r.RandiRange(8, 18);
                int h = r.RandiRange(8, 20);
                bool left = r.Randf() < 0.5f;
                int tx = left ? x + 2 : x + 34;
                int dir = left ? 1 : -1;
                for (int row = 0; row < h; row++)
                {
                    int span = Math.Max(0, w - (row * w / h) + r.RandiRange(-1, 1));
                    c.Rect(left ? tx : tx - span, c.Height - 3 - row, span, 1, StreetPalette.WoodGrey.Dark);
                }

                c.Set(tx + (dir * w), c.Height - 3, paper);
            }
        }
    }

    private static void Clock(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        _ = seed;
        c.Rect(10, 0, 4, 8, StreetPalette.Iron.Dark);
        c.Rect(6, 6, 12, 3, StreetPalette.Iron.Mid);
        StreetPaint.Disc(c, 0, 8, 24, 24, StreetPalette.Iron);
        c.Ellipse(3, 11, 18, 18, paper);
        for (int i = 0; i < 12; i++)
        {
            float a = i * Mathf.Tau / 12f;
            c.Set(12 + (int)MathF.Round(MathF.Cos(a) * 7.5f), 20 + (int)MathF.Round(MathF.Sin(a) * 7.5f), dark);
        }

        float hour = r.RandfRange(0f, Mathf.Tau);
        float minute = r.RandfRange(0f, Mathf.Tau);
        c.Line(12, 20, 12 + (int)(MathF.Cos(hour) * 4f), 20 + (int)(MathF.Sin(hour) * 4f), dark, 2);
        c.Line(12, 20, 12 + (int)(MathF.Cos(minute) * 7f), 20 + (int)(MathF.Sin(minute) * 7f), dark);
        c.Line(5, 13, 13, 21, new Color(1f, 1f, 1f, 0.5f));
        c.Rect(11, 32, 2, 2, StreetPalette.Iron.Dark);
    }

    private static void BrokenTiles(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        _ = seed;
        Color concrete = StreetPalette.Hex(0x55525a);
        int w = c.Width;
        int h = c.Height;
        // Single tiles have dropped here and there around a bigger bare patch.
        for (int row = 0; row < 5; row++)
        {
            for (int col = 0; col < 7; col++)
            {
                float dx = (col - 3f) / 3.5f;
                float dy = (row - 2f) / 2.5f;
                if (r.Randf() > (dx * dx) + (dy * dy))
                {
                    c.Rect(col * 8, row * 9, 8, 9, concrete);
                }
            }
        }

        for (int i = 0; i < 80; i++)
        {
            int x = r.RandiRange(0, w - 1);
            int y = r.RandiRange(0, h - 1);
            if (c.Get(x, y).A > 0f)
            {
                c.Set(x, y, r.Randf() < 0.5f ? concrete.Darkened(0.3f) : concrete.Lightened(0.15f));
            }
        }

        StreetPaint.Crack(c, 12, 12, 26, dark, r, 1, 1);
        c.Line(18, 14, 18, 36, StreetPalette.Rust.Mid);
        c.Line(34, 8, 36, 32, StreetPalette.Rust.Mid);
        c.Line(14, 24, 42, 22, StreetPalette.Rust.Dark);
        c.Outline(StreetPalette.Hex(0x101418));
        for (int i = 0; i < 5; i++)
        {
            c.Rect(r.RandiRange(4, w - 10), h - r.RandiRange(1, 3), r.RandiRange(4, 8), 2, StreetPalette.Hex(0x4a6260));
        }
    }

    private static void ServiceDoor(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        StreetRamp steel = (seed % 3) switch { 0 => StreetRamp.Hex(0x5a6a68), 1 => StreetRamp.Hex(0x6a5648), _ => StreetRamp.Hex(0x57606e) };
        int h = c.Height;
        c.Rect(0, 0, c.Width, h, StreetPalette.Concrete.Dark);
        c.Rect(0, 0, c.Width, 2, StreetPalette.Concrete.Mid);
        if (seed % 4 == 3)
        {
            // Forced open: darkness behind a door hanging ajar.
            c.Rect(3, 3, 34, h - 3, dark);
            StreetPaint.Slab(c, 3, 3, 14, h - 3, steel);
            c.Rect(13, h / 2, 2, 5, StreetPalette.Steel.Light);
            return;
        }

        StreetPaint.Slab(c, 3, 3, 34, h - 3, steel);
        c.Frame(7, 8, 26, 20, steel.Dark);
        c.Frame(7, 33, 26, h - 40, steel.Dark);
        c.Polygon([new(20, 12), new(28, 25), new(12, 25)], StreetPalette.Hex(0xd0b030));
        c.Rect(19, 16, 2, 5, dark);
        c.Rect(19, 22, 2, 2, dark);
        c.Rect(30, 31, 3, 8, StreetPalette.Steel.Light);
        StreetPaint.Blotch(c, 8 + r.RandiRange(0, 22), h - 8, 6, 8, StreetPalette.Rust.Mid, r, 1f);
        c.Rect(3, h - 2, 34, 2, dark);
    }

    private static void Refuge(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int w = c.Width;
        int h = c.Height;
        c.Ellipse(0, 0, w, 24, StreetPalette.Concrete.Mid);
        c.Rect(0, 12, w, h - 12, StreetPalette.Concrete.Mid);
        c.Ellipse(4, 4, w - 8, 20, dark);
        c.Rect(4, 14, w - 8, h - 14, dark);
        c.Rect(0, 12, 2, h - 12, StreetPalette.Concrete.Light);
        if (seed % 2 == 0)
        {
            // A fire extinguisher left on its hook.
            StreetPaint.Cyl(c, 16, h - 26, 8, 22, StreetRamp.Hex(0xa8352e));
            c.Rect(18, h - 30, 4, 4, StreetPalette.Iron.Dark);
            c.Line(21, h - 29, 27, h - 20, StreetPalette.Rubber.Mid);
        }
        else
        {
            // A blanket and a bottle: somebody slept here.
            StreetPaint.Puff(c, 18, h - 6, 13, 6, StreetRamp.Hex(0x7a5a4a));
            c.Rect(31, h - 12, 3, 9, StreetPalette.Hex(0x4f8a5a));
            c.Rect(32, h - 15, 1, 3, StreetPalette.Hex(0x4f8a5a));
        }

        c.Rect(0, h - 3, w, 3, StreetPalette.Concrete.Dark);
        StreetPaint.Blotch(c, r.RandiRange(6, 30), 6, 4, 3, StreetPalette.Leaf.Dark, r, 1f);
    }

    private static void Tag(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        Color ink = inks[(seed + 1) % inks.Length];
        Color second = inks[(seed + 3) % inks.Length];
        int x = 4;
        // Bubble letters that never spell anything.
        for (int i = 0; i < 5; i++)
        {
            int w = r.RandiRange(12, 17);
            int y = r.RandiRange(4, 10);
            int h = r.RandiRange(18, 22);
            c.Ellipse(x, y, w, h, ink);
            c.Ellipse(x + 3, y + 4, w - 7, h / 3, second);
            c.Rect(x + (w / 2), y + (h / 2), 2, h / 2, ink);
            if (r.Randf() < 0.5f)
            {
                c.Rect(x + r.RandiRange(2, w - 3), y + h - 2, 1, r.RandiRange(3, 8), ink.Darkened(0.2f));
            }

            x += w - 1;
        }

        c.Outline(dark);
        c.Line(2, c.Height - 4, Math.Min(c.Width - 2, x + 4), c.Height - 7, paper.Darkened(0.1f));
    }

    private static void Phone(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        _ = seed;
        StreetRamp red = StreetRamp.Hex(0xa83a30);
        StreetPaint.Slab(c, 1, 2, 22, 30, red);
        c.Rect(4, 5, 16, 5, paper);
        Text(c, "SOS", 7, 5, red.Deep);
        c.Rect(4, 12, 16, 17, dark);

        // The handset hangs off its cord.
        int drop = r.RandiRange(0, 3);
        c.Line(8, 16, 5, 33 + drop, StreetPalette.Rubber.Light);
        c.Line(5, 33 + drop, 12, 34, StreetPalette.Rubber.Light);
        c.Rect(11, 33, 9, 4, StreetPalette.Rubber.Mid);
        c.Rect(13, 15, 4, 8, StreetPalette.Steel.Mid);
    }

    // ---- Sewer ----

    private static void DrainWindow(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        _ = seed;
        StreetPaint.Slab(c, 0, 0, c.Width, c.Height, stone);
        c.Rect(4, 4, c.Width - 8, c.Height - 8, dark);
        for (int x = 8; x < c.Width - 5; x += 7)
        {
            c.Rect(x, 4, 2, c.Height - 8, StreetPalette.Rust.Dark);
            c.Set(x, 4, StreetPalette.Rust.Light);
        }

        c.Rect(4, c.Height / 2, c.Width - 8, 2, StreetPalette.Rust.Mid);
        StreetPaint.Blotch(c, r.RandiRange(8, c.Width - 8), c.Height - 3, 8, 4, StreetPalette.Leaf.Dark, r, 1f);
    }

    private static void ChalkMarks(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        Color chalk = new(0.86f, 0.86f, 0.8f, 0.85f);
        if (seed % 2 == 0)
        {
            // Days counted in fives and an arrow to the way out.
            for (int group = 0; group < 3; group++)
            {
                int x = 2 + (group * 15);
                for (int i = 0; i < 4; i++)
                {
                    c.Line(x + (i * 3), 2, x + (i * 3) + r.RandiRange(-1, 0), 10, chalk);
                }

                c.Line(x - 1, 9, x + 11, 3, chalk);
            }

            c.Line(6, 17, 34, 17, chalk);
            c.Line(34, 17, 28, 13, chalk);
            c.Line(34, 17, 28, 21, chalk);
        }
        else
        {
            // A ring crossed through: do not go this way.
            c.Line(8, 3, 15, 3, chalk);
            c.Line(15, 3, 20, 10, chalk);
            c.Line(20, 10, 15, 18, chalk);
            c.Line(15, 18, 8, 18, chalk);
            c.Line(8, 18, 3, 10, chalk);
            c.Line(3, 10, 8, 3, chalk);
            c.Line(3, 19, 21, 2, chalk);
            Text(c, "BAD", 26, 8, chalk);
            c.Line(26, 15, 40, 15, chalk);
        }
    }

    private static void Slime(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        StreetRamp slime = seed % 2 == 0 ? StreetRamp.Hex(0x4a6a3c) : StreetRamp.Hex(0x5c6a34);
        c.Rect(0, 0, c.Width, 4, slime.Dark);
        for (int x = 1; x < c.Width - 2; x += r.RandiRange(3, 5))
        {
            int h = r.RandiRange(8, c.Height - 4);
            c.Rect(x, 2, 2, h, slime.Mid);
            c.Rect(x, 2, 1, h - 3, slime.Light);
            c.Ellipse(x - 1, h, 4, 5, slime.Mid);
            c.Set(x, h + 2, slime.Glint);
        }

        StreetPaint.Blotch(c, c.Width / 2, 4, c.Width / 2, 6, slime.Deep, r, 1.2f);
    }

    private static void Valve(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        StreetRamp pipe = StreetRamp.Hex(0x5a5048);
        StreetPaint.HCyl(c, 0, 26, c.Width, 12, pipe);
        StreetPaint.Cyl(c, 18, 26, 12, 22, pipe);
        StreetPaint.Slab(c, 14, 23, 20, 5, StreetPalette.Iron);
        StreetRamp red = seed % 2 == 0 ? StreetRamp.Hex(0xa03a2c) : StreetRamp.Hex(0xb08a28);
        c.Rect(23, 14, 2, 10, StreetPalette.Steel.Dark);
        c.Ellipse(11, 1, 26, 26, red.Mid);
        c.Ellipse(14, 4, 20, 20, new Color(0f, 0f, 0f, 0.7f));
        c.Line(24, 3, 24, 25, red.Light, 2);
        c.Line(13, 14, 35, 14, red.Light, 2);
        StreetPaint.Disc(c, 20, 10, 9, 9, red);
        StreetPaint.Disc(c, 37, 17, 10, 10, StreetPalette.Steel);
        c.Ellipse(39, 19, 6, 6, paper);
        c.Line(42, 22, 44, 20, StreetPalette.RedLight);
        StreetPaint.Blotch(c, r.RandiRange(4, 12), 32, 5, 4, StreetPalette.Rust.Light, r, 1f);
    }

    private static void Collapse(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        _ = seed;
        StreetRamp earth = StreetRamp.Hex(0x4a3628);
        int w = c.Width;
        int h = c.Height;
        c.Polygon([new(10, 4), new(34, 0), new(52, 10), new(w - 2, 28), new(50, h - 8), new(22, h - 6), new(4, 32), new(8, 16)], earth.Dark);
        c.Polygon([new(16, 10), new(36, 6), new(48, 22), new(40, 36), new(18, 34), new(12, 22)], dark.Lightened(0.04f));
        for (int i = 0; i < 70; i++)
        {
            int x = r.RandiRange(4, w - 5);
            int y = r.RandiRange(2, h - 9);
            if (c.Get(x, y) == earth.Dark)
            {
                c.Rect(x, y, 2, 2, r.Randf() < 0.5f ? earth.Mid : earth.Deep);
            }
        }

        // Roots reach in and the fallen bricks lie in a heap at the foot.
        c.Line(30, 2, 26, 18, StreetPalette.Bark.Mid);
        c.Line(26, 18, 29, 28, StreetPalette.Bark.Mid);
        c.Line(42, 8, 38, 20, StreetPalette.Bark.Dark);
        for (int i = 0; i < 14; i++)
        {
            int x = r.RandiRange(4, w - 14);
            int y = h - r.RandiRange(4, 11) + (Math.Abs(x - 26) / 9);
            StreetPaint.Slab(c, x, y, 9, 4, StreetRamp.Hex(0x6a4434));
        }
    }

    private static void Outfall(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        StreetRamp brick = StreetRamp.Hex(0x7a5240);
        int h = c.Height;
        StreetPaint.Disc(c, 3, 0, 52, 52, brick);
        for (int i = 0; i < 16; i++)
        {
            float a = i * Mathf.Tau / 16f;
            c.Line(29 + (int)(MathF.Cos(a) * 19f), 26 + (int)(MathF.Sin(a) * 19f), 29 + (int)(MathF.Cos(a) * 25f), 26 + (int)(MathF.Sin(a) * 25f), brick.Deep);
        }

        c.Ellipse(10, 7, 38, 38, dark);
        if (seed % 4 != 3)
        {
            for (int x = 15; x < 46; x += 7)
            {
                int half = (int)MathF.Sqrt(Math.Max(0f, 361f - ((x - 29) * (x - 29))));
                c.Rect(x, 26 - half, 2, half * 2, StreetPalette.Rust.Dark);
                c.Rect(x, 26 - half, 1, half * 2, StreetPalette.Rust.Mid);
            }
        }

        // Foul water runs over the lip and down the wall.
        Color water = new(0.42f, 0.58f, 0.44f, 0.8f);
        c.Rect(19, 42, 20, 3, water);
        for (int x = 22; x < 37; x++)
        {
            int len = h - 44 - (r.RandiRange(0, 3));
            c.Rect(x, 44, 1, len, x % 3 == 0 ? water.Lightened(0.35f) : water);
        }

        c.Rect(17, h - 3, 25, 2, water.Lightened(0.45f));
        StreetPaint.Blotch(c, 14, 40, 7, 10, StreetPalette.Leaf.Dark, r, 1.1f);
    }

    private static void BrickedArch(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        StreetRamp rim = StreetRamp.Hex(0x6e6456);
        int w = c.Width;
        int h = c.Height;
        c.Ellipse(0, 0, w, 40, rim.Mid);
        c.Rect(0, 20, w, h - 20, rim.Mid);
        c.Ellipse(6, 6, w - 12, 32, dark.Lightened(0.06f));
        c.Rect(6, 22, w - 12, h - 22, dark.Lightened(0.06f));
        // Newer, paler brickwork fills the opening, broken at the top in some.
        int skip = seed % 2 == 0 ? 0 : 3;
        for (int y = 12 + (skip * 6); y < h - 4; y += 6)
        {
            int shift = (y / 6 % 2) * 6;
            for (int x = 6 - shift; x < w - 6; x += 12)
            {
                int from = Math.Max(7, x);
                int to = Math.Min(w - 7, x + 11);
                if (to - from > 2 && (y > 22 || Math.Abs(((from + to) / 2) - (w / 2)) < (y - 6) + 6))
                {
                    StreetPaint.Slab(c, from, y, to - from, 5, StreetRamp.Of(StreetPalette.Hex(0x8a6450).Lightened(r.RandfRange(-0.0f, 0.12f))));
                }
            }
        }

        for (int y = 24; y < h; y += 10)
        {
            c.Rect(0, y, 6, 1, rim.Deep);
            c.Rect(w - 6, y, 6, 1, rim.Deep);
        }

        c.Rect((w / 2) - 5, 0, 10, 8, rim.Light);
        StreetPaint.Blotch(c, r.RandiRange(10, w - 10), h - 8, 10, 8, StreetPalette.Leaf.Dark, r, 1.2f);
    }

    private static void Ladder(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int h = c.Height;
        // A shaft of daylight falls from a manhole whose lid is shifted aside.
        for (int y = 6; y < h; y++)
        {
            float t = (y - 6) / (float)(h - 6);
            int half = 9 + (int)(t * 8f);
            c.Rect(17 - half, y, half * 2, 1, new Color(0.72f, 0.82f, 0.9f, 0.2f * (1f - (t * 0.8f))));
        }

        c.Ellipse(5, 0, 24, 10, dark);
        c.Ellipse(9, 2, 18, 6, StreetPalette.Hex(0xb8cad8));
        c.Ellipse(2, 1, 18, 7, StreetPalette.Iron.Mid);
        StreetRamp iron = seed % 2 == 0 ? StreetPalette.Rust : StreetPalette.Steel;
        int missing = r.RandiRange(4, 8);
        int rung = 0;
        for (int y = 14; y < h - 4; y += 10)
        {
            rung++;
            if (rung == missing)
            {
                c.Rect(9, y, 3, 2, iron.Dark);
                continue;
            }

            c.Rect(9, y, 16, 2, iron.Mid);
            c.Rect(9, y, 16, 1, iron.Light);
            c.Rect(9, y, 2, 5, iron.Dark);
            c.Rect(23, y, 2, 5, iron.Dark);
        }
    }

    // ---- Large sewer ----

    private static void Catwalk(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int w = c.Width;
        StreetRamp iron = StreetPalette.Iron;
        StreetPaint.Slab(c, 0, 22, w, 6, StreetPalette.IronDark);
        for (int x = 3; x < w - 2; x += 5)
        {
            c.Rect(x, 24, 2, 2, dark);
        }

        for (int x = 2; x < w; x += 20)
        {
            c.Rect(x, 4, 2, 18, iron.Mid);
            c.Rect(x, 4, 1, 18, iron.Light);
        }

        // The rail is bent where something went over it.
        int bend = seed % 2 == 0 ? r.RandiRange(40, 80) : -100;
        for (int x = 0; x < w; x++)
        {
            int sag = Math.Max(0, 9 - (Math.Abs(x - bend) / 2));
            c.Rect(x, 4 + sag, 1, 2, iron.Light);
        }

        c.Rect(0, 13, w, 1, iron.Dark);
        c.Line(8, 28, 20, c.Height - 1, iron.Dark, 2);
        c.Line(w - 10, 28, w - 22, c.Height - 1, iron.Dark, 2);
        StreetPaint.Blotch(c, r.RandiRange(20, w - 20), 25, 14, 3, StreetPalette.Rust.Mid, r, 1f);
    }

    private static void Hatch(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        StreetRamp steel = seed % 2 == 0 ? StreetRamp.Hex(0x6a6e78) : StreetRamp.Hex(0x7a6450);
        StreetPaint.Disc(c, 0, 0, 38, 38, steel);
        c.Ellipse(5, 5, 28, 28, steel.Dark);
        c.Ellipse(6, 6, 25, 25, steel.Mid);
        for (int i = 0; i < 8; i++)
        {
            float a = i * Mathf.Tau / 8f;
            c.Rect(18 + (int)(MathF.Cos(a) * 15.5f), 18 + (int)(MathF.Sin(a) * 15.5f), 2, 2, steel.Glint);
        }

        c.Line(12, 19, 26, 19, StreetPalette.IronDark.Dark, 2);
        c.Line(19, 12, 19, 26, StreetPalette.IronDark.Dark, 2);
        StreetPaint.Disc(c, 15, 15, 9, 9, StreetPalette.Iron);
        StreetPaint.Blotch(c, r.RandiRange(10, 28), 30, 6, 5, StreetPalette.Rust.Mid, r, 1f);
    }

    private static void Plate(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        Color yellow = StreetPalette.Hex(0xc8a830);
        c.Rect(0, 0, c.Width, c.Height, dark);
        c.Rect(2, 2, c.Width - 4, c.Height - 4, yellow);
        if (seed % 2 == 0)
        {
            c.Polygon([new(17, 4), new(28, 22), new(6, 22)], dark);
            c.Rect(16, 11, 2, 6, yellow);
            c.Rect(16, 19, 2, 2, yellow);
        }
        else
        {
            // A swimmer struck through.
            c.Ellipse(13, 5, 7, 7, dark);
            c.Line(9, 16, 25, 13, dark, 3);
            c.Rect(5, 20, 24, 2, dark);
            c.Line(5, 24, 29, 4, StreetPalette.RedLight, 2);
        }

        StreetPaint.Blotch(c, r.RandiRange(4, 28), r.RandiRange(3, 24), 4, 3, StreetPalette.Rust.Dark, r, 1f);
    }

    private static void RustStreak(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        _ = seed;
        StreetPaint.Disc(c, 9, 0, 12, 12, StreetPalette.RustDeep);
        c.Ellipse(12, 3, 6, 6, dark);
        for (int i = 0; i < 9; i++)
        {
            int x = 10 + r.RandiRange(0, 10);
            int length = r.RandiRange(20, c.Height - 12);
            Color tone = (i % 2 == 0 ? StreetPalette.Rust.Mid : StreetPalette.Rust.Dark).WithAlpha(0.75f);
            c.Rect(x, 9, r.RandiRange(1, 2), length, tone);
        }
    }

    private static void Gauge(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        _ = seed;
        int h = c.Height;
        c.Rect(2, 0, 14, h, dark);
        c.Rect(3, 1, 12, h - 2, paper.Darkened(0.12f));
        int mark = 0;
        for (int y = h - 6; y > 4; y -= 5)
        {
            c.Rect(3, y, mark % 2 == 0 ? 7 : 4, 1, mark > 10 ? StreetPalette.RedLight : dark);
            if (mark % 2 == 0 && mark > 0)
            {
                Text(c, (mark / 2).ToString(System.Globalization.CultureInfo.InvariantCulture), 11, y - 2, dark);
            }

            mark++;
        }

        // The high water mark of the day the pumps stopped.
        int level = r.RandiRange(h - 46, h - 22);
        c.Rect(0, level, c.Width, 2, StreetPalette.Hex(0x4a5a34));
        c.Rect(3, level + 2, 12, h - level - 3, new Color(0.2f, 0.28f, 0.14f, 0.45f));
    }

    private static void Sluice(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int h = c.Height;
        int w = c.Width;
        StreetRamp frame = StreetPalette.Iron;
        StreetRamp gate = seed % 2 == 0 ? StreetRamp.Hex(0x5a6a64) : StreetRamp.Hex(0x6a5446);
        StreetPaint.Slab(c, 1, 22, 6, h - 22, frame);
        StreetPaint.Slab(c, w - 7, 22, 6, h - 22, frame);
        StreetPaint.Slab(c, 0, 18, w, 9, frame);
        int lift = seed % 4 >= 2 ? 16 : 0;
        int inner = w - 14;
        c.Rect(7, 27, inner, h - 27, dark);
        StreetPaint.Slab(c, 7, 27, inner, h - 31 - lift, gate);
        for (int y = 38; y < h - 12 - lift; y += 14)
        {
            StreetPaint.Slab(c, 7, y, inner, 4, StreetRamp.Of(gate.Dark));
        }

        // The screw and the wheel that works it.
        int mid = w / 2;
        c.Rect(mid - 2, 6, 4, 20, StreetPalette.Steel.Mid);
        c.Rect(mid - 2, 6, 1, 20, StreetPalette.Steel.Light);
        c.Ellipse(mid - 15, 0, 30, 12, StreetPalette.Rust.Mid);
        c.Ellipse(mid - 11, 3, 22, 6, new Color(0f, 0f, 0f, 0.75f));
        c.Line(mid - 14, 6, mid + 14, 6, StreetPalette.Rust.Light, 2);
        if (lift > 0)
        {
            Color water = new(0.34f, 0.52f, 0.62f, 0.75f);
            for (int x = 9; x < w - 9; x++)
            {
                c.Rect(x, h - 4 - lift, 1, lift + 4, x % 5 == 0 ? water.Lightened(0.4f) : water);
            }
        }

        StreetPaint.Blotch(c, r.RandiRange(12, w - 12), r.RandiRange(40, h - 24), 8, 12, StreetPalette.Rust.Dark, r, 1.2f);
    }

    private static void Pipes(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int h = c.Height;
        StreetRamp big = seed % 2 == 0 ? StreetRamp.Hex(0x66605a) : StreetRamp.Hex(0x4e6660);
        StreetPaint.Cyl(c, 2, 0, 18, h, big);
        StreetPaint.Cyl(c, 24, 0, 9, h, StreetRamp.Hex(0x8a5c34));
        StreetPaint.Cyl(c, 36, 0, 6, h, StreetPalette.Steel);
        for (int y = 18; y < h - 8; y += 44)
        {
            StreetPaint.Slab(c, 0, y, 22, 6, StreetPalette.Iron);
            StreetPaint.Slab(c, 22, y + 20, 13, 4, StreetPalette.IronDark);
            c.Set(3, y + 2, StreetPalette.Steel.Glint);
            c.Set(18, y + 2, StreetPalette.Steel.Glint);
        }

        // A burst joint sprays a stain down the biggest pipe.
        int burst = 40 + r.RandiRange(0, 60);
        c.Line(6, burst, 14, burst + 3, dark);
        for (int i = 0; i < 30; i++)
        {
            c.Rect(r.RandiRange(4, 17), burst + r.RandiRange(2, 50), 1, r.RandiRange(2, 8), StreetPalette.Rust.Light.WithAlpha(0.7f));
        }

        StreetPaint.Disc(c, 22, 100, 13, 13, StreetRamp.Hex(0xa03a2c));
        c.Ellipse(25, 103, 7, 7, dark);
    }
}
