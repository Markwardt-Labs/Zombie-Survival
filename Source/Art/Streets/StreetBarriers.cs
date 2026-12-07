namespace Markwardt.ZombieSurvival;

/// <summary>Barricades, cones, rubble, fences and crates.</summary>
internal static class StreetBarriers
{
    public static void Wood(PixelCanvas c, RandomNumberGenerator random)
    {
        int gy = c.Height - 2;
        StreetRamp wood = StreetPalette.WoodGrey;
        StreetRamp dark = StreetPalette.WoodDark;
        StreetPaint.Cyl(c, 8, 8, 5, gy - 8, dark);
        StreetPaint.Cyl(c, 46, 8, 5, gy - 8, dark);
        for (int i = 0; i < 3; i++)
        {
            int y = 12 + (i * 7);
            int a = y + random.RandiRange(-2, 2);
            int b = y + random.RandiRange(-2, 2);
            StreetRamp tone = StreetRamp.Of(wood.Mid.Mixed(StreetPalette.Wood.Mid, random.Randf() * 0.5f));
            StreetPaint.Stroke(c, 2, a, 56, b, 5, tone);
            for (int s = 0; s < 4; s++)
            {
                int gx = random.RandiRange(4, 48);
                int gyy = (int)MathF.Round(a + ((b - a) * (gx - 2) / 54f)) + random.RandiRange(-1, 1);
                c.Rect(gx, gyy, random.RandiRange(3, 8), 1, tone.Dark);
            }

            c.Set(5, a, StreetPalette.Steel.Glint);
            c.Set(54, b, StreetPalette.Steel.Glint);
            c.Set(10, (int)MathF.Round(a + ((b - a) * 8 / 54f)), StreetPalette.Iron.Deep);
            c.Set(48, (int)MathF.Round(a + ((b - a) * 46 / 54f)), StreetPalette.Iron.Deep);
        }

        StreetPaint.Stroke(c, 9, gy - 3, 50, 9, 4, dark);
        c.Rect(12, gy - 6, 1, 1, StreetPalette.Steel.Glint);
        c.Rect(40, 14, 1, 1, StreetPalette.Steel.Glint);
        int[] spikes = [14, 28, 41];
        foreach (int sx in spikes)
        {
            int lean = random.RandiRange(-2, 3);
            List<Vector2I> tip = [new(sx - 2, 12), new(sx + 2, 12), new(sx + 1 + lean, 1), new(sx + lean, 0)];
            c.Polygon(tip, wood.Light);
            c.Rect(sx + 1, 3, 1, 9, wood.Mid);
            c.Rect(sx + 1, 4, 1, 8, wood.Dark);
            c.Set(sx + lean, 1, StreetPalette.Wood.Glint);
        }

        StreetPaint.Blotch(c, 30, 18, 6, 2, StreetPalette.Leaf.Dark, random, 1.2f);
        c.Rect(2, gy, 56, 1, dark.Deep);
        c.Outline(StreetPalette.Outline);
    }

    public static void Sandbags(PixelCanvas c, RandomNumberGenerator random)
    {
        int gy = c.Height - 2;
        StreetRamp bag = StreetRamp.Hex(0x8a7a58);
        StreetRamp bagAlt = StreetRamp.Hex(0x7a7a60);
        for (int i = 0; i < 3; i++)
        {
            int x = 14 + (i * 14) + random.RandiRange(-2, 2);
            StreetPaint.Stroke(c, x, 9, x + random.RandiRange(-3, 3), 0, 1, StreetPalette.Iron);
            StreetPaint.Stroke(c, x, 14, x + random.RandiRange(-1, 1), 8, 2, StreetPalette.Iron);
            c.Set(x, 0, StreetPalette.Rust.Light);
        }

        int[] rowY = [gy - 7, gy - 14, gy - 21];
        for (int row = 0; row < 3; row++)
        {
            int count = 5 - row;
            int offset = 3 + (row * 5);
            for (int i = 0; i < count; i++)
            {
                int x = offset + (i * 10) + random.RandiRange(-1, 0);
                int y = rowY[row] + random.RandiRange(-1, 0);
                StreetRamp tone = random.Randf() < 0.3f ? bagAlt : bag;
                Bag(c, x, y, 11, 8, tone, random);
            }
        }

        c.Ellipse(1, gy - 2, 12, 3, bag.Dark);
        c.Ellipse(45, gy - 2, 10, 3, bag.Dark);
        c.Rect(46, gy - 2, 4, 1, bag.Mid);
        c.Rect(3, gy - 2, 4, 1, bag.Mid);
        c.Outline(StreetPalette.Outline);
    }

    public static void Cone(PixelCanvas c, RandomNumberGenerator random, int seed)
    {
        int gy = c.Height - 2;
        StreetRamp orange = StreetRamp.Hex(0xc8662a);
        StreetRamp white = StreetRamp.Hex(0xc8c4b8);
        StreetPaint.Slab(c, 1, gy - 2, 10, 3, StreetPalette.Rubber);
        for (int y = 1; y <= gy - 3; y++)
        {
            int hw = 1 + ((y - 1) * 4 / (gy - 4));
            int left = 6 - hw;
            int width = hw * 2;
            bool stripe = (y >= 5 && y <= 6) || (y >= 9 && y <= 10);
            StreetRamp tone = stripe ? white : orange;
            for (int i = 0; i < width; i++)
            {
                float t = (i + 0.5f) / width;
                c.Put(left + i, y, t < 0.3f ? tone.Light : t < 0.65f ? tone.Mid : tone.Dark);
            }
        }

        c.Rect(5, 0, 2, 1, orange.Dark);
        if (seed % 2 == 0)
        {
            c.Set(5, 8, orange.Deep);
            c.Set(7, 11, orange.Deep);
            c.Set(4, 12, StreetPalette.Soot);
        }

        c.Rect(3, gy - 2, 1, 1, StreetPalette.Rubber.Light);
        c.Outline(StreetPalette.Outline);
    }

    public static void Debris(PixelCanvas c, RandomNumberGenerator random)
    {
        int gy = c.Height - 2;
        c.Ellipse(2, gy - 4, 32, 6, Color.FromHtml("3a3640"));
        List<(int X, int Y, int Kind)> pieces = [];
        for (int i = 0; i < 16; i++)
        {
            float t = random.Randf() + random.Randf() - 1f;
            int x = 18 + (int)(t * 14f);
            int ceiling = (int)(gy - 2 - (7 * (1f - (Math.Abs(x - 18) / 17f))));
            int y = random.RandiRange(Math.Max(1, ceiling), gy - 2);
            pieces.Add((x, y, random.RandiRange(0, 3)));
        }

        foreach ((int X, int Y, int Kind) p in pieces.OrderBy(p => p.Y))
        {
            switch (p.Kind)
            {
                case 0:
                    {
                        List<Vector2I> chunk = [new(p.X - 3, p.Y + 1), new(p.X - 2, p.Y - 2), new(p.X + 2, p.Y - 3), new(p.X + 4, p.Y), new(p.X + 2, p.Y + 2)];
                        c.Polygon(chunk, StreetPalette.Concrete.Mid);
                        c.Rect(p.X - 2, p.Y - 2, 3, 1, StreetPalette.Concrete.Light);
                        c.Rect(p.X + 1, p.Y + 1, 2, 1, StreetPalette.Concrete.Dark);
                        break;
                    }

                case 1:
                    StreetPaint.Slab(c, p.X - 2, p.Y - 1, 6, 3, StreetPalette.Brick);
                    c.Set(p.X + 1, p.Y, StreetPalette.Brick.Dark);
                    break;
                case 2:
                    StreetPaint.Stroke(c, p.X - 5, p.Y + random.RandiRange(-1, 1), p.X + 5, p.Y - random.RandiRange(1, 4), 2, StreetPalette.WoodGrey);
                    break;
                default:
                    c.Rect(p.X - 1, p.Y - 1, 4, 2, StreetPalette.Hex(0x9a9488));
                    c.Set(p.X, p.Y - 1, StreetPalette.Hex(0xc8c0b0));
                    c.Set(p.X + 3, p.Y, StreetPalette.Hex(0x56503e));
                    break;
            }
        }

        StreetPaint.Stroke(c, 24, gy - 2, 30, 1, 1, StreetPalette.Rust);
        c.Set(30, 1, StreetPalette.Rust.Light);
        c.Outline(StreetPalette.Outline);
    }

    public static void Fence(PixelCanvas c, RandomNumberGenerator random)
    {
        int gy = c.Height - 2;
        StreetRamp steel = StreetPalette.Steel;
        int[] posts = [2, 22, 42];
        foreach (int px in posts)
        {
            StreetPaint.Cyl(c, px, 2, 3, gy - 2, steel);
            StreetPaint.Slab(c, px - 1, gy - 2, 5, 3, StreetPalette.Concrete);
            c.Rect(px, 1, 3, 1, steel.Glint);
        }

        StreetPaint.HCyl(c, 2, 2, 43, 2, steel);
        StreetPaint.HCyl(c, 2, gy - 3, 43, 2, steel);
        c.Outline(StreetPalette.Outline);
        Color a = Color.FromHtml("7a8294");
        Color b = Color.FromHtml("4a4e60");
        bool ripped = random.Randf() < 0.9f;
        int holeX = random.RandiRange(26, 34);
        for (int y = 4; y < gy - 3; y++)
        {
            for (int x = 5; x < 42; x++)
            {
                if (c.Get(x, y).A > 0.1f || (x >= 22 && x <= 24))
                {
                    continue;
                }

                if (ripped && Math.Pow((x - holeX) / 6.0, 2) + Math.Pow((y - 20) / 9.0, 2) < 1.0 + ((random.Randf() - 0.5f) * 0.4))
                {
                    continue;
                }

                int s = (x + y) & 3;
                int d = (x - y + 64) & 3;
                if (s == 0)
                {
                    c.Put(x, y, a);
                }
                else if (d == 0)
                {
                    c.Put(x, y, b);
                }
            }
        }

        for (int i = 0; i < 4; i++)
        {
            int x = holeX - 6 + (i * 4);
            int len = random.RandiRange(3, 7);
            for (int s = 0; s < len; s++)
            {
                c.Put(x + (s / 3), 14 + s + (i % 2), a);
            }
        }

        for (int i = 0; i < 9; i++)
        {
            int x = random.RandiRange(5, 41);
            c.Put(x, gy, StreetPalette.Leaf.Mid);
            c.Put(x, gy - 1, StreetPalette.Leaf.Light);
        }
    }

    public static void Crates(PixelCanvas c, RandomNumberGenerator random)
    {
        int gy = c.Height - 2;
        Crate(c, 2, gy - 13, 18, 14, 0, random);
        Crate(c, 20, gy - 13, 18, 14, 1, random);
        Crate(c, 9, gy - 26, 18, 13, 2, random);
        StreetPaint.Stroke(c, 30, gy - 14, 36, gy - 22, 2, StreetPalette.WoodGrey);
        c.Set(35, gy - 22, StreetPalette.WoodGrey.Light);
        c.Rect(1, gy - 1, 36, 2, StreetPalette.WoodDark.Deep);
        c.Outline(StreetPalette.Outline);
    }

    private static void Crate(PixelCanvas c, int x, int y, int w, int h, int style, RandomNumberGenerator random)
    {
        StreetRamp wood = style == 1 ? StreetRamp.Hex(0x6a4c34) : style == 2 ? StreetRamp.Hex(0x80663e) : StreetPalette.Wood;
        StreetPaint.Slab(c, x, y, w, h, wood);
        c.Rect(x + 2, y + 2, w - 4, h - 4, wood.Dark);
        for (int py = y + 4; py < y + h - 2; py += 4)
        {
            c.Rect(x + 2, py, w - 4, 1, wood.Deep);
        }

        StreetPaint.Stroke(c, x + 2, y + 2, x + w - 3, y + h - 3, 2, wood);
        StreetPaint.Stroke(c, x + w - 3, y + 2, x + 2, y + h - 3, 2, wood);
        c.Rect(x + 2, y + 2, 1, h - 4, wood.Mid);
        c.Rect(x + w - 3, y + 2, 1, h - 4, wood.Mid);
        c.Rect(x + 2, y + h - 3, w - 4, 1, wood.Dark);
        c.Rect(x + 2, y + 2, w - 4, 1, wood.Light);
        c.Set(x + 1, y + 1, StreetPalette.Steel.Glint);
        c.Set(x + w - 2, y + 1, StreetPalette.Steel.Glint);
        c.Set(x + 1, y + h - 2, StreetPalette.Steel.Mid);
        c.Set(x + w - 2, y + h - 2, StreetPalette.Steel.Mid);
        if (style == 0)
        {
            c.Rect(x + 6, y + 5, 6, 1, Color.FromHtml("a8a090"));
            c.Rect(x + 6, y + 7, 4, 1, Color.FromHtml("a8a090"));
        }

        if (style == 1)
        {
            c.Rect(x + w - 6, y + h - 6, 4, 3, StreetPalette.Hex(0x8a3a30));
        }

        StreetPaint.Blotch(c, x + random.RandiRange(2, w - 3), y + h - 2, 3, 1, StreetPalette.Leaf.Dark, random, 0.8f);
    }

    private static void Bag(PixelCanvas c, int x, int y, int w, int h, StreetRamp tone, RandomNumberGenerator random)
    {
        c.Rect(x + 1, y, w - 2, h, tone.Mid);
        c.Rect(x, y + 1, w, h - 2, tone.Mid);
        c.Rect(x + 2, y, w - 4, 1, tone.Light);
        c.Rect(x + 1, y + 1, 1, 1, tone.Light);
        c.Rect(x, y + 2, 1, h - 4, tone.Light);
        c.Rect(x + 2, y + h - 1, w - 4, 1, tone.Dark);
        c.Rect(x + w - 1, y + 2, 1, h - 4, tone.Dark);
        c.Rect(x + w - 2, y + h - 2, 1, 1, tone.Dark);
        c.Rect(x + 2, y + h - 2, w - 4, 1, tone.Dark);
        int fold = random.RandiRange(3, w - 4);
        c.Rect(fold, y + 2, 1, h - 4, tone.Dark);
        c.Rect(fold + 1, y + 2, 1, 2, tone.Light);
        c.Rect(x + 3, y + 1, w - 6, 1, tone.Glint);
        c.Set(x + w - 3, y + 3, tone.Dark);
        for (int i = 0; i < 4; i++)
        {
            c.Set(random.RandiRange(x + 2, x + w - 3), random.RandiRange(y + 2, y + h - 3), random.Randf() < 0.5f ? tone.Light : tone.Dark);
        }
    }
}
