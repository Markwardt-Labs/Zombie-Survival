namespace Markwardt.ZombieSurvival;

/// <summary>Painters for wall mounted decorations.</summary>
internal static class WallProps
{
    public static void Picture(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat frame = r.Randf() < 0.5f ? InteriorPalette.Brass : InteriorPalette.WoodMat(r);
        c.Part(0, 0, 22, 26, frame);
        c.Rect(2, 2, 18, 22, InteriorPalette.Hex(0xd0c8b0));
        int kind = r.RandiRange(0, 2);
        if (kind == 0)
        {
            c.Rect(4, 4, 14, 8, InteriorPalette.Hex(0x8aa0b8));
            c.Rect(4, 12, 14, 8, InteriorPalette.Hex(0x5a7a4a));
            c.Polygon([new(4, 12), new(9, 7), new(14, 12)], InteriorPalette.Hex(0x7a8a8a));
            c.Ellipse(12, 5, 3, 3, InteriorPalette.Hex(0xe0c870));
            c.Rect(4, 17, 14, 3, InteriorPalette.Hex(0x4a6a3a));
        }
        else if (kind == 1)
        {
            c.Rect(4, 4, 14, 16, InteriorPalette.Hex(0x4a4a58));
            c.Ellipse(8, 7, 6, 7, InteriorPalette.Hex(0xc8a888));
            c.Rect(6, 14, 10, 6, InteriorPalette.Hex(0x3a3a4a));
            c.Rect(8, 6, 6, 2, InteriorPalette.Hex(0x4a3a2a));
        }
        else
        {
            c.Rect(4, 4, 14, 16, InteriorPalette.Hex(0x7a8a98));
            c.Rect(5, 6, 12, 5, InteriorPalette.Pick(r, InteriorPalette.PaintColors));
            c.Rect(5, 12, 5, 7, InteriorPalette.Hex(0xc09a50));
            c.Rect(11, 13, 6, 6, InteriorPalette.Hex(0x8a4a3a));
        }

        c.Line(2, 4, 8, 2, InteriorPalette.Hex(0xe8e0d0).WithAlpha(0.5f));
        c.Rect(2, 2, 18, 1, InteriorPalette.Hex(0x3a2a24).WithAlpha(0.35f));
        if (r.Randf() < 0.3f)
        {
            c.Line(14, 6, 19, 12, InteriorPalette.Hex(0x1c1620));
        }

        c.Dust(0, 0, 22, 26, r, 0.3f);
    }

    public static void WallClock(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat rim = r.Randf() < 0.5f ? InteriorPalette.DarkSteel : InteriorPalette.WoodMat(r);
        c.Ellipse(0, 0, 14, 14, rim.Deep);
        c.Ellipse(1, 1, 12, 12, rim.Light);
        c.Ellipse(2, 2, 10, 10, InteriorPalette.Hex(0xd8d4c0));
        c.Set(7, 3, InteriorPalette.Hex(0x3a3340));
        c.Set(7, 10, InteriorPalette.Hex(0x3a3340));
        c.Set(3, 7, InteriorPalette.Hex(0x3a3340));
        c.Set(10, 7, InteriorPalette.Hex(0x3a3340));
        int h = r.RandiRange(0, 11);
        int m = r.RandiRange(0, 11);
        c.Line(7, 7, 7 + (int)MathF.Round(MathF.Sin(h * MathF.PI / 6f) * 2.5f), 7 - (int)MathF.Round(MathF.Cos(h * MathF.PI / 6f) * 2.5f), InteriorPalette.Hex(0x2a2430));
        c.Line(7, 7, 7 + (int)MathF.Round(MathF.Sin(m * MathF.PI / 6f) * 4f), 7 - (int)MathF.Round(MathF.Cos(m * MathF.PI / 6f) * 4f), InteriorPalette.Hex(0x2a2430));
        c.Set(7, 7, InteriorPalette.Hex(0xb8403a));
        c.Dust(0, 0, 14, 14, r, 0.3f);
    }

    public static void Poster(PixelCanvas c, RandomNumberGenerator r)
    {
        Color paper = InteriorPalette.Pick(r, [InteriorPalette.Hex(0xc8b890), InteriorPalette.Hex(0x8aa0b0), InteriorPalette.Hex(0xb88a7a), InteriorPalette.Hex(0xd0c8b0)]);
        c.Rect(0, 0, 22, 32, paper);
        c.Rect(0, 0, 22, 1, paper.Highlighted(0.2f));
        c.Rect(21, 0, 1, 32, paper.Shadowed(0.2f));
        c.Rect(0, 31, 22, 1, paper.Shadowed(0.25f));
        int kind = r.RandiRange(0, 2);
        Color ink = InteriorPalette.Pick(r, [InteriorPalette.Hex(0x3a3340), InteriorPalette.Hex(0x8a3a3a), InteriorPalette.Hex(0x2f4a6a)]);
        if (kind == 0)
        {
            c.Rect(3, 3, 16, 3, ink);
            c.Rect(4, 4, 14, 1, paper);
            c.Rect(5, 8, 12, 12, ink.Mixed(paper, 0.5f));
            c.Ellipse(8, 9, 6, 7, paper.Shadowed(0.3f));
            c.Rect(6, 17, 10, 3, paper.Shadowed(0.3f));
        }
        else if (kind == 1)
        {
            c.Rect(0, 0, 22, 14, ink);
            c.Ellipse(5, 3, 12, 12, InteriorPalette.Hex(0xe0b868));
            c.Rect(0, 11, 22, 4, ink.Shadowed(0.2f));
            c.Rect(3, 17, 16, 2, ink);
        }
        else
        {
            c.Ellipse(4, 3, 14, 14, ink);
            c.Ellipse(7, 6, 8, 8, paper);
            c.Rect(10, 4, 2, 12, ink);
        }

        for (int i = 0; i < 4; i++)
        {
            c.Rect(3, 22 + (i * 2), r.RandiRange(8, 16), 1, ink.Mixed(paper, 0.35f));
        }

        c.Rect(0, 0, 3, 2, InteriorPalette.Hex(0xd8d4b8));
        c.Rect(19, 0, 3, 2, InteriorPalette.Hex(0xd8d4b8));
        if (r.Randf() < 0.5f)
        {
            for (int y = 24; y < 32; y++)
            {
                int edge = 22 - ((y - 24) * 5 / 8);
                for (int x = edge + 1; x < 22; x++)
                {
                    c.Put(x, y, new Color(0, 0, 0, 0));
                }

                c.Set(edge, y, paper.Shadowed(0.3f));
            }
        }

        c.Rect(0, 0, 22, 1, ink.Mixed(paper, 0.7f));
    }
}
