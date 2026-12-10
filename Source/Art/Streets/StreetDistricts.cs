namespace Markwardt.ZombieSurvival;

/// <summary>Props of the planned districts and their tunnels: rubble, wrecks, pipes, boats, statues, nests and bones.</summary>
internal static class StreetDistricts
{
    public static void RubbleHeap(PixelCanvas c, RandomNumberGenerator random, int seed)
    {
        _ = seed;
        int w = c.Width;
        int gy = c.Height - 2;
        int half = w / 2;
        float Top(int x)
            => gy - (float)(0.96f * (c.Height - 12) * Math.Pow(Math.Max(0f, 1f - (Math.Abs(x - half) / (float)(half - 3))), 0.8f));

        List<Vector2I> mound = [new(3, gy)];
        for (int x = 6; x < w - 4; x += 6)
        {
            mound.Add(new Vector2I(x, (int)Top(x) + random.RandiRange(-3, 3)));
        }

        mound.Add(new Vector2I(w - 4, gy));
        c.Polygon(mound, StreetPalette.Concrete.Deep);
        StreetRamp[] tones = [StreetPalette.Concrete, StreetPalette.Brick, StreetRamp.Of(StreetPalette.Concrete.Mid.Shadowed(0.2f)), StreetPalette.WoodGrey, StreetRamp.Of(StreetPalette.Brick.Mid.Mixed(StreetPalette.Concrete.Mid, 0.5f))];
        List<(int X, int Y, int W, int H, int Tone)> chunks = [];
        for (int i = 0; i < 120; i++)
        {
            int x = random.RandiRange(6, w - 12);
            int top = (int)Top(x);
            int y = random.RandiRange(Math.Min(gy - 6, top), gy - 5);
            chunks.Add((x, y, random.RandiRange(5, 17), random.RandiRange(4, 11), random.RandiRange(0, tones.Length - 1)));
        }

        foreach ((int x, int y, int cw, int ch, int tone) in chunks.OrderBy(k => k.Y))
        {
            if (x + cw < w - 2)
            {
                StreetPaint.Slab(c, x, y, cw, Math.Min(ch, gy + 1 - y), tones[tone]);
            }
        }

        // A broken slab of wall with a window hole and a leaning beam stand in the mound.
        StreetPaint.Slab(c, half - 30, gy - 78, 26, 34, StreetPalette.Brick);
        c.Rect(half - 24, gy - 70, 10, 12, StreetPalette.Soot);
        c.Frame(half - 25, gy - 71, 12, 14, StreetPalette.Concrete.Light);
        StreetPaint.Stroke(c, half + 8, gy - 20, half + 34, gy - 92, 3, StreetPalette.WoodDark);
        StreetPaint.Stroke(c, half + 12, gy - 30, half + 26, gy - 70, 1, StreetPalette.Rust);
        for (int i = 0; i < 7; i++)
        {
            int x = random.RandiRange(14, w - 18);
            int y = (int)Top(x) + random.RandiRange(0, 10);
            StreetPaint.Stroke(c, x, y, x + random.RandiRange(-8, 8), y - random.RandiRange(8, 20), 1, StreetPalette.Rust);
        }

        for (int i = 0; i < 6; i++)
        {
            StreetPaint.Crack(c, random.RandiRange(10, w - 14), random.RandiRange(gy - 70, gy - 8), random.RandiRange(5, 12), StreetPalette.Outline, random, random.Randf() < 0.5f ? 1 : -1);
        }

        StreetPaint.Blotch(c, half, gy - 4, half - 10, 5, StreetPalette.Concrete.Light, random, 0.9f);
        c.Outline(StreetPalette.Outline);
    }

    public static void CollapsedFront(PixelCanvas c, RandomNumberGenerator random, int seed)
    {
        _ = seed;
        int w = c.Width;
        int gy = c.Height - 2;
        List<Vector2I> wall = [new(8, gy), new(8, 32), new(20, 24), new(28, 36), new(42, 14), new(54, 28), new(68, 8), new(80, 22), new(w - 8, gy)];
        c.Polygon(wall, StreetPalette.Brick.Mid);
        for (int y = 12; y < gy; y += 4)
        {
            c.Rect(9, y, w - 18, 1, StreetPalette.Brick.Dark);
            for (int x = 9 + ((y / 4 % 2) * 4); x < w - 10; x += 8)
            {
                c.Rect(x, y, 1, 4, StreetPalette.Brick.Dark);
            }
        }

        c.Rect(26, 30, 18, 24, StreetPalette.Soot);
        c.Frame(25, 29, 20, 26, StreetPalette.Concrete.Light);
        c.Rect(60, 36, 12, 18, StreetPalette.Soot);
        c.Frame(59, 35, 14, 20, StreetPalette.Concrete.Light);
        StreetPaint.Blotch(c, 40, 22, 30, 10, StreetPalette.Brick.Dark, random, 0.8f);
        for (int i = 0; i < 12; i++)
        {
            int x = random.RandiRange(4, w - 20);
            int y = gy - random.RandiRange(2, 12);
            int width = random.RandiRange(4, 14);
            int height = Math.Min(random.RandiRange(3, 8), gy + 1 - y);
            StreetPaint.Slab(c, x, y, width, height, random.Randf() < 0.5f ? StreetPalette.Concrete : StreetPalette.Brick);
        }

        c.Outline(StreetPalette.Outline);
    }

    public static void PipeRun(PixelCanvas c, RandomNumberGenerator random, int seed)
    {
        _ = seed;
        int w = c.Width;
        int gy = c.Height - 2;
        foreach (int x in new[] { 12, w / 2, w - 18 })
        {
            StreetPaint.Slab(c, x, 18, 6, gy - 18, StreetPalette.IronDark);
            StreetPaint.Slab(c, x - 4, gy - 4, 14, 5, StreetPalette.Concrete);
        }

        StreetPaint.HCyl(c, 2, 8, w - 4, 11, StreetPalette.Steel);
        StreetPaint.HCyl(c, 2, 24, w - 4, 7, StreetRamp.Of(StreetPalette.Rust.Mid.Mixed(StreetPalette.Steel.Mid, 0.3f)));
        foreach (int x in new[] { 28, w / 2 + 14, w - 40 })
        {
            StreetPaint.Slab(c, x, 6, 4, 15, StreetPalette.IronDark);
            StreetPaint.Slab(c, x, 22, 4, 11, StreetPalette.IronDark);
        }

        StreetPaint.Disc(c, w / 2 - 20, 0, 9, 9, StreetRamp.Of(StreetPalette.RedLight));
        c.Rect(w / 2 - 16, 8, 1, 2, StreetPalette.IronDark.Mid);
        StreetPaint.Blotch(c, 40, 13, 14, 3, StreetPalette.Rust.Mid, random, 1f);
        StreetPaint.Blotch(c, w - 40, 27, 12, 2, StreetPalette.RustDeep.Mid, random, 1f);
        c.Outline(StreetPalette.Outline);
    }

    public static void RazorFence(PixelCanvas c, RandomNumberGenerator random, int seed)
    {
        _ = seed;
        int w = c.Width;
        int gy = c.Height - 2;
        for (int x = 4; x < w - 4; x += 3)
        {
            c.Rect(x, 12, 1, gy - 12, StreetPalette.Steel.Dark);
        }

        for (int x = 4; x < w - 12; x += 8)
        {
            c.Line(x, 12, x + 8, gy - 2, StreetPalette.Steel.Mid);
            c.Line(x + 8, 12, x, gy - 2, StreetPalette.Steel.Dark);
        }

        for (int x = 2; x < w - 8; x += 36)
        {
            StreetPaint.Slab(c, x, 6, 4, gy - 5, StreetPalette.IronDark);
        }

        StreetPaint.Slab(c, w - 8, 6, 4, gy - 5, StreetPalette.IronDark);
        c.Rect(2, 12, w - 4, 2, StreetPalette.Iron.Mid);
        for (int x = 4; x < w - 6; x += 7)
        {
            c.Ellipse(x, 1, 8, 9, StreetPalette.Steel.Light.WithAlpha(0.9f));
            c.Ellipse(x + 1, 2, 6, 7, new Color(0, 0, 0, 0));
        }

        StreetPaint.Blotch(c, w / 2, gy - 6, 20, 3, StreetPalette.Rust.Mid, random, 1f);
        c.Outline(StreetPalette.Outline);
    }

    public static void BoatHull(PixelCanvas c, RandomNumberGenerator random, int seed)
    {
        int w = c.Width;
        int h = c.Height;
        int gy = h - 2;
        StreetRamp paint = seed % 2 == 0 ? StreetRamp.Hex(0x9a8a6a) : StreetRamp.Hex(0x4a6a8a);
        c.Ellipse(2, gy - 8, w - 4, 10, StreetPalette.Hex(0x1c2634).WithAlpha(0.9f));
        List<Vector2I> hull = [new(4, gy - 24), new(w - 4, gy - 24), new(w - 16, gy - 6), new(20, gy - 6)];
        c.Polygon(hull, paint.Mid);
        c.Rect(6, gy - 24, w - 12, 2, paint.Light);
        c.Rect(20, gy - 8, w - 40, 2, StreetPalette.Rust.Dark);
        StreetPaint.Slab(c, 34, gy - 40, 40, 17, StreetRamp.Of(StreetPalette.Hex(0xb8b4a8)));
        c.Rect(38, gy - 36, 8, 7, StreetPalette.Glass.Dark);
        c.Rect(50, gy - 36, 8, 7, StreetPalette.Glass.Dark);
        c.Rect(62, gy - 36, 8, 7, StreetPalette.Glass.Deep);
        StreetPaint.Cyl(c, w - 36, 2, 3, gy - 24, StreetPalette.IronDark);
        c.Line(w - 35, 4, w - 8, gy - 24, StreetPalette.Iron.Dark);
        c.Rect(12, gy - 22, 4, 6, StreetPalette.Hex(0xd8d0c0));
        StreetPaint.Blotch(c, w / 2, gy - 14, 30, 4, StreetPalette.Rust.Mid, random, 1f);
        StreetPaint.Blotch(c, 24, gy - 18, 8, 3, StreetPalette.Leaf.Dark, random, 1f);
        c.Outline(StreetPalette.Outline);
    }

    public static void StatueStone(PixelCanvas c, RandomNumberGenerator random, int seed)
    {
        int gy = c.Height - 2;
        StreetRamp stone = StreetRamp.Of(StreetPalette.Hex(0x8c8e88));
        StreetPaint.Slab(c, 3, gy - 16, 24, 17, stone);
        StreetPaint.Slab(c, 6, gy - 22, 18, 7, StreetRamp.Of(stone.Mid.Highlighted(0.1f)));
        StreetPaint.Slab(c, 11, gy - 62, 9, 40, stone);
        StreetPaint.Disc(c, 11, gy - 74, 9, 10, stone);
        int lift = seed % 2 == 0 ? -1 : 1;
        StreetPaint.Stroke(c, lift > 0 ? 20 : 11, gy - 58, lift > 0 ? 27 : 4, gy - 76, 3, stone);
        StreetPaint.Stroke(c, 12, gy - 40, 8, gy - 28, 2, stone);
        c.Rect(13, gy - 70, 5, 1, stone.Deep);
        StreetPaint.Blotch(c, 15, gy - 40, 6, 20, StreetPalette.Leaf.Dark, random, 1.1f);
        StreetPaint.Blotch(c, 15, gy - 8, 11, 5, StreetPalette.Leaf.Dark, random, 1.1f);
        StreetPaint.Crack(c, 8, gy - 12, 8, stone.Deep, random);
        c.Outline(StreetPalette.Outline);
    }

    public static void GasLamp(PixelCanvas c, RandomNumberGenerator random, int seed)
    {
        _ = seed;
        int gy = c.Height - 2;
        StreetPaint.Cyl(c, 5, 16, 4, gy - 16, StreetPalette.IronDark);
        StreetPaint.Slab(c, 3, gy - 6, 8, 7, StreetPalette.IronDark);
        StreetPaint.Slab(c, 4, 14, 6, 3, StreetPalette.Iron);
        StreetPaint.Slab(c, 2, 4, 10, 11, StreetPalette.Glass);
        c.Rect(4, 6, 6, 7, StreetPalette.Soot);
        List<Vector2I> cap = [new(1, 4), new(13, 4), new(9, 0), new(5, 0)];
        c.Polygon(cap, StreetPalette.IronDark.Mid);
        StreetPaint.Blotch(c, 7, 40, 2, 20, StreetPalette.Rust.Mid, random, 1f);
        c.Outline(StreetPalette.Outline);
    }

    public static void SmokePlume(PixelCanvas c, RandomNumberGenerator random, int seed)
    {
        _ = seed;
        int w = c.Width;
        int gy = c.Height - 2;
        StreetPaint.Slab(c, w / 2 - 5, gy - 12, 10, 12, StreetPalette.IronDark);
        c.Rect(w / 2 - 4, gy - 14, 8, 2, StreetPalette.Soot);
        for (int i = 0; i < 9; i++)
        {
            float t = i / 8f;
            int cx = (w / 2) + (int)(Math.Sin(t * 4f) * 6f) + random.RandiRange(-2, 2);
            int cy = gy - 18 - (int)(t * (c.Height - 36));
            int rx = 4 + (int)(t * 12);
            float tone = 0.2f + (t * 0.18f);
            c.Ellipse(cx - rx, cy - (rx / 2) - 2, rx * 2, rx + 4, new Color(tone, tone, tone + 0.02f, 0.78f - (t * 0.35f)));
        }
    }

    public static void TunnelPillar(PixelCanvas c, RandomNumberGenerator random, int seed)
    {
        _ = seed;
        int w = c.Width;
        int gy = c.Height - 2;
        StreetRamp stone = StreetRamp.Of(StreetPalette.Hex(0x4c4e54));
        StreetPaint.Slab(c, 3, 2, w - 6, gy - 2, stone);
        StreetPaint.Slab(c, 1, gy - 8, w - 2, 9, StreetRamp.Of(stone.Mid.Shadowed(0.15f)));
        StreetPaint.Slab(c, 1, 0, w - 2, 5, StreetRamp.Of(stone.Mid.Shadowed(0.15f)));
        for (int y = gy - 28; y < gy - 16; y += 4)
        {
            c.Rect(3, y, w - 6, 2, y / 4 % 2 == 0 ? StreetPalette.Hex(0xc8a840) : StreetPalette.Soot);
        }

        StreetPaint.Crack(c, 8, 20, 18, stone.Deep, random);
        StreetPaint.Blotch(c, 10, 44, 3, 18, StreetPalette.RustDeep.Dark, random, 1.1f);
        StreetPaint.Blotch(c, 12, gy - 4, 8, 3, StreetPalette.Leaf.Dark, random, 1.1f);
        c.Outline(StreetPalette.Outline);
    }

    public static void TrainWreck(PixelCanvas c, RandomNumberGenerator random, int seed)
    {
        int w = c.Width;
        int gy = c.Height - 2;
        StreetRamp body = seed % 2 == 0 ? StreetRamp.Of(StreetPalette.Hex(0x5a6a68)) : StreetRamp.Of(StreetPalette.Hex(0x6a5a58));
        StreetPaint.Slab(c, 4, 8, w - 8, gy - 20, body);
        StreetPaint.Slab(c, 2, 4, w - 4, 6, StreetPalette.IronDark);
        c.Rect(4, 34, w - 8, 3, StreetPalette.Hex(0xc8a840));
        for (int x = 14; x < w - 28; x += 30)
        {
            bool broken = random.Randf() < 0.45f;
            c.Rect(x, 14, 20, 14, broken ? StreetPalette.Soot : StreetPalette.Glass.Dark);
            c.Frame(x - 1, 13, 22, 16, StreetPalette.IronDark.Mid);
            if (!broken)
            {
                c.Line(x + 2, 26, x + 8, 16, StreetPalette.Glass.Mid);
            }
        }

        StreetPaint.Slab(c, w / 2 - 6, 12, 12, gy - 24, StreetPalette.Iron);
        c.Rect(w / 2, 12, 1, gy - 24, StreetPalette.Soot);
        foreach (int x in new[] { 22, w - 40 })
        {
            StreetPaint.Slab(c, x - 2, gy - 10, 22, 8, StreetPalette.IronDark);
            StreetPaint.Disc(c, x, gy - 8, 8, 8, StreetPalette.Iron);
            StreetPaint.Disc(c, x + 12, gy - 8, 8, 8, StreetPalette.Iron);
        }

        StreetPaint.Blotch(c, 60, 30, 40, 8, StreetPalette.Rust.Mid, random, 1.1f);
        StreetPaint.Blotch(c, w - 50, 20, 14, 10, StreetPalette.Blood, random, 1.2f);
        StreetPaint.Crack(c, 90, 10, 20, StreetPalette.Outline, random);
        c.Outline(StreetPalette.Outline);
    }

    public static void SewerNest(PixelCanvas c, RandomNumberGenerator random, int seed)
    {
        _ = seed;
        int w = c.Width;
        int gy = c.Height - 2;
        StreetRamp flesh = StreetRamp.Of(StreetPalette.Hex(0x6a3040));
        c.Ellipse(2, gy - 14, w - 4, 14, StreetPalette.Hex(0x14161c));
        StreetPaint.Puff(c, w / 2, gy - 14, (w / 2) - 5, 12, StreetRamp.Of(StreetPalette.Hex(0x3a2a30)));
        StreetPaint.Puff(c, w / 2 - 10, gy - 20, 12, 10, flesh);
        StreetPaint.Puff(c, w / 2 + 11, gy - 17, 11, 9, StreetRamp.Of(StreetPalette.Hex(0x7a3a48)));
        for (int i = 0; i < 6; i++)
        {
            int x = random.RandiRange(8, w - 12);
            int y = random.RandiRange(gy - 26, gy - 8);
            c.Ellipse(x, y, 6, 7, StreetPalette.Hex(0xc8c0a0));
            c.Rect(x + 1, y + 1, 2, 2, StreetPalette.Hex(0xf0ecd8));
        }

        for (int i = 0; i < 5; i++)
        {
            int x = random.RandiRange(6, w - 8);
            c.Line(x, gy - 10, x + random.RandiRange(-6, 6), gy - random.RandiRange(26, 34), flesh.Dark);
        }

        StreetPaint.Blotch(c, w / 2, gy - 10, w / 2 - 8, 4, StreetPalette.Hex(0x4a8a5a), random, 1.1f);
        c.Outline(StreetPalette.Outline);
    }

    public static void BonePile(PixelCanvas c, RandomNumberGenerator random, int seed)
    {
        _ = seed;
        int w = c.Width;
        int gy = c.Height - 2;
        StreetRamp bone = StreetRamp.Of(StreetPalette.Hex(0xc4bca4));
        c.Ellipse(2, gy - 8, w - 4, 9, StreetPalette.Hex(0x2a2622));
        for (int i = 0; i < 9; i++)
        {
            int x = random.RandiRange(4, w - 10);
            int y = gy - random.RandiRange(4, 12);
            StreetPaint.Stroke(c, x, y, Math.Clamp(x + random.RandiRange(-9, 9), 2, w - 3), y - random.RandiRange(0, 5), 2, bone);
        }

        StreetPaint.Disc(c, w / 2 - 5, gy - 16, 11, 10, bone);
        c.Rect(w / 2 - 3, gy - 12, 2, 2, StreetPalette.Soot);
        c.Rect(w / 2 + 1, gy - 12, 2, 2, StreetPalette.Soot);
        c.Rect(w / 2 - 1, gy - 8, 3, 2, bone.Dark);
        c.Outline(StreetPalette.Outline);
    }

    public static void FloodWater(PixelCanvas c, RandomNumberGenerator random, int seed)
    {
        _ = seed;
        int w = c.Width;
        int h = c.Height;
        c.Ellipse(0, 0, w, h, StreetPalette.Hex(0x1c2a3a).WithAlpha(0.8f));
        c.Ellipse(3, 2, w - 6, h - 4, StreetPalette.Hex(0x2a4258).WithAlpha(0.85f));
        for (int i = 0; i < 4; i++)
        {
            int x = random.RandiRange(8, w - 22);
            c.Rect(x, random.RandiRange(3, h - 4), random.RandiRange(6, 16), 1, StreetPalette.Hex(0x8ab0d0).WithAlpha(0.6f));
        }
    }
}
