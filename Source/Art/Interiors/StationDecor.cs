namespace Markwardt.ZombieSurvival;

/// <summary>Painters for the pieces that make a special place a survivor's fortified home and work station: seed trays, a rain barrel, a wash stand, planks and sandbags for the door, a clothes line, a door bell on a rope, a red cross flag, a painted safe mark, a field radio, beehives and a rifle on pegs. None has text.</summary>
internal static class StationDecor
{
    /// <summary>The painter of every prop in this class by prop id.</summary>
    public static readonly Dictionary<string, Action<PixelCanvas, RandomNumberGenerator>> Painters = new()
    {
        ["seed_trays"] = SeedTrays,
        ["water_barrel"] = WaterBarrel,
        ["wash_stand"] = WashStand,
        ["plank_barricade"] = PlankBarricade,
        ["sandbag_wall"] = SandbagWall,
        ["clothes_line"] = ClothesLine,
        ["door_bell"] = DoorBell,
        ["cross_flag"] = CrossFlag,
        ["home_mark"] = HomeMark,
        ["field_radio"] = FieldRadio,
        ["hive_boxes"] = HiveBoxes,
        ["rifle_pegs"] = RiflePegs,
    };

    private static Color Hex(int rgb)
        => InteriorPalette.Hex(rgb);

    private static void SeedTrays(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Rect(2, 8, 2, 14, wood.Dark);
        c.Rect(36, 8, 2, 14, wood.Dark);
        c.Rect(1, 20, 38, 2, wood.Mid);
        c.Part(1, 10, 38, 5, wood);
        for (int row = 0; row < 2; row++)
        {
            int y = 2 + (row * 9);
            c.Part(3, y + 4, 34, 5, wood);
            c.Rect(4, y + 4, 32, 2, Hex(0x3a2a1c));
            for (int i = 0; i < 9; i++)
            {
                int x = 5 + (i * 3) + (row * 1);
                int height = 2 + ((i + row) % 3);
                c.Rect(x, y + 4 - height, 1, height, Hex(0x58a04a));
                if (i % 2 == 0)
                {
                    c.Set(x + 1, y + 4 - height, Hex(0x7cc468));
                }
            }
        }

        c.Rect(1, 20, 38, 1, wood.Light);
    }

    private static void WaterBarrel(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorMat.Hex(0x7a5634);
        c.Part(2, 6, 18, 24, wood);
        c.Rect(2, 12, 18, 2, InteriorPalette.DarkSteel.Mid);
        c.Rect(2, 22, 18, 2, InteriorPalette.DarkSteel.Mid);
        c.Ellipse(2, 3, 18, 7, wood.Dark);
        c.Ellipse(4, 4, 14, 5, Hex(0x4a7a98));
        c.Rect(7, 5, 5, 1, Hex(0xa8d0e4));
        c.Rect(18, 1, 2, 8, InteriorPalette.DarkSteel.Light);
        c.Rect(15, 0, 5, 2, InteriorPalette.DarkSteel.Light);
        c.Rect(4, 8, 1, 20, wood.Light);
    }

    private static void WashStand(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Rect(3, 14, 2, 20, wood.Dark);
        c.Rect(15, 14, 2, 20, wood.Dark);
        c.Rect(3, 26, 14, 2, wood.Mid);
        c.Part(1, 12, 18, 3, wood);
        c.Part(3, 8, 14, 5, InteriorPalette.Enamel);
        c.Rect(4, 9, 12, 1, Hex(0x9ec4d4));
        c.Part(13, 3, 5, 7, InteriorPalette.Enamel);
        c.Rect(14, 3, 3, 1, Hex(0x5a5a62));
        c.Rect(0, 15, 3, 9, Hex(0xd8d0bc));
        c.Rect(0, 15, 3, 1, Hex(0xe8e4d4));
        c.Rect(3, 33, 14, 1, wood.Deep);
    }

    private static void PlankBarricade(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorMat.Hex(0x8a6a42);
        InteriorMat crate = InteriorMat.Hex(0x6e5636);
        c.Part(0, 12, 26, 18, crate);
        c.Rect(0, 19, 26, 1, crate.Dark);
        c.Rect(12, 12, 2, 18, crate.Dark);
        for (int i = 0; i < 3; i++)
        {
            int x = 22 + (i * 8);
            c.Line(x, 29, x - 8 + (i * 2), 2 + (i * 2), wood.Dark, 5);
            c.Line(x, 29, x - 8 + (i * 2), 2 + (i * 2), wood.Mid, 3);
            c.Line(x - 1, 27, x - 8 + (i * 2), 4 + (i * 2), wood.Light, 1);
        }

        c.Rect(26, 26, 18, 4, wood.Dark);
        c.Rect(27, 27, 16, 2, wood.Mid);
        c.Set(8, 15, InteriorPalette.Steel.Light);
        c.Set(18, 25, InteriorPalette.Steel.Light);
    }

    private static void SandbagWall(PixelCanvas c, RandomNumberGenerator r)
    {
        Color[] sacks = [Hex(0xb09a6c), Hex(0x9c8a5e), Hex(0xa8946a)];
        for (int row = 0; row < 3; row++)
        {
            int offset = row % 2 * 6;
            int y = 22 - ((row + 1) * 7);
            for (int i = -1; i < 4; i++)
            {
                int x = (i * 12) + offset;
                int width = Math.Min(12, 44 - Math.Max(0, x));
                if (x + width <= 0 || width < 4)
                {
                    continue;
                }

                int left = Math.Max(0, x);
                int span = Math.Min(11, 44 - left);
                Color sack = sacks[(i + row + 3) % sacks.Length];
                c.Rect(left, y + 1, span, 6, sack);
                c.Rect(left, y, span, 1, sack.Lightened(0.2f));
                c.Rect(left, y + 6, span, 1, sack.Shadowed(0.35f));
                c.Rect(left + (span / 2), y + 2, 1, 3, sack.Shadowed(0.2f));
            }
        }
    }

    private static void ClothesLine(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Line(0, 2, 55, 5, Hex(0x6a5a46), 1);
        c.Rect(0, 1, 2, 4, Hex(0x4a3a2c));
        c.Rect(54, 4, 2, 4, Hex(0x4a3a2c));
        Color shirt = InteriorPalette.Pick(r, InteriorPalette.FabricColors);
        c.Rect(7, 3, 10, 9, shirt);
        c.Rect(4, 3, 4, 4, shirt.Shadowed(0.15f));
        c.Rect(16, 3, 4, 4, shirt.Shadowed(0.15f));
        c.Rect(7, 12, 10, 1, shirt.Shadowed(0.3f));
        c.Rect(24, 3, 4, 13, Hex(0x3a4a6a));
        c.Rect(28, 3, 4, 13, Hex(0x34425e));
        c.Rect(36, 4, 5, 5, Hex(0xd8d2c0));
        c.Rect(44, 5, 3, 7, Hex(0xb04a3a));
        c.Rect(47, 5, 3, 5, Hex(0xb04a3a).Shadowed(0.2f));
        foreach (int x in new[] { 9, 14, 25, 30, 38, 45 })
        {
            c.Set(x, 2 + (x / 12), Hex(0xd8d0b8));
        }
    }

    private static void DoorBell(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Rect(4, 0, 6, 2, Hex(0x4a3a2c));
        c.Rect(6, 2, 2, 3, Hex(0x6a5a46));
        c.Part(3, 5, 8, 7, InteriorPalette.Brass);
        c.Rect(6, 12, 2, 2, InteriorPalette.Brass.Dark);
        c.Line(7, 13, 7, 17, Hex(0xc8b890), 1);
        c.Line(3, 6, 1, 14, Hex(0x6a5a46), 1);
        c.Rect(0, 14, 3, 4, InteriorPalette.Steel.Mid);
        c.Rect(0, 14, 3, 1, InteriorPalette.Steel.Light);
        c.Line(11, 6, 12, 14, Hex(0x6a5a46), 1);
        c.Rect(11, 14, 3, 4, InteriorPalette.Steel.Dark);
        c.Rect(11, 14, 3, 1, InteriorPalette.Steel.Light);
        c.Rect(6, 17, 3, 3, Hex(0x8a4a30));
    }

    private static void CrossFlag(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Rect(0, 0, 22, 2, Hex(0x5a4630));
        Color cloth = Hex(0xe8e4d6);
        c.Rect(2, 2, 18, 24, cloth);
        c.Rect(2, 2, 18, 1, cloth.Lightened(0.15f));
        c.Rect(2, 24, 18, 2, cloth.Shadowed(0.25f));
        c.Rect(4, 26, 3, 3, cloth.Shadowed(0.15f));
        c.Rect(15, 26, 3, 3, cloth.Shadowed(0.15f));
        Color red = Hex(0xb02a28);
        c.Rect(9, 6, 4, 14, red);
        c.Rect(5, 10, 12, 4, red);
        c.Rect(9, 6, 4, 1, red.Lightened(0.2f));
        c.Rect(2, 8, 1, 14, cloth.Shadowed(0.12f));
    }

    private static void HomeMark(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat board = InteriorMat.Hex(0x6e5a40);
        c.Part(1, 1, 20, 20, board);
        Color paint = Hex(0xe4dcc0);
        c.Ellipse(4, 4, 14, 14, paint);
        c.Ellipse(6, 6, 10, 10, board.Mid);
        c.Rect(10, 3, 2, 16, paint);
        c.Rect(3, 10, 16, 2, paint);
        c.Rect(10, 3, 2, 2, Hex(0xc8442e));
        c.Set(2, 2, InteriorPalette.Steel.Light);
        c.Set(19, 19, InteriorPalette.Steel.Light);
    }

    private static void FieldRadio(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat crate = InteriorMat.Hex(0x6e5636);
        c.Part(1, 12, 24, 10, crate);
        c.Rect(1, 16, 24, 1, crate.Dark);
        c.Part(3, 4, 18, 9, InteriorMat.Hex(0x4a5a42));
        c.Rect(5, 6, 6, 5, Hex(0x1c2a1c));
        c.Rect(6, 7, 4, 1, Hex(0x7cd078));
        c.Ellipse(13, 6, 4, 4, InteriorPalette.Steel.Mid);
        c.Rect(18, 6, 2, 5, InteriorPalette.Steel.Dark);
        c.Line(20, 4, 24, 0, InteriorPalette.Steel.Light, 1);
        c.Line(22, 12, 25, 16, Hex(0x1c1c20), 1);
        c.Rect(0, 12, 3, 1, crate.Light);
    }

    private static void HiveBoxes(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorMat.Hex(0xd8cfae);
        InteriorMat stand = InteriorMat.Hex(0x6e5636);
        c.Rect(3, 32, 4, 6, stand.Dark);
        c.Rect(31, 32, 4, 6, stand.Dark);
        c.Part(1, 30, 36, 4, stand);
        for (int i = 0; i < 3; i++)
        {
            int y = 22 - (i * 9);
            c.Part(3, y, 32, 9, wood);
            c.Rect(3, y + 5, 32, 1, wood.Dark);
            c.Rect(14, y + 7, 10, 1, Hex(0x2a2018));
        }

        c.Part(1, 6, 36, 4, InteriorMat.Hex(0x7a8088));
        foreach ((int x, int y) in new[] { (12, 29), (25, 28), (8, 26), (30, 31) })
        {
            c.Set(x, y, Hex(0xf0c030));
        }
    }

    private static void RiflePegs(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorMat.Hex(0x5a4630);
        c.Part(1, 1, 28, 6, wood);
        c.Rect(5, 7, 3, 3, InteriorPalette.DarkSteel.Mid);
        c.Rect(22, 7, 3, 3, InteriorPalette.DarkSteel.Mid);
        c.Line(3, 31, 24, 6, Hex(0x2a2a30), 2);
        c.Line(4, 30, 11, 20, Hex(0x7a5634), 3);
        c.Line(3, 31, 5, 28, Hex(0x2a2a30), 2);
        c.Line(26, 31, 22, 12, Hex(0x8a6a42), 3);
        c.Rect(21, 8, 4, 5, Hex(0x8a6a42));
        c.Set(14, 14, Hex(0xc8c8cc));
    }
}
