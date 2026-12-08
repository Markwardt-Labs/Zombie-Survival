namespace Markwardt.ZombieSurvival;

/// <summary>Paints the foreground fence pieces along the bottom edge of the street.</summary>
internal static class BackdropFences
{
    private static readonly int height = 44;

    public static PixelCanvas Tile(int seed)
    {
        RandomNumberGenerator r = BackdropPalette.Random(seed, 37);
        PixelCanvas c = new(32, height);
        bool post = HasPost(seed);
        Mesh(c, 0, 32, r, 0);
        Rail(c, 0, 32);
        Wire(c, 0, 32);
        if (post)
        {
            Post(c, 14, 4);
        }

        Litter(c, r, 3, 29, post ? 14 : -1);
        Ground(c, 0, 32);
        return c;
    }

    public static bool HasPost(int seed)
        => (((seed % 4) + 4) % 4) == 0;

    /// <summary>Paints the fence gap of an alley; the key is the key of the alley's <see cref="AlleyStyle"/>, which picks the chevron color, the ground and the debris at the two edges.</summary>
    public static PixelCanvas GapAlley(int styleKey)
    {
        AlleyStyle style = AlleyStyle.FromKey(styleKey);
        RandomNumberGenerator r = BackdropPalette.Random(styleKey, 41);
        PixelCanvas c = new(80, height);
        AlleyFloor(c, r);
        if (style.Floor == 1)
        {
            Cobbles(c);
        }
        else if (style.Floor == 2)
        {
            c.Ellipse(26, 35, 18, 5, BackdropPalette.Hex(0x1c2030));
            c.Rect(29, 36, 10, 1, BackdropPalette.Hex(0x8aa0d0).WithAlpha(0.5f));
            c.Ellipse(44, 27, 10, 3, BackdropPalette.Hex(0x1c2030));
        }

        Chevrons(c, new[] { 0xc8a840, 0xd8d4c0, 0xd07a34, 0x58b8b0 }[style.Tint]);
        GapDebris(c, style.Left, 23, 36, r);
        GapDebris(c, style.Right, 51, 33, r);
        // Short stubs of mesh and rail either side, bent where the fence was cut.
        Mesh(c, 5, 9, r, 0);
        Mesh(c, 66, 9, r, 0);
        Rail(c, 5, 8);
        Rail(c, 67, 8);
        Wire(c, 5, 6);
        Wire(c, 69, 6);
        Post(c, 0, 5);
        Post(c, 75, 5);
        // Hazard bands near the foot of both posts.
        HazardBand(c, 0, 5);
        HazardBand(c, 75, 5);
        return c;
    }

    private static void Cobbles(PixelCanvas c)
    {
        for (int y = 21; y < height; y += 3)
        {
            for (int x = 8; x < 72; x++)
            {
                Color under = c.Get(x, y);
                if (under.A > 0.9f && under.B < 0.3f && ((x + ((y / 3) * 3)) % 6) != 0)
                {
                    c.Put(x, y, under.Shadowed(0.35f));
                }
            }
        }
    }

    private static void GapDebris(PixelCanvas c, int kind, int x, int y, RandomNumberGenerator r)
    {
        switch (kind)
        {
            case 1:
                for (int i = 0; i < 3; i++)
                {
                    c.Ellipse(x + (i * 5), y + (i % 2), 7, 5, BackdropPalette.Hex(0x1c1c24));
                    c.Set(x + (i * 5) + 2, y + (i % 2) + 1, BackdropPalette.Hex(0x4a4c5c));
                }

                break;
            case 2:
                c.Rect(x - 1, y + 7, 8, 2, BackdropPalette.Ink);
                c.Rect(x, y + 6, 6, 2, BackdropPalette.Hazard.Mid.Shadowed(0.3f));
                c.Polygon([new(x + 1, y + 6), new(x + 5, y + 6), new(x + 3, y)], BackdropPalette.Hex(0xd0602c));
                c.Rect(x + 2, y + 3, 2, 1, BackdropPalette.Hex(0xe8e0d0));
                c.Rect(x + 2, y + 4, 2, 1, BackdropPalette.Hex(0xd0602c));
                break;
            case 3:
                BackdropRamp wood = BackdropPalette.WoodGrey;
                c.Rect(x - 1, y - 1, 12, 11, BackdropPalette.Ink);
                BackdropPaint.Slab(c, x, y, 10, 9, wood);
                c.Line(x + 1, y + 1, x + 8, y + 7, wood.Dark);
                c.Line(x + 1, y + 7, x + 8, y + 1, wood.Dark);
                break;
            default:
                if (r.Randf() < 0.5f)
                {
                    c.Rect(x, y + 6, 4, 1, BackdropPalette.RedLight.Shadowed(0.4f));
                }

                break;
        }
    }

    public static PixelCanvas GapService(int seed)
    {
        RandomNumberGenerator r = BackdropPalette.Random(seed, 43);
        PixelCanvas c = new(64, height);
        BrickWall(c, r);
        ServiceDoor(c, r);
        Lamp(c, r);
        // Grime at the foot of the wall and ink at the silhouette.
        for (int x = 0; x < 64; x++)
        {
            c.Put(x, 43, BackdropPalette.Soot);
            if (BackdropPalette.Noise(x, 42, 5) < 0.5f)
            {
                c.Put(x, 42, c.Get(x, 42).Shadowed(0.4f));
            }
        }

        c.Outline(BackdropPalette.Ink);
        return c;
    }

    private static void Mesh(PixelCanvas c, int x0, int width, RandomNumberGenerator r, int phase)
    {
        Color line = BackdropPalette.Hex(0x14141c).WithAlpha(0.8f);
        Color sheen = BackdropPalette.Steel.Light.WithAlpha(0.6f);
        int tearX = r.RandiRange(6, 22);
        int tearY = r.RandiRange(18, 28);
        bool tear = r.Randf() < 0.3f;
        for (int y = 10; y < 41; y++)
        {
            for (int x = x0; x < x0 + width; x++)
            {
                int wx = x + 1000 + phase;
                bool a = ((wx - y) & 7) == 0;
                bool b = ((wx + y) & 7) == 0;
                if (!a && !b)
                {
                    continue;
                }

                if (tear && width > 16 && Math.Abs(x - tearX) + Math.Abs(y - tearY) * 2 < 9)
                {
                    continue;
                }

                c.Set(x, y, a ? sheen : line);
                if (a)
                {
                    c.Set(x + 1, y, line);
                }
            }
        }
    }

    private static void Rail(PixelCanvas c, int x0, int width)
    {
        c.Rect(x0, 6, width, 1, BackdropPalette.Ink.WithAlpha(0.7f));
        c.Rect(x0, 7, width, 1, BackdropPalette.Iron.Glint);
        c.Rect(x0, 8, width, 1, BackdropPalette.Iron.Light);
        c.Rect(x0, 9, width, 1, BackdropPalette.Iron.Dark);
        c.Rect(x0, 10, width, 1, BackdropPalette.Iron.Deep);
    }

    private static void Wire(PixelCanvas c, int x0, int width)
    {
        c.Rect(x0, 40, width, 1, BackdropPalette.Iron.Light);
        c.Rect(x0, 41, width, 1, BackdropPalette.Iron.Deep);
    }

    private static void Ground(PixelCanvas c, int x0, int width)
    {
        c.Rect(x0, 42, width, 1, BackdropPalette.Ink.WithAlpha(0.5f));
        c.Rect(x0, 43, width, 1, BackdropPalette.Ink.WithAlpha(0.35f));
    }

    private static void Post(PixelCanvas c, int x, int w)
    {
        c.Rect(x - 1, 1, w + 2, 43, BackdropPalette.Ink);
        BackdropPaint.Cyl(c, x, 2, w, 42, BackdropPalette.Iron);
        c.Rect(x, 2, w, 2, BackdropPalette.Iron.Dark);
        c.Rect(x, 2, w - 1, 1, BackdropPalette.Iron.Glint);
        // Rail clamp and a foot of dirt and grime.
        c.Rect(x, 6, w, 5, BackdropPalette.Iron.Mid);
        c.Rect(x, 6, w, 1, BackdropPalette.Iron.Glint);
        c.Rect(x, 10, w, 1, BackdropPalette.Iron.Deep);
        c.Rect(x - 1, 42, w + 2, 2, BackdropPalette.Soot);
        c.Rect(x, 41, w, 1, BackdropPalette.ConcreteDark.Dark);
        for (int py = 14; py < 40; py++)
        {
            if (BackdropPalette.Noise(x, py, 61) < 0.12f)
            {
                c.Put(x + w - 2, py, BackdropPalette.Rust.Dark);
            }
        }
    }

    private static void HazardBand(PixelCanvas c, int x, int w)
    {
        for (int y = 28; y < 36; y++)
        {
            for (int px = x; px < x + w; px++)
            {
                bool yellow = (((px - x) + y) / 3 & 1) == 0;
                c.Put(px, y, yellow ? BackdropPalette.Hazard.Mid.Shadowed(0.15f) : BackdropPalette.Soot);
            }
        }

        c.Rect(x, 28, w, 1, BackdropPalette.Hazard.Light);
    }

    private static void Litter(PixelCanvas c, RandomNumberGenerator r, int minX, int maxX, int postX)
    {
        // Paper, tape, bag and leaves caught in the mesh.
        List<(int X, int Y)> placed = [];
        if (r.Randf() < 0.65f)
        {
            int w = r.RandiRange(6, 9);
            int h = r.RandiRange(7, 10);
            int x = r.RandiRange(minX, maxX - w);
            int y = r.RandiRange(13, 26);
            if (postX < 0 || x + w < postX - 1 || x > postX + 5)
            {
                Paper(c, r, x, y, w, h);
                placed.Add((x, y));
            }
        }

        if (r.Randf() < 0.4f)
        {
            int x = r.RandiRange(minX + 2, maxX - 12);
            int y = r.RandiRange(13, 30);
            if (postX < 0 || x + 10 < postX - 1 || x > postX + 5)
            {
                Tape(c, x, y, 10, r.Randf() < 0.5f);
            }
        }

        if (r.Randf() < 0.35f)
        {
            int x = r.RandiRange(minX, maxX - 8);
            int y = r.RandiRange(26, 34);
            if (postX < 0 || x + 8 < postX - 1 || x > postX + 5)
            {
                Color bag = BackdropPalette.Hex(0xc8c8d0);
                c.Ellipse(x, y, 7, 5, bag.WithAlpha(0.55f));
                c.Rect(x + 1, y + 1, 3, 1, bag.WithAlpha(0.85f));
                c.Set(x + 6, y + 1, bag.WithAlpha(0.8f));
                c.Set(x + 7, y, bag.WithAlpha(0.6f));
            }
        }

        for (int i = 0; i < 3; i++)
        {
            int x = r.RandiRange(minX, maxX);
            int y = r.RandiRange(36, 40);
            if (postX < 0 || x < postX - 1 || x > postX + 5)
            {
                c.Set(x, y, r.Randf() < 0.5f ? BackdropPalette.Hex(0x7a5a2c) : BackdropPalette.Hex(0x4a5a30));
            }
        }
    }

    private static void Paper(PixelCanvas c, RandomNumberGenerator r, int x, int y, int w, int h)
    {
        Color paper = BackdropPalette.Hex(0xcfc8b4);
        Color shade = paper.Shadowed(0.22f);
        c.Rect(x, y, w, h, paper);
        c.Rect(x + w - 1, y, 1, h, shade);
        c.Rect(x, y + h - 1, w, 1, shade);
        c.Rect(x, y, w - 1, 1, paper.Highlighted(0.3f));
        for (int i = 0; i < (h - 3) / 2; i++)
        {
            c.Rect(x + 1, y + 2 + (i * 2), r.RandiRange(2, w - 3), 1, BackdropPalette.Hex(0x4a4658).WithAlpha(0.8f));
        }

        // Folded corner and the mesh line passing over it.
        c.Set(x + w - 2, y, shade);
        c.Set(x + w - 1, y + 1, shade);
        c.Line(x, y + h - 1, x + w - 1, y, BackdropPalette.Ink.WithAlpha(0.35f));
        c.Rect(x - 1, y - 1, w + 2, 1, BackdropPalette.Ink.WithAlpha(0.45f));
        c.Rect(x - 1, y + h, w + 2, 1, BackdropPalette.Ink.WithAlpha(0.45f));
        c.Rect(x - 1, y, 1, h, BackdropPalette.Ink.WithAlpha(0.45f));
        c.Rect(x + w, y, 1, h, BackdropPalette.Ink.WithAlpha(0.45f));
    }

    private static void Tape(PixelCanvas c, int x, int y, int length, bool rising)
    {
        for (int i = 0; i < length; i++)
        {
            int py = rising ? y + length - i : y + i;
            bool yellow = (i / 2 & 1) == 0;
            Color color = yellow ? BackdropPalette.Hazard.Mid : BackdropPalette.Ink;
            c.Set(x + i, py, color);
            c.Set(x + i, py + 1, color.Shadowed(0.2f));
        }

        c.Set(x + length, rising ? y : y + length, BackdropPalette.Hazard.Mid.WithAlpha(0.7f));
    }

    private static void AlleyFloor(PixelCanvas c, RandomNumberGenerator r)
    {
        // A dropped kerb opening: dark floor that widens toward the viewer.
        for (int y = 19; y < height; y++)
        {
            float t = (y - 19) / (float)(height - 20);
            int left = (int)MathF.Round(20f - (t * 14f));
            int right = (int)MathF.Round(60f + (t * 14f));
            for (int x = left; x <= right; x++)
            {
                float dither = Math.Clamp((y - 19) / 6f, 0f, 1f);
                if (dither < 1f && dither < BackdropPaint.Threshold(x, y))
                {
                    continue;
                }

                Color color = BackdropPalette.Hex(0x1b1b22).Mixed(BackdropPalette.Asphalt, t * 0.9f);
                float n = BackdropPalette.Noise(x, y, 71);
                if (n < 0.14f)
                {
                    color = color.Shadowed(0.2f);
                }
                else if (n > 0.92f)
                {
                    color = color.Highlighted(0.08f);
                }

                if (x <= left + 1 || x >= right - 1)
                {
                    color = BackdropPalette.ConcreteDark.Mid.Shadowed(0.15f);
                    if (x == left || x == right)
                    {
                        color = BackdropPalette.ConcreteDark.Light;
                    }
                }

                c.Put(x, y, color);
            }
        }

        // Cracks and a puddle.
        BackdropPaint.Crack(c, 28 + r.RandiRange(0, 10), 24, 14, BackdropPalette.Soot, r, 1, 1);
        c.Ellipse(52, 36, 10, 3, BackdropPalette.Hex(0x1e2436));
        c.Rect(54, 37, 4, 1, BackdropPalette.Hex(0x4a5a7a).WithAlpha(0.7f));
    }

    private static void Chevrons(PixelCanvas c, int rgb)
    {
        Color glow = BackdropPalette.Hex(rgb);
        DrawChevron(c, 40, 22, 9, 6, glow, 2);
        DrawChevron(c, 40, 33, 13, 8, glow, 3);
    }

    private static void DrawChevron(PixelCanvas c, int cx, int apexY, int halfWidth, int rise, Color glow, int thickness)
    {
        for (int pass = 0; pass < 2; pass++)
        {
            for (int t = 0; t < thickness + (pass == 0 ? 2 : 0); t++)
            {
                int offset = pass == 0 ? t - 1 : t;
                Color color = pass == 0 ? BackdropPalette.Ink : t == 0 ? glow.Highlighted(0.25f) : t == thickness - 1 ? BackdropPalette.Hazard.Mid.Shadowed(0.1f) : glow;
                int apex = apexY - offset - (pass == 0 ? 0 : 0);
                c.Line(cx - halfWidth, apex - rise, cx, apex, color);
                c.Line(cx + halfWidth, apex - rise, cx, apex, color);
                if (pass == 1 && t == 0)
                {
                    c.Set(cx, apex, glow.Highlighted(0.4f));
                }
            }
        }
    }

    private static void BrickWall(PixelCanvas c, RandomNumberGenerator r)
    {
        int top = 6;
        for (int y = top; y < height; y++)
        {
            int row = (y - top) / 4;
            int off = (row & 1) * 4;
            for (int x = 0; x < 64; x++)
            {
                int b = (x + off) / 8;
                Color tone = BackdropPalette.BrickTones[(int)(BackdropPalette.Noise(b, row, 53) * BackdropPalette.BrickTones.Length)].Highlighted(0.12f);
                int py = (y - top) % 4;
                Color color = py == 3 || ((x + off) % 8) == 7 ? BackdropPalette.Mortar : py == 0 ? tone.Highlighted(0.1f) : tone;
                c.Put(x, y, color);
            }
        }

        // Coping stones along the top.
        c.Rect(0, 5, 64, 4, BackdropPalette.Concrete.Mid);
        c.Rect(0, 5, 64, 1, BackdropPalette.Concrete.Glint);
        c.Rect(0, 8, 64, 1, BackdropPalette.Concrete.Dark);
        for (int x = 11; x < 64; x += 16)
        {
            c.Rect(x, 6, 1, 3, BackdropPalette.Concrete.Deep);
        }

        // Pilasters at both ends.
        foreach (int x in new[] { 0, 58 })
        {
            c.Rect(x, 9, 6, 35, BackdropPalette.BrickTones[3].Highlighted(0.1f));
            for (int y = 9; y < 44; y += 4)
            {
                c.Rect(x, y + 3, 6, 1, BackdropPalette.Mortar);
            }

            c.Rect(x, 9, 6, 1, BackdropPalette.BrickTones[3].Highlighted(0.3f));
            c.Rect(x == 0 ? 0 : 58, 9, 1, 35, BackdropPalette.BrickTones[3].Highlighted(0.22f));
            c.Rect(x == 0 ? 5 : 63, 9, 1, 35, BackdropPalette.BrickTones[3].Shadowed(0.3f));
            c.Rect(x - 1 < 0 ? 0 : x - 1, 3, 8, 3, BackdropPalette.Concrete.Light);
        }

        BackdropPaint.Blotch(c, 12, 38, 8, 4, BackdropPalette.Soot.WithAlpha(0.5f), r, 1.2f);
        BackdropPaint.Blotch(c, 50, 30, 6, 6, BackdropPalette.Green.Dark.WithAlpha(0.25f), r, 1.2f);
        BackdropPaint.Crack(c, 52, 12, 14, BackdropPalette.Soot, r);
    }

    private static void ServiceDoor(PixelCanvas c, RandomNumberGenerator r)
    {
        int x = 20;
        int y = 12;
        int w = 24;
        int h = 32;
        // Stone frame with a lintel and a threshold step.
        c.Rect(x - 3, y - 4, w + 6, 4, BackdropPalette.Concrete.Mid);
        c.Rect(x - 3, y - 4, w + 6, 1, BackdropPalette.Concrete.Glint);
        c.Rect(x - 3, y - 1, w + 6, 1, BackdropPalette.Concrete.Dark);
        c.Rect(x - 3, y, 3, h, BackdropPalette.ConcreteDark.Mid);
        c.Rect(x + w, y, 3, h, BackdropPalette.ConcreteDark.Dark);
        c.Rect(x - 3, y, 1, h, BackdropPalette.ConcreteDark.Light);
        c.Rect(x - 1, y, 1, h, BackdropPalette.Ink);
        c.Rect(x + w, y, 1, h, BackdropPalette.Ink);
        c.Rect(x - 1, y, w + 2, 1, BackdropPalette.Ink);
        // Boards.
        BackdropRamp[] tones = [BackdropPalette.WoodGrey, BackdropPalette.Wood, BackdropPalette.WoodDark, BackdropPalette.WoodGrey];
        int board = 0;
        for (int px = x; px < x + w; px += 6)
        {
            BackdropRamp tone = tones[board % tones.Length];
            board++;
            int bw = Math.Min(6, x + w - px);
            c.Rect(px, y + 1, bw, h - 3, tone.Mid);
            c.Rect(px, y + 1, 1, h - 3, tone.Light);
            c.Rect(px + bw - 1, y + 1, 1, h - 3, tone.Deep);
            for (int g = 0; g < 4; g++)
            {
                int gy = y + 3 + r.RandiRange(0, h - 8);
                c.Rect(px + 2, gy, 1, r.RandiRange(2, 5), tone.Dark);
            }
        }

        // Cross braces.
        c.Rect(x, y + 6, w, 3, BackdropPalette.WoodDark.Mid);
        c.Rect(x, y + 6, w, 1, BackdropPalette.WoodDark.Light);
        c.Rect(x, y + 8, w, 1, BackdropPalette.WoodDark.Deep);
        c.Rect(x, y + h - 9, w, 3, BackdropPalette.WoodDark.Mid);
        c.Rect(x, y + h - 9, w, 1, BackdropPalette.WoodDark.Light);
        c.Rect(x, y + h - 7, w, 1, BackdropPalette.WoodDark.Deep);
        BackdropPaint.Stroke(c, x + 1, y + h - 8, x + w - 2, y + 8, 3, BackdropPalette.WoodDark);
        // Hinges, handle and plate.
        BackdropRamp iron = BackdropPalette.IronDark;
        c.Rect(x, y + 6, 8, 3, iron.Mid);
        c.Rect(x, y + 6, 8, 1, iron.Light);
        c.Rect(x, y + h - 9, 8, 3, iron.Mid);
        c.Rect(x, y + h - 9, 8, 1, iron.Light);
        c.Set(x + 1, y + 7, BackdropPalette.Steel.Glint);
        c.Set(x + 1, y + h - 8, BackdropPalette.Steel.Glint);
        int hx = x + w - 6;
        c.Rect(hx, y + 14, 4, 7, iron.Dark);
        c.Rect(hx, y + 14, 4, 1, iron.Light);
        c.Ellipse(hx, y + 17, 4, 5, BackdropPalette.Steel.Dark);
        c.Rect(hx + 1, y + 18, 2, 2, BackdropPalette.Ink);
        c.Set(hx + 1, y + 17, BackdropPalette.Steel.Glint);
        c.Rect(hx + 1, y + 15, 2, 1, BackdropPalette.Ink);
        // Dark gap under the door, and the step.
        c.Rect(x, y + h - 2, w, 1, BackdropPalette.Soot);
        c.Rect(x + 3, y + h - 2, w - 8, 1, BackdropPalette.Ink);
        c.Rect(x - 3, y + h - 1, w + 6, 1, BackdropPalette.ConcreteDark.Mid);
        BackdropPaint.Blotch(c, x + 8, y + h - 5, 7, 3, BackdropPalette.Soot.WithAlpha(0.5f), r, 1f);
        // Number plate.
        c.Rect(x + 9, y - 3, 6, 3, BackdropPalette.Hex(0xcfc5a4));
        c.Set(x + 10, y - 2, BackdropPalette.Ink);
        c.Set(x + 12, y - 2, BackdropPalette.Ink);
        c.Set(x + 13, y - 2, BackdropPalette.Ink);
    }

    private static void Lamp(PixelCanvas c, RandomNumberGenerator r)
    {
        int x = 49;
        int y = 16;
        c.Rect(x, y - 2, 6, 2, BackdropPalette.Iron.Dark);
        c.Rect(x - 1, y, 8, 1, BackdropPalette.Ink);
        c.Rect(x, y + 1, 6, 5, r.Randf() < 0.9f ? BackdropPalette.GlassDark : BackdropPalette.GlassDeep);
        c.Set(x + 1, y + 2, BackdropPalette.GlassDark.Highlighted(0.3f));
        c.Set(x + 2, y + 3, BackdropPalette.GlassDark.Highlighted(0.15f));
        c.Rect(x, y + 6, 6, 1, BackdropPalette.Iron.Dark);
        c.Rect(x - 1, y + 1, 1, 6, BackdropPalette.Ink);
        c.Rect(x + 6, y + 1, 1, 6, BackdropPalette.Ink);
        c.Rect(x + 2, y + 1, 1, 5, BackdropPalette.Iron.Mid.WithAlpha(0.8f));
        c.Rect(x + 3, y + 7, 1, 1, BackdropPalette.Ink);
    }
}
