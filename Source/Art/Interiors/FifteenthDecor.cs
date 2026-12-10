namespace Markwardt.ZombieSurvival;

/// <summary>Painters for the room pieces of round fifteen: the small things that make bathrooms, laundries, vaults, sanctuaries, cells, libraries and living rooms of a quarantined city look used (a tub of stored water, a drying rack, stacked pews, scratched tally marks, a hand crank radio). Shapes only, never lettering.</summary>
internal static class FifteenthDecor
{
    /// <summary>The painter of every prop in this class by prop id.</summary>
    public static readonly Dictionary<string, Action<PixelCanvas, RandomNumberGenerator>> Painters = new()
    {
        ["wet_towels"] = TowelRail,
        ["pail_and_mop"] = MopBucket,
        ["water_tub"] = WaterTub,
        ["drying_rack"] = DryingRack,
        ["pressing_table"] = IroningBoard,
        ["pried_vault_boxes"] = DepositBoxes,
        ["cash_trolley"] = CashTrolley,
        ["pew_barricade"] = PewBarricade,
        ["service_number_board"] = HymnBoard,
        ["alms_chest"] = AlmsChest,
        ["tally_wall"] = TallyWall,
        ["warden_key_hooks"] = KeyBoard,
        ["slop_bucket"] = SlopBucket,
        ["returns_cart"] = ReturnsCart,
        ["catalog_cabinet"] = CardCatalog,
        ["radio_table"] = RadioTable,
        ["board_game"] = BoardGame,
    };

    private static Color Hex(int rgb)
        => InteriorPalette.Hex(rgb);

    private static Color Pick(RandomNumberGenerator r, params int[] colors)
        => Hex(colors[(int)(r.Randi() % (uint)colors.Length)]);

    private static void TowelRail(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat steel = InteriorPalette.Steel;
        c.Rect(1, 2, 2, 26, steel.Dark);
        c.Rect(21, 2, 2, 26, steel.Dark);
        foreach (int y in new[] { 3, 12, 21 })
        {
            c.Rect(1, y, 22, 2, steel.Mid);
            c.Rect(1, y, 22, 1, steel.Hi);
        }

        Color first = Pick(r, 0x8ab0c4, 0xc4b4a0, 0x9ab08a);
        Color second = Pick(r, 0xc48a8a, 0xd8d0c0, 0x7a8ab0);
        c.Rect(5, 4, 7, 13, first);
        c.Rect(5, 4, 1, 13, first.Lightened(0.2f));
        c.Rect(5, 15, 7, 2, first.Darkened(0.2f));
        c.Rect(14, 13, 6, 12, second);
        c.Rect(14, 13, 1, 12, second.Lightened(0.2f));
        c.Rect(14, 23, 6, 2, second.Darkened(0.2f));
        c.Dust(0, 0, 24, 30, r, 0.15f);
    }

    private static void MopBucket(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat bucket = InteriorMat.From(Pick(r, 0xc8a82a, 0x4a7ab0, 0x9a9aa0));
        c.Part(1, 22, 13, 12, bucket);
        c.Rect(0, 22, 15, 2, bucket.Hi);
        c.Rect(2, 25, 11, 1, bucket.Deep);
        c.Rect(3, 24, 9, 2, Hex(0x6a8a96));
        c.Rect(13, 0, 2, 28, InteriorPalette.WoodMat(r).Mid);
        c.Rect(13, 0, 1, 28, InteriorPalette.WoodMat(r).Light);
        c.Part(9, 26, 10, 8, InteriorMat.Hex(0xc8c4b4));
        c.Line(10, 28, 18, 28, Hex(0x9a968a), 1);
        c.Line(10, 31, 18, 31, Hex(0x9a968a), 1);
        c.Dust(0, 0, 20, 34, r, 0.2f);
    }

    private static void WaterTub(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat enamel = InteriorPalette.Enamel;
        c.Part(0, 4, 56, 20, enamel);
        c.Rect(2, 6, 52, 3, enamel.Dark);
        c.Rect(3, 9, 50, 4, Hex(0x6a98b0));
        c.Rect(3, 9, 50, 1, Hex(0xa8c8d8));
        c.Rect(10, 10, 6, 1, Hex(0xd0e4ee));
        c.Rect(36, 11, 8, 1, Hex(0x8ab4c8));
        c.Part(2, 24, 5, 2, InteriorPalette.DarkSteel);
        c.Part(49, 24, 5, 2, InteriorPalette.DarkSteel);
        c.Rect(6, 0, 3, 5, InteriorPalette.Steel.Mid);
        c.Rect(6, 0, 10, 2, InteriorPalette.Steel.Mid);
        c.Part(40, 0, 8, 6, InteriorMat.Hex(0xc8a82a));
        c.Rect(40, 0, 8, 1, Hex(0xe8d070));
        c.Grime(0, 4, 56, 20, r, 0.1f, 0.1f);
    }

    private static void DryingRack(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Line(4, 38, 12, 4, wood.Dark.Darkened(0.1f), 2);
        c.Line(20, 38, 12, 4, wood.Dark.Darkened(0.1f), 2);
        c.Line(20, 38, 28, 4, wood.Dark.Darkened(0.1f), 2);
        c.Line(36, 38, 28, 4, wood.Dark.Darkened(0.1f), 2);
        c.Rect(10, 4, 20, 2, wood.Light);
        c.Rect(7, 14, 26, 2, wood.Mid);
        c.Rect(5, 24, 30, 2, wood.Mid);
        for (int i = 0; i < 5; i++)
        {
            Color cloth = Pick(r, 0x8ab0c4, 0xd8d0c0, 0xc48a8a, 0x9ab08a, 0xc8b060);
            int x = 10 + (i * 4);
            int y = i % 2 == 0 ? 6 : 16;
            c.Rect(x, y, 4, 8 + (i % 3 * 2), cloth);
            c.Rect(x, y, 1, 8, cloth.Lightened(0.2f));
        }

        c.Rect(7, 26, 8, 8, Pick(r, 0x7a8ab0, 0xa09a7a));
        c.Rect(20, 26, 10, 10, Pick(r, 0xc4a0a0, 0x9ab0a0));
        c.Dust(0, 0, 40, 40, r, 0.12f);
    }

    private static void IroningBoard(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Polygon([new(2, 8), new(36, 6), new(43, 9), new(36, 12), new(2, 12)], Hex(0x9a96a0));
        c.Polygon([new(3, 8), new(34, 7), new(34, 8), new(3, 9)], Hex(0xc8c4cc));
        c.Line(8, 12, 22, 27, InteriorPalette.DarkSteel.Mid, 1);
        c.Line(30, 12, 16, 27, InteriorPalette.DarkSteel.Mid, 1);
        c.Rect(13, 27, 14, 1, InteriorPalette.DarkSteel.Dark);
        c.Part(8, 2, 10, 6, InteriorMat.Hex(0x9a9aa0));
        c.Rect(8, 6, 10, 1, Hex(0x4c525e));
        c.Rect(9, 0, 6, 2, InteriorPalette.Plastic.Mid);
        c.Rect(26, 3, 6, 5, Pick(r, 0xc48a8a, 0x8ab0c4));
        c.Dust(0, 0, 44, 30, r, 0.15f);
    }

    private static void DepositBoxes(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat steel = InteriorPalette.Steel;
        c.Part(0, 0, 54, 46, steel);
        for (int row = 0; row < 5; row++)
        {
            for (int col = 0; col < 6; col++)
            {
                int x = 2 + (col * 8);
                int y = 2 + (row * 8);
                bool open = r.Randf() < 0.12f;
                c.Rect(x, y, 7, 7, open ? Hex(0x14161a) : steel.Light);
                c.Rect(x, y, 7, 1, open ? steel.Deep : steel.Hi);
                c.Rect(x, y + 6, 7, 1, steel.Dark);
                if (!open)
                {
                    c.Rect(x + 2, y + 3, 3, 2, InteriorPalette.Brass.Mid);
                    c.Set(x + 3, y + 4, InteriorPalette.Brass.Deep);
                }
                else
                {
                    c.Rect(x + 5, y + 1, 2, 5, steel.Mid);
                }
            }
        }

        c.Rect(0, 42, 54, 4, steel.Dark);
        c.Grime(0, 0, 54, 46, r, 0.1f, 0.1f);
    }

    private static void CashTrolley(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat steel = InteriorPalette.DarkSteel;
        c.Part(3, 12, 24, 12, steel);
        c.Rect(3, 12, 24, 1, InteriorPalette.Steel.Hi);
        c.Rect(5, 8, 20, 5, Pick(r, 0xb09a6a, 0x8a8a6a));
        c.Rect(5, 8, 20, 1, Hex(0xd8c890));
        c.Rect(9, 10, 3, 1, Hex(0x6a5a3a));
        c.Rect(18, 10, 3, 1, Hex(0x6a5a3a));
        c.Line(26, 12, 29, 2, InteriorPalette.Steel.Mid, 1);
        c.Rect(27, 1, 3, 2, InteriorPalette.Steel.Mid);
        c.Part(4, 25, 5, 5, InteriorPalette.Rubber);
        c.Part(21, 25, 5, 5, InteriorPalette.Rubber);
        c.Rect(3, 24, 24, 1, steel.Deep);
        c.Dust(0, 0, 30, 30, r, 0.2f);
    }

    private static void PewBarricade(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorMat.From(Pick(r, 0x5a3a24, 0x6a4a2a, 0x4a3020));
        c.Part(0, 20, 56, 12, wood);
        c.Rect(2, 22, 52, 1, wood.Hi);
        c.Part(4, 8, 48, 6, wood);
        c.Line(6, 31, 20, 4, wood.Dark, 3);
        c.Line(50, 31, 38, 4, wood.Dark, 3);
        c.Part(12, 14, 34, 6, InteriorMat.From(wood.Mid.Darkened(0.1f)));
        c.Rect(14, 15, 30, 1, wood.Light);
        c.Rect(0, 32, 56, 2, wood.Deep);
        c.Dust(0, 0, 56, 34, r, 0.3f);
    }

    private static void HymnBoard(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorMat.Hex(0x3a2a20);
        c.Part(0, 0, 30, 24, wood);
        c.Rect(2, 2, 26, 20, Hex(0x1c1c20));
        for (int i = 0; i < 4; i++)
        {
            c.Rect(5 + (i * 6), 5, 4, 6, Hex(0xd8d4c4));
            c.Rect(6 + (i * 6), 7, 2, 1, Hex(0x3a3a3c));
        }

        c.Rect(5, 14, 20, 1, Hex(0x8a8a80));
        c.Rect(5, 17, 14, 1, Hex(0x8a8a80));
        c.Dust(0, 0, 30, 24, r, 0.15f);
    }

    private static void AlmsChest(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(1, 8, 16, 20, wood);
        c.Part(0, 5, 18, 5, InteriorMat.From(wood.Mid.Darkened(0.1f)));
        c.Rect(1, 14, 16, 2, InteriorPalette.DarkSteel.Mid);
        c.Rect(1, 22, 16, 2, InteriorPalette.DarkSteel.Mid);
        c.Rect(5, 6, 8, 1, Hex(0x14110e));
        c.Part(7, 17, 4, 4, InteriorPalette.Brass);
        c.Rect(8, 18, 2, 2, Hex(0x14110e));
        c.Dust(0, 0, 18, 28, r, 0.2f);
    }

    private static void TallyWall(PixelCanvas c, RandomNumberGenerator r)
    {
        Color mark = Hex(0xd8d4c4);
        for (int group = 0; group < 6; group++)
        {
            int x = 2 + ((group % 3) * 8);
            int y = 3 + ((group / 3) * 12);
            int count = group < 4 ? 5 : r.RandiRange(2, 4);
            for (int i = 0; i < Math.Min(4, count); i++)
            {
                c.Rect(x + (i * 2), y, 1, 8, mark.Darkened(r.Randf() * 0.2f));
            }

            if (count >= 5)
            {
                c.Line(x - 1, y + 7, x + 7, y + 1, mark);
            }
        }
    }

    private static void KeyBoard(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorMat.Hex(0x6a4a2a);
        c.Part(0, 0, 28, 30, wood);
        c.Rect(1, 1, 26, 1, wood.Hi);
        for (int row = 0; row < 3; row++)
        {
            for (int col = 0; col < 5; col++)
            {
                int x = 3 + (col * 5);
                int y = 4 + (row * 9);
                c.Rect(x, y, 1, 2, InteriorPalette.DarkSteel.Dark);
                if (r.Randf() < 0.7f)
                {
                    c.Rect(x - 1, y + 2, 3, 5, Pick(r, 0xc8a82a, 0x9a9aa0, 0xa8a090));
                    c.Set(x, y + 3, Hex(0x2a2a2c));
                }
            }
        }

        c.Dust(0, 0, 28, 30, r, 0.15f);
    }

    private static void SlopBucket(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat zinc = InteriorMat.Hex(0x8a929a);
        c.Part(1, 6, 14, 14, zinc);
        c.Rect(0, 5, 16, 3, zinc.Hi);
        c.Rect(2, 12, 12, 1, zinc.Deep);
        c.Rect(2, 16, 12, 1, zinc.Deep);
        c.Line(2, 5, 8, 0, InteriorPalette.DarkSteel.Mid, 1);
        c.Line(14, 5, 8, 0, InteriorPalette.DarkSteel.Mid, 1);
        c.Grime(0, 5, 16, 15, r, 0.15f, 0.15f);
    }

    private static void ReturnsCart(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(1, 6, 38, 22, wood);
        c.Rect(3, 8, 34, 8, Hex(0x2a1e18));
        c.Rect(3, 18, 34, 7, Hex(0x2a1e18));
        c.Books(4, 9, 32, 7, r);
        c.Books(4, 18, 32, 7, r);
        c.Rect(1, 16, 38, 2, wood.Light);
        c.Line(38, 6, 39, 0, wood.Dark, 1);
        c.Part(3, 28, 6, 8, InteriorPalette.Rubber);
        c.Part(31, 28, 6, 8, InteriorPalette.Rubber);
        c.Dust(0, 0, 40, 36, r, 0.2f);
    }

    private static void CardCatalog(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(0, 0, 36, 40, wood);
        for (int row = 0; row < 6; row++)
        {
            for (int col = 0; col < 4; col++)
            {
                int x = 2 + (col * 8);
                int y = 2 + (row * 6);
                c.Rect(x, y, 7, 5, wood.Light);
                c.Rect(x, y + 4, 7, 1, wood.Dark);
                c.Rect(x + 2, y + 2, 3, 1, InteriorPalette.Brass.Mid);
                if (r.Randf() < 0.1f)
                {
                    c.Rect(x + 1, y, 5, 1, Hex(0xd8d0b8));
                }
            }
        }

        c.Rect(0, 38, 36, 2, wood.Deep);
        c.Dust(0, 0, 36, 40, r, 0.2f);
    }

    private static void RadioTable(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(2, 16, 26, 4, wood);
        c.Part(4, 20, 3, 10, wood);
        c.Part(23, 20, 3, 10, wood);
        InteriorMat shell = InteriorMat.From(Pick(r, 0x3a4a3a, 0x5a3a2a, 0x2a3a4a));
        c.Part(7, 6, 16, 10, shell);
        c.Rect(9, 8, 6, 6, Hex(0x1c1c18));
        c.Rect(10, 9, 4, 1, Hex(0x6a6a5a));
        c.Rect(10, 11, 4, 1, Hex(0x6a6a5a));
        c.Rect(17, 9, 4, 1, Hex(0xc8a82a));
        c.Rect(18, 12, 2, 2, Hex(0xd8d4c4));
        c.Line(21, 6, 25, 0, InteriorPalette.Steel.Light, 1);
        c.Rect(23, 8, 4, 2, InteriorPalette.DarkSteel.Mid);
        c.Rect(26, 6, 1, 4, InteriorPalette.DarkSteel.Mid);
        c.Dust(0, 0, 30, 30, r, 0.15f);
    }

    private static void BoardGame(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(0, 12, 44, 5, wood);
        c.Part(2, 17, 4, 9, wood);
        c.Part(38, 17, 4, 9, wood);
        c.Rect(6, 5, 32, 7, Hex(0x3a2a20));
        for (int x = 0; x < 8; x++)
        {
            for (int y = 0; y < 2; y++)
            {
                c.Rect(7 + (x * 4), 6 + (y * 3), 4, 3, (x + y) % 2 == 0 ? Hex(0xd8d0b8) : Hex(0x5a3a2a));
            }
        }

        for (int i = 0; i < 6; i++)
        {
            Color piece = i < 3 ? Hex(0xb02a2a) : Hex(0x1c1c20);
            c.Rect(8 + (i * 5), i % 2 == 0 ? 3 : 4, 2, 2, piece);
        }

        c.Rect(6, 22, 32, 2, wood.Dark);
        c.Rect(12, 18, 4, 4, Pick(r, 0x8a7a5a, 0x5a6a7a));
        c.Dust(0, 0, 44, 26, r, 0.15f);
    }
}
