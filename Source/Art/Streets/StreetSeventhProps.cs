namespace Markwardt.ZombieSurvival;

/// <summary>Painters of the sixth round street props for the city districts and the suburbs: a subway entrance, a steam stack, tree planters, a ticker, a limousine wreck, bike racks, a parking gate, a sculpture, a coffee cart, a basketball hoop, a shed, a clothesline and the medical triage gear.</summary>
internal static partial class StreetSeventhProps
{
    /// <summary>Maps prop ids to their painters; the second half is in <see cref="StreetSeventhFarProps"/>.</summary>
    public static readonly Dictionary<string, Action<PixelCanvas, RandomNumberGenerator, int>> Painters = new()
    {
        ["subway_entrance"] = SubwayEntrance,
        ["steam_stack"] = SteamStack,
        ["planter_trees"] = PlanterTrees,
        ["stock_ticker"] = StockTicker,
        ["limo_wreck"] = LimoWreck,
        ["bike_rack_full"] = BikeRackFull,
        ["parking_gate"] = ParkingGate,
        ["art_sculpture"] = ArtSculpture,
        ["coffee_cart"] = CoffeeCart,
        ["basketball_hoop"] = BasketballHoop,
        ["garden_shed"] = GardenShed,
        ["clothesline_yard"] = ClotheslineYard,
        ["triage_board"] = TriageBoard,
        ["biohazard_bins"] = BiohazardBins,
        ["defib_post"] = DefibPost,
    };

    private static int Ground(PixelCanvas c)
        => c.Height - 1;

    private static void Wheel(PixelCanvas c, int cx, int gy, int d)
    {
        c.Ellipse(cx - (d / 2), gy - d + 1, d, d, StreetPalette.Soot);
        c.Ellipse(cx - (d / 2) + 2, gy - d + 3, d - 4, d - 4, StreetPalette.Steel.Dark);
        c.Set(cx - 1, gy - (d / 2), StreetPalette.Steel.Light);
    }

    public static void SubwayEntrance(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp rail = StreetRamp.Hex(s == 1 ? 0x2c5a3c : 0x2a2e3a);
        StreetRamp stone = StreetPalette.Concrete;
        StreetPaint.Slab(c, 2, gy - 8, 56, 8, stone);
        for (int i = 0; i < 5; i++)
        {
            c.Rect(6 + (i * 10), gy - 7, 8, 1, stone.Dark);
        }

        c.Rect(8, gy - 8, 44, 3, StreetPalette.Soot);
        c.Rect(10, gy - 9, 40, 1, StreetPalette.Steel.Dark);
        c.Rect(3, gy - 36, 3, 30, rail.Dark);
        c.Rect(54, gy - 36, 3, 30, rail.Dark);
        c.Rect(3, gy - 36, 1, 30, rail.Light);
        c.Rect(54, gy - 36, 1, 30, rail.Light);
        for (int x = 6; x < 54; x += 4)
        {
            c.Rect(x, gy - 30, 1, 22, rail.Mid);
        }

        c.Rect(3, gy - 38, 54, 3, rail.Mid);
        c.Rect(3, gy - 38, 54, 1, rail.Light);
        StreetPaint.Slab(c, 12, gy - 54, 36, 14, StreetRamp.Hex(0x4a4a54));
        c.Ellipse(15, gy - 52, 10, 10, StreetPalette.Hex(0xe0d8c0));
        c.Ellipse(16, gy - 51, 8, 8, rail.Dark);
        PixelText.Draw(c, "M", 18, gy - 50, StreetPalette.Hex(0xf0e8d0));
        PixelText.Draw(c, "METRO", 27, gy - 50, StreetPalette.Hex(0xd8d0b8));
        c.Rect(26, gy - 44, 20, 1, StreetPalette.Hex(0xb8b098));
        c.Outline(StreetPalette.Outline);
    }

    public static void SteamStack(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp white = StreetRamp.Hex(0xd8d4cc);
        StreetRamp orange = StreetRamp.Hex(s == 2 ? 0xc8a02a : 0xd0602c);
        StreetPaint.Slab(c, 3, gy - 6, 16, 6, StreetPalette.Concrete);
        for (int y = 0; y < 5; y++)
        {
            StreetRamp band = y % 2 == 0 ? white : orange;
            StreetPaint.Cyl(c, 6, gy - 12 - (y * 10), 10, 10, band);
        }

        // The rain cap stands over the mouth on two struts.
        c.Rect(7, gy - 61, 1, 9, StreetPalette.Steel.Dark);
        c.Rect(14, gy - 61, 1, 9, StreetPalette.Steel.Dark);
        StreetPaint.Cyl(c, 4, gy - 66, 14, 5, StreetPalette.Steel);
        c.Rect(7, gy - 66, 8, 2, StreetPalette.Soot);
        c.Outline(StreetPalette.Outline);
    }

    public static void PlanterTrees(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp stone = StreetRamp.Hex(s == 1 ? 0x8a7a68 : 0x9a9a9c);
        for (int i = 0; i < 2; i++)
        {
            int x = 3 + (i * 40);
            int trunkX = x + 18;
            StreetPaint.Slab(c, x, gy - 14, 38, 14, stone);
            c.Rect(x + 2, gy - 14, 34, 3, StreetPalette.WoodDark.Mid);
            c.Rect(trunkX, gy - 38, 3, 24, StreetPalette.BarkDead.Mid);
            c.Rect(trunkX, gy - 38, 1, 24, StreetPalette.BarkDead.Light);
            c.Line(trunkX + 1, gy - 28, trunkX - 7, gy - 38, StreetPalette.BarkDead.Mid, 1);
            c.Line(trunkX + 2, gy - 32, trunkX + 10, gy - 44, StreetPalette.BarkDead.Mid, 1);
            c.Line(trunkX + 1, gy - 36, trunkX + 2, gy - 48, StreetPalette.BarkDead.Mid, 1);
            int leaves = i == 0 ? 7 : 3;
            for (int k = 0; k < leaves; k++)
            {
                c.Set(trunkX + r.RandiRange(-8, 10), gy - r.RandiRange(34, 48), r.Randf() < 0.5f ? StreetPalette.Leaf.Dark : StreetPalette.Hex(0x8a7a3a));
            }
        }

        c.Outline(StreetPalette.OutlineLeaf);
    }

    public static void StockTicker(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetPaint.Cyl(c, 12, gy - 34, 6, 34, StreetPalette.IronDark);
        StreetPaint.Slab(c, 8, gy - 4, 14, 4, StreetPalette.Concrete);
        StreetPaint.Slab(c, 1, gy - 64, 28, 30, StreetPalette.IronDark);
        c.Rect(3, gy - 62, 24, 26, StreetPalette.Soot);
        Color up = StreetPalette.Hex(0x3a9a5a).Mixed(StreetPalette.Soot, 0.3f);
        Color down = StreetPalette.Hex(0xa83a34).Mixed(StreetPalette.Soot, 0.3f);
        for (int row = 0; row < 4; row++)
        {
            int y = gy - 60 + (row * 6);
            c.Rect(5, y, 8, 1, StreetPalette.Hex(0x6a6a70));
            c.Rect(15, y, 5, 1, row % 2 == s % 2 ? up : down);
            c.Rect(21, y, 4, 1, row % 2 == s % 2 ? up : down);
            c.Set(15 + row, y + 2, StreetPalette.Hex(0x5a5a62));
        }

        c.Outline(StreetPalette.Outline);
    }

    public static void LimoWreck(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp body = StreetRamp.Of(s % 2 == 0 ? StreetPalette.Hex(0x22222c) : StreetPalette.Hex(0xe0dccc));
        StreetPaint.Slab(c, 3, gy - 22, 124, 16, body);
        c.Polygon([new(24, gy - 22), new(32, gy - 32), new(100, gy - 32), new(112, gy - 22)], body.Mid);
        c.Polygon([new(28, gy - 22), new(34, gy - 30), new(52, gy - 30), new(52, gy - 22)], StreetPalette.Glass.Dark);
        for (int i = 0; i < 3; i++)
        {
            c.Rect(56 + (i * 16), gy - 30, 13, 8, StreetPalette.Glass.Dark);
            c.Rect(57 + (i * 16), gy - 29, 11, 6, StreetPalette.Glass.Mid);
        }

        c.Rect(3, gy - 12, 124, 2, body.Dark);
        c.Rect(4, gy - 14, 8, 3, StreetPalette.Hex(0xe0b050));
        c.Rect(116, gy - 14, 8, 3, StreetPalette.RedLight);
        c.Rect(40, gy - 17, 4, 1, StreetPalette.Steel.Light);
        c.Rect(86, gy - 17, 4, 1, StreetPalette.Steel.Light);
        c.Line(20, gy - 21, 30, gy - 15, StreetPalette.Soot, 1);
        Wheel(c, 28, gy, 12);
        Wheel(c, 66, gy, 12);
        Wheel(c, 104, gy, 12);
        c.Outline(StreetPalette.Outline);
    }

    public static void BikeRackFull(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp tube = StreetPalette.Steel;
        for (int i = 0; i < 4; i++)
        {
            int x = 4 + (i * 12);
            if ((i + s) % 4 != 3)
            {
                StreetRamp paint = StreetRamp.Of(StreetPalette.CarPaints[(i + (s * 3)) % StreetPalette.CarPaints.Length]);
                Wheel(c, x + 4, gy - 1, 10);
                Wheel(c, x + 15, gy - 1, 10);
                c.Line(x + 4, gy - 6, x + 9, gy - 14, paint.Mid, 1);
                c.Line(x + 9, gy - 14, x + 15, gy - 6, paint.Mid, 1);
                c.Line(x + 4, gy - 6, x + 15, gy - 6, paint.Dark, 1);
                c.Rect(x + 7, gy - 16, 4, 1, StreetPalette.Soot);
                c.Line(x + 14, gy - 14, x + 15, gy - 6, tube.Dark, 1);
                c.Rect(x + 13, gy - 15, 4, 1, StreetPalette.Soot);
            }
        }

        c.Rect(2, gy - 20, 1, 20, tube.Mid);
        c.Rect(52, gy - 20, 1, 20, tube.Mid);
        c.Rect(2, gy - 20, 51, 2, tube.Mid);
        c.Rect(2, gy - 20, 51, 1, tube.Light);
        c.Rect(1, gy, 4, 1, tube.Dark);
        c.Rect(50, gy, 4, 1, tube.Dark);
        c.Outline(StreetPalette.Outline);
    }

    public static void ParkingGate(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp booth = StreetRamp.Hex(s == 1 ? 0x4a6a8a : 0xb8a878);
        StreetPaint.Slab(c, 3, gy - 38, 22, 38, booth);
        c.Rect(5, gy - 34, 18, 14, StreetPalette.Glass.Dark);
        c.Rect(6, gy - 33, 16, 12, StreetPalette.Glass.Mid);
        c.Line(8, gy - 22, 12, gy - 32, StreetPalette.Glass.Glint, 1);
        c.Rect(1, gy - 42, 26, 4, StreetPalette.IronDark.Mid);
        c.Rect(1, gy - 42, 26, 1, StreetPalette.IronDark.Light);
        PixelText.Draw(c, "P", 12, gy - 18, StreetPalette.Hex(0xe8e0c8));
        StreetPaint.Slab(c, 30, gy - 28, 8, 28, StreetPalette.IronDark);
        c.Rect(32, gy - 24, 4, 3, StreetPalette.RedLight);
        c.Rect(32, gy - 19, 4, 3, StreetPalette.Hex(0x3a8a4a));
        bool up = s == 2;
        for (int i = 0; i < 8; i++)
        {
            Color stripe = i % 2 == 0 ? StreetPalette.Hex(0xe8e0d0) : StreetPalette.RedLight;
            if (up)
            {
                c.Rect(34 + (i * 2), gy - 30 - (i * 2), 2, 3, stripe);
            }
            else
            {
                c.Rect(38 + (i * 4), gy - 24, 4, 3, stripe);
            }
        }

        c.Rect(64, gy - 14, 4, 14, StreetPalette.IronDark.Mid);
        c.Outline(StreetPalette.Outline);
    }

    public static void ArtSculpture(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp plinth = StreetPalette.Concrete;
        StreetPaint.Slab(c, 4, gy - 10, 26, 10, plinth);
        StreetRamp metal = StreetRamp.Hex(s switch { 0 => 0xb8863a, 1 => 0x6a8aa8, _ => 0x9aa0a8 });
        switch (s)
        {
            case 0:
                c.Ellipse(8, gy - 52, 18, 40, metal.Dark);
                c.Ellipse(11, gy - 48, 12, 32, StreetPalette.Concrete.Dark);
                c.Ellipse(8, gy - 52, 17, 39, metal.Mid);
                c.Ellipse(12, gy - 48, 9, 30, StreetPalette.Glass.Dark.Shadowed(0.2f));
                c.Rect(10, gy - 50, 3, 12, metal.Light);
                break;
            case 1:
                c.Polygon([new(6, gy - 10), new(14, gy - 54), new(18, gy - 54), new(28, gy - 10)], metal.Mid);
                c.Polygon([new(6, gy - 10), new(14, gy - 54), new(16, gy - 54), new(16, gy - 10)], metal.Light);
                c.Rect(22, gy - 36, 8, 3, metal.Dark);
                break;
            default:
                for (int i = 0; i < 4; i++)
                {
                    StreetPaint.Slab(c, 8 + (i % 2 * 6), gy - 22 - (i * 10), 14, 9, StreetRamp.Of(metal.Mid.Mixed(StreetPalette.Hex(0xc05030), i * 0.12f)));
                }

                break;
        }

        c.Outline(StreetPalette.Outline);
    }

    public static void CoffeeCart(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp body = StreetRamp.Hex(s switch { 0 => 0x2e6a5c, 1 => 0x8a3a30, _ => 0x3a4a7a });
        StreetPaint.Slab(c, 4, gy - 24, 36, 16, body);
        c.Rect(4, gy - 24, 36, 3, StreetPalette.Hex(0xe0d4b0));
        c.Rect(8, gy - 20, 12, 8, StreetPalette.Glass.Dark);
        c.Rect(9, gy - 19, 10, 6, StreetPalette.Glass.Mid);
        PixelText.Draw(c, "CAFE", 22, gy - 19, StreetPalette.Hex(0xe8e0c8));
        c.Polygon([new(2, gy - 28), new(8, gy - 42), new(36, gy - 42), new(42, gy - 28)], StreetPalette.Hex(0xe0d4b0));
        for (int i = 0; i < 4; i++)
        {
            c.Polygon([new(2 + (i * 10), gy - 28), new(8 + (i * 7), gy - 42), new(15 + (i * 7), gy - 42), new(12 + (i * 10), gy - 28)], i % 2 == 0 ? body.Mid : StreetPalette.Hex(0xe8dcc0));
        }

        c.Rect(6, gy - 28, 34, 2, body.Dark);
        c.Rect(5, gy - 9, 3, 9, StreetPalette.Steel.Dark);
        c.Rect(36, gy - 9, 3, 9, StreetPalette.Steel.Dark);
        Wheel(c, 12, gy, 7);
        Wheel(c, 32, gy, 7);
        c.Outline(StreetPalette.Outline);
    }

    public static void BasketballHoop(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetPaint.Cyl(c, 28, gy - 62, 4, 62, StreetPalette.Steel);
        StreetPaint.Slab(c, 24, gy - 6, 12, 6, StreetPalette.Concrete);
        c.Rect(30, gy - 66, 20, 3, StreetPalette.Steel.Mid);
        StreetPaint.Slab(c, 44, gy - 76, 16, 12, StreetRamp.Hex(0xe8e8e8));
        c.Rect(48, gy - 72, 8, 5, StreetPalette.RedLight);
        c.Rect(49, gy - 71, 6, 3, StreetPalette.Hex(0xe8e8e8));
        c.Ellipse(46, gy - 64, 12, 4, StreetPalette.Hex(0xd8602a));
        for (int i = 0; i < 4; i++)
        {
            c.Line(47 + (i * 3), gy - 62, 49 + (i * 2), gy - 54, StreetPalette.Hex(0xd8d0c0), 1);
        }

        if (s == 1)
        {
            c.Ellipse(33, gy - 14, 8, 8, StreetPalette.Hex(0xc8602a));
            c.Line(33, gy - 10, 40, gy - 10, StreetPalette.Soot, 1);
        }

        c.Outline(StreetPalette.Outline);
    }

    public static void GardenShed(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp wall = StreetRamp.Hex(s switch { 0 => 0x7a8a6a, 1 => 0x9a6a4a, _ => 0x8a9aa8 });
        StreetPaint.Slab(c, 4, gy - 38, 52, 38, wall);
        for (int x = 8; x < 54; x += 5)
        {
            c.Rect(x, gy - 37, 1, 36, wall.Dark);
        }

        c.Polygon([new(0, gy - 36), new(30, gy - 52), new(60, gy - 36)], StreetPalette.WoodDark.Mid);
        c.Polygon([new(0, gy - 36), new(30, gy - 52), new(30, gy - 36)], StreetPalette.WoodDark.Light);
        c.Rect(0, gy - 37, 60, 2, StreetPalette.WoodDark.Dark);
        c.Rect(10, gy - 28, 18, 28, StreetPalette.Wood.Dark);
        c.Rect(11, gy - 27, 16, 27, StreetPalette.Wood.Mid);
        c.Line(11, gy - 27, 26, gy - 1, StreetPalette.Wood.Dark, 1);
        c.Line(26, gy - 27, 11, gy - 1, StreetPalette.Wood.Dark, 1);
        c.Set(24, gy - 14, StreetPalette.Hex(0xe0c060));
        c.Rect(36, gy - 28, 14, 12, StreetPalette.Glass.Dark);
        c.Rect(37, gy - 27, 12, 10, StreetPalette.Glass.Mid);
        c.Rect(42, gy - 27, 1, 10, StreetPalette.Wood.Dark);
        c.Outline(StreetPalette.Outline);
    }

    public static void ClotheslineYard(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        foreach (int x in new[] { 3, 66 })
        {
            StreetPaint.Cyl(c, x, gy - 44, 3, 44, StreetPalette.IronDark);
            c.Rect(x - 4, gy - 42, 11, 2, StreetPalette.IronDark.Mid);
        }

        c.Line(5, gy - 40, 68, gy - 38, StreetPalette.Hex(0xc8c0b0), 1);
        c.Line(5, gy - 33, 68, gy - 31, StreetPalette.Hex(0xc8c0b0), 1);
        Color[] cloth = [StreetPalette.Hex(0xd8d4c8), StreetPalette.Hex(0x6a8ab0), StreetPalette.Hex(0xc87a6a), StreetPalette.Hex(0xe0c870), StreetPalette.Hex(0x7aa070)];
        for (int i = 0; i < 6; i++)
        {
            int x = 9 + (i * 9);
            int w = 6 + ((i + s) % 3);
            int h = 9 + ((i * 3 + s) % 5);
            Color tone = cloth[(i + s) % cloth.Length];
            c.Rect(x, gy - 40 + (i / 3), w, h, tone);
            c.Rect(x, gy - 40 + (i / 3), w, 1, tone.Lightened(0.2f));
            c.Rect(x + w - 1, gy - 40 + (i / 3), 1, h, tone.Shadowed(0.2f));
        }

        for (int i = 0; i < 4; i++)
        {
            int x = 12 + (i * 12);
            c.Rect(x, gy - 33, 5, 11 + (i % 2 * 4), cloth[(i * 2 + s) % cloth.Length].Shadowed(0.05f));
        }

        c.Outline(StreetPalette.Outline);
    }

    public static void TriageBoard(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        c.Rect(6, gy - 24, 3, 24, StreetPalette.WoodDark.Mid);
        c.Rect(43, gy - 24, 3, 24, StreetPalette.WoodDark.Mid);
        StreetPaint.Slab(c, 2, gy - 54, 48, 32, StreetRamp.Hex(0xe0dccc));
        c.Rect(2, gy - 54, 48, 7, StreetPalette.RedLight);
        c.Rect(21, gy - 53, 10, 5, StreetPalette.Hex(0xf0ece0));
        c.Rect(25, gy - 53, 2, 5, StreetPalette.RedLight);
        c.Rect(23, gy - 51, 6, 1, StreetPalette.RedLight);
        Color[] tags = [StreetPalette.Hex(0xc03a34), StreetPalette.Hex(0xe0b830), StreetPalette.Hex(0x3a9a50), StreetPalette.Hex(0x2a2a32)];
        for (int i = 0; i < 4; i++)
        {
            c.Rect(6 + (i * 11), gy - 44, 9, 6, tags[i]);
            c.Rect(6 + (i * 11), gy - 44, 9, 1, tags[i].Lightened(0.25f));
            for (int k = 0; k < 3 + ((i + s) % 3); k++)
            {
                c.Rect(7 + (i * 11), gy - 36 + (k * 3), 7, 1, StreetPalette.Hex(0x8a8678));
            }
        }

        c.Outline(StreetPalette.Outline);
    }

    public static void BiohazardBins(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        for (int i = 0; i < 3; i++)
        {
            int x = 2 + (i * 12);
            int h = i == 1 ? 22 : 18 + (s % 2 * 2);
            StreetPaint.Slab(c, x, gy - h, 11, h, StreetRamp.Hex(0xc03a2c));
            c.Rect(x - 1, gy - h - 2, 13, 3, StreetPalette.Hex(0x8a2a22));
            c.Rect(x + 3, gy - h + 5, 5, 5, StreetPalette.Hex(0xe8c030));
            c.Ellipse(x + 3, gy - h + 5, 5, 5, StreetPalette.Hex(0xe8c030));
            c.Set(x + 5, gy - h + 7, StreetPalette.Soot);
            c.Set(x + 4, gy - h + 6, StreetPalette.Soot);
            c.Set(x + 6, gy - h + 6, StreetPalette.Soot);
        }

        c.Rect(2, gy - 4, 34, 1, StreetPalette.Hex(0x5a1a14));
        c.Outline(StreetPalette.Outline);
    }

    public static void DefibPost(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetPaint.Cyl(c, 6, gy - 30, 4, 30, StreetPalette.Steel);
        StreetPaint.Slab(c, 3, gy - 4, 10, 4, StreetPalette.Concrete);
        StreetPaint.Slab(c, 1, gy - 44, 14, 16, StreetRamp.Hex(s == 1 ? 0x3a9a50 : 0xd8d8d0));
        c.Rect(7, gy - 41, 2, 8, StreetPalette.RedLight);
        c.Rect(4, gy - 38, 8, 2, StreetPalette.RedLight);
        c.Rect(3, gy - 31, 10, 1, StreetPalette.Steel.Dark);
        c.Outline(StreetPalette.Outline);
    }
}
