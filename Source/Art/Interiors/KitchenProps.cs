namespace Markwardt.ZombieSurvival;

/// <summary>Painters for kitchen and dining furniture.</summary>
internal static class KitchenProps
{
    public static void Fridge(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat body = InteriorMat.From(InteriorPalette.Pick(r, [InteriorPalette.Hex(0xc4c6c0), InteriorPalette.Hex(0xb8b49c), InteriorPalette.Hex(0x9aa8a2), InteriorPalette.Hex(0x8a929c)]));
        c.Part(0, 0, 28, 62, body);
        c.Rect(1, 20, 26, 1, body.Deep);
        c.Rect(1, 21, 26, 1, body.Light);
        c.Rect(2, 59, 24, 2, body.Deep.Shadowed(0.2f));
        c.Rect(2, 56, 24, 1, body.Dark);
        c.Rect(22, 6, 2, 11, InteriorPalette.Steel.Deep);
        c.Rect(21, 6, 1, 11, InteriorPalette.Steel.Hi);
        c.Rect(22, 6, 1, 11, InteriorPalette.Steel.Light);
        c.Rect(22, 26, 2, 16, InteriorPalette.Steel.Deep);
        c.Rect(21, 26, 1, 16, InteriorPalette.Steel.Hi);
        c.Rect(22, 26, 1, 16, InteriorPalette.Steel.Light);
        c.Rect(3, 3, 14, 1, body.Light);
        c.Rect(8, 7, 5, 1, body.Dark);
        int magnets = r.RandiRange(3, 6);
        for (int i = 0; i < magnets; i++)
        {
            Color color = InteriorPalette.Pick(r, InteriorPalette.LabelColors);
            c.Rect(r.RandiRange(3, 17), r.RandiRange(24, 50), 2, 2, color);
        }

        if (r.Randf() < 0.7f)
        {
            c.Rect(6, 30, 7, 9, InteriorPalette.Hex(0xd9d2b8));
            c.Rect(7, 32, 5, 1, InteriorPalette.Hex(0x6a6070));
            c.Rect(7, 34, 4, 1, InteriorPalette.Hex(0x6a6070));
            c.Rect(7, 36, 5, 1, InteriorPalette.Hex(0x6a6070));
            c.Rect(9, 29, 1, 2, InteriorPalette.Hex(0xc8403a));
        }

        c.Rect(18, 45, 3, 5, body.Dark.Shadowed(0.2f));
        c.Line(4, 46, 8, 52, InteriorPalette.Hex(0x7a4a2a));
        c.Dots(2, 2, 24, 56, InteriorPalette.Hex(0x7a4a2a), 3, r);
        c.Grime(0, 0, 28, 62, r, 0.1f, 0.06f);
        c.Dust(0, 0, 28, 62, r, 0.35f);
    }

    public static void Stove(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat body = InteriorMat.From(InteriorPalette.Pick(r, [InteriorPalette.Hex(0xc4c6c0), InteriorPalette.Hex(0x8a929c), InteriorPalette.Hex(0x2f323a)]));
        c.Part(0, 0, 34, 44, body);
        c.Part(1, 0, 32, 9, body);
        for (int i = 0; i < 4; i++)
        {
            c.Knob(5 + (i * 6), 3, InteriorPalette.Steel.Mid);
        }

        c.Rect(28, 3, 3, 3, InteriorPalette.Hex(0x1c1c22));
        c.Set(29, 4, InteriorPalette.Hex(0xc8403a));
        c.Rect(1, 9, 32, 4, InteriorPalette.Plastic.Deep);
        c.Rect(1, 9, 32, 1, InteriorPalette.Plastic.Light);
        for (int i = 0; i < 4; i++)
        {
            int x = 3 + ((i % 2) * 15) + ((i / 2) * 7);
            c.Rect(x, 10, 7, 2, InteriorPalette.Hex(0x14141a));
            c.Rect(x + 1, 10, 5, 1, InteriorPalette.Steel.Dark);
            c.Set(x + 3, 10, InteriorPalette.Hex(0x6a3a2a));
        }

        c.Part(3, 15, 28, 24, body);
        c.Rect(7, 17, 20, 2, InteriorPalette.Steel.Hi);
        c.Rect(7, 18, 20, 1, InteriorPalette.Steel.Dark);
        c.Part(7, 21, 20, 12, InteriorPalette.Plastic);
        c.Rect(8, 22, 18, 9, InteriorPalette.Hex(0x1a1a20));
        for (int i = 0; i < 4; i++)
        {
            c.Line(10 + (i * 3), 31, 15 + (i * 3), 23, InteriorPalette.Hex(0x33343c));
        }

        c.Rect(9, 36, 16, 1, body.Dark);
        c.Rect(3, 41, 28, 1, body.Deep);
        c.Rect(2, 42, 3, 2, InteriorPalette.Plastic.Deep);
        c.Rect(29, 42, 3, 2, InteriorPalette.Plastic.Deep);
        if (r.Randf() < 0.6f)
        {
            c.Part(20, 3, 10, 6, InteriorPalette.DarkSteel);
            c.Rect(18, 4, 2, 1, InteriorPalette.DarkSteel.Dark);
            c.Rect(21, 4, 6, 1, InteriorPalette.DarkSteel.Hi);
        }

        c.Dots(4, 16, 26, 26, InteriorPalette.Stain, 5, r);
        c.Dust(0, 0, 34, 44, r, 0.3f);
    }

    public static void SinkCounter(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        InteriorMat top = InteriorMat.From(InteriorPalette.Pick(r, [InteriorPalette.Hex(0x9a9a98), InteriorPalette.Hex(0xb0a690), InteriorPalette.Hex(0x707882)]));
        c.Part(0, 11, 52, 29, wood);
        c.Part(2, 13, 23, 22, wood);
        c.Part(27, 13, 23, 22, wood);
        c.Rect(4, 15, 19, 1, wood.Light);
        c.Rect(29, 15, 19, 1, wood.Light);
        c.Rect(5, 17, 17, 14, wood.Mid.Shadowed(0.08f));
        c.Rect(30, 17, 17, 14, wood.Mid.Shadowed(0.08f));
        c.Frame(5, 17, 17, 14, wood.Dark);
        c.Frame(30, 17, 17, 14, wood.Dark);
        c.Knob(20, 14, InteriorPalette.Steel.Mid);
        c.Knob(30, 14, InteriorPalette.Steel.Mid);
        c.Rect(2, 36, 48, 3, wood.Deep);
        c.Part(0, 6, 52, 6, top);
        c.Rect(1, 7, 50, 1, top.Hi);
        c.Part(15, 6, 22, 4, InteriorPalette.Steel);
        c.Rect(16, 8, 20, 1, InteriorPalette.DarkSteel.Deep);
        c.Rect(16, 7, 20, 1, InteriorPalette.Steel.Hi);
        c.Rect(25, 1, 3, 6, InteriorPalette.Steel.Mid);
        c.Rect(25, 0, 7, 2, InteriorPalette.Steel.Mid);
        c.Rect(25, 0, 7, 1, InteriorPalette.Steel.Hi);
        c.Rect(31, 0, 1, 4, InteriorPalette.Steel.Dark);
        c.Rect(21, 3, 2, 3, InteriorPalette.Steel.Dark);
        if (r.Randf() < 0.7f)
        {
            c.Part(4, 2, 8, 5, InteriorMat.Hex(0xd8d0bc));
            c.Rect(5, 4, 6, 1, InteriorPalette.Hex(0x7a8aa0));
            c.Part(40, 3, 5, 4, InteriorMat.From(InteriorPalette.Pick(r, InteriorPalette.PaintColors)));
        }

        c.Dust(0, 0, 52, 40, r, 0.25f);
    }

    public static void Counter(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = r.Randf() < 0.5f ? InteriorPalette.WoodMat(r) : InteriorMat.From(InteriorPalette.Pick(r, InteriorPalette.PaintColors));
        InteriorMat top = InteriorMat.From(InteriorPalette.Pick(r, [InteriorPalette.Hex(0x9a9a98), InteriorPalette.Hex(0xb0a690), InteriorPalette.Hex(0x8a6a4a)]));
        c.Part(0, 9, 52, 31, wood);
        for (int i = 0; i < 3; i++)
        {
            c.Part(3 + (i * 16), 13, 15, 22, wood);
            c.Rect(5 + (i * 16), 15, 11, 1, wood.Light);
            c.Rect(6 + (i * 16), 18, 9, 14, wood.Mid.Shadowed(0.08f));
            c.Frame(6 + (i * 16), 18, 9, 14, wood.Dark);
        }

        c.Rect(2, 37, 48, 2, wood.Deep);
        c.Part(0, 5, 52, 6, top);
        c.Rect(1, 6, 50, 1, top.Hi);
        if (r.Randf() < 0.6f)
        {
            c.Part(6, 0, 10, 6, InteriorMat.Hex(0xd0c8b0));
            c.Rect(7, 1, 8, 1, InteriorPalette.Hex(0x9a4a3a));
        }

        c.Rect(30, 2, 6, 3, InteriorPalette.Hex(0xd7cdb8));
        c.Rect(36, 3, 2, 1, InteriorPalette.Hex(0xd7cdb8).Shadowed(0.3f));
        c.Rect(40, 1, 8, 4, InteriorPalette.Hex(0xc4bca4));
        c.Rect(41, 2, 6, 1, InteriorPalette.Hex(0x8a8070));
        c.Dust(0, 0, 52, 40, r, 0.25f);
    }

    public static void KitchenTable(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        bool cloth = r.Randf() < 0.4f;
        c.Part(8, 10, 3, 11, InteriorMat.From(wood.Dark));
        c.Part(37, 10, 3, 11, InteriorMat.From(wood.Dark));
        c.Part(2, 11, 4, 15, wood);
        c.Part(42, 11, 4, 15, wood);
        c.Rect(6, 12, 36, 2, wood.Deep);
        if (cloth)
        {
            Color a = InteriorPalette.Pick(r, [InteriorPalette.Hex(0xb04a46), InteriorPalette.Hex(0x4a6a9a), InteriorPalette.Hex(0xb8a050)]);
            Color b = InteriorPalette.Hex(0xd0c8b4);
            c.Rect(0, 4, 48, 4, b.Highlighted(0.1f));
            c.Rect(1, 8, 46, 9, b);
            for (int x = 0; x < 48; x += 4)
            {
                c.Rect(x, 4, 2, 4, a.Mixed(b, 0.2f));
                c.Rect(x + 1, 8, 2, 9, a.Mixed(b, 0.4f));
            }

            for (int y = 9; y < 17; y += 4)
            {
                c.Rect(1, y, 46, 1, a.Mixed(b, 0.5f));
            }

            for (int x = 1; x < 47; x++)
            {
                c.Set(x, 16 + ((x / 3) % 2), b.Shadowed(0.35f));
            }
        }
        else
        {
            c.Part(0, 5, 48, 7, wood);
            c.Planks(1, 6, 46, 3, wood, r, 3);
            c.Rect(2, 10, 44, 1, wood.Deep);
        }

        c.Part(10, 1, 10, 4, InteriorMat.Hex(0xd0c8b0));
        c.Rect(12, 2, 6, 1, InteriorPalette.Hex(0xb0a890));
        c.Rect(30, 1, 2, 4, InteriorPalette.Hex(0xe0d8c8));
        c.Rect(33, 2, 2, 3, InteriorPalette.Hex(0x9a9aa0));
        c.Dust(0, 0, 48, 26, r, 0.25f);
    }

    public static void Chair(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(2, 2, 3, 26, wood);
        c.Part(13, 2, 3, 26, wood);
        c.Part(5, 4, 8, 2, wood);
        c.Part(5, 8, 8, 2, wood);
        c.Rect(6, 6, 6, 2, wood.Deep);
        c.Rect(6, 10, 6, 2, wood.Deep);
        c.Part(0, 13, 18, 5, wood);
        c.Rect(1, 14, 16, 1, wood.Hi);
        if (r.Randf() < 0.6f)
        {
            InteriorMat pad = InteriorPalette.FabricMat(r);
            c.Round(1, 11, 16, 4, pad);
        }

        c.Part(3, 18, 3, 10, wood);
        c.Part(12, 18, 3, 10, wood);
        c.Rect(5, 22, 8, 1, wood.Dark);
        c.Dust(0, 0, 18, 28, r, 0.3f);
    }

    public static void WallCupboard(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = r.Randf() < 0.5f ? InteriorPalette.WoodMat(r) : InteriorMat.From(InteriorPalette.Pick(r, InteriorPalette.PaintColors));
        c.Part(0, 0, 40, 30, wood);
        bool ajar = r.Randf() < 0.35f;
        c.Part(2, 2, 17, 25, wood);
        if (ajar)
        {
            c.Rect(21, 3, 17, 23, InteriorPalette.Hex(0x1c1620));
            c.Rect(21, 14, 17, 1, wood.Deep);
            c.Goods(22, 4, 15, 10, r);
            c.Goods(22, 15, 15, 10, r);
            c.Part(33, 2, 6, 25, wood);
            c.Rect(34, 3, 1, 22, wood.Light);
        }
        else
        {
            c.Part(21, 2, 17, 25, wood);
        }

        c.Rect(4, 4, 13, 21, wood.Mid.Shadowed(0.06f));
        c.Frame(4, 4, 13, 21, wood.Dark);
        if (!ajar)
        {
            c.Rect(23, 4, 13, 21, wood.Mid.Shadowed(0.06f));
            c.Frame(23, 4, 13, 21, wood.Dark);
            c.Knob(21, 22, InteriorPalette.Steel.Mid);
        }

        c.Knob(16, 22, InteriorPalette.Steel.Mid);
        c.Rect(1, 28, 38, 1, wood.Deep);
        c.Dust(0, 0, 40, 30, r, 0.3f);
    }

    public static void Stool(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat seat = InteriorMat.From(InteriorPalette.Pick(r, [InteriorPalette.Hex(0x9a3a3c), InteriorPalette.Hex(0x3a5a76), InteriorPalette.Hex(0x3a3a42)]));
        c.Rect(6, 5, 2, 15, InteriorPalette.Steel.Mid);
        c.Rect(6, 5, 1, 15, InteriorPalette.Steel.Hi);
        c.Rect(3, 14, 8, 1, InteriorPalette.Steel.Dark);
        c.Rect(4, 15, 6, 1, InteriorPalette.Steel.Deep);
        c.Rect(2, 19, 10, 1, InteriorPalette.Steel.Dark);
        c.Part(3, 20, 8, 2, InteriorPalette.DarkSteel);
        c.Ellipse(0, 0, 14, 7, seat.Deep);
        c.Ellipse(1, 0, 12, 5, seat.Mid);
        c.Ellipse(2, 1, 6, 2, seat.Light);
        c.Rect(2, 5, 10, 1, seat.Dark);
        c.Dust(0, 0, 14, 22, r, 0.3f);
    }

    public static void RoundTable(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(14, 10, 4, 13, wood);
        c.Part(7, 22, 18, 4, wood);
        c.Rect(8, 23, 16, 1, wood.Light);
        c.Ellipse(0, 3, 32, 8, wood.Deep);
        c.Ellipse(1, 3, 30, 6, wood.Light);
        c.Ellipse(3, 4, 26, 4, wood.Mid);
        c.Rect(2, 8, 28, 3, wood.Mid);
        c.Rect(3, 10, 26, 1, wood.Deep);
        c.Rect(2, 8, 28, 1, wood.Dark);
        if (r.Randf() < 0.6f)
        {
            c.Rect(14, 0, 3, 4, InteriorPalette.Hex(0xd8d0b8));
            c.Set(15, 0, InteriorPalette.Hex(0xe8a84c));
        }

        c.Rect(8, 5, 4, 2, InteriorPalette.Hex(0xd0c8b0));
        c.Dust(0, 0, 32, 26, r, 0.25f);
    }

    public static void Booth(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat vinyl = InteriorMat.From(InteriorPalette.Pick(r, [InteriorPalette.Hex(0x8a3a3a), InteriorPalette.Hex(0x3a5a6a), InteriorPalette.Hex(0x5a4a6a), InteriorPalette.Hex(0x4a6a4a)]));
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Round(0, 0, 64, 26, vinyl);
        c.Rect(2, 2, 60, 1, vinyl.Hi);
        for (int i = 0; i < 6; i++)
        {
            int x = 2 + (i * 10);
            c.Rect(x + 9, 4, 1, 18, vinyl.Deep);
            c.Rect(x + 3, 6, 3, 14, vinyl.Light);
            for (int y = 8; y < 20; y += 4)
            {
                c.Set(x + 4, y, vinyl.Deep);
            }
        }

        c.Round(2, 22, 60, 10, InteriorMat.From(vinyl.Mid.Highlighted(0.05f)));
        c.Part(2, 32, 60, 10, InteriorMat.From(vinyl.Dark));
        c.Rect(3, 36, 58, 1, vinyl.Deep);
        c.Rect(4, 42, 5, 2, wood.Deep);
        c.Rect(55, 42, 5, 2, wood.Deep);
        c.Part(30, 36, 4, 7, InteriorPalette.DarkSteel);
        c.Part(22, 42, 20, 2, InteriorPalette.DarkSteel);
        c.Part(6, 27, 52, 5, wood);
        c.Rect(7, 28, 50, 1, wood.Hi);
        c.Rect(8, 31, 48, 1, wood.Deep);
        c.Part(12, 21, 4, 7, InteriorMat.Hex(0x9a3a32));
        c.Part(22, 22, 4, 6, InteriorMat.Hex(0xc8a040));
        c.Part(40, 22, 5, 6, InteriorPalette.Steel);
        c.Rect(41, 23, 3, 1, InteriorPalette.Steel.Hi);
        c.Rect(48, 25, 6, 2, InteriorPalette.Hex(0xd0c8b0));
        c.Dust(0, 0, 64, 44, r, 0.25f);
    }

    public static void BarCounter(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        InteriorMat dark = InteriorMat.From(wood.Dark);
        c.Part(2, 0, 92, 24, InteriorMat.From(wood.Deep.Highlighted(0.05f)));
        c.Slab(4, 9, 88, 2, dark);
        c.Rect(4, 11, 88, 1, wood.Deep);
        c.Slab(4, 17, 88, 2, dark);
        c.Rect(4, 2, 88, 1, wood.Dark);
        for (int row = 0; row < 2; row++)
        {
            int baseY = row == 0 ? 9 : 17;
            int px = 6;
            while (px < 88)
            {
                if (r.Randf() < 0.12f)
                {
                    px += 4;
                    continue;
                }

                int h = row == 0 ? r.RandiRange(6, 8) : r.RandiRange(4, 5);
                Color color = InteriorPalette.Pick(r, [InteriorPalette.Hex(0x4a7a4a), InteriorPalette.Hex(0x8a5a2a), InteriorPalette.Hex(0xa8a070), InteriorPalette.Hex(0x3a5a8a), InteriorPalette.Hex(0x7a3a4a), InteriorPalette.Hex(0x6a8a8a)]);
                c.Bottle(px, baseY - h, h, color, r.Randf() < 0.6f);
                px += 4;
            }
        }

        c.Part(0, 21, 96, 5, InteriorMat.From(wood.Light));
        c.Rect(1, 22, 94, 1, wood.Hi);
        c.Part(0, 25, 96, 15, wood);
        for (int i = 0; i < 4; i++)
        {
            int x = 3 + (i * 23);
            c.Part(x, 28, 20, 9, dark);
            c.Rect(x + 2, 30, 16, 1, wood.Mid);
            c.Rect(x + 1, 36, 18, 1, wood.Deep);
        }

        c.Rect(2, 37, 92, 2, InteriorPalette.Brass.Mid);
        c.Rect(2, 37, 92, 1, InteriorPalette.Brass.Hi);
        for (int i = 0; i < 3; i++)
        {
            int x = 40 + (i * 7);
            c.Rect(x, 15, 2, 7, InteriorPalette.Steel.Mid);
            c.Rect(x - 1, 13, 4, 3, InteriorMat.From(InteriorPalette.Pick(r, InteriorPalette.LabelColors)).Mid);
        }

        for (int i = 0; i < 3; i++)
        {
            int x = r.RandiRange(6, 36);
            c.Part(x + (i * 22), 18, 4, 4, InteriorMat.Hex(0xb8c0bc));
        }

        c.Dust(0, 0, 96, 40, r, 0.25f);
    }

    public static void Jukebox(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat shell = InteriorPalette.WoodMat(r);
        // Unpowered: the lit panels are now dull painted glass tinted by the old light color.
        Color glow = InteriorPalette.Pick(r, [InteriorPalette.Hex(0x6a5a4a), InteriorPalette.Hex(0x6a4a4a), InteriorPalette.Hex(0x4a5a6a)]);
        c.Ellipse(0, 0, 28, 26, shell.Deep);
        c.Ellipse(1, 1, 26, 24, shell.Mid);
        c.Ellipse(2, 2, 24, 22, shell.Light);
        c.Part(0, 12, 28, 38, shell);
        c.Ellipse(4, 4, 20, 20, InteriorPalette.Hex(0x1c1620));
        c.Ellipse(5, 5, 18, 18, glow.Shadowed(0.3f));
        for (int x = 6; x < 22; x += 3)
        {
            c.Rect(x, 8, 1, 14, glow.Highlighted(0.3f));
        }

        c.Ellipse(8, 7, 7, 5, glow.Highlighted(0.55f));
        c.Rect(4, 18, 20, 7, InteriorPalette.Hex(0x1c1620));
        c.Rect(5, 19, 18, 5, glow.Shadowed(0.2f));
        c.Rect(7, 20, 14, 2, glow.Highlighted(0.5f));
        c.Part(4, 27, 20, 6, InteriorPalette.Steel);
        for (int i = 0; i < 5; i++)
        {
            c.Rect(6 + (i * 4), 29, 2, 2, InteriorPalette.Pick(r, InteriorPalette.LabelColors));
        }

        c.Part(3, 35, 22, 11, InteriorMat.From(shell.Dark));
        c.Dither(5, 37, 18, 7, InteriorPalette.Hex(0x3a2c24), InteriorPalette.Hex(0x6a5a40));
        c.Rect(2, 46, 24, 4, shell.Deep);
        c.Rect(3, 47, 22, 1, shell.Dark);
        c.Rect(3, 12, 22, 1, InteriorPalette.Steel.Hi);
        c.Dust(0, 0, 28, 50, r, 0.3f);
    }
}
