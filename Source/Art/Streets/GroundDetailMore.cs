namespace Markwardt.ZombieSurvival;

/// <summary>Painters of the fifth round ground styles: five more sidewalks (herringbone brick, flagstone, mossy slabs, cracked concrete, checker tile) and seven more flat marks (a ladder crosswalk, a patched asphalt scar, oil, skids, a speed hump, chalk hopscotch and glass). Plain CPU painting on workers like the rest of the ground art.</summary>
internal static class GroundDetailMore
{
    /// <summary>Paints a 32 x 32 tiling sidewalk of a style from 7 up.</summary>
    public static PixelCanvas Sidewalk(int style, int variant = 0)
    {
        RandomNumberGenerator r = StreetPalette.Random(1500 + style + (variant * 101));
        PixelCanvas c = new(32, 32);
        switch (style)
        {
            case 7:
                Herringbone(c, r);
                break;
            case 8:
                Flagstone(c, r);
                break;
            case 9:
                Mossy(c, r);
                break;
            case 10:
                Cracked(c, r, variant % 3 == 0);
                break;
            default:
                Checker(c, r);
                break;
        }

        return c;
    }

    private static void Herringbone(PixelCanvas c, RandomNumberGenerator r)
    {
        Color grout = StreetPalette.Hex(0x3e3a40);
        Color[] bricks = [StreetPalette.Hex(0x9a5a48), StreetPalette.Hex(0x8a4e3e), StreetPalette.Hex(0xa86a50), StreetPalette.Hex(0x7a463c), StreetPalette.Hex(0x8a8078)];
        c.Rect(0, 0, 32, 32, grout);
        for (int by = 0; by < 4; by++)
        {
            for (int bx = 0; bx < 4; bx++)
            {
                bool horizontal = (bx + by) % 2 == 0;
                for (int k = 0; k < 2; k++)
                {
                    Color tone = bricks[r.RandiRange(0, bricks.Length - 1)];
                    int x0 = (bx * 8) + (horizontal ? 0 : k * 4);
                    int y0 = (by * 8) + (horizontal ? k * 4 : 0);
                    int w = horizontal ? 7 : 3;
                    int h = horizontal ? 3 : 7;
                    for (int y = 0; y < h; y++)
                    {
                        for (int x = 0; x < w; x++)
                        {
                            Color px = (x == 0 || y == 0) ? tone.Lightened(0.14f) : (x == w - 1 || y == h - 1) ? tone.Darkened(0.14f) : tone;
                            c.Put((x0 + x) % 32, (y0 + y) % 32, px);
                        }
                    }
                }
            }
        }
    }

    /// <summary>Lays irregular flags over a whole canvas, which wraps. A canvas wider than a tile gets its stones from a jittered grid, so none is huge.</summary>
    public static void Flagstone(PixelCanvas c, RandomNumberGenerator r)
    {
        bool strip = c.Width > 32;
        int columns = c.Width / 13;
        int count = strip ? columns * 3 : 7;
        Vector2[] seeds = new Vector2[count];
        Color[] tones = new Color[count];
        for (int i = 0; i < count; i++)
        {
            seeds[i] = strip
                ? new Vector2(((i / 3) * c.Width / columns) + r.RandiRange(0, 7) + ((i % 3) * 4), ((i % 3) * 11) + r.RandiRange(0, 5))
                : new Vector2(r.RandiRange(0, 31), r.RandiRange(0, 31));
            tones[i] = StreetPalette.Hex(0x84847c).Mixed(StreetPalette.Hex(i % 2 == 0 ? 0x9a8c78 : 0x6c7078), r.Randf() * 0.6f);
        }

        for (int y = 0; y < c.Height; y++)
        {
            for (int x = 0; x < c.Width; x++)
            {
                float best = float.MaxValue;
                float second = float.MaxValue;
                int index = 0;
                for (int i = 0; i < count; i++)
                {
                    float dx = Math.Abs(x - seeds[i].X);
                    float dy = Math.Abs(y - seeds[i].Y);
                    dx = Math.Min(dx, c.Width - dx);
                    dy = Math.Min(dy, c.Height - dy);
                    float d = MathF.Sqrt((dx * dx) + (dy * dy));
                    if (d < best)
                    {
                        second = best;
                        best = d;
                        index = i;
                    }
                    else if (d < second)
                    {
                        second = d;
                    }
                }

                float edge = second - best;
                Color tone = tones[index];
                Color px = edge < 1.3f ? StreetPalette.Hex(0x3e3c42) : edge < 2.4f ? tone.Darkened(0.12f) : tone;
                if (edge >= 2.4f && ((x + y) & 3) == 0 && r.Randf() < 0.3f)
                {
                    px = tone.Lightened(0.06f);
                }

                c.Put(x, y, px);
            }
        }
    }

    private static void Mossy(PixelCanvas c, RandomNumberGenerator r)
    {
        Color baseColor = StreetPalette.Hex(0x80847c);
        for (int ty = 0; ty < 2; ty++)
        {
            for (int tx = 0; tx < 2; tx++)
            {
                Color tone = baseColor.Mixed(StreetPalette.Hex(0x6a7a62), r.Randf() * 0.4f);
                for (int y = 0; y < 16; y++)
                {
                    for (int x = 0; x < 16; x++)
                    {
                        Color px = (x == 0 || y == 0) ? StreetPalette.Hex(0x3a4038) : (x == 1 || y == 1) ? tone.Lightened(0.16f) : (x == 15 || y == 15) ? tone.Darkened(0.12f) : tone;
                        c.Put((tx * 16) + x, (ty * 16) + y, r.Randf() < 0.08f ? px.Darkened(0.08f) : px);
                    }
                }
            }
        }

        Color[] moss = [StreetPalette.Hex(0x4a6a3a), StreetPalette.Hex(0x5a7a42), StreetPalette.Hex(0x3a5a30)];
        for (int i = 0; i < 5; i++)
        {
            int cx = r.RandiRange(0, 31);
            int cy = r.RandiRange(0, 31);
            for (int k = 0; k < 14; k++)
            {
                c.Put((cx + r.RandiRange(-3, 3) + 32) % 32, (cy + r.RandiRange(-3, 3) + 32) % 32, moss[r.RandiRange(0, 2)]);
            }
        }

        for (int i = 0; i < 32; i += 2)
        {
            if (r.Randf() < 0.5f)
            {
                c.Put(i, 0, moss[0]);
                c.Put(0, i, moss[1]);
                c.Put(i, 16, moss[2]);
                c.Put(16, i, moss[0]);
            }
        }
    }

    private static void Cracked(PixelCanvas c, RandomNumberGenerator r, bool covered)
    {
        Color baseColor = StreetPalette.Hex(0x84848a);
        c.Rect(0, 0, 32, 32, baseColor);
        for (int i = 0; i < 180; i++)
        {
            c.Put(r.RandiRange(0, 31), r.RandiRange(0, 31), r.Randf() < 0.55f ? baseColor.Darkened(0.08f) : baseColor.Lightened(0.06f));
        }

        for (int i = 0; i < 32; i++)
        {
            c.Put(i, 0, StreetPalette.Hex(0x3a3a42));
            c.Put(i, 1, baseColor.Lightened(0.12f));
            c.Put(0, i, StreetPalette.Hex(0x3a3a42));
            c.Put(1, i, baseColor.Lightened(0.1f));
        }

        for (int k = 0; k < 4; k++)
        {
            int x = r.RandiRange(2, 29);
            int y = r.RandiRange(2, 29);
            int dx = (r.Randf() < 0.5f) ? 1 : -1;
            int dy = (r.Randf() < 0.5f) ? 1 : -1;
            for (int s = 0; s < 22; s++)
            {
                c.Put((x + 32) % 32, (y + 32) % 32, StreetPalette.Hex(0x1e1e24));
                c.Put((x + 1 + 32) % 32, (y + 32) % 32, baseColor.Darkened(0.2f));
                float roll = r.Randf();
                if (roll < 0.5f)
                {
                    x += dx;
                }
                else if (roll < 0.9f)
                {
                    y += dy;
                }
                else
                {
                    x += dx;
                    y += dy;
                }
            }
        }

        // A patched hole, on some blocks only.
        if (!covered)
        {
            return;
        }

        int px = r.RandiRange(4, 16);
        int py = r.RandiRange(4, 16);
        Color patch = baseColor.Darkened(0.16f);
        for (int y = 0; y < 8; y++)
        {
            for (int x = 0; x < 11; x++)
            {
                c.Put(px + x, py + y, (x == 0 || y == 0 || x == 10 || y == 7) ? StreetPalette.Hex(0x2a2a30) : patch);
            }
        }
    }

    private static void Checker(PixelCanvas c, RandomNumberGenerator r)
    {
        Color light = StreetPalette.Hex(0xb4aa94);
        Color dark = StreetPalette.Hex(0x5c6470);
        for (int ty = 0; ty < 4; ty++)
        {
            for (int tx = 0; tx < 4; tx++)
            {
                Color tone = (tx + ty) % 2 == 0 ? light : dark;
                for (int y = 0; y < 8; y++)
                {
                    for (int x = 0; x < 8; x++)
                    {
                        Color px = (x == 0 || y == 0) ? StreetPalette.Hex(0x3e3c44) : (x == 1 || y == 1) ? tone.Lightened(0.12f) : (x == 7 || y == 7) ? tone.Darkened(0.12f) : tone;
                        c.Put((tx * 8) + x, (ty * 8) + y, r.Randf() < 0.07f ? px.Darkened(0.1f) : px);
                    }
                }
            }
        }

        for (int i = 0; i < 5; i++)
        {
            c.Put(r.RandiRange(2, 29), r.RandiRange(2, 29), StreetPalette.Hex(0x2e2c34));
        }
    }

    /// <summary>Paints one of the fifth round marks.</summary>
    public static PixelCanvas Mark(GroundMark mark)
    {
        if (mark >= GroundMark.CobbleRoad)
        {
            return GroundDetailEighth.Mark(mark);
        }

        RandomNumberGenerator r = StreetPalette.Random(1700 + (int)mark);
        Color white = new(0.84f, 0.82f, 0.76f);
        switch (mark)
        {
            case GroundMark.LadderCrosswalk:
                {
                    PixelCanvas c = new(34, 62);
                    Rail(c, r, 2, 0, 2, 62, white);
                    Rail(c, r, 30, 0, 2, 62, white);
                    for (int k = 0; k < 9; k++)
                    {
                        Rail(c, r, 4, 4 + (k * 7), 26, 2, white);
                    }

                    return c;
                }

            case GroundMark.AsphaltPatch:
                {
                    PixelCanvas c = new(46, 22);
                    Color fresh = StreetPalette.Hex(0x24242c);
                    c.Polygon([new(2, 4), new(18, 1), new(34, 3), new(44, 9), new(40, 19), new(22, 21), new(6, 18), new(1, 11)], fresh);
                    for (int i = 0; i < 60; i++)
                    {
                        c.Set(r.RandiRange(3, 41), r.RandiRange(3, 19), StreetPalette.Hex(r.Randf() < 0.5f ? 0x30303a : 0x1c1c22));
                    }

                    for (int x = 3; x < 42; x += 2)
                    {
                        c.Set(x, 2 + (int)(MathF.Sin(x * 0.5f) * 1.5f) + 2, StreetPalette.Hex(0x4e4e5a).WithAlpha(0.7f));
                    }

                    return c;
                }

            case GroundMark.OilStain:
                {
                    PixelCanvas c = new(30, 12);
                    c.Ellipse(1, 2, 24, 8, StreetPalette.Hex(0x0e0e14).WithAlpha(0.55f));
                    c.Ellipse(8, 1, 20, 8, StreetPalette.Hex(0x0a0a10).WithAlpha(0.6f));
                    c.Ellipse(10, 3, 10, 4, StreetPalette.Hex(0x3a2e5a).WithAlpha(0.35f));
                    c.Ellipse(14, 4, 6, 2, StreetPalette.Hex(0x2e5a58).WithAlpha(0.3f));
                    return c;
                }

            case GroundMark.SkidMarks:
                {
                    PixelCanvas c = new(56, 12);
                    Color tire = StreetPalette.Hex(0x0e0e14).WithAlpha(0.55f);
                    for (int x = 0; x < 56; x++)
                    {
                        int bend = (int)(MathF.Sin(x * 0.07f) * 2f);
                        c.Set(x, 3 + bend, tire);
                        c.Set(x, 8 + bend, tire);
                        if (x % 3 == 0)
                        {
                            c.Set(x, 4 + bend, tire.WithAlpha(0.3f));
                            c.Set(x, 9 + bend, tire.WithAlpha(0.3f));
                        }
                    }

                    return c;
                }

            case GroundMark.SpeedHump:
                {
                    PixelCanvas c = new(14, 46);
                    Color yellow = StreetPalette.Hex(0xd8b830);
                    for (int y = 0; y < 46; y++)
                    {
                        Color band = (y / 5) % 2 == 0 ? yellow : StreetPalette.Hex(0x22222a);
                        Bar(c, r, 0, y, 14, 1, band.WithAlpha(0.85f));
                    }

                    c.Rect(0, 0, 14, 1, StreetPalette.Hex(0x6a6a74).WithAlpha(0.6f));
                    c.Rect(0, 45, 14, 1, StreetPalette.Hex(0x14141a).WithAlpha(0.7f));
                    return c;
                }

            case GroundMark.ChalkHopscotch:
                {
                    PixelCanvas c = new(14, 40);
                    Color[] chalk = [StreetPalette.Hex(0xe8e4d8), StreetPalette.Hex(0xe8a8c8), StreetPalette.Hex(0xa8d8e8)];
                    Color line = chalk[r.RandiRange(0, 2)].WithAlpha(0.8f);
                    int[] xs = [4, 1, 7, 4, 1, 7, 4, 4];
                    for (int i = 0; i < 8; i++)
                    {
                        int y = 36 - (i * 5);
                        c.Frame(xs[i], y, 5, 5, line);
                        if (i % 3 == 1)
                        {
                            c.Set(xs[i] + 2, y + 2, line);
                        }
                    }

                    c.Ellipse(3, 0, 8, 5, line);
                    return c;
                }

            default:
                {
                    PixelCanvas c = new(30, 12);
                    for (int i = 0; i < 24; i++)
                    {
                        int x = r.RandiRange(1, 27);
                        int y = r.RandiRange(1, 10);
                        c.Set(x, y, i % 3 == 0 ? StreetPalette.Glass.Glint.WithAlpha(0.95f) : StreetPalette.Glass.Light.WithAlpha(0.7f));
                        if (i % 4 == 0)
                        {
                            c.Set(x + 1, y, StreetPalette.Glass.Glint.WithAlpha(0.6f));
                        }
                    }

                    return c;
                }
        }
    }

    private static void Rail(PixelCanvas c, RandomNumberGenerator r, int x, int y, int w, int h, Color color)
        => Bar(c, r, x, y, w, h, color);

    private static void Bar(PixelCanvas c, RandomNumberGenerator r, int x, int y, int w, int h, Color color)
    {
        for (int py = y; py < y + h; py++)
        {
            for (int px = x; px < x + w; px++)
            {
                if (r.Randf() > 0.1f)
                {
                    c.Set(px, py, r.Randf() < 0.2f ? color.Darkened(0.14f) : color);
                }
            }
        }
    }
}
