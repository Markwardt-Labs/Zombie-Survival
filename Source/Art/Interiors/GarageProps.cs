namespace Markwardt.ZombieSurvival;

/// <summary>Painters for garage, workshop and laundry equipment.</summary>
internal static class GarageProps
{
    public static void TireStack(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat rubber = InteriorMat.From(InteriorPalette.Hex(0x35353d));
        for (int i = 0; i < 3; i++)
        {
            int y = 10 + (i * 10);
            int x = i == 1 ? 1 : 0;
            int w = i == 1 ? 27 : 28;
            c.Round(x, y, w, 10, rubber);
            c.Rect(x + 2, y + 1, w - 4, 1, rubber.Light);
            c.Rect(x + 3, y + 4, w - 6, 2, rubber.Dark);
            for (int t = x + 3; t < x + w - 3; t += 3)
            {
                c.Rect(t, y + 7, 2, 2, rubber.Deep);
            }

            c.Rect(x + 8, y + 5, 3, 1, InteriorPalette.Hex(0x6a6a72));
        }

        c.Ellipse(0, 0, 28, 12, rubber.Deep);
        c.Ellipse(1, 0, 26, 11, rubber.Mid);
        c.Ellipse(2, 1, 24, 9, rubber.Light);
        c.Ellipse(6, 2, 16, 7, InteriorPalette.Steel.Mid);
        c.Ellipse(8, 3, 12, 5, InteriorPalette.Steel.Dark);
        c.Ellipse(11, 4, 6, 3, InteriorPalette.Hex(0x1c1620));
        c.Rect(8, 3, 6, 1, InteriorPalette.Steel.Hi);
        c.Dots(0, 0, 28, 30, InteriorPalette.Dust.Shadowed(0.4f), 6, r);
        c.Dust(0, 0, 28, 30, r, 0.35f);
    }

    public static void Toolbox(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat body = InteriorMat.From(InteriorPalette.Pick(r, [InteriorPalette.Hex(0xa8403a), InteriorPalette.Hex(0x3a5a8a), InteriorPalette.Hex(0xb8963c)]));
        c.Part(0, 6, 26, 12, body);
        c.Rect(1, 10, 24, 1, body.Deep);
        c.Rect(1, 11, 24, 1, body.Light);
        c.Rect(7, 1, 12, 1, InteriorPalette.Steel.Mid);
        c.Rect(6, 2, 1, 5, InteriorPalette.Steel.Mid);
        c.Rect(19, 2, 1, 5, InteriorPalette.Steel.Dark);
        c.Rect(7, 1, 12, 1, InteriorPalette.Steel.Hi);
        c.Rect(11, 3, 4, 3, InteriorPalette.Plastic.Mid);
        c.Part(2, 9, 4, 4, InteriorPalette.Steel);
        c.Part(20, 9, 4, 4, InteriorPalette.Steel);
        c.Rect(11, 8, 4, 4, InteriorPalette.Brass.Mid);
        c.Rect(2, 15, 22, 1, body.Dark);
        c.Dots(1, 6, 24, 12, InteriorPalette.Hex(0x7a4a2a), 3, r);
        c.Dust(0, 0, 26, 18, r, 0.3f);
    }

    public static void Workbench(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        InteriorMat peg = InteriorMat.Hex(0x6a5a44);
        c.Part(2, 0, 66, 17, peg);
        for (int y = 3; y < 15; y += 3)
        {
            for (int x = 5; x < 66; x += 4)
            {
                c.Set(x, y, peg.Deep);
            }
        }

        c.Rect(8, 3, 2, 8, InteriorPalette.Steel.Mid);
        c.Rect(6, 2, 6, 3, InteriorPalette.Steel.Dark);
        c.Rect(18, 2, 1, 11, InteriorPalette.Hex(0x8a6240));
        c.Rect(16, 2, 5, 3, InteriorPalette.Steel.Mid);
        c.Line(28, 4, 28, 13, InteriorPalette.Steel.Light);
        c.Line(30, 4, 30, 13, InteriorPalette.Steel.Light);
        c.Rect(28, 3, 3, 2, InteriorPalette.Steel.Dark);
        c.Polygon([new(38, 3), new(52, 3), new(52, 8), new(38, 11)], InteriorPalette.Steel.Light);
        c.Rect(36, 7, 3, 4, InteriorPalette.Hex(0xb8403a));
        c.Rect(58, 3, 6, 8, InteriorPalette.Hex(0xb8403a).Shadowed(0.1f));
        c.Rect(58, 3, 6, 1, InteriorPalette.Hex(0xd8d0b0));
        c.Part(4, 28, 3, 11, wood);
        c.Part(63, 28, 3, 11, wood);
        c.Part(46, 24, 22, 11, wood);
        c.Rect(48, 26, 18, 1, wood.Light);
        c.Rect(54, 30, 6, 1, InteriorPalette.Steel.Mid);
        c.Part(4, 33, 60, 3, InteriorMat.From(wood.Dark));
        c.Rect(10, 30, 4, 3, InteriorPalette.Hex(0xb89a48));
        c.Rect(18, 29, 5, 4, InteriorPalette.Hex(0x4a6a8a));
        c.Part(0, 19, 70, 5, wood);
        c.Rect(1, 20, 68, 1, wood.Hi);
        c.Rect(2, 22, 66, 1, wood.Deep);
        c.Part(8, 12, 9, 8, InteriorPalette.DarkSteel);
        c.Rect(10, 14, 5, 3, InteriorPalette.Steel.Mid);
        c.Rect(25, 16, 14, 3, InteriorPalette.Steel.Light);
        c.Part(30, 14, 6, 2, InteriorMat.Hex(0xb89a48));
        c.Part(3, 36, 5, 6, InteriorMat.From(wood.Dark));
        c.Part(62, 36, 5, 6, InteriorMat.From(wood.Dark));
        c.Dust(0, 0, 70, 42, r, 0.25f);
    }

    public static void Appliance(PixelCanvas c, RandomNumberGenerator r, bool dryer)
    {
        InteriorMat body = InteriorMat.From(InteriorPalette.Pick(r, [InteriorPalette.Hex(0xc4c6c0), InteriorPalette.Hex(0xb4b8bc), InteriorPalette.Hex(0xa8a89a)]));
        c.Part(0, 0, 32, 40, body);
        c.Part(1, 1, 30, 9, body);
        c.Rect(2, 8, 28, 1, body.Dark);
        if (dryer)
        {
            c.Knob(4, 3, InteriorPalette.Steel.Mid);
            c.Rect(18, 3, 10, 3, InteriorPalette.Plastic.Mid);
            c.Rect(19, 4, 4, 1, InteriorPalette.Hex(0xe8a84c));
            c.Rect(24, 4, 3, 1, InteriorPalette.Hex(0x58c878));
            c.Part(12, 2, 5, 5, InteriorPalette.DarkSteel);
        }
        else
        {
            c.Part(3, 2, 10, 6, body);
            c.Rect(5, 4, 6, 1, body.Dark);
            c.Rect(15, 3, 8, 4, InteriorPalette.Hex(0x1e2a30));
            c.Rect(16, 4, 4, 1, InteriorPalette.Hex(0x58b8d8));
            c.Knob(25, 4, InteriorPalette.Steel.Mid);
        }

        c.Ellipse(4, 12, 24, 24, body.Deep);
        c.Ellipse(5, 13, 22, 22, InteriorPalette.Steel.Mid);
        c.Ellipse(6, 14, 20, 20, InteriorPalette.Steel.Dark);
        c.Ellipse(8, 16, 16, 16, InteriorPalette.Hex(0x22303a));
        c.Ellipse(8, 16, 16, 7, InteriorPalette.Hex(0x2f4252));
        c.Line(10, 26, 16, 18, InteriorPalette.Hex(0x4a6a84));
        c.Rect(13, 18, 1, 1, InteriorPalette.Hex(0x7aa0b8));
        if (r.Randf() < 0.55f)
        {
            Color cloth = InteriorPalette.Pick(r, InteriorPalette.FabricColors);
            c.Ellipse(11, 25, 10, 6, cloth.Shadowed(0.2f));
            c.Rect(13, 26, 5, 2, cloth);
        }

        c.Rect(6, 14, 8, 1, InteriorPalette.Steel.Hi);
        c.Part(2, 38, 5, 2, InteriorPalette.DarkSteel);
        c.Part(25, 38, 5, 2, InteriorPalette.DarkSteel);
        c.Grime(0, 0, 32, 40, r, 0.08f, 0.06f);
        c.Dust(0, 0, 32, 40, r, 0.3f);
    }

    public static void Washer(PixelCanvas c, RandomNumberGenerator r)
        => Appliance(c, r, false);

    public static void Dryer(PixelCanvas c, RandomNumberGenerator r)
        => Appliance(c, r, true);

    public static void FoldingTable(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat top = InteriorMat.Hex(0xb8b09c);
        c.Line(5, 10, 15, 26, InteriorPalette.Steel.Mid, 2);
        c.Line(15, 10, 5, 26, InteriorPalette.Steel.Dark, 2);
        c.Line(37, 10, 47, 26, InteriorPalette.Steel.Mid, 2);
        c.Line(47, 10, 37, 26, InteriorPalette.Steel.Dark, 2);
        c.Rect(3, 26, 14, 2, InteriorPalette.Plastic.Mid);
        c.Rect(35, 26, 14, 2, InteriorPalette.Plastic.Mid);
        c.Rect(6, 18, 40, 1, InteriorPalette.Steel.Dark);
        c.Part(0, 7, 52, 5, top);
        c.Rect(1, 8, 50, 2, top.Light);
        c.Rect(1, 8, 50, 1, top.Hi);
        c.Rect(1, 11, 50, 1, InteriorPalette.Steel.Mid);
        int x = 4;
        while (x < 38)
        {
            int w = r.RandiRange(8, 12);
            int h = r.RandiRange(3, 6);
            InteriorMat cloth = InteriorPalette.FabricMat(r);
            c.Part(x, 7 - h, w, h + 1, cloth);
            c.Rect(x + 1, 7 - h + 1, w - 2, 1, cloth.Hi);
            x += w + r.RandiRange(0, 3);
        }

        c.Dust(0, 0, 52, 28, r, 0.25f);
    }

    public static void Car(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat paint = InteriorMat.From(InteriorPalette.Pick(r, [InteriorPalette.Hex(0x8a3a3a), InteriorPalette.Hex(0x3a5a7a), InteriorPalette.Hex(0x6a7078), InteriorPalette.Hex(0xa89040), InteriorPalette.Hex(0x4a6a4a), InteriorPalette.Hex(0xc0c0b8)]));
        Color glass = InteriorPalette.Hex(0x4a6a80);
        Color glassLight = InteriorPalette.Hex(0x7a9cb0);
        c.Polygon([new(2, 24), new(10, 20), new(26, 18), new(34, 7), new(38, 5), new(62, 5), new(68, 8), new(76, 18), new(90, 21), new(94, 26), new(94, 36), new(2, 36)], paint.Deep);
        c.Polygon([new(3, 25), new(11, 21), new(27, 19), new(35, 8), new(38, 6), new(62, 6), new(67, 9), new(75, 19), new(89, 22), new(93, 27), new(93, 35), new(3, 35)], paint.Mid);
        c.Polygon([new(11, 21), new(27, 19), new(30, 21), new(11, 23)], paint.Hi);
        c.Rect(36, 7, 26, 1, paint.Hi);
        c.Polygon([new(11, 21), new(27, 19), new(35, 8), new(38, 6), new(38, 20), new(30, 22)], paint.Light);
        c.Rect(3, 33, 90, 3, paint.Dark);
        c.Rect(3, 34, 90, 2, paint.Deep);
        c.Rect(3, 29, 90, 1, paint.Dark);
        c.Rect(3, 30, 90, 1, paint.Light);
        c.Polygon([new(31, 18), new(37, 9), new(47, 9), new(47, 18)], glass);
        c.Polygon([new(49, 9), new(62, 9), new(67, 12), new(72, 18), new(49, 18)], glass.Shadowed(0.1f));
        c.Rect(47, 9, 2, 10, paint.Deep);
        c.Line(33, 17, 38, 11, glassLight);
        c.Line(35, 17, 41, 10, glassLight.Shadowed(0.15f));
        c.Line(53, 17, 58, 10, glassLight.Shadowed(0.2f));
        c.Rect(32, 18, 41, 1, paint.Deep);
        c.Rect(47, 19, 1, 11, paint.Deep);
        c.Rect(28, 19, 1, 12, paint.Deep);
        c.Rect(70, 19, 1, 11, paint.Deep);
        c.Rect(42, 22, 4, 1, paint.Light);
        c.Rect(49, 22, 4, 1, paint.Light);
        c.Rect(1, 28, 3, 5, InteriorPalette.Hex(0xc8c0a0));
        c.Rect(92, 27, 3, 4, InteriorPalette.Hex(0xb8403a));
        c.Rect(92, 27, 3, 1, InteriorPalette.Hex(0xe08a7a));
        c.Part(0, 31, 6, 5, InteriorPalette.DarkSteel);
        c.Part(90, 32, 6, 4, InteriorPalette.DarkSteel);
        c.Rect(27, 20, 2, 2, paint.Dark);
        c.Rect(88, 24, 3, 2, InteriorPalette.Hex(0x3a3028));
        for (int i = 0; i < 2; i++)
        {
            int cx = i == 0 ? 15 : 74;
            c.Ellipse(cx - 9, 29, 18, 17, InteriorPalette.Hex(0x1c1620));
            c.Ellipse(cx - 8, 30, 16, 15, paint.Deep.Shadowed(0.3f));
            c.Ellipse(cx - 8, 31, 16, 15, InteriorPalette.Rubber.Mid);
            c.Ellipse(cx - 7, 32, 14, 13, InteriorPalette.Rubber.Light);
            c.Ellipse(cx - 5, 34, 10, 9, InteriorPalette.Steel.Mid);
            c.Ellipse(cx - 4, 35, 8, 7, InteriorPalette.Steel.Dark);
            c.Ellipse(cx - 1, 37, 3, 3, InteriorPalette.Steel.Hi);
            c.Rect(cx - 5, 34, 3, 1, InteriorPalette.Steel.Hi);
        }

        if (r.Randf() < 0.5f)
        {
            int cx = r.RandiRange(34, 44);
            c.Line(cx, 9, cx + 5, 14, InteriorPalette.Hex(0x1c2830));
            c.Line(cx + 5, 14, cx + 2, 18, InteriorPalette.Hex(0x1c2830));
            c.Line(cx + 5, 14, cx + 9, 11, InteriorPalette.Hex(0x1c2830));
        }

        c.Dots(3, 22, 90, 14, InteriorPalette.Hex(0x7a4a2a), 12, r);
        c.Grime(3, 6, 90, 30, r, 0.1f, 0.07f);
        c.Dust(0, 0, 96, 46, r, 0.4f);
    }
}
