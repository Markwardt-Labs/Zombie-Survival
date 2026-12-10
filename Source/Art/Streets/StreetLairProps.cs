namespace Markwardt.ZombieSurvival;

/// <summary>Painters of the lairs of the big dead: a pen of chain posts on a worn, bloodied patch of road with a heap of gnawed bones, an iron cage with bent bars and a flesh nest in a crater of the road. A lair is dressing only; the guard that stands in it is a zombie (<see cref="LairPlan"/>). No readable text.</summary>
internal static class StreetLairProps
{
    /// <summary>Maps prop ids to their painters.</summary>
    public static readonly Dictionary<string, Action<PixelCanvas, RandomNumberGenerator, int>> Painters = new()
    {
        ["lair_pen"] = Pen,
        ["lair_cage"] = Cage,
        ["lair_nest"] = Nest,
    };

    private static readonly Color bone = StreetPalette.Hex(0xcfc6ae);

    private static readonly Color boneShade = StreetPalette.Hex(0x8e866f);

    public static void Pen(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        _ = s;
        int gy = c.Height - 1;
        int cx = c.Width / 2;
        // The patch the chained one has trodden bare: dark packed dirt with old stains.
        c.Ellipse(4, gy - 24, c.Width - 8, 24, StreetPalette.Soot.WithAlpha(0.55f));
        c.Ellipse(10, gy - 20, c.Width - 20, 18, StreetPalette.Hex(0x3a3028).WithAlpha(0.85f));
        StreetPaint.Blotch(c, cx - 14, gy - 12, 14, 5, StreetPalette.Blood.WithAlpha(0.8f), r);
        StreetPaint.Blotch(c, cx + 22, gy - 9, 9, 3, StreetPalette.Blood.Shadowed(0.2f), r);
        for (int i = 0; i < 18; i++)
        {
            c.Put(12 + r.RandiRange(0, c.Width - 24), gy - 4 - r.RandiRange(0, 14), StreetPalette.Hex(0x5a4a3a));
        }

        // A heap of bones at the left edge.
        for (int i = 0; i < 7; i++)
        {
            int x = 14 + r.RandiRange(0, 26);
            int y = gy - 8 - r.RandiRange(0, 5);
            c.Line(x, y, x + r.RandiRange(4, 9), y - r.RandiRange(-2, 3), i % 2 == 0 ? bone : boneShade, 1);
        }

        c.Ellipse(22, gy - 14, 6, 5, bone);
        c.Rect(24, gy - 12, 1, 1, StreetPalette.Soot);
        c.Rect(26, gy - 12, 1, 1, StreetPalette.Soot);

        // The stake in the middle with its ring and a chain lying slack on the dirt.
        StreetPaint.Cyl(c, cx - 2, gy - 22, 5, 14, StreetPalette.IronDark);
        c.Ellipse(cx - 4, gy - 24, 9, 4, StreetPalette.Steel.Dark);
        for (int i = 0; i < 9; i++)
        {
            int x = cx + 3 + (i * 4);
            int y = gy - 8 + (int)(MathF.Sin(i * 0.8f) * 3f);
            c.Ellipse(x, y, 4, 3, i % 2 == 0 ? StreetPalette.Steel.Mid : StreetPalette.Steel.Dark);
        }

        // Four posts with chain looped between them across the front and back.
        int[] posts = [6, 36, c.Width - 38, c.Width - 8];
        for (int i = 0; i < posts.Length; i++)
        {
            int top = i % 2 == 0 ? gy - 46 : gy - 40;
            StreetPaint.Cyl(c, posts[i] - 2, top, 5, gy - top - 2, StreetPalette.Iron);
            c.Rect(posts[i] - 3, top - 2, 7, 3, StreetPalette.Rust.Mid);
            c.Rect(posts[i] - 1, top - 4, 3, 2, StreetPalette.Steel.Light);
        }

        for (int i = 0; i < posts.Length - 1; i++)
        {
            Chain(c, posts[i], gy - 38, posts[i + 1], gy - 34, 6);
        }

        c.Outline(StreetPalette.Outline);
    }

    public static void Cage(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        _ = s;
        int gy = c.Height - 1;
        int w = c.Width;
        StreetPaint.Slab(c, 2, gy - 8, w - 4, 8, StreetPalette.IronDark);
        StreetPaint.Slab(c, 2, gy - 58, w - 4, 6, StreetPalette.Iron);
        c.Rect(4, gy - 52, w - 8, 44, StreetPalette.Soot);
        // Straw and bones on the floor inside, a smear on the back wall.
        c.Rect(6, gy - 14, w - 12, 6, StreetPalette.Hex(0x6a5a30));
        for (int i = 0; i < 5; i++)
        {
            int x = 10 + r.RandiRange(0, w - 28);
            c.Line(x, gy - 13, x + r.RandiRange(4, 8), gy - 15 - r.RandiRange(0, 2), bone, 1);
        }

        c.Ellipse(w - 22, gy - 17, 6, 5, bone);
        StreetPaint.Blotch(c, w / 2, gy - 34, 16, 12, StreetPalette.Blood.Shadowed(0.3f), r);
        for (int i = 0; i < 4; i++)
        {
            c.Line(10 + (i * 3), gy - 40, 14 + (i * 3), gy - 22, StreetPalette.Hex(0x56503c), 1);
        }

        // Bars: the middle ones are bent apart and the door hangs open from one hinge.
        for (int x = 6; x < w - 6; x += 7)
        {
            if (x > w / 2 - 8 && x < w / 2 + 6)
            {
                c.Line(x, gy - 52, x - 7, gy - 34, StreetPalette.Steel.Mid, 2);
                c.Line(x - 7, gy - 34, x - 6, gy - 10, StreetPalette.Steel.Dark, 1);
                continue;
            }

            StreetPaint.Cyl(c, x, gy - 52, 3, 44, StreetPalette.Steel);
        }

        c.Rect(4, gy - 36, w - 8, 2, StreetPalette.Iron.Dark);
        // A chain and a shackle hang from the roof.
        Chain(c, w - 16, gy - 52, w - 15, gy - 30, 5);
        c.Ellipse(w - 19, gy - 31, 7, 5, StreetPalette.Steel.Mid);
        c.Rect(w - 17, gy - 29, 3, 2, StreetPalette.Soot);
        StreetPaint.Blotch(c, 10, gy - 6, 10, 3, StreetPalette.Blood.WithAlpha(0.8f), r);
        c.Outline(StreetPalette.Outline);
    }

    public static void Nest(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        _ = s;
        int gy = c.Height - 1;
        int w = c.Width;
        // A crater cracked into the road, lined with pale flesh and veins that crawl out across the paving.
        c.Ellipse(2, gy - 30, w - 4, 30, StreetPalette.Soot.WithAlpha(0.6f));
        c.Ellipse(8, gy - 27, w - 16, 25, StreetPalette.Hex(0x4a2428));
        c.Ellipse(16, gy - 23, w - 32, 18, StreetPalette.Hex(0x6a343a));
        c.Ellipse(26, gy - 19, w - 52, 12, StreetPalette.Hex(0x2a1216));
        for (int i = 0; i < 9; i++)
        {
            int x0 = (w / 2) + (int)(MathF.Cos(i * 0.7f) * 24f);
            int y0 = gy - 14 + (int)(MathF.Sin(i * 0.7f) * 5f);
            int x1 = (w / 2) + (int)(MathF.Cos(i * 0.7f) * (38f + r.RandiRange(0, 14)));
            int y1 = gy - 14 + (int)(MathF.Sin(i * 0.7f) * 11f);
            c.Line(x0, y0, x1, y1, StreetPalette.Hex(0x8a3a44), 1);
        }

        // Egg sacs, translucent and veined, heaped at the rim.
        for (int i = 0; i < 6; i++)
        {
            int x = 8 + (i * ((w - 28) / 5));
            int rad = 7 + r.RandiRange(0, 4);
            int y = gy - 12 - r.RandiRange(0, 8) - (i % 2 * 4);
            c.Ellipse(x, y, rad, rad, StreetPalette.Hex(0x9a7a68).WithAlpha(0.95f));
            c.Ellipse(x + 1, y + 1, rad - 2, rad - 2, StreetPalette.Hex(0xc4a48a));
            c.Line(x + 2, y + 2, x + rad - 3, y + rad - 2, StreetPalette.Hex(0x8a4a48), 1);
            c.Line(x + rad - 3, y + 2, x + 2, y + rad - 3, StreetPalette.Hex(0xa0605a), 1);
        }

        StreetPaint.Blotch(c, w / 2, gy - 12, 18, 6, StreetPalette.Blood.WithAlpha(0.8f), r);
        c.Outline(StreetPalette.Outline);
    }

    private static void Chain(PixelCanvas c, int x0, int y0, int x1, int y1, int links)
    {
        for (int i = 0; i <= links; i++)
        {
            float t = i / (float)links;
            int x = (int)MathF.Round(x0 + ((x1 - x0) * t));
            int y = (int)MathF.Round(y0 + ((y1 - y0) * t)) + (int)(MathF.Sin(t * MathF.PI) * 5f);
            if (i < links)
            {
                float next = (i + 1) / (float)links;
                c.Line(x + 1, y + 1, (int)MathF.Round(x0 + ((x1 - x0) * next)), (int)MathF.Round(y0 + ((y1 - y0) * next)) + (int)(MathF.Sin(next * MathF.PI) * 5f), StreetPalette.Steel.Dark, 1);
            }

            c.Rect(x, y, 2, 2, i % 2 == 0 ? StreetPalette.Steel.Mid : StreetPalette.Steel.Dark);
        }
    }
}
