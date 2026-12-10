namespace Markwardt.ZombieSurvival;

/// <summary>Further designs of the street pieces that used to be one picture however many stood on a screen: pools, covers, cones, posts, barriers, poles and scaffolds. Look 0 stays the prop's own painter. Marks are shapes, never words.</summary>
internal static class RepeatStreetArt
{
    private static readonly Dictionary<string, (int Looks, Action<PixelCanvas, RandomNumberGenerator, int> Paint)> painters = new()
    {
        ["puddle"] = (5, Puddle),
        ["blood_pool"] = (4, BloodPool),
        ["skid_marks"] = (3, SkidMarks),
        ["manhole"] = (3, Manhole),
        ["cone"] = (4, Cone),
        ["bollard"] = (4, Bollard),
        ["concrete_barrier"] = (3, Barrier),
        ["jersey_wall_row"] = (3, BarrierRow),
        ["scaffolding"] = (3, Scaffold),
        ["utility_pole"] = (4, Pole),
    };

    /// <summary>Gets the prop ids that have these further designs.</summary>
    public static IReadOnlyCollection<string> Ids => painters.Keys;

    /// <summary>Returns whether a prop id has further designs.</summary>
    public static bool Has(string propId)
        => painters.ContainsKey(propId);

    /// <summary>Returns how many looks one of these props has, the original included.</summary>
    public static int Looks(string propId)
        => painters[propId].Looks;

    /// <summary>Paints one of the further designs, 1 to <see cref="Looks"/> minus one.</summary>
    public static void Paint(string propId, PixelCanvas c, RandomNumberGenerator r, int look)
        => painters[propId].Paint(c, r, look);

    private static Color Hex(int rgb)
        => StreetPalette.Hex(rgb);

    private static void Puddle(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        Color water = new(0.16f, 0.2f, 0.26f, 0.75f);
        Color sheen = new(0.46f, 0.58f, 0.74f, 0.6f);
        Color glint = new(0.84f, 0.9f, 1f, 0.55f);
        if (look == 1)
        {
            // A scatter of small pools.
            c.Ellipse(0, 3, 15, 6, water);
            c.Ellipse(18, 1, 11, 4, water);
            c.Ellipse(23, 5, 20, 5, water);
            c.Rect(3, 5, 6, 1, glint);
            c.Rect(27, 7, 9, 1, sheen);
            c.Rect(21, 2, 3, 1, glint);
        }
        else if (look == 2)
        {
            // A long thin run along the gutter, with a leaf or two on it.
            c.Ellipse(0, 4, 44, 4, water);
            c.Ellipse(6, 2, 18, 5, water);
            c.Rect(9, 4, 10, 1, sheen);
            c.Rect(26, 6, 12, 1, glint);
            c.Ellipse(14, 4, 5, 3, Hex(0x8a6a2a));
            c.Ellipse(31, 5, 4, 2, Hex(0x7a4a24));
        }
        else if (look == 3)
        {
            // Spilled oil in bands of colour.
            c.Ellipse(2, 0, 40, 10, water);
            c.Ellipse(7, 1, 29, 8, new Color(0.42f, 0.24f, 0.5f, 0.55f));
            c.Ellipse(11, 2, 22, 6, new Color(0.2f, 0.48f, 0.5f, 0.55f));
            c.Ellipse(16, 3, 13, 4, new Color(0.62f, 0.56f, 0.24f, 0.55f));
            c.Rect(20, 4, 6, 1, glint);
        }
        else
        {
            // A drain overflow: ripple rings and a paper boat.
            c.Ellipse(0, 1, 44, 9, water);
            c.Ellipse(24, 3, 15, 5, sheen);
            c.Ellipse(27, 4, 9, 3, water);
            c.Polygon([new(8, 6), new(17, 6), new(14, 8), new(11, 8)], Hex(0xd8d4c4));
            c.Polygon([new(11, 6), new(13, 2), new(15, 6)], Hex(0xece8da));
        }
    }

    private static void BloodPool(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        Color blood = StreetPalette.Blood;
        if (look == 1)
        {
            // A spray thrown out to one side.
            c.Ellipse(1, 3, 12, 6, blood.WithAlpha(0.85f));
            for (int i = 0; i < 22; i++)
            {
                int x = r.RandiRange(10, 33);
                int y = r.RandiRange(1, 8);
                c.Rect(x, y, x < 20 ? 2 : 1, 1, blood.WithAlpha(0.9f - (x * 0.012f)));
            }
        }
        else if (look == 2)
        {
            // A smear where something was pulled away.
            c.Ellipse(0, 2, 13, 7, blood.WithAlpha(0.8f));
            c.Line(8, 4, 35, 2, blood.WithAlpha(0.55f), 2);
            c.Line(10, 7, 33, 6, blood.WithAlpha(0.45f), 2);
            c.Line(14, 5, 28, 4, blood.WithAlpha(0.3f), 1);
        }
        else
        {
            // Dried to a dark ring with boot prints walking off.
            c.Ellipse(2, 0, 20, 10, blood.Darkened(0.3f).WithAlpha(0.8f));
            c.Ellipse(5, 2, 14, 6, blood.WithAlpha(0.45f));
            for (int i = 0; i < 3; i++)
            {
                int x = 22 + (i * 5);
                int y = i % 2 == 0 ? 2 : 6;
                c.Rect(x, y, 3, 2, blood.WithAlpha(0.7f - (i * 0.16f)));
                c.Set(x + 3, y, blood.WithAlpha(0.6f - (i * 0.16f)));
            }
        }
    }

    private static void SkidMarks(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        Color mark = StreetPalette.Soot.WithAlpha(0.55f);
        Color faint = StreetPalette.Soot.WithAlpha(0.3f);
        if (look == 1)
        {
            // A swerve: both tracks bend across the lane.
            c.Line(0, 1, 22, 2, faint, 1);
            c.Line(22, 2, 40, 5, mark, 1);
            c.Line(40, 5, 59, 6, mark, 2);
            c.Line(0, 3, 20, 4, faint, 1);
            c.Line(20, 4, 38, 7, mark, 1);
            c.Line(38, 7, 56, 7, mark, 1);
        }
        else
        {
            // Stuttering brakes and the glass at the end of them.
            for (int x = 0; x < 46; x += 9)
            {
                c.Rect(x, 2, 6, 1, mark);
                c.Rect(x + 2, 6, 6, 1, mark);
            }

            for (int i = 0; i < 10; i++)
            {
                c.Set(r.RandiRange(46, 59), r.RandiRange(1, 7), i % 2 == 0 ? Hex(0xa8c8d4) : Hex(0xd8e8ee));
            }
        }
    }

    private static void Manhole(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        if (look == 1)
        {
            // A square drain grate.
            c.Rect(3, 1, 24, 10, StreetPalette.IronDark.Deep);
            c.Rect(4, 2, 22, 8, StreetPalette.Iron.Mid);
            for (int x = 6; x < 25; x += 3)
            {
                c.Rect(x, 3, 1, 6, StreetPalette.IronDark.Deep);
            }

            c.Rect(4, 2, 22, 1, StreetPalette.Iron.Light);
        }
        else
        {
            // A ringed lid shoved half off its shaft.
            c.Ellipse(0, 1, 24, 11, StreetPalette.IronDark.Deep);
            c.Ellipse(2, 2, 20, 8, StreetPalette.Soot);
            c.Ellipse(9, 0, 21, 9, StreetPalette.Iron.Dark);
            c.Ellipse(11, 1, 17, 7, StreetPalette.Iron.Mid);
            c.Ellipse(15, 3, 9, 3, StreetPalette.Iron.Dark);
            c.Rect(14, 2, 9, 1, StreetPalette.Iron.Light);
            c.Set(r.RandiRange(13, 24), 5, StreetPalette.Rust.Mid);
        }
    }

    private static void Cone(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        int gy = c.Height - 2;
        Color orange = Hex(0xc8662a);
        Color white = Hex(0xd8d4c8);
        if (look == 1)
        {
            // Knocked flat on its side.
            c.Polygon([new(1, gy), new(8, 7), new(8, gy)], orange);
            c.Rect(4, gy - 3, 2, 4, white);
            c.Rect(8, 5, 3, gy - 4, Hex(0x2a2a30));
            c.Line(2, gy - 1, 8, 8, orange.Lightened(0.25f));
        }
        else if (look == 2)
        {
            // A tall thin delineator post on a heavy foot.
            c.Rect(1, gy - 1, 10, 3, Hex(0x24242a));
            c.Rect(4, 1, 4, gy - 2, orange);
            c.Rect(4, 1, 1, gy - 2, orange.Lightened(0.25f));
            c.Rect(4, 3, 4, 2, white);
            c.Rect(4, 8, 4, 2, white);
            c.Rect(5, 0, 2, 1, orange.Darkened(0.2f));
        }
        else
        {
            // A squat lime cone with a warning lamp clipped on.
            Color lime = Hex(0xb8c83a);
            c.Rect(0, gy - 1, 12, 3, Hex(0x24242a));
            c.Polygon([new(4, 5), new(8, 5), new(11, gy - 1), new(1, gy - 1)], lime);
            c.Rect(3, 8, 6, 2, white);
            c.Rect(4, 1, 4, 4, Hex(0x3a3a42));
            c.Rect(5, 2, 2, 2, Hex(0xf0a030));
        }

        c.Outline(StreetPalette.Outline);
    }

    private static void Bollard(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        int gy = c.Height - 2;
        if (look == 1)
        {
            // Steel tube with a reflective collar.
            StreetPaint.Cyl(c, 3, 2, 4, gy - 2, StreetPalette.Steel);
            c.Ellipse(2, 0, 6, 4, StreetPalette.Steel.Light);
            c.Rect(3, 5, 4, 2, Hex(0xc84a34));
            c.Rect(2, gy - 1, 6, 2, StreetPalette.IronDark.Mid);
        }
        else if (look == 2)
        {
            // An old cast iron post with a ball top.
            StreetPaint.Cyl(c, 3, 6, 4, gy - 6, StreetPalette.IronDark);
            c.Ellipse(1, 0, 8, 7, StreetPalette.IronDark.Mid);
            c.Rect(3, 1, 2, 2, StreetPalette.Iron.Light);
            c.Rect(2, 7, 6, 2, StreetPalette.Iron.Mid);
            c.Rect(2, gy - 3, 6, 3, StreetPalette.IronDark.Mid);
        }
        else
        {
            // A concrete post snapped off at an angle with its rod showing.
            c.Polygon([new(2, 9), new(8, 12), new(8, gy), new(2, gy)], StreetPalette.Concrete.Mid);
            c.Rect(2, 12, 2, gy - 12, StreetPalette.Concrete.Light);
            c.Line(4, 10, 3, 4, StreetPalette.Rust.Mid);
            c.Line(6, 11, 8, 5, StreetPalette.Rust.Dark);
            c.Rect(2, gy - 1, 6, 2, StreetPalette.Concrete.Dark);
            c.Set(2, gy - 2, StreetPalette.Concrete.Light);
        }

        c.Outline(StreetPalette.Outline);
    }

    private static void Barrier(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        int gy = c.Height - 2;
        if (look == 1)
        {
            // A water filled plastic barrier in red with its reflective band and fork slots.
            Color red = Hex(0xc05028);
            c.Polygon([new(10, 6), new(56, 6), new(60, 16), new(63, gy), new(3, gy), new(6, 16)], red);
            c.Rect(11, 7, 45, 2, red.Lightened(0.25f));
            c.Rect(7, 14, 52, 5, Hex(0xe0dccc));
            for (int x = 9; x < 56; x += 10)
            {
                c.Line(x, 18, x + 4, 14, red, 2);
            }

            c.Rect(28, 3, 10, 3, red.Darkened(0.25f));
            c.Rect(12, gy - 4, 9, 4, Hex(0x2a1c1c));
            c.Rect(45, gy - 4, 9, 4, Hex(0x2a1c1c));
            c.Outline(StreetPalette.Outline);
            return;
        }

        StreetStructures.ConcreteBarrier(c, r);
        // Split down the middle, the rods still holding and the rubble at its foot.
        for (int y = 0; y < gy - 5; y++)
        {
            int left = 27 + (y / 3) + (y % 5 == 0 ? 2 : 0);
            int right = 41 - (y / 4) - (y % 4 == 0 ? 2 : 0);
            for (int x = left; x < right; x++)
            {
                c.Put(x, y, new Color(0f, 0f, 0f, 0f));
            }

            c.Put(left - 1, y, StreetPalette.Outline);
            c.Put(right, y, StreetPalette.Outline);
        }

        c.Line(28, 7, 40, 10, StreetPalette.Rust.Mid);
        c.Line(31, 15, 38, 14, StreetPalette.Rust.Dark);
        c.Ellipse(29, gy - 8, 9, 6, Hex(0x8a8a8c));
        c.Ellipse(36, gy - 5, 8, 5, Hex(0x9a9a9c));
        c.Rect(31, gy - 7, 4, 1, Hex(0xb4b4b6));
    }

    private static void BarrierRow(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        int width = 66;
        int step = (c.Width - width) / 2;
        for (int i = 0; i < 3; i++)
        {
            PixelCanvas block = new(width, c.Height);
            if (i == 1 || (look == 1 && i == 2))
            {
                Barrier(block, r, look);
            }
            else
            {
                StreetStructures.ConcreteBarrier(block, r);
            }

            c.Blit(block, i * step, 0);
        }

        if (look == 2)
        {
            // Sandbags heaped on top of one end.
            for (int i = 0; i < 5; i++)
            {
                int x = 12 + (i * 11) - (i >= 3 ? 28 : 0);
                int y = i >= 3 ? 0 : 4;
                c.Ellipse(x, y, 13, 7, Hex(0x9a8a64));
                c.Rect(x + 2, y + 2, 7, 1, Hex(0xb8a87c));
            }
        }

        c.Outline(StreetPalette.Outline);
    }

    private static void Scaffold(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        StreetStructures.Scaffolding(c, r);
        if (look == 1)
        {
            // Debris netting torn across two bays.
            Color net = Hex(0x3a8a6a) with { A = 0.85f };
            c.Polygon([new(6, 12), new(40, 12), new(40, 52), new(30, 60), new(18, 46), new(6, 58)], net);
            for (int x = 10; x < 40; x += 6)
            {
                c.Line(x, 13, x - 1, 44, Hex(0x2a6a52));
            }

            c.Line(6, 34, 40, 33, Hex(0x2a6a52));
        }
        else
        {
            // A pulley with its bucket, and sheeting flapping off the top lift.
            c.Rect(68, 0, 9, 2, StreetPalette.Iron.Mid);
            c.Rect(72, 2, 1, 34, Hex(0xb89a6a));
            c.Polygon([new(68, 36), new(78, 36), new(76, 45), new(70, 45)], StreetPalette.Steel.Mid);
            c.Rect(69, 37, 8, 2, StreetPalette.Steel.Light);
            c.Polygon([new(4, 4), new(34, 8), new(26, 20), new(30, 30), new(16, 24), new(5, 34)], Hex(0x4a78b0));
            c.Line(5, 5, 33, 9, Hex(0x7aa0d0));
            c.Rect(46, 52, 16, 6, StreetPalette.Wood.Mid);
        }
    }

    private static void Pole(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        int gy = c.Height - 2;
        StreetRamp wood = StreetPalette.Wood;
        int mid = c.Width / 2;
        c.Rect(mid - 2, 6, 4, gy - 6, wood.Mid);
        c.Rect(mid - 2, 6, 1, gy - 6, wood.Light);
        c.Rect(mid + 1, 6, 1, gy - 6, wood.Dark);
        if (look == 1)
        {
            // One long arm, a street lamp head and flyers stapled at eye height.
            c.Rect(1, 10, c.Width - 2, 3, wood.Dark);
            foreach (int x in new[] { 1, mid - 5, c.Width - 3 })
            {
                c.Rect(x, 6, 2, 4, Hex(0x7a9a8a));
            }

            c.Line(mid, 26, c.Width - 5, 22, StreetPalette.Iron.Mid, 2);
            c.Rect(c.Width - 7, 21, 6, 4, StreetPalette.IronDark.Mid);
            c.Rect(c.Width - 6, 25, 4, 2, Hex(0xd8d0a0));
            c.Rect(mid - 5, gy - 44, 8, 10, Hex(0xe0dccc));
            c.Rect(mid - 3, gy - 41, 4, 3, Hex(0x3a3a42));
            c.Rect(mid - 1, gy - 32, 6, 8, Hex(0xd8c868));
            c.Rect(mid, gy - 29, 4, 1, Hex(0x8a3a34));
        }
        else if (look == 2)
        {
            // The crossarm snapped, its wires hanging down.
            c.Line(1, 20, mid, 9, wood.Dark, 3);
            c.Line(mid, 9, c.Width - 2, 6, wood.Dark, 3);
            c.Line(2, 20, 3, 62, StreetPalette.Soot);
            c.Line(3, 62, 7, 74, StreetPalette.Soot);
            c.Line(c.Width - 3, 7, c.Width - 5, 48, StreetPalette.Soot);
            c.Rect(6, 74, 2, 2, Hex(0xf0e070));
            c.Rect(mid - 3, gy - 28, 6, 2, Hex(0xc8c0a0));
        }
        else
        {
            // Twin arms, climbing spikes and a junction can.
            foreach (int y in new[] { 8, 20 })
            {
                c.Rect(2, y, c.Width - 4, 2, wood.Dark);
                c.Rect(3, y - 3, 2, 3, Hex(0x7a9a8a));
                c.Rect(c.Width - 5, y - 3, 2, 3, Hex(0x7a9a8a));
            }

            for (int y = 40; y < gy - 20; y += 9)
            {
                c.Rect(y % 2 == 0 ? mid - 5 : mid + 2, y, 3, 1, StreetPalette.Steel.Light);
            }

            StreetPaint.Slab(c, mid - 8, 30, 7, 12, StreetPalette.Steel);
            c.Rect(mid - 7, 33, 4, 2, Hex(0xe0b830));
        }

        c.Rect(mid - 4, gy - 4, 8, 4, StreetPalette.Concrete.Dark);
        c.Outline(StreetPalette.Outline);
    }
}
