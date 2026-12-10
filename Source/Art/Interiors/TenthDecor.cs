namespace Markwardt.ZombieSurvival;

/// <summary>Painters for the room pieces of round ten: hospital, school, office, apartment, warehouse, church and bar props that make those rooms less alike.</summary>
internal static class TenthDecor
{
    /// <summary>The painter of every prop in this class by prop id.</summary>
    public static readonly Dictionary<string, Action<PixelCanvas, RandomNumberGenerator>> Painters = new()
    {
        ["crutch_rack"] = CrutchRack,
        ["sanitizer_station"] = SanitizerStation,
        ["lost_and_found_bin"] = LostAndFoundBin,
        ["art_drying_rack"] = ArtDryingRack,
        ["periodic_chart"] = PeriodicChart,
        ["sticky_note_wall"] = StickyNoteWall,
        ["fax_table"] = FaxTable,
        ["mailbox_bank"] = MailboxBank,
        ["intercom_panel"] = IntercomPanel,
        ["wrap_roll_stand"] = WrapRollStand,
        ["manifest_board"] = ManifestBoard,
        ["hymnal_cart"] = HymnalCart,
        ["stained_glass_wall"] = StainedGlassWall,
        ["shuffleboard_table"] = ShuffleboardTable,
        ["tap_list_board"] = TapListBoard,
    };

    private static Color Hex(int rgb)
        => InteriorPalette.Hex(rgb);

    private static Color Pick(RandomNumberGenerator r, params int[] colors)
        => Hex(colors[(int)(r.Randi() % (uint)colors.Length)]);

    public static void CrutchRack(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat steel = InteriorPalette.Steel;
        c.Part(3, 38, 20, 4, InteriorPalette.DarkSteel);
        c.Rect(6, 28, 14, 2, steel.Dark);
        for (int i = 0; i < 3; i++)
        {
            int top = 4 + (i * 2);
            int x = 5 + (i * 6);
            c.Line(x, top + 2, x + 5 - i, 38, i == 1 ? steel.Light : steel.Mid, 1);
            c.Line(x + 1, top + 2, x + 6 - i, 38, steel.Dark, 1);
            c.Rect(x - 2, top, 6, 2, i == 1 ? Hex(0x2a4a8a) : InteriorPalette.Rubber.Mid);
            c.Rect(x + 2 - i, 22, 3, 3, steel.Hi);
        }

        c.Dust(0, 0, 26, 44, r, 0.2f);
    }

    public static void SanitizerStation(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(1, 0, 12, 22, InteriorMat.Hex(0xe0e2de));
        c.Rect(3, 3, 8, 8, Hex(0x7ab0c8));
        c.Rect(4, 4, 6, 1, Hex(0xd8f0f8));
        c.Rect(5, 13, 4, 3, InteriorPalette.Steel.Mid);
        c.Rect(6, 16, 2, 4, InteriorPalette.Steel.Dark);
        c.Rect(2, 21, 10, 2, Hex(0xb8bcb8));
        c.Rect(3, 23, 1, 1, Hex(0x7ab0c8));
    }

    public static void LostAndFoundBin(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat bin = InteriorMat.From(Pick(r, 0x3a5a98, 0x2a6a4a, 0x8a3a2a));
        c.Part(1, 10, 28, 16, bin);
        c.Rect(3, 12, 24, 1, bin.Hi);
        Color jacket = Pick(r, 0xc8a030, 0x3a6a8a, 0xa83a3a);
        c.Polygon([new(5, 11), new(10, 3), new(15, 11)], jacket);
        c.Rect(17, 5, 8, 6, Pick(r, 0x6a3a7a, 0xd8d4c4, 0x4a7a3a));
        c.Rect(20, 2, 2, 4, Hex(0xd8d4c4));
        c.Rect(5, 16, 20, 5, Hex(0xe8e0c0));
        c.Rect(8, 18, 14, 1, Hex(0x2a2a30));
        c.Dust(0, 0, 30, 26, r, 0.25f);
    }

    public static void ArtDryingRack(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Rect(2, 4, 3, 40, wood.Dark);
        c.Rect(35, 4, 3, 40, wood.Dark);
        for (int shelf = 0; shelf < 3; shelf++)
        {
            int y = 10 + (shelf * 12);
            c.Rect(2, y + 9, 36, 2, wood.Mid);
            for (int i = 0; i < 3; i++)
            {
                c.Rect(6 + (i * 10), y, 8, 9, Pick(r, 0xe8e0c0, 0xf0f0e8, 0xd8e0e8));
                c.Rect(7 + (i * 10), y + 1 + (i % 2), 6, 3, Pick(r, 0xc83a3a, 0x3a6ac8, 0xe8c030, 0x4aa04a));
                c.Rect(8 + (i * 10), y + 5, 3, 2, Pick(r, 0x6a3a7a, 0x2a7a7a, 0xc86a2a));
            }
        }

        c.Rect(2, 2, 36, 3, wood.Light);
        c.Dust(0, 0, 40, 46, r, 0.2f);
    }

    public static void PeriodicChart(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(0, 0, 36, 26, InteriorMat.Hex(0xd8d4c0));
        for (int row = 0; row < 4; row++)
        {
            for (int col = 0; col < 8; col++)
            {
                if ((row == 0 && col is > 0 and < 7) || (row == 1 && col is > 1 and < 6))
                {
                    continue;
                }

                c.Rect(3 + (col * 4), 3 + (row * 4), 3, 3, Pick(r, 0xc86a5a, 0x6a9ac8, 0x8ac86a, 0xe8c85a, 0xb88ad8));
            }
        }

        c.Rect(5, 20, 26, 2, Hex(0x8a8a80));
        c.Rect(3, 0, 30, 1, Hex(0x6a4a2a));
    }

    public static void StickyNoteWall(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(0, 0, 40, 30, InteriorMat.Hex(0x8a6a44));
        c.Rect(2, 2, 36, 26, Hex(0xb8956a));
        for (int i = 0; i < 12; i++)
        {
            int x = 3 + ((i % 6) * 6);
            int y = 3 + ((i / 6) * 12) + (int)(r.Randi() % 3);
            c.Rect(x, y, 5, 5, Pick(r, 0xf0e060, 0xf08aa0, 0x7ad0f0, 0xa0e070));
            c.Rect(x + 1, y + 2, 3, 1, Hex(0x5a5a50));
        }

        c.Line(5, 22, 33, 20, Hex(0xb83a34), 1);
    }

    public static void FaxTable(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(0, 16, 34, 18, wood);
        c.Rect(2, 18, 30, 1, wood.Hi);
        c.Part(3, 6, 18, 12, InteriorMat.Hex(0xd0cec4));
        c.Rect(5, 8, 10, 3, Hex(0x2a3a3a));
        c.Rect(16, 8, 3, 6, Hex(0x5a5a60));
        c.Rect(6, 2, 12, 5, Hex(0xf0f0e8));
        c.Rect(7, 4, 8, 1, Hex(0x8a8a90));
        c.Part(23, 11, 8, 6, InteriorMat.Hex(0x2a2a30));
        c.Rect(24, 9, 6, 2, Hex(0x2a2a30));
        c.Rect(26, 12, 3, 3, Hex(0x5a5a60));
        c.Dust(0, 0, 34, 34, r, 0.25f);
    }

    public static void MailboxBank(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(0, 0, 36, 30, InteriorPalette.Steel);
        for (int row = 0; row < 3; row++)
        {
            for (int col = 0; col < 6; col++)
            {
                int x = 2 + (col * 5);
                int y = 2 + (row * 9);
                c.Rect(x, y, 4, 8, InteriorPalette.Steel.Dark);
                c.Rect(x + 1, y + 1, 2, 1, Hex(0x1a1a20));
                c.Rect(x + 1, y + 4, 2, 2, Hex(0xe8e4d0));
                if (r.Randf() < 0.18f)
                {
                    c.Rect(x + 1, y + 1, 3, 1, Hex(0xf0f0e8));
                }
            }
        }
    }

    public static void IntercomPanel(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(0, 0, 12, 20, InteriorPalette.DarkSteel);
        c.Rect(2, 2, 8, 3, Hex(0x1a1a20));
        for (int i = 0; i < 4; i++)
        {
            c.Rect(2 + ((i % 2) * 4), 7 + ((i / 2) * 4), 3, 3, Hex(0xd8d4c4));
        }

        c.Rect(4, 16, 4, 2, Hex(0x2a2a30));
        c.Set(10, 2, Hex(0x58d878));
    }

    public static void WrapRollStand(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat steel = InteriorPalette.Steel;
        c.Part(0, 36, 28, 4, InteriorPalette.DarkSteel);
        c.Rect(13, 6, 3, 31, steel.Dark);
        c.Part(5, 8, 18, 22, InteriorMat.Hex(0xc8dce0));
        c.Rect(7, 10, 2, 18, Hex(0xe8f4f8));
        c.Rect(11, 12, 6, 14, Hex(0xa88a5a));
        c.Rect(20, 20, 6, 14, Hex(0xd0e4e8));
        c.Rect(3, 4, 22, 3, steel.Mid);
        c.Dust(0, 0, 28, 40, r, 0.2f);
    }

    public static void ManifestBoard(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(0, 0, 34, 26, InteriorMat.Hex(0x4a5a4a));
        for (int i = 0; i < 4; i++)
        {
            int x = 3 + (i * 8);
            c.Rect(x, 4, 7, 17, Hex(0xe8e4d0));
            c.Rect(x, 4, 7, 2, Pick(r, 0xc83a3a, 0x3a6ac8, 0xe8c030));
            c.Rect(x + 1, 9, 5, 1, Hex(0x5a5a50));
            c.Rect(x + 1, 12, 4, 1, Hex(0x5a5a50));
            c.Rect(x + 1, 15, 5, 1, Hex(0x5a5a50));
        }

        c.Rect(2, 22, 30, 2, InteriorPalette.Steel.Mid);
    }

    public static void HymnalCart(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(1, 6, 34, 22, wood);
        c.Rect(3, 17, 30, 1, wood.Deep);
        for (int row = 0; row < 2; row++)
        {
            for (int i = 0; i < 8; i++)
            {
                c.Rect(3 + (i * 4), 8 + (row * 11), 3, 8 - (i % 3), Pick(r, 0x6a2a2a, 0x2a3a6a, 0x3a5a3a, 0x4a2a5a));
                c.Set(4 + (i * 4), 10 + (row * 11), Hex(0xd8b050));
            }
        }

        c.Rect(0, 4, 36, 3, wood.Light);
        c.Rect(4, 30, 2, 3, wood.Dark);
        c.Rect(30, 30, 2, 3, wood.Dark);
        c.Rect(3, 33, 4, 5, InteriorPalette.Rubber.Mid);
        c.Rect(29, 33, 4, 5, InteriorPalette.Rubber.Mid);
        c.Rect(3, 28, 30, 2, wood.Dark);
        c.Dust(0, 0, 36, 38, r, 0.25f);
    }

    public static void StainedGlassWall(PixelCanvas c, RandomNumberGenerator r)
    {
        Color frame = Hex(0x4a3a30);
        c.Rect(0, 8, 30, 42, frame);
        c.Polygon([new(0, 10), new(15, 0), new(30, 10)], frame);
        c.Rect(3, 12, 24, 35, Hex(0x2a3a5a));
        c.Polygon([new(3, 12), new(15, 3), new(27, 12)], Hex(0x2a3a5a));
        for (int i = 0; i < 6; i++)
        {
            int x = 4 + ((i % 2) * 11);
            int y = 14 + ((i / 2) * 11);
            c.Rect(x, y, 10, 9, Pick(r, 0xc83a3a, 0x3a6ac8, 0xe8c030, 0x4aa04a, 0xa04ac8));
            c.Rect(x + 1, y + 1, 3, 2, Hex(0xf8f4e0));
        }

        c.Rect(14, 4, 2, 43, frame);
        c.Rect(3, 28, 24, 1, frame);
        c.Rect(0, 48, 30, 2, Hex(0x3a2a22));
    }

    public static void ShuffleboardTable(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(0, 6, 76, 18, wood);
        c.Rect(2, 8, 72, 12, Hex(0xc8a468));
        c.Rect(2, 8, 72, 1, Hex(0xe8d090));
        for (int i = 0; i < 3; i++)
        {
            c.Rect(8 + (i * 12), 10, 1, 8, Hex(0x2a2a30));
        }

        c.Rect(60, 12, 3, 3, Hex(0xb83a34));
        c.Rect(64, 13, 3, 3, Hex(0x3a5aa8));
        c.Rect(20, 13, 3, 3, Hex(0xb83a34));
        c.Rect(4, 24, 3, 8, wood.Dark);
        c.Rect(69, 24, 3, 8, wood.Dark);
        c.Rect(36, 24, 3, 8, wood.Dark);
        c.Dust(0, 0, 76, 32, r, 0.25f);
    }

    public static void TapListBoard(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(0, 0, 30, 22, InteriorMat.Hex(0x2a2a2e));
        c.Rect(2, 2, 26, 2, Hex(0xe8c860));
        for (int i = 0; i < 5; i++)
        {
            c.Rect(3, 6 + (i * 3), 6 + (int)(r.Randi() % 8), 1, Hex(0xe8e4d0));
            c.Rect(22, 6 + (i * 3), 5, 1, Hex(0xe8c860));
        }

        c.Rect(0, 20, 30, 2, InteriorPalette.WoodMat(r).Dark);
    }
}
