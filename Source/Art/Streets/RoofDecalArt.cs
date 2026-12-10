namespace Markwardt.ZombieSurvival;

/// <summary>Paints the flat dressing of a roof surface (<see cref="RoofDecals"/>), seen from above and foreshortened.</summary>
internal static class RoofDecalArt
{
    private static readonly Dictionary<string, Action<PixelCanvas, RandomNumberGenerator, int>> painters = new()
    {
        ["decal_tar"] = Tar,
        ["decal_felt"] = Felt,
        ["decal_drain"] = Drain,
        ["decal_puddle"] = Puddle,
        ["decal_conduit"] = Conduit,
        ["decal_moss"] = Moss,
        ["decal_droppings"] = Droppings,
        ["decal_litter"] = Litter,
        ["decal_hatch"] = Hatch,
        ["decal_cardboard"] = Cardboard,
        ["decal_gravel"] = Gravel,
        ["decal_scorch"] = Scorch,
        ["decal_arrow"] = Arrow,
        ["decal_message"] = Message,
    };

    private static readonly string[] messages = ["HELP", "SOS", "ALIVE", "5 HERE"];

    /// <summary>Returns whether a decal has a painter.</summary>
    public static bool HasPainter(string id)
        => painters.ContainsKey(id);

    /// <summary>Paints one decal in one of its looks, deterministic for both.</summary>
    public static PixelCanvas Paint(string id, int look)
    {
        Vector2I size = RoofDecals.SizeOf(id);
        PixelCanvas canvas = new(size.X, size.Y);
        int seed = look % RoofDecals.Variants;
        RandomNumberGenerator random = StreetPalette.Random(9800 + (id.Aggregate(17, (h, c) => (h * 31) + c) & 0xffff) + (seed * 977));
        painters[id](canvas, random, seed);
        return canvas;
    }

    // An irregular patch: ragged rows within an ellipse.
    private static void Patch(PixelCanvas c, RandomNumberGenerator r, int cx, int cy, int rx, int ry, Color color)
    {
        for (int y = -ry; y <= ry; y++)
        {
            float t = y / (ry + 0.5f);
            int half = (int)(rx * MathF.Sqrt(Math.Max(0f, 1f - (t * t))));
            int left = half + r.RandiRange(-3, 1);
            int right = half + r.RandiRange(-3, 1);
            if (left + right > 0)
            {
                c.Rect(cx - left, cy + y, left + right, 1, color);
            }
        }
    }

    private static void Tar(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int w = c.Width;
        int h = c.Height;
        Patch(c, r, w / 2, h / 2, (w / 2) - 2, (h / 2) - 2, new Color(0.13f, 0.13f, 0.15f, 0.48f));
        Patch(c, r, (w / 2) - 5, (h / 2) - 1, w / 4, h / 4, new Color(0.09f, 0.09f, 0.11f, 0.55f));
        // The wet look of old tar catching the sky, and drips where the bucket slopped.
        for (int i = 0; i < 5; i++)
        {
            c.Rect(r.RandiRange(12, w - 18), r.RandiRange(5, h - 7), r.RandiRange(3, 8), 1, new Color(0.62f, 0.66f, 0.76f, 0.45f));
        }

        for (int i = 0; i < 4 + seed; i++)
        {
            c.Rect(r.RandiRange(1, w - 3), r.RandiRange(1, h - 3), 2, 1, new Color(0.1f, 0.1f, 0.12f, 0.55f));
        }
    }

    private static void Felt(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int w = c.Width;
        // A newer length of roofing felt, only a shade off the roof around it, with ragged ends and its seam lit.
        Color felt = seed % 2 == 0 ? new Color(0.14f, 0.15f, 0.19f, 0.42f) : new Color(0.24f, 0.17f, 0.14f, 0.36f);
        for (int y = 3; y < 13; y++)
        {
            int left = 2 + r.RandiRange(0, 4);
            int right = w - 3 - r.RandiRange(0, 4);
            c.Rect(left, y, right - left, 1, felt);
        }

        c.Rect(6, 3, w - 12, 1, new Color(1f, 1f, 1f, 0.14f));
        c.Rect(6, 13, w - 12, 1, new Color(0f, 0f, 0f, 0.24f));
        for (int x = 8; x < w - 6; x += 13)
        {
            c.Set(x, 5, new Color(0.7f, 0.74f, 0.82f, 0.7f));
            c.Set(x, 11, new Color(0.7f, 0.74f, 0.82f, 0.7f));
        }

        // A blister has lifted and split.
        int at = r.RandiRange(18, w - 30);
        c.Ellipse(at, 5, 14, 6, new Color(1f, 1f, 1f, 0.1f));
        c.Line(at + 3, 9, at + 10, 7, new Color(0f, 0f, 0f, 0.55f));
    }

    private static void Drain(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        Patch(c, r, 17, 10, 16, 9, new Color(0.18f, 0.2f, 0.2f, 0.4f));
        c.Ellipse(8, 4, 18, 12, StreetPalette.IronDark.Mid);
        c.Ellipse(10, 5, 14, 9, StreetPalette.Soot);
        for (int x = 12; x < 23; x += 3)
        {
            c.Rect(x, 5, 1, 9, StreetPalette.Iron.Light);
        }

        c.Rect(9, 9, 16, 1, StreetPalette.Iron.Mid);
        if (seed % 2 == 0)
        {
            // Choked with leaves.
            for (int i = 0; i < 12; i++)
            {
                c.Rect(r.RandiRange(6, 24), r.RandiRange(3, 13), r.RandiRange(2, 3), 2, r.Randf() < 0.5f ? StreetPalette.Hex(0x8a6a2a) : StreetPalette.Hex(0x6a4a2a));
            }
        }
    }

    private static void Puddle(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int w = c.Width;
        int h = c.Height;
        Patch(c, r, w / 2, h / 2, (w / 2) - 1, (h / 2) - 1, new Color(0.16f, 0.2f, 0.26f, 0.75f));
        Patch(c, r, (w / 2) + 3, (h / 2) - 1, w / 3, h / 4, new Color(0.46f, 0.58f, 0.74f, 0.6f));
        c.Rect((w / 2) - 6, (h / 2) - 2, 13, 1, new Color(0.84f, 0.9f, 1f, 0.55f));
        c.Rect((w / 2) + 2, (h / 2) + 2, 8, 1, new Color(0.84f, 0.9f, 1f, 0.35f));
        if (seed >= 2)
        {
            c.Rect(r.RandiRange(14, w - 18), (h / 2) + 1, 4, 2, StreetPalette.Hex(0x8a6a2a));
        }
    }

    private static void Conduit(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int w = c.Width;
        StreetRamp pipe = seed % 3 == 0 ? StreetPalette.RustDeep : seed % 3 == 1 ? StreetRamp.Hex(0x6a6e78) : StreetPalette.IronDark;
        for (int x = 6; x < w - 8; x += 30)
        {
            StreetPaint.Slab(c, x, 6, 8, 5, StreetPalette.WoodDark);
            c.Rect(x, 11, 9, 1, new Color(0f, 0f, 0f, 0.3f));
        }

        StreetPaint.HCyl(c, 0, 3, w, 5, pipe);
        c.Rect(0, 8, w, 1, new Color(0f, 0f, 0f, 0.25f));
        StreetPaint.Slab(c, r.RandiRange(20, w - 30), 2, 5, 7, StreetPalette.Iron);
        if (seed >= 2)
        {
            // A second thin cable wanders beside it.
            int y = 1;
            for (int x = 0; x < w; x++)
            {
                if (r.Randf() < 0.08f)
                {
                    y = Math.Clamp(y + r.RandiRange(-1, 1), 0, 2);
                }

                c.Set(x, y, StreetPalette.Rubber.Mid);
            }
        }
    }

    private static void Moss(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        Color moss = seed % 2 == 0 ? StreetPalette.Hex(0x4c6a3a) : StreetPalette.Hex(0x6a7040);
        Patch(c, r, 22, 11, 20, 9, moss.WithAlpha(0.45f));
        for (int i = 0; i < 90; i++)
        {
            int x = r.RandiRange(6, 37);
            int y = r.RandiRange(4, 17);
            c.Rect(x, y, r.RandiRange(1, 2), 1, r.Randf() < 0.5f ? moss : moss.Lightened(0.2f));
        }

        for (int i = 0; i < 4; i++)
        {
            int x = r.RandiRange(10, 34);
            int y = r.RandiRange(8, 15);
            c.Line(x, y, x + r.RandiRange(-1, 1), y - r.RandiRange(3, 6), StreetPalette.Hex(0x8a9a5a));
        }
    }

    private static void Droppings(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        _ = seed;
        for (int i = 0; i < 22; i++)
        {
            c.Rect(r.RandiRange(1, 29), r.RandiRange(1, 13), r.RandiRange(1, 3), r.RandiRange(1, 2), new Color(0.84f, 0.84f, 0.8f, r.RandfRange(0.45f, 0.85f)));
        }

        // A few grey feathers.
        for (int i = 0; i < 3; i++)
        {
            int x = r.RandiRange(3, 25);
            int y = r.RandiRange(3, 12);
            c.Line(x, y, x + 5, y - 2, StreetPalette.Hex(0xa8aab4));
            c.Set(x + 1, y, StreetPalette.Hex(0x6a6c78));
        }
    }

    private static void Litter(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        _ = seed;
        for (int i = 0; i < 3; i++)
        {
            int x = r.RandiRange(2, 30);
            int y = r.RandiRange(3, 14);
            c.Rect(x, y, 6, 3, StreetPalette.Steel.Light);
            c.Rect(x + 1, y, 3, 3, i == 0 ? StreetPalette.RedLight : i == 1 ? StreetPalette.Hex(0x3a6aa0) : StreetPalette.Hex(0x4a8a5a));
            c.Rect(x, y + 3, 6, 1, new Color(0f, 0f, 0f, 0.35f));
        }

        for (int i = 0; i < 2; i++)
        {
            int x = r.RandiRange(4, 28);
            int y = r.RandiRange(2, 13);
            c.Polygon([new(x, y + 1), new(x + 7, y), new(x + 9, y + 4), new(x + 2, y + 5)], StreetPalette.Hex(0xcfc8b4));
            c.Rect(x + 2, y + 2, 4, 1, StreetPalette.Hex(0x6a6660));
        }

        int bx = r.RandiRange(6, 26);
        c.Rect(bx, 15, 8, 3, StreetPalette.Hex(0x4a7a52));
        c.Rect(bx + 8, 16, 3, 1, StreetPalette.Hex(0x4a7a52));
        c.Set(bx + 1, 15, StreetPalette.Hex(0xa8d0a8));
        for (int i = 0; i < 8; i++)
        {
            c.Rect(r.RandiRange(1, 37), r.RandiRange(1, 18), 2, 1, StreetPalette.Hex(0xd8d0b0));
        }
    }

    private static void Hatch(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        StreetRamp tin = seed % 2 == 0 ? StreetPalette.Steel : StreetRamp.Hex(0x6a5a50);
        c.Rect(3, 20, 31, 3, new Color(0f, 0f, 0f, 0.35f));
        StreetPaint.Slab(c, 1, 2, 31, 19, StreetPalette.Concrete);
        StreetPaint.Slab(c, 4, 4, 25, 14, tin);
        c.Rect(6, 4, 3, 2, StreetPalette.IronDark.Mid);
        c.Rect(24, 4, 3, 2, StreetPalette.IronDark.Mid);
        c.Rect(13, 13, 8, 2, StreetPalette.IronDark.Dark);
        c.Rect(21, 12, 4, 4, StreetPalette.Hex(0xb89a3a));
        StreetPaint.Blotch(c, r.RandiRange(8, 24), r.RandiRange(8, 15), 5, 3, StreetPalette.Rust.Mid, r, 1.1f);
    }

    private static void Cardboard(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        Color board = StreetPalette.Hex(0x9a7a50);
        c.Polygon([new(2, 5), new(30, 1), new(34, 17), new(6, 21)], board);
        c.Line(16, 3, 20, 19, board.Darkened(0.3f));
        c.Line(2, 5, 30, 1, board.Lightened(0.2f));
        // A checked blanket thrown back across it, a folded coat for a pillow and an empty tin by the end.
        Color cover = seed % 2 == 0 ? StreetPalette.Hex(0x5a6a7a) : StreetPalette.Hex(0x7a4a44);
        c.Polygon([new(15, 5), new(36, 3), new(39, 15), new(27, 14), new(20, 20)], cover);
        c.Line(19, 8, 37, 6, cover.Lightened(0.25f));
        c.Line(21, 13, 38, 11, cover.Lightened(0.25f));
        c.Line(25, 5, 29, 16, cover.Darkened(0.25f));
        c.Line(32, 4, 35, 15, cover.Darkened(0.25f));
        c.Line(15, 5, 20, 20, cover.Darkened(0.35f));
        c.Polygon([new(4, 7), new(12, 5), new(14, 12), new(6, 14)], StreetPalette.Hex(0x4a5040));
        c.Line(4, 7, 12, 5, StreetPalette.Hex(0x7a8064));
        c.Rect(40, 8, 4, 6, StreetPalette.Steel.Mid);
        c.Rect(40, 8, 4, 2, StreetPalette.Steel.Glint);
    }

    private static void Gravel(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        Color[] stones = seed % 2 == 0
            ? [StreetPalette.Hex(0x9a9484), StreetPalette.Hex(0x7a7468), StreetPalette.Hex(0xb0a894)]
            : [StreetPalette.Hex(0x6a6a74), StreetPalette.Hex(0x8a8a94), StreetPalette.Hex(0x50505a)];
        for (int i = 0; i < 130; i++)
        {
            float a = r.RandfRange(0f, Mathf.Tau);
            float d = r.Randf() * r.Randf();
            int x = 28 + (int)(MathF.Cos(a) * d * 27f);
            int y = 9 + (int)(MathF.Sin(a) * d * 8f);
            c.Rect(x, y + 1, 2, 1, new Color(0f, 0f, 0f, 0.3f));
            c.Rect(x, y, 2, 1, stones[r.RandiRange(0, 2)]);
        }
    }

    private static void Scorch(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        Patch(c, r, 19, 10, 17, 9, new Color(0.07f, 0.06f, 0.07f, 0.55f));
        Patch(c, r, 19, 10, 9, 5, new Color(0.04f, 0.035f, 0.04f, 0.9f));
        for (int i = 0; i < 10; i++)
        {
            c.Rect(r.RandiRange(11, 25), r.RandiRange(6, 13), r.RandiRange(2, 4), 1, StreetPalette.Hex(0x9a9690));
        }

        // Half burnt sticks, and a ring of bricks round some fires.
        c.Line(12, 7, 24, 13, StreetPalette.WoodDark.Mid, 2);
        c.Line(25, 7, 15, 13, StreetPalette.WoodDark.Dark, 2);
        if (seed % 2 == 0)
        {
            foreach ((int x, int y) in new[] { (7, 6), (6, 12), (13, 15), (23, 15), (30, 11), (28, 4), (18, 2) })
            {
                StreetPaint.Slab(c, x, y, 5, 3, StreetPalette.Brick);
            }
        }
    }

    private static void Arrow(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        Color paint = seed % 2 == 0 ? new Color(0.86f, 0.84f, 0.76f, 0.85f) : new Color(0.78f, 0.26f, 0.2f, 0.85f);
        c.Rect(4, 8, 42, 6, paint);
        c.Polygon([new(42, 1), new(63, 11), new(42, 21)], paint);
        Wear(c, r, 160);
    }

    private static void Message(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        Color paint = seed % 2 == 0 ? new Color(0.88f, 0.86f, 0.78f, 0.9f) : new Color(0.8f, 0.28f, 0.2f, 0.9f);
        string text = messages[seed % messages.Length];
        int width = (text.Sum(ch => PixelFont.GlyphWidth(ch) + 1) - 1) * 4;
        int x = Math.Max(0, (c.Width - width) / 2);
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
                            c.Rect(x + (col * 4), 2 + (row * 4), 4, 4, paint);
                        }
                    }
                }
            }

            x += (PixelFont.GlyphWidth(letter) + 1) * 4;
        }

        // Runs where the brush was full.
        for (int i = 0; i < 7; i++)
        {
            int dx = r.RandiRange(2, c.Width - 3);
            for (int y = c.Height - 8; y > 4; y--)
            {
                if (c.Get(dx, y).A > 0f)
                {
                    c.Rect(dx, y + 1, 1, r.RandiRange(2, 4), paint);
                    break;
                }
            }
        }

        Wear(c, r, 220);
    }

    // Paint worn off the grit of the roof in single pixels.
    private static void Wear(PixelCanvas c, RandomNumberGenerator r, int count)
    {
        for (int i = 0; i < count; i++)
        {
            c.Put(r.RandiRange(0, c.Width - 1), r.RandiRange(0, c.Height - 1), new Color(0f, 0f, 0f, 0f));
        }
    }
}
