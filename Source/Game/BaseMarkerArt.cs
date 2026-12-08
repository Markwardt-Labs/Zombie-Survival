namespace Markwardt.ZombieSurvival;

/// <summary>Paints the pieces of <see cref="MarkerPiece"/> at run time. Every texture is anchored at its bottom centre.</summary>
public static class BaseMarkerArt
{
    private static readonly Dictionary<string, Texture2D> cache = [];

    private static readonly Color wood = new(0.43f, 0.3f, 0.19f);

    private static readonly Color woodDark = new(0.27f, 0.18f, 0.12f);

    private static readonly Color metal = new(0.34f, 0.35f, 0.4f);

    private static readonly Color metalDark = new(0.17f, 0.17f, 0.21f);

    /// <summary>Returns the texture of a piece; the flag comes in a green and a grey look.</summary>
    public static Texture2D Get(MarkerPiece piece, bool flagManned = true)
    {
        bool colorblind = piece == MarkerPiece.Flag && GameSettings.Current.ColorblindMarkers;
        string key = $"{piece}{(piece == MarkerPiece.Flag && flagManned ? "+" : string.Empty)}{(colorblind ? "cb" : string.Empty)}";
        if (!cache.TryGetValue(key, out Texture2D? texture))
        {
            texture = Paint(piece, flagManned, colorblind).ToTexture();
            cache[key] = texture;
        }

        return texture;
    }

    /// <summary>Returns the bright bulb of a lamp or beacon, drawn apart so it can glow against the dark.</summary>
    public static Texture2D Bulb(int size, Color color)
    {
        string key = $"bulb{size}{color.ToHtml()}";
        if (!cache.TryGetValue(key, out Texture2D? texture))
        {
            PixelCanvas canvas = new(size, size);
            canvas.Ellipse(0, 0, size, size, color);
            canvas.Ellipse(size / 4, size / 4, Math.Max(1, size / 2), Math.Max(1, size / 2), color.Lightened(0.5f));
            texture = canvas.ToTexture();
            cache[key] = texture;
        }

        return texture;
    }

    /// <summary>Returns a canvas painted for a piece, for tests and galleries.</summary>
    public static PixelCanvas Paint(MarkerPiece piece, bool flagManned = true, bool colorblind = false)
        => piece switch
        {
            MarkerPiece.Banner => PaintBanner(),
            MarkerPiece.Sandbags => PaintSandbags(),
            MarkerPiece.SandbagsPlanked => PaintFortified(false),
            MarkerPiece.SandbagsWired => PaintFortified(true),
            MarkerPiece.Palisade => PaintPalisade(),
            MarkerPiece.Fence => PaintFence(),
            MarkerPiece.Planters => PaintPlanters(),
            MarkerPiece.Lamp => PaintLamp(),
            MarkerPiece.Turret => PaintTurret(),
            MarkerPiece.WatchPost => PaintWatchPost(),
            MarkerPiece.Antenna => PaintAntenna(),
            MarkerPiece.Beacon => PaintBeacon(),
            MarkerPiece.Siren => PaintSiren(),
            MarkerPiece.CrossSign => PaintCrossSign(),
            MarkerPiece.Flag => PaintFlag(flagManned, colorblind),
            MarkerPiece.FlagCut => PaintFlagColor(new Color(0.92f, 0.62f, 0.14f), 1),
            MarkerPiece.FlagBlocked => PaintFlagColor(new Color(0.78f, 0.16f, 0.14f), 2),
            MarkerPiece.Keeper => PaintKeeper(),
            MarkerPiece.SourceSign => PaintSourceSign(),
            MarkerPiece.SourceBanner => PaintSourceBanner(),
            MarkerPiece.LostCross => PaintLostCross(),
            _ => PaintLantern(),
        };

    private static PixelCanvas PaintBanner()
    {
        PixelCanvas c = new(18, 38);
        Color cloth = new(0.58f, 0.2f, 0.18f);
        Color faded = new(0.66f, 0.38f, 0.32f);
        c.Rect(0, 0, 18, 2, woodDark);
        c.Rect(0, 0, 18, 1, wood);
        c.Rect(1, 2, 1, 2, woodDark);
        c.Rect(16, 2, 1, 2, woodDark);
        c.Rect(2, 3, 14, 28, cloth);
        for (int y = 3; y < 31; y += 3)
        {
            c.Rect(2, y, 14, 1, cloth.Lightened(0.08f));
        }

        c.Speckle(2, 3, 14, 28, faded, 41, 0.35f, 0.1f);
        c.Rect(2, 3, 2, 28, cloth.Darkened(0.2f));
        c.Rect(14, 3, 2, 28, cloth.Darkened(0.12f));
        c.Polygon([new Vector2I(2, 31), new Vector2I(9, 26), new Vector2I(16, 31), new Vector2I(16, 37), new Vector2I(9, 32), new Vector2I(2, 37)], cloth);
        c.Polygon([new Vector2I(2, 31), new Vector2I(9, 26), new Vector2I(16, 31)], cloth.Darkened(0.1f));
        Color emblem = new(0.9f, 0.82f, 0.62f, 0.9f);
        c.Line(5, 17, 9, 8, emblem, 2);
        c.Line(9, 8, 13, 17, emblem, 2);
        c.Rect(6, 19, 7, 2, emblem);
        return c;
    }

    // The sandbags with a barricade over them: planks crossed in an X, and at the third level a coil of barbed wire along the top.
    private static PixelCanvas PaintFortified(bool wired)
    {
        PixelCanvas c = new(48, 15);
        c.Blit(PaintSandbags(), 0, 0);
        Color plank = new(0.6f, 0.44f, 0.28f);
        for (int side = 0; side < 2; side++)
        {
            int x = 3 + (side * 24);
            c.Line(x, 13, x + 18, 3, woodDark, 2);
            c.Line(x, 3, x + 18, 13, woodDark, 2);
            c.Line(x, 12, x + 18, 3, plank, 1);
            c.Line(x, 3, x + 18, 12, plank, 1);
        }

        if (wired)
        {
            Color wire = new(0.72f, 0.74f, 0.78f);
            for (int x = 1; x < 46; x += 4)
            {
                c.Line(x, 1, x + 2, 4, wire, 1);
                c.Line(x + 2, 1, x, 4, wire, 1);
            }

            c.Rect(0, 0, 48, 1, metalDark);
        }

        return c;
    }

    private static PixelCanvas PaintSandbags()
    {
        PixelCanvas c = new(48, 15);
        Color tan = new(0.62f, 0.54f, 0.36f);
        for (int row = 0; row < 2; row++)
        {
            int y = 14 - ((row + 1) * 7);
            int shift = row == 0 ? 0 : 6;
            for (int x = shift; x < 48 - 4; x += 12)
            {
                Color shade = tan.Darkened(((x / 12) + row) % 3 * 0.06f);
                c.Ellipse(x, y, 13, 8, shade.Darkened(0.35f));
                c.Ellipse(x + 1, y + 1, 11, 6, shade);
                c.Rect(x + 3, y + 1, 6, 1, shade.Lightened(0.18f));
                c.Rect(x + 6, y + 3, 1, 3, shade.Darkened(0.2f));
            }
        }

        c.Rect(0, 14, 48, 1, new Color(0f, 0f, 0f, 0.25f));
        return c;
    }

    private static PixelCanvas PaintPalisade()
    {
        PixelCanvas c = new(48, 30);
        int[] heights = [26, 29, 24, 28, 25, 29, 27, 24, 28, 26];
        for (int i = 0; i < 10; i++)
        {
            int x = i * 5;
            int h = heights[i];
            Color log = wood.Lightened((i % 3) * 0.05f);
            c.Rect(x, 30 - h + 4, 5, h - 4, log);
            c.Polygon([new Vector2I(x, 30 - h + 4), new Vector2I(x + 2, 30 - h), new Vector2I(x + 4, 30 - h + 4)], log.Lightened(0.08f));
            c.Rect(x + 4, 30 - h + 4, 1, h - 4, woodDark);
            c.Rect(x, 30 - h + 5, 1, h - 5, log.Lightened(0.12f));
        }

        c.Rect(0, 14, 48, 2, woodDark.Lightened(0.1f));
        c.Rect(0, 22, 48, 2, woodDark.Lightened(0.1f));
        c.Speckle(0, 5, 48, 25, woodDark, 7, 0.25f, 0.1f);
        return c;
    }

    private static PixelCanvas PaintFence()
    {
        PixelCanvas c = new(48, 26);
        Color wire = new(0.72f, 0.74f, 0.8f);
        Color insulator = new(0.85f, 0.88f, 0.95f);
        foreach (int x in new[] { 1, 44 })
        {
            c.Rect(x, 3, 3, 23, metal);
            c.Rect(x, 3, 1, 23, metal.Lightened(0.15f));
            c.Rect(x - 1, 2, 5, 2, metalDark);
        }

        foreach (int y in new[] { 7, 13, 19 })
        {
            c.Line(3, y, 44, y + 1, wire);
            c.Rect(3, y - 1, 2, 3, insulator);
            c.Rect(42, y - 1, 2, 3, insulator);
        }

        c.Rect(20, 1, 6, 5, new Color(0.92f, 0.78f, 0.15f));
        c.Rect(21, 2, 4, 3, metalDark);
        c.Set(22, 3, new Color(0.92f, 0.78f, 0.15f));
        c.Set(23, 3, new Color(0.92f, 0.78f, 0.15f));
        return c;
    }

    private static PixelCanvas PaintPlanters()
    {
        PixelCanvas c = new(40, 16);
        Color green = new(0.3f, 0.6f, 0.26f);
        for (int box = 0; box < 2; box++)
        {
            int x = box * 20;
            c.Rect(x, 8, 18, 8, wood);
            c.Rect(x, 8, 18, 1, wood.Lightened(0.2f));
            c.Rect(x, 15, 18, 1, woodDark);
            c.Rect(x + 1, 6, 16, 3, new Color(0.22f, 0.15f, 0.1f));
            for (int p = 0; p < 4; p++)
            {
                int px = x + 2 + (p * 4);
                c.Rect(px + 1, 1 + (p % 2), 1, 6, wood.Lightened(0.1f));
                c.Rect(px, 2 + (p % 2), 3, 3, green);
                c.Set(px + 1, 1 + (p % 2), green.Lightened(0.25f));
            }
        }

        return c;
    }

    private static PixelCanvas PaintLamp()
    {
        PixelCanvas c = new(36, 40);
        Color olive = new(0.32f, 0.38f, 0.26f);
        c.Rect(5, 8, 3, 32, metalDark);
        c.Rect(5, 8, 1, 32, metal);
        c.Rect(3, 36, 7, 4, metalDark);
        c.Rect(2, 4, 9, 4, metalDark);
        c.Rect(2, 4, 9, 1, metal);
        c.Rect(4, 8, 5, 1, new Color(0f, 0f, 0f, 0.3f));
        c.Rect(15, 26, 20, 14, olive);
        c.Rect(15, 26, 20, 2, olive.Lightened(0.2f));
        c.Rect(15, 38, 20, 2, olive.Darkened(0.3f));
        for (int x = 17; x < 33; x += 3)
        {
            c.Rect(x, 30, 1, 5, olive.Darkened(0.35f));
        }

        c.Rect(30, 20, 3, 6, metalDark);
        c.Rect(29, 19, 5, 2, metal);
        c.Rect(33, 28, 2, 2, new Color(0.4f, 1f, 0.45f));
        return c;
    }

    private static PixelCanvas PaintTurret()
    {
        PixelCanvas c = new(30, 20);
        Color steel = new(0.3f, 0.32f, 0.38f);
        c.Polygon([new Vector2I(4, 19), new Vector2I(7, 12), new Vector2I(19, 12), new Vector2I(22, 19)], steel.Darkened(0.2f));
        c.Ellipse(6, 5, 15, 12, steel);
        c.Ellipse(8, 6, 8, 5, steel.Lightened(0.2f));
        c.Rect(19, 8, 11, 3, metalDark);
        c.Rect(19, 8, 11, 1, steel.Lightened(0.15f));
        c.Rect(28, 7, 2, 5, metalDark);
        c.Set(10, 10, new Color(1f, 0.2f, 0.15f));
        c.Set(11, 10, new Color(1f, 0.45f, 0.35f));
        c.Rect(3, 19, 21, 1, new Color(0f, 0f, 0f, 0.3f));
        return c;
    }

    private static PixelCanvas PaintWatchPost()
    {
        PixelCanvas c = new(26, 36);
        c.Rect(2, 14, 2, 22, wood);
        c.Rect(21, 14, 2, 22, wood);
        c.Line(3, 36, 21, 22, woodDark);
        c.Line(21, 36, 3, 22, woodDark);
        c.Rect(0, 12, 26, 3, wood.Lightened(0.1f));
        c.Rect(0, 15, 26, 1, woodDark);
        c.Rect(1, 6, 1, 6, woodDark);
        c.Rect(24, 6, 1, 6, woodDark);
        c.Rect(1, 7, 24, 1, wood);
        c.Polygon([new Vector2I(0, 6), new Vector2I(13, 0), new Vector2I(26, 6)], woodDark.Lightened(0.12f));
        c.Polygon([new Vector2I(3, 6), new Vector2I(13, 2), new Vector2I(23, 6)], wood.Darkened(0.1f));
        c.Rect(10, 8, 6, 4, new Color(0.05f, 0.04f, 0.05f));
        c.Rect(11, 9, 2, 2, new Color(0.95f, 0.75f, 0.3f));
        return c;
    }

    private static PixelCanvas PaintAntenna()
    {
        PixelCanvas c = new(24, 50);
        c.Rect(11, 8, 2, 42, metal);
        c.Rect(11, 8, 1, 42, metal.Lightened(0.2f));
        c.Rect(4, 14, 16, 1, metal);
        c.Rect(6, 20, 12, 1, metal);
        c.Rect(8, 26, 8, 1, metal);
        c.Line(12, 50, 3, 44, metalDark);
        c.Line(12, 50, 21, 44, metalDark);
        c.Ellipse(14, 30, 9, 9, metal.Lightened(0.15f));
        c.Ellipse(15, 31, 7, 7, metalDark);
        c.Line(12, 34, 19, 34, metal);
        c.Rect(10, 5, 4, 4, metalDark);
        c.Rect(11, 3, 2, 3, new Color(0.9f, 0.18f, 0.14f));
        return c;
    }

    private static PixelCanvas PaintBeacon()
    {
        PixelCanvas c = new(30, 70);
        Color steel = new(0.38f, 0.38f, 0.43f);
        c.Line(4, 69, 12, 20, steel, 2);
        c.Line(25, 69, 17, 20, steel, 2);
        c.Line(4, 69, 4, 69, steel, 2);
        for (int y = 58; y > 24; y -= 10)
        {
            float t = (69 - y) / 49f;
            int half = (int)MathF.Round(Mathf.Lerp(11f, 3.5f, t));
            c.Line(15 - half, y, 15 + half, y, steel.Darkened(0.1f));
            c.Line(15 - half, y, 15 + half - 3, y - 10, steel.Darkened(0.2f));
            c.Line(15 + half, y, 15 - half + 3, y - 10, steel.Darkened(0.2f));
        }

        c.Rect(8, 18, 14, 4, metalDark);
        c.Rect(8, 18, 14, 1, steel.Lightened(0.2f));
        c.Rect(10, 8, 10, 10, metalDark);
        c.Rect(11, 9, 8, 8, new Color(0.95f, 0.62f, 0.15f));
        c.Rect(12, 10, 6, 3, new Color(1f, 0.88f, 0.5f));
        c.Rect(9, 5, 12, 3, metalDark);
        c.Rect(13, 1, 4, 5, metal);
        return c;
    }

    private static PixelCanvas PaintSiren()
    {
        PixelCanvas c = new(26, 34);
        c.Rect(12, 12, 3, 22, metal);
        c.Rect(12, 12, 1, 22, metal.Lightened(0.2f));
        c.Rect(8, 30, 11, 4, metalDark);
        c.Rect(3, 10, 20, 3, metalDark);
        foreach (int x in new[] { 1, 14 })
        {
            c.Polygon([new Vector2I(x, 4), new Vector2I(x + 11, 1), new Vector2I(x + 11, 15), new Vector2I(x, 11)], SteelHorn());
            c.Polygon([new Vector2I(x + 8, 2), new Vector2I(x + 11, 1), new Vector2I(x + 11, 15), new Vector2I(x + 8, 14)], metalDark);
        }

        return c;
    }

    private static Color SteelHorn()
        => new(0.55f, 0.56f, 0.6f);

    private static PixelCanvas PaintCrossSign()
    {
        PixelCanvas c = new(16, 26);
        c.Rect(7, 12, 2, 14, woodDark);
        c.Rect(1, 0, 14, 14, new Color(0.18f, 0.42f, 0.24f));
        c.Frame(1, 0, 14, 14, new Color(0.85f, 0.88f, 0.85f));
        c.Rect(7, 3, 2, 8, new Color(0.95f, 0.95f, 0.95f));
        c.Rect(4, 6, 8, 2, new Color(0.95f, 0.95f, 0.95f));
        return c;
    }

    private static PixelCanvas PaintFlag(bool manned, bool colorblind)
    {
        PixelCanvas c = new(20, 34);
        Color mannedColor = colorblind ? new Color(0.2f, 0.5f, 0.95f) : new Color(0.3f, 0.68f, 0.32f);
        Color cloth = manned ? mannedColor : new Color(0.5f, 0.5f, 0.52f);
        c.Rect(9, 4, 2, 30, metal);
        c.Rect(9, 4, 1, 30, metal.Lightened(0.2f));
        c.Rect(6, 31, 8, 3, new Color(0.4f, 0.37f, 0.36f));
        c.Ellipse(8, 2, 4, 4, metalDark);
        c.Polygon([new Vector2I(11, 5), new Vector2I(20, 9), new Vector2I(11, 14)], cloth);
        c.Polygon([new Vector2I(11, 5), new Vector2I(18, 8), new Vector2I(11, 9)], cloth.Lightened(0.15f));
        c.Line(11, 14, 20, 9, cloth.Darkened(0.25f));
        if (colorblind && manned)
        {
            // A white tick tells manned apart without relying on the color.
            c.Line(13, 9, 14, 10, Colors.White);
            c.Line(14, 10, 17, 8, Colors.White);
        }

        return c;
    }

    private static PixelCanvas PaintFlagColor(Color cloth, int glyph)
    {
        PixelCanvas c = PaintFlag(true, false);
        for (int y = 5; y < 15; y++)
        {
            for (int x = 11; x < 20; x++)
            {
                if (c.Get(x, y).A > 0.5f)
                {
                    c.Put(x, y, y < 9 ? cloth.Lightened(0.15f) : cloth);
                }
            }
        }

        // A shape as well as a colour: a dash for cut off, a cross for blocked.
        if (glyph == 1)
        {
            c.Line(13, 9, 17, 9, Colors.White);
        }
        else
        {
            c.Line(13, 7, 16, 10, Colors.White);
            c.Line(16, 7, 13, 10, Colors.White);
        }

        return c;
    }

    private static PixelCanvas PaintKeeper()
    {
        PixelCanvas c = new(14, 30);
        Color coat = new(0.32f, 0.36f, 0.3f);
        c.Ellipse(4, 2, 6, 7, new Color(0.78f, 0.6f, 0.46f));
        c.Rect(4, 1, 6, 3, metalDark);
        c.Rect(3, 9, 8, 11, coat);
        c.Rect(3, 9, 8, 2, coat.Lightened(0.15f));
        c.Rect(4, 20, 3, 9, metalDark.Lightened(0.1f));
        c.Rect(7, 20, 3, 9, metalDark);
        c.Line(11, 11, 13, 24, wood, 1);
        c.Rect(11, 8, 2, 4, metal);
        c.Rect(3, 29, 8, 1, new Color(0f, 0f, 0f, 0.3f));
        return c;
    }

    private static PixelCanvas PaintSourceSign()
    {
        PixelCanvas c = new(16, 20);
        c.Rect(7, 8, 2, 12, metalDark);
        c.Rect(1, 1, 14, 9, woodDark);
        c.Rect(2, 2, 12, 7, new Color(0.2f, 0.42f, 0.3f));
        c.Rect(4, 4, 8, 1, new Color(0.9f, 0.9f, 0.82f));
        c.Rect(4, 6, 5, 1, new Color(0.9f, 0.9f, 0.82f));
        c.Rect(12, 0, 3, 2, new Color(0.35f, 0.9f, 0.5f));
        return c;
    }

    private static PixelCanvas PaintSourceBanner()
    {
        PixelCanvas c = new(14, 24);
        c.Rect(0, 0, 14, 2, woodDark);
        Color cloth = new(0.25f, 0.55f, 0.35f);
        c.Polygon([new Vector2I(1, 2), new Vector2I(13, 2), new Vector2I(13, 18), new Vector2I(7, 23), new Vector2I(1, 18)], cloth);
        c.Rect(1, 2, 12, 2, cloth.Lightened(0.2f));
        c.Rect(5, 7, 4, 4, new Color(0.95f, 0.9f, 0.6f));
        return c;
    }

    private static PixelCanvas PaintLostCross()
    {
        PixelCanvas c = new(30, 30);
        Color paint = new(0.72f, 0.1f, 0.08f);
        c.Line(3, 3, 26, 26, paint.Darkened(0.5f), 6);
        c.Line(26, 3, 3, 26, paint.Darkened(0.5f), 6);
        c.Line(3, 3, 26, 26, paint, 4);
        c.Line(26, 3, 3, 26, paint, 4);
        c.Line(4, 3, 14, 13, paint.Lightened(0.2f));
        c.Speckle(0, 0, 30, 30, paint.Darkened(0.3f), 19, 0.2f, 0.15f);
        c.Set(3, 3, metal.Lightened(0.3f));
        c.Set(26, 3, metal.Lightened(0.3f));
        c.Set(3, 26, metal.Lightened(0.3f));
        c.Set(26, 26, metal.Lightened(0.3f));
        return c;
    }

    private static PixelCanvas PaintLantern()
    {
        PixelCanvas c = new(22, 46);
        c.Rect(10, 12, 2, 34, metalDark);
        c.Rect(10, 12, 1, 34, metal);
        c.Rect(6, 43, 10, 3, metalDark);
        c.Rect(10, 9, 9, 2, metalDark);
        c.Rect(15, 11, 1, 3, metalDark);
        c.Rect(12, 14, 7, 1, metalDark);
        c.Rect(12, 14, 1, 8, metal);
        c.Rect(18, 14, 1, 8, metal);
        c.Rect(12, 22, 7, 1, metalDark);
        c.Rect(13, 15, 5, 7, new Color(0.35f, 0.2f, 0.08f));
        return c;
    }
}
