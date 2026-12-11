namespace Markwardt.ZombieSurvival;

/// <summary>Painters for office, bank and library furniture.</summary>
internal static class OfficeProps
{
    public static void Desk(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(3, 14, 54, 16, InteriorMat.From(wood.Deep));
        c.Part(2, 13, 18, 19, wood);
        c.Part(40, 13, 18, 19, wood);
        for (int i = 0; i < 3; i++)
        {
            int y = 15 + (i * 5);
            c.Part(4, y, 14, 5, wood);
            c.Part(42, y, 14, 5, wood);
            c.Rect(9, y + 2, 4, 1, InteriorPalette.Steel.Mid);
            c.Rect(47, y + 2, 4, 1, InteriorPalette.Steel.Mid);
        }

        c.Part(22, 22, 16, 8, InteriorMat.From(wood.Dark));
        c.Part(2, 30, 4, 4, InteriorMat.From(wood.Dark));
        c.Part(54, 30, 4, 4, InteriorMat.From(wood.Dark));
        c.Part(0, 10, 60, 5, wood);
        c.Rect(1, 11, 58, 1, wood.Hi);
        c.Rect(2, 13, 56, 1, wood.Deep);
        int monitor = r.RandiRange(0, 2);
        if (monitor > 0)
        {
            c.Part(32, 0, 15, 10, InteriorPalette.Plastic);
            c.Rect(34, 2, 11, 6, InteriorPalette.Hex(monitor == 1 ? 0x24384a : 0x1c2226));
            c.Line(35, 7, 40, 3, InteriorPalette.Hex(0x3a5068));
            c.Rect(37, 9, 5, 1, InteriorPalette.Plastic.Dark);
            c.Rect(31, 9, 9, 1, InteriorPalette.Plastic.Light);
        }
        else
        {
            c.Part(30, 4, 14, 6, InteriorMat.Hex(0xc8c0a8));
            c.Part(36, 1, 6, 4, InteriorMat.Hex(0xc8c0a8));
        }

        c.Rect(30, 9, 12, 2, InteriorPalette.Plastic.Mid);
        c.Rect(31, 9, 10, 1, InteriorPalette.Plastic.Light);
        c.Part(6, 6, 12, 4, InteriorMat.Hex(0xd8d4c4));
        c.Rect(8, 7, 7, 1, InteriorPalette.Hex(0x8a8aa0));
        c.Part(10, 4, 8, 2, InteriorMat.Hex(0xc8c4b4));
        c.Part(50, 4, 5, 6, InteriorMat.From(InteriorPalette.Pick(r, InteriorPalette.LabelColors)));
        c.Rect(51, 5, 1, 2, InteriorPalette.Hex(0xe8e0c8));
        c.Dust(0, 0, 60, 34, r, 0.3f);
    }

    public static void OfficeChair(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat fab = InteriorMat.From(InteriorPalette.Pick(r, [InteriorPalette.Hex(0x3a3d48), InteriorPalette.Hex(0x4a5a70), InteriorPalette.Hex(0x5a3a3a)]));
        c.Round(3, 0, 14, 13, fab);
        c.Rect(5, 2, 10, 1, fab.Light);
        c.Rect(9, 12, 2, 3, InteriorPalette.Plastic.Deep);
        c.Part(0, 11, 3, 3, InteriorPalette.Plastic);
        c.Part(17, 11, 3, 3, InteriorPalette.Plastic);
        c.Round(1, 14, 18, 5, fab);
        c.Rect(9, 19, 2, 6, InteriorPalette.Steel.Mid);
        c.Rect(9, 19, 1, 6, InteriorPalette.Steel.Hi);
        c.Line(10, 25, 2, 28, InteriorPalette.Plastic.Mid, 2);
        c.Line(10, 25, 17, 28, InteriorPalette.Plastic.Mid, 2);
        c.Rect(9, 24, 3, 2, InteriorPalette.Plastic.Mid);
        c.Part(0, 28, 3, 2, InteriorPalette.Rubber);
        c.Part(17, 28, 3, 2, InteriorPalette.Rubber);
        c.Rect(9, 28, 3, 2, InteriorPalette.Rubber.Mid);
        c.Dust(0, 0, 20, 30, r, 0.3f);
    }

    public static void FilingCabinet(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat metal = InteriorMat.From(InteriorPalette.Pick(r, [InteriorPalette.Hex(0x7a8480), InteriorPalette.Hex(0x9a9078), InteriorPalette.Hex(0x66707c), InteriorPalette.Hex(0x4f5a50)]));
        c.Part(0, 0, 26, 50, metal);
        int open = r.Randf() < 0.4f ? r.RandiRange(0, 3) : -1;
        for (int i = 0; i < 4; i++)
        {
            int y = 2 + (i * 12);
            c.Part(2, y, 22, 11, metal);
            if (i == open)
            {
                c.Rect(3, y + 1, 20, 3, InteriorPalette.Hex(0x1c1620));
                c.Rect(3, y + 4, 20, 6, InteriorPalette.Hex(0xd0c8a8));
                for (int p = 0; p < 6; p++)
                {
                    c.Rect(4 + (p * 3), y + 3, 2, 1, InteriorPalette.Hex(0xe0d8b8));
                }
            }
            else
            {
                c.Rect(8, y + 5, 10, 2, metal.Deep);
                c.Rect(9, y + 5, 8, 1, InteriorPalette.Steel.Hi);
                c.Rect(9, y + 2, 8, 2, InteriorPalette.Hex(0xd0c8a8));
                c.Rect(10, y + 3, 5, 1, InteriorPalette.Hex(0x6a6070));
            }
        }

        c.Rect(2, 49, 22, 1, metal.Deep);
        c.Dots(2, 2, 22, 46, InteriorPalette.Hex(0x7a4a2a), 4, r);
        c.Grime(0, 0, 26, 50, r, 0.08f, 0.06f);
        c.Dust(0, 0, 26, 50, r, 0.3f);
    }

    public static void Printer(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat body = InteriorMat.Hex(0xb8b4a8);
        c.Part(0, 12, 34, 24, body);
        c.Part(2, 20, 30, 6, InteriorMat.From(body.Dark));
        c.Part(2, 27, 30, 7, InteriorMat.From(body.Dark));
        c.Rect(13, 22, 8, 1, InteriorPalette.Plastic.Mid);
        c.Rect(13, 30, 8, 1, InteriorPalette.Plastic.Mid);
        c.Part(0, 3, 34, 10, body);
        c.Rect(3, 5, 20, 5, InteriorPalette.Glass.Dark);
        c.Rect(3, 5, 20, 1, InteriorPalette.Glass.Mid);
        c.Part(24, 2, 9, 6, InteriorPalette.Plastic);
        c.Rect(25, 3, 4, 2, InteriorPalette.Hex(0x1e2a24));
        c.Set(30, 3, InteriorPalette.Hex(0x4a2220));
        c.Set(30, 5, InteriorPalette.Hex(0x1c3a28));
        c.Rect(26, 6, 5, 1, InteriorPalette.Steel.Mid);
        c.Part(4, 0, 18, 4, InteriorMat.Hex(0xc8c4b4));
        if (r.Randf() < 0.6f)
        {
            c.Rect(8, 0, 12, 1, InteriorPalette.Hex(0xe0dccc));
            c.Rect(24, 33, 8, 2, InteriorPalette.Hex(0xe0dccc));
        }

        c.Part(1, 34, 5, 2, InteriorPalette.Plastic);
        c.Part(28, 34, 5, 2, InteriorPalette.Plastic);
        c.Dust(0, 0, 34, 36, r, 0.3f);
    }

    public static void WaterCooler(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat body = InteriorMat.Hex(0xb8bcc0);
        InteriorMat water = InteriorMat.Hex(0x6ea0c8);
        c.Round(2, 0, 12, 17, water);
        c.Rect(5, 0, 6, 2, water.Deep);
        c.Rect(3, 3, 1, 10, water.Hi);
        c.Rect(3, 12, 10, 4, water.Dark);
        if (r.Randf() < 0.4f)
        {
            // Air bubbles: green specks would read as foul, and a cooler's water is clean.
            c.Dots(3, 4, 10, 8, InteriorPalette.Hex(0xcfe8f4), 6, r);
        }

        c.Part(1, 16, 14, 26, body);
        c.Rect(3, 19, 10, 5, body.Dark);
        c.Rect(3, 19, 10, 1, body.Light);
        c.Rect(4, 26, 3, 3, InteriorPalette.Hex(0x4a78b0));
        c.Rect(9, 26, 3, 3, InteriorPalette.Hex(0xb04a46));
        c.Rect(3, 31, 10, 2, InteriorPalette.Steel.Dark);
        c.Rect(3, 31, 10, 1, InteriorPalette.Steel.Hi);
        c.Rect(3, 34, 10, 6, body.Dark);
        c.Part(2, 40, 12, 2, InteriorPalette.Plastic);
        c.Dust(0, 0, 16, 42, r, 0.3f);
    }

    public static void Safe(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat steel = InteriorMat.From(InteriorPalette.Pick(r, [InteriorPalette.Hex(0x4c525e), InteriorPalette.Hex(0x3a4a3c), InteriorPalette.Hex(0x5a5048)]));
        c.Part(0, 0, 36, 38, steel);
        c.Part(3, 3, 30, 32, InteriorMat.From(steel.Mid.Highlighted(0.04f)));
        c.Rect(5, 5, 26, 1, steel.Light);
        c.Ellipse(8, 11, 14, 14, steel.Deep);
        c.Ellipse(9, 12, 12, 12, InteriorPalette.Steel.Mid);
        c.Ellipse(11, 14, 8, 8, InteriorPalette.Steel.Dark);
        c.Set(15, 12, InteriorPalette.Hex(0x1c1c22));
        c.Rect(15, 17, 1, 3, InteriorPalette.Hex(0xe0d8c0));
        c.Rect(26, 12, 3, 12, InteriorPalette.Steel.Deep);
        c.Rect(26, 12, 3, 2, InteriorPalette.Steel.Hi);
        c.Rect(26, 18, 3, 2, InteriorPalette.Brass.Mid);
        c.Rect(4, 7, 2, 4, InteriorPalette.Steel.Deep);
        c.Rect(4, 27, 2, 4, InteriorPalette.Steel.Deep);
        c.Rect(14, 6, 8, 2, InteriorPalette.Brass.Mid);
        c.Rect(14, 6, 8, 1, InteriorPalette.Brass.Hi);
        c.Part(3, 38, 6, 2, InteriorPalette.DarkSteel);
        c.Part(27, 38, 6, 2, InteriorPalette.DarkSteel);
        c.Grime(0, 0, 36, 40, r, 0.1f, 0.06f);
        c.Dust(0, 0, 36, 40, r, 0.3f);
    }

    public static void TellerCounter(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        InteriorMat marble = InteriorMat.Hex(0xa8a8a0);
        c.Part(0, 24, 80, 18, wood);
        for (int i = 0; i < 4; i++)
        {
            c.Part(3 + (i * 19), 27, 17, 12, InteriorMat.From(wood.Dark));
            c.Rect(5 + (i * 19), 29, 13, 1, wood.Mid);
        }

        c.Rect(2, 39, 76, 2, InteriorPalette.Brass.Mid);
        c.Part(0, 20, 80, 5, marble);
        c.Rect(1, 21, 78, 1, marble.Hi);
        for (int i = 0; i < 4; i++)
        {
            int x = 2 + (i * 20);
            c.Part(x, 0, 2, 20, InteriorPalette.Brass);
            c.Part(x + 2, 1, 16, 14, InteriorPalette.Glass);
            c.Rect(x + 3, 2, 14, 12, InteriorPalette.Glass.Mid.Highlighted(0.05f));
            c.Line(x + 4, 12, x + 9, 3, InteriorPalette.Glass.Hi);
            c.Line(x + 8, 13, x + 12, 6, InteriorPalette.Glass.Light);
            c.Rect(x + 4, 15, 12, 3, InteriorPalette.Hex(0x1c1620));
        }

        c.Part(78, 0, 2, 20, InteriorPalette.Brass);
        c.Part(0, 0, 80, 2, InteriorPalette.Brass);
        c.Part(8, 17, 5, 3, InteriorMat.Hex(0xd8d0b8));
        c.Part(46, 17, 8, 3, InteriorPalette.Plastic);
        c.Dust(0, 0, 80, 42, r, 0.25f);
    }

    public static void EvidenceLocker(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat steel = InteriorMat.From(InteriorPalette.Pick(r, [InteriorPalette.Hex(0x5a6678), InteriorPalette.Hex(0x6a7480), InteriorPalette.Hex(0x4a5e66)]));
        c.Part(0, 0, 40, 56, steel);
        for (int row = 0; row < 7; row++)
        {
            for (int col = 0; col < 4; col++)
            {
                int x = 2 + (col * 9);
                int y = 2 + (row * 7);
                c.Part(x, y, 9, 7, steel);
                c.Rect(x + 3, y + 2, 3, 1, InteriorPalette.Hex(0xd8d0b0));
                c.Set(x + 6, y + 4, InteriorPalette.Brass.Mid);
                if (r.Randf() < 0.1f)
                {
                    c.Rect(x + 1, y + 1, 7, 5, InteriorPalette.Hex(0x1c1620));
                }
            }
        }

        c.Part(2, 51, 36, 4, InteriorMat.From(steel.Dark));
        c.Dust(0, 0, 40, 56, r, 0.3f);
    }

    public static void ReadingTable(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(3, 10, 6, 20, wood);
        c.Part(51, 10, 6, 20, wood);
        c.Rect(4, 12, 1, 15, wood.Light);
        c.Rect(52, 12, 1, 15, wood.Light);
        c.Part(9, 11, 42, 4, InteriorMat.From(wood.Dark));
        c.Part(0, 8, 60, 6, wood);
        c.Rect(1, 9, 58, 1, wood.Hi);
        c.Rect(2, 12, 56, 1, wood.Deep);
        c.Part(2, 28, 8, 2, wood);
        c.Part(50, 28, 8, 2, wood);
        c.Part(8, 5, 14, 4, InteriorMat.Hex(0xd8d0b8));
        c.Rect(15, 5, 1, 4, InteriorPalette.Hex(0xa09880));
        c.Rect(10, 6, 4, 1, InteriorPalette.Hex(0x6a6070));
        c.Rect(17, 6, 4, 1, InteriorPalette.Hex(0x6a6070));
        c.Part(30, 5, 12, 4, InteriorMat.From(InteriorPalette.Pick(r, InteriorPalette.BookColors)));
        c.Part(31, 2, 10, 4, InteriorMat.From(InteriorPalette.Pick(r, InteriorPalette.BookColors)));
        c.Rect(46, 3, 7, 2, InteriorPalette.Hex(0x3a6a4a));
        c.Rect(47, 1, 5, 2, InteriorPalette.Hex(0x3a6a4a));
        c.Rect(49, 5, 1, 3, InteriorPalette.Brass.Mid);
        c.Part(46, 8, 7, 1, InteriorPalette.Brass);
        c.Dust(0, 0, 60, 30, r, 0.3f);
    }

    public static void Register(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat body = InteriorMat.From(InteriorPalette.Pick(r, [InteriorPalette.Hex(0x4a8a8a), InteriorPalette.Hex(0xb8a050), InteriorPalette.Hex(0xaa5a4a), InteriorPalette.Hex(0x5a7aa8)]));
        InteriorMat top = InteriorMat.Hex(0xc8c0a8);
        c.Part(0, 17, 56, 23, body);
        for (int i = 0; i < 3; i++)
        {
            c.Part(3 + (i * 18), 21, 15, 15, body);
            c.Rect(5 + (i * 18), 23, 11, 1, body.Light);
        }

        c.Rect(2, 37, 52, 2, body.Deep);
        c.Part(0, 14, 56, 5, top);
        c.Rect(1, 15, 54, 1, top.Hi);
        c.Part(5, 5, 22, 10, InteriorMat.Hex(0xbab4a0));
        c.Part(7, 0, 13, 7, InteriorPalette.Plastic);
        c.Rect(8, 1, 11, 4, InteriorPalette.Hex(0x161e1a));
        c.Rect(9, 2, 3, 1, InteriorPalette.Hex(0x26342c));
        c.Rect(7, 9, 18, 4, InteriorPalette.Plastic.Mid);
        for (int i = 0; i < 6; i++)
        {
            c.Rect(8 + (i * 3), 10, 2, 2, InteriorPalette.Hex(0xc8c4b0));
        }

        c.Part(30, 8, 14, 6, InteriorMat.Hex(0x4a3a30));
        c.Rect(32, 9, 10, 2, InteriorPalette.Hex(0x7a6a50));
        c.Part(47, 6, 6, 8, InteriorMat.Hex(0xc8a050));
        c.Rect(48, 8, 4, 1, InteriorPalette.Hex(0xb8403a));
        c.Dust(0, 0, 56, 40, r, 0.25f);
    }
}
