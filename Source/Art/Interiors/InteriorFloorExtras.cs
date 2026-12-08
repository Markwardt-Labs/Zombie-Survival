namespace Markwardt.ZombieSurvival;

/// <summary>The later floor treatments of the 32 x 32 floor tile: herringbone parquet, diamond tile, hexagons, terrazzo, bordered and plaid carpet, brick pavers, an octagon mosaic, diagonal planks, basket weave and studded rubber. Every tile repeats seamlessly.</summary>
internal static class InteriorFloorExtras
{
    private static void Put(PixelCanvas c, int x, int y, Color color)
        => c.Put(((x % 32) + 32) % 32, ((y % 32) + 32) % 32, color);

    /// <summary>Paints herringbone parquet: pairs of planks at right angles.</summary>
    public static void Herringbone(PixelCanvas c, RandomNumberGenerator r, Color wood)
    {
        for (int by = 0; by < 4; by++)
        {
            for (int bx = 0; bx < 4; bx++)
            {
                bool horizontal = (bx + by) % 2 == 0;
                Color tone = wood.Shadowed(r.RandfRange(-0.05f, 0.12f));
                int x = bx * 8;
                int y = by * 8;
                for (int i = 0; i < 8; i++)
                {
                    for (int j = 0; j < 4; j++)
                    {
                        Color px = j == 3 || i == 7 ? tone.Shadowed(0.34f) : j == 0 ? tone.Highlighted(0.1f) : tone;
                        if (horizontal)
                        {
                            Put(c, x + i, y + j, px);
                            Put(c, x + i + 4, y + 4 + j, px);
                        }
                        else
                        {
                            Put(c, x + j, y + i, px);
                            Put(c, x + 4 + j, y + i + 4, px);
                        }
                    }
                }
            }
        }
    }

    /// <summary>Paints diamond tile: a checker turned a quarter turn.</summary>
    public static void Diamond(PixelCanvas c, RandomNumberGenerator r, Color a, Color b)
    {
        for (int y = 0; y < 32; y++)
        {
            for (int x = 0; x < 32; x++)
            {
                int u = (x + y) % 32;
                int v = ((x - y) % 32 + 32) % 32;
                bool light = ((u / 8) + (v / 8)) % 2 == 0;
                Color tone = light ? a : b;
                if (u % 8 == 0 || v % 8 == 0)
                {
                    tone = tone.Shadowed(0.22f);
                }

                c.Put(x, y, tone);
            }
        }
    }

    /// <summary>Paints hexagon tile with a grout line: every pixel belongs to the nearest centre of a lattice that repeats every 32 pixels.</summary>
    public static void Hexagons(PixelCanvas c, RandomNumberGenerator r, Color tile)
    {
        Color grout = tile.Shadowed(0.4f);
        float stretch = 1.73f;
        Color[] tones = [.. Enumerable.Range(0, 8).Select(_ => tile.Shadowed(r.RandfRange(0f, 0.1f)))];
        for (int y = 0; y < 32; y++)
        {
            for (int x = 0; x < 32; x++)
            {
                float best = float.MaxValue;
                float second = float.MaxValue;
                int bestCell = 0;
                for (int row = -1; row <= 5; row++)
                {
                    for (int col = -1; col <= 3; col++)
                    {
                        float cx = (col * 16f) + ((row & 1) * 8f);
                        float cy = row * 8f;
                        float dx = x - cx;
                        float dy = (y - cy) * stretch;
                        float d = MathF.Sqrt((dx * dx) + (dy * dy));
                        if (d < best)
                        {
                            second = best;
                            best = d;
                            bestCell = (((col % 2) + 2) % 2) + (((row % 4) + 4) % 4 * 2);
                        }
                        else if (d < second)
                        {
                            second = d;
                        }
                    }
                }

                Color tone = tones[bestCell % tones.Length];
                if (second - best < 1.6f)
                {
                    c.Put(x, y, grout);
                }
                else if (second - best < 3f)
                {
                    c.Put(x, y, tone.Highlighted(0.12f));
                }
                else
                {
                    c.Put(x, y, tone);
                }
            }
        }
    }

    /// <summary>Paints terrazzo: a pale ground full of small chips.</summary>
    public static void Terrazzo(PixelCanvas c, RandomNumberGenerator r, Color ground, Color[] chips)
    {
        c.Rect(0, 0, 32, 32, ground);
        for (int i = 0; i < 90; i++)
        {
            int x = r.RandiRange(0, 31);
            int y = r.RandiRange(0, 31);
            Color chip = chips[r.RandiRange(0, chips.Length - 1)];
            Put(c, x, y, chip);
            if (r.Randf() < 0.5f)
            {
                Put(c, x + 1, y, chip.Shadowed(0.1f));
            }

            if (r.Randf() < 0.25f)
            {
                Put(c, x, y + 1, chip.Highlighted(0.1f));
            }
        }

        for (int i = 0; i < 70; i++)
        {
            Put(c, r.RandiRange(0, 31), r.RandiRange(0, 31), ground.Shadowed(0.06f));
        }
    }

    /// <summary>Paints carpet with a contrasting stripe border, and in plaid style crossing bands.</summary>
    public static void BorderCarpet(PixelCanvas c, RandomNumberGenerator r, Color carpet, Color stripe, bool plaid)
    {
        for (int y = 0; y < 32; y++)
        {
            for (int x = 0; x < 32; x++)
            {
                Color tone = ((x + y) & 1) == 0 ? carpet : carpet.Shadowed(0.04f);
                if (plaid)
                {
                    bool bx = x % 16 is >= 6 and < 9;
                    bool by = y % 16 is >= 6 and < 9;
                    if (bx && by)
                    {
                        tone = stripe.Shadowed(0.2f);
                    }
                    else if (bx || by)
                    {
                        tone = tone.Mixed(stripe, 0.45f);
                    }
                }
                else if (y is >= 2 and < 5 or >= 27 and < 30 || y is 6 or 25)
                {
                    tone = y is 6 or 25 ? stripe.Shadowed(0.1f) : stripe;
                }

                c.Put(x, y, tone);
            }
        }

        for (int i = 0; i < 200; i++)
        {
            Put(c, r.RandiRange(0, 31), r.RandiRange(0, 31), r.Randf() < 0.5f ? carpet.Shadowed(0.12f) : carpet.Highlighted(0.09f));
        }
    }

    /// <summary>Paints brick pavers in a running bond with sand joints.</summary>
    public static void Pavers(PixelCanvas c, RandomNumberGenerator r, Color brick)
    {
        Color joint = brick.Mixed(InteriorPalette.Hex(0x9a9078), 0.7f).Shadowed(0.1f);
        c.Rect(0, 0, 32, 32, joint);
        for (int row = 0; row < 8; row++)
        {
            int y = row * 4;
            int shift = (row % 2) * 8;
            for (int col = 0; col < 2; col++)
            {
                Color tone = brick.Shadowed(r.RandfRange(-0.06f, 0.16f));
                int x = (col * 16) + shift;
                for (int py = 0; py < 3; py++)
                {
                    for (int px = 0; px < 15; px++)
                    {
                        Put(c, x + px, y + py, py == 0 ? tone.Highlighted(0.1f) : py == 2 ? tone.Shadowed(0.14f) : tone);
                    }
                }
            }
        }
    }

    /// <summary>Paints an octagon and dot mosaic.</summary>
    public static void Octagons(PixelCanvas c, RandomNumberGenerator r, Color tile, Color dot)
    {
        c.Rect(0, 0, 32, 32, tile.Shadowed(0.4f));
        for (int oy = 0; oy < 2; oy++)
        {
            for (int ox = 0; ox < 2; ox++)
            {
                int cx = (ox * 16) + 8;
                int cy = (oy * 16) + 8;
                for (int y = -7; y <= 7; y++)
                {
                    for (int x = -7; x <= 7; x++)
                    {
                        if (Math.Abs(x) + Math.Abs(y) <= 10)
                        {
                            Put(c, cx + x, cy + y, tile.Shadowed(r.RandfRange(0f, 0.06f)));
                        }
                    }
                }

                Put(c, cx, cy, tile.Highlighted(0.2f));
            }
        }

        for (int oy = 0; oy < 2; oy++)
        {
            for (int ox = 0; ox < 2; ox++)
            {
                int cx = ox * 16;
                int cy = oy * 16;
                c.Rect(cx - 2 < 0 ? 30 : cx - 2, cy - 2 < 0 ? 30 : cy - 2, 2, 2, dot);
                Put(c, cx, cy, dot);
                Put(c, cx - 1, cy - 1, dot.Highlighted(0.15f));
            }
        }
    }

    /// <summary>Paints planks laid on the diagonal.</summary>
    public static void DiagonalPlanks(PixelCanvas c, RandomNumberGenerator r, Color wood)
    {
        Color[] tones = [.. Enumerable.Range(0, 8).Select(_ => wood.Shadowed(r.RandfRange(-0.05f, 0.1f)))];
        for (int y = 0; y < 32; y++)
        {
            for (int x = 0; x < 32; x++)
            {
                int v = (x + y) % 32;
                int plank = v / 4;
                Color tone = tones[plank % tones.Length];
                if (v % 4 == 0)
                {
                    tone = tone.Highlighted(0.12f);
                }
                else if (v % 4 == 3)
                {
                    tone = tone.Shadowed(0.35f);
                }

                c.Put(x, y, tone);
            }
        }
    }

    /// <summary>Paints basket weave: squares of three slats, turned a quarter from their neighbours.</summary>
    public static void BasketWeave(PixelCanvas c, RandomNumberGenerator r, Color wood)
    {
        for (int by = 0; by < 4; by++)
        {
            for (int bx = 0; bx < 4; bx++)
            {
                bool horizontal = (bx + by) % 2 == 0;
                Color tone = wood.Shadowed(r.RandfRange(-0.04f, 0.1f));
                for (int i = 0; i < 8; i++)
                {
                    for (int j = 0; j < 8; j++)
                    {
                        int across = horizontal ? j : i;
                        int slat = across * 3 / 8;
                        bool edge = across == 0 || (across * 3 / 8) != ((across - 1) * 3 / 8);
                        Color px = edge ? tone.Shadowed(0.36f) : (slat == 0 ? tone.Highlighted(0.06f) : tone);
                        c.Put((bx * 8) + i, (by * 8) + j, px);
                    }
                }
            }
        }
    }

    /// <summary>Paints studded rubber: a dark mat with rows of raised round studs.</summary>
    public static void Studs(PixelCanvas c, RandomNumberGenerator r, Color rubber)
    {
        c.Rect(0, 0, 32, 32, rubber.Shadowed(0.18f));
        for (int sy = 0; sy < 4; sy++)
        {
            for (int sx = 0; sx < 4; sx++)
            {
                int cx = (sx * 8) + 4 + ((sy % 2) * 4);
                int cy = (sy * 8) + 4;
                Put(c, cx, cy, rubber.Highlighted(0.22f));
                Put(c, cx + 1, cy, rubber.Highlighted(0.1f));
                Put(c, cx, cy + 1, rubber);
                Put(c, cx + 1, cy + 1, rubber.Shadowed(0.3f));
                Put(c, cx - 1, cy, rubber);
                Put(c, cx, cy - 1, rubber.Highlighted(0.05f));
            }
        }

        for (int i = 0; i < 60; i++)
        {
            Put(c, r.RandiRange(0, 31), r.RandiRange(0, 31), rubber.Shadowed(0.3f));
        }
    }
}
