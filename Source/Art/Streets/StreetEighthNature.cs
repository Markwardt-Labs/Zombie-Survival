namespace Markwardt.ZombieSurvival;

/// <summary>Painters of the seventh round street props that stand on sidewalks and yards: trees and bushes, park furniture, playground and graveyard pieces and fixtures of the districts.</summary>
internal static class StreetEighthNature
{
    /// <summary>Maps prop ids to their painters.</summary>
    public static readonly Dictionary<string, Action<PixelCanvas, RandomNumberGenerator, int>> Painters = new()
    {
        ["maple_tree"] = MapleTree,
        ["pine_pair"] = PinePair,
        ["birch_clump"] = BirchClump,
        ["flowering_bush"] = FloweringBush,
        ["rose_trellis"] = RoseTrellis,
        ["willow_tree"] = WillowTree,
        ["gazebo"] = Gazebo,
        ["bench_pair"] = BenchPair,
        ["recycling_bins"] = RecyclingBins,
        ["chess_tables"] = ChessTables,
        ["seesaw_pair"] = SeesawPair,
        ["monkey_bars"] = MonkeyBars,
        ["sandbox"] = Sandbox,
        ["obelisk_grave"] = ObeliskGrave,
        ["angel_grave"] = AngelGrave,
        ["open_grave"] = OpenGrave,
        ["sentry_booth"] = SentryBooth,
        ["supply_drop"] = SupplyDrop,
        ["wrapped_pallets"] = WrappedPallets,
        ["drum_rack"] = DrumRack,
        ["fuel_pump_dock"] = FuelPumpDock,
        ["wheelchair_row"] = WheelchairRow,
        ["ornate_lamp"] = OrnateLamp,
        ["tram_stop_shelter"] = TramStopShelter,
    };

    private static int Ground(PixelCanvas c)
        => c.Height - 1;

    private static StreetRamp Foliage(int s)
        => s switch { 0 => StreetPalette.Leaf, 1 => StreetRamp.Hex(0x7a7a34), _ => StreetRamp.Hex(0x5a4a3a) };

    // Boughs left bare, for a tree that died with nobody to water it.
    private static void Boughs(PixelCanvas c, int x, int y, int reach)
    {
        foreach ((int dx, int dy) in new[] { (-reach, -18), (reach, -22), (-reach / 2, -30), (reach / 2, -34), (0, -38) })
        {
            c.Line(x, y, x + dx, y + dy, StreetPalette.Bark.Mid, 2);
            c.Line(x + (dx / 2), y + (dy / 2), x + (dx / 2) + (dx > 0 ? 8 : -8), y + (dy / 2) - 8, StreetPalette.Bark.Dark, 1);
        }
    }

    private static void Trunk(PixelCanvas c, int x, int gy, int w, int h, StreetRamp bark)
    {
        StreetPaint.Cyl(c, x, gy - h, w, h, bark);
        c.Rect(x - 2, gy - 3, w + 4, 3, bark.Dark);
    }

    public static void MapleTree(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp leaf = s switch { 2 => StreetRamp.Hex(0xb8602a), 5 => StreetRamp.Hex(0x7a9a3a), _ => Foliage(s) };
        StreetFoliage.Trunk(c, r, 35, gy, 7, 40, StreetPalette.Bark);
        StreetFoliage.Bough(c, r, 37, gy - 34, 19, gy - 56, 3, StreetPalette.Bark);
        StreetFoliage.Bough(c, r, 40, gy - 36, 58, gy - 58, 3, StreetPalette.Bark);
        StreetFoliage.Bough(c, r, 38, gy - 38, 39, gy - 70, 3, StreetPalette.Bark);
        if (s is 3 or 4)
        {
            StreetFoliage.Bough(c, r, 36, gy - 30, 10, gy - 42, 2, StreetPalette.Bark);
            StreetFoliage.Bough(c, r, 41, gy - 30, 66, gy - 44, 2, StreetPalette.Bark);
            StreetFoliage.Bough(c, r, 20, gy - 54, 16, gy - 76, 2, StreetPalette.Bark);
            StreetFoliage.Bough(c, r, 57, gy - 56, 62, gy - 78, 2, StreetPalette.Bark);
        }

        (int, int, int, int)[] crown = s switch
        {
            3 => [],
            4 => [],
            _ => [(38, 22, 19, 15), (22, 34, 17, 14), (55, 33, 17, 14), (16, 48, 12, 10), (60, 47, 12, 10), (38, 38, 20, 15), (31, 52, 12, 8), (49, 52, 11, 8), (39, 12, 12, 9)],
        };
        StreetFoliage.Crown(c, r, crown, leaf);

        // Half dead: loose sprays of withered leaves still clinging round some bough ends, the sky showing through.
        if (s == 4)
        {
            StreetRamp dry = StreetRamp.Hex(0xa8742e);
            foreach ((int x, int y) in new[] { (13, 40), (62, 38), (27, 24), (20, 51) })
            {
                for (int i = 0; i < 26; i++)
                {
                    float angle = r.Randf() * MathF.Tau;
                    float reach = r.Randf();
                    Color tone = i % 5 == 0 ? dry.Light : i % 2 == 0 ? dry.Mid : dry.Dark;
                    StreetFoliage.Leaf(c, r, x + (int)MathF.Round(MathF.Cos(angle) * reach * 9f), y + (int)MathF.Round(MathF.Sin(angle) * reach * 7f), tone);
                }
            }
        }

        c.Outline(StreetPalette.OutlineLeaf);
    }

    public static void PinePair(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp needle = s == 2 ? StreetRamp.Hex(0x3a5a4a) : s == 1 ? StreetRamp.Hex(0x3c5c30) : StreetRamp.Hex(0x2e5a38);
        foreach ((int cx, int top, int w) in new[] { (19, 3, 34), (43, 21, 28) })
        {
            StreetPaint.Cyl(c, cx - 2, gy - 16, 5, 17, StreetPalette.Bark);
            int tiers = 6;
            int step = (gy - 14 - top) / tiers;

            // From the foot upward, so every tier lies over the one below it.
            for (int tier = tiers - 1; tier >= 0; tier--)
            {
                int y = top + (tier * step);
                int tw = 4 + (tier * ((w / 2) - 5) / (tiers - 1));
                int drop = step + 5;
                for (int dx = -tw; dx <= tw; dx++)
                {
                    float edge = Math.Abs(dx) / (float)tw;
                    int from = y + (int)(edge * (drop - 5));
                    int to = y + (int)(edge * 3f) + drop - 3 + r.RandiRange(-1, 2);
                    Color tone = dx < -(tw / 4) ? needle.Mid : dx < tw / 3 ? needle.Dark : needle.Deep.Mixed(needle.Dark, 0.5f);
                    c.Rect(cx + dx, from, 1, Math.Max(2, to - from), tone);
                    c.Put(cx + dx, to - 1, needle.Deep);
                    if (dx % 3 == 0)
                    {
                        c.Rect(cx + dx, from + 1, 1, 3, dx < 0 ? needle.Light : needle.Mid);
                    }
                }

                for (int i = 0; i < tw / 2; i++)
                {
                    c.Rect(cx - r.RandiRange(1, tw - 1), y + r.RandiRange(3, drop - 2), 2, 1, needle.Light);
                }
            }

            c.Rect(cx, top - 2, 1, 4, needle.Mid);
        }

        c.Outline(StreetPalette.OutlineLeaf);
    }

    public static void BirchClump(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp leaf = s == 1 ? StreetRamp.Hex(0xb8a030) : StreetRamp.Hex(0x7a9a44);
        foreach ((int x, int h) in new[] { (12, 62), (24, 74), (36, 56) })
        {
            c.Rect(x, gy - h, 4, h, StreetPalette.Hex(0xe0dccc));
            for (int y = gy - h + 4; y < gy - 2; y += 6)
            {
                c.Rect(x, y, 2, 1, StreetPalette.Soot);
                c.Rect(x + 2, y + 3, 2, 1, StreetPalette.Soot);
            }

            c.Rect(x + 3, gy - h, 1, h, StreetPalette.Hex(0xa8a494));
            c.Line(x, gy - h + 24, x - 6, gy - h + 14, StreetPalette.Hex(0xc4c0b0), 1);
            c.Line(x + 3, gy - h + 30, x + 10, gy - h + 20, StreetPalette.Hex(0xc4c0b0), 1);
        }

        // Many small ragged clumps with loose leaves round them, so the crowns do not read as three smooth balls.
        foreach ((int x, int h) in new[] { (36, 56), (12, 62), (24, 74) })
        {
            int top = gy - h + 6;
            foreach ((int dx, int dy, int rx, int ry) in new[] { (-5, 10, 6, 4), (6, 8, 7, 5), (-4, 1, 7, 6), (5, -2, 6, 5), (0, -7, 5, 4), (1, 16, 5, 3) })
            {
                StreetPaint.Puff(c, x + 2 + dx, top + dy, rx, ry, leaf);
            }

            for (int i = 0; i < 40; i++)
            {
                int lx = x + 2 + r.RandiRange(-10, 9);
                int ly = top + r.RandiRange(-8, 17);
                c.Rect(lx, ly, 2, 1, i % 4 == 0 ? leaf.Glint : i % 2 == 0 ? leaf.Mid : leaf.Dark);
            }
        }

        c.Outline(StreetPalette.OutlineLeaf);
    }

    public static void FloweringBush(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        if (s == 3)
        {
            // A dead bush is a tangle of twigs, not a smooth brown mound.
            foreach ((int dx, int dy) in new[] { (-17, -9), (-13, -17), (-7, -21), (0, -23), (6, -19), (13, -18), (17, -8) })
            {
                StreetFoliage.Bough(c, r, 20, gy, 20 + dx, gy + dy, 2, StreetPalette.BarkDead);
            }
        }
        else
        {
            StreetRamp leaf = s == 4 ? StreetRamp.Hex(0x7a7a34) : s == 1 ? StreetRamp.Hex(0x557a38) : StreetPalette.Leaf;
            c.Line(14, gy, 11, gy - 6, StreetPalette.Bark.Dark, 1);
            c.Line(20, gy, 21, gy - 7, StreetPalette.Bark.Dark, 1);
            c.Line(26, gy, 29, gy - 6, StreetPalette.Bark.Dark, 1);
            StreetFoliage.Crown(c, r, [(20, gy - 14, 10, 8), (11, gy - 10, 8, 7), (29, gy - 10, 8, 7), (15, gy - 6, 8, 5), (26, gy - 6, 8, 5)], leaf);
        }

        Color[] blooms = [StreetPalette.Hex(0xe85a8a), StreetPalette.Hex(0xf0e0e8), StreetPalette.Hex(0xe8c040), StreetPalette.Hex(0xb04ad0)];
        Color bloom = s == 5 ? StreetPalette.Hex(0xc02a40) : blooms[(s + 1) % blooms.Length];
        for (int i = 0; i < (s == 3 ? 0 : 11); i++)
        {
            int x = r.RandiRange(5, 33);
            int y = gy - r.RandiRange(7, 20);
            if (c.Get(x, y).A < 0.5f)
            {
                continue;
            }

            c.Rect(x - 1, y, 3, 1, bloom);
            c.Rect(x, y - 1, 1, 3, bloom);
            c.Set(x, y, bloom.Lightened(0.35f));
        }

        c.Outline(StreetPalette.OutlineLeaf);
    }

    public static void RoseTrellis(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp wood = s == 1 ? StreetPalette.WoodGrey : StreetPalette.Wood;
        c.Rect(4, gy - 48, 3, 48, wood.Mid);
        c.Rect(c.Width - 8, gy - 48, 3, 48, wood.Mid);
        for (int x = 4; x < c.Width - 5; x++)
        {
            int y = gy - 48 - (int)(8 * Math.Sin((x - 4) * Math.PI / (c.Width - 9)));
            c.Rect(x, y, 1, 3, wood.Light);
        }

        for (int y = gy - 42; y < gy - 6; y += 6)
        {
            c.Line(7, y, c.Width - 8, y + 4, wood.Dark, 1);
        }

        Color bloom = s == 2 ? StreetPalette.Hex(0xf0e0e0) : StreetPalette.Hex(0xc02a40);
        for (int i = 0; i < 26; i++)
        {
            int x = r.RandiRange(4, c.Width - 6);
            int y = gy - r.RandiRange(10, 52);
            c.Rect(x, y, 3, 3, StreetPalette.Leaf.Mid);
            if (i % 3 == 0)
            {
                c.Rect(x, y, 2, 2, bloom);
            }
        }

        c.Outline(StreetPalette.OutlineLeaf);
    }

    public static void WillowTree(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp leaf = StreetRamp.Hex(s switch { 2 => 0x8a8a44, 3 => 0x7a6a4a, 4 => 0xb89a40, 5 => 0x3e6a44, _ => 0x6a8a48 });
        bool dead = s == 3;

        // The strands behind the trunk are the darkest.
        for (int x = 20; x < 66 && !dead; x += 4)
        {
            StreetFoliage.Strand(c, r, x + r.RandiRange(-1, 1), 24, 30 + r.RandiRange(0, 22), (x - 42) / 8, leaf, leaf.Deep.Mixed(leaf.Dark, 0.6f), true);
        }

        StreetFoliage.Trunk(c, r, 38, gy, 9, 46, StreetPalette.Bark);
        StreetFoliage.Bough(c, r, 41, gy - 42, 22, 26, 3, StreetPalette.Bark);
        StreetFoliage.Bough(c, r, 44, gy - 42, 63, 24, 3, StreetPalette.Bark);
        StreetFoliage.Bough(c, r, 42, gy - 44, 43, 12, 3, StreetPalette.Bark);
        if (dead)
        {
            StreetFoliage.Bough(c, r, 22, 28, 18, 21, 2, StreetPalette.Bark);
            StreetFoliage.Bough(c, r, 63, 26, 66, 19, 2, StreetPalette.Bark);
            // Bare withes still hang from the boughs, unevenly and of every length.
            foreach ((int x, int y) in new[] { (17, 23), (21, 27), (25, 28), (31, 31), (37, 36), (43, 14), (48, 32), (55, 30), (60, 27), (64, 24), (67, 22) })
            {
                StreetFoliage.Strand(c, r, x, y, 8 + r.RandiRange(0, 30), (x - 42) / 12, leaf, x % 2 == 0 ? StreetPalette.Bark.Dark : StreetPalette.BarkDead.Mid, false);
            }
        }
        else
        {
            StreetFoliage.Crown(c, r, [(42, 14, 18, 11), (27, 21, 13, 10), (56, 21, 13, 10), (42, 24, 20, 10)], leaf);

            // Strands over the crown's edge, in clumps with sky between them, longest at the sides.
            for (int x = 15; x <= 69; x += 3)
            {
                if (r.Randf() < 0.14f && x is > 20 and < 64)
                {
                    continue;
                }

                int far = Math.Abs(x - 42);
                int top = 18 + (far / 4) + r.RandiRange(0, 8);
                int length = 18 + (far / 2) + r.RandiRange(0, 18);
                Color tone = x < 32 ? (x % 2 == 0 ? leaf.Light : leaf.Mid) : x < 54 ? (x % 2 == 0 ? leaf.Mid : leaf.Dark) : leaf.Dark;
                StreetFoliage.Strand(c, r, x, top, Math.Min(length, gy - 8 - top), (x - 42) / 14, leaf, tone, true);
            }
        }

        c.Outline(StreetPalette.OutlineLeaf);
    }

    public static void Gazebo(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp white = StreetRamp.Of(s == 1 ? StreetPalette.Hex(0x9ab0a0) : StreetPalette.Hex(0xe0dcd0));
        StreetPaint.Slab(c, 4, gy - 8, 72, 8, StreetPalette.WoodGrey);
        for (int i = 0; i < 4; i++)
        {
            c.Rect(8 + (i * 20), gy - 50, 3, 42, white.Mid);
            c.Rect(8 + (i * 20), gy - 50, 1, 42, white.Light);
        }

        c.Rect(8, gy - 28, 64, 2, white.Dark);
        for (int x = 11; x < 70; x += 4)
        {
            c.Rect(x, gy - 26, 1, 16, white.Mid);
        }

        c.Polygon([new(2, gy - 48), new(40, gy - 66), new(78, gy - 48)], StreetPalette.Hex(s == 2 ? 0x7a3a2a : 0x4a5a6a));
        c.Polygon([new(10, gy - 50), new(40, gy - 62), new(70, gy - 50)], StreetPalette.Hex(s == 2 ? 0x9a4a38 : 0x6a7a8a));
        c.Rect(39, gy - 68, 2, 4, white.Mid);
        c.Outline(StreetPalette.Outline);
    }

    public static void BenchPair(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        for (int i = 0; i < 2; i++)
        {
            int x = 2 + (i * 40);
            StreetRamp wood = i == 0 ? StreetPalette.Wood : StreetPalette.WoodGrey;
            c.Rect(x + 2, gy - 12, 3, 12, StreetPalette.Iron.Dark);
            c.Rect(x + 31, gy - 12, 3, 12, StreetPalette.Iron.Dark);
            c.Rect(x, gy - 13, 36, 3, wood.Mid);
            c.Rect(x, gy - 13, 36, 1, wood.Light);
            c.Rect(x, gy - 24, 36, 2, wood.Mid);
            c.Rect(x, gy - 19, 36, 2, wood.Dark);
            c.Rect(x + 3, gy - 24, 2, 11, StreetPalette.Iron.Dark);
            c.Rect(x + 31, gy - 24, 2, 11, StreetPalette.Iron.Dark);
        }

        if (s == 1)
        {
            c.Rect(36, gy - 2, 6, 2, StreetPalette.Soot);
        }

        c.Outline(StreetPalette.Outline);
    }

    public static void RecyclingBins(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        Color[] colors = [StreetPalette.Hex(0x2a5a9a), StreetPalette.Hex(0x2a7a3a), StreetPalette.Hex(0x8a8a90), StreetPalette.Hex(0xd0a020)];
        for (int i = 0; i < 3; i++)
        {
            StreetRamp bin = StreetRamp.Of(colors[(s + i) % colors.Length]);
            int x = 2 + (i * 14);
            StreetPaint.Slab(c, x, gy - 22, 12, 22, bin);
            c.Rect(x - 1, gy - 24, 14, 3, bin.Dark);
            c.Rect(x + 4, gy - 14, 4, 4, StreetPalette.Hex(0xe8e8d8));
            c.Rect(x + 2, gy - 4, 2, 2, StreetPalette.Soot);
        }

        c.Outline(StreetPalette.Outline);
    }

    public static void ChessTables(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        for (int i = 0; i < 2; i++)
        {
            int x = 4 + (i * 28);
            StreetPaint.Cyl(c, x + 9, gy - 14, 4, 14, StreetPalette.Concrete);
            StreetPaint.Slab(c, x, gy - 20, 22, 6, StreetPalette.Concrete);
            for (int k = 0; k < 4; k++)
            {
                for (int j = 0; j < 2; j++)
                {
                    c.Rect(x + 2 + (k * 5), gy - 20 + (j * 3), 5, 3, (k + j) % 2 == 0 ? StreetPalette.Soot : StreetPalette.Hex(0xd8d4c4));
                }
            }

            c.Rect(x - 4, gy - 8, 5, 2, StreetPalette.WoodGrey.Mid);
            c.Rect(x + 21, gy - 8, 5, 2, StreetPalette.WoodGrey.Mid);
            c.Rect(x - 2, gy - 6, 1, 6, StreetPalette.WoodGrey.Dark);
            c.Rect(x + 23, gy - 6, 1, 6, StreetPalette.WoodGrey.Dark);
        }

        c.Outline(StreetPalette.Outline);
    }

    public static void SeesawPair(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        Color[] colors = [StreetPalette.Hex(0xc0463a), StreetPalette.Hex(0x3a6aa0), StreetPalette.Hex(0xd0a020)];
        for (int i = 0; i < 2; i++)
        {
            int cx = 14 + (i * 28);
            StreetPaint.Poly(c, [new(cx - 4, gy), new(cx, gy - 10), new(cx + 4, gy)], 2, StreetPalette.Iron);
            bool tilt = (s + i) % 2 == 0;
            StreetPaint.Stroke(c, cx - 12, tilt ? gy - 14 : gy - 6, cx + 12, tilt ? gy - 6 : gy - 14, 3, StreetRamp.Of(colors[(s + i) % colors.Length]));
            c.Rect(cx - 13, tilt ? gy - 18 : gy - 10, 2, 5, StreetPalette.Iron.Mid);
            c.Rect(cx + 11, tilt ? gy - 10 : gy - 18, 2, 5, StreetPalette.Iron.Mid);
        }

        c.Outline(StreetPalette.Outline);
    }

    public static void MonkeyBars(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp frame = StreetRamp.Of(s == 1 ? StreetPalette.Hex(0xc0463a) : StreetPalette.Hex(0x3a6aa0));
        foreach (int x in new[] { 4, 20, 40, 58 })
        {
            c.Rect(x, gy - 44, 3, 44, frame.Mid);
            c.Rect(x, gy - 44, 1, 44, frame.Light);
        }

        c.Rect(4, gy - 44, 57, 3, frame.Mid);
        for (int x = 8; x < 58; x += 6)
        {
            c.Rect(x, gy - 44, 2, 16, StreetPalette.Steel.Mid);
        }

        for (int y = gy - 36; y < gy - 8; y += 6)
        {
            c.Rect(4, y, 17, 2, StreetPalette.Steel.Mid);
        }

        c.Rect(2, gy - 3, 62, 3, StreetPalette.Hex(0x8a7a5a));
        c.Outline(StreetPalette.Outline);
    }

    public static void Sandbox(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetPaint.Slab(c, 2, gy - 12, 48, 12, StreetPalette.Wood);
        c.Rect(5, gy - 11, 42, 6, StreetPalette.Hex(0xc8b078));
        c.Speckle(5, gy - 11, 42, 6, StreetPalette.Hex(0xc8b078), 7 + s, 0.3f, 0.12f);
        c.Rect(12, gy - 18, 8, 7, StreetPalette.Hex(s == 1 ? 0xd0463a : 0x3a8ad0));
        c.Rect(13, gy - 18, 6, 1, StreetPalette.Hex(0xf0f0e0));
        c.Rect(32, gy - 15, 6, 4, StreetPalette.Hex(0xd0a020));
        c.Line(26, gy - 8, 36, gy - 12, StreetPalette.Soot, 1);
        c.Outline(StreetPalette.Outline);
    }

    public static void ObeliskGrave(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp stone = StreetRamp.Of(s == 1 ? StreetPalette.Hex(0x7a7a80) : StreetPalette.Hex(0xa0a0a0));
        StreetPaint.Slab(c, 2, gy - 8, 24, 8, stone);
        StreetPaint.Slab(c, 5, gy - 16, 18, 8, stone);
        c.Polygon([new(8, gy - 16), new(10, gy - 56), new(14, gy - 62), new(18, gy - 56), new(20, gy - 16)], stone.Mid);
        c.Rect(8, gy - 16, 3, 40, stone.Light);
        c.Rect(17, gy - 50, 3, 34, stone.Dark);
        c.Rect(11, gy - 40, 6, 1, stone.Deep);
        c.Rect(11, gy - 36, 6, 1, stone.Deep);
        if (s == 2)
        {
            StreetPaint.Blotch(c, 14, gy - 30, 5, 8, StreetPalette.Leaf.Dark, r, 0.8f);
        }

        c.Outline(StreetPalette.Outline);
    }

    public static void AngelGrave(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp stone = StreetRamp.Of(s == 1 ? StreetPalette.Hex(0xb0b0b4) : StreetPalette.Hex(0x9a9a9e));
        StreetPaint.Slab(c, 3, gy - 12, 24, 12, stone);
        c.Rect(7, gy - 9, 16, 1, stone.Deep);
        StreetPaint.Slab(c, 9, gy - 24, 12, 12, stone);
        c.Ellipse(11, gy - 38, 8, 9, stone.Mid);
        c.Rect(12, gy - 30, 6, 6, stone.Light);
        c.Polygon([new(10, gy - 28), new(2, gy - 46), new(6, gy - 52), new(12, gy - 34)], stone.Mid);
        c.Polygon([new(20, gy - 28), new(28, gy - 46), new(24, gy - 52), new(18, gy - 34)], stone.Dark);
        c.Rect(13, gy - 36, 1, 1, stone.Deep);
        c.Rect(16, gy - 36, 1, 1, stone.Deep);
        if (s == 2)
        {
            c.Line(8, gy - 48, 4, gy - 42, StreetPalette.Soot, 1);
        }

        c.Outline(StreetPalette.Outline);
    }

    public static void OpenGrave(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        c.Ellipse(4, gy - 12, 40, 12, StreetPalette.Hex(0x5a4430));
        c.Rect(10, gy - 8, 28, 6, StreetPalette.Soot);
        c.Rect(10, gy - 8, 28, 1, StreetPalette.Hex(0x3a2c20));
        c.Polygon([new(2, gy - 4), new(8, gy - 12), new(16, gy - 14), new(20, gy - 4)], StreetPalette.Hex(0x7a5a3a));
        c.Polygon([new(30, gy - 4), new(36, gy - 14), new(46, gy - 10), new(46, gy - 4)], StreetPalette.Hex(0x6a4c32));
        if (s != 1)
        {
            c.Rect(14, gy - 6, 20, 3, StreetPalette.WoodDark.Mid);
            c.Rect(14, gy - 6, 20, 1, StreetPalette.WoodDark.Light);
        }

        c.Rect(40, gy - 20, 2, 12, StreetPalette.Steel.Mid);
        c.Rect(38, gy - 20, 6, 2, StreetPalette.Steel.Dark);
        c.Outline(StreetPalette.Outline);
    }

    public static void SentryBooth(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp wall = StreetRamp.Of(s == 1 ? StreetPalette.Hex(0x6a6a50) : StreetPalette.Hex(0x7a8060));
        StreetPaint.Slab(c, 3, gy - 38, 30, 38, wall);
        c.Rect(6, gy - 34, 24, 14, StreetPalette.Glass.Dark);
        c.Rect(6, gy - 34, 24, 1, StreetPalette.Glass.Light);
        c.Rect(17, gy - 34, 2, 14, wall.Dark);
        c.Rect(0, gy - 44, 36, 6, wall.Dark);
        c.Rect(0, gy - 44, 36, 1, wall.Light);
        c.Rect(5, gy - 16, 12, 16, StreetPalette.Soot);
        c.Rect(26, gy - 14, 4, 4, StreetPalette.Hex(0xc0a020));
        c.Rect(32, gy - 52, 2, 9, StreetPalette.Steel.Mid);
        c.Rect(26, gy - 52, 8, 4, s == 1 ? StreetPalette.Hex(0xb02a2a) : StreetPalette.Hex(0x3a5a3a));
        c.Outline(StreetPalette.Outline);
    }

    public static void SupplyDrop(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp crate = StreetRamp.Of(s == 1 ? StreetPalette.Hex(0x5a6a3a) : StreetPalette.Hex(0x8a7a4a));
        StreetPaint.Slab(c, 6, gy - 22, 36, 22, crate);
        c.Rect(6, gy - 12, 36, 2, crate.Dark);
        c.Rect(22, gy - 22, 2, 22, crate.Dark);
        PixelText.Draw(c, "AID", 10, gy - 19, StreetPalette.Hex(0xf0f0e0));
        c.Rect(32, gy - 20, 6, 6, StreetPalette.Hex(0xc03a34));
        c.Rect(34, gy - 19, 2, 4, StreetPalette.Hex(0xf0f0e0));
        c.Rect(33, gy - 18, 4, 2, StreetPalette.Hex(0xf0f0e0));
        c.Polygon([new(2, gy - 20), new(16, gy - 36), new(34, gy - 34), new(52, gy - 20), new(40, gy - 12), new(8, gy - 10)], StreetPalette.Hex(s == 1 ? 0xd0d0c0 : 0xe08a2a).WithAlpha(0.95f));
        c.Line(16, gy - 36, 14, gy - 22, StreetPalette.Soot, 1);
        c.Line(34, gy - 34, 36, gy - 22, StreetPalette.Soot, 1);
        c.Rect(10, gy - 28, 12, 1, StreetPalette.Hex(0xf0c050));
        c.Rect(6, gy - 22, 36, 22, crate.Mid);
        c.Rect(6, gy - 12, 36, 2, crate.Dark);
        PixelText.Draw(c, "AID", 10, gy - 19, StreetPalette.Hex(0xf0f0e0));
        c.Outline(StreetPalette.Outline);
    }

    public static void WrappedPallets(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        for (int i = 0; i < 2; i++)
        {
            int x = 2 + (i * 29);
            c.Rect(x, gy - 6, 26, 6, StreetPalette.Wood.Mid);
            for (int k = 0; k < 4; k++)
            {
                c.Rect(x + (k * 8), gy - 4, 4, 4, StreetPalette.Soot);
            }

            Color box = i == 0 ? StreetPalette.Hex(0xa08a5a) : StreetPalette.Hex(0x7a8a9a);
            StreetPaint.Slab(c, x + 1, gy - 40 + (i * 8), 24, 34 - (i * 8), StreetRamp.Of(box));
            c.Rect(x + 1, gy - 40 + (i * 8), 24, 34 - (i * 8), box.WithAlpha(0.95f));
            for (int y = gy - 38 + (i * 8); y < gy - 6; y += 5)
            {
                c.Line(x + 1, y, x + 24, y + 2, StreetPalette.Hex(0xe8f0f4), 1);
            }

            c.Rect(x + 4, gy - 28, 8, 6, StreetPalette.Hex(0xe8e4d4));
        }

        c.Outline(StreetPalette.Outline);
    }

    public static void DrumRack(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        c.Rect(2, gy - 20, 60, 3, StreetPalette.Iron.Mid);
        c.Rect(2, gy - 38, 3, 38, StreetPalette.Iron.Dark);
        c.Rect(c.Width - 6, gy - 38, 3, 38, StreetPalette.Iron.Dark);
        c.Rect(2, gy - 38, 60, 2, StreetPalette.Iron.Mid);
        Color[] colors = [StreetPalette.Hex(0x2a6aa0), StreetPalette.Hex(0xc0463a), StreetPalette.Hex(0xd0a020), StreetPalette.Hex(0x3a7a4a)];
        for (int row = 0; row < 2; row++)
        {
            for (int i = 0; i < 4; i++)
            {
                StreetRamp drum = StreetRamp.Of(colors[(s + i + row) % colors.Length]);
                StreetPaint.Cyl(c, 7 + (i * 13), gy - 19 - (row * 18), 11, 17, drum);
                c.Rect(7 + (i * 13), gy - 13 - (row * 18), 11, 1, drum.Dark);
                c.Rect(7 + (i * 13), gy - 7 - (row * 18), 11, 1, drum.Dark);
            }
        }

        c.Outline(StreetPalette.Outline);
    }

    public static void FuelPumpDock(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetPaint.Slab(c, 2, gy - 6, 36, 6, StreetPalette.WoodGrey);
        for (int x = 4; x < 36; x += 8)
        {
            c.Rect(x, gy - 6, 1, 6, StreetPalette.WoodDark.Dark);
        }

        StreetRamp pump = StreetRamp.Of(s == 1 ? StreetPalette.Hex(0xd0a020) : StreetPalette.Hex(0xb02a24));
        StreetPaint.Slab(c, 12, gy - 40, 16, 34, pump);
        c.Rect(14, gy - 36, 12, 10, StreetPalette.Soot);
        c.Rect(15, gy - 35, 10, 4, StreetPalette.Hex(0x8ab070));
        c.Rect(14, gy - 24, 12, 2, StreetPalette.Steel.Mid);
        c.Line(28, gy - 32, 34, gy - 22, StreetPalette.Soot, 2);
        c.Rect(32, gy - 24, 4, 6, StreetPalette.Iron.Mid);
        c.Rect(10, gy - 44, 20, 4, pump.Dark);
        c.Rect(0, gy - 20, 3, 14, StreetPalette.WoodDark.Mid);
        c.Outline(StreetPalette.Outline);
    }

    public static void WheelchairRow(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        for (int i = 0; i < 3; i++)
        {
            int x = 2 + (i * 17);
            c.Ellipse(x, gy - 14, 13, 13, StreetPalette.Soot);
            c.Ellipse(x + 2, gy - 12, 9, 9, StreetPalette.Steel.Dark);
            c.Rect(x + 6, gy - 8, 1, 1, StreetPalette.Steel.Light);
            c.Rect(x + 1, gy - 22, 2, 14, StreetPalette.Iron.Mid);
            c.Rect(x + 1, gy - 22, 6, 2, StreetPalette.Iron.Mid);
            c.Rect(x + 4, gy - 14, 10, 3, i == 1 && s == 1 ? StreetPalette.Hex(0xc0463a) : StreetPalette.Hex(0x3a5a8a));
            c.Rect(x + 10, gy - 6, 4, 2, StreetPalette.Iron.Mid);
        }

        c.Outline(StreetPalette.Outline);
    }

    public static void OrnateLamp(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp iron = StreetRamp.Of(s == 1 ? StreetPalette.Hex(0x2a4a3a) : StreetPalette.Hex(0x22242c));
        StreetPaint.Slab(c, 3, gy - 8, 12, 8, iron);
        StreetPaint.Cyl(c, 7, gy - 60, 4, 54, iron);
        c.Rect(5, gy - 24, 8, 2, iron.Light);
        c.Rect(5, gy - 40, 8, 2, iron.Light);
        c.Line(9, gy - 60, 3, gy - 68, iron.Mid, 1);
        c.Line(9, gy - 60, 14, gy - 68, iron.Mid, 1);
        for (int i = 0; i < 2; i++)
        {
            int x = i == 0 ? 2 : 13;
            c.Rect(x, gy - 78, 3, 10, StreetPalette.Hex(0xc8b878).WithAlpha(0.9f));
            c.Rect(x - 1, gy - 80, 5, 2, iron.Mid);
        }

        c.Rect(7, gy - 84, 4, 24, iron.Mid);
        c.Rect(6, gy - 86, 6, 3, iron.Light);
        c.Outline(StreetPalette.Outline);
    }

    public static void TramStopShelter(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp frame = StreetRamp.Of(s == 1 ? StreetPalette.Hex(0x2a5a4a) : StreetPalette.Hex(0x3a3e4a));
        c.Rect(2, gy - 44, 3, 44, frame.Mid);
        c.Rect(c.Width - 6, gy - 44, 3, 44, frame.Mid);
        c.Rect(0, gy - 48, c.Width, 5, frame.Dark);
        c.Rect(0, gy - 48, c.Width, 1, frame.Light);
        c.Rect(5, gy - 42, c.Width - 11, 26, StreetPalette.Glass.Dark.WithAlpha(0.8f));
        c.Rect(5, gy - 42, c.Width - 11, 1, StreetPalette.Glass.Light);
        for (int x = 18; x < c.Width - 6; x += 20)
        {
            c.Rect(x, gy - 42, 1, 26, frame.Dark);
        }

        c.Rect(10, gy - 14, c.Width - 20, 3, StreetPalette.Wood.Mid);
        c.Rect(12, gy - 11, 2, 10, frame.Dark);
        c.Rect(c.Width - 14, gy - 11, 2, 10, frame.Dark);
        c.Rect(12, gy - 54, 20, 6, StreetPalette.Soot);
        PixelText.Draw(c, "TRAM", 14, gy - 53, StreetPalette.Hex(0xe0c050));
        if (s == 2)
        {
            c.Line(30, gy - 40, 44, gy - 22, StreetPalette.Glass.Deep, 1);
        }

        c.Outline(StreetPalette.Outline);
    }
}
