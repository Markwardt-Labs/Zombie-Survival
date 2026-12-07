namespace Markwardt.ZombieSurvival;

/// <summary>Painters for medical, school, church and police furniture.</summary>
internal static class InstitutionProps
{
    public static void HospitalBed(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat frame = InteriorPalette.Steel;
        InteriorMat sheet = InteriorMat.Hex(0xc4c8c4);
        InteriorMat cover = InteriorMat.From(InteriorPalette.Pick(r, [InteriorPalette.Hex(0x7aa0b0), InteriorPalette.Hex(0x8ab098), InteriorPalette.Hex(0xa0a8b8)]));
        c.Part(0, 8, 5, 24, InteriorPalette.Plastic);
        c.Part(1, 6, 3, 3, InteriorPalette.Plastic);
        c.Part(59, 16, 5, 16, InteriorPalette.Plastic);
        c.Part(4, 24, 56, 5, frame);
        c.Part(8, 29, 4, 3, InteriorPalette.DarkSteel);
        c.Part(50, 29, 4, 3, InteriorPalette.DarkSteel);
        c.Part(4, 15, 56, 10, sheet);
        c.Polygon([new(4, 15), new(18, 9), new(26, 9), new(26, 15)], sheet.Mid);
        c.Round(5, 8, 17, 8, InteriorMat.Hex(0xd8dad4));
        c.Rect(8, 10, 10, 1, InteriorMat.Hex(0xd8dad4).Hi);
        c.Round(20, 13, 40, 12, cover);
        c.Rect(20, 13, 3, 12, cover.Dark);
        c.Rect(23, 14, 1, 10, cover.Light);
        for (int i = 0; i < 4; i++)
        {
            int x = r.RandiRange(26, 54);
            c.Line(x, r.RandiRange(15, 21), x + 4, r.RandiRange(15, 21), cover.Dark);
        }

        c.Rect(20, 22, 40, 2, cover.Dark);
        c.Rect(4, 11, 56, 1, frame.Light);
        c.Line(30, 16, 30, 24, InteriorPalette.Steel.Mid);
        c.Rect(26, 16, 28, 1, InteriorPalette.Steel.Mid);
        c.Rect(26, 16, 28, 1, InteriorPalette.Steel.Hi);
        c.Rect(26, 16, 1, 9, InteriorPalette.Steel.Dark);
        c.Rect(53, 16, 1, 9, InteriorPalette.Steel.Dark);
        c.Part(3, 31, 5, 5, InteriorPalette.Rubber);
        c.Part(56, 31, 5, 5, InteriorPalette.Rubber);
        c.Rect(7, 32, 49, 1, frame.Dark);
        if (r.Randf() < 0.5f)
        {
            c.Rect(34, 18, 4, 3, InteriorPalette.Blood.Mixed(cover.Mid, 0.45f));
        }

        c.Dust(0, 0, 64, 36, r, 0.25f);
    }

    public static void MedCabinet(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat body = InteriorMat.Hex(0xc0c4c0);
        c.Part(0, 0, 34, 58, body);
        c.Part(2, 2, 30, 36, body);
        c.Rect(4, 4, 26, 32, InteriorPalette.Hex(0x2a3036));
        for (int i = 0; i < 3; i++)
        {
            int y = 4 + (i * 11);
            c.Goods(5, y + 1, 24, 9, r);
            c.Rect(4, y + 10, 26, 1, InteriorPalette.Glass.Mid);
        }

        c.Rect(4, 4, 26, 1, InteriorPalette.Glass.Hi);
        c.Line(6, 34, 14, 5, InteriorPalette.Glass.Mid.WithAlpha(0.5f));
        c.Line(8, 34, 16, 5, InteriorPalette.Glass.Mid.WithAlpha(0.35f));
        c.Rect(16, 2, 1, 36, body.Deep);
        c.Rect(14, 18, 1, 5, InteriorPalette.Steel.Dark);
        c.Rect(18, 18, 1, 5, InteriorPalette.Steel.Dark);
        c.Part(2, 40, 14, 14, body);
        c.Part(17, 40, 15, 14, body);
        c.Rect(13, 46, 1, 3, InteriorPalette.Steel.Dark);
        c.Rect(18, 46, 1, 3, InteriorPalette.Steel.Dark);
        c.Rect(7, 43, 4, 1, InteriorPalette.Hex(0xb8403a));
        c.Rect(8, 42, 2, 3, InteriorPalette.Hex(0xb8403a));
        c.Part(3, 55, 5, 3, InteriorPalette.DarkSteel);
        c.Part(26, 55, 5, 3, InteriorPalette.DarkSteel);
        c.Dust(0, 0, 34, 58, r, 0.3f);
    }

    public static void IvStand(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Rect(5, 3, 2, 38, InteriorPalette.Steel.Mid);
        c.Rect(5, 3, 1, 38, InteriorPalette.Steel.Hi);
        c.Rect(6, 3, 1, 38, InteriorPalette.Steel.Dark);
        c.Rect(1, 2, 10, 2, InteriorPalette.Steel.Mid);
        c.Rect(1, 1, 2, 2, InteriorPalette.Steel.Hi);
        c.Rect(9, 1, 2, 2, InteriorPalette.Steel.Hi);
        if (r.Randf() < 0.65f)
        {
            c.Round(0, 4, 5, 10, InteriorPalette.Glass);
            c.Rect(1, 5, 1, 7, InteriorPalette.Glass.Hi);
            c.Rect(1, 10, 3, 3, InteriorPalette.Hex(0xc8d0b0));
            c.Line(2, 14, 4, 22, InteriorPalette.Hex(0xb8c0c8));
            c.Line(4, 22, 5, 30, InteriorPalette.Hex(0xb8c0c8));
        }

        c.Line(6, 38, 1, 41, InteriorPalette.Steel.Mid, 2);
        c.Line(6, 38, 11, 41, InteriorPalette.Steel.Mid, 2);
        c.Rect(5, 38, 3, 3, InteriorPalette.Steel.Mid);
        c.Part(0, 41, 3, 3, InteriorPalette.Rubber);
        c.Part(9, 41, 3, 3, InteriorPalette.Rubber);
        c.Part(5, 41, 3, 3, InteriorPalette.Rubber);
        c.Dust(0, 0, 12, 44, r, 0.3f);
    }

    public static void SchoolDesk(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat top = InteriorMat.From(InteriorPalette.Pick(r, [InteriorPalette.Hex(0xb0905a), InteriorPalette.Hex(0xa8a090), InteriorPalette.Hex(0x8a6a48)]));
        c.Part(3, 9, 3, 15, InteriorPalette.DarkSteel);
        c.Part(20, 9, 3, 15, InteriorPalette.DarkSteel);
        c.Rect(4, 18, 18, 1, InteriorPalette.DarkSteel.Mid);
        c.Part(4, 10, 18, 7, InteriorMat.Hex(0x3a3340));
        c.Rect(5, 11, 16, 3, InteriorPalette.Hex(0x2a2430));
        c.Books(5, 12, 16, 5, r);
        c.Part(0, 3, 26, 7, top);
        c.Rect(1, 4, 24, 3, top.Light);
        c.Rect(1, 4, 24, 1, top.Hi);
        c.Rect(2, 8, 22, 1, top.Dark);
        c.Rect(5, 5, 5, 1, InteriorPalette.Hex(0x4a4a8a));
        c.Rect(17, 5, 3, 1, InteriorPalette.Hex(0x7a3a3a));
        c.Part(15, 0, 8, 3, InteriorMat.Hex(0xd8d4c0));
        c.Rect(4, 22, 4, 2, InteriorPalette.Rubber.Mid);
        c.Rect(18, 22, 4, 2, InteriorPalette.Rubber.Mid);
        c.Dust(0, 0, 26, 24, r, 0.3f);
    }

    public static void Chalkboard(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        Color board = InteriorPalette.Hex(0x2f4438);
        c.Part(0, 0, 80, 40, wood);
        c.Rect(3, 3, 74, 29, board);
        c.Rect(3, 3, 74, 1, board.Shadowed(0.3f));
        c.Rect(3, 3, 1, 29, board.Shadowed(0.2f));
        c.Dither(10, 8, 30, 5, board, board.Highlighted(0.08f));
        c.Dither(44, 20, 24, 6, board, board.Highlighted(0.06f));
        Color chalk = InteriorPalette.Hex(0xc8cabc);
        for (int row = 0; row < 3; row++)
        {
            int x = 8;
            int y = 7 + (row * 6);
            int count = r.RandiRange(4, 9);
            for (int i = 0; i < count; i++)
            {
                int w = r.RandiRange(2, 6);
                c.Rect(x, y, w, 1, chalk.Mixed(board, r.RandfRange(0f, 0.4f)));
                x += w + 2;
            }
        }

        c.Rect(50, 8, 8, 1, chalk);
        c.Rect(53, 9, 1, 5, chalk);
        c.Rect(60, 10, 8, 1, chalk.Mixed(board, 0.4f));
        c.Rect(3, 32, 74, 5, wood.Dark);
        c.Rect(3, 32, 74, 1, wood.Light);
        c.Rect(6, 33, 5, 3, InteriorPalette.Hex(0x7a6a4a));
        c.Rect(6, 33, 5, 1, InteriorPalette.Hex(0x4a3a2a));
        c.Rect(30, 35, 5, 1, chalk);
        c.Rect(40, 35, 3, 1, InteriorPalette.Hex(0xd8a0a0));
        c.Dust(0, 0, 80, 40, r, 0.15f);
    }

    public static void Lockers(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat metal = InteriorMat.From(InteriorPalette.Pick(r, [InteriorPalette.Hex(0x4a6a8a), InteriorPalette.Hex(0x6a7a80), InteriorPalette.Hex(0x4a7a5a), InteriorPalette.Hex(0x8a4a3a)]));
        c.Part(0, 0, 52, 62, metal);
        int ajar = r.Randf() < 0.5f ? r.RandiRange(0, 3) : -1;
        for (int i = 0; i < 4; i++)
        {
            int x = 1 + (i * 13);
            if (i == ajar)
            {
                c.Rect(x + 1, 3, 11, 54, InteriorPalette.Hex(0x16121a));
                c.Part(x + 9, 3, 4, 54, InteriorMat.From(metal.Dark));
                c.Rect(x + 2, 4, 1, 52, InteriorPalette.Hex(0x4a4a58));
                c.Rect(x + 3, 10, 4, 12, InteriorPalette.Hex(0x3a3340));
                continue;
            }

            c.Part(x, 2, 13, 56, metal);
            for (int v = 0; v < 3; v++)
            {
                c.Rect(x + 3, 5 + (v * 2), 7, 1, metal.Deep);
                c.Rect(x + 3, 44 + (v * 2), 7, 1, metal.Deep);
            }

            c.Rect(x + 9, 26, 2, 5, InteriorPalette.Steel.Deep);
            c.Rect(x + 9, 26, 1, 5, InteriorPalette.Steel.Hi);
            c.Rect(x + 4, 14, 5, 3, InteriorPalette.Hex(0xd0c8a8));
            c.Rect(x + 5, 15, 3, 1, InteriorPalette.Hex(0x4a4a58));
            if (r.Randf() < 0.5f)
            {
                int dx = x + r.RandiRange(2, 8);
                int dy = r.RandiRange(20, 42);
                c.Rect(dx, dy, 3, 2, metal.Dark);
                c.Rect(dx, dy, 2, 1, metal.Deep);
                c.Rect(dx + 1, dy + 2, 2, 1, metal.Light);
            }
        }

        c.Part(0, 58, 52, 4, InteriorMat.From(metal.Deep.Highlighted(0.1f)));
        c.Dots(1, 2, 50, 56, InteriorPalette.Hex(0x7a4a2a), 6, r);
        c.Dust(0, 0, 52, 62, r, 0.3f);
    }

    public static void Pew(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(5, 2, 58, 15, InteriorMat.From(wood.Mid.Shadowed(0.1f)));
        c.Planks(6, 3, 56, 13, wood, r, 4);
        c.Rect(6, 3, 56, 2, wood.Light);
        c.Part(5, 15, 58, 4, wood);
        c.Rect(6, 16, 56, 1, wood.Hi);
        c.Part(5, 19, 58, 5, InteriorMat.From(wood.Dark));
        c.Rect(6, 21, 56, 1, wood.Deep);
        c.Part(0, 0, 7, 26, wood);
        c.Rect(1, 1, 5, 1, wood.Hi);
        c.Rect(2, 5, 3, 14, wood.Dark);
        c.Rect(3, 7, 1, 10, wood.Light);
        c.Part(61, 0, 7, 26, wood);
        c.Rect(62, 1, 5, 1, wood.Hi);
        c.Rect(63, 5, 3, 14, wood.Dark);
        c.Rect(64, 7, 1, 10, wood.Light);
        if (r.Randf() < 0.6f)
        {
            c.Part(30, 8, 5, 4, InteriorMat.Hex(0x6a2a30));
            c.Rect(31, 9, 3, 1, InteriorPalette.Brass.Mid);
        }

        c.Dust(0, 0, 68, 26, r, 0.3f);
    }

    public static void Altar(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat stone = InteriorMat.Hex(0xa09c92);
        InteriorMat cloth = InteriorMat.Hex(0xd0c8b4);
        InteriorMat gold = InteriorPalette.Brass;
        c.Part(0, 8, 52, 5, stone);
        c.Rect(1, 9, 50, 1, stone.Hi);
        c.Rect(3, 13, 46, 23, cloth.Mid);
        for (int x = 4; x < 48; x += 5)
        {
            c.Rect(x, 14, 1, 21, cloth.Dark);
            c.Rect(x + 1, 14, 1, 20, cloth.Light);
        }

        for (int x = 3; x < 49; x++)
        {
            c.Set(x, 35 + ((x / 3) % 2 == 0 ? 0 : -1), cloth.Dark);
        }

        c.Rect(3, 30, 46, 2, InteriorPalette.Hex(0x6a2a3a));
        c.Rect(3, 32, 46, 1, gold.Mid);
        c.Rect(23, 16, 6, 1, gold.Mid);
        c.Rect(25, 14, 2, 10, gold.Mid);
        c.Rect(25, 14, 1, 10, gold.Hi);
        c.Part(0, 36, 52, 4, stone);
        c.Rect(2, 37, 48, 1, stone.Light);
        for (int i = 0; i < 2; i++)
        {
            int x = i == 0 ? 6 : 42;
            c.Rect(x, 0, 3, 8, InteriorPalette.Hex(0xd8d0b8));
            c.Rect(x, 0, 1, 8, InteriorPalette.Hex(0xe8e0c8));
            c.Rect(x + 2, 0, 1, 8, InteriorPalette.Hex(0xa8a088));
            c.Set(x + 1, 0, r.Randf() < 0.5f ? InteriorPalette.Hex(0xe8a84c) : InteriorPalette.Hex(0x3a3028));
            c.Rect(x - 1, 7, 5, 1, gold.Mid);
        }

        c.Part(20, 3, 12, 5, InteriorMat.From(InteriorPalette.Pick(r, InteriorPalette.BookColors)));
        c.Rect(21, 4, 10, 1, InteriorPalette.Hex(0xd0c8a8));
        c.Dust(0, 0, 52, 40, r, 0.3f);
    }

    public static void CellBars(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat bar = InteriorMat.Hex(0x4a5260);
        c.Part(0, 0, 72, 5, bar);
        c.Part(0, 54, 72, 6, bar);
        c.Rect(2, 56, 68, 1, bar.Light);
        for (int x = 4; x < 68; x += 6)
        {
            c.Rect(x, 5, 3, 49, bar.Mid);
            c.Rect(x, 5, 1, 49, bar.Light);
            c.Rect(x + 2, 5, 1, 49, bar.Dark);
            c.Set(x, 5, bar.Hi);
        }

        c.Part(0, 26, 72, 3, bar);
        c.Rect(1, 27, 70, 1, bar.Light);
        c.Part(0, 5, 3, 49, bar);
        c.Part(69, 5, 3, 49, bar);
        c.Part(28, 5, 17, 3, bar);
        c.Part(28, 5, 3, 49, bar);
        c.Part(42, 5, 3, 49, bar);
        c.Part(28, 40, 17, 3, bar);
        c.Part(46, 24, 5, 8, InteriorPalette.Brass);
        c.Rect(48, 27, 1, 2, InteriorPalette.Hex(0x1c1620));
        c.Part(25, 12, 3, 4, InteriorPalette.DarkSteel);
        c.Part(25, 38, 3, 4, InteriorPalette.DarkSteel);
        c.Dots(0, 0, 72, 60, InteriorPalette.Hex(0x7a4a2a), 12, r);
        c.Dust(0, 0, 72, 60, r, 0.2f);
    }
}
