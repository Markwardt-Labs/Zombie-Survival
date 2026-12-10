namespace Markwardt.ZombieSurvival;

/// <summary>Painters for the institution, utility and lived-in pieces added by the variety pass: exam tables, wheelchairs, confessionals, paint cans, generators, cots, barricaded windows, overturned chairs, toys and footprints.</summary>
internal static class VarietyDecorPlace
{
    /// <summary>The painter of every prop in this class by prop id.</summary>
    public static readonly Dictionary<string, Action<PixelCanvas, RandomNumberGenerator>> Painters = new()
    {
        ["clinic_table"] = ExamTable,
        ["chair_mobile"] = Wheelchair,
        ["anatomy_poster"] = AnatomyPoster,
        ["globe_stand"] = GlobeStand,
        ["teacher_desk"] = TeacherDesk,
        ["votive_stand"] = CandleStand,
        ["confessional"] = Confessional,
        ["kneeling_bench"] = PrayerKneeler,
        ["paint_stack"] = PaintCans,
        ["step_ladder"] = StepLadder,
        ["indoor_generator"] = IndoorGenerator,
        ["pegboard"] = Pegboard,
        ["linen_cart"] = LaundryCart,
        ["press_board"] = IroningBoard,
        ["folding_cot"] = Cot,
        ["water_jugs"] = WaterJugs,
        ["barricaded_window"] = BarricadedWindow,
        ["toppled_chair"] = OverturnedChair,
        ["scattered_toys"] = ScatteredToys,
        ["bloody_footprints"] = BloodyFootprints,
        ["tipped_shelf"] = TippedShelf,
        ["camp_stove"] = CampStove,
    };

    public static void ExamTable(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(4, 22, 6, 10, InteriorPalette.Steel);
        c.Part(44, 22, 6, 10, InteriorPalette.Steel);
        c.Rect(10, 26, 34, 2, InteriorPalette.Steel.Dark);
        c.Part(0, 12, 54, 12, InteriorMat.From(InteriorPalette.Hex(0x4a7a8a)));
        c.Rect(2, 14, 50, 2, InteriorPalette.Hex(0x6a9aa8));
        c.Part(0, 8, 16, 6, InteriorMat.From(InteriorPalette.Hex(0x4a7a8a)));
        c.Rect(18, 4, 34, 9, InteriorPalette.Hex(0xe4e4dc));
        c.Rect(18, 4, 34, 1, InteriorPalette.Hex(0xf4f4ec));
        c.Rect(46, 6, 5, 2, InteriorPalette.Hex(0xc8c8c0));
        c.Grime(0, 0, 54, 32, r, 0.08f, 0.06f);
    }

    public static void Wheelchair(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Ellipse(2, 12, 18, 20, InteriorPalette.Rubber.Dark);
        c.Ellipse(4, 14, 14, 16, InteriorPalette.Steel.Dark);
        c.Ellipse(7, 17, 8, 10, InteriorPalette.Steel.Mid);
        c.Part(8, 16, 14, 4, InteriorMat.From(InteriorPalette.Hex(0x3a4a6a)));
        c.Part(8, 2, 4, 16, InteriorMat.From(InteriorPalette.Hex(0x3a4a6a)));
        c.Part(10, 16, 14, 3, InteriorPalette.DarkSteel);
        c.Rect(20, 19, 2, 10, InteriorPalette.Steel.Mid);
        c.Part(18, 28, 8, 3, InteriorPalette.DarkSteel);
        c.Ellipse(20, 28, 5, 5, InteriorPalette.Rubber.Dark);
        c.Rect(5, 0, 8, 2, InteriorPalette.Rubber.Mid);
    }

    public static void AnatomyPoster(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(0, 0, 18, 44, InteriorMat.From(InteriorPalette.Hex(0xd8d4bc)));
        c.Ellipse(6, 4, 6, 7, InteriorPalette.Hex(0xc8b4a0));
        c.Rect(7, 11, 4, 14, InteriorPalette.Hex(0xc8a090));
        c.Rect(3, 12, 4, 10, InteriorPalette.Hex(0xc8a090));
        c.Rect(11, 12, 4, 10, InteriorPalette.Hex(0xc8a090));
        c.Rect(7, 25, 2, 14, InteriorPalette.Hex(0xb89080));
        c.Rect(9, 25, 2, 14, InteriorPalette.Hex(0xb89080));
        c.Rect(8, 14, 2, 3, InteriorPalette.Hex(0xa83a34));
        for (int i = 0; i < 4; i++)
        {
            c.Rect(2, 30 + (i * 3), 5, 1, InteriorPalette.Hex(0x4a4a50));
        }
    }

    public static void GlobeStand(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(4, 28, 14, 6, wood);
        c.Rect(10, 20, 2, 9, wood.Dark);
        c.Ellipse(3, 2, 16, 18, InteriorPalette.Hex(0x4a78a0));
        c.Ellipse(5, 5, 6, 5, InteriorPalette.Hex(0x6a9a58));
        c.Ellipse(11, 9, 5, 6, InteriorPalette.Hex(0x8a9a58));
        c.Rect(6, 4, 3, 1, InteriorPalette.Hex(0xa8c4d8));
        c.Line(2, 4, 3, 19, InteriorPalette.Brass.Mid, 1);
        c.Dust(0, 0, 22, 34, r, 0.25f);
    }

    public static void TeacherDesk(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(0, 12, 56, 24, wood);
        c.Rect(3, 17, 22, 16, wood.Dark);
        c.Rect(40, 16, 13, 18, wood.Dark);
        c.Part(0, 8, 56, 6, InteriorMat.From(wood.Mid.Highlighted(0.05f)));
        c.Part(8, 2, 10, 7, InteriorPalette.Plastic);
        c.Part(30, 3, 12, 5, InteriorMat.From(InteriorPalette.Hex(0xb8483a)));
        c.Rect(45, 4, 8, 4, InteriorPalette.Hex(0xe0d8c0));
        c.Rect(46, 5, 5, 1, InteriorPalette.Hex(0x4a4a50));
        c.Knob(44, 22, InteriorPalette.Brass.Mid);
        c.Dust(0, 0, 56, 36, r, 0.3f);
    }

    public static void CandleStand(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat iron = InteriorPalette.DarkSteel;
        c.Part(2, 44, 10, 6, iron);
        c.Rect(6, 14, 2, 31, iron.Mid);
        c.Part(1, 12, 12, 3, iron);
        for (int i = 0; i < 3; i++)
        {
            int x = 2 + (i * 4);
            c.Rect(x, 5 + (i % 2 * 2), 3, 8 - (i % 2 * 2), InteriorPalette.Hex(0xe0d8c0));
            c.Rect(x, 5 + (i % 2 * 2), 1, 8 - (i % 2 * 2), InteriorPalette.Hex(0xf0e8d4));
            c.Set(x + 1, 4 + (i % 2 * 2), InteriorPalette.Hex(0x2a2220));
        }

        c.Rect(4, 25, 6, 1, iron.Dark);
    }

    public static void Confessional(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorMat.Hex(0x4a3226);
        c.Part(0, 6, 40, 66, wood);
        c.Part(0, 0, 40, 8, InteriorMat.Hex(0x5a3a2a));
        c.Part(14, 0, 12, 10, InteriorMat.Hex(0x5a3a2a));
        c.Rect(4, 14, 10, 56, wood.Dark);
        c.Rect(26, 14, 10, 56, wood.Dark);
        c.Rect(15, 18, 10, 52, InteriorPalette.Hex(0x5a2a30));
        for (int x = 15; x < 25; x += 3)
        {
            c.Rect(x, 18, 1, 52, InteriorPalette.Hex(0x7a3a40));
        }

        c.Rect(5, 22, 8, 8, InteriorPalette.Hex(0x1a1410));
        for (int y = 22; y < 30; y += 2)
        {
            c.Rect(5, y, 8, 1, wood.Mid);
        }

        c.Knob(32, 40, InteriorPalette.Brass.Mid);
        c.Dust(0, 0, 40, 72, r, 0.25f);
    }

    public static void PrayerKneeler(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorMat.Hex(0x5a3a2a);
        c.Part(0, 4, 6, 16, wood);
        c.Part(22, 4, 6, 16, wood);
        c.Part(2, 12, 24, 5, InteriorMat.From(InteriorPalette.Hex(0x7a2a34)));
        c.Part(0, 2, 28, 4, wood);
        c.Rect(4, 14, 20, 1, InteriorPalette.Hex(0x9a4a50));
    }

    public static void PaintCans(PixelCanvas c, RandomNumberGenerator r)
    {
        for (int i = 0; i < 4; i++)
        {
            int x = 1 + ((i % 2) * 13) + (i / 2 * 3);
            int y = i < 2 ? 12 : 2;
            if (i >= 2)
            {
                x = 5 + ((i - 2) * 12);
            }

            Color label = InteriorPalette.Pick(r, InteriorPalette.LabelColors);
            c.Part(x, y, 12, 11, InteriorPalette.Steel);
            c.Rect(x + 1, y + 3, 10, 5, label);
            c.Rect(x + 1, y + 3, 10, 1, label.Highlighted(0.3f));
            c.Rect(x + 3, y + 5, 6, 1, label.Highlighted(0.55f));
            c.Rect(x + 4, y - 1, 5, 1, InteriorPalette.Steel.Hi);
        }

        c.Rect(18, 18, 8, 4, InteriorPalette.Hex(0xc87a38));
        c.Dust(0, 0, 30, 24, r, 0.2f);
    }

    public static void StepLadder(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat alu = InteriorPalette.Steel;
        c.Part(2, 2, 3, 50, alu);
        c.Part(15, 2, 3, 50, alu);
        for (int i = 0; i < 5; i++)
        {
            c.Part(3, 8 + (i * 10), 14, 3, InteriorPalette.DarkSteel);
        }

        c.Part(2, 0, 16, 4, InteriorPalette.Plastic);
        c.Rect(6, 1, 8, 1, InteriorPalette.Hex(0xc87a38));
    }

    public static void IndoorGenerator(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat body = InteriorMat.From(InteriorPalette.Pick(r, [InteriorPalette.Hex(0xa83a30), InteriorPalette.Hex(0xb89a30), InteriorPalette.Hex(0x4a6a58)]));
        c.Part(0, 8, 34, 20, body);
        c.Part(3, 2, 14, 8, InteriorPalette.DarkSteel);
        c.Rect(5, 4, 5, 2, InteriorPalette.Steel.Mid);
        for (int i = 0; i < 4; i++)
        {
            c.Rect(4, 13 + (i * 3), 14, 1, body.Deep);
        }

        c.Part(21, 11, 10, 9, InteriorPalette.Plastic);
        c.Rect(23, 13, 3, 3, InteriorPalette.Hex(0xc8a028));
        c.Rect(27, 13, 3, 3, InteriorPalette.Hex(0x4a7a4a));
        c.Rect(26, 2, 2, 7, InteriorPalette.Steel.Mid);
        c.Grime(0, 0, 34, 28, r, 0.14f, 0.1f);
    }

    public static void Pegboard(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(0, 0, 44, 30, InteriorMat.From(InteriorPalette.Hex(0x9a7a52)));
        for (int y = 4; y < 28; y += 4)
        {
            for (int x = 3; x < 42; x += 4)
            {
                c.Set(x, y, InteriorPalette.Hex(0x5a4228));
            }
        }

        c.Part(4, 5, 4, 14, InteriorPalette.Steel);
        c.Rect(5, 15, 2, 6, InteriorPalette.Hex(0xa83a34));
        c.Part(12, 6, 10, 4, InteriorPalette.DarkSteel);
        c.Rect(12, 8, 4, 8, InteriorPalette.Hex(0x7a5a38));
        c.Rect(26, 5, 2, 16, InteriorPalette.Steel.Mid);
        c.Rect(24, 5, 6, 3, InteriorPalette.Steel.Mid);
        c.Part(32, 6, 8, 6, InteriorMat.Hex(0xc8a028));
        c.Line(34, 14, 38, 24, InteriorPalette.Hex(0x3a3a40), 1);
    }

    public static void LaundryCart(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(2, 4, 30, 20, InteriorPalette.Steel);
        for (int x = 5; x < 30; x += 4)
        {
            c.Rect(x, 6, 1, 16, InteriorPalette.Steel.Dark);
        }

        Color cloth = InteriorPalette.Pick(r, [InteriorPalette.Hex(0xe0dcd0), InteriorPalette.Hex(0x7a9ac0), InteriorPalette.Hex(0xc87a7a)]);
        c.Ellipse(4, 1, 12, 7, cloth);
        c.Ellipse(16, 0, 12, 8, cloth.Shadowed(0.15f));
        c.Rect(2, 23, 30, 2, InteriorPalette.DarkSteel.Mid);
        c.Ellipse(3, 25, 7, 7, InteriorPalette.Rubber.Dark);
        c.Ellipse(24, 25, 7, 7, InteriorPalette.Rubber.Dark);
        c.Rect(6, 27, 2, 2, InteriorPalette.Steel.Mid);
        c.Rect(27, 27, 2, 2, InteriorPalette.Steel.Mid);
    }

    public static void IroningBoard(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Polygon([new(2, 6), new(40, 6), new(46, 10), new(40, 14), new(2, 14)], InteriorPalette.Hex(0x6a7a98));
        c.Rect(3, 6, 36, 1, InteriorPalette.Hex(0x8a9ab8));
        c.Rect(3, 13, 36, 1, InteriorPalette.Hex(0x4a5a78));
        c.Line(12, 14, 22, 32, InteriorPalette.DarkSteel.Mid, 2);
        c.Line(30, 14, 20, 32, InteriorPalette.DarkSteel.Mid, 2);
        c.Rect(14, 30, 12, 2, InteriorPalette.DarkSteel.Dark);
        c.Part(6, 1, 12, 6, InteriorPalette.Plastic);
        c.Rect(7, 2, 10, 1, InteriorPalette.Steel.Hi);
        c.Rect(27, 5, 9, 1, InteriorPalette.Hex(0xc8c0a8));
    }

    public static void Cot(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Line(4, 14, 10, 24, InteriorPalette.DarkSteel.Mid, 2);
        c.Line(10, 14, 4, 24, InteriorPalette.DarkSteel.Mid, 2);
        c.Line(46, 14, 52, 24, InteriorPalette.DarkSteel.Mid, 2);
        c.Line(52, 14, 46, 24, InteriorPalette.DarkSteel.Mid, 2);
        c.Part(0, 8, 56, 8, InteriorMat.From(InteriorPalette.Hex(0x6a7a5a)));
        c.Rect(2, 10, 52, 2, InteriorPalette.Hex(0x8a9a78));
        c.Part(2, 3, 14, 7, InteriorMat.From(InteriorPalette.Hex(0xd0cab8)));
        Color blanket = InteriorPalette.Pick(r, [InteriorPalette.Hex(0x8a4a3a), InteriorPalette.Hex(0x4a5a7a), InteriorPalette.Hex(0x7a7a58)]);
        c.Part(18, 4, 36, 8, InteriorMat.From(blanket));
        c.Rect(20, 6, 32, 1, blanket.Highlighted(0.2f));
    }

    public static void WaterJugs(PixelCanvas c, RandomNumberGenerator r)
    {
        for (int i = 0; i < 3; i++)
        {
            int x = i * 9;
            int y = i == 1 ? 3 : 8;
            c.Part(x, y + 5, 10, 20 - (y - 3) + 0, InteriorMat.From(InteriorPalette.Hex(0x8ab4cc)));
            c.Rect(x + 1, y + 3, 8, 3, InteriorPalette.Hex(0x8ab4cc));
            c.Rect(x + 3, y, 4, 4, InteriorPalette.Hex(0x3a6a98));
            c.Rect(x + 2, y + 10, 6, 5, InteriorPalette.Hex(0xe0e0d8));
            c.Rect(x + 2, y + 6, 1, 8, InteriorPalette.Hex(0xc4dce8));
        }

        c.Dust(0, 0, 28, 28, r, 0.2f);
    }

    public static void BarricadedWindow(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(0, 0, 34, 40, InteriorMat.From(InteriorPalette.Hex(0x4a3a30)));
        c.Rect(3, 3, 28, 34, InteriorPalette.Hex(0x181c22));
        for (int i = 0; i < 4; i++)
        {
            int y = 3 + (i * 9) + r.RandiRange(0, 2);
            int x = Math.Max(0, r.RandiRange(-2, 3));
            InteriorMat plank = InteriorMat.From(InteriorPalette.Pick(r, [InteriorPalette.Hex(0x8a7050), InteriorPalette.Hex(0x7a6448), InteriorPalette.Hex(0x9a8058)]));
            c.Part(x, y, 34 - x - r.RandiRange(0, 3), 7, plank);
            c.Set(x + 3, y + 3, InteriorPalette.Hex(0x2a2a2e));
            c.Set(30 - x, y + 3, InteriorPalette.Hex(0x2a2a2e));
        }

        c.Dust(0, 0, 34, 40, r, 0.25f);
    }

    public static void OverturnedChair(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(2, 12, 18, 6, wood);
        c.Part(0, 4, 4, 14, wood);
        c.Part(4, 2, 3, 12, wood);
        c.Part(18, 12, 3, 8, wood);
        c.Part(8, 17, 3, 5, wood);
        c.Part(22, 6, 3, 14, wood);
        c.Rect(7, 14, 10, 1, wood.Light);
    }

    public static void ScatteredToys(PixelCanvas c, RandomNumberGenerator r)
    {
        for (int i = 0; i < 5; i++)
        {
            int x = 1 + (i * 5) + r.RandiRange(0, 2);
            int y = r.RandiRange(1, 6);
            Color toy = InteriorPalette.Pick(r, InteriorPalette.LabelColors);
            if (i % 2 == 0)
            {
                c.Rect(x, y, 5, 5, toy);
                c.Rect(x, y, 5, 1, toy.Highlighted(0.3f));
                c.Rect(x, y + 4, 5, 1, toy.Shadowed(0.35f));
            }
            else
            {
                c.Ellipse(x, y, 5, 5, toy);
                c.Set(x + 1, y + 1, toy.Highlighted(0.5f));
            }
        }
    }

    public static void BloodyFootprints(PixelCanvas c, RandomNumberGenerator r)
    {
        for (int i = 0; i < 6; i++)
        {
            int x = 2 + (i * 6);
            int y = 1 + (i % 2 * 4);
            Color blood = InteriorPalette.Blood.WithAlpha(0.85f - (i * 0.1f));
            c.Rect(x, y, 3, 3, blood);
            c.Rect(x + 1, y + 3, 2, 2, blood);
            c.Set(x, y - 1, blood);
        }
    }

    public static void TippedShelf(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat steel = InteriorPalette.DarkSteel;
        c.Part(0, 4, 52, 16, steel);
        for (int i = 0; i < 3; i++)
        {
            c.Rect(2 + (i * 17), 6, 16, 12, InteriorPalette.Hex(0x22222a));
        }

        c.Part(0, 0, 3, 8, steel);
        c.Part(49, 2, 3, 16, steel);
        for (int i = 0; i < 7; i++)
        {
            Color goods = InteriorPalette.Pick(r, InteriorPalette.LabelColors);
            c.Rect(r.RandiRange(2, 48), r.RandiRange(14, 19), 4, 3, goods);
        }

        c.Dust(0, 0, 52, 22, r, 0.25f);
    }

    public static void CampStove(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(2, 10, 20, 10, InteriorPalette.Steel);
        c.Rect(5, 8, 14, 2, InteriorPalette.DarkSteel.Mid);
        c.Rect(7, 6, 10, 3, InteriorPalette.DarkSteel.Dark);
        c.Part(6, 0, 12, 7, InteriorMat.Hex(0xa0a0a8));
        c.Rect(7, 1, 8, 1, InteriorPalette.Steel.Hi);
        c.Part(14, 12, 6, 6, InteriorPalette.Brass);
        c.Knob(5, 13, InteriorPalette.Hex(0xb83a34));
        c.Grime(0, 0, 24, 20, r, 0.12f, 0.1f);
    }
}
