namespace Markwardt.ZombieSurvival;

/// <summary>Painters of the outdoor props that dress the planned districts: army gear, rubble, factory pipes, boats on trailers, stone statuary, hazard barrels and the world event props.</summary>
internal static class StreetDistrictProps
{
    /// <summary>Maps prop ids to their painters.</summary>
    public static readonly Dictionary<string, Action<PixelCanvas, RandomNumberGenerator, int>> Painters = new()
    {
        ["sandbag_wall"] = SandbagWall,
        ["army_truck"] = ArmyTruck,
        ["army_jeep"] = ArmyJeep,
        ["rubble_pile_small"] = RubblePile,
        ["rubble_slab"] = RubbleSlab,
        ["pipe_stack"] = PipeStack,
        ["storage_tank"] = StorageTank,
        ["boat_trailer"] = BoatTrailer,
        ["stone_fountain"] = StoneFountain,
        ["sewer_grate"] = SewerGrate,
        ["subway_sign"] = SubwaySign,
        ["hazard_barrel"] = HazardBarrel,
        ["generator_trailer"] = GeneratorTrailer,
        ["antenna_post"] = AntennaPost,
        ["ambulance_wreck"] = AmbulanceWreck,
        ["hospital_sign"] = HospitalSign,
        ["forklift_st"] = ForkliftStreet,
        ["mooring_post"] = MooringPost,
        ["fishing_net"] = FishingNet,
        ["stone_wall_low"] = StoneWallLow,
        ["monument_obelisk"] = MonumentObelisk,
        ["barbed_wire"] = BarbedWire,
        ["supply_crate"] = SupplyCrate,
        ["flare_plume"] = FlarePlume,
    };

    private static readonly StreetRamp olive = StreetRamp.Hex(0x5a6648);

    private static void Wheel(PixelCanvas c, int cx, int gy, int r)
    {
        StreetPaint.Disc(c, cx - r, gy - (2 * r), 2 * r, 2 * r, StreetPalette.Rubber);
        c.Ellipse(cx - (r / 2), gy - r - (r / 2), r, r, StreetPalette.Steel.Mid);
        c.Set(cx - (r / 2) + 1, gy - r - (r / 2), StreetPalette.Steel.Glint);
    }

    public static void SandbagWall(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        _ = seed;
        int gy = c.Height - 2;
        StreetRamp bag = StreetRamp.Hex(0x9a8a62);
        StreetRamp alt = StreetRamp.Hex(0x86866a);
        for (int row = 0; row < 3; row++)
        {
            int count = 8 - row;
            for (int i = 0; i < count; i++)
            {
                int x = 3 + (row * 6) + (i * 11);
                int y = gy - 9 - (row * 8);
                StreetRamp tone = r.Randf() < 0.3f ? alt : bag;
                StreetPaint.Slab(c, x, y, 12, 9, tone);
                c.Rect(x + 3, y + 4, 6, 1, tone.Deep);
                c.Set(x + 1, y + 1, tone.Glint);
            }
        }

        StreetPaint.Blotch(c, 44, gy - 3, 30, 2, StreetPalette.Soot, r, 0.6f);
        c.Outline(StreetPalette.Outline);
    }

    public static void ArmyTruck(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        _ = seed;
        int gy = c.Height - 2;
        StreetPaint.Slab(c, 2, gy - 12, 126, 5, StreetPalette.IronDark);
        c.Polygon([new(6, gy - 14), new(6, 12), new(8, 6), new(84, 6), new(86, gy - 14)], StreetRamp.Hex(0xc4b890).Mid);
        c.Rect(6, 6, 80, 2, StreetRamp.Hex(0xd8ccb0).Mid);
        for (int x = 14; x < 82; x += 12)
        {
            c.Rect(x, 8, 1, gy - 24, StreetRamp.Hex(0x9a8c68).Mid);
        }

        c.Polygon([new(88, gy - 14), new(88, 24), new(94, 16), new(112, 16), new(124, 32), new(128, gy - 14)], olive.Mid);
        c.Rect(88, 24, 40, 1, olive.Light);
        c.Polygon([new(96, 20), new(110, 20), new(118, 32), new(96, 32)], StreetPalette.Glass.Mid);
        c.Rect(97, 21, 4, 10, StreetPalette.Glass.Light);
        c.Rect(124, 38, 4, 6, StreetPalette.Soot);
        c.Rect(100, gy - 24, 14, 3, olive.Dark);
        c.Rect(46, 24, 10, 10, StreetRamp.Hex(0xe0e0d0).Mid);
        c.Rect(49, 27, 4, 4, StreetPalette.Hex(0x3a5a3a));
        Wheel(c, 24, gy, 10);
        Wheel(c, 50, gy, 10);
        Wheel(c, 108, gy, 10);
        StreetPaint.Blotch(c, 60, gy - 14, 26, 3, StreetPalette.Soot, r, 0.7f);
        c.Outline(StreetPalette.Outline);
    }

    public static void ArmyJeep(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        _ = seed;
        int gy = c.Height - 2;
        c.Polygon([new(4, gy - 6), new(4, gy - 20), new(10, gy - 24), new(20, gy - 24), new(26, gy - 34), new(50, gy - 34), new(56, gy - 24), new(78, gy - 22), new(80, gy - 8), new(76, gy - 6)], olive.Mid);
        c.Polygon([new(28, gy - 32), new(48, gy - 32), new(53, gy - 25), new(27, gy - 25)], StreetPalette.Glass.Mid);
        c.Rect(4, gy - 20, 74, 1, olive.Light);
        c.Rect(4, gy - 10, 74, 2, olive.Dark);
        c.Rect(60, gy - 18, 16, 6, StreetPalette.Soot);
        c.Rect(74, gy - 16, 5, 3, StreetPalette.Hex(0xd8d098));
        c.Rect(8, gy - 28, 14, 1, StreetPalette.Hex(0x3a3a2a));
        Wheel(c, 18, gy, 8);
        Wheel(c, 62, gy, 8);
        StreetPaint.Blotch(c, 40, gy - 12, 20, 3, StreetPalette.Soot, r, 0.7f);
        c.Outline(StreetPalette.Outline);
    }

    public static void RubblePile(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        _ = seed;
        int gy = c.Height - 2;
        StreetRamp[] tones = [StreetPalette.Concrete, StreetPalette.Brick, StreetRamp.Of(StreetPalette.Concrete.Mid.Shadowed(0.2f))];
        for (int i = 0; i < 26; i++)
        {
            int x = r.RandiRange(4, c.Width - 18);
            float peak = 1f - (Math.Abs(x - (c.Width / 2f)) / (c.Width / 2f));
            int y = gy - 4 - (int)(peak * 16f) + r.RandiRange(0, 6);
            int top = Math.Min(y, gy - 4);
            int width = r.RandiRange(5, 14);
            int height = Math.Min(r.RandiRange(4, 9), gy + 1 - top);
            StreetPaint.Slab(c, x, top, width, height, tones[r.RandiRange(0, tones.Length - 1)]);
        }

        StreetPaint.Stroke(c, 20, gy - 10, 30, gy - 24, 1, StreetPalette.Rust);
        StreetPaint.Stroke(c, 38, gy - 8, 44, gy - 20, 1, StreetPalette.Rust);
        c.Outline(StreetPalette.Outline);
    }

    public static void RubbleSlab(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        _ = seed;
        int gy = c.Height - 2;
        c.Polygon([new(4, gy), new(14, gy - 22), new(60, gy - 28), new(68, gy)], StreetPalette.Concrete.Mid);
        c.Polygon([new(14, gy - 22), new(60, gy - 28), new(62, gy - 24), new(16, gy - 18)], StreetPalette.Concrete.Light);
        c.Polygon([new(60, gy - 28), new(68, gy), new(62, gy), new(58, gy - 20)], StreetPalette.Concrete.Dark);
        for (int x = 12; x < 62; x += 10)
        {
            StreetPaint.Stroke(c, x, gy - 20, x + r.RandiRange(-3, 3), gy - 34, 1, StreetPalette.Rust);
        }

        StreetPaint.Crack(c, 30, gy - 24, 14, StreetPalette.Outline, r, 1, 1);
        for (int i = 0; i < 8; i++)
        {
            int x = r.RandiRange(2, c.Width - 14);
            int y = gy - r.RandiRange(1, 6);
            int width = r.RandiRange(4, 11);
            int height = Math.Min(r.RandiRange(3, 6), gy + 1 - y);
            StreetPaint.Slab(c, x, y, width, height, r.Randf() < 0.5f ? StreetPalette.Concrete : StreetPalette.Brick);
        }

        c.Outline(StreetPalette.Outline);
    }

    public static void PipeStack(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        _ = seed;
        int gy = c.Height - 2;
        StreetRamp[] tones = [StreetPalette.Steel, StreetPalette.Rust, StreetRamp.Hex(0x6a7a8a)];
        StreetPaint.Slab(c, 2, gy - 3, 80, 4, StreetPalette.WoodDark);
        for (int row = 0; row < 3; row++)
        {
            int count = 5 - row;
            for (int i = 0; i < count; i++)
            {
                int x = 6 + (row * 7) + (i * 14);
                int y = gy - 4 - ((row + 1) * 8);
                StreetPaint.Disc(c, x, y, 13, 9, tones[(i + row) % tones.Length]);
                c.Ellipse(x + 3, y + 2, 7, 5, StreetPalette.Soot);
            }
        }

        StreetPaint.Blotch(c, 40, gy - 10, 28, 3, StreetPalette.RustDeep.Mid, r, 0.7f);
        c.Outline(StreetPalette.Outline);
    }

    public static void StorageTank(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        _ = seed;
        int gy = c.Height - 2;
        StreetRamp tank = StreetRamp.Hex(0x8a8e96);
        StreetPaint.Slab(c, 5, gy - 6, 6, 8, StreetPalette.IronDark);
        StreetPaint.Slab(c, 35, gy - 6, 6, 8, StreetPalette.IronDark);
        StreetPaint.Cyl(c, 3, 14, 40, gy - 18, tank);
        c.Ellipse(3, 8, 40, 14, tank.Light);
        c.Ellipse(5, 10, 36, 9, tank.Dark);
        c.Rect(3, 30, 40, 2, tank.Dark);
        c.Rect(3, 48, 40, 2, tank.Dark);
        StreetPaint.Slab(c, 40, 20, 4, 46, StreetPalette.Iron);
        for (int y = 24; y < 64; y += 4)
        {
            c.Rect(38, y, 8, 1, StreetPalette.Steel.Light);
        }

        c.Rect(18, 36, 10, 8, StreetPalette.Hex(0xc8a030));
        c.Rect(21, 38, 4, 4, StreetPalette.Soot);
        StreetPaint.Blotch(c, 20, 56, 14, 4, StreetPalette.Rust.Mid, r, 0.8f);
        c.Outline(StreetPalette.Outline);
    }

    public static void BoatTrailer(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        _ = seed;
        int gy = c.Height - 2;
        StreetRamp hull = StreetRamp.Hex(0xd8d4c8);
        StreetRamp stripe = StreetRamp.Hex(0x2f5a8a);
        c.Polygon([new(6, gy - 28), new(96, gy - 28), new(108, gy - 36), new(100, gy - 12), new(14, gy - 10)], hull.Mid);
        c.Polygon([new(6, gy - 28), new(96, gy - 28), new(108, gy - 36), new(104, gy - 24), new(8, gy - 22)], hull.Light);
        c.Polygon([new(8, gy - 20), new(102, gy - 20), new(100, gy - 12), new(14, gy - 10)], stripe.Mid);
        c.Rect(22, gy - 40, 38, 14, StreetPalette.Glass.Mid);
        c.Polygon([new(22, gy - 40), new(60, gy - 40), new(66, gy - 28), new(18, gy - 28)], StreetRamp.Hex(0xc8c4b8).Mid);
        c.Rect(26, gy - 37, 30, 6, StreetPalette.Glass.Dark);
        c.Rect(30, gy - 47, 3, 8, StreetPalette.Iron.Mid);
        StreetPaint.Slab(c, 4, gy - 8, 104, 4, StreetPalette.IronDark);
        StreetPaint.Stroke(c, 4, gy - 8, 2, gy - 14, 2, StreetPalette.Iron);
        Wheel(c, 44, gy - 1, 7);
        Wheel(c, 60, gy - 1, 7);
        StreetPaint.Blotch(c, 56, gy - 18, 30, 3, stripe.Deep, r, 0.7f);
        c.Outline(StreetPalette.Outline);
    }

    public static void StoneFountain(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        _ = seed;
        int gy = c.Height - 2;
        StreetRamp stone = StreetRamp.Hex(0x9a968c);
        c.Ellipse(2, gy - 14, 52, 14, stone.Dark);
        c.Ellipse(4, gy - 15, 48, 12, stone.Mid);
        c.Ellipse(8, gy - 13, 40, 8, StreetRamp.Hex(0x4a6a6a).Dark);
        c.Ellipse(11, gy - 12, 22, 4, StreetRamp.Hex(0x6a8a8a).Mid);
        StreetPaint.Cyl(c, 24, 14, 8, gy - 20, stone);
        c.Ellipse(14, 12, 28, 8, stone.Dark);
        c.Ellipse(15, 12, 26, 6, StreetRamp.Hex(0x4a6a6a).Mid);
        StreetPaint.Cyl(c, 26, 0, 4, 14, stone);
        c.Ellipse(22, 0, 12, 5, stone.Light);
        StreetPaint.Blotch(c, 28, gy - 4, 18, 2, StreetPalette.Leaf.Dark, r, 0.7f);
        c.Outline(StreetPalette.Outline);
    }

    public static void SewerGrate(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        _ = seed;
        c.Ellipse(0, 0, 36, 10, StreetPalette.Soot);
        c.Ellipse(1, 1, 34, 8, StreetPalette.IronDark.Mid);
        for (int x = 5; x < 32; x += 4)
        {
            c.Rect(x, 2, 2, 6, StreetPalette.Soot);
        }

        c.Rect(4, 4, 28, 1, StreetPalette.Iron.Light);
        StreetPaint.Blotch(c, 18, 5, 12, 2, StreetPalette.Rust.Mid, r, 0.8f);
    }

    public static void SubwaySign(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        _ = seed;
        int gy = c.Height - 2;
        StreetPaint.Slab(c, 9, 18, 4, gy - 18, StreetPalette.IronDark);
        StreetPaint.Slab(c, 4, gy - 3, 14, 4, StreetPalette.Concrete);
        c.Ellipse(1, 0, 20, 20, StreetPalette.Hex(0x1e3a6a));
        c.Ellipse(3, 2, 16, 16, StreetPalette.Hex(0xe8e4dc));
        c.Rect(7, 6, 2, 8, StreetPalette.Hex(0x1e3a6a));
        c.Rect(13, 6, 2, 8, StreetPalette.Hex(0x1e3a6a));
        c.Rect(9, 7, 1, 3, StreetPalette.Hex(0x1e3a6a));
        c.Rect(12, 7, 1, 3, StreetPalette.Hex(0x1e3a6a));
        c.Rect(10, 9, 2, 2, StreetPalette.Hex(0x1e3a6a));
        StreetPaint.Blotch(c, 11, 16, 7, 2, StreetPalette.Soot, r, 0.6f);
        c.Outline(StreetPalette.Outline);
    }

    public static void HazardBarrel(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        _ = seed;
        int gy = c.Height - 2;
        StreetRamp yellow = StreetRamp.Hex(0xc8a830);
        StreetPaint.Cyl(c, 1, 3, 16, gy - 4, yellow);
        c.Ellipse(1, 0, 16, 7, yellow.Light);
        c.Ellipse(3, 1, 12, 4, yellow.Dark);
        c.Rect(1, 11, 16, 2, yellow.Dark);
        c.Rect(1, 20, 16, 2, yellow.Dark);
        c.Polygon([new(9, 13), new(13, 19), new(5, 19)], StreetPalette.Soot);
        c.Rect(9, 15, 1, 2, yellow.Mid);
        StreetPaint.Blotch(c, 9, gy - 2, 5, 2, StreetPalette.Rust.Mid, r, 0.8f);
        c.Outline(StreetPalette.Outline);
    }

    public static void GeneratorTrailer(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        _ = seed;
        int gy = c.Height - 2;
        StreetPaint.Slab(c, 2, gy - 10, 66, 4, StreetPalette.IronDark);
        StreetPaint.Slab(c, 6, 8, 56, gy - 18, olive);
        for (int x = 10; x < 38; x += 4)
        {
            c.Rect(x, 14, 2, 16, olive.Deep);
        }

        c.Rect(42, 12, 16, 12, StreetPalette.Soot);
        c.Rect(44, 14, 12, 3, StreetPalette.Hex(0x7ae04a));
        c.Rect(44, 19, 3, 3, StreetPalette.RedLight);
        c.Rect(49, 19, 3, 3, StreetPalette.Hex(0xe8d060));
        StreetPaint.Cyl(c, 12, 0, 6, 9, StreetPalette.Steel);
        c.Rect(0, gy - 8, 4, 2, StreetPalette.Iron.Mid);
        Wheel(c, 36, gy - 1, 7);
        StreetPaint.Blotch(c, 30, gy - 14, 20, 3, StreetPalette.Soot, r, 0.7f);
        c.Outline(StreetPalette.Outline);
    }

    public static void AntennaPost(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        _ = seed;
        int gy = c.Height - 2;
        StreetPaint.Slab(c, 5, gy - 3, 10, 4, StreetPalette.Concrete);
        StreetPaint.Slab(c, 9, 8, 2, gy - 10, StreetPalette.Steel);
        for (int y = 14; y < gy - 6; y += 10)
        {
            StreetPaint.Stroke(c, 6, y, 14, y + 8, 1, StreetPalette.Iron);
            StreetPaint.Stroke(c, 14, y, 6, y + 8, 1, StreetPalette.Iron);
        }

        c.Rect(2, 10, 16, 1, StreetPalette.Steel.Mid);
        c.Rect(4, 6, 12, 1, StreetPalette.Steel.Mid);
        c.Rect(6, 3, 8, 1, StreetPalette.Steel.Mid);
        c.Set(10, 1, StreetPalette.RedLight);
        c.Set(10, 0, StreetPalette.Hex(0xe8806a));
        StreetPaint.Blotch(c, 10, gy - 6, 4, 2, StreetPalette.Rust.Mid, r, 0.6f);
        c.Outline(StreetPalette.Outline);
    }

    public static void AmbulanceWreck(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        _ = seed;
        int gy = c.Height - 2;
        StreetRamp white = StreetRamp.Hex(0xd8d8d0);
        c.Polygon([new(4, gy - 6), new(4, 10), new(8, 6), new(70, 6), new(72, 14), new(94, 18), new(108, 30), new(108, gy - 6)], white.Mid);
        c.Rect(4, 10, 66, 1, white.Light);
        c.Rect(6, gy - 14, 100, 4, StreetPalette.Hex(0xb02e30));
        c.Rect(26, 16, 18, 4, StreetPalette.Hex(0xb02e30));
        c.Rect(33, 12, 4, 12, StreetPalette.Hex(0xb02e30));
        c.Polygon([new(76, 18), new(92, 21), new(102, 31), new(76, 31)], StreetPalette.Glass.Dark);
        c.Rect(56, 3, 12, 3, StreetPalette.RedLight);
        c.Rect(62, 14, 2, gy - 28, white.Dark);
        c.Rect(98, 38, 8, 5, StreetPalette.Soot);
        StreetPaint.Blotch(c, 40, 24, 30, 6, white.Mid.Mixed(StreetPalette.Soot, 0.55f), r, 0.6f);
        StreetPaint.Blotch(c, 90, 34, 14, 4, StreetPalette.Blood, r, 0.7f);
        Wheel(c, 22, gy, 9);
        Wheel(c, 84, gy, 9);
        c.Outline(StreetPalette.Outline);
    }

    public static void HospitalSign(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        _ = seed;
        int gy = c.Height - 2;
        StreetPaint.Slab(c, 17, 32, 5, gy - 32, StreetPalette.IronDark);
        StreetPaint.Slab(c, 12, gy - 3, 15, 4, StreetPalette.Concrete);
        StreetPaint.Slab(c, 2, 2, 36, 32, StreetRamp.Hex(0x2f5a8a));
        c.Rect(15, 6, 3, 14, StreetPalette.Hex(0xe8e4dc));
        c.Rect(22, 6, 3, 14, StreetPalette.Hex(0xe8e4dc));
        c.Rect(15, 11, 10, 3, StreetPalette.Hex(0xe8e4dc));
        c.Rect(6, 25, 28, 1, StreetPalette.Hex(0xe8e4dc));
        c.Rect(10, 28, 20, 1, StreetPalette.Hex(0xe8e4dc));
        StreetPaint.Crack(c, 28, 4, 12, StreetPalette.Outline, r, -1, 1);
        c.Outline(StreetPalette.Outline);
    }

    public static void ForkliftStreet(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        _ = seed;
        int gy = c.Height - 2;
        StreetRamp body = StreetRamp.Hex(0xd0a030);
        StreetPaint.Slab(c, 14, gy - 18, 32, 14, body);
        c.Rect(14, gy - 18, 32, 2, body.Light);
        c.Polygon([new(18, gy - 18), new(18, 14), new(22, 10), new(44, 10), new(44, gy - 18)], StreetPalette.Iron.Mid);
        c.Rect(21, 13, 20, 14, StreetPalette.Glass.Dark);
        c.Rect(12, 6, 2, gy - 8, StreetPalette.Iron.Light);
        c.Rect(6, 6, 2, gy - 8, StreetPalette.Iron.Dark);
        c.Rect(6, 6, 8, 2, StreetPalette.Iron.Mid);
        c.Rect(0, gy - 2, 14, 2, StreetPalette.Steel.Mid);
        c.Rect(46, gy - 12, 6, 6, StreetPalette.IronDark.Mid);
        StreetPaint.Slab(c, 24, 4, 14, 6, StreetPalette.Rust);
        Wheel(c, 18, gy, 7);
        Wheel(c, 40, gy, 6);
        StreetPaint.Blotch(c, 30, gy - 8, 12, 3, StreetPalette.Soot, r, 0.6f);
        c.Outline(StreetPalette.Outline);
    }

    public static void MooringPost(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        _ = seed;
        int gy = c.Height - 2;
        StreetPaint.Cyl(c, 3, 8, 8, gy - 8, StreetPalette.IronDark);
        c.Ellipse(1, 3, 12, 8, StreetPalette.Iron.Light);
        c.Ellipse(3, 4, 8, 5, StreetPalette.Iron.Dark);
        c.Ellipse(4, 14, 8, 4, StreetRamp.Hex(0xb09a6a).Mid);
        c.Rect(3, 16, 8, 1, StreetRamp.Hex(0xb09a6a).Dark);
        StreetPaint.Blotch(c, 7, gy - 2, 4, 2, StreetPalette.Rust.Mid, r, 0.6f);
        c.Outline(StreetPalette.Outline);
    }

    public static void FishingNet(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = c.Height - 2;
        StreetRamp net = StreetRamp.Hex(seed % 3 == 1 ? 0x4a7a80 : seed % 3 == 2 ? 0x8a6a4a : 0x6a8a60);

        // A heap of netting: the dark folds first, then the mesh over them as crossed diagonals with the knots lit.
        c.Polygon([new(2, gy), new(7, gy - 9), new(15, gy - 14), new(23, gy - 12), new(31, gy - 17), new(39, gy - 9), new(44, gy)], net.Deep);
        for (int y = gy - 17; y <= gy; y++)
        {
            for (int x = 2; x <= 44; x++)
            {
                if (c.Get(x, y).A < 0.5f)
                {
                    continue;
                }

                int sag = (int)(2f * MathF.Sin((x * 0.35f) + (seed % 5)));
                bool one = ((x + y + sag) % 4) == 0;
                bool two = ((x - y - sag + 64) % 4) == 0;
                if (one && two)
                {
                    c.Put(x, y, net.Glint);
                }
                else if (one)
                {
                    c.Put(x, y, y < gy - 8 ? net.Light : net.Mid);
                }
                else if (two)
                {
                    c.Put(x, y, net.Mid.Mixed(net.Dark, 0.4f));
                }
            }
        }

        // The head rope with its corks and a float or two caught in the folds.
        c.Line(3, gy - 2, 14, gy - 11, StreetPalette.Hex(0xb89a6a), 1);
        c.Line(14, gy - 11, 26, gy - 8, StreetPalette.Hex(0xb89a6a), 1);
        c.Line(26, gy - 8, 40, gy - 3, StreetPalette.Hex(0x9a7a4a), 1);
        foreach ((int x, int y) in new[] { (7, gy - 6), (19, gy - 11), (34, gy - 6) })
        {
            StreetPaint.Disc(c, x, y, 4, 3, StreetRamp.Hex(0xb8783a));
        }

        StreetPaint.Disc(c, 27 + r.RandiRange(-2, 2), gy - 16, 6, 6, StreetRamp.Hex(seed % 2 == 0 ? 0xb8403a : 0xd8d4c8));
        c.Outline(StreetPalette.Outline);
    }

    public static void StoneWallLow(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        _ = seed;
        int gy = c.Height - 2;
        StreetRamp stone = StreetRamp.Hex(0x9a968c);
        StreetPaint.Slab(c, 2, 4, 68, gy - 3, stone);
        for (int y = 8; y < gy; y += 7)
        {
            c.Rect(3, y, 66, 1, stone.Dark);
            for (int x = 3 + ((y / 7 % 2) * 6); x < 68; x += 12)
            {
                c.Rect(x, y, 1, Math.Min(7, gy - y), stone.Dark);
            }
        }

        StreetPaint.Slab(c, 0, 0, 72, 5, StreetRamp.Of(stone.Light));
        StreetPaint.Blotch(c, 20, 14, 8, 3, StreetPalette.Leaf.Dark, r, 0.7f);
        StreetPaint.Crack(c, 48, 6, 16, StreetPalette.Outline, r, 1, 1);
        c.Outline(StreetPalette.Outline);
    }

    public static void MonumentObelisk(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        _ = seed;
        int gy = c.Height - 2;
        StreetRamp stone = StreetRamp.Hex(0x9a968c);
        StreetPaint.Slab(c, 1, gy - 10, 24, 10, stone);
        StreetPaint.Slab(c, 4, gy - 16, 18, 7, stone);
        c.Polygon([new(7, gy - 16), new(10, 8), new(13, 0), new(16, 8), new(19, gy - 16)], stone.Mid);
        c.Polygon([new(7, gy - 16), new(10, 8), new(13, 0), new(13, gy - 16)], stone.Light);
        c.Rect(11, 30, 4, 1, stone.Deep);
        c.Rect(10, 34, 6, 1, stone.Deep);
        c.Rect(11, 38, 4, 1, stone.Deep);
        StreetPaint.Crack(c, 14, 40, 20, StreetPalette.Outline, r, -1, 1);
        StreetPaint.Blotch(c, 13, gy - 4, 9, 2, StreetPalette.Leaf.Dark, r, 0.7f);
        c.Outline(StreetPalette.Outline);
    }

    public static void BarbedWire(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        _ = seed;
        int gy = c.Height - 2;
        for (int row = 0; row < 3; row++)
        {
            int y = gy - 3 - (row * 5);
            int px = 4;
            int py = y;
            for (int x = 4; x < c.Width - 4; x += 4)
            {
                int ny = y + (((x / 4) % 2 == 0) ? -3 : 3);
                c.Line(px, py, x, ny, StreetPalette.Steel.Mid);
                if (r.Randf() < 0.5f)
                {
                    c.Set(x, ny - 1, StreetPalette.Steel.Glint);
                }

                px = x;
                py = ny;
            }
        }

        c.Rect(2, gy - 16, 2, 16, StreetPalette.WoodDark.Mid);
        c.Rect(c.Width - 4, gy - 16, 2, 16, StreetPalette.WoodDark.Mid);
        c.Outline(StreetPalette.Outline);
    }

    public static void SupplyCrate(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        _ = seed;
        int gy = c.Height - 2;
        StreetRamp box = StreetRamp.Hex(0x5a6c4a);
        StreetPaint.Slab(c, 2, 6, 34, gy - 6, box);
        c.Rect(2, 12, 34, 1, box.Dark);
        c.Rect(2, gy - 8, 34, 1, box.Dark);
        c.Rect(5, 6, 2, gy - 6, box.Dark);
        c.Rect(31, 6, 2, gy - 6, box.Dark);
        c.Rect(13, 15, 12, 5, StreetPalette.Hex(0xe8e4dc));
        c.Rect(18, 14, 2, 7, StreetPalette.RedLight);
        c.Rect(15, 17, 8, 1, StreetPalette.RedLight);
        c.Rect(10, 2, 18, 4, StreetRamp.Hex(0xe8e4dc).Mid);
        c.Rect(12, 0, 14, 2, StreetRamp.Hex(0xe8e4dc).Light);
        StreetPaint.Slab(c, 0, gy - 3, 38, 4, StreetPalette.WoodDark);
        StreetPaint.Blotch(c, 20, gy - 6, 12, 2, StreetPalette.Soot, r, 0.6f);
        c.Outline(StreetPalette.Outline);
    }

    public static void FlarePlume(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        _ = seed;
        int cx = c.Width / 2;
        for (int y = c.Height - 3; y > 4; y -= 3)
        {
            float t = 1f - (y / (float)c.Height);
            int radius = 3 + (int)(t * 12f);
            int drift = (int)(MathF.Sin(y * 0.11f) * 5f * t);
            float alpha = 0.55f * (1f - (t * 0.85f));
            Color puff = new Color(0.9f, 0.28f + (t * 0.3f), 0.26f + (t * 0.35f), alpha);
            c.Ellipse(cx + drift - radius, y - (radius / 2), radius * 2, radius, puff);
            c.Ellipse(cx + drift - (radius / 2) + r.RandiRange(-2, 2), y - (radius / 3), radius, Math.Max(2, radius / 2), puff.Lightened(0.25f));
        }

        c.Rect(cx - 1, c.Height - 4, 3, 3, StreetPalette.Hex(0xfff0a0));
        c.Rect(cx - 2, c.Height - 6, 5, 2, StreetPalette.Hex(0xf08a2a));
    }
}
