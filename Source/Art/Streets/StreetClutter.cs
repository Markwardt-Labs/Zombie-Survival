namespace Markwardt.ZombieSurvival;

/// <summary>Small outdoor props: signs, bikes, carts, bags, barrels and flat ground decals.</summary>
internal static class StreetClutter
{
    public static void BenchWood(PixelCanvas c, RandomNumberGenerator random)
    {
        int gy = c.Height - 2;
        StreetRamp wood = StreetPalette.Wood;
        StreetPaint.Slab(c, 4, 12, 4, gy - 11, StreetPalette.IronDark);
        StreetPaint.Slab(c, 44, 12, 4, gy - 11, StreetPalette.IronDark);
        for (int i = 0; i < 3; i++)
        {
            StreetPaint.Slab(c, 2, 4 + (i * 4), 48, 3, i == 1 && random.Randf() < 0.5f ? StreetPalette.WoodGrey : wood);
        }

        for (int i = 0; i < 3; i++)
        {
            StreetPaint.Slab(c, 0, 17 + (i * 3), 52, 3, StreetRamp.Of(wood.Mid.Mixed(wood.Dark, random.Randf() * 0.4f)));
        }

        StreetPaint.Slab(c, 0, 15, 4, 3, StreetPalette.IronDark);
        StreetPaint.Slab(c, 48, 15, 4, 3, StreetPalette.IronDark);
        c.Rect(20, 5, 3, 1, StreetPalette.Soot);
        c.Outline(StreetPalette.Outline);
    }

    public static void StreetVending(PixelCanvas c, RandomNumberGenerator random, int seed)
    {
        int gy = c.Height - 2;
        StreetRamp body = seed % 2 == 0 ? StreetRamp.Hex(0x9a3a34) : StreetRamp.Hex(0x3a5a8a);
        StreetPaint.Slab(c, 2, 2, 26, gy - 1, body);
        c.Rect(5, 5, 14, 30, StreetPalette.Soot);
        for (int row = 0; row < 4; row++)
        {
            for (int i = 0; i < 3; i++)
            {
                c.Rect(6 + (i * 4), 7 + (row * 7), 3, 5, StreetPalette.Hex(new[] { 0xd8c040, 0xc84a3a, 0x58a868, 0xe0e0d0 }[random.RandiRange(0, 3)]));
            }
        }

        c.Rect(21, 6, 5, 14, StreetPalette.Iron.Mid);
        c.Rect(22, 8, 3, 2, StreetPalette.Steel.Glint);
        c.Rect(22, 12, 3, 2, StreetPalette.Steel.Glint);
        StreetPaint.Slab(c, 6, 38, 18, 8, StreetPalette.IronDark);
        c.Rect(8, 41, 14, 3, StreetPalette.Soot);
        c.Rect(4, 49, 22, 2, body.Deep);
        c.Line(8, 7, 12, 30, StreetPalette.Glass.Light.WithAlpha(0.5f), 1);
        StreetPaint.Blotch(c, 18, 44, 4, 3, StreetPalette.Rust.Dark, random, 1f);
        c.Outline(StreetPalette.Outline);
    }

    public static void BikeRack(PixelCanvas c, RandomNumberGenerator random)
    {
        int gy = c.Height - 2;
        for (int i = 0; i < 4; i++)
        {
            int x = 3 + (i * 10);
            c.Line(x, gy, x, 7, StreetPalette.Steel.Mid, 2);
            c.Line(x, 7, x + 5, 4, StreetPalette.Steel.Mid, 2);
            c.Line(x + 5, 4, x + 9, 7, StreetPalette.Steel.Mid, 2);
            c.Line(x + 9, 7, x + 9, gy, StreetPalette.Steel.Dark, 2);
            c.Set(x + 5, 3, StreetPalette.Steel.Glint);
        }

        StreetPaint.Slab(c, 1, gy, 38, 1, StreetPalette.IronDark);
        c.Rect(random.RandiRange(4, 30), 8, 2, 2, StreetPalette.Rust.Mid);
        c.Outline(StreetPalette.Outline);
    }

    public static void Bicycle(PixelCanvas c, RandomNumberGenerator random, int seed)
    {
        int gy = c.Height - 2;
        Color frame = StreetPalette.CarPaints[seed % StreetPalette.CarPaints.Length];
        foreach (int cx in new[] { 8, 27 })
        {
            Ring(c, cx - 7, gy - 13, 14, 14, StreetPalette.Rubber.Mid);
            c.Line(cx - 5, gy - 6, cx + 5, gy - 6, StreetPalette.Steel.Dark, 1);
            c.Line(cx, gy - 11, cx, gy - 1, StreetPalette.Steel.Dark, 1);
            c.Set(cx, gy - 6, StreetPalette.Steel.Glint);
        }

        c.Line(8, gy - 6, 16, gy - 14, frame, 2);
        c.Line(16, gy - 14, 27, gy - 6, frame.Shadowed(0.2f), 2);
        c.Line(8, gy - 6, 18, gy - 6, frame.Shadowed(0.2f), 2);
        c.Line(16, gy - 14, 18, gy - 6, frame, 1);
        c.Line(26, gy - 17, 27, gy - 6, StreetPalette.Steel.Mid, 1);
        c.Line(23, gy - 17, 28, gy - 18, StreetPalette.Iron.Mid, 2);
        c.Rect(13, gy - 17, 7, 2, StreetPalette.Rubber.Dark);
        StreetPaint.Blotch(c, 14, gy - 12, 2, 2, StreetPalette.Rust.Mid, random, 1f);
        c.Outline(StreetPalette.Outline);
    }

    public static void BikeWreck(PixelCanvas c, RandomNumberGenerator random, int seed)
    {
        int gy = c.Height - 2;
        Color frame = StreetPalette.CarPaints[(seed + 3) % StreetPalette.CarPaints.Length];
        Ring(c, 1, gy - 9, 12, 9, StreetPalette.Rubber.Mid);
        c.Line(4, gy - 5, 10, gy - 3, StreetPalette.Steel.Dark, 1);
        c.Line(8, gy - 5, 22, gy - 3, frame.Shadowed(0.2f), 2);
        c.Line(14, gy - 9, 24, gy - 4, frame, 2);
        c.Line(22, gy - 3, 31, gy - 2, StreetPalette.Iron.Mid, 2);
        c.Line(24, gy - 2, 32, gy - 8, StreetPalette.Steel.Mid, 1);
        Ring(c, 24, gy - 7, 9, 6, StreetPalette.Rubber.Dark);
        c.Rect(13, gy - 11, 6, 2, StreetPalette.Rubber.Dark);
        StreetPaint.Blotch(c, 18, gy - 4, 3, 2, StreetPalette.Rust.Mid, random, 1f);
        c.Outline(StreetPalette.Outline);
    }

    public static void StreetCart(PixelCanvas c, RandomNumberGenerator random)
    {
        int gy = c.Height - 2;
        c.Line(3, 8, 7, gy - 6, StreetPalette.Steel.Mid, 1);
        c.Polygon([new Vector2I(6, 8), new Vector2I(27, 8), new Vector2I(23, gy - 7), new Vector2I(9, gy - 7)], StreetPalette.Steel.Dark.WithAlpha(0.8f));
        for (int x = 8; x < 26; x += 3)
        {
            c.Line(x, 9, x - 1, gy - 8, StreetPalette.Steel.Mid, 1);
        }

        for (int y = 11; y < gy - 8; y += 4)
        {
            c.Line(7, y, 26, y, StreetPalette.Steel.Light, 1);
        }

        c.Rect(5, 8, 23, 2, StreetPalette.Steel.Light);
        c.Rect(11, 3, 3, 4, StreetPalette.Hex(0x7a6a4a));
        c.Rect(19, 4, 4, 4, StreetPalette.Hex(0xa89868));
        c.Line(5, 8, 2, 4, StreetPalette.Steel.Glint, 1);
        c.Ellipse(8, gy - 5, 5, 5, StreetPalette.Rubber.Mid);
        c.Ellipse(20, gy - 5, 5, 5, StreetPalette.Rubber.Mid);
        StreetPaint.Blotch(c, 16, 14, 3, 2, StreetPalette.Rust.Mid, random, 1f);
        c.Outline(StreetPalette.Outline);
    }

    public static void Scooter(PixelCanvas c, RandomNumberGenerator random, int seed)
    {
        int gy = c.Height - 2;
        Color deck = StreetPalette.CarPaints[(seed + 1) % StreetPalette.CarPaints.Length];
        c.Ellipse(1, gy - 6, 6, 6, StreetPalette.Rubber.Mid);
        c.Ellipse(19, gy - 6, 6, 6, StreetPalette.Rubber.Mid);
        c.Rect(3, gy - 8, 18, 3, deck);
        c.Rect(3, gy - 8, 18, 1, deck.Highlighted(0.3f));
        c.Line(21, gy - 8, 22, 3, StreetPalette.Steel.Mid, 2);
        c.Line(18, 3, 25, 3, StreetPalette.Rubber.Mid, 2);
        c.Set(22, 2, StreetPalette.Steel.Glint);
        StreetPaint.Blotch(c, 12, gy - 7, 2, 1, StreetPalette.Rust.Mid, random, 1f);
        c.Outline(StreetPalette.Outline);
    }

    public static void StreetSign(PixelCanvas c, RandomNumberGenerator random, int seed)
    {
        int gy = c.Height - 2;
        StreetPaint.Cyl(c, 6, 4, 3, gy - 3, StreetPalette.Steel);
        StreetRamp plate = seed % 2 == 0 ? StreetRamp.Hex(0x2f6a4a) : StreetRamp.Hex(0x2f4a8a);
        StreetPaint.Slab(c, 1, 3, 14, 7, plate);
        c.Rect(3, 5, 10, 1, StreetPalette.Hex(0xe0e0d0));
        c.Rect(3, 7, 7, 1, StreetPalette.Hex(0xe0e0d0));
        StreetPaint.Slab(c, 2, 14, 12, 6, StreetRamp.Hex(0x2f6a4a));
        c.Rect(4, 16, 8, 1, StreetPalette.Hex(0xe0e0d0));
        c.Rect(4, 18, 5, 1, StreetPalette.Hex(0xe0e0d0));
        StreetPaint.Slab(c, 3, 24, 10, 10, StreetRamp.Hex(0xc8a030));
        c.Rect(7, 26, 2, 4, StreetPalette.Soot);
        c.Set(7, 31, StreetPalette.Soot);
        StreetPaint.Blotch(c, 8, 8, 3, 2, StreetPalette.Rust.Mid, random, 1f);
        StreetPaint.Slab(c, 4, gy - 1, 7, 2, StreetPalette.IronDark);
        c.Outline(StreetPalette.Outline);
    }

    public static void ParkingMeter(PixelCanvas c, RandomNumberGenerator random)
    {
        int gy = c.Height - 2;
        StreetPaint.Cyl(c, 3, 12, 3, gy - 11, StreetPalette.Steel);
        StreetPaint.Slab(c, 1, 3, 7, 10, StreetPalette.IronDark);
        c.Rect(2, 4, 5, 4, StreetPalette.Hex(0x8a9a8a));
        c.Rect(3, 5, 3, 1, StreetPalette.Soot);
        c.Rect(3, 9, 3, 2, StreetPalette.Steel.Glint);
        c.Rect(2, 2, 5, 2, StreetPalette.Iron.Light);
        StreetPaint.Blotch(c, 4, 14, 1, 3, StreetPalette.Rust.Mid, random, 1f);
        c.Outline(StreetPalette.Outline);
    }

    public static void FlowerPots(PixelCanvas c, RandomNumberGenerator random)
    {
        int gy = c.Height - 2;
        for (int i = 0; i < 3; i++)
        {
            int x = 1 + (i * 10);
            StreetRamp clay = StreetRamp.Hex(i == 1 ? 0x7a6a62 : 0x9a5a3a);
            int h = 8 + ((i + 1) % 2) * 2;
            StreetPaint.Slab(c, x, gy - h, 9, h + 1, clay);
            c.Rect(x - 1, gy - h, 11, 2, clay.Light);
            bool alive = random.Randf() < 0.5f;
            StreetRamp leaf = alive ? StreetPalette.Leaf : StreetPalette.BarkDead;
            StreetPaint.Puff(c, x + 4, gy - h - 4, 5, 4, leaf);
            if (alive)
            {
                c.Set(x + 2, gy - h - 6, StreetPalette.Hex(0xe0507a));
                c.Set(x + 6, gy - h - 5, StreetPalette.Hex(0xe0c040));
            }
        }

        c.Outline(StreetPalette.Outline);
    }

    public static void AwningTable(PixelCanvas c, RandomNumberGenerator random, int seed)
    {
        int gy = c.Height - 2;
        StreetRamp top = seed % 2 == 0 ? StreetRamp.Hex(0xa83a3a) : StreetRamp.Hex(0xc8c0a0);
        StreetPaint.Cyl(c, 27, 8, 3, gy - 7, StreetPalette.Steel);
        c.Polygon([new Vector2I(28, 1), new Vector2I(54, 14), new Vector2I(2, 14)], top.Mid);
        c.Polygon([new Vector2I(28, 1), new Vector2I(28, 14), new Vector2I(2, 14)], top.Light);
        for (int i = 0; i < 4; i++)
        {
            c.Line(28, 1, 6 + (i * 14), 14, top.Dark, 1);
        }

        c.Rect(2, 14, 52, 1, top.Deep);
        StreetPaint.Slab(c, 10, 28, 36, 4, StreetPalette.IronDark);
        StreetPaint.Cyl(c, 14, 32, 2, gy - 31, StreetPalette.Iron);
        StreetPaint.Cyl(c, 40, 32, 2, gy - 31, StreetPalette.Iron);
        c.Rect(18, 25, 4, 3, StreetPalette.Hex(0xd8d0b8));
        c.Rect(30, 26, 3, 2, StreetPalette.Hex(0xc07a38));
        StreetPaint.Blotch(c, 22, 30, 5, 1, StreetPalette.Rust.Dark, random, 1f);
        c.Outline(StreetPalette.Outline);
    }

    public static void BarrelsStreet(PixelCanvas c, RandomNumberGenerator random)
    {
        int gy = c.Height - 2;
        StreetRamp[] colors = [StreetRamp.Hex(0x3a5f8a), StreetRamp.Hex(0x8a3a2c), StreetRamp.Hex(0x5a6a3a)];
        for (int i = 0; i < 2; i++)
        {
            int x = 2 + (i * 14);
            int top = i == 0 ? 3 : 7;
            StreetRamp barrel = colors[random.RandiRange(0, 2)];
            StreetPaint.Cyl(c, x, top, 13, gy - top + 1, barrel);
            c.Ellipse(x, top - 2, 13, 5, barrel.Dark);
            c.Ellipse(x + 2, top - 1, 9, 3, barrel.Light);
            c.Rect(x, top + 6, 13, 1, barrel.Deep);
            c.Rect(x, gy - 8, 13, 1, barrel.Deep);
            StreetPaint.Blotch(c, x + 6, gy - 5, 3, 3, StreetPalette.Rust.Mid, random, 1f);
        }

        c.Rect(21, 1, 4, 4, StreetPalette.Hex(0xd8c040));
        c.Outline(StreetPalette.Outline);
    }

    public static void TirePile(PixelCanvas c, RandomNumberGenerator random)
    {
        int gy = c.Height - 2;
        int[] xs = [1, 11, 21, 6, 16];
        int[] ys = [gy - 9, gy - 9, gy - 9, gy - 17, gy - 17];
        for (int i = 0; i < 5; i++)
        {
            c.Ellipse(xs[i], ys[i], 12, 10, StreetPalette.Rubber.Mid);
            c.Ellipse(xs[i] + 3, ys[i] + 3, 6, 4, StreetPalette.Soot);
            c.Rect(xs[i] + 2, ys[i] + 1, 6, 1, StreetPalette.Rubber.Light);
        }

        c.Rect(random.RandiRange(4, 22), gy - 3, 3, 1, StreetPalette.Rubber.Glint);
        c.Outline(StreetPalette.Outline);
    }

    public static void PalletsStreet(PixelCanvas c, RandomNumberGenerator random)
    {
        int gy = c.Height - 2;
        for (int level = 0; level < 2; level++)
        {
            int y = 2 + (level * 9);
            int shift = level * 3;
            StreetPaint.Slab(c, 2 + shift, y, 42, 3, StreetPalette.Wood);
            for (int i = 0; i < 3; i++)
            {
                StreetPaint.Slab(c, 4 + shift + (i * 17), y + 3, 6, 5, StreetPalette.WoodDark);
            }

            StreetPaint.Slab(c, 2 + shift, y + 8, 42, 2, StreetPalette.WoodGrey);
            c.Rect(8 + shift, y + 1, 1, 1, StreetPalette.Steel.Mid);
        }

        StreetPaint.Slab(c, 2, gy - 3, 42, 3, StreetPalette.Wood);
        StreetPaint.Blotch(c, 20, 6, 4, 1, StreetPalette.WoodDark.Dark, random, 1f);
        c.Outline(StreetPalette.Outline);
    }

    public static void TrashBags(PixelCanvas c, RandomNumberGenerator random)
    {
        int gy = c.Height - 2;
        for (int i = 0; i < 3; i++)
        {
            int x = 1 + (i * 8);
            int y = gy - 10 + ((i % 2) * 1);
            StreetRamp bag = StreetRamp.Hex(i == 1 ? 0x3a4a3a : 0x2a2a34);
            c.Ellipse(x, y, 11, 10, bag.Mid);
            c.Ellipse(x + 1, y + 1, 6, 5, bag.Light);
            c.Rect(x + 4, y - 2, 3, 3, bag.Mid);
            c.Set(x + 3, y - 3, bag.Dark);
            c.Set(x + 8, y - 3, bag.Dark);
            c.Rect(x + 2, y + 2, 2, 1, bag.Glint);
        }

        c.Rect(random.RandiRange(2, 22), gy - 1, 4, 1, StreetPalette.Hex(0xc8c0a8));
        c.Outline(StreetPalette.Outline);
    }

    public static void TrashHeap(PixelCanvas c, RandomNumberGenerator random)
    {
        int gy = c.Height - 2;
        c.Polygon([new Vector2I(2, gy), new Vector2I(8, gy - 12), new Vector2I(20, gy - 20), new Vector2I(36, gy - 22), new Vector2I(48, gy - 12), new Vector2I(54, gy)], StreetPalette.Hex(0x4a4650));
        for (int i = 0; i < 22; i++)
        {
            Color junk = StreetPalette.Hex(new[] { 0x2a2a34, 0xc8c0a8, 0x8a7a5e, 0x6a7a6a, 0xa8483a, 0x4a5a7a }[random.RandiRange(0, 5)]);
            int x = random.RandiRange(6, 48);
            int y = random.RandiRange(gy - 20, gy - 2);
            c.Rect(x, y, random.RandiRange(2, 5), random.RandiRange(2, 4), junk);
        }

        c.Ellipse(14, gy - 14, 12, 10, StreetPalette.Soot);
        c.Ellipse(16, gy - 13, 6, 4, StreetPalette.Hex(0x2a2a34).Highlighted(0.3f));
        c.Ellipse(30, gy - 20, 13, 11, StreetPalette.Hex(0x34303c));
        c.Line(8, gy - 3, 46, gy - 5, StreetPalette.Soot, 1);
        c.Outline(StreetPalette.Outline);
    }

    public static void Puddle(PixelCanvas c, RandomNumberGenerator random)
    {
        Color water = StreetPalette.Glass.Dark;
        c.Ellipse(0, 1, 44, 8, water.WithAlpha(0.7f));
        c.Ellipse(4, 2, 34, 5, StreetPalette.Glass.Mid.WithAlpha(0.7f));
        c.Rect(10, 3, 12, 1, StreetPalette.Glass.Glint.WithAlpha(0.6f));
        c.Rect(26, 5, 6, 1, StreetPalette.Glass.Light.WithAlpha(0.6f));
        c.Set(random.RandiRange(6, 38), 6, StreetPalette.Glass.Glint.WithAlpha(0.6f));
    }

    public static void Manhole(PixelCanvas c, RandomNumberGenerator random)
    {
        c.Ellipse(0, 0, 30, 12, StreetPalette.IronDark.Deep);
        c.Ellipse(1, 1, 28, 10, StreetPalette.Iron.Dark);
        c.Ellipse(3, 2, 24, 8, StreetPalette.Iron.Mid);
        for (int x = 7; x < 24; x += 4)
        {
            c.Line(x, 2, x - 2, 9, StreetPalette.IronDark.Mid, 1);
        }

        c.Rect(8, 3, 12, 1, StreetPalette.Iron.Light);
        c.Set(random.RandiRange(8, 22), 6, StreetPalette.Rust.Mid);
    }

    public static void BloodPool(PixelCanvas c, RandomNumberGenerator random)
    {
        c.Ellipse(8, 1, 22, 8, StreetPalette.Blood.WithAlpha(0.82f));
        c.Ellipse(0, 4, 12, 4, StreetPalette.Blood.WithAlpha(0.7f));
        c.Ellipse(28, 3, 8, 4, StreetPalette.Blood.WithAlpha(0.7f));
        c.Ellipse(14, 2, 10, 4, StreetPalette.Blood.Highlighted(0.15f).WithAlpha(0.8f));
        for (int i = 0; i < 6; i++)
        {
            c.Set(random.RandiRange(0, 35), random.RandiRange(0, 9), StreetPalette.Blood.WithAlpha(0.8f));
        }
    }

    public static void SkidMarks(PixelCanvas c, RandomNumberGenerator random)
    {
        Color mark = StreetPalette.Soot.WithAlpha(0.55f);
        c.Line(0, 5, 59, 3, mark, 1);
        c.Line(0, 7, 59, 5, mark, 1);
        c.Line(20, 6, 40, 4, StreetPalette.Soot.WithAlpha(0.3f), 2);
        for (int i = 0; i < 5; i++)
        {
            c.Set(random.RandiRange(2, 56), random.RandiRange(2, 7), StreetPalette.Soot.WithAlpha(0.4f));
        }
    }

    public static void BoxesStreet(PixelCanvas c, RandomNumberGenerator random)
    {
        int gy = c.Height - 2;
        StreetRamp card = StreetRamp.Hex(0x9a7a4c);
        StreetPaint.Slab(c, 2, gy - 11, 16, 12, card);
        c.Rect(3, gy - 6, 14, 1, card.Deep);
        c.Rect(7, gy - 11, 4, 12, StreetPalette.Hex(0xc8b890));
        StreetPaint.Slab(c, 18, gy - 8, 14, 9, StreetRamp.Of(card.Mid.Shadowed(0.08f)));
        c.Rect(23, gy - 8, 3, 9, StreetPalette.Hex(0xc8b890));
        StreetPaint.Slab(c, 8, gy - 20, 12, 9, StreetRamp.Of(card.Mid.Highlighted(0.05f)));
        c.Rect(12, gy - 20, 3, 9, StreetPalette.Hex(0xc8b890));
        c.Line(23, gy - 8, 28, gy - 11, card.Dark, 1);
        StreetPaint.Blotch(c, 8, gy - 4, 4, 2, StreetPalette.WoodDark.Dark, random, 1f);
        c.Outline(StreetPalette.Outline);
    }

    public static void SuitcaseStreet(PixelCanvas c, RandomNumberGenerator random, int seed)
    {
        int gy = c.Height - 2;
        StreetRamp shell = StreetRamp.Of(StreetPalette.CarPaints[seed % StreetPalette.CarPaints.Length]);
        StreetPaint.Slab(c, 2, 3, 18, gy - 3, shell);
        c.Rect(3, 8, 16, 1, shell.Deep);
        c.Rect(8, 0, 6, 4, StreetPalette.Iron.Mid);
        c.Rect(9, 1, 4, 2, StreetPalette.Soot);
        c.Rect(5, 6, 2, 3, StreetPalette.Hex(0xc8a030));
        c.Rect(15, 6, 2, 3, StreetPalette.Hex(0xc8a030));
        c.Rect(11, 11, 4, 3, StreetPalette.Hex(0xc8c0a0));
        StreetPaint.Blotch(c, 12, 8, 4, 2, shell.Deep, random, 1f);
        c.Outline(StreetPalette.Outline);
    }

    public static void Stroller(PixelCanvas c, RandomNumberGenerator random, int seed)
    {
        int gy = c.Height - 2;
        StreetRamp fabric = StreetRamp.Of(StreetPalette.CarPaints[(seed + 2) % StreetPalette.CarPaints.Length]);
        c.Polygon([new Vector2I(4, 6), new Vector2I(16, 4), new Vector2I(19, 15), new Vector2I(4, 17)], fabric.Mid);
        c.Polygon([new Vector2I(4, 6), new Vector2I(14, 5), new Vector2I(14, 12), new Vector2I(5, 13)], fabric.Dark);
        c.Rect(5, 17, 15, 2, StreetPalette.Iron.Mid);
        c.Line(16, 6, 22, 1, StreetPalette.Steel.Mid, 1);
        c.Rect(21, 1, 3, 1, StreetPalette.Rubber.Mid);
        c.Ellipse(2, gy - 6, 7, 7, StreetPalette.Rubber.Mid);
        c.Ellipse(15, gy - 5, 6, 6, StreetPalette.Rubber.Mid);
        c.Line(6, 19, 4, gy - 3, StreetPalette.Steel.Dark, 1);
        c.Line(18, 19, 18, gy - 3, StreetPalette.Steel.Dark, 1);
        StreetPaint.Blotch(c, 10, 11, 3, 2, StreetPalette.Blood, random, 1f);
        c.Outline(StreetPalette.Outline);
    }

    public static void LadderStreet(PixelCanvas c, RandomNumberGenerator random)
    {
        int gy = c.Height - 2;
        StreetPaint.Stroke(c, 4, 2, 2, gy, 2, StreetPalette.Wood);
        StreetPaint.Stroke(c, 15, 2, 17, gy, 2, StreetPalette.WoodDark);
        for (int y = 8; y < gy - 2; y += 7)
        {
            c.Line(4, y, 16, y, StreetPalette.WoodGrey.Mid, 2);
            c.Set(5, y - 1, StreetPalette.Wood.Light);
        }

        StreetPaint.Blotch(c, 9, 20, 3, 4, StreetPalette.Hex(0xb8483a), random, 1f);
        c.Outline(StreetPalette.Outline);
    }

    public static void RoadSign(PixelCanvas c, RandomNumberGenerator random, int seed)
    {
        int gy = c.Height - 2;
        StreetPaint.Cyl(c, 14, 20, 3, gy - 19, StreetPalette.Steel);
        StreetRamp plate = seed % 2 == 0 ? StreetRamp.Hex(0xd8b030) : StreetRamp.Hex(0xc8c8c0);
        c.Polygon([new Vector2I(15, 1), new Vector2I(29, 12), new Vector2I(15, 23), new Vector2I(1, 12)], StreetPalette.Soot);
        c.Polygon([new Vector2I(15, 3), new Vector2I(27, 12), new Vector2I(15, 21), new Vector2I(3, 12)], plate.Mid);
        c.Polygon([new Vector2I(15, 3), new Vector2I(15, 21), new Vector2I(3, 12)], plate.Light);
        if (seed % 2 == 0)
        {
            c.Rect(14, 7, 2, 7, StreetPalette.Soot);
            c.Rect(14, 16, 2, 2, StreetPalette.Soot);
        }
        else
        {
            c.Line(8, 12, 22, 12, StreetPalette.RedLight, 3);
        }

        StreetPaint.Blotch(c, 20, 8, 3, 2, plate.Deep, random, 1f);
        StreetPaint.Slab(c, 11, gy - 1, 9, 2, StreetPalette.IronDark);
        c.Outline(StreetPalette.Outline);
    }

    public static void Bollard(PixelCanvas c, RandomNumberGenerator random)
    {
        int gy = c.Height - 2;
        StreetPaint.Cyl(c, 2, 2, 6, gy - 2, StreetPalette.Concrete);
        c.Ellipse(2, 0, 6, 4, StreetPalette.Concrete.Light);
        c.Rect(2, 6, 6, 2, StreetPalette.Hex(0xc8a030));
        c.Rect(2, 10, 6, 2, StreetPalette.Soot);
        StreetPaint.Blotch(c, 5, gy - 3, 2, 2, StreetPalette.Concrete.Deep, random, 1f);
        c.Outline(StreetPalette.Outline);
    }

    public static void Mattress(PixelCanvas c, RandomNumberGenerator random)
    {
        StreetRamp ticking = StreetRamp.Hex(0xb8b4a0);
        StreetPaint.Slab(c, 1, 2, 49, 9, ticking);
        c.Rect(3, 4, 45, 1, ticking.Dark);
        for (int x = 6; x < 46; x += 8)
        {
            c.Set(x, 6, ticking.Deep);
            c.Set(x, 8, ticking.Deep);
        }

        StreetPaint.Blotch(c, 20, 6, 8, 3, StreetPalette.WoodDark.Mid, random, 1f);
        StreetPaint.Blotch(c, 40, 7, 4, 2, StreetPalette.Blood, random, 1f);
        c.Outline(StreetPalette.Outline);
    }

    public static void UtilityBox(PixelCanvas c, RandomNumberGenerator random)
    {
        int gy = c.Height - 2;
        StreetRamp green = StreetRamp.Hex(0x4a6a58);
        StreetPaint.Slab(c, 2, 2, 20, gy - 1, green);
        c.Rect(4, 4, 16, 2, green.Dark);
        c.Rect(11, 8, 1, gy - 12, green.Deep);
        StreetPaint.Slab(c, 14, 14, 3, 5, StreetPalette.Steel);
        c.Rect(5, 10, 4, 3, StreetPalette.Hex(0xd8c040));
        c.Rect(6, 11, 2, 1, StreetPalette.Soot);
        StreetPaint.Slab(c, 0, gy - 2, 24, 3, StreetPalette.Concrete);
        StreetPaint.Blotch(c, 8, gy - 8, 3, 4, StreetPalette.Rust.Mid, random, 1f);
        c.Outline(StreetPalette.Outline);
    }

    public static void CableSpool(PixelCanvas c, RandomNumberGenerator random)
    {
        int gy = c.Height - 2;
        StreetPaint.Slab(c, 3, gy - 24, 3, 24, StreetPalette.Wood);
        StreetPaint.Slab(c, 24, gy - 24, 3, 24, StreetPalette.Wood);
        StreetPaint.HCyl(c, 6, gy - 20, 18, 16, StreetRamp.Hex(0x2a2a30));
        for (int y = gy - 19; y < gy - 5; y += 3)
        {
            c.Rect(7, y, 16, 1, StreetPalette.Soot);
        }

        c.Rect(7, gy - 18, 16, 1, StreetPalette.Rubber.Light);
        StreetPaint.Slab(c, 10, gy - 2, 10, 2, StreetPalette.WoodDark);
        c.Rect(0, gy - 3, 3, 2, StreetPalette.Rubber.Mid);
        c.Rect(27, gy - 3, 3, 2, StreetPalette.Rubber.Mid);
        StreetPaint.Blotch(c, 14, gy - 10, 3, 3, StreetPalette.Rust.Mid, random, 1f);
        c.Outline(StreetPalette.Outline);
    }

    public static void FireBarrel(PixelCanvas c, RandomNumberGenerator random)
    {
        int gy = c.Height - 2;
        StreetPaint.Cyl(c, 3, 14, 16, gy - 13, StreetRamp.Hex(0x7a4a32));
        c.Rect(3, 20, 16, 1, StreetPalette.RustDeep.Deep);
        c.Rect(3, gy - 6, 16, 1, StreetPalette.RustDeep.Deep);
        c.Ellipse(3, 11, 16, 6, StreetPalette.IronDark.Dark);
        c.Ellipse(5, 12, 12, 4, StreetPalette.Soot);
        c.Polygon([new Vector2I(7, 14), new Vector2I(9, 6), new Vector2I(11, 11), new Vector2I(12, 3), new Vector2I(14, 11), new Vector2I(16, 7), new Vector2I(15, 14)], StreetPalette.Hex(0xc8602a));
        c.Polygon([new Vector2I(9, 14), new Vector2I(11, 9), new Vector2I(12, 6), new Vector2I(13, 10), new Vector2I(14, 14)], StreetPalette.Hex(0xe8b848));
        StreetPaint.Blotch(c, 8, 24, 3, 4, StreetPalette.Soot, random, 1f);
        c.Outline(StreetPalette.Outline);
    }

    private static void Ring(PixelCanvas c, int x, int y, int w, int h, Color color)
    {
        c.Ellipse(x, y, w, h, color);
        float cx = x + (w / 2f);
        float cy = y + (h / 2f);
        float rx = (w / 2f) - 1.6f;
        float ry = (h / 2f) - 1.6f;
        for (int py = y; py < y + h; py++)
        {
            for (int px = x; px < x + w; px++)
            {
                float nx = (px + 0.5f - cx) / rx;
                float ny = (py + 0.5f - cy) / ry;
                if ((nx * nx) + (ny * ny) < 1f)
                {
                    c.Put(px, py, new Color(0, 0, 0, 0));
                }
            }
        }
    }
}
