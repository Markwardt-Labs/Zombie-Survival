namespace Markwardt.ZombieSurvival;

/// <summary>Painters for the interior props of the third round: theater seats and curtain, safe deposit boxes and a cash cart, a tall pallet rack, a restaurant kitchen line, an interrogation table, an evidence shelf, bar stools and a study table.</summary>
internal static class ThirdDecor
{
    /// <summary>The painter of every prop in this class by prop id.</summary>
    public static readonly Dictionary<string, Action<PixelCanvas, RandomNumberGenerator>> Painters = new()
    {
        ["theater_seats"] = TheaterSeats,
        ["stage_curtain"] = StageCurtain,
        ["vault_boxes"] = VaultBoxes,
        ["vault_trolley"] = VaultTrolley,
        ["pallet_rack_tall"] = PalletRack,
        ["kitchen_line"] = KitchenLine,
        ["interrogation_table"] = InterrogationTable,
        ["evidence_shelf"] = EvidenceShelf,
        ["bar_stools"] = BarStools,
        ["study_table"] = StudyTable,
    };

    public static void TheaterSeats(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat velvet = InteriorMat.Hex(new[] { 0x7a2a34, 0x2e4a6a, 0x5a2a6a }[r.RandiRange(0, 2)]);
        c.Part(2, 28, 68, 4, InteriorPalette.DarkSteel);
        for (int i = 0; i < 4; i++)
        {
            int x = 2 + (i * 17);
            c.Round(x, 2, 15, 18, velvet);
            c.Round(x, 18, 15, 10, velvet);
            c.Rect(x + 6, 12, 3, 8, velvet.Deep);
            c.Rect(x + 2, 27, 2, 5, InteriorPalette.DarkSteel.Mid);
            c.Rect(x + 11, 27, 2, 5, InteriorPalette.DarkSteel.Mid);
        }

        c.Dust(0, 0, 72, 34, r, 0.25f);
    }

    public static void StageCurtain(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat cloth = InteriorMat.Hex(0x8a2a34);
        c.Part(0, 0, 70, 6, InteriorPalette.Brass);
        c.Part(0, 5, 24, 59, cloth);
        c.Part(46, 5, 24, 59, cloth);
        for (int x = 4; x < 24; x += 5)
        {
            c.Rect(x, 8, 1, 54, cloth.Deep);
            c.Rect(x + 46, 8, 1, 54, cloth.Deep);
        }

        c.Rect(26, 8, 18, 56, InteriorPalette.Hex(0x2a2430));
        c.Rect(26, 8, 18, 2, InteriorPalette.Hex(0x3a3440));
        c.Dust(0, 0, 70, 64, r, 0.3f);
    }

    public static void VaultBoxes(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(0, 0, 64, 46, InteriorPalette.DarkSteel);
        for (int row = 0; row < 4; row++)
        {
            for (int col = 0; col < 7; col++)
            {
                int x = 3 + (col * 8);
                int y = 3 + (row * 10);
                c.Part(x, y, 7, 9, InteriorPalette.Steel);
                c.Set(x + 3, y + 4, InteriorPalette.Brass.Light);
                if (r.Randf() < 0.12f)
                {
                    c.Rect(x + 1, y + 1, 5, 7, InteriorPalette.Plastic.Deep);
                }
            }
        }

        c.Dust(0, 0, 64, 46, r, 0.2f);
    }

    public static void VaultTrolley(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(2, 12, 32, 12, InteriorPalette.Steel);
        c.Rect(2, 10, 2, 8, InteriorPalette.DarkSteel.Mid);
        c.Rect(32, 10, 2, 8, InteriorPalette.DarkSteel.Mid);
        c.Line(2, 3, 2, 10, InteriorPalette.DarkSteel.Mid, 1);
        c.Line(2, 3, 8, 3, InteriorPalette.DarkSteel.Mid, 1);
        for (int i = 0; i < 4; i++)
        {
            c.Part(5 + (i * 7), 6, 6, 6, InteriorMat.Hex(new[] { 0x6a8a58, 0x7a9a68, 0x5a7a4a, 0x8aa070 }[(i + r.RandiRange(0, 3)) % 4]));
        }

        c.Rect(7, 24, 2, 3, InteriorPalette.DarkSteel.Mid);
        c.Rect(28, 24, 2, 3, InteriorPalette.DarkSteel.Mid);
        c.Ellipse(5, 26, 6, 6, InteriorPalette.Rubber.Mid);
        c.Ellipse(26, 26, 6, 6, InteriorPalette.Rubber.Mid);
        c.Dust(0, 0, 36, 32, r, 0.25f);
    }

    public static void PalletRack(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat orange = InteriorMat.Hex(0xc0702e);
        InteriorMat blue = InteriorMat.Hex(0x2e4a82);
        c.Rect(2, 2, 3, 60, blue.Mid);
        c.Rect(63, 2, 3, 60, blue.Mid);
        for (int row = 0; row < 3; row++)
        {
            int y = 18 + (row * 17);
            c.Rect(2, y, 64, 3, orange.Mid);
            c.Rect(2, y, 64, 1, orange.Light);
            int x = 7;
            while (x < 58)
            {
                int w = r.RandiRange(10, 18);
                int h = r.RandiRange(8, 14);
                c.Part(x, y - h, Math.Min(w, 61 - x), h, r.Randf() < 0.3f ? InteriorPalette.Plastic : InteriorPalette.Cardboard);
                x += w + 3;
            }
        }

        c.Rect(2, 58, 3, 4, blue.Deep);
        c.Rect(63, 58, 3, 4, blue.Deep);
        c.Dust(0, 0, 68, 62, r, 0.3f);
    }

    public static void KitchenLine(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(0, 18, 78, 28, InteriorPalette.Steel);
        c.Rect(0, 18, 78, 3, InteriorPalette.Enamel.Light);
        c.Part(4, 4, 28, 14, InteriorPalette.DarkSteel);
        c.Rect(7, 8, 22, 7, InteriorPalette.Plastic.Deep);
        for (int i = 0; i < 4; i++)
        {
            c.Rect(40 + (i * 9), 14, 7, 4, InteriorPalette.Rubber.Mid);
            c.Rect(42 + (i * 9), 10, 3, 4, InteriorPalette.Steel.Light);
        }

        for (int i = 0; i < 5; i++)
        {
            c.Rect(6 + (i * 15), 26, 12, 16, InteriorPalette.DarkSteel.Mid);
            c.Rect(10 + (i * 15), 32, 4, 1, InteriorPalette.Steel.Light);
        }

        c.Rect(18, 13, 6, 2, InteriorPalette.Hex(0xc05030));
        c.Dust(0, 0, 78, 46, r, 0.25f);
    }

    public static void InterrogationTable(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(2, 8, 46, 8, InteriorPalette.DarkSteel);
        c.Rect(4, 15, 3, 14, InteriorPalette.DarkSteel.Dark);
        c.Rect(43, 15, 3, 14, InteriorPalette.DarkSteel.Dark);
        c.Part(18, 3, 8, 5, InteriorPalette.Brass);
        c.Rect(36, 5, 8, 3, InteriorPalette.Hex(0xd8d0b8));
        c.Dust(0, 0, 50, 30, r, 0.3f);
    }

    public static void EvidenceShelf(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(0, 0, 54, 52, InteriorPalette.DarkSteel);
        for (int row = 0; row < 3; row++)
        {
            int y = 4 + (row * 16);
            c.Rect(3, y + 12, 48, 2, InteriorPalette.Steel.Mid);
            for (int x = 4; x < 48; x += 8)
            {
                if (r.Randf() < 0.75f)
                {
                    c.Part(x, y + 3, 7, 9, InteriorPalette.Cardboard);
                    c.Rect(x + 1, y + 5, 4, 2, InteriorPalette.Hex(0xe8e4d8));
                }
            }
        }

        c.Dust(0, 0, 54, 52, r, 0.25f);
    }

    public static void BarStools(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat seat = InteriorMat.Hex(new[] { 0x8a2a2a, 0x2a4a6a, 0x4a5a3a }[r.RandiRange(0, 2)]);
        for (int i = 0; i < 3; i++)
        {
            int x = 3 + (i * 17) + r.RandiRange(-1, 1);
            c.Round(x, 2, 12, 6, seat);
            c.Rect(x + 5, 8, 2, 16, InteriorPalette.DarkSteel.Mid);
            c.Rect(x + 1, 24, 10, 2, InteriorPalette.DarkSteel.Dark);
            c.Rect(x + 2, 26, 8, 3, InteriorPalette.DarkSteel.Mid);
        }

        c.Dust(0, 0, 54, 30, r, 0.2f);
    }

    public static void StudyTable(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(2, 10, 62, 8, wood);
        c.Rect(4, 17, 4, 16, wood.Dark);
        c.Rect(58, 17, 4, 16, wood.Dark);
        c.Part(8, 4, 10, 6, InteriorPalette.Glass);
        c.Part(24, 6, 12, 4, InteriorMat.From(InteriorPalette.BookColors[r.RandiRange(0, InteriorPalette.BookColors.Length - 1)]));
        c.Part(44, 3, 9, 7, InteriorMat.Hex(0xd8d0b8));
        c.Dust(0, 0, 66, 34, r, 0.25f);
    }
}
