namespace Markwardt.ZombieSurvival;

public static partial class BasePropArt
{
    private static readonly Color soot = new(0.07f, 0.06f, 0.06f);

    private static readonly Color panelBlue = new(0.2f, 0.34f, 0.62f);

    private static readonly Color olive = new(0.34f, 0.4f, 0.24f);

    // Round sixteen: the stations of the base show their use. Wear is the same on every machine (the day count), so nothing is local.
    private static void WearBench(PixelCanvas c, int w, int h, int wear)
    {
        if (wear <= 0)
        {
            return;
        }

        Color stain = woodDark.Darkened(0.45f);
        c.Rect(14, h - 15, 7, 2, stain);
        c.Line(38, h - 15, 41, h - 13, woodDark, 1);
        c.Line(42, h - 15, 44, h - 13, woodDark, 1);
        c.Rect(w - 14, h - 16, 3, 1, soot);
        if (wear < 2)
        {
            return;
        }

        c.Rect(24, h - 15, 10, 2, stain);
        c.Polygon([new Vector2I(40, h - 16), new Vector2I(48, h - 16), new Vector2I(46, h - 19), new Vector2I(42, h - 19)], new Color(0.82f, 0.7f, 0.46f));
        c.Rect(46, h - 24, 6, 8, glass);
        c.Rect(47, h - 21, 4, 5, iron.Lightened(0.15f));
        c.Rect(47, h - 25, 4, 1, ironDark);
        c.Rect(2, h - 17, 6, 2, cloth);
        c.Rect(3, h - 17, 1, 2, red);
        c.Rect(6, h - 15, 3, 4, cloth.Darkened(0.1f));
        c.Rect(10, h - 14, 3, 1, soot);
    }

    private static void WearStove(PixelCanvas c, int w, int h, int wear)
    {
        if (wear <= 0)
        {
            return;
        }

        c.Rect(w - 14, 2, 4, 14, soot.Lightened(0.08f));
        c.Rect(8, h - 27, 12, 2, soot);
        c.Rect(26, h - 27, 3, 1, soot);
        if (wear < 2)
        {
            return;
        }

        c.Rect(w - 14, 2, 4, h - 30, soot.Lightened(0.05f));
        c.Rect(26, h - 14, 6, 4, new Color(0.5f, 0.28f, 0.14f));
        c.Rect(28, h - 12, 4, 2, new Color(0.62f, 0.34f, 0.16f));
        c.Rect(6, h - 24, 2, 8, soot);
        c.Rect(w - 8, 8, 1, 10, iron);
        c.Ellipse(w - 10, 17, 5, 5, iron.Lightened(0.15f));
        c.Rect(28, h - 32, 8, 2, cloth);
        c.Rect(29, h - 34, 6, 2, cloth.Darkened(0.1f));
    }

    private static void WearForge(PixelCanvas c, int w, int h, int wear)
    {
        if (wear <= 0)
        {
            return;
        }

        c.Rect(18, 8, 3, h - 40, soot);
        c.Rect(12, 20, 2, 9, soot.Lightened(0.05f));
        c.Ellipse(11, h - 5, 9, 4, new Color(0.3f, 0.29f, 0.3f));
        if (wear < 2)
        {
            return;
        }

        c.Rect(26, 6, 3, h - 38, soot);
        c.Rect(w - 36, h - 28, 12, 3, soot);
        for (int i = 0; i < 3; i++)
        {
            c.Rect(18 + (i * 4), h - 9 + (i % 2), 4, 3, new Color(0.62f, 0.6f, 0.5f));
            c.Rect(18 + (i * 4), h - 9 + (i % 2), 4, 1, new Color(0.85f, 0.82f, 0.7f));
        }

        c.Rect(32, h - 6, 8, 4, ironDark);
        c.Rect(33, h - 7, 6, 1, iron);
    }

    private static void WearArmory(PixelCanvas c, int w, int h, int wear)
    {
        if (wear <= 0)
        {
            return;
        }

        c.Rect(w - 16, h - 16, 11, 6, olive);
        c.Rect(w - 16, h - 16, 11, 1, olive.Lightened(0.25f));
        c.Rect(w - 12, h - 14, 3, 2, new Color(0.85f, 0.75f, 0.25f));
        if (wear < 2)
        {
            return;
        }

        c.Rect(w - 14, h - 22, 9, 6, olive.Darkened(0.12f));
        c.Rect(w - 14, h - 22, 9, 1, olive.Lightened(0.2f));
        c.Rect(w - 11, h - 20, 3, 2, new Color(0.85f, 0.75f, 0.25f));
        c.Ellipse(w - 30, h - 17, 8, 5, ironDark);
        c.Rect(w - 30, h - 15, 8, 1, iron);
    }

    private static void ToolWallParts(PixelCanvas c, int w, int h, int tier)
    {
        if (tier >= 1)
        {
            c.Polygon([new Vector2I(4, 6), new Vector2I(24, 6), new Vector2I(4, 14)], iron.Lightened(0.25f));
            c.Rect(2, 5, 3, 3, woodLight);
            c.Rect(14, 14, 2, 10, woodLight);
            c.Rect(12, 24, 6, 3, iron);
        }

        if (tier >= 2)
        {
            c.Rect(w - 12, 5, 2, 12, woodLight);
            c.Rect(w - 15, 5, 8, 3, iron);
            c.Line(w - 22, 18, w - 18, 28, iron, 2);
            c.Ellipse(w - 24, 14, 6, 6, iron.Lightened(0.1f));
            c.Ellipse(w - 22, 16, 2, 2, woodDark);
            c.Rect(2, h - 4, w - 4, 3, woodDark);
            c.Rect(5, h - 8, 4, 4, iron.Lightened(0.15f));
            c.Rect(11, h - 9, 4, 5, red);
            c.Rect(w - 14, h - 8, 5, 4, glass);
        }
    }

    // A coil of cable and a spare can once the generator feeds two things, and a solar panel on top once it feeds five.
    private static void PowerParts(PixelCanvas c, int w, int h, int tier)
    {
        if (tier >= 1)
        {
            c.Ellipse(20, h - 11, 10, 7, ironDark);
            c.Ellipse(23, h - 9, 4, 3, new Color(0.3f, 0.45f, 0.3f));
            c.Rect(4, h - 9, 6, 8, red);
            c.Rect(5, h - 10, 2, 1, ironDark);
        }

        if (tier >= 2)
        {
            c.Polygon([new Vector2I(1, 5), new Vector2I(w - 14, 5), new Vector2I(w - 12, 1), new Vector2I(3, 1)], panelBlue);
            c.Rect(2, 4, w - 15, 1, iron.Lightened(0.2f));
            c.Rect(10, 1, 1, 4, iron.Lightened(0.2f));
            c.Rect(19, 1, 1, 4, iron.Lightened(0.2f));
            c.Rect(4, 2, 5, 1, new Color(0.55f, 0.7f, 0.95f));
        }
    }

    // Stakes and twine over the beds once the garden has run for a few days.
    private static void GrownBeds(PixelCanvas c, int w, int h, int grown, int beds)
    {
        if (grown <= 0)
        {
            return;
        }

        int bw = (w - 2) / beds;
        for (int i = 0; i < beds; i++)
        {
            int x = 1 + (i * bw);
            c.Rect(x + 1, h - 26, 1, 16, woodLight);
            c.Rect(x + bw - 5, h - 26, 1, 16, woodLight);
            c.Line(x + 1, h - 25, x + bw - 5, h - 25, cloth.Darkened(0.2f), 1);
            c.Line(x + 1, h - 20, x + bw - 5, h - 20, cloth.Darkened(0.25f), 1);
        }
    }

    // On a roof the beds are plastic tubs on pallets and the barrels are painted drums: nothing grows in the ground there.
    private static void RoofBed(PixelCanvas c, int x, int h, int width)
    {
        Color tub = new(0.2f, 0.4f, 0.48f);
        Block(c, x, h - 10, width, 8, tub, tub.Lightened(0.3f));
        c.Rect(x, h - 2, width, 2, woodDark);
        c.Rect(x + 3, h - 1, 4, 1, woodLight);
        c.Rect(x + width - 7, h - 1, 4, 1, woodLight);
    }

    private static void Drum(PixelCanvas c, int x, int y, int w, int h)
    {
        Color blue = new(0.2f, 0.34f, 0.6f);
        c.Rect(x + 1, y + 2, w - 2, h - 2, blue);
        c.Rect(x + 3, y + 2, 2, h - 2, blue.Lightened(0.3f));
        c.Rect(x + 1, y + 6, w - 2, 1, blue.Darkened(0.35f));
        c.Rect(x + 1, y + h - 7, w - 2, 1, blue.Darkened(0.35f));
        c.Ellipse(x + 1, y, w - 2, 4, blue.Lightened(0.15f));
        c.Rect(x + w - 8, y + 1, 3, 2, ironDark);
    }

    private static void RoofBarrier(PixelCanvas c, int w, int h)
    {
        Color tin = new(0.5f, 0.55f, 0.58f);
        c.Rect(0, h - 34, w, 22, tin);
        for (int x = 2; x < w; x += 4)
        {
            c.Rect(x, h - 34, 1, 22, tin.Darkened(0.22f));
            c.Rect(x + 1, h - 34, 1, 22, tin.Lightened(0.15f));
        }

        c.Rect(0, h - 36, w, 2, ironDark);
        c.Rect(0, h - 22, w, 2, ironDark);
        c.Rect(3, h - 36, 2, 36, woodDark);
        c.Rect(w - 6, h - 36, 2, 36, woodDark);
        Color sand = new(0.66f, 0.58f, 0.4f);
        for (int row = 0; row < 2; row++)
        {
            for (int i = 0; i < 6 - row; i++)
            {
                int x = 1 + (row * 4) + (i * 9);
                c.Ellipse(x, h - 7 - (row * 5), 10, 7, sand);
                c.Rect(x + 2, h - 6 - (row * 5), 5, 1, sand.Lightened(0.2f));
            }
        }

        c.Line(0, h - 38, w, h - 37, ironDark.Lightened(0.15f), 1);
    }
}
