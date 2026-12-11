namespace Markwardt.ZombieSurvival;

/// <summary>Benches, hydrants, bins, boxes and shelters.</summary>
internal static class StreetFurniture
{
    private static readonly int[] canPaints = [0x586a60, 0x6a6c74, 0x586a60, 0x3a527a, 0x2e2e36, 0x7a5a42];

    private static readonly int[] dumpsterPaints = [0x3e5c4c, 0x3e4a64, 0x6a4034, 0x4c5054, 0x8a6a28, 0x34605e];

    public static void Bench(PixelCanvas c, RandomNumberGenerator random)
    {
        int gy = c.Height - 2;
        StreetRamp iron = StreetPalette.Iron;
        StreetRamp paint = StreetRamp.Hex(0x4a6a52);
        StreetRamp bare = StreetPalette.WoodGrey;
        StreetPaint.Slab(c, 6, 3, 3, 12, iron);
        StreetPaint.Slab(c, 35, 3, 3, 12, iron);
        for (int row = 0; row < 2; row++)
        {
            int y = 3 + (row * 5);
            StreetPaint.Slab(c, 3, y, 38, 4, row == 1 && random.Randf() < 0.5f ? bare : paint);
            c.Rect(5, y + 2, random.RandiRange(4, 10), 1, bare.Mid);
            c.Rect(22 + random.RandiRange(0, 10), y + 1, random.RandiRange(2, 6), 1, bare.Light);
        }

        c.Rect(18, 3, 4, 4, new Color(0, 0, 0, 0));
        c.Put(17, 3, paint.Dark);
        c.Put(22, 4, paint.Deep);
        c.Put(17, 4, paint.Deep);
        c.Put(22, 5, paint.Dark);
        c.Rect(18, 7, 4, 1, StreetPalette.Soot);
        StreetPaint.Slab(c, 2, 13, 40, 4, paint);
        c.Rect(2, 16, 40, 1, paint.Deep);
        c.Rect(6, 14, 10, 1, bare.Mid);
        c.Rect(26, 14, 8, 1, bare.Mid);
        c.Rect(4, 10, 3, 1, iron.Deep);
        StreetPaint.Slab(c, 0, 10, 5, 2, iron);
        StreetPaint.Slab(c, 39, 10, 5, 2, iron);
        StreetPaint.Cyl(c, 6, 17, 3, gy - 17, iron);
        StreetPaint.Cyl(c, 35, 17, 3, gy - 17, iron);
        StreetPaint.Slab(c, 4, gy - 1, 8, 2, iron);
        StreetPaint.Slab(c, 32, gy - 1, 8, 2, iron);
        StreetPaint.Blotch(c, 8, gy - 6, 2, 3, StreetPalette.Rust.Mid, random, 0.9f);
        StreetPaint.Blotch(c, 36, gy - 7, 2, 3, StreetPalette.Rust.Mid, random, 0.9f);
        for (int i = 0; i < 4; i++)
        {
            c.Set(random.RandiRange(4, 38), 14, StreetPalette.Leaf.Dark);
        }

        c.Outline(StreetPalette.Outline);
    }

    public static void Hydrant(PixelCanvas c, RandomNumberGenerator random, int seed)
    {
        int gy = c.Height - 2;
        StreetRamp paint = seed % 2 == 0 ? StreetRamp.Hex(0x9c3a30) : StreetRamp.Hex(0xb08a32);
        StreetRamp iron = StreetPalette.Iron;
        StreetPaint.Slab(c, 3, gy - 2, 8, 3, iron);
        StreetPaint.Cyl(c, 4, 9, 6, gy - 11, paint);
        StreetPaint.Slab(c, 3, 8, 8, 2, StreetRamp.Of(paint.Mid));
        StreetPaint.Slab(c, 3, gy - 6, 8, 2, StreetRamp.Of(paint.Mid));
        c.Ellipse(3, 3, 8, 7, paint.Mid);
        c.Rect(4, 4, 3, 2, paint.Light);
        c.Rect(9, 7, 2, 2, paint.Dark);
        StreetPaint.Slab(c, 6, 1, 3, 3, iron);
        StreetPaint.Slab(c, 0, 11, 4, 4, paint);
        StreetPaint.Slab(c, 10, 11, 4, 4, paint);
        c.Rect(0, 12, 1, 2, iron.Mid);
        c.Rect(13, 12, 1, 2, iron.Dark);
        c.Rect(6, 13, 3, 3, iron.Dark);
        c.Rect(6, 13, 3, 1, iron.Light);
        c.Set(7, 14, iron.Deep);
        c.Rect(4, 17, 6, 1, paint.Deep);
        // Paint chipped down to the iron, small enough that it never reads as a hole.
        c.Rect(5, 10, 2, 1, iron.Mid);
        c.Set(5, 11, iron.Light);
        c.Rect(8, gy - 9, 1, 2, iron.Mid);
        StreetPaint.Blotch(c, 9, 5, 1, 2, StreetPalette.Rust.Dark, random, 0.7f);
        c.Outline(StreetPalette.Outline);
    }

    public static void TrashCan(PixelCanvas c, RandomNumberGenerator random, int seed)
    {
        int gy = c.Height - 2;
        StreetRamp metal = CanPaint(seed);
        bool tipped = seed % 3 == 0;
        for (int y = 7; y <= gy; y++)
        {
            int inset = (y - 7) / 8;
            StreetPaint.Cyl(c, 2 + inset, y, 12 - (inset * 2), 1, metal);
        }

        c.Rect(2, 10, 12, 1, metal.Dark);
        c.Rect(3, 15, 10, 1, metal.Dark);
        c.Rect(3, gy - 2, 10, 1, metal.Dark);
        StreetPaint.Slab(c, 2, 6, 12, 2, metal);
        for (int i = 0; i < 6; i++)
        {
            c.Rect(random.RandiRange(4, 11), random.RandiRange(11, gy - 3), 1, 1, metal.Deep);
        }

        if (tipped)
        {
            StreetPaint.Slab(c, 6, 1, 10, 3, metal);
            c.Rect(8, 0, 4, 1, metal.Light);
            c.Rect(3, 2, 4, 3, Color.FromHtml("c8c0b0"));
            c.Rect(4, 1, 2, 1, Color.FromHtml("a89c84"));
            c.Rect(2, 4, 2, 2, StreetPalette.Soot);
        }
        else
        {
            c.Rect(3, 3, 10, 3, StreetPalette.Soot);
            c.Rect(4, 2, 3, 3, Color.FromHtml("c4bcac"));
            c.Rect(8, 3, 3, 2, Color.FromHtml("8a7a64"));
            c.Set(10, 2, Color.FromHtml("d8d0c0"));
            c.Set(5, 1, Color.FromHtml("a8a090"));
            StreetPaint.Slab(c, 2, 5, 12, 2, metal);
        }

        StreetPaint.Blotch(c, 4, gy - 4, 2, 3, StreetPalette.Rust.Mid, random, 0.9f);
        StreetPaint.Blotch(c, 10, gy - 2, 3, 1, StreetPalette.Rust.Dark, random, 0.9f);
        c.Outline(StreetPalette.Outline);
    }

    /// <summary>Returns the paint of a trash can of a look, standing or knocked over.</summary>
    public static StreetRamp CanPaint(int look)
        => StreetRamp.Hex(canPaints[Math.Abs(look) % canPaints.Length]);

    public static void Dumpster(PixelCanvas c, RandomNumberGenerator random, int seed)
    {
        int gy = c.Height - 2;
        StreetRamp body = StreetRamp.Hex(dumpsterPaints[Math.Abs(seed) % dumpsterPaints.Length]);
        StreetRamp bag = StreetRamp.Hex(0x30343e);
        StreetPaint.Slab(c, 4, 1, 48, 8, StreetRamp.Of(body.Mid.Shadowed(0.2f)));
        for (int x = 8; x < 50; x += 8)
        {
            c.Rect(x, 2, 1, 6, body.Deep);
        }

        c.Rect(4, 8, 48, 1, body.Deep);
        List<Vector2I> blobs = [new(14, 12), new(22, 9), new(31, 11), new(40, 10), new(46, 12), new(9, 13)];
        foreach (Vector2I b in blobs.OrderBy(b => b.Y))
        {
            StreetPaint.Puff(c, b.X, b.Y, random.RandiRange(4, 6), 4, bag);
            c.Set(b.X - 1, b.Y - 2, Color.FromHtml("7a8090"));
        }

        c.Rect(26, 7, 3, 2, Color.FromHtml("c4bcac"));
        c.Rect(19, 8, 2, 1, Color.FromHtml("8a7a64"));
        StreetPaint.Slab(c, 1, 13, 54, 3, body);
        StreetPaint.Slab(c, 2, 16, 52, 17, body);
        for (int x = 8; x < 52; x += 9)
        {
            c.Rect(x, 17, 1, 15, body.Dark);
            c.Rect(x + 1, 17, 1, 15, body.Light);
        }

        StreetPaint.Slab(c, 2, 21, 52, 2, StreetRamp.Of(body.Dark));
        StreetPaint.Slab(c, 2, 28, 52, 2, StreetRamp.Of(body.Dark));
        c.Rect(2, 31, 52, 2, body.Deep);
        for (int i = 0; i < 7; i++)
        {
            StreetPaint.Blotch(c, random.RandiRange(4, 52), random.RandiRange(18, 32), random.RandiRange(2, 4), random.RandiRange(1, 3), i % 2 == 0 ? StreetPalette.Rust.Mid : StreetPalette.Rust.Dark, random, 0.9f);
        }

        StreetPaint.Slab(c, 22, 24, 12, 3, StreetRamp.Of(body.Mid.Mixed(StreetPalette.Hex(0xc8c0a8), 0.4f)));
        c.Rect(24, 25, 3, 1, body.Deep);
        c.Rect(29, 25, 4, 1, body.Deep);
        for (int i = 0; i < 4; i++)
        {
            c.Rect(8 + (i * 3), 18 + (i % 2), 2, 1, Color.FromHtml("d8d0c0"));
        }

        if (seed % 6 == 3)
        {
            StreetPaint.Slab(c, 1, 9, 54, 5, StreetRamp.Of(body.Mid.Shadowed(0.1f)));
        }
        else if (seed % 6 == 4)
        {
            c.Line(31, 20, 39, 29, StreetPalette.Hex(0xd07a28), 2);
            c.Line(39, 20, 31, 29, StreetPalette.Hex(0xd07a28), 2);
        }
        else if (seed % 6 == 5)
        {
            c.Ellipse(8, 18, 11, 11, StreetPalette.Hex(0xc8c0a8));
            c.Ellipse(11, 21, 5, 5, body.Mid);
        }

        StreetPaint.Disc(c, 6, gy - 5, 7, 7, StreetPalette.Rubber);
        StreetPaint.Disc(c, 43, gy - 5, 7, 7, StreetPalette.Rubber);
        c.Rect(8, gy - 3, 2, 2, StreetPalette.Steel.Mid);
        c.Rect(45, gy - 3, 2, 2, StreetPalette.Steel.Mid);
        StreetPaint.Slab(c, 4, gy - 1, 48, 2, StreetPalette.IronDark);
        c.Outline(StreetPalette.Outline);
    }

    public static void Mailbox(PixelCanvas c, RandomNumberGenerator random, int seed)
    {
        int gy = c.Height - 2;
        StreetRamp blue = seed % 2 == 0 ? StreetRamp.Hex(0x30487a) : StreetRamp.Hex(0x7a3430);
        StreetRamp iron = StreetPalette.Iron;
        StreetPaint.Cyl(c, 4, 20, 2, gy - 20, iron);
        StreetPaint.Cyl(c, 10, 20, 2, gy - 20, iron);
        StreetPaint.Slab(c, 3, gy - 1, 4, 2, iron);
        StreetPaint.Slab(c, 9, gy - 1, 4, 2, iron);
        StreetPaint.Slab(c, 4, 18, 8, 2, iron);
        c.Ellipse(2, 3, 12, 10, blue.Mid);
        for (int y = 8; y <= 18; y++)
        {
            StreetPaint.Cyl(c, 2, y, 12, 1, blue);
        }

        c.Ellipse(2, 3, 12, 10, blue.Mid);
        StreetPaint.Cyl(c, 2, 8, 12, 1, blue);
        c.Rect(4, 4, 3, 1, blue.Light);
        c.Rect(3, 5, 2, 2, blue.Light);
        c.Rect(10, 6, 2, 5, blue.Dark);
        c.Rect(5, 9, 6, 1, StreetPalette.Soot);
        c.Rect(4, 8, 8, 1, blue.Light);
        c.Rect(5, 12, 6, 5, blue.Dark);
        c.Rect(5, 12, 6, 1, blue.Deep);
        c.Rect(5, 12, 1, 5, blue.Deep);
        c.Rect(9, 15, 1, 1, StreetPalette.Steel.Light);
        c.Rect(6, 14, 2, 1, Color.FromHtml("c4bcac"));
        StreetPaint.Blotch(c, 8, 14, 3, 3, StreetPalette.Rust.Dark, random, 1.1f);
        StreetPaint.Blotch(c, 4, 11, 1, 2, StreetPalette.Rust.Mid, random, 0.8f);
        c.Outline(StreetPalette.Outline);
    }

    public static void NewsBox(PixelCanvas c, RandomNumberGenerator random, int seed)
    {
        int gy = c.Height - 2;
        StreetRamp paint = (seed % 3) switch { 0 => StreetRamp.Hex(0x9a3434), 1 => StreetRamp.Hex(0x34548a), _ => StreetRamp.Hex(0xb08e34) };
        StreetRamp iron = StreetPalette.Iron;
        StreetPaint.Cyl(c, 6, 20, 4, gy - 20, iron);
        StreetPaint.Slab(c, 3, gy - 1, 10, 2, iron);
        StreetPaint.Slab(c, 2, 4, 12, 17, paint);
        StreetPaint.Slab(c, 1, 2, 14, 3, StreetRamp.Of(paint.Dark.Mixed(paint.Mid, 0.5f)));
        StreetPaint.Slab(c, 4, 7, 8, 7, StreetPalette.Glass);
        c.Rect(5, 8, 3, 4, Color.FromHtml("c8c0b0"));
        c.Rect(8, 8, 3, 4, Color.FromHtml("a89c88"));
        c.Rect(5, 9, 2, 1, Color.FromHtml("5a5048"));
        c.Rect(9, 10, 2, 1, Color.FromHtml("5a5048"));
        c.Rect(5, 12, 6, 1, StreetPalette.Glass.Mid);
        c.Set(5, 8, StreetPalette.Glass.Glint);
        c.Set(6, 8, StreetPalette.Glass.Glint);
        c.Set(9, 11, StreetPalette.Glass.Glint);
        c.Set(10, 12, StreetPalette.Glass.Glint);
        StreetPaint.Crack(c, 10, 8, 5, StreetPalette.Glass.Glint, random, -1, 1);
        c.Rect(6, 16, 4, 2, StreetPalette.Steel.Mid);
        c.Rect(6, 16, 4, 1, StreetPalette.Steel.Light);
        c.Rect(7, 17, 2, 1, StreetPalette.Soot);
        c.Rect(11, 15, 2, 1, StreetPalette.Steel.Light);
        StreetPaint.Blotch(c, 4, 18, 2, 2, StreetPalette.Rust.Mid, random, 1f);
        StreetPaint.Blotch(c, 12, 6, 1, 2, paint.Deep, random, 0.5f);
        c.Outline(StreetPalette.Outline);
    }

    public static void BusStop(PixelCanvas c, RandomNumberGenerator random)
    {
        int gy = c.Height - 2;
        StreetRamp iron = StreetPalette.Iron;
        StreetRamp steel = StreetPalette.Steel;
        c.Rect(6, 18, 58, gy - 24, StreetPalette.Glass.Deep.Mixed(StreetPalette.Hex(0x2a2c3a), 0.5f));
        StreetPaint.Cyl(c, 4, 18, 3, gy - 18, iron);
        StreetPaint.Cyl(c, 63, 18, 3, gy - 18, iron);
        StreetPaint.Slab(c, 3, gy - 1, 5, 2, iron);
        StreetPaint.Slab(c, 62, gy - 1, 5, 2, iron);
        StreetPaint.Slab(c, 2, 13, 66, 5, steel);
        c.Rect(2, 17, 66, 1, steel.Deep);
        c.Rect(5, 14, 20, 1, steel.Glint);
        for (int x = 10; x < 66; x += 12)
        {
            c.Rect(x, 15, 1, 2, steel.Dark);
        }

        StreetPaint.Blotch(c, 50, 15, 6, 1, StreetPalette.Rust.Mid, random, 0.9f);
        StreetPaint.Blotch(c, 12, 16, 3, 1, StreetPalette.Rust.Dark, random, 0.9f);
        c.Set(66, 13, new Color(0, 0, 0, 0));
        c.Set(67, 13, new Color(0, 0, 0, 0));

        // Left glass panel with a scrawl.
        StreetPaint.Pane(c, [new(8, 19), new(24, 19), new(24, gy - 7), new(8, gy - 7)], random, true);
        c.Rect(11, 31, 7, 1, Color.FromHtml("c8a040"));
        c.Rect(13, 33, 1, 4, Color.FromHtml("c8a040"));
        c.Rect(16, 33, 4, 1, Color.FromHtml("c8a040"));

        // Cracked ad poster.
        StreetPaint.Slab(c, 26, 19, 22, gy - 26, StreetRamp.Hex(0x7a3a5a));
        c.Rect(27, 20, 20, 8, Color.FromHtml("c89a5a"));
        c.Ellipse(33, 22, 8, 8, Color.FromHtml("d8b090"));
        c.Rect(32, 21, 10, 3, Color.FromHtml("3a2a24"));
        c.Rect(30, 31, 14, 2, Color.FromHtml("e0d8c4"));
        c.Rect(30, 34, 10, 1, Color.FromHtml("c0b8a4"));
        c.Rect(30, 36, 12, 1, Color.FromHtml("c0b8a4"));
        c.Rect(36, 39, 8, 3, Color.FromHtml("c8a040"));
        c.Rect(27, 20, 4, 1, Color.FromHtml("a05a7a"));
        StreetPaint.Crack(c, 27, 20, 20, StreetPalette.Glass.Glint, random, 1, 1);
        StreetPaint.Crack(c, 46, 22, 14, StreetPalette.Glass.Glint, random, -1, 1);
        StreetPaint.Crack(c, 38, 30, 10, Color.FromHtml("1c1620"), random, 1, 1);
        c.Rect(26, 18, 22, 1, iron.Mid);

        // Shattered right panel.
        c.Rect(50, 19, 12, gy - 26, StreetPalette.Soot);
        for (int i = 0; i < 12; i++)
        {
            c.Set(random.RandiRange(50, 61), random.RandiRange(19, gy - 8), StreetPalette.Glass.Mid);
        }

        for (int x = 50; x < 62; x += 2)
        {
            int h = random.RandiRange(1, 4);
            c.Rect(x, 19, 1, h, StreetPalette.Glass.Light);
            c.Rect(x + (random.RandiRange(0, 1)), gy - 7 - random.RandiRange(1, 3), 1, 3, StreetPalette.Glass.Light);
        }

        c.Rect(24, 19, 2, gy - 25, iron.Mid);
        c.Rect(48, 19, 2, gy - 25, iron.Mid);
        c.Rect(62, 19, 1, gy - 25, iron.Dark);
        c.Rect(7, gy - 7, 56, 1, iron.Mid);

        // Seat inside.
        StreetPaint.Slab(c, 10, gy - 14, 30, 3, StreetPalette.WoodGrey);
        StreetPaint.Slab(c, 10, gy - 20, 30, 3, StreetPalette.WoodGrey);
        StreetPaint.Cyl(c, 13, gy - 11, 2, 10, iron);
        StreetPaint.Cyl(c, 35, gy - 11, 2, 10, iron);
        c.Rect(27, gy - 5, 4, 4, Color.FromHtml("8a7a64"));
        c.Rect(28, gy - 6, 2, 1, Color.FromHtml("c4bcac"));
        c.Rect(18, gy - 3, 3, 2, Color.FromHtml("5a6a52"));

        // Sign pole and sign.
        StreetPaint.Cyl(c, 72, 11, 3, gy - 11, steel);
        StreetPaint.Slab(c, 70, gy - 1, 7, 2, iron);
        StreetPaint.Disc(c, 68, 0, 11, 11, StreetRamp.Hex(0x2c4a8a));
        c.Rect(70, 3, 7, 4, Color.FromHtml("dcd4c0"));
        c.Rect(71, 4, 2, 2, Color.FromHtml("3a5a8a"));
        c.Rect(74, 4, 2, 2, Color.FromHtml("3a5a8a"));
        c.Set(71, 7, Color.FromHtml("dcd4c0"));
        c.Set(75, 7, Color.FromHtml("dcd4c0"));
        StreetPaint.Blotch(c, 76, 8, 2, 2, StreetPalette.Rust.Dark, random, 0.8f);
        c.Outline(StreetPalette.Outline);
    }

    public static void PhoneBooth(PixelCanvas c, RandomNumberGenerator random)
    {
        int gy = c.Height - 2;
        StreetRamp red = StreetRamp.Hex(0x962c30);
        c.Rect(3, 10, 16, gy - 10, StreetPalette.Soot);
        StreetPaint.Slab(c, 4, 1, 14, 2, red);
        StreetPaint.Slab(c, 2, 3, 18, 4, red);
        StreetPaint.Slab(c, 4, 7, 14, 4, StreetRamp.Hex(0xb8a064));
        c.Rect(6, 9, 10, 1, Color.FromHtml("6a5a38"));
        StreetPaint.Slab(c, 1, 11, 20, 2, red);
        StreetPaint.Cyl(c, 2, 13, 2, gy - 22, red);
        StreetPaint.Cyl(c, 18, 13, 2, gy - 22, red);
        c.Rect(10, 13, 2, gy - 22, red.Dark);
        for (int row = 0; row < 4; row++)
        {
            int y = 14 + (row * 7);
            c.Rect(4, y + 6, 14, 1, red.Dark);
            for (int col = 0; col < 2; col++)
            {
                int x = 4 + (col * 8);
                bool gone = random.Randf() < 0.3f;
                if (gone)
                {
                    c.Rect(x, y, 6, 6, StreetPalette.Soot);
                    c.Rect(x + 1, y + 2, 2, 3, Color.FromHtml("2e3040"));
                    c.Set(x, y, StreetPalette.Glass.Light);
                }
                else
                {
                    StreetPaint.Pane(c, [new(x, y), new(x + 6, y), new(x + 6, y + 6), new(x, y + 6)], random, random.Randf() < 0.4f);
                }
            }
        }

        StreetPaint.Slab(c, 3, gy - 9, 16, 9, red);
        c.Rect(5, gy - 7, 12, 1, red.Dark);
        c.Rect(5, gy - 4, 12, 1, red.Light);
        c.Rect(5, gy - 3, 12, 1, red.Dark);
        StreetPaint.Blotch(c, 8, gy - 4, 4, 3, StreetPalette.Rust.Dark, random, 1f);
        StreetPaint.Blotch(c, 16, 5, 2, 1, red.Deep, random, 0.8f);
        c.Rect(15, 28, 2, 1, StreetPalette.Steel.Light);
        c.Outline(StreetPalette.Outline);
    }

    public static void Planter(PixelCanvas c, RandomNumberGenerator random)
    {
        int gy = c.Height - 2;
        StreetRamp concrete = StreetPalette.Concrete;
        StreetRamp leaf = StreetPalette.Leaf;
        c.Rect(4, 10, 20, 3, Color.FromHtml("3a2c24"));
        StreetPaint.Stroke(c, 14, 11, 17, 3, 1, StreetPalette.WoodDark);
        StreetPaint.Stroke(c, 9, 11, 6, 4, 1, StreetPalette.WoodDark);
        StreetFoliage.Crown(c, random, [(14, 5, 6, 4), (7, 8, 6, 4), (21, 8, 5, 4), (13, 9, 6, 3)], leaf);
        StreetPaint.Slab(c, 1, 11, 26, 4, concrete);
        StreetPaint.Slab(c, 3, 15, 22, gy - 15, StreetRamp.Of(concrete.Mid.Shadowed(0.08f)));
        c.Rect(3, gy - 2, 22, 2, concrete.Deep);
        for (int x = 9; x < 24; x += 8)
        {
            c.Rect(x, 16, 1, gy - 18, concrete.Dark);
            c.Rect(x + 1, 16, 1, gy - 18, concrete.Light);
        }

        StreetPaint.Crack(c, 6, 17, 6, concrete.Deep, random, 1, 1);
        StreetPaint.Crack(c, 19, 15, 5, concrete.Deep, random, -1, 1);
        StreetPaint.Blotch(c, 14, gy - 3, 5, 2, concrete.Dark, random, 1f);
        c.Rect(2, 14, 2, 1, Color.FromHtml("56703f"));
        c.Rect(21, 15, 1, 3, Color.FromHtml("56703f"));
        c.Outline(StreetPalette.OutlineLeaf);
    }
}
