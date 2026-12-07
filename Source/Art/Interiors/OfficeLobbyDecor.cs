namespace Markwardt.ZombieSurvival;

/// <summary>Painters for office, lobby, library and laundry furniture and fittings.</summary>
internal static class OfficeLobbyDecor
{
    /// <summary>Maps prop ids to their painters.</summary>
    public static readonly Dictionary<string, Action<PixelCanvas, RandomNumberGenerator>> Painters = new()
    {
        ["reception_desk"] = ReceptionDesk,
        ["cubicle"] = Cubicle,
        ["conference_table"] = ConferenceTable,
        ["whiteboard"] = Whiteboard,
        ["vending_machine"] = VendingMachine,
        ["coffee_station"] = CoffeeStation,
        ["waiting_chairs"] = WaitingChairs,
        ["wall_directory"] = WallDirectory,
        ["atm"] = Atm,
        ["rope_barrier"] = RopeBarrier,
        ["luggage_cart"] = LuggageCart,
        ["key_board"] = KeyBoard,
        ["card_catalog"] = CardCatalog,
        ["library_shelf"] = LibraryShelf,
        ["study_carrel"] = StudyCarrel,
        ["periodical_rack"] = PeriodicalRack,
        ["globe"] = Globe,
        ["laundry_cart"] = LaundryCart,
        ["detergent_machine"] = DetergentMachine,
        ["laundry_bench"] = LaundryBench,
    };

    private static Color Paper => InteriorPalette.Hex(0xd4cdb4);

    public static void ReceptionDesk(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        InteriorMat panel = InteriorMat.From(wood.Dark);
        c.Part(1, 13, 82, 28, wood);
        c.Part(5, 18, 36, 20, panel);
        c.Part(44, 18, 36, 20, panel);
        c.Knob(36, 26, InteriorPalette.Brass.Mid);
        c.Knob(46, 26, InteriorPalette.Brass.Mid);
        c.Rect(1, 40, 82, 2, wood.Deep);
        c.Part(0, 7, 84, 7, wood);
        c.Rect(1, 8, 82, 1, wood.Hi);
        c.Part(50, 0, 15, 7, InteriorPalette.Plastic);
        c.Rect(52, 1, 11, 4, InteriorPalette.Hex(r.Randf() < 0.6f ? 0x24384a : 0x1c2226));
        c.Ellipse(12, 4, 6, 3, InteriorPalette.Brass.Light);
        c.Rect(14, 3, 2, 1, InteriorPalette.Brass.Hi);
        c.Part(24, 3, 12, 4, InteriorMat.From(Paper));
        c.Part(38, 4, 8, 3, InteriorPalette.Plastic);
        c.Part(70, 2, 10, 5, InteriorMat.From(InteriorPalette.Pick(r, InteriorPalette.LabelColors)));
        c.Rect(72, 4, 6, 1, Paper);
        c.Grime(0, 7, 84, 35, r, 0.08f, 0.06f);
        c.Dust(0, 0, 84, 42, r, 0.3f);
    }

    public static void Cubicle(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat fab = InteriorPalette.FabricMat(r);
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(4, 0, 56, 36, fab);
        c.Rect(10, 5, 7, 8, Paper);
        c.Rect(11, 7, 5, 1, InteriorPalette.Hex(0x6a6070));
        c.Rect(46, 6, 6, 6, InteriorPalette.Hex(0xd0b050));
        c.Rect(44, 14, 8, 5, Paper);
        c.Set(13, 5, InteriorPalette.Blood);
        c.Part(22, 11, 18, 13, InteriorPalette.Plastic);
        c.Rect(24, 13, 14, 8, InteriorPalette.Hex(r.Randf() < 0.5f ? 0x24384a : 0x1c2226));
        c.Line(25, 20, 30, 14, InteriorPalette.Hex(0x3a5068));
        c.Rect(29, 24, 4, 2, InteriorPalette.Plastic.Dark);
        c.Part(4, 26, 56, 4, wood);
        c.Rect(20, 25, 20, 1, InteriorPalette.Plastic.Mid);
        c.Part(46, 21, 4, 5, InteriorPalette.Enamel);
        c.Part(6, 30, 52, 14, InteriorMat.From(wood.Dark));
        c.Part(38, 33, 16, 8, wood);
        c.Rect(43, 36, 6, 1, InteriorPalette.Steel.Mid);
        c.Part(0, 2, 5, 42, fab);
        c.Part(59, 2, 5, 42, fab);
        c.Rect(0, 2, 5, 2, InteriorPalette.DarkSteel.Mid);
        c.Rect(59, 2, 5, 2, InteriorPalette.DarkSteel.Mid);
        c.Grime(0, 0, 64, 44, r, 0.08f, 0.06f);
        c.Dust(0, 0, 64, 44, r, 0.3f);
    }

    public static void ConferenceTable(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        InteriorMat dark = InteriorMat.From(wood.Dark);
        c.Part(20, 14, 60, 9, dark);
        c.Part(10, 13, 6, 18, dark);
        c.Part(84, 13, 6, 18, dark);
        c.Part(6, 29, 14, 3, InteriorPalette.DarkSteel);
        c.Part(80, 29, 14, 3, InteriorPalette.DarkSteel);
        c.Round(0, 5, 100, 10, wood);
        c.Rect(3, 6, 94, 1, wood.Hi);
        c.Rect(2, 13, 96, 1, wood.Deep);
        c.Part(46, 1, 8, 4, InteriorPalette.Plastic);
        c.Rect(48, 2, 4, 1, InteriorPalette.Hex(0x3a5068));
        c.Rect(10, 3, 10, 2, Paper);
        c.Rect(72, 3, 12, 2, Paper);
        c.Rect(74, 3, 4, 1, InteriorPalette.Hex(0x6a6070));
        c.Part(30, 1, 4, 4, InteriorPalette.Glass);
        if (r.Randf() < 0.5f)
        {
            c.Ellipse(58, 7, 5, 3, wood.Dark);
        }

        c.Grime(0, 5, 100, 27, r, 0.08f, 0.06f);
        c.Dust(0, 0, 100, 32, r, 0.3f);
    }

    public static void Whiteboard(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(0, 0, 72, 34, InteriorPalette.Steel);
        c.Rect(2, 2, 68, 27, InteriorPalette.Hex(0xdcdcd4));
        c.Rect(2, 2, 68, 1, InteriorPalette.Hex(0xb8b8b0));
        c.Part(10, 29, 52, 5, InteriorPalette.DarkSteel);
        Color ink = InteriorPalette.Pick(r, [InteriorPalette.Hex(0x2a4a8a), InteriorPalette.Hex(0x8a2a2a), InteriorPalette.Hex(0x2a2a30)]);
        int kind = r.RandiRange(0, 2);
        if (kind == 0)
        {
            for (int i = 0; i < 5; i++)
            {
                c.Rect(6, 5 + (i * 5), r.RandiRange(18, 50), 1, ink);
            }
        }
        else if (kind == 1)
        {
            c.Frame(8, 5, 18, 10, ink);
            c.Frame(44, 5, 18, 10, ink);
            c.Line(26, 10, 44, 10, ink);
            c.Line(35, 10, 35, 22, ink);
            c.Frame(26, 22, 18, 5, ink.Mixed(Paper, 0.3f));
        }
        else
        {
            c.Dots(4, 4, 62, 22, InteriorPalette.Hex(0xc0c0b8), 40, r);
            c.Line(12, 20, 30, 8, ink.Mixed(Paper, 0.5f));
        }

        c.Rect(14, 30, 5, 2, InteriorPalette.Hex(0x8a2a2a));
        c.Rect(22, 30, 5, 2, InteriorPalette.Hex(0x2a4a8a));
        c.Rect(30, 30, 5, 2, InteriorPalette.Hex(0x2a2a30));
        c.Line(8, 26, 20, 24, InteriorPalette.Hex(0xbcbcb4), 1);
        c.Dust(0, 0, 72, 34, r, 0.3f);
    }

    public static void VendingMachine(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat body = InteriorMat.From(InteriorPalette.Pick(r, [InteriorPalette.Hex(0x9a3a36), InteriorPalette.Hex(0x3a5a8a), InteriorPalette.Hex(0x4a6a52), InteriorPalette.Hex(0x8a7a3a)]));
        c.Part(0, 0, 30, 62, body);
        c.Rect(3, 4, 19, 37, InteriorPalette.Hex(0x1c1a22));
        for (int i = 0; i < 4; i++)
        {
            int y = 5 + (i * 9);
            c.Goods(4, y, 17, 8, r);
            c.Rect(4, y + 8, 17, 1, InteriorPalette.Steel.Dark);
        }

        c.Rect(4, 5, 17, 36, InteriorPalette.Glass.Light.WithAlpha(0.12f));
        c.Line(7, 38, 17, 7, InteriorPalette.Hex(0xe8f0f0).WithAlpha(0.18f));
        c.Part(24, 4, 5, 20, InteriorPalette.Plastic);
        for (int i = 0; i < 4; i++)
        {
            c.Rect(25, 6 + (i * 4), 3, 2, i == 0 ? InteriorPalette.Hex(0xb8483a) : InteriorPalette.Steel.Light);
        }

        c.Part(24, 28, 5, 5, InteriorPalette.DarkSteel);
        c.Rect(26, 29, 1, 3, InteriorPalette.Hex(0x0c0a10));
        c.Part(3, 45, 19, 11, InteriorPalette.Plastic);
        c.Rect(5, 47, 15, 7, InteriorPalette.Hex(0x14121a));
        c.Rect(5, 47, 15, 1, InteriorPalette.Plastic.Dark);
        c.Rect(0, 60, 30, 2, body.Deep);
        c.Grime(0, 0, 30, 62, r, 0.1f, 0.07f);
        c.Dust(0, 0, 30, 62, r, 0.3f);
    }

    public static void CoffeeStation(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(3, 6, 13, 18, InteriorPalette.Plastic);
        c.Rect(5, 8, 9, 3, InteriorPalette.Hex(0x1c2226));
        c.Set(12, 9, InteriorPalette.Hex(0xb8483a));
        c.Part(5, 15, 8, 9, InteriorPalette.Glass);
        c.Rect(6, 19, 6, 4, InteriorPalette.Hex(0x3a2418));
        c.Part(22, 17, 5, 7, InteriorPalette.Enamel);
        c.Part(28, 19, 5, 5, InteriorMat.From(InteriorPalette.Pick(r, InteriorPalette.LabelColors)));
        c.Part(32, 11, 8, 13, InteriorPalette.Cardboard);
        c.Rect(34, 14, 4, 3, InteriorPalette.Hex(0xe0d8c0));
        c.Part(0, 23, 42, 4, wood);
        c.Rect(1, 24, 40, 1, wood.Hi);
        c.Part(1, 27, 40, 15, wood);
        c.Part(3, 29, 17, 11, InteriorMat.From(wood.Dark));
        c.Part(22, 29, 17, 11, InteriorMat.From(wood.Dark));
        c.Knob(17, 33, InteriorPalette.Brass.Mid);
        c.Knob(23, 33, InteriorPalette.Brass.Mid);
        c.Dots(3, 23, 36, 2, InteriorPalette.Stain, 4, r);
        c.Grime(0, 0, 42, 42, r, 0.08f, 0.06f);
        c.Dust(0, 0, 42, 42, r, 0.3f);
    }

    public static void WaitingChairs(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat fab = InteriorMat.From(InteriorPalette.Pick(r, [InteriorPalette.Hex(0x4a5a70), InteriorPalette.Hex(0x6a4a3a), InteriorPalette.Hex(0x3a6a6a), InteriorPalette.Hex(0x7a3a3a)]));
        for (int i = 0; i < 4; i++)
        {
            int x = 2 + (i * 18);
            c.Part(x, 21, 3, 7, InteriorPalette.DarkSteel);
            c.Rect(x - 1, 27, 5, 1, InteriorPalette.Rubber.Mid);
        }

        c.Part(0, 19, 60, 3, InteriorPalette.DarkSteel);
        for (int i = 0; i < 3; i++)
        {
            int x = 1 + (i * 20);
            c.Round(x, 0, 18, 13, fab);
            c.Round(x, 12, 18, 8, fab);
            c.Rect(x + 3, 3, 12, 1, fab.Hi);
            c.Rect(x + 2, 12, 14, 1, fab.Deep);
        }

        for (int i = 0; i < 4; i++)
        {
            c.Part(i * 19, 10, 3, 9, InteriorPalette.Plastic);
        }

        c.Dots(0, 0, 60, 20, InteriorPalette.Stain, 5, r);
        c.Grime(0, 0, 60, 28, r, 0.1f, 0.07f);
        c.Dust(0, 0, 60, 28, r, 0.3f);
    }

    public static void WallDirectory(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(0, 0, 30, 36, InteriorPalette.DarkSteel);
        c.Rect(2, 2, 26, 6, InteriorPalette.Brass.Dark);
        c.Rect(4, 4, 14, 2, InteriorPalette.Hex(0xe0d4a0));
        c.Rect(2, 9, 26, 25, InteriorPalette.Hex(0x1e2430));
        for (int i = 0; i < 6; i++)
        {
            int y = 11 + (i * 4);
            c.Rect(4, y, r.RandiRange(8, 14), 1, InteriorPalette.Hex(0xd0c8a8));
            c.Rect(22, y, r.RandiRange(2, 4), 1, InteriorPalette.Hex(0xb8a878));
        }

        c.Dots(2, 9, 26, 25, InteriorPalette.Hex(0x1e2430), 10, r);
        c.Line(6, 32, 22, 10, InteriorPalette.Hex(0xe8f0f0).WithAlpha(0.14f));
        c.Dust(0, 0, 30, 36, r, 0.3f);
    }

    public static void Atm(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat body = r.Randf() < 0.5f ? InteriorPalette.DarkSteel : InteriorMat.Hex(0x5a6a66);
        c.Part(0, 0, 28, 58, body);
        c.Part(3, 2, 22, 5, InteriorPalette.Brass);
        c.Rect(6, 4, 10, 1, InteriorPalette.Hex(0x4a3a20));
        c.Part(4, 9, 20, 15, InteriorPalette.Plastic);
        c.Rect(5, 10, 18, 13, InteriorPalette.Hex(0x24384a));
        c.Rect(7, 12, 10, 1, InteriorPalette.Hex(0x5a7a98));
        c.Rect(7, 15, 7, 1, InteriorPalette.Hex(0x3a5068));
        if (r.Randf() < 0.4f)
        {
            c.Line(8, 10, 17, 22, InteriorPalette.Hex(0x0c0a10));
            c.Line(17, 22, 21, 17, InteriorPalette.Hex(0x0c0a10));
        }

        c.Part(3, 27, 13, 12, InteriorPalette.Plastic);
        for (int i = 0; i < 9; i++)
        {
            c.Rect(5 + ((i % 3) * 4), 29 + ((i / 3) * 3), 3, 2, InteriorPalette.Steel.Light);
        }

        c.Part(18, 27, 7, 4, InteriorPalette.Plastic);
        c.Rect(19, 29, 5, 1, InteriorPalette.Hex(0x0c0a10));
        c.Part(18, 33, 7, 6, InteriorPalette.Plastic);
        c.Rect(19, 35, 5, 1, Paper);
        c.Part(4, 43, 20, 7, InteriorPalette.Plastic);
        c.Rect(5, 46, 18, 2, InteriorPalette.Hex(0x0c0a10));
        c.Rect(0, 56, 28, 2, body.Deep);
        c.Grime(0, 0, 28, 58, r, 0.1f, 0.07f);
        c.Dust(0, 0, 28, 58, r, 0.3f);
    }

    public static void RopeBarrier(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat post = InteriorPalette.Brass;
        Color rope = InteriorPalette.Pick(r, [InteriorPalette.Hex(0x8a2a34), InteriorPalette.Hex(0x2a3a6a), InteriorPalette.Hex(0x6a2a5a)]);
        foreach (int x in new int[] { 4, 40 })
        {
            c.Part(x, 4, 4, 14, post);
            c.Part(x - 2, 16, 8, 4, post);
            c.Ellipse(x - 1, 0, 6, 5, post.Light);
            c.Set(x, 1, post.Hi);
        }

        for (int px = 8; px < 40; px++)
        {
            float t = (px - 8) / 31f;
            int y = 5 + (int)MathF.Round(MathF.Sin(t * MathF.PI) * 5f);
            c.Rect(px, y, 1, 2, rope);
            c.Set(px, y, rope.Highlighted(0.3f));
        }

        c.Set(8, 5, rope.Shadowed(0.4f));
        c.Set(39, 5, rope.Shadowed(0.4f));
        c.Dust(0, 0, 48, 20, r, 0.3f);
    }

    public static void LuggageCart(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat brass = InteriorPalette.Brass;
        InteriorMat case1 = InteriorMat.From(InteriorPalette.Pick(r, [InteriorPalette.Hex(0x6a4630), InteriorPalette.Hex(0x4a3a30), InteriorPalette.Hex(0x3a4a5a)]));
        InteriorMat case2 = InteriorMat.From(InteriorPalette.Pick(r, [InteriorPalette.Hex(0x8a3a34), InteriorPalette.Hex(0x7a6a44), InteriorPalette.Hex(0x4a5a48)]));
        c.Part(0, 0, 30, 3, brass);
        c.Part(1, 2, 3, 38, brass);
        c.Part(26, 2, 3, 38, brass);
        c.Rect(4, 12, 22, 1, brass.Dark);
        c.Part(4, 22, 22, 15, case1);
        c.Rect(5, 28, 20, 1, case1.Deep);
        c.Rect(8, 22, 2, 15, InteriorPalette.Hex(0x3a2a20));
        c.Rect(19, 22, 2, 15, InteriorPalette.Hex(0x3a2a20));
        c.Part(12, 19, 6, 3, InteriorPalette.DarkSteel);
        c.Part(8, 13, 16, 9, case2);
        c.Rect(15, 14, 2, 8, InteriorPalette.Hex(0x3a2a20));
        c.Part(0, 37, 30, 4, brass);
        c.Ellipse(2, 41, 5, 5, InteriorPalette.Rubber.Mid);
        c.Ellipse(23, 41, 5, 5, InteriorPalette.Rubber.Mid);
        c.Set(4, 43, InteriorPalette.Steel.Mid);
        c.Set(25, 43, InteriorPalette.Steel.Mid);
        c.Grime(0, 0, 30, 46, r, 0.08f, 0.06f);
        c.Dust(0, 0, 30, 46, r, 0.3f);
    }

    public static void KeyBoard(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(0, 0, 26, 28, wood);
        c.Rect(2, 2, 22, 24, InteriorPalette.Hex(0x3a2a2c));
        c.Part(7, 2, 12, 4, InteriorPalette.Brass);
        c.Rect(9, 4, 8, 1, InteriorPalette.Hex(0x4a3a20));
        for (int row = 0; row < 3; row++)
        {
            for (int col = 0; col < 4; col++)
            {
                int x = 4 + (col * 5);
                int y = 9 + (row * 6);
                c.Set(x, y - 1, InteriorPalette.Steel.Light);
                if (r.Randf() < 0.35f)
                {
                    continue;
                }

                c.Rect(x, y, 2, 2, InteriorPalette.Brass.Light);
                c.Rect(x, y + 2, 1, 2, InteriorPalette.Brass.Mid);
                c.Set(x + 1, y + 3, InteriorPalette.Pick(r, InteriorPalette.LabelColors));
            }
        }

        c.Dust(0, 0, 26, 28, r, 0.3f);
    }

    public static void CardCatalog(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(0, 0, 44, 44, wood);
        int open = r.Randf() < 0.4f ? r.RandiRange(0, 15) : -1;
        for (int row = 0; row < 4; row++)
        {
            for (int col = 0; col < 4; col++)
            {
                int x = 2 + (col * 10);
                int y = 2 + (row * 10);
                c.Part(x, y, 10, 9, wood);
                if ((row * 4) + col == open)
                {
                    c.Rect(x + 1, y + 1, 8, 3, InteriorPalette.Hex(0x1c1620));
                    c.Rect(x + 1, y + 4, 8, 4, InteriorPalette.Hex(0xd0c8a8));
                    c.Rect(x + 2, y + 3, 1, 1, InteriorPalette.Hex(0xe0d8b8));
                    c.Rect(x + 5, y + 3, 1, 1, InteriorPalette.Hex(0xe0d8b8));
                }
                else
                {
                    c.Rect(x + 2, y + 2, 6, 3, InteriorPalette.Hex(0xd0c8a8));
                    c.Rect(x + 3, y + 3, 4, 1, InteriorPalette.Hex(0x6a6070));
                    c.Rect(x + 3, y + 6, 4, 1, InteriorPalette.Brass.Mid);
                }
            }
        }

        c.Grime(0, 0, 44, 44, r, 0.08f, 0.06f);
        c.Dust(0, 0, 44, 44, r, 0.3f);
    }

    public static void LibraryShelf(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(0, 0, 60, 80, wood);
        c.Rect(2, 3, 56, 75, InteriorPalette.Hex(0x1c1620));
        for (int i = 0; i < 5; i++)
        {
            int y = 3 + (i * 15);
            int gap = r.Randf() < 0.3f ? r.RandiRange(8, 26) : 0;
            c.Books(3, y, 54 - gap, 13, r);
            c.Part(2, y + 13, 56, 2, wood);
        }

        c.Part(0, 0, 60, 3, wood);
        c.Rect(1, 1, 58, 1, wood.Hi);
        c.Rect(0, 78, 60, 2, wood.Deep);
        c.Grime(0, 0, 60, 80, r, 0.08f, 0.06f);
        c.Dust(0, 0, 60, 80, r, 0.3f);
    }

    public static void StudyCarrel(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        InteriorMat panel = InteriorPalette.FabricMat(r);
        c.Part(2, 0, 32, 25, panel);
        c.Part(4, 7, 28, 2, wood);
        c.Books(5, 1, 16, 6, r);
        c.Part(4, 25, 28, 4, wood);
        c.Part(4, 29, 28, 11, InteriorMat.From(wood.Dark));
        c.Rect(8, 16, 1, 9, InteriorPalette.DarkSteel.Mid);
        c.Part(6, 13, 7, 4, InteriorMat.Hex(0x3a6a4a));
        c.Books(20, 20, 10, 5, r);
        c.Rect(14, 24, 5, 1, Paper);
        c.Part(0, 0, 4, 40, wood);
        c.Part(32, 0, 4, 40, wood);
        c.Grime(0, 0, 36, 40, r, 0.08f, 0.06f);
        c.Dust(0, 0, 36, 40, r, 0.3f);
    }

    public static void PeriodicalRack(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(0, 0, 30, 56, wood);
        c.Rect(2, 2, 26, 52, InteriorPalette.Hex(0x2a2024));
        for (int i = 0; i < 4; i++)
        {
            int y = 3 + (i * 13);
            for (int m = 0; m < 2; m++)
            {
                int x = m == 0 ? 3 : 15;
                int w = m == 0 ? 11 : 12;
                Color cover = InteriorPalette.Pick(r, InteriorPalette.LabelColors).Shadowed(0.15f);
                c.Rect(x, y, w, 9, cover);
                c.Rect(x + 1, y + 1, w - 2, 2, InteriorPalette.Hex(0xe0d8c0));
                c.Rect(x + 2, y + 4, w - 5, 4, cover.Shadowed(0.35f));
                c.Rect(x + w - 1, y, 1, 9, cover.Shadowed(0.4f));
            }

            c.Part(2, y + 9, 26, 3, wood);
        }

        c.Grime(0, 0, 30, 56, r, 0.08f, 0.06f);
        c.Dust(0, 0, 30, 56, r, 0.3f);
    }

    public static void Globe(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        InteriorMat ocean = InteriorMat.From(InteriorPalette.Pick(r, [InteriorPalette.Hex(0x4a6a88), InteriorPalette.Hex(0x7a6a4a), InteriorPalette.Hex(0x5a7a7a)]));
        c.Part(4, 26, 12, 4, wood);
        c.Rect(9, 17, 2, 9, InteriorPalette.Brass.Mid);
        c.Ellipse(2, 1, 16, 16, ocean.Dark);
        c.Ellipse(3, 2, 14, 14, ocean.Mid);
        int s = r.RandiRange(-1, 1);
        Color land = InteriorPalette.Hex(0x6a7a48);
        Color desert = InteriorPalette.Hex(0xa28a58);
        Land(c, 4 + s, 4, 5, 6, land);
        Land(c, 5 + s, 10, 3, 5, land);
        Land(c, 10, 5 - s, 5, 5, desert);
        Land(c, 11, 10, 4, 4, land);
        Land(c, 8, 2, 4, 2, InteriorPalette.Hex(0xd8d8d0));
        for (int py = 1; py < 17; py++)
        {
            for (int px = 2; px < 18; px++)
            {
                Color color = c.Get(px, py);
                int light = (px - 10) + (py - 9);
                if (color.A < 0.5f)
                {
                    continue;
                }

                if (light > 6)
                {
                    c.Put(px, py, color.Shadowed(0.28f));
                }
                else if (light < -8)
                {
                    c.Put(px, py, color.Highlighted(0.25f));
                }
            }
        }

        for (int a = -8; a <= 8; a++)
        {
            float t = a / 8f;
            c.Set(10 + (int)MathF.Round(MathF.Cos(t * MathF.PI / 2f) * 9f), 9 + (int)MathF.Round(t * 9f), InteriorPalette.Brass.Light);
        }

        c.Dust(0, 0, 20, 30, r, 0.3f);
    }

    public static void LaundryCart(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat canvas = InteriorMat.From(InteriorPalette.Pick(r, [InteriorPalette.Hex(0x8a8a7a), InteriorPalette.Hex(0x6a7a8a), InteriorPalette.Hex(0x9a9078)]));
        for (int i = 0; i < 3; i++)
        {
            c.Ellipse(3 + (i * 10), 0, 8, 6, InteriorPalette.Vary(InteriorPalette.Pick(r, InteriorPalette.FabricColors), r, 0.05f));
        }

        c.Part(4, 22, 24, 3, InteriorPalette.Steel);
        c.Round(0, 3, 32, 20, canvas);
        for (int x = 6; x < 30; x += 7)
        {
            c.Rect(x, 5, 1, 17, canvas.Dark);
        }

        c.Part(0, 2, 32, 3, InteriorPalette.DarkSteel);
        c.Part(3, 24, 3, 3, InteriorPalette.Steel);
        c.Part(26, 24, 3, 3, InteriorPalette.Steel);
        c.Ellipse(2, 25, 5, 5, InteriorPalette.Rubber.Mid);
        c.Ellipse(25, 25, 5, 5, InteriorPalette.Rubber.Mid);
        c.Dots(2, 6, 28, 16, InteriorPalette.Stain, 5, r);
        c.Grime(0, 0, 32, 30, r, 0.1f, 0.07f);
        c.Dust(0, 0, 32, 30, r, 0.3f);
    }

    public static void DetergentMachine(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat body = InteriorPalette.Enamel;
        c.Part(0, 0, 26, 50, body);
        c.Part(2, 2, 22, 8, InteriorMat.From(InteriorPalette.Pick(r, [InteriorPalette.Hex(0x4a78b0), InteriorPalette.Hex(0x5a9a5a), InteriorPalette.Hex(0xb8483a)])));
        c.Rect(4, 5, 12, 2, InteriorPalette.Hex(0xe8e0c8));
        c.Part(3, 12, 20, 17, InteriorPalette.DarkSteel);
        c.Rect(4, 13, 18, 15, InteriorPalette.Hex(0x1c1a22));
        c.Goods(5, 14, 16, 13, r);
        c.Rect(4, 13, 18, 15, InteriorPalette.Glass.Light.WithAlpha(0.12f));
        c.Part(3, 31, 20, 7, InteriorPalette.DarkSteel);
        c.Rect(15, 33, 5, 1, InteriorPalette.Hex(0x0c0a10));
        c.Knob(5, 33, InteriorPalette.Brass.Mid);
        c.Part(5, 41, 16, 7, InteriorPalette.Plastic);
        c.Rect(7, 43, 12, 4, InteriorPalette.Hex(0x14121a));
        c.Rect(0, 48, 26, 2, body.Deep);
        c.Grime(0, 0, 26, 50, r, 0.1f, 0.07f);
        c.Dust(0, 0, 26, 50, r, 0.3f);
    }

    public static void LaundryBench(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        InteriorMat dark = InteriorMat.From(wood.Dark);
        c.Part(3, 9, 4, 11, dark);
        c.Part(49, 9, 4, 11, dark);
        c.Rect(7, 15, 42, 2, wood.Dark);
        c.Part(0, 4, 56, 5, wood);
        c.Rect(1, 5, 54, 1, wood.Hi);
        c.Rect(2, 9, 52, 2, wood.Deep);
        c.Rect(4, 7, 48, 1, wood.Dark);
        c.Part(8, 0, 14, 5, InteriorPalette.FabricMat(r));
        c.Rect(10, 2, 10, 1, InteriorPalette.Hex(0xd0c8b0).Shadowed(0.1f));
        if (r.Randf() < 0.6f)
        {
            c.Part(36, 1, 10, 4, InteriorPalette.FabricMat(r));
        }

        c.Grime(0, 4, 56, 16, r, 0.08f, 0.06f);
        c.Dust(0, 0, 56, 20, r, 0.3f);
    }

    private static void Land(PixelCanvas c, int x, int y, int w, int h, Color color)
    {
        for (int py = y; py < y + h; py++)
        {
            for (int px = x; px < x + w; px++)
            {
                if (c.Get(px, py).A > 0.5f)
                {
                    c.Set(px, py, color);
                }
            }
        }
    }
}
