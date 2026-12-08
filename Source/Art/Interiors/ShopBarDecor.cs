namespace Markwardt.ZombieSurvival;

/// <summary>Painters for shop fittings, bar fixtures and diner counters.</summary>
internal static class ShopBarDecor
{
    private static readonly Color[] produceColors =
    [
        Hex(0x9a3a34), Hex(0xc07a38), Hex(0x6a8a3c), Hex(0xd0b048), Hex(0x7a4a6a), Hex(0x8a6a38),
    ];

    private static readonly Color[] liquorColors =
    [
        Hex(0xa86a2a), Hex(0x3f6a44), Hex(0xa8b8b0), Hex(0x7a2a30), Hex(0x3a5a8a), Hex(0xc8a050),
    ];

    private static readonly Color[] pieColors =
    [
        Hex(0xc0a060), Hex(0x8a3a3a), Hex(0xb8803a), Hex(0x7a5a3a), Hex(0xd0c090),
    ];

    private static readonly Color[] paintCanColors =
    [
        Hex(0xb8483a), Hex(0xd0a83c), Hex(0x4a78b0), Hex(0x5a9a5a), Hex(0xe0d8c0), Hex(0x8a5aa8), Hex(0x3a3a44),
    ];

    private static readonly int[] breadKinds = [0, 2, 4, 5];

    /// <summary>Maps each prop id to its painter.</summary>
    public static readonly Dictionary<string, Action<PixelCanvas, RandomNumberGenerator>> Painters = new()
    {
        ["gondola_shelf"] = GondolaShelf,
        ["freezer_chest"] = FreezerChest,
        ["produce_stand"] = ProduceStand,
        ["magazine_rack"] = MagazineRack,
        ["mannequin"] = Mannequin,
        ["checkout_lane"] = CheckoutLane,
        ["bakery_case"] = BakeryCase,
        ["bread_rack"] = BreadRack,
        ["pharmacy_shelf"] = PharmacyShelf,
        ["hardware_shelf"] = HardwareShelf,
        ["lumber_rack"] = LumberRack,
        ["paint_rack"] = PaintRack,
        ["pool_table"] = PoolTable,
        ["dartboard"] = Dartboard,
        ["bottle_shelf"] = BottleShelf,
        ["keg_stack"] = KegStack,
        ["menu_board"] = MenuBoard,
        ["diner_counter"] = DinerCounter,
        ["pie_case"] = PieCase,
    };

    public static void GondolaShelf(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat frame = InteriorMat.From(InteriorPalette.Pick(r, [Hex(0x5a6a7a), Hex(0x7a7a72), Hex(0x4a6a58)]));
        c.Rect(0, 0, 64, 44, Hex(0x2a2430));
        c.Rect(3, 4, 58, 36, Hex(0x3a3340));
        int[] levels = [14, 26, 38];
        int top = 4;
        foreach (int baseY in levels)
        {
            if (r.Randf() < 0.85f)
            {
                c.Goods(3, Math.Max(top, baseY - 10), 58, Math.Min(10, baseY - top), r);
            }

            c.Slab(2, baseY, 60, 2, frame);
            c.Rect(3, baseY + 1, 58, 1, frame.Dark);
            top = baseY + 2;
        }

        c.Part(0, 0, 3, 44, frame);
        c.Part(61, 0, 3, 44, frame);
        c.Part(0, 0, 64, 4, frame);
        c.Part(0, 40, 64, 4, frame);
        c.Rect(6, 1, 52, 1, Hex(0xd0c8a0));
        c.Dust(0, 0, 64, 44, r, 0.25f);
    }

    public static void FreezerChest(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat body = InteriorMat.From(InteriorPalette.Pick(r, [Hex(0xc4c6c0), Hex(0xa8b4b8), Hex(0xb8b098)]));
        Color frost = Hex(0xdfe8ee);
        c.Part(0, 9, 60, 21, body);
        c.Part(2, 26, 56, 4, InteriorPalette.DarkSteel);
        c.Part(0, 4, 60, 8, body);
        c.Rect(3, 6, 54, 4, Hex(0x1c2a34));
        for (int x = 4; x < 54; x += 4)
        {
            if (r.Randf() < 0.8f)
            {
                Color tint = InteriorPalette.Pick(r, InteriorPalette.LabelColors).Mixed(frost, 0.35f);
                c.Rect(x, 6 + r.RandiRange(0, 1), 3, 3, tint);
            }
        }

        c.Rect(3, 6, 54, 1, frost.WithAlpha(0.55f));
        c.Dots(3, 6, 54, 4, frost, 14, r);
        c.Part(22, 0, 16, 4, InteriorPalette.DarkSteel);
        c.Rect(2, 14, 56, 1, body.Dark);
        for (int y = 18; y < 25; y += 2)
        {
            c.Rect(4, y, 14, 1, body.Deep);
        }

        c.Rect(40, 19, 14, 4, Hex(0x1c2a34));
        c.Rect(41, 20, 6, 1, Hex(0x5a9a78));
        c.Knob(24, 18, Hex(0xb8403a));
        c.Grime(0, 4, 60, 26, r, 0.1f);
        c.Dust(0, 0, 60, 30, r, 0.25f);
    }

    public static void ProduceStand(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        for (int i = 0; i < 3; i++)
        {
            int x = i * 17;
            int w = i == 2 ? 18 : 17;
            Color fruit = InteriorPalette.Pick(r, produceColors);
            c.Ellipse(x + 1, 3, w - 2, 13, fruit.Shadowed(0.2f));
            for (int k = 0; k < 10; k++)
            {
                int px = x + 2 + r.RandiRange(0, w - 5);
                int py = 4 + r.RandiRange(0, 8);
                if (c.Get(px, py).A > 0.5f && c.Get(px + 1, py + 1).A > 0.5f)
                {
                    Color shade = InteriorPalette.Vary(fruit, r, 0.12f);
                    c.Rect(px, py, 2, 2, shade);
                    c.Set(px, py, shade.Highlighted(0.4f));
                }
            }

            c.Part(x, 13, w, 17, wood);
            c.Planks(x + 1, 14, w - 2, 15, wood, r, 5);
            c.Rect(x + 1, 14, w - 2, 1, wood.Hi);
            c.Rect(x + 3, 18, 8, 4, Hex(0xd8d0a0));
            c.Rect(x + 4, 19, r.RandiRange(3, 5), 1, Hex(0x3a3340));
        }

        c.Dust(0, 0, 52, 30, r, 0.25f);
    }

    public static void MagazineRack(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat steel = InteriorPalette.Steel;
        c.Rect(1, 1, 28, 52, Hex(0x2a2430));
        for (int ty = 4; ty < 44; ty += 12)
        {
            for (int x = 3; x < 26; x += 6)
            {
                if (r.Randf() < 0.1f)
                {
                    continue;
                }

                Color cover = InteriorPalette.Pick(r, r.Randf() < 0.5f ? InteriorPalette.LabelColors : InteriorPalette.BookColors);
                c.Rect(x, ty, 5, 10, cover);
                c.Rect(x, ty, 5, 2, cover.Highlighted(0.5f));
                c.Rect(x + 1, ty + 4, 3, 4, cover.Shadowed(0.3f));
                c.Rect(x, ty + 2, 1, 8, cover.Highlighted(0.2f));
                c.Rect(x + 4, ty + 2, 1, 8, cover.Shadowed(0.35f));
            }

            c.Slab(2, ty + 10, 26, 2, steel);
        }

        c.Part(0, 0, 3, 54, steel);
        c.Part(27, 0, 3, 54, steel);
        c.Part(0, 0, 30, 3, steel);
        c.Part(0, 51, 30, 3, InteriorPalette.DarkSteel);
        c.Dust(0, 0, 30, 54, r, 0.25f);
    }

    public static void Mannequin(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat skin = InteriorMat.From(InteriorPalette.Vary(Hex(0xcdbfa8), r, 0.05f));
        InteriorMat cloth = InteriorPalette.FabricMat(r);
        c.Part(1, 12, 2, 17, skin);
        if (r.Randf() < 0.85f)
        {
            c.Part(13, 12, 2, 17, skin);
        }

        if (r.Randf() < 0.5f)
        {
            c.Polygon([new(3, 27), new(13, 27), new(15, 46), new(1, 46)], cloth.Mid);
            c.Line(3, 27, 1, 46, cloth.Light);
            c.Line(12, 27, 14, 46, cloth.Dark);
            c.Rect(1, 45, 14, 1, cloth.Deep);
            c.Rect(6, 46, 2, 8, skin.Mid);
            c.Rect(9, 46, 2, 8, skin.Dark);
        }
        else
        {
            InteriorMat pants = InteriorMat.From(InteriorPalette.Pick(r, [Hex(0x4a5060), Hex(0x5a4a3a), Hex(0x3a4048)]));
            c.Part(4, 27, 4, 27, pants);
            c.Part(8, 27, 4, 27, pants);
        }

        c.Part(3, 11, 10, 17, cloth);
        c.Rect(5, 13, 6, 1, cloth.Hi);
        c.Rect(7, 9, 2, 3, skin.Dark);
        c.Round(5, 0, 6, 9, skin);
        c.Part(2, 54, 12, 4, InteriorPalette.DarkSteel);
        c.Dust(0, 0, 16, 58, r, 0.3f);
    }

    public static void CheckoutLane(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat front = InteriorPalette.WoodMat(r);
        c.Part(0, 14, 70, 16, front);
        for (int x = 5; x < 64; x += 16)
        {
            c.Rect(x, 18, 12, 9, front.Dark);
            c.Rect(x, 18, 12, 1, front.Deep);
            c.Rect(x, 27, 12, 1, front.Light);
        }

        c.Part(0, 10, 70, 5, InteriorPalette.Steel);
        c.Part(2, 8, 42, 4, InteriorPalette.Rubber);
        c.Rect(2, 8, 1, 4, InteriorPalette.Steel.Mid);
        c.Rect(43, 8, 1, 4, InteriorPalette.Steel.Mid);
        c.Goods(5, 3, 36, 5, r);
        c.Part(45, 5, 2, 6, InteriorPalette.Steel);
        c.Part(49, 1, 19, 10, InteriorPalette.Plastic);
        c.Rect(51, 2, 9, 4, Hex(0x4a8a6a));
        c.Rect(52, 3, 3, 1, Hex(0x8ac0a0));
        c.Rect(51, 7, 15, 3, InteriorPalette.Steel.Dark);
        for (int x = 52; x < 66; x += 2)
        {
            c.Set(x, 8, InteriorPalette.Steel.Hi);
            c.Set(x, 9, InteriorPalette.Steel.Light);
        }

        c.Knob(62, 3, Hex(0xb8403a));
        c.Grime(0, 14, 70, 16, r, 0.1f);
        c.Dust(0, 0, 70, 30, r, 0.25f);
    }

    public static void BakeryCase(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat steel = InteriorPalette.Steel;
        InteriorMat basePanel = InteriorMat.From(InteriorPalette.Pick(r, [Hex(0xc4c6c0), Hex(0x9a7a58), Hex(0xa8b4b8)]));
        c.Part(0, 28, 64, 14, basePanel);
        c.Rect(2, 38, 60, 3, InteriorPalette.DarkSteel.Mid);
        for (int x = 16; x < 60; x += 16)
        {
            c.Rect(x, 30, 1, 7, basePanel.Deep);
            c.Rect(x + 2, 32, 1, 3, steel.Hi);
        }

        c.Rect(3, 4, 58, 24, Hex(0x3c4a52));
        foreach (int baseY in new[] { 14, 26 })
        {
            int x = 5;
            while (x < 52)
            {
                if (r.Randf() < 0.15f)
                {
                    x += 7;
                    continue;
                }

                x += Pastry(c, x, baseY, r.RandiRange(0, 3), r) + r.RandiRange(1, 3);
            }

            c.Slab(3, baseY, 58, 2, InteriorPalette.Glass);
        }

        Glare(c, 3, 4, 58, 24);
        c.Part(0, 4, 3, 24, steel);
        c.Part(61, 4, 3, 24, steel);
        c.Part(0, 0, 64, 4, steel);
        c.Grime(0, 28, 64, 14, r, 0.1f);
        c.Dust(0, 0, 64, 42, r, 0.25f);
    }

    public static void BreadRack(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat steel = InteriorPalette.Steel;
        c.Rect(3, 3, 26, 57, Hex(0x2e2832));
        foreach (int baseY in new[] { 14, 27, 40, 53 })
        {
            int x = 4;
            while (x < 24)
            {
                if (r.Randf() < 0.15f)
                {
                    x += 6;
                    continue;
                }

                x += Pastry(c, x, baseY, breadKinds[r.RandiRange(0, 3)], r) + r.RandiRange(0, 1);
            }

            c.Slab(2, baseY, 28, 2, steel);
            c.Rect(3, baseY + 2, 26, 1, steel.Deep);
        }

        c.Part(0, 0, 3, 64, steel);
        c.Part(29, 0, 3, 64, steel);
        c.Part(0, 0, 32, 3, steel);
        c.Part(0, 60, 32, 4, InteriorPalette.DarkSteel);
        c.Dust(0, 0, 32, 64, r, 0.25f);
    }

    public static void PharmacyShelf(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat frame = InteriorMat.From(InteriorPalette.Pick(r, [Hex(0xb8bcb4), Hex(0x8aa0a0), Hex(0xa8a89a)]));
        c.Rect(0, 0, 62, 62, Hex(0x2a2e34));
        c.Rect(3, 9, 56, 48, Hex(0x3a4048));
        foreach (int baseY in new[] { 20, 32, 44, 56 })
        {
            MedRow(c, 4, baseY - 10, 54, 10, r);
            c.Slab(2, baseY, 58, 2, frame);
            c.Rect(3, baseY + 1, 56, 1, frame.Dark);
        }

        c.Part(0, 0, 3, 62, frame);
        c.Part(59, 0, 3, 62, frame);
        c.Part(0, 57, 62, 5, frame);
        c.Part(0, 0, 62, 9, InteriorMat.Hex(0x4a8a6a));
        c.Rect(7, 1, 2, 7, Hex(0xe0e8dc));
        c.Rect(5, 3, 6, 3, Hex(0xe0e8dc));
        c.Rect(7, 3, 2, 3, Hex(0xb8483a));
        c.Rect(16, 3, 24, 2, Hex(0xd8d0b8));
        c.Rect(44, 3, 10, 2, Hex(0xd8d0b8).Shadowed(0.2f));
        c.Dust(0, 0, 62, 62, r, 0.25f);
    }

    public static void HardwareShelf(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat frame = r.Randf() < 0.5f ? InteriorMat.Hex(0xa8683a) : InteriorPalette.DarkSteel;
        c.Rect(0, 0, 64, 66, Hex(0x2a2430));
        c.Rect(3, 4, 58, 56, Hex(0x3a3340));
        foreach (int baseY in new[] { 19, 32, 45, 58 })
        {
            if (r.Randf() < 0.5f)
            {
                c.Goods(3, baseY - 11, 58, 11, r);
            }
            else
            {
                ToolRow(c, 3, baseY - 12, 58, 12, r);
            }

            c.Slab(2, baseY, 60, 2, frame);
            c.Rect(3, baseY + 1, 58, 1, frame.Dark);
        }

        c.Part(0, 0, 3, 66, frame);
        c.Part(61, 0, 3, 66, frame);
        c.Part(0, 0, 64, 4, frame);
        c.Part(0, 60, 64, 6, frame);
        c.Rect(6, 1, 52, 1, Hex(0xd0c8a0));
        c.Grime(0, 0, 64, 66, r, 0.06f);
        c.Dust(0, 0, 64, 66, r, 0.25f);
    }

    public static void LumberRack(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat steel = InteriorPalette.DarkSteel;
        c.Part(0, 0, 4, 24, steel);
        c.Part(56, 0, 4, 24, steel);
        c.Slab(2, 10, 56, 2, steel);
        c.Slab(2, 21, 56, 3, steel);
        for (int tier = 0; tier < 2; tier++)
        {
            int top = tier == 0 ? 1 : 12;
            InteriorMat wood = InteriorPalette.WoodMat(r);
            for (int row = 0; row < 3; row++)
            {
                int y = top + (row * 3);
                int x = r.RandiRange(0, 5);
                int len = 60 - x - r.RandiRange(0, 5);
                InteriorMat board = InteriorMat.From(InteriorPalette.Vary(wood.Mid, r, 0.06f));
                c.Rect(x, y, len, 3, board.Mid);
                c.Rect(x, y, len, 1, board.Light);
                c.Rect(x, y + 2, len, 1, board.Dark);
                c.Rect(x + len - 1, y, 1, 3, board.Deep);
                c.Set(x + r.RandiRange(3, len - 4), y + 1, board.Deep);
            }
        }

        c.Dust(0, 0, 60, 24, r, 0.3f);
    }

    public static void PaintRack(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat frame = r.Randf() < 0.5f ? InteriorPalette.DarkSteel : InteriorPalette.WoodMat(r);
        c.Rect(0, 0, 40, 56, Hex(0x2a2430));
        c.Rect(3, 3, 34, 49, Hex(0x3a3340));
        foreach (int baseY in new[] { 14, 27, 40, 51 })
        {
            int px = 4;
            while (px < 33)
            {
                if (r.Randf() < 0.12f)
                {
                    px += 7;
                    continue;
                }

                PaintCan(c, px, baseY - 7, InteriorPalette.Pick(r, paintCanColors), r);
                if (baseY >= 27 && r.Randf() < 0.3f)
                {
                    PaintCan(c, px, baseY - 14, InteriorPalette.Pick(r, paintCanColors), r);
                }

                px += 7;
            }

            c.Slab(2, baseY, 36, 2, frame);
            if (r.Randf() < 0.25f)
            {
                c.Rect(r.RandiRange(4, 30), baseY, 3, 1, InteriorPalette.Pick(r, paintCanColors));
            }
        }

        c.Part(0, 0, 3, 56, frame);
        c.Part(37, 0, 3, 56, frame);
        c.Part(0, 0, 40, 3, frame);
        c.Part(0, 52, 40, 4, frame);
        c.Dust(0, 0, 40, 56, r, 0.25f);
    }

    public static void PoolTable(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        Color felt = InteriorPalette.Pick(r, [Hex(0x3a6a52), Hex(0x6a3a3a), Hex(0x3a4a6a)]);
        Color pocket = Hex(0x1c1620);
        c.Polygon([new(4, 0), new(76, 0), new(80, 13), new(0, 13)], wood.Light);
        c.Polygon([new(8, 2), new(72, 2), new(76, 10), new(4, 10)], felt);
        c.Rect(8, 2, 64, 1, felt.Shadowed(0.3f));
        c.Dots(8, 3, 64, 7, felt.Highlighted(0.12f), 24, r);
        for (int i = 0; i < 6; i++)
        {
            int px = 20 + r.RandiRange(0, 40);
            int py = 4 + r.RandiRange(0, 4);
            Color ball = InteriorPalette.Pick(r, InteriorPalette.LabelColors);
            c.Rect(px, py, 2, 2, ball);
            c.Set(px, py, ball.Highlighted(0.5f));
        }

        c.Line(10, 9, 40, 5, Hex(0xd8c090));
        c.Ellipse(5, 1, 5, 3, pocket);
        c.Ellipse(70, 1, 5, 3, pocket);
        c.Ellipse(37, 0, 6, 3, pocket);
        c.Ellipse(1, 9, 5, 4, pocket);
        c.Ellipse(74, 9, 5, 4, pocket);
        c.Part(0, 13, 80, 7, wood);
        for (int x = 10; x < 72; x += 12)
        {
            c.Rect(x, 16, 2, 1, InteriorPalette.Brass.Light);
        }

        c.Part(3, 20, 74, 6, InteriorMat.From(wood.Mid.Shadowed(0.2f)));
        c.Part(4, 20, 10, 16, wood);
        c.Part(66, 20, 10, 16, wood);
        c.Rect(5, 32, 8, 2, wood.Deep);
        c.Rect(67, 32, 8, 2, wood.Deep);
        c.Grime(0, 0, 80, 36, r, 0.08f);
        c.Dust(0, 0, 80, 36, r, 0.25f);
    }

    public static void Dartboard(PixelCanvas c, RandomNumberGenerator r)
    {
        Color red = Hex(0x9a3a34);
        Color green = Hex(0x3f7048);
        Color cream = Hex(0xd0c4a0);
        Color black = Hex(0x24202a);
        for (int py = 0; py < 18; py++)
        {
            for (int px = 0; px < 18; px++)
            {
                float dx = px + 0.5f - 9f;
                float dy = py + 0.5f - 9f;
                float d = MathF.Sqrt((dx * dx) + (dy * dy));
                if (d > 9f)
                {
                    continue;
                }

                float angle = MathF.Atan2(dy, dx) + MathF.PI;
                bool even = (int)MathF.Floor(angle / (MathF.PI / 10f)) % 2 == 0;
                Color color;
                if (d > 7.8f)
                {
                    color = black;
                }
                else if (d > 6.6f)
                {
                    color = even ? red : green;
                }
                else if (d > 3.8f)
                {
                    color = even ? black : cream;
                }
                else if (d > 2.8f)
                {
                    color = even ? red : green;
                }
                else
                {
                    color = d > 1.4f ? green : red;
                }

                if (dx + dy > 6f)
                {
                    color = color.Shadowed(0.2f);
                }
                else if (dx + dy < -6f)
                {
                    color = color.Highlighted(0.12f);
                }

                c.Set(px, py, color);
            }
        }

        int darts = r.RandiRange(0, 3);
        for (int i = 0; i < darts; i++)
        {
            int x = r.RandiRange(4, 12);
            int y = r.RandiRange(5, 13);
            Color flight = InteriorPalette.Pick(r, InteriorPalette.LabelColors);
            c.Set(x, y, Hex(0xb8b8c0));
            c.Set(x + 1, y - 1, flight);
            c.Set(x + 2, y - 2, flight.Shadowed(0.2f));
        }

        c.Dust(0, 0, 18, 18, r, 0.3f);
    }

    public static void BottleShelf(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(0, 0, 80, 36, wood);
        c.Rect(2, 2, 76, 32, Hex(0x3a4650));
        c.Line(10, 32, 34, 3, Hex(0x56646e));
        c.Line(14, 32, 38, 3, Hex(0x4a5862));
        c.Line(52, 32, 72, 3, Hex(0x56646e));
        foreach (int baseY in new[] { 16, 30 })
        {
            int px = 4;
            while (px < 73)
            {
                if (r.Randf() < 0.12f)
                {
                    px += 5;
                    continue;
                }

                int h = r.RandiRange(8, 12);
                c.Bottle(px, baseY - h, h, InteriorPalette.Pick(r, liquorColors), r.Randf() < 0.6f);
                px += 3 + r.RandiRange(1, 2);
            }

            c.Slab(2, baseY, 76, 2, wood);
            c.Rect(2, baseY + 2, 76, 1, wood.Deep);
        }

        c.Dust(0, 0, 80, 36, r, 0.25f);
    }

    public static void KegStack(PixelCanvas c, RandomNumberGenerator r)
    {
        Color tint = InteriorPalette.Pick(r, [Hex(0x8a929c), Hex(0x9a9288), Hex(0x7a8a7c)]);
        ShopProps.Barrel(c, 0, 14, 17, 18, true, tint, r);
        ShopProps.Barrel(c, 17, 14, 17, 18, true, tint.Shadowed(0.1f), r);
        ShopProps.Barrel(c, 8, 0, 17, 15, true, tint.Highlighted(0.05f), r);
        foreach (Vector2I spot in new Vector2I[] { new(3, 20), new(20, 20), new(11, 5) })
        {
            Color label = InteriorPalette.Pick(r, InteriorPalette.LabelColors);
            c.Rect(spot.X, spot.Y, 11, 3, label);
            c.Rect(spot.X, spot.Y, 11, 1, label.Highlighted(0.3f));
            c.Rect(spot.X + 2, spot.Y + 1, 5, 1, label.Highlighted(0.55f));
        }

        c.Grime(0, 0, 34, 32, r, 0.1f);
        c.Dust(0, 0, 34, 32, r, 0.25f);
    }

    public static void MenuBoard(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        Color slate = r.Randf() < 0.5f ? Hex(0x26302c) : Hex(0x1e1e24);
        Color chalk = Hex(0xd8d4c4);
        Color dim = chalk.Shadowed(0.25f);
        c.Part(0, 0, 56, 30, wood);
        c.Rect(2, 2, 52, 26, slate);
        c.Rect(16, 4, 24, 2, chalk);
        c.Rect(18, 7, 20, 1, dim);
        for (int i = 0; i < 4; i++)
        {
            int y = 11 + (i * 4);
            c.Rect(5, y, r.RandiRange(12, 24), 1, i % 2 == 0 ? chalk : dim);
            c.Rect(44, y, r.RandiRange(4, 7), 1, chalk);
        }

        c.Dots(2, 2, 52, 26, slate.Highlighted(0.14f), 50, r);
        c.Dust(0, 0, 56, 30, r, 0.25f);
    }

    public static void DinerCounter(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat panel = InteriorMat.From(InteriorPalette.Pick(r, [Hex(0x9a4a44), Hex(0x4f7a78), Hex(0x8a8a60)]));
        InteriorMat steel = InteriorPalette.Steel;
        c.Part(0, 8, 100, 7, InteriorPalette.Enamel);
        c.Part(2, 15, 96, 21, panel);
        for (int x = 6; x < 96; x += 6)
        {
            c.Rect(x, 17, 1, 17, panel.Dark);
        }

        c.Rect(2, 15, 96, 1, steel.Hi);
        c.Part(0, 36, 100, 4, steel);
        c.Part(10, 2, 6, 6, InteriorPalette.Glass);
        c.Rect(11, 4, 4, 3, Hex(0x4a2c20));
        c.Rect(16, 3, 1, 4, InteriorPalette.Plastic.Mid);
        c.Rect(9, 7, 8, 1, InteriorPalette.Plastic.Mid);
        c.Part(22, 5, 4, 3, InteriorPalette.Enamel);
        c.Part(28, 5, 4, 3, InteriorPalette.Enamel);
        c.Part(42, 3, 5, 5, steel);
        c.Bottle(52, 1, 7, Hex(0xb8403a));
        c.Bottle(56, 2, 6, Hex(0xd0a83c));
        c.Part(80, 1, 15, 7, InteriorPalette.Plastic);
        c.Rect(82, 2, 7, 3, Hex(0x4a8a6a));
        c.Knob(91, 3, Hex(0xd0a83c));
        c.Grime(0, 8, 100, 32, r, 0.1f);
        c.Dust(0, 0, 100, 40, r, 0.25f);
    }

    public static void PieCase(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat steel = InteriorPalette.Steel;
        InteriorMat panel = InteriorMat.From(InteriorPalette.Pick(r, [Hex(0x9a4a44), Hex(0x4f7a78), Hex(0xc4c6c0)]));
        c.Part(0, 27, 36, 13, panel);
        c.Rect(17, 29, 1, 8, panel.Deep);
        c.Rect(15, 31, 1, 4, steel.Hi);
        c.Rect(19, 31, 1, 4, steel.Hi);
        c.Rect(3, 4, 30, 23, Hex(0x3c4a52));
        foreach (int baseY in new[] { 14, 25 })
        {
            foreach (int x in new[] { 4, 13, 22 })
            {
                if (r.Randf() < 0.85f)
                {
                    Pie(c, x, baseY, r);
                }
            }

            c.Slab(3, baseY, 30, 2, InteriorPalette.Glass);
        }

        Glare(c, 3, 4, 30, 23);
        c.Part(0, 4, 3, 23, steel);
        c.Part(33, 4, 3, 23, steel);
        c.Part(0, 0, 36, 4, steel);
        c.Rect(10, 1, 16, 2, Hex(0xb8483a));
        c.Grime(0, 27, 36, 13, r, 0.1f);
        c.Dust(0, 0, 36, 40, r, 0.25f);
    }

    private static Color Hex(int rgb)
        => InteriorPalette.Hex(rgb);

    private static void Glare(PixelCanvas c, int x, int y, int w, int h)
    {
        Color shine = Hex(0xe8f0f0).WithAlpha(0.18f);
        int run = Math.Min(h - 3, w - 9);
        c.Line(x + 3, y + h - 2, x + 3 + run, y + 1, shine);
        c.Line(x + 6, y + h - 2, x + 6 + run, y + 1, shine);
    }

    private static int Pastry(PixelCanvas c, int x, int baseY, int kind, RandomNumberGenerator r)
    {
        Color crust = InteriorPalette.Vary(Hex(0xb8844a), r, 0.1f);
        if (kind == 0)
        {
            c.Ellipse(x, baseY - 6, 9, 6, crust);
            c.Set(x + 2, baseY - 5, crust.Highlighted(0.4f));
            c.Set(x + 4, baseY - 5, crust.Shadowed(0.3f));
            c.Set(x + 6, baseY - 4, crust.Shadowed(0.3f));
            c.Rect(x + 2, baseY - 1, 5, 1, crust.Shadowed(0.35f));
            return 9;
        }

        if (kind == 1)
        {
            Color glaze = InteriorPalette.Pick(r, [Hex(0xc890a0), Hex(0x6a4a30), Hex(0xd8d0b8)]);
            c.Ellipse(x, baseY - 5, 7, 5, glaze);
            c.Set(x + 3, baseY - 3, Hex(0x3a2a24));
            c.Set(x + 1, baseY - 4, glaze.Highlighted(0.4f));
            c.Rect(x + 1, baseY - 1, 5, 1, glaze.Shadowed(0.3f));
            return 7;
        }

        if (kind == 2)
        {
            Color roll = crust.Highlighted(0.08f);
            c.Ellipse(x, baseY - 5, 9, 5, roll);
            c.Set(x + 2, baseY - 4, roll.Highlighted(0.4f));
            c.Set(x + 3, baseY - 3, roll.Shadowed(0.3f));
            c.Set(x + 5, baseY - 3, roll.Shadowed(0.3f));
            c.Rect(x + 1, baseY - 1, 7, 1, roll.Shadowed(0.35f));
            return 9;
        }

        if (kind == 3)
        {
            Color frosting = InteriorPalette.Pick(r, [Hex(0xc890a0), Hex(0xd8d0b8), Hex(0x6a4a30)]);
            c.Rect(x, baseY - 6, 8, 6, Hex(0xd8c8a0));
            c.Rect(x + 7, baseY - 6, 1, 6, Hex(0xd8c8a0).Shadowed(0.3f));
            c.Rect(x, baseY - 7, 8, 2, frosting);
            c.Rect(x, baseY - 7, 8, 1, frosting.Highlighted(0.3f));
            c.Set(x + 3, baseY - 8, Hex(0xb8403a));
            return 8;
        }

        if (kind == 4)
        {
            for (int i = 0; i < 3; i++)
            {
                int h = r.RandiRange(7, 10);
                c.Rect(x + (i * 2), baseY - h, 2, h, crust);
                c.Rect(x + (i * 2), baseY - h, 1, h, crust.Highlighted(0.3f));
                c.Rect(x + (i * 2) + 1, baseY - h + 1, 1, h - 1, crust.Shadowed(0.3f));
            }

            return 6;
        }

        c.Ellipse(x, baseY - 5, 6, 5, crust);
        c.Set(x + 1, baseY - 4, crust.Highlighted(0.4f));
        c.Set(x + 3, baseY - 2, crust.Shadowed(0.3f));
        c.Rect(x + 1, baseY - 1, 4, 1, crust.Shadowed(0.35f));
        return 6;
    }

    private static void Pie(PixelCanvas c, int x, int baseY, RandomNumberGenerator r)
    {
        Color filling = InteriorPalette.Vary(InteriorPalette.Pick(r, pieColors), r, 0.08f);
        c.Ellipse(x, baseY - 6, 10, 5, filling);
        c.Rect(x + 1, baseY - 2, 8, 2, InteriorPalette.Steel.Light);
        c.Rect(x + 1, baseY - 2, 8, 1, filling.Shadowed(0.2f));
        c.Line(x + 2, baseY - 5, x + 6, baseY - 3, filling.Shadowed(0.3f));
        c.Line(x + 6, baseY - 5, x + 3, baseY - 3, filling.Shadowed(0.3f));
        c.Set(x + 2, baseY - 5, filling.Highlighted(0.4f));
        c.Rect(x + 1, baseY - 1, 8, 1, InteriorPalette.Steel.Dark);
    }

    private static void MedRow(PixelCanvas c, int x, int y, int w, int h, RandomNumberGenerator r)
    {
        int px = x;
        int baseY = y + h;
        while (px < x + w - 4)
        {
            int kind = r.RandiRange(0, 2);
            if (kind == 0)
            {
                int bh = r.RandiRange(6, 9);
                c.Bottle(px, baseY - bh, bh, InteriorPalette.Pick(r, [Hex(0xb07838), Hex(0x5a8a58), Hex(0xd8d0b8)]), true);
                c.Set(px + 1, baseY - bh, Hex(0xe8e0d0));
                px += 3 + r.RandiRange(0, 1);
            }
            else if (kind == 1)
            {
                int bw = r.RandiRange(4, 6);
                int bh = r.RandiRange(6, 9);
                Color pale = InteriorPalette.Pick(r, [Hex(0xd8d4c4), Hex(0xc4d0d0), Hex(0xd0c0c0)]);
                c.Rect(px, baseY - bh, bw, bh, pale);
                c.Rect(px, baseY - bh, 1, bh, pale.Highlighted(0.2f));
                c.Rect(px + bw - 1, baseY - bh, 1, bh, pale.Shadowed(0.3f));
                c.Rect(px + 1, baseY - bh + 2, bw - 2, 2, InteriorPalette.Pick(r, InteriorPalette.LabelColors));
                px += bw;
            }
            else
            {
                Color lid = InteriorPalette.Pick(r, InteriorPalette.LabelColors);
                c.Rect(px, baseY - 5, 5, 5, Hex(0xe0dccc));
                c.Rect(px + 4, baseY - 5, 1, 5, Hex(0xe0dccc).Shadowed(0.3f));
                c.Rect(px, baseY - 6, 5, 2, lid);
                c.Rect(px, baseY - 6, 5, 1, lid.Highlighted(0.3f));
                px += 5;
            }

            px += r.RandiRange(0, 1);
        }
    }

    private static void ToolRow(PixelCanvas c, int x, int y, int w, int h, RandomNumberGenerator r)
    {
        int px = x;
        int baseY = y + h;
        while (px < x + w - 12)
        {
            int kind = r.RandiRange(0, 3);
            if (kind == 0)
            {
                InteriorMat handle = InteriorPalette.WoodMat(r);
                c.Rect(px + 1, baseY - 11, 2, 11, handle.Mid);
                c.Rect(px + 1, baseY - 11, 1, 11, handle.Light);
                c.Rect(px - 1, baseY - 12, 6, 3, InteriorPalette.Steel.Mid);
                c.Rect(px - 1, baseY - 12, 6, 1, InteriorPalette.Steel.Hi);
                px += 6;
            }
            else if (kind == 1)
            {
                c.Part(px, baseY - 8, 8, 8, InteriorMat.From(InteriorPalette.Pick(r, [Hex(0x7a4a3a), Hex(0x5a6a7a), Hex(0x7a7a72)])));
                c.Line(px, baseY - 8, px + 3, baseY - 11, InteriorPalette.Steel.Mid);
                c.Line(px + 3, baseY - 11, px + 7, baseY - 8, InteriorPalette.Steel.Mid);
                px += 10;
            }
            else if (kind == 2)
            {
                c.Part(px, baseY - 7, 12, 7, InteriorMat.Hex(0xa8483a));
                c.Rect(px + 4, baseY - 9, 4, 2, InteriorPalette.DarkSteel.Mid);
                c.Rect(px + 5, baseY - 5, 2, 1, InteriorPalette.Brass.Light);
                px += 14;
            }
            else
            {
                c.Part(px, baseY - 5, 6, 5, InteriorPalette.Cardboard);
                c.Part(px + 1, baseY - 9, 6, 4, InteriorPalette.Cardboard);
                c.Rect(px + 2, baseY - 7, 3, 1, InteriorPalette.Pick(r, InteriorPalette.LabelColors));
                px += 8;
            }

            px += r.RandiRange(0, 1);
        }
    }

    private static void PaintCan(PixelCanvas c, int x, int y, Color color, RandomNumberGenerator r)
    {
        c.Rect(x, y, 6, 7, InteriorPalette.Steel.Mid);
        c.Rect(x, y, 6, 1, InteriorPalette.Steel.Hi);
        c.Rect(x, y + 6, 6, 1, InteriorPalette.Steel.Dark);
        c.Rect(x, y + 2, 6, 3, color);
        c.Rect(x, y + 2, 1, 3, color.Highlighted(0.3f));
        c.Rect(x + 5, y + 2, 1, 3, color.Shadowed(0.35f));
        c.Rect(x + 2, y + 3, 2, 1, color.Highlighted(0.55f));
        if (r.Randf() < 0.2f)
        {
            c.Rect(x + 2, y + 1, 1, 2, color);
        }
    }
}
