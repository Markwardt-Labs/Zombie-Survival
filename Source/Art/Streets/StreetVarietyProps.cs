namespace Markwardt.ZombieSurvival;

/// <summary>Painters of the street furniture, stalls, shrines and district set pieces that vary the look of the sidewalks: bus benches, food carts, market stalls, flower boxes, traffic lights, shrines, murals, fountains, camp tents and the gear of the Military, Industrial, Medical and Waterfront districts.</summary>
internal static class StreetVarietyProps
{
    /// <summary>Maps prop ids to their painters.</summary>
    public static readonly Dictionary<string, Action<PixelCanvas, RandomNumberGenerator, int>> Painters = new()
    {
        ["bus_bench"] = BusBench,
        ["news_rack"] = NewsRack,
        ["food_cart"] = FoodCart,
        ["market_stall"] = MarketStall,
        ["flower_box"] = FlowerBox,
        ["traffic_light"] = TrafficLight,
        ["street_clock"] = StreetClock,
        ["memorial_shrine"] = MemorialShrine,
        ["bulletin_board"] = BulletinBoard,
        ["mural_wall"] = MuralWall,
        ["plaza_fountain"] = PlazaFountain,
        ["statue_bust"] = StatueBust,
        ["lobster_traps"] = LobsterTraps,
        ["buoy_cluster"] = BuoyCluster,
        ["tank_trap"] = TankTrap,
        ["sandbag_nest"] = SandbagNest,
        ["crane_base"] = CraneBase,
        ["medical_tent"] = MedicalTent,
        ["gurney_st"] = GurneyStreet,
        ["generator_st"] = GeneratorStreet,
        ["tent_dome"] = TentDome,
        ["cafe_set"] = CafeSet,
        ["police_barrier"] = PoliceBarrier,
        ["arrow_board"] = ArrowBoard,
        ["luggage_heap"] = LuggageHeap,
    };

    private static readonly Color[] flowerColors = [StreetPalette.Hex(0xc8484a), StreetPalette.Hex(0xe0c24a), StreetPalette.Hex(0xe0a0b8), StreetPalette.Hex(0xe8e4d8), StreetPalette.Hex(0x9a6ac0), StreetPalette.Hex(0xd87a3a)];

    private static readonly Color[] cases = [StreetPalette.Hex(0x7a3a34), StreetPalette.Hex(0x3a5a7a), StreetPalette.Hex(0x4a6a4a), StreetPalette.Hex(0x8a6a3a), StreetPalette.Hex(0x5a4a6a), StreetPalette.Hex(0x6a6a70)];

    private static readonly StreetRamp canvasWhite = StreetRamp.Hex(0xb8b4a6);

    private static readonly StreetRamp stone = StreetRamp.Hex(0x8e8e88);

    private static void Wheel(PixelCanvas c, int cx, int gy, int r)
    {
        StreetPaint.Disc(c, cx - r, gy - (2 * r) + 1, 2 * r, 2 * r, StreetPalette.Rubber);
        c.Ellipse(cx - (r / 2), gy - r - (r / 2) + 1, r, r, StreetPalette.Steel.Mid);
    }

    public static void BusBench(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = c.Height - 2;
        Color[] ads = [StreetPalette.Hex(0x3a5a8a), StreetPalette.Hex(0x9a3a34), StreetPalette.Hex(0x3a7a5a)];
        StreetRamp ad = StreetRamp.Of(ads[seed % 3]);
        StreetPaint.Slab(c, 3, 2, 44, 14, ad);
        c.Rect(7, 5, 14, 2, ad.Glint);
        c.Rect(7, 9, 22, 1, ad.Light);
        c.Rect(7, 11, 16, 1, ad.Light);
        c.Ellipse(32, 5, 9, 9, StreetPalette.Hex(0xd8c8a8));
        c.Rect(36, 14, 6, 1, ad.Deep);
        if (seed == 2)
        {
            StreetPaint.Blotch(c, 38, 8, 6, 5, ad.Dark, r, 0.8f);
        }

        c.Rect(6, 16, 2, 4, StreetPalette.IronDark.Mid);
        c.Rect(42, 16, 2, 4, StreetPalette.IronDark.Mid);
        StreetPaint.Slab(c, 2, 19, 46, 4, StreetPalette.WoodGrey);
        c.Rect(3, 21, 44, 1, StreetPalette.WoodGrey.Dark);
        StreetPaint.Slab(c, 5, 23, 3, gy - 22, StreetPalette.Iron);
        StreetPaint.Slab(c, 42, 23, 3, gy - 22, StreetPalette.Iron);
        c.Outline(StreetPalette.Outline);
    }

    public static void NewsRack(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = c.Height - 2;
        StreetRamp body = seed % 2 == 0 ? StreetRamp.Hex(0x3a5a8a) : StreetRamp.Hex(0x9a3a34);
        StreetPaint.Slab(c, 2, 2, 24, gy - 1, body);
        c.Rect(5, 4, 18, 3, StreetPalette.Hex(0xd8d0b8));
        for (int row = 0; row < 3; row++)
        {
            c.Rect(4, 9 + (row * 7), 20, 5, StreetPalette.Soot);
            for (int i = 0; i < 4; i++)
            {
                c.Rect(5 + (i * 5), 10 + (row * 7), 4, 4, StreetPalette.Hex(new[] { 0xd8d0b8, 0xb8483a, 0xd0b050, 0x6a8ab0 }[r.RandiRange(0, 3)]));
            }
        }

        c.Rect(4, gy - 3, 20, 2, body.Deep);
        c.Line(5, 10, 8, 18, StreetPalette.Glass.Light.WithAlpha(0.45f), 1);
        c.Outline(StreetPalette.Outline);
    }

    public static void FoodCart(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = c.Height - 2;
        Color a = new[] { StreetPalette.Hex(0xb8483a), StreetPalette.Hex(0x3a7a5a), StreetPalette.Hex(0xc8a03a) }[seed % 3];
        Color white = StreetPalette.Hex(0xd8d0b8);
        c.Polygon([new(2, 24), new(29, 5), new(56, 24)], a);
        for (int i = -2; i <= 2; i += 2)
        {
            c.Line(29, 6, 29 + (i * 13), 24, white);
        }

        c.Line(29, 6, 4, 24, a.Shadowed(0.2f));
        c.Rect(2, 24, 55, 2, a.Shadowed(0.3f));
        for (int x = 3; x < 56; x += 6)
        {
            c.Rect(x, 26, 3, 2, x % 12 == 3 ? white : a);
        }

        c.Rect(28, 28, 2, 9, StreetPalette.Steel.Mid);
        StreetPaint.Slab(c, 8, 36, 44, 17, StreetPalette.Steel);
        c.Rect(10, 39, 20, 9, StreetPalette.Soot);
        for (int i = 0; i < 4; i++)
        {
            c.Rect(12, 41 + (i * 2), 8 + r.RandiRange(0, 8), 1, StreetPalette.Hex(0x9a9484));
        }

        c.Rect(33, 40, 15, 6, StreetPalette.Iron.Mid);
        StreetPaint.Disc(c, 36, 36, 8, 4, StreetPalette.IronDark);
        c.Rect(8, 52, 44, 2, StreetPalette.Iron.Dark);
        c.Line(2, 33, 8, 40, StreetPalette.Iron.Mid, 2);
        Wheel(c, 16, gy, 6);
        Wheel(c, 42, gy, 6);
        c.Outline(StreetPalette.Outline);
    }

    public static void MarketStall(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = c.Height - 2;
        Color a = new[] { StreetPalette.Hex(0xa83a34), StreetPalette.Hex(0x3a6a8a), StreetPalette.Hex(0x4a7a3a) }[seed % 3];
        Color white = StreetPalette.Hex(0xcfc8b0);
        StreetPaint.Slab(c, 3, 14, 3, gy - 13, StreetPalette.Wood);
        StreetPaint.Slab(c, 68, 14, 3, gy - 13, StreetPalette.Wood);
        for (int x = 2; x < 72; x += 6)
        {
            c.Rect(x, 5, 6, 11, ((x - 2) / 6) % 2 == 0 ? a : white);
            c.Rect(x, 5, 6, 1, (((x - 2) / 6) % 2 == 0 ? a : white).Highlighted(0.2f));
        }

        for (int x = 2; x < 72; x += 6)
        {
            c.Rect(x + 1, 16, 4, 2, ((x - 2) / 6) % 2 == 0 ? a : white);
        }

        c.Rect(2, 14, 70, 1, a.Shadowed(0.3f));
        for (int i = 0; i < 5; i++)
        {
            int x = 9 + (i * 12);
            StreetPaint.Slab(c, x, 31, 11, 8, StreetPalette.Wood);
            Color fruit = StreetPalette.Hex(new[] { 0xc8483a, 0x68a048, 0xd89a3a, 0xc8b84a, 0x8a4a7a }[(i + seed) % 5]);
            for (int f = 0; f < 4; f++)
            {
                c.Rect(x + 1 + (f * 2) + (r.RandiRange(0, 1)), 29 + r.RandiRange(0, 2), 2, 2, fruit);
            }
        }

        StreetPaint.Slab(c, 5, 39, 64, 4, StreetPalette.WoodDark);
        c.Rect(5, 43, 64, gy - 42, a.Shadowed(0.35f));
        c.Rect(5, 43, 64, 1, a);
        for (int x = 7; x < 68; x += 6)
        {
            c.Rect(x, 44, 1, gy - 44, a.Shadowed(0.5f));
        }

        c.Outline(StreetPalette.Outline);
    }

    public static void FlowerBox(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = c.Height - 2;
        bool dead = seed == 2;
        StreetRamp box = seed == 1 ? StreetPalette.Concrete : StreetPalette.Wood;
        StreetPaint.Slab(c, 2, 13, 38, gy - 12, box);
        c.Rect(3, 17, 36, 1, box.Dark);
        c.Rect(3, 11, 36, 3, StreetPalette.Hex(0x3a2a22));
        for (int x = 4; x < 38; x += 3)
        {
            int h = r.RandiRange(4, 7);
            c.Rect(x, 11 - h, 1, h, dead ? StreetPalette.Hex(0x6a5a38) : StreetPalette.Leaf.Mid);
            c.Rect(x - 1, 11 - (h / 2), 1, 1, dead ? StreetPalette.Hex(0x5a4a30) : StreetPalette.Leaf.Light);
            Color bloom = dead ? StreetPalette.Hex(0x7a6a48) : flowerColors[r.RandiRange(0, flowerColors.Length - 1)];
            c.Rect(x - 1, 9 - h, 3, 2, bloom);
            c.Set(x, 8 - h, bloom.Highlighted(0.2f));
        }

        c.Outline(StreetPalette.Outline);
    }

    public static void TrafficLight(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = c.Height - 2;
        StreetPaint.Cyl(c, 6, 28, 4, gy - 27, StreetPalette.Iron);
        StreetPaint.Slab(c, 4, gy - 5, 8, 6, StreetPalette.IronDark);
        StreetPaint.Slab(c, 3, 2, 10, 26, StreetPalette.IronDark);
        Color[] lens = [StreetPalette.Hex(0x6a2a28), StreetPalette.Hex(0x6a5a24), StreetPalette.Hex(0x2a5a34)];
        for (int i = 0; i < 3; i++)
        {
            c.Rect(5, 4 + (i * 8), 6, 6, StreetPalette.Soot);
            c.Rect(6, 5 + (i * 8), 4, 4, i == seed % 3 ? lens[i].Highlighted(0.25f) : lens[i]);
            c.Rect(4, 3 + (i * 8), 8, 1, StreetPalette.Iron.Mid);
        }

        if (seed == 2)
        {
            c.Line(13, 4, 15, 8, StreetPalette.Iron.Dark, 1);
        }

        c.Rect(7, 29, 1, 40, StreetPalette.Steel.Light);
        c.Outline(StreetPalette.Outline);
    }

    public static void StreetClock(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = c.Height - 2;
        StreetPaint.Cyl(c, 7, 20, 4, gy - 19, StreetPalette.IronDark);
        StreetPaint.Slab(c, 4, gy - 9, 10, 10, StreetPalette.IronDark);
        c.Rect(5, gy - 11, 8, 2, StreetPalette.Iron.Mid);
        StreetPaint.Slab(c, 6, 18, 6, 3, StreetPalette.Iron);
        c.Ellipse(1, 2, 16, 16, StreetPalette.Iron.Dark);
        c.Ellipse(2, 3, 14, 14, StreetPalette.Hex(0xcfc6aa));
        c.Ellipse(3, 4, 12, 12, StreetPalette.Hex(0xddd4b8));
        for (int i = 0; i < 12; i++)
        {
            float a = i * MathF.PI / 6f;
            c.Set(9 + (int)MathF.Round(MathF.Sin(a) * 5.5f), 10 - (int)MathF.Round(MathF.Cos(a) * 5.5f), StreetPalette.Soot);
        }

        float h = ((seed * 4f) + 2f) * MathF.PI / 6f;
        float m = (seed * 3f + 7f) * MathF.PI / 6f;
        c.Line(9, 10, 9 + (int)MathF.Round(MathF.Sin(h) * 3f), 10 - (int)MathF.Round(MathF.Cos(h) * 3f), StreetPalette.Soot);
        c.Line(9, 10, 9 + (int)MathF.Round(MathF.Sin(m) * 5f), 10 - (int)MathF.Round(MathF.Cos(m) * 5f), StreetPalette.Soot);
        c.Rect(1, 1, 16, 1, StreetPalette.Iron.Mid);
        c.Outline(StreetPalette.Outline);
    }

    public static void MemorialShrine(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = c.Height - 2;
        StreetPaint.Slab(c, 9, 2, 22, 17, StreetPalette.WoodDark);
        c.Rect(10, 3, 20, 15, StreetPalette.Hex(0x9a7a56));
        for (int i = 0; i < 4; i++)
        {
            int x = 11 + (i * 5);
            int y = 4 + ((i * 3) % 5);
            c.Rect(x, y, 4, 6, StreetPalette.Hex(0xd8d0bc));
            c.Rect(x + 1, y + 1, 2, 3, StreetPalette.Hex(new[] { 0x8a6a5a, 0x6a7a8a, 0x7a5a4a, 0x5a6a5a }[(i + seed) % 4]));
            c.Set(x + 2, y - 1, StreetPalette.RedLight);
        }

        c.Rect(12, 14, 16, 3, StreetPalette.Hex(0xb8483a).Shadowed(0.2f));
        for (int i = 0; i < 7; i++)
        {
            int x = 3 + (i * 5) + r.RandiRange(0, 1);
            int h = r.RandiRange(5, 9);
            Color glass = new[] { StreetPalette.Hex(0xb8a88a), StreetPalette.Hex(0xa87a5a), StreetPalette.Hex(0xc8c0a8) }[i % 3];
            c.Rect(x, gy - h, 4, h + 1, glass);
            c.Rect(x, gy - h, 1, h + 1, glass.Highlighted(0.2f));
            c.Rect(x + 3, gy - h, 1, h + 1, glass.Shadowed(0.3f));
            c.Rect(x + 1, gy - h - 1, 2, 1, StreetPalette.Soot);
        }

        for (int i = 0; i < 3; i++)
        {
            int x = 4 + (i * 14);
            Color f = flowerColors[(i + seed) % flowerColors.Length];
            c.Rect(x, gy - 4, 5, 4, StreetPalette.Leaf.Dark);
            c.Rect(x + 1, gy - 5, 2, 2, f);
            c.Rect(x + 3, gy - 4, 2, 2, f.Highlighted(0.2f));
        }

        StreetPaint.Disc(c, 29, gy - 8, 8, 8, StreetRamp.Hex(0x8a6a4a));
        StreetPaint.Disc(c, 31, gy - 12, 5, 5, StreetRamp.Hex(0x8a6a4a));
        c.Rect(32, gy - 11, 1, 1, StreetPalette.Soot);
        c.Outline(StreetPalette.Outline);
    }

    public static void BulletinBoard(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = c.Height - 2;
        StreetPaint.Slab(c, 6, 24, 3, gy - 23, StreetPalette.Wood);
        StreetPaint.Slab(c, 37, 24, 3, gy - 23, StreetPalette.Wood);
        StreetPaint.Slab(c, 2, 3, 42, 30, StreetPalette.WoodDark);
        c.Rect(4, 5, 38, 26, StreetPalette.Hex(0xa8825a));
        c.Dither(4, 5, 38, 26, StreetPalette.Hex(0xa8825a), StreetPalette.Hex(0x98724a));
        for (int i = 0; i < 8; i++)
        {
            int x = 5 + ((i % 4) * 9) + r.RandiRange(0, 2);
            int y = 6 + ((i / 4) * 12) + r.RandiRange(0, 3);
            Color paper = StreetPalette.Hex(new[] { 0xd8d4c4, 0xe0d070, 0xd88a7a, 0x9ac0d8, 0xd8d4c4 }[(i + seed) % 5]);
            c.Rect(x, y, 7, 9, paper);
            c.Rect(x + 1, y + 2, 5, 1, StreetPalette.Soot.Mixed(paper, 0.4f));
            c.Rect(x + 1, y + 4, 4, 1, StreetPalette.Soot.Mixed(paper, 0.5f));
            c.Rect(x + 1, y + 6, 5, 1, StreetPalette.Soot.Mixed(paper, 0.5f));
            c.Set(x + 3, y, StreetPalette.RedLight);
        }

        c.Rect(2, 33, 42, 1, StreetPalette.WoodDark.Deep);
        c.Outline(StreetPalette.Outline);
    }

    public static void MuralWall(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = c.Height - 2;
        StreetPaint.Slab(c, 2, 4, 74, gy - 3, StreetPalette.Concrete);
        c.Rect(0, 2, 78, 3, StreetPalette.Concrete.Light);
        c.Rect(0, 4, 78, 1, StreetPalette.Concrete.Dark);
        int[][] skies = [[0x3a5a8a, 0x7a7aa8, 0xd88a5a], [0x2a6a6a, 0x5aa08a, 0xe0c870], [0x6a3a6a, 0xb85a7a, 0xe8a85a], [0x2a3a5a, 0x4a6a9a, 0x9ac0d0], [0x7a3a30, 0xc86a3a, 0xe8c060], [0x3a6a4a, 0x7aa060, 0xd0d888], [0x4a3a7a, 0x7a6ab0, 0xd0a0c0], [0x506070, 0x8a9aa8, 0xd0d4d0]];
        Color[] sky = [.. skies[seed % skies.Length].Select(StreetPalette.Hex)];
        int top = 8;
        int bottom = gy - 4;
        int band = (bottom - top) / 3;
        for (int i = 0; i < 3; i++)
        {
            c.Rect(5, top + (i * band), 68, band + 1, sky[i]);
        }

        c.Ellipse(44, bottom - 24, 18, 18, sky[2].Highlighted(0.35f));
        if (seed % 4 == 0 || seed % 4 == 3)
        {
            c.Polygon([new(5, bottom), new(5, bottom - 10), new(16, bottom - 20), new(26, bottom - 12), new(34, bottom - 17), new(46, bottom - 8), new(60, bottom - 14), new(73, bottom - 6), new(73, bottom)], StreetPalette.Hex(0x2a3038));
            for (int i = 0; i < 4; i++)
            {
                int x = 12 + (i * 15) + r.RandiRange(-2, 2);
                c.Ellipse(x, bottom - 14, 4, 4, StreetPalette.Hex(0x16181e));
                c.Rect(x, bottom - 10, 4, 10, StreetPalette.Hex(0x16181e));
                c.Rect(x - 2, bottom - 9, 2, 5, StreetPalette.Hex(0x16181e));
            }
        }
        else
        {
            MuralScene(c, seed % 4, bottom);
        }

        c.Frame(4, 7, 70, bottom - 6, StreetPalette.Hex(0xd8d0b8));
        StreetPaint.Blotch(c, 20 + r.RandiRange(0, 30), 14, 8, 4, StreetPalette.Concrete.Mid, r, 0.9f);
        StreetPaint.Crack(c, 30, 8, 12, StreetPalette.Concrete.Deep, r, 1, 1);
        c.Rect(2, gy - 2, 74, 3, StreetPalette.Concrete.Dark);
        c.Outline(StreetPalette.Outline);
    }

    // A town along the water, or a tree with hands raised to it.
    private static void MuralScene(PixelCanvas c, int scene, int bottom)
    {
        Color dark = StreetPalette.Hex(0x2a3038);
        if (scene == 1)
        {
            int[] heights = [14, 22, 12, 28, 18, 10, 24, 16];
            for (int i = 0; i < heights.Length; i++)
            {
                c.Rect(5 + (i * 9), bottom - heights[i], 8, heights[i], dark);
                c.Rect(7 + (i * 9), bottom - heights[i] + 3, 2, 2, StreetPalette.Hex(0xe0c870));
            }

            return;
        }

        c.Rect(36, bottom - 22, 6, 22, StreetPalette.Hex(0x5a3a2a));
        c.Ellipse(24, bottom - 38, 30, 22, StreetPalette.Hex(0x3a6a3a));
        c.Ellipse(30, bottom - 36, 14, 10, StreetPalette.Hex(0x5a8a48));
        foreach (int x in new[] { 10, 20, 54, 64 })
        {
            c.Rect(x, bottom - 12, 3, 12, dark);
            c.Rect(x - 1, bottom - 16, 5, 5, StreetPalette.Hex(0xc09070));
        }
    }

    public static void PlazaFountain(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = c.Height - 2;
        bool sludge = seed != 1;
        StreetPaint.Slab(c, 3, 38, 90, gy - 37, stone);
        c.Rect(3, 38, 90, 3, stone.Glint);
        c.Rect(5, 41, 86, 7, sludge ? StreetPalette.Hex(0x4a5a42) : StreetPalette.Hex(0x4a6074));
        c.Rect(5, 41, 86, 1, StreetPalette.Hex(0x2a3228));
        for (int x = 8; x < 90; x += 9)
        {
            c.Rect(x, 48, 1, gy - 48, stone.Dark);
        }

        StreetPaint.Cyl(c, 43, 20, 10, 22, stone);
        StreetPaint.Disc(c, 30, 15, 36, 9, stone);
        c.Rect(32, 17, 32, 3, sludge ? StreetPalette.Hex(0x4a5a42) : StreetPalette.Hex(0x4a6074));
        StreetPaint.Cyl(c, 45, 4, 6, 14, stone);
        StreetPaint.Disc(c, 40, 2, 16, 5, stone);
        c.Rect(47, 0, 2, 3, stone.Light);
        StreetPaint.Crack(c, 20, 40, 10, stone.Deep, r, 1, 1);
        StreetPaint.Blotch(c, 70, 52, 7, 2, StreetPalette.Leaf.Dark, r, 0.9f);
        c.Outline(StreetPalette.Outline);
    }

    public static void StatueBust(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = c.Height - 2;
        StreetRamp metal = seed == 1 ? StreetRamp.Hex(0x5a8a78) : stone;
        StreetPaint.Slab(c, 2, 34, 22, gy - 33, StreetPalette.Concrete);
        c.Rect(4, 38, 18, 8, StreetPalette.Concrete.Dark);
        c.Rect(7, 41, 12, 1, StreetPalette.Hex(0xc8c0a8));
        c.Rect(7, 43, 8, 1, StreetPalette.Hex(0xc8c0a8));
        StreetPaint.Slab(c, 0, 30, 26, 5, StreetPalette.Concrete);
        c.Polygon([new(4, 30), new(6, 22), new(20, 22), new(22, 30)], metal.Mid);
        c.Rect(5, 28, 16, 2, metal.Dark);
        c.Ellipse(8, 5, 10, 14, metal.Mid);
        c.Ellipse(8, 5, 6, 8, metal.Light);
        c.Rect(11, 18, 4, 5, metal.Dark);
        c.Rect(9, 10, 3, 1, metal.Deep);
        c.Rect(14, 10, 3, 1, metal.Deep);
        c.Rect(12, 16, 3, 1, metal.Deep);
        if (seed == 2)
        {
            StreetPaint.Blotch(c, 13, 8, 4, 3, StreetPalette.Hex(0xd8d4c8), r, 0.9f);
        }

        c.Outline(StreetPalette.Outline);
    }

    public static void LobsterTraps(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = c.Height - 2;
        (int X, int W)[] cages = [(3, 38), (5 + seed, 32), (8, 26)];
        for (int i = 0; i < cages.Length; i++)
        {
            (int x, int w) = cages[i];
            int y = gy - 11 - (i * 11);
            StreetPaint.Slab(c, x, y, w, 12, StreetPalette.WoodDark);
            c.Rect(x + 2, y + 2, w - 4, 8, StreetPalette.Soot);
            for (int mx = x + 3; mx < x + w - 3; mx += 2)
            {
                for (int my = y + 3; my < y + 9; my += 2)
                {
                    c.Set(mx + (((my - y) / 2) % 2), my, StreetPalette.Steel.Mid);
                }
            }

            c.Rect(x + (w / 2) - 3, y + 4, 6, 3, StreetPalette.Hex(0x6a5a3a));
        }

        c.Line(5, gy - 22, 12, gy - 18, StreetPalette.Hex(0xb8a070), 1);
        StreetPaint.Disc(c, 33, gy - 30, 8, 8, StreetRamp.Hex(0xc8582a));
        StreetPaint.Disc(c, 3, gy - 28, 7, 7, StreetRamp.Hex(0xd8d0b8));
        c.Outline(StreetPalette.Outline);
    }

    public static void BuoyCluster(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = c.Height - 2;
        (int X, int Y, int S, int Rgb)[] buoys = [(2, gy - 13, 14, 0xc8482a), (16, gy - 10, 12, 0xd8d0b8), (6, gy - 24, 12, 0xd8a83a), (20, gy - 22, 10, 0xc8482a)];
        foreach ((int x, int y, int s, int rgb) in buoys)
        {
            StreetPaint.Disc(c, x, y, s, s, StreetRamp.Hex(rgb));
            c.Rect(x + 1, y + (s / 2) - 1, s - 2, 2, StreetPalette.Hex(rgb == 0xd8d0b8 ? 0xc8482a : 0xd8d0b8));
            c.Rect(x + (s / 2) - 1, y - 1, 2, 2, StreetPalette.IronDark.Mid);
        }

        c.Line(8, gy - 20, 22, gy - 3, StreetPalette.Hex(0xb8a070), 1);
        c.Line(8, gy - 3, 28, gy - 2, StreetPalette.Hex(0xa89060), 1);
        c.Outline(StreetPalette.Outline);
    }

    public static void TankTrap(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = c.Height - 2;
        StreetRamp metal = seed == 1 ? StreetPalette.Rust : StreetPalette.Iron;
        StreetPaint.Stroke(c, 6, gy - 1, 31, 6, 5, metal);
        StreetPaint.Stroke(c, 31, gy - 1, 6, 6, 5, StreetRamp.Of(metal.Mid.Shadowed(0.15f)));
        StreetPaint.Stroke(c, 3, 16, 35, 16, 5, StreetPalette.RustDeep);
        for (int i = 0; i < 4; i++)
        {
            c.Set(r.RandiRange(8, 30), r.RandiRange(8, gy - 2), StreetPalette.Rust.Light);
        }

        c.Rect(15, 15, 8, 2, StreetPalette.RustDeep.Light);
        c.Outline(StreetPalette.Outline);
    }

    public static void SandbagNest(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = c.Height - 2;
        StreetRamp bag = StreetRamp.Hex(0x9a8a62);
        StreetRamp alt = StreetRamp.Hex(0x86866a);
        StreetPaint.Slab(c, 38, 11, 6, 6, StreetPalette.IronDark);
        StreetPaint.HCyl(c, 40, 13, 33, 4, StreetPalette.Iron);
        c.Rect(30, 19, 10, 3, StreetPalette.Iron.Dark);
        c.Line(34, 19, 30, gy - 12, StreetPalette.Iron.Mid, 1);
        c.Line(38, 19, 42, gy - 12, StreetPalette.Iron.Mid, 1);
        for (int row = 0; row < 4; row++)
        {
            int count = (row < 2 ? 6 : 5) - (row % 2);
            for (int i = 0; i < count; i++)
            {
                int x = 1 + (row % 2 * 6) + (i * 12);
                int y = gy - 9 - (row * 8);
                StreetRamp tone = r.Randf() < 0.3f ? alt : bag;
                StreetPaint.Slab(c, x, y, 12, 9, tone);
                c.Rect(x + 3, y + 4, 6, 1, tone.Deep);
                c.Set(x + 1, y + 1, tone.Glint);
            }
        }

        c.Outline(StreetPalette.Outline);
    }

    public static void CraneBase(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = c.Height - 2;
        StreetRamp yellow = StreetRamp.Hex(0xc8a028);
        StreetPaint.Slab(c, 4, gy - 14, 48, 15, StreetPalette.Concrete);
        c.Rect(6, gy - 11, 44, 2, StreetPalette.Concrete.Dark);
        c.Rect(2, gy - 16, 52, 3, StreetPalette.Concrete.Light);
        StreetPaint.Slab(c, 14, 14, 4, gy - 30, yellow);
        StreetPaint.Slab(c, 38, 14, 4, gy - 30, yellow);
        for (int y = 16; y < gy - 20; y += 9)
        {
            c.Line(18, y, 38, y + 9, yellow.Dark, 1);
            c.Line(38, y, 18, y + 9, yellow.Mid, 1);
            c.Rect(18, y, 20, 1, yellow.Dark);
        }

        StreetPaint.Slab(c, 10, 6, 36, 8, yellow);
        c.Rect(12, 8, 8, 4, StreetPalette.Glass.Mid);
        StreetPaint.Slab(c, 44, 2, 10, 5, yellow);
        c.Rect(46, 7, 1, 8, StreetPalette.Iron.Mid);
        c.Rect(14, 14, 28, 1, yellow.Deep);
        for (int i = 0; i < 6; i++)
        {
            c.Set(r.RandiRange(4, 50), r.RandiRange(gy - 13, gy), StreetPalette.Hex(0x5a5a58));
        }

        c.Outline(StreetPalette.Outline);
    }

    public static void MedicalTent(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = c.Height - 2;
        Color cross = seed == 1 ? StreetPalette.Hex(0x3a6a8a) : StreetPalette.RedLight;
        StreetPaint.Slab(c, 6, 28, 80, gy - 27, canvasWhite);
        c.Polygon([new(2, 30), new(46, 5), new(90, 30)], canvasWhite.Light);
        c.Polygon([new(46, 5), new(90, 30), new(46, 30)], canvasWhite.Mid);
        c.Line(46, 5, 2, 30, canvasWhite.Dark);
        c.Line(46, 5, 90, 30, canvasWhite.Deep);
        c.Rect(2, 29, 88, 2, canvasWhite.Dark);
        c.Rect(42, 12, 8, 2, cross);
        c.Rect(45, 9, 2, 8, cross);
        c.Rect(34, 38, 26, gy - 37, StreetPalette.Soot);
        c.Polygon([new(34, 38), new(30, gy), new(34, gy)], canvasWhite.Dark);
        c.Polygon([new(60, 38), new(64, gy), new(60, gy)], canvasWhite.Mid);
        StreetPaint.Slab(c, 38, gy - 12, 18, 5, StreetRamp.Hex(0x6a7a8a));
        c.Rect(39, gy - 7, 1, 7, StreetPalette.Iron.Mid);
        c.Rect(54, gy - 7, 1, 7, StreetPalette.Iron.Mid);
        c.Rect(12, 36, 14, 10, cross.Mixed(canvasWhite.Mid, 0.55f));
        c.Rect(18, 38, 2, 6, cross.Mixed(Colors.White, 0.4f));
        c.Rect(15, 40, 8, 2, cross.Mixed(Colors.White, 0.4f));
        StreetPaint.Blotch(c, 72, 46, 5, 3, StreetPalette.Blood, r, 0.8f);
        c.Outline(StreetPalette.Outline);
    }

    public static void GurneyStreet(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = c.Height - 2;
        StreetPaint.Slab(c, 4, 12, 40, 7, StreetRamp.Hex(0xb8bcb4));
        if (seed != 1)
        {
            c.Polygon([new(10, 12), new(16, 6), new(36, 6), new(40, 12)], StreetRamp.Hex(0xc8ccc4).Mid);
            c.Line(16, 6, 36, 6, StreetPalette.Hex(0xe0e4dc));
            StreetPaint.Blotch(c, 26, 9, 5, 3, StreetPalette.Blood, r, 0.7f);
        }

        c.Rect(2, 19, 44, 2, StreetPalette.Steel.Mid);
        c.Rect(2, 19, 44, 1, StreetPalette.Steel.Light);
        c.Rect(4, 9, 1, 10, StreetPalette.Steel.Dark);
        c.Rect(42, 9, 1, 10, StreetPalette.Steel.Dark);
        c.Rect(8, 21, 2, gy - 25, StreetPalette.Steel.Dark);
        c.Rect(38, 21, 2, gy - 25, StreetPalette.Steel.Dark);
        c.Rect(18, 21, 12, 2, StreetPalette.Steel.Dark);
        Wheel(c, 9, gy, 3);
        Wheel(c, 39, gy, 3);
        c.Rect(5, 14, 6, 2, StreetPalette.Hex(0x5a7a9a));
        c.Outline(StreetPalette.Outline);
    }

    public static void GeneratorStreet(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = c.Height - 2;
        StreetRamp body = seed == 1 ? StreetRamp.Hex(0xb8a030) : StreetRamp.Hex(0xa83a30);
        StreetPaint.Slab(c, 2, 9, 32, gy - 8, body);
        StreetPaint.Slab(c, 5, 2, 15, 8, StreetPalette.IronDark);
        c.Rect(7, 4, 5, 2, StreetPalette.Steel.Mid);
        for (int i = 0; i < 5; i++)
        {
            c.Rect(5, 13 + (i * 2), 14, 1, body.Deep);
        }

        c.Rect(22, 12, 9, 9, StreetPalette.Soot);
        c.Rect(23, 13, 3, 3, StreetPalette.Hex(0xc8a028));
        c.Rect(27, 13, 3, 3, StreetPalette.Hex(0x4a7a4a));
        c.Rect(2, 9, 32, 1, body.Glint);
        c.Rect(24, 4, 2, 5, StreetPalette.Steel.Mid);
        c.Rect(26, 4, 5, 1, StreetPalette.Steel.Mid);
        c.Rect(4, gy - 2, 3, 3, StreetPalette.Iron.Deep);
        c.Rect(28, gy - 2, 3, 3, StreetPalette.Iron.Deep);
        c.Outline(StreetPalette.Outline);
    }

    public static void TentDome(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = c.Height - 2;
        Color a = new[] { StreetPalette.Hex(0x4a6a8a), StreetPalette.Hex(0x8a5a3a), StreetPalette.Hex(0x5a7a4a) }[seed % 3];
        Color b = a.Mixed(StreetPalette.Hex(0xc8b890), 0.45f);
        c.Polygon([new(2, gy), new(3, 22), new(8, 13), new(16, 7), new(25, 5), new(34, 7), new(42, 13), new(47, 22), new(48, gy)], a);
        c.Polygon([new(25, 5), new(34, 7), new(42, 13), new(47, 22), new(48, gy), new(25, gy)], a.Shadowed(0.2f));
        c.Polygon([new(2, gy), new(3, 22), new(8, 13), new(16, 7), new(25, 5), new(20, gy)], b.Highlighted(0.05f));
        c.Line(25, 5, 14, gy, a.Shadowed(0.35f));
        c.Line(25, 5, 36, gy, a.Shadowed(0.4f));
        c.Polygon([new(20, gy), new(25, 18), new(31, gy)], StreetPalette.Soot);
        c.Line(25, 18, 25, gy, StreetPalette.Hex(0x3a2e2a));
        c.Line(0, gy, 5, gy - 2, StreetPalette.Hex(0xb8a070));
        c.Line(49, gy, 44, gy - 2, StreetPalette.Hex(0xb8a070));
        StreetPaint.Blotch(c, 12, 26, 5, 3, StreetPalette.Hex(0x4a4234), r, 0.8f);
        c.Outline(StreetPalette.Outline);
    }

    public static void CafeSet(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = c.Height - 2;
        Color a = new[] { StreetPalette.Hex(0x3a6a5a), StreetPalette.Hex(0x9a3a34), StreetPalette.Hex(0xc8a03a) }[seed % 3];
        Color white = StreetPalette.Hex(0xd0c8b0);
        c.Polygon([new(1, 18), new(23, 3), new(45, 18)], a);
        for (int i = -1; i <= 1; i++)
        {
            c.Line(23, 4, 23 + (i * 14), 18, white);
        }

        c.Rect(1, 18, 45, 2, a.Shadowed(0.3f));
        c.Rect(22, 20, 2, gy - 20, StreetPalette.Steel.Mid);
        StreetPaint.Disc(c, 7, 34, 32, 8, StreetRamp.Hex(0x6a6a70));
        c.Rect(21, 41, 4, gy - 41, StreetPalette.Iron.Mid);
        c.Rect(14, gy - 1, 18, 2, StreetPalette.Iron.Dark);
        foreach (int cx in new[] { 1, 38 })
        {
            c.Rect(cx, 30, 2, 12, StreetPalette.IronDark.Mid);
            StreetPaint.Slab(c, cx, 40, 8, 3, StreetPalette.IronDark);
            c.Rect(cx + 1, 43, 1, gy - 43, StreetPalette.IronDark.Mid);
            c.Rect(cx + 6, 43, 1, gy - 43, StreetPalette.IronDark.Mid);
        }

        if (seed == 1)
        {
            c.Rect(18, 31, 4, 3, white);
            c.Set(19, 30, StreetPalette.Hex(0x4a2a1a));
        }

        c.Outline(StreetPalette.Outline);
    }

    public static void PoliceBarrier(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = c.Height - 2;
        Color red = StreetPalette.Hex(0xb83a34);
        Color white = StreetPalette.Hex(0xd8d0c0);
        StreetPaint.Stroke(c, 5, 4, 2, gy, 3, StreetPalette.Iron);
        StreetPaint.Stroke(c, 50, 4, 52, gy, 3, StreetPalette.Iron);
        foreach (int y in new[] { 6, 17 })
        {
            c.Rect(3, y, 50, 8, white);
            for (int x = 3; x + 8 <= 53; x += 8)
            {
                c.Polygon([new(x, y + 7), new(x + 4, y + 7), new(x + 8, y), new(x + 4, y)], red);
            }

            c.Rect(3, y, 50, 1, white.Highlighted(0.2f));
            c.Rect(3, y + 7, 50, 1, StreetPalette.Hex(0x4a3a38));
        }

        c.Rect(18, 8, 20, 1, StreetPalette.Soot);
        c.Rect(21, 10, 14, 1, StreetPalette.Soot);
        if (seed == 2)
        {
            c.Line(40, 25, 53, 28, StreetPalette.Hex(0xd8c040), 1);
            c.Line(46, 28, 54, 30, StreetPalette.Hex(0xd8c040), 1);
        }

        c.Outline(StreetPalette.Outline);
    }

    public static void ArrowBoard(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = c.Height - 2;
        StreetRamp yellow = StreetRamp.Hex(0xc8a028);
        StreetPaint.Slab(c, 4, gy - 10, 52, 8, yellow);
        StreetPaint.Slab(c, 26, 24, 7, gy - 32, StreetPalette.Iron);
        StreetPaint.Slab(c, 4, 3, 52, 24, StreetPalette.IronDark);
        c.Rect(6, 5, 48, 20, StreetPalette.Soot);
        Color lamp = StreetPalette.Hex(0x7a6a34);
        for (int x = 10; x < 50; x += 4)
        {
            c.Rect(x, 14, 3, 2, lamp);
        }

        for (int i = 0; i < 4; i++)
        {
            c.Rect(42 - (i * 3), 10 + i, 2, 2, lamp);
            c.Rect(42 - (i * 3), 20 - i, 2, 2, lamp);
        }

        c.Rect(6, 5, 48, 1, StreetPalette.Iron.Mid);
        c.Line(8, 2, 12, 2, StreetPalette.Iron.Mid, 1);
        Wheel(c, 14, gy, 5);
        Wheel(c, 44, gy, 5);
        c.Rect(4, gy - 4, 4, 4, yellow.Dark);
        c.Outline(StreetPalette.Outline);
    }

    public static void LuggageHeap(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = c.Height - 2;
        int x = 2;
        int index = 0;
        while (x < 36)
        {
            int w = r.RandiRange(12, 17);
            int h = r.RandiRange(11, 18);
            w = Math.Min(w, c.Width - 1 - x);
            StreetRamp tone = StreetRamp.Of(cases[(seed + index) % cases.Length]);
            if (index == 2)
            {
                h = 9;
            }

            StreetPaint.Slab(c, x, gy - h + 1, w, h, tone);
            c.Rect(x + 2, gy - h + 3, w - 4, 1, tone.Dark);
            c.Rect(x + (w / 2) - 2, gy - h - 1, 4, 2, StreetPalette.Iron.Mid);
            c.Rect(x + 2, gy - 3, w - 4, 1, tone.Deep);
            x += w - 2;
            index++;
        }

        c.Polygon([new(26, gy - 1), new(30, gy - 7), new(40, gy - 5), new(42, gy - 1)], StreetPalette.Hex(new[] { 0x8a7a9a, 0x9a8a6a, 0x6a8a9a }[seed % 3]));
        c.Outline(StreetPalette.Outline);
    }
}
