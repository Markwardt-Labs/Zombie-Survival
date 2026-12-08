namespace Markwardt.ZombieSurvival;

/// <summary>The later wall treatments of the 32 x 96 back wall tile: plaid, trellis and deco wallpapers, beadboard, shiplap, raised panel wainscot, a two tone chair rail, a tiled dado with a border, stucco and herringbone brick. They paint rows 6 to 89 like the older ones, so the crown, baseboard and weathering of <see cref="InteriorWallStyles"/> go on top.</summary>
internal static class InteriorWallExtras
{
    private static readonly int top = 6;

    private static readonly int bottom = 90;

    /// <summary>Paints a plaid wallpaper: broad and thin crossing bands on a plain ground.</summary>
    public static void Plaid(PixelCanvas c, Color ground, Color band, RandomNumberGenerator r)
    {
        c.Rect(0, top, 32, bottom - top, ground);
        for (int y = top; y < bottom; y++)
        {
            for (int x = 0; x < 32; x++)
            {
                bool broadX = (x % 16) is >= 5 and < 8;
                bool broadY = ((y - top) % 16) is >= 5 and < 8;
                bool thinX = x % 16 == 12;
                bool thinY = (y - top) % 16 == 12;
                if (broadX && broadY)
                {
                    c.Put(x, y, band.Shadowed(0.2f));
                }
                else if (broadX || broadY)
                {
                    c.Put(x, y, band.Mixed(ground, 0.35f));
                }
                else if (thinX || thinY)
                {
                    c.Put(x, y, ground.Highlighted(0.14f));
                }
            }
        }

        Fleck(c, r, ground, 60);
    }

    /// <summary>Paints a diagonal trellis wallpaper with a dot at every crossing.</summary>
    public static void Trellis(PixelCanvas c, Color ground, Color line, RandomNumberGenerator r)
    {
        c.Rect(0, top, 32, bottom - top, ground);
        for (int y = top; y < bottom; y++)
        {
            for (int x = 0; x < 32; x++)
            {
                int a = (x + (y - top)) % 16;
                int b = ((x - (y - top)) % 16 + 16) % 16;
                if (a == 0 || b == 0)
                {
                    c.Put(x, y, line);
                }
                else if (a == 1 || b == 1)
                {
                    c.Put(x, y, ground.Shadowed(0.1f));
                }

                if (a == 0 && b == 0)
                {
                    c.Put(x, y, line.Highlighted(0.25f));
                }
            }
        }

        Fleck(c, r, ground, 40);
    }

    /// <summary>Paints an art deco zigzag wallpaper: stacked chevrons in two tones.</summary>
    public static void Zigzag(PixelCanvas c, Color ground, Color line, RandomNumberGenerator r)
    {
        c.Rect(0, top, 32, bottom - top, ground);
        for (int y = top; y < bottom; y++)
        {
            for (int x = 0; x < 32; x++)
            {
                int v = (y - top) + Math.Abs((x % 16) - 8);
                int band = v % 12;
                if (band == 0)
                {
                    c.Put(x, y, line);
                }
                else if (band == 1)
                {
                    c.Put(x, y, line.Mixed(ground, 0.55f));
                }
                else if (band == 6)
                {
                    c.Put(x, y, ground.Highlighted(0.16f));
                }
            }
        }

        Fleck(c, r, ground, 40);
    }

    /// <summary>Paints a fish scale wallpaper: rows of overlapping arcs.</summary>
    public static void Scallop(PixelCanvas c, Color ground, Color line, RandomNumberGenerator r)
    {
        c.Rect(0, top, 32, bottom - top, ground);
        for (int row = 0; row * 6 + top < bottom; row++)
        {
            int y = top + (row * 6);
            int shift = (row % 2) * 4;
            for (int x = 0; x < 32; x += 8)
            {
                int cx = x + shift;
                for (int d = -3; d <= 3; d++)
                {
                    int drop = d * d / 4;
                    c.Set(((cx + d) % 32 + 32) % 32, y + 4 - drop, line);
                    c.Set(((cx + d) % 32 + 32) % 32, y + 5 - drop, ground.Shadowed(0.1f));
                }

                c.Set(cx % 32, y + 2, line.Highlighted(0.2f));
            }
        }

        Fleck(c, r, ground, 30);
    }

    /// <summary>Paints full height vertical beadboard in one paint.</summary>
    public static void Beadboard(PixelCanvas c, Color paint, RandomNumberGenerator r)
    {
        for (int x = 0; x < 32; x++)
        {
            int cell = x % 4;
            Color tone = cell switch { 0 => paint.Shadowed(0.22f), 1 => paint.Highlighted(0.12f), 3 => paint.Shadowed(0.08f), _ => paint };
            c.Rect(x, top, 1, bottom - top, tone);
        }

        for (int y = top + 20; y < bottom; y += 28)
        {
            c.Rect(0, y, 32, 1, paint.Shadowed(0.3f));
        }

        Fleck(c, r, paint, 50);
    }

    /// <summary>Paints horizontal shiplap boards with a shadow line under each.</summary>
    public static void Shiplap(PixelCanvas c, Color paint, RandomNumberGenerator r)
    {
        for (int y = top; y < bottom; y++)
        {
            int cell = (y - top) % 7;
            Color tone = cell switch { 0 => paint.Highlighted(0.14f), 6 => paint.Shadowed(0.34f), 5 => paint.Shadowed(0.1f), _ => paint };
            c.Rect(0, y, 32, 1, tone);
        }

        for (int row = 0; row * 7 + top < bottom; row++)
        {
            int joint = (row * 11) % 32;
            c.Rect(joint, top + (row * 7) + 1, 1, 5, paint.Shadowed(0.28f));
        }

        Fleck(c, r, paint, 40);
    }

    /// <summary>Paints raised panel wainscot: plaster above and picture frame panels in the lower third.</summary>
    public static void RaisedPanel(PixelCanvas c, Color plaster, Color wood, RandomNumberGenerator r)
    {
        InteriorWalls.Plain(c, plaster, r);
        int rail = 54;
        c.Rect(0, rail, 32, 3, wood.Highlighted(0.1f));
        c.Rect(0, rail + 3, 32, bottom - rail - 3, wood);
        c.Rect(0, rail + 2, 32, 1, wood.Shadowed(0.4f));
        for (int x = 0; x < 32; x += 16)
        {
            c.Frame(x + 2, rail + 7, 12, bottom - rail - 11, wood.Shadowed(0.35f));
            c.Frame(x + 3, rail + 8, 10, bottom - rail - 13, wood.Highlighted(0.12f));
            c.Rect(x + 4, rail + 9, 8, bottom - rail - 15, wood.Shadowed(0.08f));
        }
    }

    /// <summary>Paints a two tone wall split by a chair rail: a dark paint below and a light one above.</summary>
    public static void ChairRail(PixelCanvas c, Color upper, Color lower, RandomNumberGenerator r)
    {
        InteriorWalls.Plain(c, upper, r);
        int rail = 52;
        c.Rect(0, rail, 32, bottom - rail, lower);
        for (int i = 0; i < 70; i++)
        {
            c.Set(r.RandiRange(0, 31), r.RandiRange(rail + 3, bottom - 1), r.Randf() < 0.5f ? lower.Shadowed(0.07f) : lower.Highlighted(0.05f));
        }

        c.Rect(0, rail - 1, 32, 1, upper.Highlighted(0.2f));
        c.Rect(0, rail, 32, 2, lower.Highlighted(0.22f));
        c.Rect(0, rail + 2, 32, 1, lower.Shadowed(0.35f));
    }

    /// <summary>Paints a tiled dado under a plain wall, edged by a stripe of an accent colour.</summary>
    public static void TileBorder(PixelCanvas c, Color plaster, Color tile, Color accent, RandomNumberGenerator r)
    {
        InteriorWalls.Plain(c, plaster, r);
        InteriorWalls.Tiles(c, 50, bottom, 8, tile, r, 0.06f);
        c.Rect(0, 46, 32, 1, accent.Shadowed(0.2f));
        c.Rect(0, 47, 32, 3, accent);
        c.Rect(0, 47, 32, 1, accent.Highlighted(0.2f));
        for (int x = 0; x < 32; x += 8)
        {
            c.Rect(x + 3, 48, 2, 1, accent.Highlighted(0.3f));
        }
    }

    /// <summary>Paints rough stucco: a speckled ground with a few raised swirls.</summary>
    public static void Stucco(PixelCanvas c, Color color, RandomNumberGenerator r)
    {
        c.Rect(0, top, 32, bottom - top, color);
        for (int i = 0; i < 360; i++)
        {
            int x = r.RandiRange(0, 31);
            int y = r.RandiRange(top + 1, bottom - 1);
            c.Set(x, y, r.Randf() < 0.55f ? color.Highlighted(0.1f) : color.Shadowed(0.12f));
            if (r.Randf() < 0.3f)
            {
                c.Set((x + 1) % 32, y, color.Shadowed(0.06f));
            }
        }
    }

    /// <summary>Paints brick laid in a herringbone: pairs of bricks at right angles.</summary>
    public static void Herringbone(PixelCanvas c, Color brick, RandomNumberGenerator r)
    {
        Color mortar = brick.Mixed(InteriorPalette.Hex(0xb0a898), 0.7f);
        c.Rect(0, top, 32, bottom - top, mortar);
        for (int by = 0; by * 8 + top < bottom; by++)
        {
            for (int bx = 0; bx < 4; bx++)
            {
                bool horizontal = (bx + by) % 2 == 0;
                Color tone = brick.Shadowed(r.RandfRange(-0.06f, 0.14f));
                int x = bx * 8;
                int y = top + (by * 8);
                if (horizontal)
                {
                    c.Rect(x, y, 7, 3, tone);
                    c.Rect(x + 1, y + 4, 7, 3, tone.Shadowed(0.04f));
                    c.Rect(x, y, 7, 1, tone.Highlighted(0.14f));
                }
                else
                {
                    c.Rect(x, y, 3, 7, tone);
                    c.Rect(x + 4, y + 1, 3, 7, tone.Shadowed(0.04f));
                    c.Rect(x, y, 1, 7, tone.Highlighted(0.14f));
                }
            }
        }
    }

    /// <summary>Paints a plain wall with a stencilled frieze of small repeating shapes at head height.</summary>
    public static void Frieze(PixelCanvas c, Color plaster, Color ink, RandomNumberGenerator r)
    {
        InteriorWalls.Plain(c, plaster, r);
        c.Rect(0, 30, 32, 1, ink);
        c.Rect(0, 38, 32, 1, ink);
        for (int x = 0; x < 32; x += 8)
        {
            c.Rect(x + 2, 32, 4, 4, ink);
            c.Rect(x + 3, 33, 2, 2, plaster.Highlighted(0.2f));
            c.Set(x + 4, 31, ink.Highlighted(0.2f));
        }
    }

    private static void Fleck(PixelCanvas c, RandomNumberGenerator r, Color color, int count)
    {
        for (int i = 0; i < count; i++)
        {
            c.Set(r.RandiRange(0, 31), r.RandiRange(top + 1, bottom - 1), color.Shadowed(0.07f));
        }
    }
}
