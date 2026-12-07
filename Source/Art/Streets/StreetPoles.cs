namespace Markwardt.ZombieSurvival;

/// <summary>Lamp posts and signs.</summary>
internal static class StreetPoles
{
    public static void Lamp(PixelCanvas c, RandomNumberGenerator random, int seed)
    {
        int gy = c.Height - 2;
        bool bent = seed % 3 == 1;
        bool lit = seed % 4 == 0 && !bent;
        StreetRamp iron = StreetPalette.Iron;
        StreetPaint.Slab(c, 3, gy - 2, 9, 3, iron);
        StreetPaint.Cyl(c, 4, gy - 14, 7, 12, iron);
        StreetPaint.Slab(c, 3, gy - 16, 9, 2, StreetPalette.IronDark);
        c.Rect(5, gy - 11, 5, 1, iron.Deep);
        c.Rect(5, gy - 8, 5, 1, iron.Deep);
        if (bent)
        {
            StreetPaint.Poly(c, [new(6, gy - 15), new(6, 50), new(5, 38), new(3, 26), new(3, 14)], 3, iron);
            StreetPaint.Poly(c, [new(3, 14), new(5, 9), new(9, 9), new(10, 12)], 2, iron);
            StreetPaint.Slab(c, 7, 13, 5, 2, iron);
            StreetPaint.Slab(c, 7, 15, 5, 8, StreetPalette.IronDark);
            c.Rect(8, 16, 3, 5, StreetPalette.Soot);
            c.Rect(8, 16, 1, 3, StreetPalette.Glass.Glint);
            c.Set(10, 19, StreetPalette.Glass.Mid);
            c.Rect(8, 23, 3, 1, StreetPalette.Iron.Dark);
            c.Rect(9, 24, 1, 3, iron.Dark);
        }
        else
        {
            StreetPaint.Poly(c, [new(6, gy - 15), new(6, 12)], 3, iron);
            StreetPaint.Poly(c, [new(6, 12), new(6, 7), new(8, 4), new(11, 4)], 2, iron);
            c.Rect(10, 5, 1, 2, iron.Dark);
            StreetPaint.Slab(c, 8, 7, 5, 2, iron);
            StreetPaint.Slab(c, 8, 15, 5, 2, iron);
            if (lit)
            {
                c.Rect(9, 9, 3, 6, StreetPalette.Glow);
                c.Rect(9, 12, 3, 3, StreetPalette.GlowWarm);
                c.Rect(9, 9, 1, 2, StreetPalette.Glow.Lightened(0.5f));
                c.Set(11, 14, StreetPalette.GlowDeep);
            }
            else
            {
                c.Rect(9, 9, 3, 6, StreetPalette.Glass.Dark);
                c.Rect(9, 9, 1, 3, StreetPalette.Glass.Light);
                c.Set(11, 12, StreetPalette.Glass.Mid);
                c.Set(10, 13, StreetPalette.Soot);
                c.Set(11, 14, StreetPalette.Soot);
            }

            c.Rect(8, 9, 1, 6, iron.Dark);
            c.Rect(12, 9, 1, 6, iron.Deep);
        }

        c.Rect(5, 24, 1, 14, iron.Light);
        StreetPaint.Blotch(c, 6, gy - 12, 3, 4, StreetPalette.Rust.Mid, random, 0.9f);
        StreetPaint.Blotch(c, 5, gy - 24, 1, 5, StreetPalette.Rust.Dark, random, 0.8f);
        c.Rect(7, 30, 1, 3, StreetPalette.Rust.Dark);
        c.Outline(StreetPalette.Outline);
    }

    public static void StopSign(PixelCanvas c, RandomNumberGenerator random)
    {
        int gy = c.Height - 2;
        StreetRamp pole = StreetPalette.Steel;
        StreetPaint.Cyl(c, 6, 12, 2, gy - 12, pole);
        StreetPaint.Slab(c, 4, gy - 1, 6, 2, StreetPalette.Iron);
        StreetRamp red = StreetRamp.Hex(0x9c2e30);
        List<Vector2I> octagon = [new(4, 1), new(10, 1), new(13, 4), new(13, 10), new(10, 13), new(4, 13), new(1, 10), new(1, 4)];
        c.Polygon(octagon, red.Dark);
        List<Vector2I> face = [new(4, 1), new(10, 1), new(12, 3), new(12, 9), new(10, 12), new(4, 12), new(2, 9), new(2, 3)];
        c.Polygon(face, red.Mid);
        c.Rect(4, 2, 6, 1, red.Light);
        c.Rect(3, 3, 1, 5, red.Light);
        for (int y = 3; y <= 10; y++)
        {
            c.Set(3, y, Color.FromHtml("d8cfc0"));
        }

        c.Rect(3, 3, 8, 1, Color.FromHtml("c8c0b4"));
        c.Rect(4, 10, 7, 1, Color.FromHtml("a8a098"));
        c.Rect(11, 4, 1, 6, Color.FromHtml("a8a098"));
        for (int x = 4; x <= 10; x++)
        {
            if (random.Randf() < 0.8f)
            {
                c.Set(x, 5, Color.FromHtml("d8d0c0"));
            }

            if (random.Randf() < 0.8f)
            {
                c.Set(x, 7, Color.FromHtml("d8d0c0"));
            }

            if (random.Randf() < 0.7f)
            {
                c.Set(x, 8, Color.FromHtml("b8b0a4"));
            }
        }

        c.Set(7, 6, red.Mid);
        c.Set(5, 6, red.Mid);
        c.Set(9, 6, red.Mid);
        c.Rect(8, 8, 1, 1, red.Mid);
        c.Put(9, 6, StreetPalette.Soot);
        c.Put(9, 7, StreetPalette.Soot);
        StreetPaint.Blotch(c, 10, 11, 2, 2, StreetPalette.Rust.Dark, random, 0.9f);
        c.Rect(5, 22, 1, 6, pole.Glint);
        StreetPaint.Blotch(c, 7, gy - 8, 1, 4, StreetPalette.Rust.Mid, random, 0.9f);
        c.Rect(6, 19, 2, 1, StreetPalette.Iron.Dark);
        c.Outline(StreetPalette.Outline);
    }
}
