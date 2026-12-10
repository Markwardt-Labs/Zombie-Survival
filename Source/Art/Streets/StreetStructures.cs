namespace Markwardt.ZombieSurvival;

/// <summary>Large outdoor props: sheds, stalls, containers, scaffolding and walls.</summary>
internal static class StreetStructures
{
    public static void PortaPotty(PixelCanvas c, RandomNumberGenerator random, int seed)
    {
        int gy = c.Height - 2;
        StreetRamp shell = seed % 3 == 0 ? StreetRamp.Hex(0x3a7a6a) : seed % 3 == 1 ? StreetRamp.Hex(0x3a5f9a) : StreetRamp.Hex(0x6a8a4a);
        StreetPaint.Slab(c, 2, 4, 22, gy - 3, shell);
        StreetPaint.Slab(c, 1, 1, 24, 5, StreetRamp.Of(shell.Light));
        c.Rect(3, 2, 20, 1, shell.Glint);
        StreetPaint.Slab(c, 5, 12, 16, gy - 16, StreetRamp.Of(shell.Mid.Shadowed(0.12f)));
        for (int i = 0; i < 4; i++)
        {
            c.Rect(7, 15 + (i * 2), 12, 1, shell.Deep);
        }

        c.Rect(7, 25, 12, 1, shell.Dark);
        c.Rect(7, gy - 8, 12, 1, shell.Dark);
        c.Rect(18, 30, 2, 5, StreetPalette.Steel.Mid);
        c.Rect(18, 30, 1, 5, StreetPalette.Steel.Glint);
        c.Rect(9, 7, 3, 3, random.Randf() < 0.5f ? StreetPalette.RedLight : StreetPalette.Hex(0x58a860));
        c.Rect(14, 7, 5, 3, StreetPalette.Hex(0xd8d0c0));
        c.Rect(15, 8, 3, 1, StreetPalette.Soot);
        StreetPaint.Slab(c, 2, gy - 2, 22, 3, StreetPalette.IronDark);
        StreetPaint.Blotch(c, 8, gy - 8, 3, 5, StreetPalette.Rust.Mid, random, 0.9f);
        StreetPaint.Blotch(c, 20, 20, 1, 6, shell.Deep, random, 0.8f);
        c.Outline(StreetPalette.Outline);
    }

    public static void ShippingContainer(PixelCanvas c, RandomNumberGenerator random, int seed)
    {
        int gy = c.Height - 2;
        StreetRamp[] colors = [StreetRamp.Hex(0x9a3a2c), StreetRamp.Hex(0x2f5a8a), StreetRamp.Hex(0x3a6a52), StreetRamp.Hex(0xb07a2c), StreetRamp.Hex(0x6a6e78)];
        StreetRamp paint = colors[seed % colors.Length];
        StreetPaint.Slab(c, 2, 4, c.Width - 4, gy - 4, paint);
        for (int x = 6; x < c.Width - 8; x += 4)
        {
            c.Rect(x, 8, 1, gy - 14, paint.Dark);
            c.Rect(x + 1, 8, 1, gy - 14, paint.Light);
        }

        StreetPaint.Slab(c, 2, 2, c.Width - 4, 5, StreetPalette.IronDark);
        StreetPaint.Slab(c, 2, gy - 5, c.Width - 4, 6, StreetPalette.IronDark);
        StreetPaint.Slab(c, 2, 2, 6, gy, StreetPalette.IronDark);
        StreetPaint.Slab(c, c.Width - 8, 2, 6, gy, StreetPalette.IronDark);
        for (int i = 0; i < 2; i++)
        {
            int x = c.Width - 24 + (i * 8);
            c.Rect(x, 10, 2, gy - 18, StreetPalette.Steel.Mid);
            c.Rect(x, 10, 1, gy - 18, StreetPalette.Steel.Glint);
            c.Rect(x - 1, 26, 4, 3, StreetPalette.Iron.Dark);
        }

        c.Rect(18, 14, 24, 3, StreetPalette.Hex(0xe0dcd0));
        c.Rect(18, 19, 14, 2, StreetPalette.Hex(0xe0dcd0));
        c.Rect(36, 19, 6, 2, StreetPalette.Hex(0xe0dcd0));
        c.Rect(60, 14, 16, 2, StreetPalette.Hex(0xe0dcd0).WithAlpha(0.8f));
        for (int i = 0; i < 6; i++)
        {
            StreetPaint.Blotch(c, random.RandiRange(14, c.Width - 30), random.RandiRange(12, gy - 8), random.RandiRange(2, 6), random.RandiRange(2, 5), StreetPalette.Rust.Mid, random, 1f);
        }

        StreetPaint.Blotch(c, 90, 30, 3, 8, StreetPalette.RustDeep.Mid, random, 0.9f);
        c.Outline(StreetPalette.Outline);
    }

    public static void Scaffolding(PixelCanvas c, RandomNumberGenerator random)
    {
        int gy = c.Height - 2;
        for (int post = 0; post < 3; post++)
        {
            int x = 2 + (post * 37);
            StreetPaint.Slab(c, x, 2, 3, gy - 1, StreetPalette.Steel);
        }

        for (int level = 0; level < 3; level++)
        {
            int y = 10 + (level * 24);
            StreetPaint.Slab(c, 2, y, 76, 3, StreetPalette.Iron);
            if (level > 0)
            {
                StreetPaint.Boards(c, 6, y - 3, 68, 3, StreetPalette.Wood, random, false);
            }

            c.Line(5, y + 3, 39, y + 24, StreetPalette.Steel.Dark, 1);
            c.Line(39, y + 3, 5, y + 24, StreetPalette.Steel.Dark, 1);
            c.Line(42, y + 3, 76, y + 24, StreetPalette.Steel.Dark, 1);
            c.Line(76, y + 3, 42, y + 24, StreetPalette.Steel.Dark, 1);
        }

        c.Rect(2, gy - 1, 76, 3, StreetPalette.IronDark.Mid);
        c.Rect(8, 14, 12, 8, StreetPalette.Hex(0x5a6a8a).WithAlpha(0.8f));
        StreetPaint.Blotch(c, 40, 50, 4, 6, StreetPalette.Rust.Mid, random, 0.9f);
        c.Outline(StreetPalette.Outline);
    }

    public static void AbandonedStall(PixelCanvas c, RandomNumberGenerator random, int seed)
    {
        int gy = c.Height - 2;
        StreetRamp cloth = seed % 2 == 0 ? StreetRamp.Hex(0x9a4a3a) : StreetRamp.Hex(0x3a6a8a);
        StreetPaint.Slab(c, 4, 12, 3, gy - 11, StreetPalette.WoodDark);
        StreetPaint.Slab(c, 63, 12, 3, gy - 11, StreetPalette.WoodDark);
        for (int stripe = 0; stripe < 7; stripe++)
        {
            StreetRamp tone = stripe % 2 == 0 ? cloth : StreetRamp.Hex(0xc8c0a8);
            c.Polygon([new Vector2I(2 + (stripe * 9), 6), new Vector2I(11 + (stripe * 9), 6), new Vector2I(13 + (stripe * 9), 17), new Vector2I(stripe * 9, 17)], tone.Mid);
        }

        c.Rect(1, 5, 68, 2, cloth.Dark);
        StreetPaint.Slab(c, 4, 34, 62, 5, StreetPalette.Wood);
        StreetPaint.Boards(c, 6, 39, 58, gy - 39, StreetPalette.WoodGrey, random, true);
        c.Rect(10, 26, 6, 8, StreetPalette.Cloth.Mid);
        StreetPaint.Slab(c, 22, 28, 8, 6, StreetPalette.Rust);
        c.Rect(40, 30, 10, 4, StreetPalette.Hex(0xa89868));
        c.Rect(54, 27, 6, 7, StreetPalette.Hex(0x7a8a5a));
        StreetPaint.Blotch(c, 30, gy - 6, 6, 4, StreetPalette.Rust.Dark, random, 1f);
        c.Outline(StreetPalette.Outline);
    }

    public static void GraffitiWall(PixelCanvas c, RandomNumberGenerator random, int seed)
    {
        int gy = c.Height - 2;
        StreetPaint.Slab(c, 2, 4, 66, gy - 3, StreetPalette.Concrete);
        for (int y = 8; y < gy; y += 6)
        {
            c.Rect(3, y, 64, 1, StreetPalette.Concrete.Dark);
            for (int x = 3 + ((y / 6) % 2) * 8; x < 66; x += 16)
            {
                c.Rect(x, y, 1, 6, StreetPalette.Concrete.Dark);
            }
        }

        StreetPaint.Slab(c, 0, 2, 70, 4, StreetPalette.Concrete);
        Color[] paints = [StreetPalette.Hex(0xc03a4a), StreetPalette.Hex(0x3a9ac0), StreetPalette.Hex(0xd0c040), StreetPalette.Hex(0x58c070), StreetPalette.Hex(0xc050c0)];
        Color first = paints[seed % paints.Length];
        Color second = paints[(seed + 2) % paints.Length];
        if (seed % 8 == 0)
        {
            c.Line(10, 30, 18, 14, first, 3);
            c.Line(18, 14, 26, 30, first, 3);
            c.Line(13, 25, 23, 25, first, 2);
            c.Ellipse(32, 14, 14, 16, second);
            c.Ellipse(36, 18, 6, 8, StreetPalette.Concrete.Mid);
            c.Line(50, 12, 62, 32, first.Shadowed(0.1f), 2);
            c.Line(62, 12, 50, 32, second, 2);
            c.Rect(8, 36, 40, 2, StreetPalette.Soot);
        }
        else
        {
            StreetTags.Paint(c, seed % 8, first, second);
        }

        for (int i = 0; i < 6; i++)
        {
            int x = random.RandiRange(10, 60);
            int y = random.RandiRange(32, gy - 4);
            c.Rect(x, y, 1, Math.Min(random.RandiRange(3, 8), gy + 1 - y), (i % 2 == 0 ? first : second).WithAlpha(0.8f));
        }

        StreetPaint.Crack(c, 20, 6, 14, StreetPalette.Concrete.Deep, random);
        c.Outline(StreetPalette.Outline);
    }

    public static void Tent(PixelCanvas c, RandomNumberGenerator random, int seed)
    {
        int gy = c.Height - 2;
        StreetRamp fabric = seed % 3 == 0 ? StreetRamp.Hex(0x6a7a4a) : seed % 3 == 1 ? StreetRamp.Hex(0x8a6a3a) : StreetRamp.Hex(0x4a6a8a);
        c.Polygon([new Vector2I(35, 2), new Vector2I(68, gy), new Vector2I(2, gy)], fabric.Mid);
        c.Polygon([new Vector2I(35, 2), new Vector2I(35, gy), new Vector2I(2, gy)], fabric.Light);
        c.Polygon([new Vector2I(35, 2), new Vector2I(68, gy), new Vector2I(52, gy)], fabric.Dark);
        c.Polygon([new Vector2I(35, 20), new Vector2I(46, gy), new Vector2I(24, gy)], StreetPalette.Soot);
        c.Polygon([new Vector2I(35, 20), new Vector2I(39, gy), new Vector2I(31, gy)], StreetPalette.Hex(0x3a3640));
        c.Line(35, 2, 2, gy, fabric.Deep, 1);
        c.Line(35, 2, 68, gy, fabric.Deep, 1);
        c.Line(34, 6, 12, 42, fabric.Dark, 1);
        c.Line(37, 6, 58, 42, fabric.Deep, 1);
        c.Line(2, gy, 0, gy + 1, StreetPalette.Cloth.Dark, 1);
        c.Rect(33, 0, 4, 3, StreetPalette.Iron.Mid);
        StreetPaint.Blotch(c, 16, 38, 5, 3, fabric.Deep, random, 1f);
        StreetPaint.Blotch(c, 54, 40, 4, 3, StreetPalette.RustDeep.Mid, random, 1f);
        c.Rect(60, gy - 3, 6, 3, StreetPalette.Cloth.Mid);
        c.Outline(StreetPalette.Outline);
    }

    public static void ConcreteBarrier(PixelCanvas c, RandomNumberGenerator random)
    {
        int gy = c.Height - 2;
        StreetRamp con = StreetRamp.Hex(0x9a9a9c);
        c.Polygon([new Vector2I(14, 2), new Vector2I(52, 2), new Vector2I(58, 14), new Vector2I(63, gy), new Vector2I(3, gy), new Vector2I(8, 14)], con.Mid);
        c.Polygon([new Vector2I(14, 2), new Vector2I(30, 2), new Vector2I(32, gy), new Vector2I(3, gy), new Vector2I(8, 14)], con.Light);
        c.Polygon([new Vector2I(52, 2), new Vector2I(58, 14), new Vector2I(63, gy), new Vector2I(52, gy)], con.Dark);
        c.Rect(8, 14, 51, 1, con.Dark);
        c.Rect(4, gy - 5, 59, 1, con.Dark);
        // The hazard stripes are painted onto the face only, so none hangs in the air beside the slope.
        for (int x = 4; x < 63; x++)
        {
            for (int y = 8; y < 10; y++)
            {
                if (c.Get(x, y).A > 0.5f)
                {
                    c.Set(x, y, (x - 4) / 4 % 2 == 0 ? StreetPalette.Hex(0xc8a030) : StreetPalette.Soot);
                }
            }
        }

        StreetPaint.Crack(c, 26, 4, 18, con.Deep, random, 1, 1);
        StreetPaint.Blotch(c, 45, gy - 6, 6, 3, con.Deep, random, 1f);
        c.Outline(StreetPalette.Outline);
    }

    public static void BurnedCar(PixelCanvas c, RandomNumberGenerator random)
    {
        int gy = c.Height - 2;
        StreetRamp char1 = StreetRamp.Hex(0x3a3638);
        StreetRamp rust = StreetPalette.RustDeep;
        c.Polygon([new Vector2I(4, gy - 12), new Vector2I(8, gy - 18), new Vector2I(26, gy - 20), new Vector2I(34, gy - 32), new Vector2I(64, gy - 32), new Vector2I(74, gy - 20), new Vector2I(88, gy - 18), new Vector2I(90, gy - 10), new Vector2I(88, gy - 4), new Vector2I(4, gy - 4)], char1.Mid);
        c.Rect(6, gy - 6, 82, 2, char1.Deep);
        c.Polygon([new Vector2I(36, gy - 30), new Vector2I(62, gy - 30), new Vector2I(70, gy - 20), new Vector2I(30, gy - 20)], StreetPalette.Soot);
        c.Line(46, gy - 30, 44, gy - 20, char1.Dark, 1);
        c.Line(54, gy - 30, 56, gy - 20, char1.Dark, 1);
        for (int wheel = 0; wheel < 2; wheel++)
        {
            int cx = 20 + (wheel * 50);
            c.Ellipse(cx - 9, gy - 14, 18, 16, StreetPalette.Soot);
            c.Ellipse(cx - 4, gy - 9, 8, 8, rust.Dark);
            c.Ellipse(cx - 2, gy - 7, 4, 4, StreetPalette.IronDark.Mid);
        }

        for (int i = 0; i < 12; i++)
        {
            StreetPaint.Blotch(c, random.RandiRange(8, 84), random.RandiRange(gy - 28, gy - 8), random.RandiRange(2, 5), random.RandiRange(2, 4), random.Randf() < 0.5f ? rust.Mid : rust.Dark, random, 1f);
        }

        c.Line(4, gy - 12, 12, gy - 14, char1.Light, 1);
        c.Line(10, gy - 18, 26, gy - 20, char1.Light, 1);
        c.Outline(StreetPalette.Outline);
    }

    public static void Newsstand(PixelCanvas c, RandomNumberGenerator random, int seed)
    {
        int gy = c.Height - 2;
        StreetRamp paint = seed % 2 == 0 ? StreetRamp.Hex(0x4a6a52) : StreetRamp.Hex(0x7a3a3a);
        StreetPaint.Slab(c, 4, 6, 52, gy - 6, paint);
        StreetPaint.Slab(c, 0, 2, 60, 6, StreetRamp.Of(paint.Light));
        c.Rect(2, 8, 56, 1, paint.Deep);
        c.Rect(8, 3, 44, 3, StreetPalette.Hex(0xe0d8b8));
        c.Rect(10, 4, 22, 1, StreetPalette.Soot);
        c.Rect(7, 12, 46, 20, StreetPalette.Soot);
        for (int row = 0; row < 3; row++)
        {
            for (int i = 0; i < 9; i++)
            {
                Color mag = StreetPalette.Hex(new[] { 0xc84a3a, 0x3a8ac8, 0xd8c040, 0x58a868, 0xe8e0d0 }[random.RandiRange(0, 4)]);
                c.Rect(8 + (i * 5), 13 + (row * 6), 4, 5, mag);
                c.Rect(8 + (i * 5), 13 + (row * 6), 4, 1, mag.Highlighted(0.4f));
            }
        }

        StreetPaint.Slab(c, 4, 33, 52, 4, StreetPalette.Wood);
        StreetPaint.Boards(c, 6, 37, 48, gy - 37, StreetPalette.WoodGrey, random, true);
        c.Rect(46, 40, 6, 6, StreetPalette.Hex(0xd8d0b8));
        StreetPaint.Blotch(c, 20, gy - 6, 5, 3, StreetPalette.Rust.Dark, random, 1f);
        c.Outline(StreetPalette.Outline);
    }
}
