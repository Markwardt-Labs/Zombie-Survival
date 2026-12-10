namespace Markwardt.ZombieSurvival;

/// <summary>Painters of the fourth round of street props: camps, construction and relief sites, wrecks, suburban yard gear, boats and the pieces of tunnels (trains, pipes, graffiti, drips).</summary>
internal static partial class StreetFourthProps
{
    /// <summary>Maps prop ids to their painters.</summary>
    public static readonly Dictionary<string, Action<PixelCanvas, RandomNumberGenerator, int>> Painters = new()
    {
        ["barrel_camp"] = BarrelCamp,
        ["construction_pit"] = ConstructionPit,
        ["food_drive"] = FoodDrive,
        ["traffic_light_pile"] = TrafficLightPile,
        ["tagged_fence"] = TaggedFence,
        ["police_line"] = PoliceLine,
        ["crushed_cars"] = CrushedCars,
        ["drive_in_sign"] = DriveInSign,
        ["underpass_flood"] = UnderpassFlood,
        ["market_row"] = MarketRow,
        ["collapsed_scaffold"] = CollapsedScaffold,
        ["fallen_cables"] = FallenCables,
        ["picnic_table"] = PicnicTable,
        ["bbq_grill"] = BbqGrill,
        ["lawn_chairs"] = LawnChairs,
        ["trampoline"] = Trampoline,
        ["scarecrow"] = Scarecrow,
        ["sailboat_dry"] = SailboatDry,
        ["kayak_rack"] = KayakRack,
        ["lifeboat"] = Lifeboat,
        ["trawler_hull"] = TrawlerHull,
        ["subway_car"] = (c, r, s) => SubwayCar(c, r, s, false),
        ["subway_car_open"] = (c, r, s) => SubwayCar(c, r, s, true),
        ["tunnel_graffiti"] = TunnelGraffiti,
        ["pipe_bundle"] = PipeBundle,
        ["drip_decal"] = DripDecal,
    };

    private static readonly Color[] tagPaints = [StreetPalette.Hex(0xc8403a), StreetPalette.Hex(0x3a8ac0), StreetPalette.Hex(0xd8c030), StreetPalette.Hex(0x58b058), StreetPalette.Hex(0xe0e0e0), StreetPalette.Hex(0xc060a8)];

    private static int Ground(PixelCanvas c)
        => c.Height - 1;

    private static void Wheel(PixelCanvas c, int cx, int gy, int d)
    {
        c.Ellipse(cx - (d / 2), gy - d + 1, d, d, StreetPalette.Soot);
        c.Ellipse(cx - (d / 2) + 2, gy - d + 3, d - 4, d - 4, StreetPalette.Steel.Dark);
        c.Set(cx - 1, gy - (d / 2), StreetPalette.Steel.Light);
    }

    private static readonly string[] tagWords = ["ZED", "RUN", "EAT", "HELP", "MINE", "DEAD", "NO", "GONE", "HOPE"];

    private static void Tag(PixelCanvas c, int x, int y, int width, Color paint, RandomNumberGenerator r)
    {
        string word = tagWords[r.RandiRange(0, tagWords.Length - 1)];
        while (PixelText.Measure(word, 2) > width && word.Length > 2)
        {
            word = word[..^1];
        }

        PixelText.Draw(c, word, x + 1, y + 1, paint.Shadowed(0.55f), 2);
        PixelText.Draw(c, word, x, y, paint, 2);
        c.Line(x, y + 12, x + Math.Min(width, PixelText.Measure(word, 2)), y + 11, paint.Shadowed(0.2f), 1);
        for (int i = 0; i < 3; i++)
        {
            c.Rect(x + 2 + r.RandiRange(0, Math.Max(1, PixelText.Measure(word, 2) - 5)), y + 12, 1, r.RandiRange(2, 5), paint.WithAlpha(0.8f));
        }
    }

    private static void FireBarrelAt(PixelCanvas c, int x, int gy, RandomNumberGenerator r)
    {
        StreetPaint.Cyl(c, x, gy - 15, 14, 15, StreetRamp.Hex(0x7a4a32));
        c.Rect(x, gy - 10, 14, 1, StreetPalette.RustDeep.Deep);
        c.Ellipse(x, gy - 18, 14, 5, StreetPalette.IronDark.Dark);
        c.Ellipse(x + 2, gy - 17, 10, 3, StreetPalette.Soot);
        c.Polygon([new Vector2I(x + 4, gy - 16), new Vector2I(x + 5, gy - 23), new Vector2I(x + 7, gy - 18), new Vector2I(x + 8, gy - 26), new Vector2I(x + 10, gy - 18), new Vector2I(x + 11, gy - 21), new Vector2I(x + 11, gy - 16)], StreetPalette.Hex(0xc8602a));
        c.Polygon([new Vector2I(x + 6, gy - 16), new Vector2I(x + 8, gy - 21), new Vector2I(x + 9, gy - 16)], StreetPalette.Hex(0xe8b848));
        StreetPaint.Blotch(c, x + 5, gy - 6, 3, 4, StreetPalette.Soot, r, 1f);
    }

    public static void BarrelCamp(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        FireBarrelAt(c, 4, gy - 1, r);
        FireBarrelAt(c, 22, gy - 1, r);
        StreetRamp crate = StreetRamp.Hex(0x8a6a44);
        StreetPaint.Slab(c, 40, gy - 14, 12, 13, crate);
        c.Rect(41, gy - 8, 10, 1, crate.Deep);
        StreetRamp cloth = StreetRamp.Of(StreetPalette.CarPaints[s % StreetPalette.CarPaints.Length]);
        c.Ellipse(50, gy - 8, 15, 7, cloth.Dark);
        c.Ellipse(50, gy - 8, 14, 6, cloth.Mid);
        c.Rect(53, gy - 7, 8, 1, cloth.Light);
        c.Line(37, gy - 2, 40, gy - 17, StreetPalette.Steel.Mid, 1);
        c.Line(37, gy - 17, 46, gy - 22, StreetPalette.Cloth.Mid, 2);
        c.Outline(StreetPalette.Outline);
    }

    public static void ConstructionPit(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp earth = StreetRamp.Hex(0x6a5a44);
        c.Polygon([new(2, gy - 12), new(92, gy - 12), new(88, gy - 1), new(6, gy - 1)], earth.Mid);
        c.Polygon([new(8, gy - 10), new(86, gy - 10), new(83, gy - 3), new(11, gy - 3)], StreetPalette.Soot);
        c.Rect(8, gy - 10, 78, 1, earth.Dark);
        StreetPaint.Poly(c, [new(60, gy - 11), new(66, gy - 20), new(68, gy - 20)], 2, StreetRamp.Hex(0x8a6a44));
        StreetPaint.Stroke(c, 30, gy - 14, 38, gy - 3, 2, StreetRamp.Hex(0xb89a58));
        StreetPaint.Stroke(c, 34, gy - 12, 44, gy - 4, 2, StreetRamp.Hex(0x9a7a48));
        StreetRamp orange = StreetRamp.Hex(0xd8782a);
        for (int x = 4; x < 92; x += 18)
        {
            StreetPaint.Slab(c, x, gy - 26, 2, 15, StreetRamp.Hex(0x6a6e78));
        }

        c.Rect(4, gy - 26, 86, 2, orange.Mid);
        c.Rect(4, gy - 26, 86, 1, orange.Light);
        c.Rect(4, gy - 19, 86, 6, orange.Mid);
        for (int x = 5; x < 88; x += 3)
        {
            c.Rect(x, gy - 19, 1, 6, orange.Dark);
        }

        for (int x = 8; x < 86; x += 12)
        {
            c.Rect(x, gy - 28, 2, 2, StreetPalette.Hex(0xe8e4d8));
        }

        c.Outline(StreetPalette.Outline);
    }

    public static void FoodDrive(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp canvas = StreetRamp.Hex(0xd8d4c4);
        c.Polygon([new(2, 24), new(42, 3), new(82, 24)], canvas.Mid);
        c.Polygon([new(2, 24), new(42, 3), new(42, 24)], canvas.Light);
        c.Rect(2, 24, 80, 3, canvas.Dark);
        for (int x = 6; x < 80; x += 10)
        {
            c.Rect(x, 25, 5, 3, StreetPalette.Hex(0xb8483a));
        }

        c.Rect(4, 27, 2, gy - 26, StreetPalette.Steel.Dark);
        c.Rect(78, 27, 2, gy - 26, StreetPalette.Steel.Dark);
        StreetRamp wood = StreetRamp.Hex(0x8a6a44);
        StreetPaint.Slab(c, 8, gy - 20, 68, 4, wood);
        c.Rect(10, gy - 16, 3, 15, wood.Dark);
        c.Rect(70, gy - 16, 3, 15, wood.Dark);
        for (int i = 0; i < 9; i++)
        {
            Color label = StreetPalette.CarPaints[(i + s) % StreetPalette.CarPaints.Length];
            c.Rect(12 + (i * 5), gy - 25, 4, 5, label);
            c.Rect(12 + (i * 5), gy - 25, 4, 1, StreetPalette.Steel.Light);
        }

        StreetPaint.Slab(c, 52, gy - 32, 18, 11, StreetRamp.Hex(0xb89a58));
        c.Rect(58, gy - 31, 2, 9, StreetPalette.Hex(0xb8483a));
        c.Rect(55, gy - 28, 8, 2, StreetPalette.Hex(0xb8483a));
        c.Rect(40, 12, 4, 1, StreetPalette.Hex(0xb8483a));
        c.Rect(41, 11, 2, 3, StreetPalette.Hex(0xb8483a));
        c.Outline(StreetPalette.Outline);
    }

    public static void TrafficLightPile(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp pole = StreetRamp.Hex(0x4a5260);
        StreetPaint.Poly(c, [new(4, gy - 3), new(20, gy - 12), new(36, gy - 30), new(40, gy - 42)], 3, pole);
        StreetPaint.Stroke(c, 38, gy - 42, 55, gy - 44, 2, pole);
        for (int i = 0; i < 2; i++)
        {
            int x = i == 0 ? 40 : 14;
            int y = i == 0 ? gy - 48 : gy - 20;
            StreetPaint.Slab(c, x, y, 9, 20, StreetRamp.Hex(0x2a2c30));
            for (int k = 0; k < 3; k++)
            {
                c.Ellipse(x + 2, y + 2 + (k * 6), 5, 5, k == (s + i) % 3 ? StreetPalette.Hex(0x5a2a2a) : StreetPalette.Hex(0x1a1a1e));
            }
        }

        c.Line(48, gy - 28, 52, gy - 12, StreetPalette.Soot, 1);
        c.Line(52, gy - 12, 44, gy - 3, StreetPalette.Soot, 1);
        c.Rect(26, gy - 2, 12, 2, StreetPalette.Hex(0x7a7468));
        c.Rect(2, gy - 2, 4, 2, StreetPalette.Hex(0x6a6e78));
        c.Outline(StreetPalette.Outline);
    }

    public static void TaggedFence(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp sheet = StreetRamp.Hex(s % 2 == 0 ? 0x7a8078 : 0x8a7a5e);
        c.Rect(2, 4, 80, gy - 4, sheet.Mid);
        for (int x = 2; x < 82; x += 4)
        {
            c.Rect(x, 4, 1, gy - 4, sheet.Light);
            c.Rect(x + 2, 4, 1, gy - 4, sheet.Dark);
        }

        c.Rect(2, 4, 80, 2, sheet.Dark);
        for (int x = 2; x < 80; x += 26)
        {
            c.Rect(x, 2, 3, gy - 1, StreetPalette.IronDark.Mid);
        }

        Tag(c, 8, 12, 30, tagPaints[(s + 1) % tagPaints.Length], r);
        Tag(c, 44, 20, 32, tagPaints[(s + 3) % tagPaints.Length], r);
        StreetPaint.Blotch(c, 20, gy - 6, 8, 3, StreetPalette.RustDeep.Mid, r, 1f);
        c.Outline(StreetPalette.Outline);
    }

    public static void PoliceLine(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp white = StreetRamp.Hex(0xd8d4c8);
        for (int i = 0; i < 2; i++)
        {
            int x = 4 + (i * 46);
            StreetPaint.Slab(c, x, gy - 26, 38, 6, white);
            for (int k = x + 2; k < x + 36; k += 8)
            {
                c.Rect(k, gy - 25, 4, 4, StreetPalette.RedLight);
            }

            c.Rect(x + 3, gy - 20, 3, 19, StreetPalette.Steel.Dark);
            c.Rect(x + 32, gy - 20, 3, 19, StreetPalette.Steel.Dark);
        }

        c.Polygon([new(40, gy - 20), new(52, gy - 20), new(52, gy - 6), new(46, gy - 2), new(40, gy - 6)], StreetPalette.Hex(0x2e4a6a));
        c.Rect(41, gy - 19, 3, 12, StreetPalette.Glass.Light);
        c.Line(2, gy - 30, 90, gy - 28, StreetPalette.Hex(0xd8c030), 1);
        c.Line(2, gy - 29, 90, gy - 27, StreetPalette.Hex(0x2a2a30), 1);
        c.Rect(6, gy - 4, 6, 2, StreetPalette.Hex(0x2a2a30));
        c.Outline(StreetPalette.Outline);
    }

    public static void CrushedCars(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        for (int i = 0; i < 3; i++)
        {
            int y = gy - 12 - (i * 13);
            int x = 2 + ((i * 7) % 11);
            StreetRamp paint = StreetRamp.Of(StreetPalette.CarPaints[(s + (i * 3)) % StreetPalette.CarPaints.Length].Mixed(StreetPalette.Hex(0x4a4238), 0.45f));
            StreetPaint.Slab(c, x, y, 80, 12, paint);
            c.Rect(x + 6, y + 3, 30, 4, StreetPalette.Glass.Dark);
            c.Rect(x + 44, y + 3, 24, 4, StreetPalette.Glass.Dark);
            c.Rect(x + 2, y + 9, 76, 1, paint.Deep);
            StreetPaint.Blotch(c, x + 20 + (i * 9), y + 5, 6, 3, StreetPalette.RustDeep.Mid, r, 1f);
        }

        c.Rect(78, gy - 6, 12, 5, StreetPalette.Soot);
        c.Ellipse(79, gy - 6, 10, 6, StreetPalette.Soot);
        c.Outline(StreetPalette.Outline);
    }

    public static void DriveInSign(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetPaint.Cyl(c, 22, 30, 6, gy - 30, StreetRamp.Hex(0x6a6e78));
        c.Rect(18, gy - 3, 14, 3, StreetPalette.Hex(0x5a5e68));
        StreetRamp board = StreetRamp.Hex(0xc8c0a8);
        StreetPaint.Slab(c, 3, 4, 44, 26, StreetRamp.Hex(0x2e4a6a));
        c.Rect(5, 6, 40, 22, board.Mid);
        c.Rect(5, 6, 40, 1, board.Light);
        PixelText.DrawCentered(c, "DRIVE", 25, 8, StreetPalette.Hex(0xb8483a));
        PixelText.DrawCentered(c, "IN", 25, 14, StreetPalette.Hex(0xb8483a));
        c.Rect(8, 21, 34, 7, StreetPalette.Hex(0x2a2a30));
        PixelText.DrawCentered(c, s % 2 == 0 ? "NITES" : "OPEN", 25, 22, StreetPalette.Hex(0xd8d4c8));
        for (int x = 5; x < 46; x += 4)
        {
            c.Set(x, 3, StreetPalette.Hex(0x7a7468));
            c.Set(x, 30, StreetPalette.Hex(0x7a7468));
        }

        c.Line(2, 4, 8, 12, StreetPalette.Soot, 1);
        c.Outline(StreetPalette.Outline);
    }

    public static void UnderpassFlood(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        Color water = StreetPalette.Hex(0x2e4a58).WithAlpha(0.85f);
        c.Ellipse(2, 2, 108, gy - 2, water);
        c.Ellipse(8, 3, 92, gy - 5, StreetPalette.Hex(0x3a5a68).WithAlpha(0.85f));
        for (int i = 0; i < 6; i++)
        {
            int x = 10 + r.RandiRange(0, 86);
            c.Rect(x, 4 + (i % 3 * 3), r.RandiRange(6, 14), 1, StreetPalette.Hex(0x8ab0c0).WithAlpha(0.7f));
        }

        c.Rect(30 + (s % 3 * 10), 6, 4, 2, StreetPalette.Hex(0x4a3a2c));
        c.Rect(70, 8, 5, 2, StreetPalette.Hex(0x6a5a44));
    }

    public static void MarketRow(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        for (int i = 0; i < 3; i++)
        {
            int x = 2 + (i * 41);
            Color stripe = StreetPalette.CarPaints[(s + (i * 4)) % StreetPalette.CarPaints.Length];
            c.Polygon([new(x, 22), new(x + 4, 6), new(x + 36, 6), new(x + 40, 22)], StreetPalette.Hex(0xd8d4c4));
            for (int k = 0; k < 6; k++)
            {
                c.Rect(x + 2 + (k * 6), 7, 3, 15, stripe);
            }

            c.Rect(x, 22, 41, 2, stripe.Shadowed(0.3f));
            c.Rect(x + 2, 24, 2, gy - 24, StreetPalette.WoodDark.Mid);
            c.Rect(x + 36, 24, 2, gy - 24, StreetPalette.WoodDark.Mid);
            StreetPaint.Slab(c, x + 2, gy - 18, 36, 5, StreetRamp.Hex(0x8a6a44));
            c.Rect(x + 4, gy - 13, 3, 12, StreetPalette.WoodDark.Mid);
            c.Rect(x + 33, gy - 13, 3, 12, StreetPalette.WoodDark.Mid);
            for (int k = 0; k < 6; k++)
            {
                Color goods = i == 1 ? StreetPalette.Hex(0xc07a38) : i == 0 ? StreetPalette.Hex(0x5a9a5a) : StreetPalette.Hex(0xb8483a);
                c.Ellipse(x + 4 + (k * 5), gy - 22, 5, 5, goods.Mixed(StreetPalette.Hex(0x4a4238), 0.2f));
            }
        }

        c.Outline(StreetPalette.Outline);
    }

    public static void CollapsedScaffold(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp pipe = StreetRamp.Hex(0x8a8e98);
        StreetRamp plank = StreetRamp.Hex(0x9a7a48);
        StreetPaint.Poly(c, [new(4, gy - 3), new(30, gy - 36), new(34, gy - 54)], 3, pipe);
        StreetPaint.Poly(c, [new(60, gy - 2), new(78, gy - 40), new(92, gy - 62)], 3, pipe);
        StreetPaint.Stroke(c, 10, gy - 18, 96, gy - 9, 3, pipe);
        StreetPaint.Stroke(c, 24, gy - 30, 70, gy - 4, 2, pipe);
        StreetPaint.Slab(c, 14, gy - 12, 40, 5, plank);
        StreetPaint.Stroke(c, 38, gy - 44, 80, gy - 22, 5, plank);
        StreetPaint.Stroke(c, 52, gy - 6, 90, gy - 3, 4, plank);
        c.Rect(46, gy - 4, 8, 3, StreetPalette.Hex(0x5a5e68));
        c.Rect(88, gy - 2, 8, 2, StreetPalette.Hex(0x7a7468));
        for (int i = 0; i < 6; i++)
        {
            c.Set(r.RandiRange(8, 94), gy - r.RandiRange(1, 6), StreetPalette.Hex(0x9a9488));
        }

        c.Outline(StreetPalette.Outline);
    }

    public static void FallenCables(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        Color wire = StreetPalette.Hex(0x1e1c22);
        for (int i = 0; i < 3; i++)
        {
            int y = 8 + (i * 3);
            int phase = r.RandiRange(0, 5);
            for (int x = 2; x < 70; x++)
            {
                int dy = (int)Math.Round(2.2 * Math.Sin((x + phase) / 6.0 + i));
                c.Set(x, Math.Clamp(y + dy, 0, gy), i == 0 ? StreetPalette.Hex(0x3a2a24) : wire);
            }
        }

        c.Ellipse(30, 5, 4, 3, StreetPalette.Hex(0x5a5e68));
    }

    public static void PicnicTable(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp wood = StreetRamp.Hex(s % 2 == 0 ? 0x9a7a48 : 0x7a5e44);
        StreetPaint.Slab(c, 4, gy - 18, 52, 5, wood);
        StreetPaint.Slab(c, 0, gy - 8, 60, 3, wood);
        StreetPaint.Stroke(c, 12, gy - 14, 6, gy - 1, 3, wood);
        StreetPaint.Stroke(c, 48, gy - 14, 54, gy - 1, 3, wood);
        StreetPaint.Stroke(c, 18, gy - 14, 44, gy - 8, 2, wood);
        c.Rect(36, gy - 22, 6, 4, StreetPalette.Hex(0xd8d4c8));
        c.Rect(37, gy - 21, 4, 2, StreetPalette.Hex(0xb8483a));
        c.Outline(StreetPalette.Outline);
    }

    public static void BbqGrill(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp iron = StreetRamp.Hex(0x2e2e34);
        c.Ellipse(3, 4, 22, 14, iron.Dark);
        c.Ellipse(3, 4, 22, 11, iron.Mid);
        c.Rect(4, 10, 20, 2, iron.Light);
        c.Rect(12, 2, 4, 3, iron.Dark);
        StreetPaint.Stroke(c, 8, 18, 5, gy - 1, 2, StreetRamp.Hex(0x4a4c5a));
        StreetPaint.Stroke(c, 20, 18, 23, gy - 1, 2, StreetRamp.Hex(0x4a4c5a));
        StreetPaint.Stroke(c, 14, 18, 14, gy - 4, 2, StreetRamp.Hex(0x4a4c5a));
        c.Rect(8, gy - 3, 12, 2, StreetPalette.Hex(0x6a6e78));
        StreetPaint.Slab(c, 22, 11, 5, 6, StreetRamp.Hex(0x8a6a44));
        c.Outline(StreetPalette.Outline);
    }

    public static void LawnChairs(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        for (int i = 0; i < 2; i++)
        {
            int x = 2 + (i * 22);
            StreetRamp web = StreetRamp.Of(StreetPalette.CarPaints[(s + (i * 5)) % StreetPalette.CarPaints.Length]);
            StreetPaint.Stroke(c, x + 2, gy - 22, x + 4, gy - 10, 3, web);
            StreetPaint.Slab(c, x + 3, gy - 12, 14, 4, web);
            for (int k = 0; k < 4; k++)
            {
                c.Rect(x + 3 + (k * 4), gy - 22 + (k % 2), 2, 10, web.Light);
            }

            StreetPaint.Stroke(c, x + 4, gy - 8, x + 3, gy - 1, 2, StreetPalette.Steel);
            StreetPaint.Stroke(c, x + 16, gy - 8, x + 17, gy - 1, 2, StreetPalette.Steel);
        }

        StreetPaint.Slab(c, 38, gy - 9, 8, 8, StreetRamp.Hex(0x3a6aa0));
        c.Rect(39, gy - 8, 6, 2, StreetPalette.Hex(0xe8e4d8));
        c.Outline(StreetPalette.Outline);
    }

    public static void Trampoline(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        c.Ellipse(3, 8, 52, 9, StreetPalette.Hex(0x2a2a30));
        c.Ellipse(5, 9, 48, 6, StreetPalette.Hex(0x4a4a56));
        c.Ellipse(8, 10, 42, 3, StreetPalette.Hex(0x5a5a68));
        for (int i = 0; i < 4; i++)
        {
            StreetPaint.Stroke(c, 8 + (i * 13), 15, 8 + (i * 13), gy - 1, 2, StreetPalette.Steel);
        }

        c.Rect(3, 3, 1, 8, StreetPalette.Steel.Mid);
        c.Rect(54, 3, 1, 8, StreetPalette.Steel.Mid);
        c.Line(3, 3, 54, 3, StreetPalette.Hex(0x5a8ab0), 1);
        c.Line(3, 4, 54, 4, StreetPalette.Hex(0x3a5a82), 1);
        c.Line(3, 3, 8, 10, StreetPalette.Hex(0x3a5a82), 1);
        c.Line(54, 3, 49, 10, StreetPalette.Hex(0x3a5a82), 1);
        c.Outline(StreetPalette.Outline);
    }

    public static void Scarecrow(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp wood = StreetRamp.Hex(0x7a5e44);
        c.Rect(11, 14, 4, gy - 14, wood.Mid);
        c.Rect(11, 14, 1, gy - 14, wood.Light);
        StreetPaint.Stroke(c, 2, 20, 24, 20, 3, wood);
        StreetRamp shirt = StreetRamp.Of(StreetPalette.CarPaints[s % StreetPalette.CarPaints.Length]);
        c.Polygon([new(6, 18), new(20, 18), new(22, 36), new(4, 36)], shirt.Mid);
        c.Rect(6, 18, 3, 18, shirt.Light);
        c.Rect(18, 18, 3, 18, shirt.Dark);
        c.Rect(3, 22, 3, 6, shirt.Mid);
        c.Rect(20, 22, 3, 6, shirt.Mid);
        c.Ellipse(8, 6, 10, 11, StreetPalette.Hex(0xc8b080));
        c.Rect(6, 5, 14, 2, StreetPalette.Hex(0x4a3a2c));
        c.Rect(9, 1, 8, 5, StreetPalette.Hex(0x4a3a2c));
        c.Set(11, 10, StreetPalette.Soot);
        c.Set(15, 10, StreetPalette.Soot);
        c.Rect(12, 13, 3, 1, StreetPalette.Soot);
        for (int i = 0; i < 5; i++)
        {
            c.Rect(4 + (i * 4), 35 + (i % 2), 1, 5, StreetPalette.Hex(0xd8c070));
        }

        c.Rect(7, gy - 2, 12, 2, StreetPalette.Hex(0x4a4238));
        c.Outline(StreetPalette.Outline);
    }
}
