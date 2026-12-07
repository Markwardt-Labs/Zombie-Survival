namespace Markwardt.ZombieSurvival;

/// <summary>Paints the 128 x 220 weathered brick wall that fills the gaps between the street facades.</summary>
internal static class BackdropWalls
{
    private static readonly int[] BandY = [56, 116, 176];
    private static readonly int[] SlotX = [6, 46, 86];
    private static readonly int[] FloorTop = [6, 59, 119];

    public static PixelCanvas Wall(int seed)
    {
        RandomNumberGenerator r = BackdropPalette.Random(seed, 11);
        PixelCanvas c = new(128, 220);
        Bricks(c);
        Bands(c);
        Plinth(c);

        List<int> pipeXs = [8, 44, 84, 120];
        int pipeX = pipeXs[r.RandiRange(0, pipeXs.Count - 1)];
        int escapeSlot = r.RandiRange(0, 2);
        bool escape = r.Randf() < 0.75f;
        for (int floor = 0; floor < 3; floor++)
        {
            for (int slot = 0; slot < 3; slot++)
            {
                UpperSlot(c, r, floor, slot);
            }
        }

        for (int slot = 0; slot < 3; slot++)
        {
            GroundSlot(c, r, slot);
        }

        if (escape)
        {
            FireEscape(c, r, SlotX[escapeSlot], r.RandiRange(0, 1));
        }

        DownPipe(c, r, pipeX);
        if (r.Randf() < 0.5f)
        {
            int y = r.RandiRange(34, 48);
            int x0 = r.RandiRange(8, 40);
            BackdropPaint.HCyl(c, x0, y, r.RandiRange(24, 50), 3, BackdropPalette.Iron);
        }

        Weathering(c, r);
        BackdropPaint.VerticalGrime(c, 0.22f, 40, 0.3f, 36);
        c.Rect(0, 0, 128, 1, BackdropPalette.Ink);
        return c;
    }

    private static void Bricks(PixelCanvas c)
    {
        int rows = c.Height / 4;
        for (int row = 0; row < rows; row++)
        {
            int offset = (row & 1) * 4;
            for (int b = 0; b < 17; b++)
            {
                int x = (b * 8) - offset;
                Color tone = BackdropPalette.BrickTones[(int)(BackdropPalette.Noise(((b % 16) + 16) % 16, row, 3) * BackdropPalette.BrickTones.Length)];
                float grain = BackdropPalette.Noise(((b % 16) + 16) % 16, row, 9);
                if (grain > 0.9f)
                {
                    tone = tone.Highlighted(0.14f);
                }
                else if (grain < 0.08f)
                {
                    tone = tone.Shadowed(0.25f);
                }

                int y = row * 4;
                for (int px = 0; px < 8; px++)
                {
                    int wx = (((x + px) % 128) + 128) % 128;
                    bool mortarCol = px == 7;
                    for (int py = 0; py < 4; py++)
                    {
                        Color color;
                        if (py == 3 || mortarCol)
                        {
                            color = BackdropPalette.Mortar;
                        }
                        else if (py == 0)
                        {
                            color = tone.Highlighted(0.1f);
                        }
                        else if (py == 2)
                        {
                            color = tone.Shadowed(0.08f);
                        }
                        else
                        {
                            color = tone;
                        }

                        if (px == 0 && py < 3)
                        {
                            color = color.Highlighted(0.06f);
                        }

                        c.Put(wx, y + py, color);
                    }
                }
            }
        }
    }

    private static void Bands(PixelCanvas c)
    {
        foreach (int y in BandY)
        {
            c.Rect(0, y, 128, 1, BackdropPalette.Concrete.Mid.Shadowed(0.35f));
            c.Rect(0, y + 1, 128, 1, BackdropPalette.ConcreteDark.Light);
            c.Rect(0, y + 2, 128, 1, BackdropPalette.ConcreteDark.Mid);
            c.Rect(0, y + 3, 128, 1, BackdropPalette.ConcreteDark.Deep);
            c.Rect(0, y + 4, 128, 1, BackdropPalette.Soot);
            for (int x = 0; x < 128; x++)
            {
                if (BackdropPalette.Noise(x, y, 41) < 0.18f)
                {
                    c.Put(x, y + 2, BackdropPalette.ConcreteDark.Dark);
                }
            }
        }

        // Coping along the top edge so the wall has a clean silhouette against the sky.
        c.Rect(0, 0, 128, 6, BackdropPalette.ConcreteDark.Mid);
        c.Rect(0, 0, 128, 1, BackdropPalette.Ink);
        c.Rect(0, 1, 128, 1, BackdropPalette.ConcreteDark.Light);
        c.Rect(0, 4, 128, 1, BackdropPalette.ConcreteDark.Dark);
        c.Rect(0, 5, 128, 1, BackdropPalette.Soot);
        for (int x = 0; x < 128; x++)
        {
            if (BackdropPalette.Noise(x, 3, 43) < 0.2f)
            {
                c.Put(x, 2, BackdropPalette.ConcreteDark.Dark);
            }
        }
    }

    private static void Plinth(PixelCanvas c)
    {
        int top = 210;
        c.Rect(0, top, 128, 10, BackdropPalette.ConcreteDark.Dark);
        c.Rect(0, top, 128, 1, BackdropPalette.ConcreteDark.Light);
        c.Rect(0, top + 1, 128, 1, BackdropPalette.ConcreteDark.Mid);
        for (int x = 0; x < 128; x += 32)
        {
            c.Rect(x, top + 2, 1, 8, BackdropPalette.Soot);
        }

        for (int x = 0; x < 128; x++)
        {
            for (int y = top + 2; y < 220; y++)
            {
                float n = BackdropPalette.Noise(x, y, 47);
                if (n < 0.1f)
                {
                    c.Put(x, y, BackdropPalette.ConcreteDark.Deep);
                }
                else if (n > 0.93f)
                {
                    c.Put(x, y, BackdropPalette.ConcreteDark.Mid);
                }
            }
        }
    }

    private static void UpperSlot(PixelCanvas c, RandomNumberGenerator r, int floor, int slot)
    {
        int x = SlotX[slot];
        int top = FloorTop[floor];
        float roll = r.Randf();
        if (roll < 0.62f)
        {
            int kind = r.RandiRange(0, 99);
            Window(c, r, x + 11, top + 12, 14, 24, kind);
        }
        else if (roll < 0.72f)
        {
            Vent(c, r, x + 12 + r.RandiRange(-3, 3), top + 18 + r.RandiRange(-4, 6));
        }
        else if (roll < 0.82f)
        {
            AirConditioner(c, r, x + 9, top + 22);
        }
        else if (roll < 0.9f)
        {
            Poster(c, r, x + 10 + r.RandiRange(0, 6), top + 14 + r.RandiRange(0, 8));
        }
        else if (roll < 0.95f)
        {
            Sign(c, r, x + 6, top + 20);
        }
    }

    private static void Window(PixelCanvas c, RandomNumberGenerator r, int x, int y, int w, int h, int kindRoll)
    {
        // Lit windows are rarer than dark ones.
        int kind = kindRoll < 40 ? 0 : kindRoll < 62 ? 1 : kindRoll < 74 ? 2 : kindRoll < 86 ? 3 : kindRoll < 94 ? 4 : 5;
        BackdropRamp stone = BackdropPalette.ConcreteDark;
        c.Rect(x - 2, y - 3, w + 4, 2, stone.Light);
        c.Rect(x - 2, y - 3, w + 4, 1, stone.Glint.Shadowed(0.1f));
        c.Rect(x - 2, y - 1, w + 4, 1, stone.Dark);
        c.Rect(x - 1, y - 1, w + 2, h + 2, BackdropPalette.Ink);
        Color glassA = BackdropPalette.GlassDark;
        Color glassB = BackdropPalette.GlassDeep;
        switch (kind)
        {
            case 1:
                BackdropPaint.Halo(c, x + (w / 2), y + (h / 2), w, h, BackdropPalette.GlowWarm, 0.6f);
                c.Rect(x - 1, y - 1, w + 2, h + 2, BackdropPalette.Ink);
                for (int py = 0; py < h; py++)
                {
                    Color lit = py < h / 3 ? BackdropPalette.Glow : py < h * 2 / 3 ? BackdropPalette.GlowWarm : BackdropPalette.GlowDeep;
                    c.Rect(x, y + py, w, 1, lit);
                }

                if (r.Randf() < 0.6f)
                {
                    c.Rect(x, y, 4, h - 6, BackdropPalette.GlowDeep.Shadowed(0.4f));
                    c.Rect(x + w - 3, y, 3, h - 9, BackdropPalette.GlowDeep.Shadowed(0.4f));
                    c.Rect(x + 4, y, 1, h - 6, BackdropPalette.GlowDeep.Shadowed(0.2f));
                }
                else
                {
                    int sx = x + r.RandiRange(3, w - 6);
                    c.Ellipse(sx, y + h - 11, 4, 4, BackdropPalette.GlowDeep.Shadowed(0.6f));
                    c.Rect(sx - 1, y + h - 7, 6, 7, BackdropPalette.GlowDeep.Shadowed(0.6f));
                }

                Mullions(c, x, y, w, h, BackdropPalette.WoodDark.Dark);
                break;
            case 2:
                for (int py = 0; py < h; py++)
                {
                    c.Rect(x, y + py, w, 1, py % 4 < 2 ? BackdropPalette.GlassDeep : BackdropPalette.GlassDark);
                }

                for (int i = 0; i < 4; i++)
                {
                    int by = y + 3 + (i * (h - 6) / 3) + r.RandiRange(-1, 1);
                    BackdropPaint.Stroke(c, x - 1, by + r.RandiRange(-2, 2), x + w, by + r.RandiRange(-2, 2), 4, BackdropPalette.WoodGrey);
                    c.Set(x + 1, by, BackdropPalette.Steel.Glint);
                    c.Set(x + w - 2, by + 1, BackdropPalette.Steel.Glint);
                }

                break;
            case 3:
                c.Rect(x, y, w, h, BackdropPalette.BrickTones[2].Highlighted(0.1f));
                for (int row = 0; row < h / 4 + 1; row++)
                {
                    int off = (row & 1) * 4;
                    c.Rect(x, y + (row * 4) + 3, w, 1, BackdropPalette.Mortar);
                    for (int bx = off; bx < w; bx += 8)
                    {
                        c.Rect(x + bx + 7, y + (row * 4), 1, 4, BackdropPalette.Mortar);
                    }
                }

                c.Rect(x, y, w, 2, BackdropPalette.Soot);
                break;
            case 4:
                c.Rect(x, y, w, h, glassA);
                c.Rect(x, y + h / 2, w, h / 2, glassB);
                c.Line(x + 1, y + h - 2, x + w - 2, y + 3, glassA.Highlighted(0.2f));
                c.Rect(x, y, 3, 1, BackdropPalette.Moon.Shadowed(0.5f));
                List<Vector2I> shardA = [new(x, y), new(x + 5, y), new(x + 1, y + 6)];
                c.Polygon(shardA, glassB.Darkened(0.5f));
                List<Vector2I> shardB = [new(x + w, y + h), new(x + w - 6, y + h), new(x + w - 1, y + h - 8)];
                c.Polygon(shardB, glassB.Darkened(0.5f));
                c.Set(x + 5, y + 1, BackdropPalette.Moon);
                c.Set(x + w - 7, y + h - 1, BackdropPalette.Moon.Shadowed(0.3f));
                Mullions(c, x, y, w, h, BackdropPalette.Iron.Dark);
                break;
            case 5:
                for (int py = 0; py < h; py++)
                {
                    c.Rect(x, y + py, w, 1, py < 3 ? BackdropPalette.GlassDark : BackdropPalette.GlassDeep);
                }

                c.Rect(x + 3, y + 3, w - 6, h - 8, BackdropPalette.Green.Dark.Shadowed(0.2f));
                for (int py = y + 3; py < y + h - 5; py += 2)
                {
                    c.Rect(x + 3, py, w - 6, 1, BackdropPalette.Green.Deep);
                }

                Mullions(c, x, y, w, h, BackdropPalette.Iron.Dark);
                break;
            default:
                for (int py = 0; py < h; py++)
                {
                    c.Rect(x, y + py, w, 1, py < h / 2 ? glassA : glassB);
                }

                c.Line(x + 2, y + 9, x + 8, y + 2, glassA.Highlighted(0.16f));
                c.Line(x + 4, y + 14, x + 11, y + 5, glassA.Highlighted(0.1f));
                c.Rect(x, y, w, 1, glassA.Shadowed(0.3f));
                c.Set(x + 1, y + 1, BackdropPalette.Moon.Shadowed(0.4f));
                Mullions(c, x, y, w, h, BackdropPalette.Iron.Dark);
                break;
        }

        // Sill with a drop of shadow, and grime running down below it.
        c.Rect(x - 2, y + h + 1, w + 4, 2, stone.Mid);
        c.Rect(x - 2, y + h + 1, w + 4, 1, stone.Light);
        c.Rect(x - 1, y + h + 3, w + 2, 1, BackdropPalette.Soot);
        int streaks = r.RandiRange(1, 3);
        for (int i = 0; i < streaks; i++)
        {
            BackdropPaint.Streak(c, x + r.RandiRange(-1, w), y + h + 4, r.RandiRange(8, 22), BackdropPalette.Soot.WithAlpha(0.55f), r);
        }
    }

    private static void Mullions(PixelCanvas c, int x, int y, int w, int h, Color frame)
    {
        c.Rect(x + (w / 2), y, 1, h, frame);
        c.Rect(x, y + (h * 2 / 5), w, 1, frame);
        c.Rect(x, y, 1, h, frame.Shadowed(0.1f));
        c.Rect(x + w - 1, y, 1, h, frame.Shadowed(0.2f));
    }

    private static void Vent(PixelCanvas c, RandomNumberGenerator r, int x, int y)
    {
        BackdropPaint.Slab(c, x, y, 12, 12, BackdropPalette.Iron);
        c.Frame(x - 1, y - 1, 14, 14, BackdropPalette.Ink);
        c.Rect(x + 2, y + 2, 8, 8, BackdropPalette.IronDark.Deep);
        if (r.Randf() < 0.5f)
        {
            for (int i = 0; i < 4; i++)
            {
                c.Rect(x + 2, y + 2 + (i * 2), 8, 1, BackdropPalette.Iron.Mid);
                c.Rect(x + 2, y + 3 + (i * 2), 8, 1, BackdropPalette.Soot);
            }
        }
        else
        {
            c.Ellipse(x + 2, y + 2, 8, 8, BackdropPalette.Soot);
            c.Line(x + 6, y + 2, x + 6, y + 9, BackdropPalette.Iron.Mid);
            c.Line(x + 2, y + 6, x + 9, y + 6, BackdropPalette.Iron.Mid);
            c.Line(x + 3, y + 3, x + 8, y + 8, BackdropPalette.Iron.Dark);
            c.Line(x + 8, y + 3, x + 3, y + 8, BackdropPalette.Iron.Dark);
        }

        BackdropPaint.Streak(c, x + 3, y + 13, 14, BackdropPalette.Soot.WithAlpha(0.5f), r);
        BackdropPaint.Streak(c, x + 9, y + 13, 9, BackdropPalette.Soot.WithAlpha(0.5f), r);
    }

    private static void AirConditioner(PixelCanvas c, RandomNumberGenerator r, int x, int y)
    {
        c.Rect(x + 2, y + 15, 3, 2, BackdropPalette.Soot);
        c.Rect(x + 17, y + 15, 3, 2, BackdropPalette.Soot);
        BackdropPaint.Slab(c, x, y, 22, 15, BackdropPalette.Steel);
        c.Frame(x - 1, y - 1, 24, 17, BackdropPalette.Ink);
        c.Rect(x + 2, y + 2, 12, 11, BackdropPalette.IronDark.Dark);
        c.Ellipse(x + 3, y + 3, 10, 9, BackdropPalette.Soot);
        c.Line(x + 8, y + 3, x + 8, y + 11, BackdropPalette.Iron.Mid);
        c.Line(x + 3, y + 7, x + 12, y + 7, BackdropPalette.Iron.Mid);
        for (int i = 0; i < 5; i++)
        {
            c.Rect(x + 16, y + 3 + (i * 2), 4, 1, BackdropPalette.Steel.Dark);
        }

        c.Set(x + 19, y + 12, r.Randf() < 0.5f ? BackdropPalette.GreenLight : BackdropPalette.RedLight);
        BackdropPaint.Streak(c, x + 3, y + 17, 16, BackdropPalette.Soot.WithAlpha(0.6f), r);
        BackdropPaint.Streak(c, x + 18, y + 17, 20, BackdropPalette.Soot.WithAlpha(0.5f), r);
    }

    private static void Poster(PixelCanvas c, RandomNumberGenerator r, int x, int y)
    {
        int w = r.RandiRange(9, 14);
        int h = r.RandiRange(12, 18);
        Color[] papers =
        [
            BackdropPalette.Hex(0xb8a77c), BackdropPalette.Hex(0x9aa8a0), BackdropPalette.Hex(0xb88a6a), BackdropPalette.Hex(0x8a8aa8), BackdropPalette.Hex(0xc4bca4),
        ];
        Color paper = BackdropPalette.Pick(r, papers).Shadowed(0.18f);
        c.Rect(x + 1, y + 1, w, h, BackdropPalette.Soot.WithAlpha(0.6f));
        c.Rect(x, y, w, h, paper);
        c.Rect(x, y, w, 1, paper.Highlighted(0.2f));
        c.Rect(x + w - 1, y, 1, h, paper.Shadowed(0.2f));
        Color ink = BackdropPalette.Ink.Highlighted(0.1f);
        c.Rect(x + 2, y + 2, w - 4, 3, r.Randf() < 0.5f ? BackdropPalette.RedLight.Shadowed(0.2f) : ink);
        for (int i = 0; i < (h - 8) / 2; i++)
        {
            c.Rect(x + 2, y + 7 + (i * 2), r.RandiRange(3, w - 4), 1, ink.WithAlpha(0.7f));
        }

        // Torn corner and peeling edge.
        c.Rect(x + w - 3, y + h - 3, 3, 3, BackdropPalette.BrickTones[1]);
        c.Set(x + w - 3, y + h - 3, paper.Shadowed(0.3f));
        c.Set(x + w - 4, y + h - 1, paper.Shadowed(0.3f));
    }

    private static void Sign(PixelCanvas c, RandomNumberGenerator r, int x, int y)
    {
        Color[] boards = [BackdropPalette.Hex(0x3a5a74), BackdropPalette.Hex(0x7a3430), BackdropPalette.Hex(0x4a6a50), BackdropPalette.Hex(0x7a6a34)];
        Color board = BackdropPalette.Pick(r, boards);
        int w = 24;
        int h = 9;
        c.Rect(x + 2, y - 4, 1, 4, BackdropPalette.Iron.Dark);
        c.Rect(x + w - 3, y - 4, 1, 4, BackdropPalette.Iron.Dark);
        BackdropPaint.Slab(c, x, y, w, h, BackdropRamp.Of(board));
        c.Frame(x - 1, y - 1, w + 2, h + 2, BackdropPalette.Ink);
        Color letter = BackdropPalette.Hex(0xcfc5a4).Shadowed(0.12f);
        int lx = x + 3;
        while (lx < x + w - 4)
        {
            int lw = r.RandiRange(2, 3);
            c.Rect(lx, y + 3, lw, 4, letter);
            if (r.Randf() < 0.5f)
            {
                c.Rect(lx + 1, y + 4, 1, 1, board.Shadowed(0.2f));
            }

            lx += lw + 1;
        }

        c.Rect(x + 3, y + h - 1, 6, 1, BackdropPalette.Soot);
        BackdropPaint.Streak(c, x + 6, y + h + 1, 10, BackdropPalette.Soot.WithAlpha(0.55f), r);
    }

    private static void GroundSlot(PixelCanvas c, RandomNumberGenerator r, int slot)
    {
        int x = SlotX[slot];
        float roll = r.Randf();
        int floorY = 209;
        if (roll < 0.28f)
        {
            SteelDoor(c, r, x + 11, floorY - 28);
        }
        else if (roll < 0.46f)
        {
            Shutter(c, r, x + 4, floorY - 30, 28);
        }
        else if (roll < 0.62f)
        {
            Poster(c, r, x + 6, floorY - 24);
            Poster(c, r, x + 18 + r.RandiRange(0, 4), floorY - 26 + r.RandiRange(-2, 3));
            if (r.Randf() < 0.5f)
            {
                Poster(c, r, x + 28 - r.RandiRange(0, 2), floorY - 21);
            }
        }
        else if (roll < 0.78f)
        {
            WallLamp(c, r, x + 18, floorY - 30);
            ElectricBox(c, r, x + 6 + r.RandiRange(0, 4), floorY - 20);
        }
        else if (roll < 0.9f)
        {
            BarredWindow(c, x + 11, floorY - 30);
        }
    }

    private static void BarredWindow(PixelCanvas c, int x, int y)
    {
        c.Rect(x - 2, y - 2, 18, 2, BackdropPalette.ConcreteDark.Light);
        c.Frame(x - 1, y - 1, 16, 16, BackdropPalette.Ink);
        c.Rect(x, y, 14, 14, BackdropPalette.GlassDeep);
        c.Rect(x, y, 14, 3, BackdropPalette.GlassDark);
        for (int i = 0; i < 5; i++)
        {
            BackdropPaint.Cyl(c, x + 1 + (i * 3), y, 2, 14, BackdropPalette.Iron);
        }

        c.Rect(x - 2, y + 15, 18, 2, BackdropPalette.ConcreteDark.Mid);
        c.Rect(x - 1, y + 17, 16, 1, BackdropPalette.Soot);
    }

    private static void SteelDoor(PixelCanvas c, RandomNumberGenerator r, int x, int y)
    {
        int w = 14;
        int h = 28;
        c.Rect(x - 2, y - 3, w + 4, 3, BackdropPalette.ConcreteDark.Light);
        c.Rect(x - 2, y - 1, w + 4, 1, BackdropPalette.ConcreteDark.Dark);
        c.Rect(x - 2, y, 2, h, BackdropPalette.ConcreteDark.Mid);
        c.Rect(x + w, y, 2, h, BackdropPalette.ConcreteDark.Dark);
        Color[] paints = [BackdropPalette.Hex(0x4a6a60), BackdropPalette.Hex(0x5a5a72), BackdropPalette.Hex(0x6a4a42), BackdropPalette.Hex(0x66666e)];
        BackdropRamp paint = BackdropRamp.Of(BackdropPalette.Pick(r, paints));
        BackdropPaint.Slab(c, x, y, w, h, paint);
        c.Frame(x - 1, y - 1, w + 2, h + 1, BackdropPalette.Ink);
        c.Rect(x + 2, y + 3, w - 4, 8, paint.Dark);
        c.Rect(x + 2, y + 14, w - 4, 11, paint.Dark);
        c.Rect(x + 2, y + 3, w - 4, 1, paint.Light);
        c.Rect(x + 2, y + 14, w - 4, 1, paint.Light);
        c.Rect(x + 3, y + 15, 1, 9, paint.Mid);
        c.Rect(x + w - 4, y + 12, 3, 1, BackdropPalette.Steel.Mid);
        c.Rect(x + w - 6, y + 12, 5, 2, BackdropPalette.Steel.Dark);
        c.Rect(x + w - 6, y + 12, 5, 1, BackdropPalette.Steel.Glint);
        c.Rect(x + 1, y + 6, 1, 3, BackdropPalette.Iron.Deep);
        c.Rect(x + 1, y + 18, 1, 3, BackdropPalette.Iron.Deep);
        c.Rect(x, y + h - 2, w, 2, BackdropPalette.Rust.Dark);
        BackdropPaint.Blotch(c, x + 5, y + h - 5, 4, 3, BackdropPalette.Rust.Mid.WithAlpha(0.6f), r, 1f);
        BackdropPaint.Streak(c, x + 3, y + 11, 8, BackdropPalette.Rust.Dark.WithAlpha(0.6f), r);
    }

    private static void Shutter(PixelCanvas c, RandomNumberGenerator r, int x, int y, int w)
    {
        int h = 30;
        BackdropPaint.Slab(c, x, y, w, h, BackdropPalette.Iron);
        c.Frame(x - 1, y - 1, w + 2, h + 1, BackdropPalette.Ink);
        for (int py = y + 1; py < y + h - 1; py += 3)
        {
            c.Rect(x + 1, py, w - 2, 1, BackdropPalette.Iron.Light);
            c.Rect(x + 1, py + 1, w - 2, 1, BackdropPalette.Iron.Mid);
            c.Rect(x + 1, py + 2, w - 2, 1, BackdropPalette.Iron.Dark);
        }

        c.Rect(x + 1, y + 1, w - 2, 3, BackdropPalette.IronDark.Dark);
        Color[] tags = [BackdropPalette.Hex(0xb04a6a), BackdropPalette.Hex(0x4a9ab0), BackdropPalette.Hex(0xc8a63c)];
        Color tag = BackdropPalette.Pick(r, tags).Shadowed(0.15f);
        int tx = x + 3;
        int ty = y + 11;
        for (int i = 0; i < 4; i++)
        {
            int px = tx + (i * 5);
            c.Line(px, ty + 8, px + 2, ty, tag);
            c.Line(px + 2, ty, px + 4, ty + 8, tag);
            c.Line(px + 1, ty + 5, px + 3, ty + 5, tag);
        }

        c.Rect(x + (w / 2) - 2, y + h - 4, 4, 2, BackdropPalette.Steel.Dark);
        c.Rect(x, y + h - 2, w, 2, BackdropPalette.Soot);
        BackdropPaint.Streak(c, x + 8, y + 4, 12, BackdropPalette.Rust.Dark.WithAlpha(0.6f), r);
        BackdropPaint.Streak(c, x + w - 6, y + 4, 9, BackdropPalette.Rust.Dark.WithAlpha(0.6f), r);
    }

    private static void WallLamp(PixelCanvas c, RandomNumberGenerator r, int x, int y)
    {
        BackdropPaint.Halo(c, x + 2, y + 5, 14, 12, BackdropPalette.GlowWarm, 0.7f);
        c.Rect(x - 1, y, 6, 2, BackdropPalette.Iron.Dark);
        c.Rect(x, y + 2, 4, 1, BackdropPalette.Iron.Mid);
        c.Frame(x - 1, y + 2, 6, 6, BackdropPalette.Ink);
        c.Rect(x, y + 3, 4, 4, BackdropPalette.Glow);
        c.Rect(x + 1, y + 4, 2, 2, BackdropPalette.Hex(0xfff2c0));
    }

    private static void ElectricBox(PixelCanvas c, RandomNumberGenerator r, int x, int y)
    {
        BackdropPaint.Slab(c, x, y, 10, 13, BackdropPalette.Iron);
        c.Frame(x - 1, y - 1, 12, 15, BackdropPalette.Ink);
        c.Rect(x + 2, y + 2, 6, 7, BackdropPalette.IronDark.Dark);
        c.Set(x + 3, y + 3, r.Randf() < 0.5f ? BackdropPalette.GreenLight : BackdropPalette.RedLight);
        c.Set(x + 6, y + 3, BackdropPalette.RedLight.Shadowed(0.4f));
        c.Rect(x + 3, y + 6, 4, 1, BackdropPalette.Steel.Dark);
        c.Rect(x + 4, y + 10, 2, 2, BackdropPalette.Steel.Mid);
        BackdropPaint.HCyl(c, x - 6, y + 4, 6, 2, BackdropPalette.IronDark);
    }

    private static void DownPipe(PixelCanvas c, RandomNumberGenerator r, int x)
    {
        bool rusty = r.Randf() < 0.4f;
        BackdropRamp ramp = rusty ? BackdropPalette.Rust : BackdropPalette.Iron;
        c.Rect(x - 1, 6, 5, 204, BackdropPalette.Ink);
        BackdropPaint.Cyl(c, x, 6, 3, 204, ramp);
        for (int y = 14; y < 205; y += 26)
        {
            c.Rect(x - 1, y, 5, 2, BackdropPalette.Ink);
            c.Rect(x, y, 3, 1, ramp.Light);
            c.Rect(x, y + 1, 3, 1, ramp.Deep);
        }

        c.Rect(x - 1, 200, 5, 3, BackdropPalette.Ink);
        c.Rect(x, 200, 3, 2, ramp.Dark);
        c.Rect(x - 1, 204, 6, 3, BackdropPalette.Ink);
        c.Rect(x, 204, 4, 2, ramp.Mid);
        for (int i = 0; i < 3; i++)
        {
            BackdropPaint.Streak(c, x + 4, 40 + (i * 50) + r.RandiRange(0, 20), r.RandiRange(14, 36), BackdropPalette.Soot.WithAlpha(0.4f), r);
        }
    }

    private static void FireEscape(PixelCanvas c, RandomNumberGenerator r, int x, int firstFloor)
    {
        int w = 36;
        int floors = firstFloor == 0 ? 2 : 1;
        BackdropRamp iron = BackdropRamp.Of(BackdropPalette.Hex(0x585b70));
        for (int f = 0; f <= floors; f++)
        {
            int floor = firstFloor + f;
            int py = FloorTop[floor] + 40;
            Platform(c, x, py, w, iron, f == 0);
        }

        for (int f = 0; f < floors; f++)
        {
            int upper = FloorTop[firstFloor + f] + 40;
            int lower = FloorTop[firstFloor + f + 1] + 40;
            bool leftToRight = (f & 1) == 0;
            int x0 = leftToRight ? x + 5 : x + w - 6;
            int x1 = leftToRight ? x + w - 10 : x + 9;
            BackdropPaint.Stroke(c, x0, upper + 3, x1, lower - 1, 2, iron);
            for (int i = 0; i < 6; i++)
            {
                int sx = (int)MathF.Round(x0 + ((x1 - x0) * i / 5f));
                int sy = (int)MathF.Round(upper + 3 + ((lower - 1 - (upper + 3)) * i / 5f));
                c.Rect(sx - 2, sy, 5, 1, iron.Light);
                c.Rect(sx - 2, sy + 1, 5, 1, BackdropPalette.Ink);
            }

            c.Line(x0 + (leftToRight ? 3 : -3), upper - 6, x1 + (leftToRight ? 3 : -3), lower - 10, iron.Mid);
        }

        // Retractable ladder hanging from the lowest platform.
        int lastY = FloorTop[firstFloor + floors] + 40;
        int lx = x + (r.Randf() < 0.5f ? 4 : w - 7);
        if (lastY + 30 < 208)
        {
            c.Rect(lx, lastY + 2, 1, 30, iron.Mid);
            c.Rect(lx + 3, lastY + 2, 1, 30, iron.Dark);
            for (int y = lastY + 5; y < lastY + 32; y += 4)
            {
                c.Rect(lx, y, 4, 1, iron.Light);
            }
        }

        // Shadow cast on the wall below each platform.
        for (int f = 0; f <= floors; f++)
        {
            int py = FloorTop[firstFloor + f] + 40;
            for (int sx = x + 1; sx < x + w - 1; sx++)
            {
                for (int sy = py + 3; sy < py + 7; sy++)
                {
                    if (((sx + sy) & 1) == 0)
                    {
                        c.Set(sx, sy, BackdropPalette.Soot.WithAlpha(0.55f));
                    }
                }
            }
        }
    }

    private static void Platform(PixelCanvas c, int x, int y, int w, BackdropRamp iron, bool top)
    {
        // Floor grate.
        c.Rect(x - 1, y - 1, w + 2, 4, BackdropPalette.Ink);
        c.Rect(x, y, w, 2, iron.Mid);
        c.Rect(x, y, w, 1, iron.Light);
        for (int gx = x; gx < x + w; gx += 2)
        {
            c.Set(gx, y + 1, iron.Dark);
        }

        // Railing: posts, top rail and a middle rail.
        int rail = y - 11;
        c.Rect(x, rail, w, 1, iron.Light);
        c.Rect(x, rail + 1, w, 1, BackdropPalette.Ink);
        c.Rect(x, rail + 5, w, 1, iron.Dark);
        for (int px = x; px < x + w; px += 5)
        {
            c.Rect(px, rail + 1, 1, 10, iron.Dark);
        }

        c.Rect(x, rail, 1, 12, iron.Light);
        c.Rect(x + w - 1, rail, 1, 12, iron.Dark);
        if (top)
        {
            c.Rect(x + 1, rail - 1, w - 2, 1, BackdropPalette.Ink);
        }
    }

    private static void Weathering(PixelCanvas c, RandomNumberGenerator r)
    {
        // Mold and damp patches, efflorescence, cracks and soot bloom. Kept away from the left and right edges.
        int patches = r.RandiRange(3, 6);
        for (int i = 0; i < patches; i++)
        {
            int px = r.RandiRange(10, 117);
            int py = r.RandiRange(10, 205);
            int kind = r.RandiRange(0, 2);
            Color tint = kind == 0 ? BackdropPalette.Green.Dark.WithAlpha(0.28f) : kind == 1 ? BackdropPalette.Hex(0x9a9aa8).WithAlpha(0.14f) : BackdropPalette.Soot.WithAlpha(0.38f);
            BackdropPaint.Blotch(c, px, py, r.RandiRange(4, 10), r.RandiRange(3, 8), tint, r, 1.2f);
        }

        int cracks = r.RandiRange(1, 3);
        for (int i = 0; i < cracks; i++)
        {
            BackdropPaint.Crack(c, r.RandiRange(12, 114), r.RandiRange(12, 150), r.RandiRange(10, 26), BackdropPalette.Soot, r);
        }

        // A few chipped bricks.
        for (int i = 0; i < 6; i++)
        {
            int px = r.RandiRange(10, 116);
            int py = r.RandiRange(10, 205);
            if (c.Get(px, py).A > 0.5f)
            {
                c.Rect(px, py, r.RandiRange(2, 4), 2, BackdropPalette.Mortar.Highlighted(0.05f));
            }
        }
    }
}
