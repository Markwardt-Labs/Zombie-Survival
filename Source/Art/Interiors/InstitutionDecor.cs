namespace Markwardt.ZombieSurvival;

/// <summary>Painters for medical, school, church, police and bank fittings.</summary>
internal static class InstitutionDecor
{
    /// <summary>Maps prop ids to their painters.</summary>
    public static readonly Dictionary<string, Action<PixelCanvas, RandomNumberGenerator>> Painters = new()
    {
        ["exam_table"] = ExamTable,
        ["wheelchair"] = Wheelchair,
        ["medical_scale"] = MedicalScale,
        ["privacy_curtain"] = PrivacyCurtain,
        ["eye_chart"] = EyeChart,
        ["instrument_cart"] = InstrumentCart,
        ["sterilizer"] = Sterilizer,
        ["xray_viewer"] = XrayViewer,
        ["cubbies"] = Cubbies,
        ["bulletin_board"] = BulletinBoard,
        ["world_map"] = WorldMap,
        ["computer_desk"] = ComputerDesk,
        ["easel"] = Easel,
        ["lunch_table"] = LunchTable,
        ["pulpit"] = Pulpit,
        ["candle_stand"] = CandleStand,
        ["church_organ"] = ChurchOrgan,
        ["confession_booth"] = ConfessionBooth,
        ["baptismal_font"] = BaptismalFont,
        ["crucifix"] = Crucifix,
        ["donation_box"] = DonationBox,
        ["hymn_board"] = HymnBoard,
        ["gun_rack"] = GunRack,
        ["cot"] = Cot,
        ["holding_bench"] = HoldingBench,
        ["wanted_board"] = WantedBoard,
        ["booking_counter"] = BookingCounter,
        ["deposit_boxes"] = DepositBoxes,
        ["cash_cart"] = CashCart,
    };

    private static Color Paper => InteriorPalette.Hex(0xd4cdb4);

    private static Color Hollow => InteriorPalette.Hex(0x1c1620);

    public static void ExamTable(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat vinyl = InteriorMat.From(InteriorPalette.Pick(r, [InteriorPalette.Hex(0x4f6f78), InteriorPalette.Hex(0x5a6a58), InteriorPalette.Hex(0x6a5a6e)]));
        InteriorMat cabinet = InteriorPalette.Enamel;
        InteriorMat drawer = InteriorMat.From(cabinet.Dark);
        c.Part(4, 23, 50, 3, InteriorPalette.DarkSteel);
        c.Part(7, 13, 44, 11, cabinet);
        c.Part(10, 16, 18, 6, drawer);
        c.Part(31, 16, 18, 6, drawer);
        c.Knob(17, 18, InteriorPalette.Steel.Mid);
        c.Knob(38, 18, InteriorPalette.Steel.Mid);
        c.Round(0, 6, 58, 8, vinyl);
        c.Round(1, 1, 14, 6, vinyl);
        c.Rect(2, 12, 54, 1, vinyl.Deep);
        c.Rect(15, 6, 40, 2, Paper);
        c.Rect(15, 7, 40, 1, Paper.Shadowed(0.15f));
        c.Dots(0, 6, 58, 8, InteriorPalette.Stain, 5, r);
        if (r.Randf() < 0.3f)
        {
            c.Dots(18, 6, 20, 2, InteriorPalette.Blood, 4, r);
        }

        c.Grime(0, 1, 58, 25, r, 0.08f, 0.06f);
        c.Dust(0, 0, 58, 26, r, 0.3f);
    }

    public static void Wheelchair(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat fabric = InteriorMat.From(InteriorPalette.Pick(r, [InteriorPalette.Hex(0x3a3e48), InteriorPalette.Hex(0x4a3a3a), InteriorPalette.Hex(0x3a4a4a)]));
        c.Part(2, 3, 5, 15, fabric);
        c.Part(0, 1, 6, 3, InteriorPalette.Plastic);
        c.Part(7, 17, 13, 4, fabric);
        c.Part(8, 12, 11, 2, InteriorPalette.DarkSteel);
        c.Rect(8, 14, 2, 3, InteriorPalette.DarkSteel.Mid);
        c.Part(6, 21, 14, 2, InteriorPalette.Steel);
        c.Line(19, 22, 22, 26, InteriorPalette.Steel.Mid);
        c.Part(20, 26, 4, 2, InteriorPalette.DarkSteel);
        c.Ellipse(19, 30, 4, 4, InteriorPalette.Rubber.Mid);
        c.Set(20, 31, InteriorPalette.Steel.Mid);
        Ring(c, 2, 14, 20, 2f, InteriorPalette.Rubber.Mid);
        Ring(c, 4, 16, 16, 1f, InteriorPalette.Steel.Light);
        for (int i = 0; i < 6; i++)
        {
            float angle = (i * MathF.PI / 3f) + 0.3f;
            c.Line(12, 24, 12 + (int)MathF.Round(MathF.Cos(angle) * 7f), 24 + (int)MathF.Round(MathF.Sin(angle) * 7f), InteriorPalette.Steel.Dark);
        }

        c.Knob(11, 23, InteriorPalette.Steel.Light);
        c.Dots(0, 0, 24, 34, InteriorPalette.Stain, 3, r);
        c.Grime(0, 0, 24, 34, r, 0.08f, 0.06f);
        c.Dust(0, 0, 24, 34, r, 0.3f);
    }

    public static void MedicalScale(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat body = r.Randf() < 0.5f ? InteriorPalette.Enamel : InteriorPalette.Steel;
        c.Part(0, 38, 16, 6, InteriorPalette.DarkSteel);
        c.Rect(2, 38, 12, 2, InteriorPalette.Rubber.Mid);
        c.Part(6, 6, 4, 33, body);
        for (int y = 9; y < 36; y += 3)
        {
            c.Rect(7, y, y % 9 == 0 ? 2 : 1, 1, body.Deep);
        }

        c.Part(0, 1, 16, 5, InteriorPalette.Steel);
        c.Rect(3, 3, 7, 1, InteriorPalette.DarkSteel.Dark);
        c.Part(11, 6, 4, 3, InteriorPalette.Brass);
        c.Part(1, 6, 3, 3, InteriorPalette.Brass);
        c.Part(0, r.RandiRange(12, 26), 10, 3, InteriorPalette.DarkSteel);
        c.Grime(0, 0, 16, 44, r, 0.08f, 0.06f);
        c.Dust(0, 0, 16, 44, r, 0.3f);
    }

    public static void PrivacyCurtain(PixelCanvas c, RandomNumberGenerator r)
    {
        Color cloth = InteriorPalette.Pick(r, [InteriorPalette.Hex(0x7a9aa0), InteriorPalette.Hex(0x8a9a8a), InteriorPalette.Hex(0x8a8aa4), InteriorPalette.Hex(0x9a8a7a)]);
        for (int x = 3; x < 41; x++)
        {
            Color tone = ((x - 3) % 5) switch
            {
                0 => cloth.Highlighted(0.18f),
                3 => cloth.Shadowed(0.2f),
                4 => cloth.Shadowed(0.35f),
                _ => cloth,
            };
            c.Rect(x, 3, 1, 49, tone);
        }

        c.Rect(3, 48, 38, 3, cloth.Shadowed(0.15f));
        c.Part(0, 0, 44, 3, InteriorPalette.Steel);
        c.Part(0, 0, 3, 55, InteriorPalette.Steel);
        c.Part(41, 0, 3, 55, InteriorPalette.Steel);
        c.Part(0, 53, 44, 2, InteriorPalette.Steel);
        for (int x = 5; x < 41; x += 4)
        {
            c.Rect(x, 3, 1, 2, InteriorPalette.Steel.Light);
        }

        c.Rect(0, 55, 3, 3, InteriorPalette.Rubber.Mid);
        c.Rect(41, 55, 3, 3, InteriorPalette.Rubber.Mid);
        c.Dots(3, 8, 38, 42, InteriorPalette.Stain, 8, r);
        c.Grime(0, 0, 44, 58, r, 0.1f, 0.07f);
        c.Dust(0, 0, 44, 58, r, 0.3f);
    }

    public static void EyeChart(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat board = InteriorMat.Hex(0xd6d2c0);
        Color ink = InteriorPalette.Hex(0x2a2a30);
        int[] heights = [5, 4, 3, 2, 2];
        int[] rows = [2, 9, 15, 20, 24];
        c.Part(0, 0, 20, 28, board);
        for (int i = 0; i < 5; i++)
        {
            int h = heights[i];
            int w = Math.Max(2, h - 1);
            int count = i + 1;
            int start = (20 - ((count * (w + 1)) - 1)) / 2;
            for (int n = 0; n < count; n++)
            {
                int x = start + (n * (w + 1));
                c.Rect(x, rows[i], w, h, ink);
                if (w >= 3 && h >= 3)
                {
                    c.Rect(x + 1, rows[i] + 1, w - 2, h - 2, board.Mid);
                    c.Rect(r.Randf() < 0.5f ? x + w - 1 : x, rows[i] + 1, 1, h - 2, board.Mid);
                }
                else if (r.Randf() < 0.4f)
                {
                    c.Set(x + 1, rows[i], board.Mid);
                }
            }
        }

        c.Dots(2, 2, 16, 24, InteriorPalette.Stain, 3, r);
        c.Dust(0, 0, 20, 28, r, 0.3f);
    }

    public static void InstrumentCart(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat steel = InteriorPalette.Steel;
        Color red = InteriorPalette.Hex(0xa83a34);
        c.Part(2, 13, 2, 18, steel);
        c.Part(22, 13, 2, 18, steel);
        c.Part(2, 22, 22, 3, steel);
        c.Part(5, 16, 8, 6, InteriorPalette.Enamel);
        c.Rect(8, 17, 1, 4, red);
        c.Rect(7, 18, 3, 1, red);
        c.Part(15, 18, 7, 4, InteriorMat.From(Paper.Shadowed(0.1f)));
        c.Part(0, 8, 26, 5, steel);
        c.Rect(2, 9, 22, 2, steel.Dark);
        c.Ellipse(2, 5, 8, 3, InteriorPalette.Enamel.Light);
        c.Rect(4, 5, 4, 1, InteriorPalette.Enamel.Dark);
        c.Rect(11, 5, 3, 3, Paper);
        c.Bottle(15, 1, 7, InteriorPalette.Hex(r.Randf() < 0.5f ? 0x8a6a3a : 0x5a7a6a));
        c.Line(22, 7, 24, 3, steel.Light);
        c.Ellipse(1, 30, 4, 4, InteriorPalette.Rubber.Mid);
        c.Ellipse(21, 30, 4, 4, InteriorPalette.Rubber.Mid);
        c.Dots(0, 8, 26, 5, InteriorPalette.Blood, r.RandiRange(0, 3), r);
        c.Grime(0, 0, 26, 34, r, 0.08f, 0.06f);
        c.Dust(0, 0, 26, 34, r, 0.3f);
    }

    public static void Sterilizer(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat body = r.Randf() < 0.5f ? InteriorPalette.Steel : InteriorPalette.Enamel;
        c.Part(0, 0, 30, 44, body);
        c.Part(3, 3, 24, 7, InteriorPalette.DarkSteel);
        c.Ellipse(5, 4, 5, 5, InteriorPalette.Enamel.Light);
        c.Line(7, 6, 9, 5, InteriorPalette.Hex(0x8a2a2a));
        c.Rect(14, 5, 10, 3, InteriorPalette.Hex(0x1c2a24));
        c.Rect(15, 6, 4, 1, InteriorPalette.Hex(r.Randf() < 0.5f ? 0x5a9a6a : 0xa8483a));
        c.Part(3, 12, 24, 27, InteriorMat.From(body.Dark));
        c.Ellipse(8, 16, 14, 14, InteriorPalette.DarkSteel.Deep);
        c.Ellipse(9, 17, 12, 12, InteriorPalette.Glass.Dark);
        c.Ellipse(11, 18, 4, 3, InteriorPalette.Glass.Light);
        c.Part(9, 32, 12, 3, InteriorPalette.DarkSteel);
        c.Set(5, 14, body.Hi);
        c.Set(24, 14, body.Dark);
        c.Set(5, 36, body.Hi);
        c.Set(24, 36, body.Dark);
        c.Part(0, 41, 30, 3, InteriorPalette.DarkSteel);
        c.Grime(0, 0, 30, 44, r, 0.1f, 0.07f);
        c.Dust(0, 0, 30, 44, r, 0.3f);
    }

    public static void XrayViewer(PixelCanvas c, RandomNumberGenerator r)
    {
        Color film = InteriorPalette.Hex(0x14181e);
        Color bone = InteriorPalette.Hex(0xa8b0b4);
        c.Part(0, 0, 36, 24, InteriorPalette.Plastic);
        c.Rect(2, 2, 32, 20, InteriorPalette.Hex(0xcdd6cc));
        if (r.Randf() < 0.5f)
        {
            c.Rect(4, 3, 28, 18, film);
            c.Rect(17, 4, 2, 16, bone.Shadowed(0.15f));
            for (int y = 6; y < 17; y += 3)
            {
                c.Line(17, y, 10, y + 2, bone);
                c.Line(19, y, 26, y + 2, bone);
            }

            c.Line(17, 5, 8, 4, bone);
            c.Line(19, 5, 28, 4, bone);
        }
        else
        {
            c.Rect(3, 3, 14, 18, film);
            c.Rect(19, 3, 14, 18, film);
            c.Ellipse(5, 4, 10, 9, bone);
            c.Rect(7, 8, 2, 2, film);
            c.Rect(11, 8, 2, 2, film);
            c.Rect(7, 13, 6, 4, bone.Shadowed(0.1f));
            c.Line(23, 5, 29, 19, bone, 2);
            c.Rect(25, 11, 3, 1, film);
        }

        c.Rect(2, 2, 32, 1, InteriorPalette.Hex(0x9aa49a));
        c.Dots(2, 2, 32, 20, InteriorPalette.Hex(0xa8b0a8), 8, r);
        c.Dust(0, 0, 36, 24, r, 0.3f);
    }

    public static void Cubbies(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(0, 0, 62, 42, wood);
        for (int row = 0; row < 2; row++)
        {
            for (int col = 0; col < 5; col++)
            {
                int x = 2 + (col * 12);
                int y = 2 + (row * 20);
                c.Rect(x, y, 10, 18, Hollow);
                c.Rect(x, y, 10, 2, InteriorPalette.Hex(0x120e18));
                int kind = r.RandiRange(0, 3);
                if (kind == 0)
                {
                    InteriorMat bag = InteriorPalette.FabricMat(r);
                    c.Round(x + 1, y + 7, 8, 11, bag);
                    c.Rect(x + 2, y + 12, 6, 3, bag.Dark);
                    c.Rect(x + 3, y + 8, 4, 1, bag.Hi);
                }
                else if (kind == 1)
                {
                    InteriorMat coat = InteriorPalette.FabricMat(r);
                    c.Rect(x + 4, y + 1, 2, 2, InteriorPalette.Steel.Mid);
                    c.Part(x + 2, y + 3, 6, 14, coat);
                }
                else if (kind == 2)
                {
                    c.Part(x + 1, y + 14, 4, 4, InteriorPalette.Rubber);
                    c.Part(x + 5, y + 14, 4, 4, InteriorPalette.Rubber);
                }
                else
                {
                    c.Part(x + 3, y + 13, 6, 5, InteriorMat.From(InteriorPalette.Pick(r, InteriorPalette.LabelColors)));
                }
            }
        }

        c.Grime(0, 0, 62, 42, r, 0.08f, 0.06f);
        c.Dust(0, 0, 62, 42, r, 0.3f);
    }

    public static void BulletinBoard(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        Color cork = InteriorPalette.Hex(0xa07a4a);
        c.Part(0, 0, 56, 30, wood);
        c.Rect(2, 2, 52, 26, cork);
        c.Dots(2, 2, 52, 26, cork.Shadowed(0.25f), 70, r);
        c.Dots(2, 2, 52, 26, cork.Highlighted(0.2f), 30, r);
        for (int row = 0; row < 2; row++)
        {
            for (int col = 0; col < 5; col++)
            {
                if (r.Randf() < 0.15f)
                {
                    continue;
                }

                int x = 3 + (col * 10) + r.RandiRange(-1, 0);
                int y = 3 + (row * 13) + r.RandiRange(0, 1);
                int h = r.RandiRange(8, 10);
                Color sheet = InteriorPalette.Pick(r, [Paper, InteriorPalette.Hex(0xc8b87a), InteriorPalette.Hex(0xa8b8c0), InteriorPalette.Hex(0xc09a8a)]);
                c.Rect(x, y, 8, h, sheet);
                c.Rect(x + 7, y, 1, h, sheet.Shadowed(0.2f));
                c.Rect(x + 1, y + 3, 5, 1, InteriorPalette.Hex(0x4a4650));
                c.Rect(x + 1, y + 5, 4, 1, InteriorPalette.Hex(0x4a4650));
                c.Set(x + 3, y + 1, InteriorPalette.Hex(0xb8483a));
            }
        }

        c.Dust(0, 0, 56, 30, r, 0.3f);
    }

    public static void WorldMap(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        Color sea = InteriorPalette.Hex(0x6f8fa0);
        Color land = InteriorPalette.Pick(r, [InteriorPalette.Hex(0x7a8a58), InteriorPalette.Hex(0x9a9468), InteriorPalette.Hex(0x6a8060)]);
        c.Part(0, 0, 52, 34, wood);
        c.Rect(2, 4, 48, 26, sea);
        c.Rect(2, 17, 48, 1, sea.Highlighted(0.15f));
        c.Rect(26, 4, 1, 26, sea.Highlighted(0.15f));
        c.Polygon([new(6, 7), new(15, 6), new(18, 10), new(14, 15), new(17, 19), new(14, 27), new(11, 27), new(11, 19), new(8, 14)], land);
        c.Polygon([new(28, 7), new(35, 6), new(36, 10), new(33, 14), new(37, 19), new(33, 26), new(29, 26), new(28, 18), new(26, 12)], land.Highlighted(0.08f));
        c.Polygon([new(36, 7), new(47, 7), new(48, 12), new(43, 16), new(38, 13)], land.Shadowed(0.08f));
        c.Polygon([new(40, 21), new(46, 21), new(47, 25), new(41, 26)], land.Highlighted(0.15f));
        c.Dots(2, 4, 48, 26, land.Shadowed(0.3f), 14, r);
        for (int i = 0; i < 3; i++)
        {
            c.Set(r.RandiRange(8, 44), r.RandiRange(8, 26), InteriorPalette.Hex(0xb8483a));
        }

        c.Part(0, 0, 52, 4, InteriorMat.From(wood.Dark));
        c.Part(0, 30, 52, 4, InteriorMat.From(wood.Dark));
        c.Grime(0, 0, 52, 34, r, 0.08f, 0.06f);
        c.Dust(0, 0, 52, 34, r, 0.3f);
    }

    public static void ComputerDesk(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        InteriorMat dark = InteriorMat.From(wood.Dark);
        InteriorMat beige = InteriorMat.Hex(0x9a9684);
        c.Rect(15, 23, 23, 19, Hollow);
        c.Part(19, 27, 11, 15, beige);
        c.Rect(21, 29, 7, 1, InteriorPalette.Plastic.Deep);
        c.Rect(21, 32, 7, 1, InteriorPalette.Plastic.Deep);
        c.Set(28, 38, InteriorPalette.Hex(0x5a9a5a));
        c.Part(2, 23, 13, 19, wood);
        c.Part(4, 25, 9, 7, dark);
        c.Part(4, 34, 9, 7, dark);
        c.Knob(7, 28, InteriorPalette.Brass.Mid);
        c.Knob(7, 37, InteriorPalette.Brass.Mid);
        c.Part(38, 23, 4, 19, wood);
        c.Part(8, 2, 22, 15, beige);
        c.Rect(10, 4, 18, 10, InteriorPalette.Hex(0x14202a));
        c.Rect(11, 5, 10, 1, InteriorPalette.Hex(0x3a6a58));
        c.Rect(11, 8, 6, 1, InteriorPalette.Hex(0x3a6a58));
        c.Rect(16, 17, 6, 3, beige.Dark);
        c.Part(0, 20, 44, 3, wood);
        c.Part(11, 18, 16, 3, InteriorPalette.Plastic);
        c.Part(30, 18, 3, 3, InteriorPalette.Plastic);
        c.Rect(36, 17, 5, 3, Paper);
        c.Grime(0, 0, 44, 42, r, 0.08f, 0.06f);
        c.Dust(0, 0, 44, 42, r, 0.3f);
    }

    public static void Easel(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        InteriorMat canvas = InteriorMat.Hex(0xd8d4c4);
        c.Line(12, 3, 3, 46, wood.Dark, 2);
        c.Line(12, 3, 21, 46, wood.Mid, 2);
        c.Part(8, 2, 8, 3, wood);
        c.Part(3, 6, 18, 24, canvas);
        int kind = r.RandiRange(0, 2);
        if (kind == 0)
        {
            c.Rect(4, 7, 16, 10, InteriorPalette.Hex(0x8aa0b0));
            c.Rect(4, 17, 16, 11, InteriorPalette.Hex(0x5a7a48));
            c.Polygon([new(4, 17), new(10, 11), new(16, 17)], InteriorPalette.Hex(0x7a8a8a));
            c.Ellipse(14, 8, 4, 4, InteriorPalette.Hex(0xe0c870));
        }
        else if (kind == 1)
        {
            c.Rect(5, 8, 7, 9, InteriorPalette.Hex(0xa8483a));
            c.Rect(12, 12, 7, 7, InteriorPalette.Hex(0x3a5a8a));
            c.Rect(7, 19, 10, 6, InteriorPalette.Hex(0xc8a84a));
        }
        else
        {
            c.Line(6, 24, 12, 9, InteriorPalette.Hex(0x4a4650));
            c.Line(12, 9, 17, 22, InteriorPalette.Hex(0x4a4650));
            c.Line(8, 18, 15, 18, InteriorPalette.Hex(0x4a4650));
        }

        c.Part(5, 30, 14, 3, wood);
        c.Rect(7, 28, 2, 2, InteriorPalette.Pick(r, InteriorPalette.LabelColors));
        c.Rect(11, 28, 2, 2, InteriorPalette.Pick(r, InteriorPalette.LabelColors));
        c.Dots(3, 6, 18, 24, InteriorPalette.Hex(0xc8c4b4), 10, r);
        c.Grime(0, 0, 24, 48, r, 0.08f, 0.06f);
        c.Dust(0, 0, 24, 48, r, 0.3f);
    }

    public static void LunchTable(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat top = r.Randf() < 0.5f ? InteriorMat.Hex(0xa8a28a) : InteriorPalette.WoodMat(r);
        InteriorMat apron = InteriorMat.From(top.Dark);
        foreach (int x in new int[] { 8, 62 })
        {
            c.Line(x, 11, x - 5, 23, InteriorPalette.DarkSteel.Mid, 2);
            c.Line(x, 11, x + 5, 23, InteriorPalette.DarkSteel.Light, 2);
            c.Rect(x - 3, 18, 7, 1, InteriorPalette.DarkSteel.Dark);
            c.Rect(x - 7, 24, 4, 2, InteriorPalette.Rubber.Mid);
            c.Rect(x + 4, 24, 4, 2, InteriorPalette.Rubber.Mid);
        }

        c.Part(2, 10, 68, 3, apron);
        c.Part(0, 5, 72, 6, top);
        c.Rect(1, 6, 70, 1, top.Hi);
        c.Part(10, 2, 12, 3, InteriorPalette.Plastic);
        c.Rect(12, 1, 4, 1, InteriorPalette.Hex(0xa8683a));
        c.Part(30, 1, 3, 4, InteriorPalette.Enamel);
        c.Part(44, 2, 12, 3, InteriorPalette.Plastic);
        c.Ellipse(60, 2, 3, 3, InteriorPalette.Hex(0xa8483a));
        c.Dots(0, 5, 72, 6, InteriorPalette.Stain, 6, r);
        c.Grime(0, 5, 72, 21, r, 0.08f, 0.06f);
        c.Dust(0, 0, 72, 26, r, 0.3f);
    }

    public static void Pulpit(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        InteriorMat dark = InteriorMat.From(wood.Dark);
        c.Polygon([new(4, 11), new(34, 11), new(31, 4), new(7, 4)], wood.Light);
        c.Part(10, 2, 18, 8, InteriorMat.From(Paper));
        c.Rect(18, 2, 2, 8, Paper.Shadowed(0.3f));
        c.Rect(12, 4, 5, 1, InteriorPalette.Hex(0x6a6070));
        c.Rect(21, 4, 5, 1, InteriorPalette.Hex(0x6a6070));
        c.Round(0, 10, 38, 7, wood);
        c.Rect(2, 11, 34, 1, wood.Hi);
        c.Part(5, 17, 28, 32, wood);
        c.Part(9, 22, 20, 23, dark);
        c.Rect(18, 25, 2, 13, InteriorPalette.Brass.Mid);
        c.Rect(14, 28, 10, 2, InteriorPalette.Brass.Mid);
        c.Set(18, 25, InteriorPalette.Brass.Hi);
        c.Part(2, 48, 34, 6, dark);
        c.Grime(0, 0, 38, 54, r, 0.08f, 0.06f);
        c.Dust(0, 0, 38, 54, r, 0.3f);
    }

    public static void CandleStand(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat iron = r.Randf() < 0.5f ? InteriorPalette.DarkSteel : InteriorPalette.Brass;
        c.Part(2, 40, 10, 4, iron);
        c.Part(6, 14, 2, 27, iron);
        c.Part(0, 30, 14, 3, iron);
        c.Part(1, 16, 12, 3, iron);
        for (int i = 0; i < 3; i++)
        {
            Candle(c, 2 + (i * 4), 16, r.RandiRange(5, 9), r);
            if (r.Randf() < 0.75f)
            {
                Candle(c, 2 + (i * 4), 30, r.RandiRange(3, 6), r);
            }
        }

        c.Dust(0, 0, 14, 44, r, 0.3f);
    }

    public static void ChurchOrgan(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        InteriorMat pipe = r.Randf() < 0.5f ? InteriorPalette.Steel : InteriorPalette.Brass;
        for (int i = 0; i < 12; i++)
        {
            if (r.Randf() < 0.08f)
            {
                continue;
            }

            int h = 34 - (int)MathF.Round(MathF.Abs(i - 5.5f) * 2f);
            int x = 4 + (i * 5);
            c.Part(x, 34 - h, 4, h, pipe);
            c.Rect(x + 1, 35 - h, 2, 1, pipe.Deep);
            c.Rect(x, 26, 4, 1, pipe.Hi);
            c.Rect(x + 1, 27, 2, 2, Hollow);
        }

        c.Part(0, 32, 72, 38, wood);
        for (int i = 0; i < 7; i++)
        {
            c.Knob(10 + (i * 8), 35, Paper);
        }

        c.Part(8, 40, 56, 10, InteriorMat.From(wood.Dark));
        c.Rect(10, 42, 52, 5, InteriorPalette.Hex(0xd8d0b8));
        for (int x = 12; x < 60; x += 4)
        {
            c.Rect(x, 42, 2, 3, InteriorPalette.Hex(0x2a2430));
        }

        for (int x = 11; x < 62; x += 3)
        {
            c.Rect(x, 45, 1, 2, InteriorPalette.Hex(0xa89f88));
        }

        for (int i = 0; i < 3; i++)
        {
            c.Part(8 + (i * 19), 53, 17, 13, wood);
        }

        c.Rect(0, 67, 72, 3, wood.Deep);
        c.Grime(0, 0, 72, 70, r, 0.08f, 0.06f);
        c.Dust(0, 0, 72, 70, r, 0.3f);
    }

    public static void ConfessionBooth(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        InteriorMat dark = InteriorMat.From(wood.Dark);
        c.Part(0, 0, 50, 68, wood);
        c.Part(0, 0, 50, 8, dark);
        c.Rect(24, 1, 2, 6, InteriorPalette.Brass.Mid);
        c.Rect(22, 3, 6, 1, InteriorPalette.Brass.Mid);
        foreach (int x in new int[] { 3, 36 })
        {
            Color cloth = InteriorPalette.Vary(InteriorPalette.Pick(r, [InteriorPalette.Hex(0x6a2a3a), InteriorPalette.Hex(0x4a3a6a), InteriorPalette.Hex(0x3a5a4a)]), r, 0.04f);
            c.Rect(x, 11, 11, 49, cloth);
            for (int fx = x; fx < x + 11; fx += 3)
            {
                c.Rect(fx, 11, 1, 49, cloth.Shadowed(0.3f));
                c.Rect(fx + 1, 11, 1, 49, cloth.Highlighted(0.12f));
            }

            c.Rect(x, 11, 11, 2, InteriorPalette.Brass.Dark);
        }

        c.Part(15, 10, 20, 51, dark);
        c.Part(19, 14, 12, 18, wood);
        c.Rect(21, 17, 8, 8, Hollow);
        for (int x = 22; x < 29; x += 2)
        {
            c.Rect(x, 17, 1, 8, dark.Mid);
        }

        c.Part(19, 36, 12, 20, wood);
        c.Knob(28, 45, InteriorPalette.Brass.Mid);
        c.Part(0, 62, 50, 6, dark);
        c.Grime(0, 0, 50, 68, r, 0.08f, 0.06f);
        c.Dust(0, 0, 50, 68, r, 0.3f);
    }

    public static void BaptismalFont(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat stone = r.Randf() < 0.5f ? InteriorPalette.Concrete : InteriorPalette.Enamel;
        c.Part(2, 28, 20, 6, stone);
        c.Part(8, 16, 8, 13, stone);
        for (int py = 7; py < 17; py++)
        {
            int inset = (py - 7) / 2;
            c.Rect(1 + inset, py, 22 - (inset * 2), 1, stone.Mid);
            c.Set(1 + inset, py, stone.Light);
            c.Set(22 - inset, py, stone.Dark);
        }

        c.Rect(11, 10, 2, 4, stone.Dark);
        c.Rect(10, 11, 4, 1, stone.Dark);
        c.Part(0, 3, 24, 5, stone);
        Color water = InteriorPalette.Hex(r.Randf() < 0.6f ? 0x3a5a52 : 0x2a2428);
        c.Rect(2, 4, 20, 3, water);
        c.Rect(4, 4, 6, 1, water.Highlighted(0.3f));
        c.Grime(0, 0, 24, 34, r, 0.1f, 0.07f);
        c.Dust(0, 0, 24, 34, r, 0.3f);
    }

    public static void Crucifix(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = r.Randf() < 0.7f ? InteriorPalette.WoodMat(r) : InteriorPalette.DarkSteel;
        InteriorMat figure = InteriorPalette.Brass;
        c.Part(7, 0, 6, 34, wood);
        c.Part(0, 7, 20, 6, wood);
        c.Rect(8, 2, 4, 1, Paper);
        c.Ellipse(8, 4, 4, 4, figure.Mid);
        c.Rect(2, 9, 16, 2, figure.Mid);
        c.Rect(9, 11, 3, 12, figure.Light);
        c.Rect(11, 11, 1, 12, figure.Dark);
        c.Rect(8, 19, 5, 4, Paper.Shadowed(0.1f));
        c.Rect(9, 23, 3, 7, figure.Mid);
        c.Set(9, 5, figure.Hi);
        c.Dust(0, 0, 20, 34, r, 0.3f);
    }

    public static void DonationBox(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        InteriorMat dark = InteriorMat.From(wood.Dark);
        c.Part(5, 18, 6, 10, dark);
        c.Part(1, 26, 14, 4, dark);
        c.Part(0, 0, 16, 19, wood);
        c.Rect(4, 3, 8, 1, Hollow);
        c.Part(4, 7, 8, 5, InteriorPalette.Brass);
        c.Rect(6, 9, 4, 1, InteriorPalette.Hex(0x4a3a20));
        c.Knob(7, 14, InteriorPalette.Steel.Mid);
        c.Grime(0, 0, 16, 30, r, 0.08f, 0.06f);
        c.Dust(0, 0, 16, 30, r, 0.3f);
    }

    public static void HymnBoard(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        Color chalk = InteriorPalette.Hex(0xd8d0b8);
        c.Part(0, 0, 28, 20, wood);
        c.Rect(2, 2, 24, 16, InteriorPalette.Hex(0x1c1c20));
        for (int row = 0; row < 2; row++)
        {
            for (int i = 0; i < 4; i++)
            {
                Digit(c, 5 + (i * 5), 4 + (row * 7), chalk, r);
            }
        }

        c.Dots(2, 2, 24, 16, InteriorPalette.Hex(0x3a3a40), 10, r);
        c.Dust(0, 0, 28, 20, r, 0.3f);
    }

    public static void GunRack(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        InteriorMat stock = InteriorMat.From(InteriorPalette.Pick(r, [InteriorPalette.Hex(0x6a4630), InteriorPalette.Hex(0x4a3a30), InteriorPalette.Hex(0x7a5a38)]));
        c.Part(0, 0, 46, 58, wood);
        c.Rect(3, 3, 40, 51, Hollow);
        for (int i = 0; i < 5; i++)
        {
            if (r.Randf() < 0.3f)
            {
                continue;
            }

            int x = 5 + (i * 8);
            c.Rect(x + 1, 5, 2, 32, InteriorPalette.DarkSteel.Mid);
            c.Rect(x + 1, 5, 1, 32, InteriorPalette.DarkSteel.Light);
            c.Part(x, 37, 4, 7, InteriorPalette.DarkSteel);
            c.Part(x, 44, 4, 10, stock);
        }

        c.Part(3, 14, 40, 3, wood);
        c.Part(3, 33, 40, 3, wood);
        c.Rect(3, 3, 40, 51, InteriorPalette.Glass.Light.WithAlpha(0.1f));
        c.Line(8, 52, 20, 6, InteriorPalette.Hex(0xe8f0f0).WithAlpha(0.14f));
        c.Rect(3, 25, 40, 1, InteriorPalette.Steel.Dark);
        c.Part(20, 24, 5, 5, InteriorPalette.Brass);
        c.Rect(0, 55, 46, 3, wood.Deep);
        c.Grime(0, 0, 46, 58, r, 0.08f, 0.06f);
        c.Dust(0, 0, 46, 58, r, 0.3f);
    }

    public static void Cot(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat frame = InteriorPalette.DarkSteel;
        InteriorMat sheet = InteriorPalette.FabricMat(r);
        InteriorMat pillow = InteriorMat.From(Paper.Shadowed(0.1f));
        foreach (int x in new int[] { 6, 38 })
        {
            c.Line(x, 17, x + 9, 25, frame.Mid, 2);
            c.Line(x + 9, 17, x, 25, frame.Light, 2);
            c.Rect(x - 1, 26, 4, 2, InteriorPalette.Rubber.Mid);
            c.Rect(x + 8, 26, 4, 2, InteriorPalette.Rubber.Mid);
        }

        c.Part(0, 13, 54, 4, frame);
        c.Round(1, 8, 52, 6, InteriorMat.Hex(0x7a7a6a));
        c.Round(2, 4, 13, 6, pillow);
        c.Round(17, 5, 35, 8, sheet);
        c.Rect(19, 6, 31, 1, sheet.Hi);
        c.Rect(18, 11, 33, 1, sheet.Deep);
        c.Dots(0, 4, 54, 10, InteriorPalette.Stain, 5, r);
        c.Grime(0, 4, 54, 24, r, 0.1f, 0.07f);
        c.Dust(0, 0, 54, 28, r, 0.3f);
    }

    public static void HoldingBench(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat seat = r.Randf() < 0.5f ? InteriorPalette.DarkSteel : InteriorPalette.WoodMat(r);
        c.Part(4, 12, 4, 12, InteriorPalette.DarkSteel);
        c.Part(52, 12, 4, 12, InteriorPalette.DarkSteel);
        c.Rect(8, 18, 44, 2, InteriorPalette.DarkSteel.Dark);
        c.Part(2, 22, 8, 2, InteriorPalette.Steel);
        c.Part(50, 22, 8, 2, InteriorPalette.Steel);
        c.Part(0, 8, 60, 5, seat);
        c.Rect(1, 9, 58, 1, seat.Hi);
        c.Rect(30, 12, 2, 1, InteriorPalette.Steel.Dark);
        Ring(c, 28, 13, 6, 1f, InteriorPalette.Steel.Light);
        c.Dots(0, 8, 60, 5, seat.Deep, 8, r);
        c.Grime(0, 8, 60, 16, r, 0.1f, 0.07f);
        c.Dust(0, 0, 60, 24, r, 0.3f);
    }

    public static void WantedBoard(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        Color cork = InteriorPalette.Hex(0x8a6a44);
        c.Part(0, 0, 40, 32, wood);
        c.Rect(2, 2, 36, 28, cork);
        c.Dots(2, 2, 36, 28, cork.Shadowed(0.25f), 50, r);
        for (int i = 0; i < 3; i++)
        {
            int x = 4 + (i * 12);
            int y = 3 + r.RandiRange(0, 2);
            Color sheet = Paper.Mixed(InteriorPalette.Hex(0xb8a070), 0.3f);
            c.Rect(x, y, 10, 13, sheet);
            c.Rect(x + 9, y, 1, 13, sheet.Shadowed(0.2f));
            if (r.Randf() < 0.25f)
            {
                c.Rect(x + 2, y + 3, 6, 1, InteriorPalette.Hex(0x4a4650));
                c.Rect(x + 2, y + 6, 5, 1, InteriorPalette.Hex(0x4a4650));
            }
            else
            {
                c.Rect(x + 1, y + 1, 8, 2, InteriorPalette.Hex(0x8a2a2a));
                c.Rect(x + 1, y + 3, 8, 9, sheet.Shadowed(0.15f));
                c.Ellipse(x + 3, y + 4, 4, 5, InteriorPalette.Hex(0x8a7a6a));
                c.Rect(x + 2, y + 9, 6, 3, InteriorPalette.Hex(0x4a4a58));
            }

            c.Set(x + 4, y, InteriorPalette.Hex(0xb8483a));
        }

        c.Dust(0, 0, 40, 32, r, 0.3f);
    }

    public static void BookingCounter(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        InteriorMat dark = InteriorMat.From(wood.Dark);
        c.Part(1, 14, 78, 24, wood);
        for (int i = 0; i < 4; i++)
        {
            c.Part(5 + (i * 19), 18, 16, 16, dark);
        }

        c.Part(0, 36, 80, 4, InteriorPalette.DarkSteel);
        c.Part(0, 8, 80, 6, wood);
        c.Rect(1, 9, 78, 1, wood.Hi);
        c.Part(6, 3, 12, 5, InteriorPalette.Plastic);
        c.Rect(8, 4, 6, 2, InteriorPalette.Hex(0x14121a));
        c.Part(30, 0, 14, 8, InteriorPalette.Plastic);
        c.Rect(32, 1, 10, 5, InteriorPalette.Hex(0x14202a));
        c.Part(56, 4, 10, 4, InteriorMat.From(Paper));
        c.Rect(58, 5, 6, 1, InteriorPalette.Hex(0x6a6070));
        c.Part(68, 4, 8, 4, InteriorPalette.DarkSteel);
        c.Dots(0, 8, 80, 6, InteriorPalette.Stain, 6, r);
        c.Grime(0, 8, 80, 32, r, 0.08f, 0.06f);
        c.Dust(0, 0, 80, 40, r, 0.3f);
    }

    public static void DepositBoxes(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat steel = InteriorPalette.Steel;
        InteriorMat alt = InteriorMat.Hex(0x8a929c);
        c.Part(0, 0, 60, 52, InteriorPalette.DarkSteel);
        for (int row = 0; row < 4; row++)
        {
            for (int col = 0; col < 5; col++)
            {
                int x = 3 + (col * 11);
                int y = 3 + (row * 12);
                if (r.Randf() < 0.1f)
                {
                    c.Rect(x, y, 10, 11, InteriorPalette.Hex(0x100e14));
                    c.Part(x + 7, y, 3, 11, steel);
                    continue;
                }

                c.Part(x, y, 10, 11, (row + col) % 2 == 0 ? steel : alt);
                c.Rect(x + 2, y + 2, 6, 2, InteriorPalette.Brass.Mid);
                c.Rect(x + 4, y + 6, 2, 2, Hollow);
                c.Set(x + 4, y + 8, Hollow);
            }
        }

        c.Rect(0, 50, 60, 2, InteriorPalette.DarkSteel.Deep);
        c.Grime(0, 0, 60, 52, r, 0.1f, 0.07f);
        c.Dust(0, 0, 60, 52, r, 0.3f);
    }

    public static void CashCart(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat bin = InteriorMat.From(InteriorPalette.Pick(r, [InteriorPalette.Hex(0x4a5a70), InteriorPalette.Hex(0x5a5a4a), InteriorPalette.Hex(0x3a4a4a)]));
        InteriorMat cash = InteriorMat.Hex(0x6a8a5a);
        for (int i = 0; i < 3; i++)
        {
            int h = r.RandiRange(5, 9);
            int x = 8 + (i * 7);
            c.Part(x, 14 - h, 6, h, cash);
            c.Rect(x + 1, 16 - h, 4, 1, Paper);
        }

        c.Part(0, 2, 3, 26, InteriorPalette.Steel);
        c.Part(0, 0, 9, 3, InteriorPalette.Steel);
        c.Part(4, 27, 3, 3, InteriorPalette.Steel);
        c.Part(24, 27, 3, 3, InteriorPalette.Steel);
        c.Round(3, 12, 27, 13, bin);
        for (int x = 8; x < 28; x += 6)
        {
            c.Rect(x, 14, 1, 9, bin.Dark);
        }

        c.Part(13, 17, 5, 5, InteriorPalette.Brass);
        c.Part(2, 25, 27, 3, InteriorPalette.DarkSteel);
        c.Ellipse(2, 29, 5, 5, InteriorPalette.Rubber.Mid);
        c.Ellipse(23, 29, 5, 5, InteriorPalette.Rubber.Mid);
        c.Set(4, 31, InteriorPalette.Steel.Mid);
        c.Set(25, 31, InteriorPalette.Steel.Mid);
        c.Grime(0, 0, 30, 34, r, 0.08f, 0.06f);
        c.Dust(0, 0, 30, 34, r, 0.3f);
    }

    private static void Ring(PixelCanvas c, int x, int y, int size, float thickness, Color color)
    {
        float radius = size / 2f;
        for (int py = y; py < y + size; py++)
        {
            for (int px = x; px < x + size; px++)
            {
                float dx = px + 0.5f - (x + radius);
                float dy = py + 0.5f - (y + radius);
                float distance = MathF.Sqrt((dx * dx) + (dy * dy));
                if (distance <= radius && distance >= radius - thickness)
                {
                    c.Set(px, py, color);
                }
            }
        }
    }

    private static void Candle(PixelCanvas c, int x, int baseY, int height, RandomNumberGenerator r)
    {
        Color wax = InteriorPalette.Hex(0xd8d0b8);
        c.Rect(x, baseY - height, 2, height, wax);
        c.Rect(x + 1, baseY - height, 1, height, wax.Shadowed(0.3f));
        c.Set(x, baseY - height - 1, InteriorPalette.Hex(0x2a2430));
        if (r.Randf() < 0.2f)
        {
            // A long burnt wick; only a candle the room lights burns.
            c.Set(x, baseY - height - 2, InteriorPalette.Hex(0x2a2430));
        }

        if (r.Randf() < 0.4f)
        {
            c.Set(x, baseY - height + 2, wax.Shadowed(0.2f));
        }
    }

    private static void Digit(PixelCanvas c, int x, int y, Color color, RandomNumberGenerator r)
    {
        bool top = r.Randf() < 0.6f;
        bool middle = r.Randf() < 0.5f;
        bool bottom = r.Randf() < 0.6f;
        bool left = r.Randf() < 0.5f;
        bool right = r.Randf() < 0.7f || (!left && !top);
        if (top)
        {
            c.Rect(x, y, 3, 1, color);
        }

        if (middle)
        {
            c.Rect(x, y + 2, 3, 1, color);
        }

        if (bottom)
        {
            c.Rect(x, y + 4, 3, 1, color);
        }

        if (left)
        {
            c.Rect(x, y, 1, 5, color);
        }

        if (right)
        {
            c.Rect(x + 2, y, 1, 5, color);
        }
    }
}
