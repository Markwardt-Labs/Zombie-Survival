namespace Markwardt.ZombieSurvival;

/// <summary>Painters for furniture and clutter of lobbies, halls, shops, bars, churches and clinics.</summary>
internal static class PublicDecor
{
    /// <summary>The painter of every prop in this class by prop id.</summary>
    public static readonly Dictionary<string, Action<PixelCanvas, RandomNumberGenerator>> Painters = new()
    {
        ["long_bench"] = LongBench,
        ["snack_machine"] = SnackMachine,
        ["soda_machine"] = SodaMachine,
        ["heavy_desk"] = HeavyDesk,
        ["trophy_case"] = TrophyCase,
        ["arcade_cabinet"] = ArcadeCabinet,
        ["statue_saint"] = StatueSaint,
        ["ping_pong_table"] = PingPongTable,
        ["display_table"] = DisplayTable,
        ["gurney"] = Gurney,
        ["paper_shredder"] = PaperShredder,
        ["biohazard_bin"] = BiohazardBin,
        ["prayer_kneeler"] = PrayerKneeler,
        ["sandwich_board"] = SandwichBoard,
        ["wet_floor_sign"] = WetFloorSign,
        ["shopping_bags"] = ShoppingBags,
    };

    public static void LongBench(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(3, 10, 5, 20, InteriorPalette.DarkSteel);
        c.Part(56, 10, 5, 20, InteriorPalette.DarkSteel);
        c.Part(0, 12, 64, 8, wood);
        c.Planks(1, 13, 62, 5, wood, r, 2);
        c.Rect(1, 13, 62, 1, wood.Hi);
        c.Part(0, 0, 64, 9, wood);
        c.Planks(1, 1, 62, 6, wood, r, 3);
        c.Rect(1, 1, 62, 1, wood.Hi);
        c.Part(2, 8, 4, 6, InteriorMat.From(wood.Dark));
        c.Part(58, 8, 4, 6, InteriorMat.From(wood.Dark));
        c.Part(6, 26, 8, 4, InteriorPalette.DarkSteel);
        c.Part(50, 26, 8, 4, InteriorPalette.DarkSteel);
        c.Grime(0, 0, 64, 30, r, 0.16f, 0.09f);
        c.Dust(0, 0, 64, 30, r, 0.3f);
    }

    public static void SnackMachine(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat body = InteriorMat.From(InteriorPalette.Pick(r, [InteriorPalette.Hex(0xb8352c), InteriorPalette.Hex(0xd0a030), InteriorPalette.Hex(0x3a5f8a)]));
        c.Part(0, 0, 32, 62, body);
        c.Rect(3, 12, 20, 36, InteriorPalette.Hex(0x15171c));
        c.Rect(3, 12, 20, 36, InteriorPalette.Glass.Hi.WithAlpha(0.1f));
        for (int row = 0; row < 5; row++)
        {
            int y = 14 + (row * 7);
            c.Rect(3, y + 5, 20, 1, InteriorPalette.DarkSteel.Mid);
            for (int i = 0; i < 4; i++)
            {
                Color pack = InteriorPalette.Pick(r, InteriorPalette.LabelColors);
                if (r.Randf() < 0.82f)
                {
                    c.Rect(4 + (i * 5), y + 1, 4, 4, pack);
                    c.Rect(4 + (i * 5), y + 1, 4, 1, pack.Highlighted(0.4f));
                }
            }
        }

        c.Rect(3, 3, 26, 6, InteriorPalette.Hex(0xe8d8a0));
        c.Rect(5, 5, 14, 2, body.Deep);
        c.Part(25, 14, 5, 12, InteriorPalette.DarkSteel);
        for (int k = 0; k < 6; k++)
        {
            c.Rect(26 + (k % 2) * 2, 16 + (k / 2) * 3, 1, 2, InteriorPalette.Steel.Hi);
        }

        c.Part(25, 30, 5, 5, InteriorPalette.Steel);
        c.Part(4, 50, 22, 8, InteriorPalette.Plastic);
        c.Rect(6, 53, 18, 4, InteriorPalette.Hex(0x0e0e12));
        c.Rect(3, 58, 26, 2, body.Deep);
        c.Grime(0, 0, 32, 62, r, 0.1f, 0.07f);
        c.Dust(0, 0, 32, 62, r, 0.3f);
    }

    public static void SodaMachine(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat body = InteriorMat.From(InteriorPalette.Pick(r, [InteriorPalette.Hex(0x2f5a9a), InteriorPalette.Hex(0xa82f3a), InteriorPalette.Hex(0x2f7a5a), InteriorPalette.Hex(0x7a7e8a)]));
        c.Part(0, 0, 32, 62, body);
        c.Rect(3, 3, 26, 8, InteriorPalette.Hex(0xe8e4d4));
        c.Rect(5, 5, 8, 4, body.Mid);
        c.Rect(15, 5, 12, 1, body.Dark);
        c.Rect(15, 7, 9, 1, body.Dark);
        c.Rect(3, 13, 21, 30, InteriorPalette.Hex(0x14161c));
        for (int row = 0; row < 3; row++)
        {
            for (int i = 0; i < 4; i++)
            {
                Color can = InteriorPalette.Pick(r, InteriorPalette.LabelColors);
                c.Rect(4 + (i * 5), 16 + (row * 9), 4, 7, can);
                c.Rect(4 + (i * 5), 16 + (row * 9), 1, 7, can.Highlighted(0.4f));
                c.Rect(4 + (i * 5), 16 + (row * 9), 4, 1, InteriorPalette.Steel.Hi);
            }
        }

        c.Rect(26, 14, 3, 20, InteriorPalette.DarkSteel.Mid);
        for (int b = 0; b < 4; b++)
        {
            c.Rect(26, 16 + (b * 4), 3, 2, InteriorPalette.Pick(r, InteriorPalette.LabelColors));
        }

        c.Part(4, 46, 24, 11, InteriorPalette.Plastic);
        c.Rect(8, 50, 16, 5, InteriorPalette.Hex(0x0a0a0e));
        c.Rect(2, 58, 28, 3, body.Deep);
        c.Grime(0, 0, 32, 62, r, 0.1f, 0.07f);
        c.Dust(0, 0, 32, 62, r, 0.3f);
    }

    public static void HeavyDesk(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(0, 8, 72, 6, wood);
        c.Rect(1, 9, 70, 1, wood.Hi);
        c.Part(2, 14, 20, 24, InteriorMat.From(wood.Dark));
        c.Part(50, 14, 20, 24, InteriorMat.From(wood.Dark));
        for (int i = 0; i < 3; i++)
        {
            c.Part(4, 16 + (i * 7), 16, 6, wood);
            c.Part(52, 16 + (i * 7), 16, 6, wood);
            c.Rect(10, 18 + (i * 7), 4, 1, InteriorPalette.Brass.Mid);
            c.Rect(58, 18 + (i * 7), 4, 1, InteriorPalette.Brass.Mid);
        }

        c.Rect(22, 14, 28, 20, InteriorPalette.Hex(0x1a1418));
        c.Part(0, 34, 72, 4, InteriorMat.From(wood.Dark));
        c.Part(8, 2, 14, 8, InteriorPalette.Plastic);
        c.Rect(9, 3, 12, 5, InteriorPalette.Hex(0x2a3a4a));
        c.Part(40, 3, 12, 5, InteriorMat.From(InteriorPalette.Hex(0xd8d0b8)));
        c.Rect(42, 5, 8, 1, InteriorPalette.Hex(0x6a5a4a));
        c.Part(58, 1, 5, 7, InteriorPalette.Brass);
        c.Grime(0, 0, 72, 38, r, 0.14f, 0.08f);
        c.Dust(0, 0, 72, 38, r, 0.3f);
    }

    public static void TrophyCase(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(0, 0, 54, 62, wood);
        c.Rect(3, 3, 48, 40, InteriorPalette.Hex(0x1e1a22));
        c.Rect(3, 3, 48, 40, InteriorPalette.Glass.Hi.WithAlpha(0.12f));
        InteriorMat gold = InteriorPalette.Brass;
        for (int shelf = 0; shelf < 3; shelf++)
        {
            int y = 3 + (shelf * 13);
            c.Rect(3, y + 11, 48, 2, wood.Dark);
            for (int cup = 0; cup < 4; cup++)
            {
                int x = 6 + (cup * 11) + r.RandiRange(-1, 1);
                if (r.Randf() < 0.25f)
                {
                    c.Rect(x, y + 5, 7, 6, InteriorPalette.Pick(r, InteriorPalette.PaintColors));
                    c.Rect(x + 1, y + 6, 5, 1, InteriorPalette.Hex(0xe8e0c8));
                    continue;
                }

                c.Rect(x + 2, y + 9, 3, 2, gold.Dark);
                c.Rect(x + 3, y + 6, 1, 3, gold.Mid);
                c.Rect(x, y + 2, 7, 4, gold.Mid);
                c.Rect(x, y + 2, 1, 4, gold.Hi);
                c.Rect(x + 6, y + 3, 1, 2, gold.Dark);
            }
        }

        c.Line(8, 5, 18, 40, InteriorPalette.Glass.Hi.WithAlpha(0.3f), 1);
        c.Part(3, 46, 48, 12, InteriorMat.From(wood.Dark));
        c.Rect(26, 50, 2, 6, InteriorPalette.Brass.Mid);
        c.Part(0, 58, 54, 4, wood);
        c.Dust(0, 0, 54, 62, r, 0.3f);
    }

    public static void ArcadeCabinet(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat body = InteriorMat.From(InteriorPalette.Pick(r, [InteriorPalette.Hex(0x33305a), InteriorPalette.Hex(0x5a2a4a), InteriorPalette.Hex(0x2a4a5a)]));
        c.Polygon([new Vector2I(2, 0), new Vector2I(28, 0), new Vector2I(30, 58), new Vector2I(0, 58)], body.Mid);
        c.Part(2, 2, 26, 8, InteriorMat.From(body.Mid.Highlighted(0.1f)));
        c.Rect(5, 4, 20, 4, InteriorPalette.Hex(0xe0a030));
        c.Part(4, 12, 22, 18, InteriorPalette.Plastic);
        c.Rect(6, 14, 18, 14, InteriorPalette.Hex(0x1a2a4a));
        for (int i = 0; i < 10; i++)
        {
            c.Set(r.RandiRange(7, 22), r.RandiRange(15, 26), InteriorPalette.Pick(r, InteriorPalette.LabelColors));
        }

        c.Rect(10, 24, 6, 2, InteriorPalette.Hex(0x70e070));
        c.Part(2, 32, 26, 8, body);
        c.Rect(8, 35, 2, 3, InteriorPalette.Hex(0x15131a));
        c.Rect(7, 34, 4, 1, InteriorPalette.Hex(0xb8352c));
        c.Rect(16, 36, 3, 2, InteriorPalette.Hex(0xd0a83c));
        c.Rect(21, 36, 3, 2, InteriorPalette.Hex(0x4a78b0));
        c.Part(8, 46, 14, 8, InteriorMat.From(body.Dark));
        c.Rect(0, 54, 30, 4, body.Deep);
        c.Grime(0, 0, 30, 58, r, 0.12f, 0.07f);
        c.Dust(0, 0, 30, 58, r, 0.3f);
    }

    public static void StatueSaint(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat stone = InteriorMat.From(InteriorPalette.Pick(r, [InteriorPalette.Hex(0xc8c4b4), InteriorPalette.Hex(0xb4b0a4), InteriorPalette.Hex(0xd0c8b0)]));
        c.Part(3, 46, 20, 12, InteriorMat.From(stone.Mid.Shadowed(0.1f)));
        c.Rect(2, 54, 22, 4, stone.Dark);
        c.Polygon([new Vector2I(8, 18), new Vector2I(18, 18), new Vector2I(21, 46), new Vector2I(5, 46)], stone.Mid);
        c.Rect(8, 18, 3, 28, stone.Light);
        c.Rect(17, 18, 2, 28, stone.Dark);
        c.Line(11, 22, 9, 38, stone.Dark, 1);
        c.Line(15, 22, 17, 38, stone.Dark, 1);
        c.Rect(11, 14, 4, 4, stone.Mid);
        c.Ellipse(9, 6, 8, 10, stone.Light);
        c.Rect(10, 8, 1, 1, stone.Deep);
        c.Rect(14, 8, 1, 1, stone.Deep);
        c.Ellipse(8, 3, 10, 3, InteriorPalette.Brass.Mid);
        c.Line(7, 24, 5, 32, stone.Mid, 2);
        c.Line(19, 24, 21, 30, stone.Mid, 2);
        c.Rect(21, 28, 3, 4, stone.Hi);
        c.Grime(0, 0, 26, 58, r, 0.15f, 0.08f);
        c.Dust(0, 0, 26, 58, r, 0.35f);
    }

    public static void PingPongTable(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat green = InteriorMat.From(InteriorPalette.Pick(r, [InteriorPalette.Hex(0x2f6a4a), InteriorPalette.Hex(0x2f4a8a)]));
        c.Part(4, 14, 4, 20, InteriorPalette.DarkSteel);
        c.Part(64, 14, 4, 20, InteriorPalette.DarkSteel);
        c.Part(10, 28, 52, 3, InteriorPalette.DarkSteel);
        c.Polygon([new Vector2I(8, 4), new Vector2I(64, 4), new Vector2I(72, 14), new Vector2I(0, 14)], green.Mid);
        c.Rect(0, 14, 72, 3, green.Deep);
        c.Rect(8, 4, 56, 1, green.Hi);
        c.Rect(36, 4, 1, 10, InteriorPalette.Hex(0xe8e8e0));
        c.Line(5, 14, 67, 14, InteriorPalette.Hex(0xe8e8e0), 1);
        c.Rect(2, 0, 68, 4, InteriorPalette.Hex(0x1e1c22));
        c.Rect(2, 0, 68, 1, InteriorPalette.Hex(0xc8c8c0).WithAlpha(0.4f));
        c.Rect(26, 6, 2, 2, InteriorPalette.Hex(0xe8e0c8));
        c.Dust(0, 0, 72, 34, r, 0.3f);
    }

    public static void DisplayTable(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(2, 12, 5, 16, InteriorMat.From(wood.Dark));
        c.Part(49, 12, 5, 16, InteriorMat.From(wood.Dark));
        c.Part(0, 8, 56, 6, wood);
        c.Rect(1, 9, 54, 1, wood.Hi);
        for (int i = 0; i < 5; i++)
        {
            int x = 3 + (i * 10);
            if (r.Randf() < 0.5f)
            {
                Color cloth = InteriorPalette.Pick(r, InteriorPalette.FabricColors);
                c.Round(x, 2, 9, 7, InteriorMat.From(cloth));
                c.Rect(x + 1, 3, 7, 1, cloth.Highlighted(0.4f));
            }
            else
            {
                InteriorMat pack = InteriorMat.From(InteriorPalette.Pick(r, InteriorPalette.LabelColors));
                c.Part(x, 3, 8, 6, pack);
                c.Rect(x + 1, 5, 6, 1, pack.Hi);
            }
        }

        c.Rect(18, 14, 20, 6, InteriorPalette.Hex(0xe8d8a0));
        c.Rect(20, 16, 16, 1, InteriorPalette.Hex(0xb8352c));
        c.Grime(0, 0, 56, 28, r, 0.14f, 0.08f);
        c.Dust(0, 0, 56, 28, r, 0.3f);
    }

    public static void Gurney(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat sheet = InteriorMat.From(InteriorPalette.Pick(r, [InteriorPalette.Hex(0xd8dcd8), InteriorPalette.Hex(0xb8d0d8)]));
        c.Line(8, 24, 8, 30, InteriorPalette.Steel.Dark, 2);
        c.Line(54, 24, 54, 30, InteriorPalette.Steel.Dark, 2);
        c.Part(4, 28, 8, 4, InteriorPalette.Rubber);
        c.Part(50, 28, 8, 4, InteriorPalette.Rubber);
        c.Part(6, 22, 50, 3, InteriorPalette.Steel);
        c.Part(0, 12, 62, 10, sheet);
        c.Rect(1, 13, 60, 1, sheet.Hi);
        c.Part(0, 6, 14, 8, InteriorMat.From(sheet.Mid.Highlighted(0.1f)));
        c.Rect(18, 14, 26, 6, InteriorPalette.Hex(0x4a6a8a));
        c.Rect(18, 14, 26, 1, InteriorPalette.Hex(0x7a9aba));
        c.Rect(48, 12, 2, 10, InteriorPalette.Hex(0xb8352c));
        c.Rect(53, 12, 2, 10, InteriorPalette.Hex(0xb8352c));
        c.Line(0, 5, 0, 12, InteriorPalette.Steel.Mid, 1);
        c.Line(61, 12, 61, 18, InteriorPalette.Steel.Mid, 1);
        if (r.Randf() < 0.5f)
        {
            c.Dots(18, 14, 26, 6, InteriorPalette.Blood, 5, r);
        }

        c.Dust(0, 0, 62, 32, r, 0.25f);
    }

    public static void PaperShredder(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(1, 6, 18, 20, InteriorPalette.Plastic);
        c.Part(0, 0, 20, 8, InteriorMat.From(InteriorPalette.Plastic.Mid.Highlighted(0.1f)));
        c.Rect(3, 3, 14, 2, InteriorPalette.Hex(0x0e0e12));
        c.Rect(6, 0, 9, 3, InteriorPalette.Hex(0xe8e4d4));
        c.Rect(2, 12, 16, 10, InteriorPalette.Hex(0x15171c));
        for (int i = 0; i < 8; i++)
        {
            c.Rect(3 + r.RandiRange(0, 13), 14 + r.RandiRange(0, 7), 2, 1, InteriorPalette.Hex(0xe0dcc8));
        }

        c.Set(16, 5, InteriorPalette.Hex(0xb8352c));
        c.Dust(0, 0, 20, 26, r, 0.3f);
    }

    public static void BiohazardBin(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat red = InteriorMat.From(InteriorPalette.Hex(0xc03a2c));
        c.Part(1, 5, 14, 19, red);
        c.Part(0, 2, 16, 5, InteriorMat.From(red.Mid.Shadowed(0.1f)));
        c.Rect(5, 0, 6, 3, red.Dark);
        c.Ellipse(4, 10, 8, 8, InteriorPalette.Hex(0xe8d040));
        c.Ellipse(6, 12, 4, 4, red.Mid);
        c.Rect(7, 13, 2, 2, InteriorPalette.Hex(0xe8d040));
        c.Line(8, 10, 8, 18, red.Mid, 1);
        c.Grime(0, 0, 16, 24, r, 0.14f, 0.08f);
    }

    public static void PrayerKneeler(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        InteriorMat pad = InteriorMat.From(InteriorPalette.Pick(r, [InteriorPalette.Hex(0x8a2f3a), InteriorPalette.Hex(0x4a3a7a)]));
        c.Part(1, 8, 4, 8, InteriorMat.From(wood.Dark));
        c.Part(35, 8, 4, 8, InteriorMat.From(wood.Dark));
        c.Part(0, 6, 40, 5, wood);
        c.Round(4, 2, 32, 5, pad);
        c.Rect(6, 3, 28, 1, pad.Hi);
        c.Part(0, 0, 40, 3, wood);
        c.Dust(0, 0, 40, 16, r, 0.3f);
    }

    public static void SandwichBoard(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Line(3, 6, 1, 33, wood.Dark, 2);
        c.Line(18, 6, 20, 33, wood.Dark, 2);
        c.Part(3, 2, 16, 26, InteriorMat.From(InteriorPalette.Hex(0x1e2a26)));
        c.Rect(5, 5, 12, 2, InteriorPalette.Hex(0xe8e4d4));
        for (int i = 0; i < 4; i++)
        {
            c.Rect(5, 10 + (i * 4), 6 + r.RandiRange(0, 5), 1, InteriorPalette.Hex(0xe8e4d4).WithAlpha(0.8f));
        }

        c.Rect(13, 20, 4, 4, InteriorPalette.Hex(0xc8a030));
        c.Part(2, 0, 18, 3, wood);
        c.Dust(0, 0, 22, 34, r, 0.25f);
    }

    public static void WetFloorSign(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat yellow = InteriorMat.From(InteriorPalette.Hex(0xe0b830));
        c.Polygon([new Vector2I(7, 0), new Vector2I(12, 0), new Vector2I(14, 20), new Vector2I(0, 20)], yellow.Mid);
        c.Rect(7, 0, 5, 1, yellow.Hi);
        c.Line(7, 0, 0, 20, yellow.Light, 1);
        c.Line(12, 0, 13, 20, yellow.Dark, 1);
        c.Rect(3, 13, 8, 2, InteriorPalette.Hex(0x2a2a30));
        c.Rect(6, 5, 2, 5, InteriorPalette.Hex(0x2a2a30));
        c.Set(6, 11, InteriorPalette.Hex(0x2a2a30));
        c.Rect(1, 20, 12, 2, yellow.Deep);
        c.Grime(0, 0, 14, 22, r, 0.12f, 0.08f);
    }

    public static void ShoppingBags(PixelCanvas c, RandomNumberGenerator r)
    {
        for (int i = 0; i < 2; i++)
        {
            InteriorMat paper = InteriorMat.From(InteriorPalette.Pick(r, [InteriorPalette.Hex(0xb89a68), InteriorPalette.Hex(0xe0dcd0), InteriorPalette.Hex(0x4a6a8a), InteriorPalette.Hex(0xb8483a)]));
            int x = 1 + (i * 8);
            int top = 3 + (i * 2);
            c.Part(x, top, 9, 17 - top, paper);
            c.Rect(x + 1, top, 7, 1, paper.Hi);
            c.Line(x + 2, top, x + 4, top - 3, paper.Dark, 1);
            c.Line(x + 7, top, x + 5, top - 3, paper.Dark, 1);
            c.Rect(x + 2, top + 4, 5, 3, paper.Light.Highlighted(0.2f));
            c.Set(x + 1 + r.RandiRange(0, 6), top - 1, InteriorPalette.Pick(r, InteriorPalette.LabelColors));
        }

        c.Dust(0, 0, 18, 18, r, 0.2f);
    }
}
