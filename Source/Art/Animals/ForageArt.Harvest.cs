namespace Markwardt.ZombieSurvival;

public static partial class ForageArt
{
    /// <summary>The width of the picture of a catch on the bank.</summary>
    public static readonly int CatchWidth = 24;

    /// <summary>The height of the picture of a catch on the bank.</summary>
    public static readonly int CatchHeight = 14;

    /// <summary>Returns the picture of a catch lying on the bank, or arched in the middle of a flop; its foot is the bottom middle.</summary>
    public static Texture2D Catch(CatchLook look, bool flop)
        => Cached($"catch{look}{flop}", () => PaintCatch(look, flop));

    private static PixelCanvas PaintCatch(CatchLook look, bool flop)
    {
        PixelCanvas c = new(CatchWidth, CatchHeight);
        switch (look)
        {
            case CatchLook.Perch:
                BankFish(c, flop, 14, 7, 0x7ca04c, 0xd8d890, 0xd07030);
                c.Line(8, flop ? 4 : 6, 8, flop ? 8 : 10, StreetPalette.Hex(0x34502c));
                c.Line(11, flop ? 3 : 6, 11, flop ? 8 : 10, StreetPalette.Hex(0x34502c));
                break;
            case CatchLook.Carp:
                BankFish(c, flop, 17, 9, 0xb08a3c, 0xe8cc80, 0x8a5a26);
                break;
            case CatchLook.Trout:
                BankFish(c, flop, 17, 6, 0x6a8a9a, 0xe0e4e0, 0x4a6a72);
                foreach (int x in new[] { 6, 9, 12, 15 })
                {
                    c.Set(x, flop && x is > 7 and < 14 ? 5 : 8, StreetPalette.Hex(0xc0384a));
                }

                break;
            case CatchLook.Catfish:
                BankFish(c, flop, 18, 8, 0x4a4448, 0x9a9088, 0x34303a);
                c.Line(4, 8, 0, 6, StreetPalette.Hex(0x34303a));
                c.Line(4, 10, 1, 12, StreetPalette.Hex(0x34303a));
                break;
            case CatchLook.Pike:
                BankFish(c, flop, 20, 6, 0x4c6e3a, 0xc8d4a0, 0x8a6a30);
                foreach (int x in new[] { 7, 10, 13, 16 })
                {
                    c.Set(x, flop && x is > 8 and < 15 ? 4 : 7, StreetPalette.Hex(0xd8e0a8));
                }

                break;
            case CatchLook.Eel:
                Color skin = StreetPalette.Hex(0x4a5a34);
                int lift = flop ? 3 : 0;
                c.Line(2, 10 - lift, 7, 8, skin, 3);
                c.Line(7, 8, 12, 11 - lift, skin, 3);
                c.Line(12, 11 - lift, 17, 8, skin, 3);
                c.Line(17, 8, 22, 10 - lift, skin, 2);
                c.Line(7, 10, 12, 12 - lift, StreetPalette.Hex(0xc8c070));
                c.Set(2, 9 - lift, StreetPalette.Hex(0xf0e8b0));
                break;
            case CatchLook.Crayfish:
                Color shell = StreetPalette.Hex(0xb04a2c);
                int claw = flop ? 2 : 0;
                c.Ellipse(8, 7, 10, 6, shell);
                c.Rect(17, 8, 3, 4, shell.Darkened(0.2f));
                c.Rect(20, 7, 2, 6, shell);
                c.Line(9, 8, 5, 5 - claw, shell, 2);
                c.Line(9, 11, 5, 12, shell, 2);
                c.Ellipse(2, 2 - Math.Min(1, claw), 5, 4, shell.Lightened(0.15f));
                c.Ellipse(2, 10, 5, 4, shell.Lightened(0.15f));
                foreach (int x in new[] { 11, 13, 15 })
                {
                    c.Set(x, 13, shell.Darkened(0.35f));
                    c.Set(x, 6, shell.Darkened(0.35f));
                }

                c.Set(9, 8, StreetPalette.Outline);
                break;
            case CatchLook.Boot:
                Color leather = StreetPalette.Hex(0x6a4a30);
                c.Rect(7, 2, 7, 8, leather);
                c.Rect(7, 8, 13, 4, leather);
                c.Rect(7, 12, 14, 2, StreetPalette.Hex(0x2c241c));
                c.Rect(8, 2, 5, 2, StreetPalette.Hex(0x2c241c));
                c.Line(11, 5, 14, 8, StreetPalette.Hex(0xc8c0a8));
                c.Rect(18, 9, 2, 1, StreetPalette.Hex(0x4c7a3a));
                break;
            case CatchLook.Can:
                StreetRamp tin = StreetPalette.Steel;
                c.Rect(7, 6, 10, 8, tin.Mid);
                c.Rect(7, 6, 3, 8, tin.Light);
                c.Ellipse(7, 4, 10, 5, tin.Dark);
                c.Rect(9, 9, 7, 3, StreetPalette.Hex(0x9c5a30));
                c.Line(16, 5, 19, 2, tin.Light);
                break;
            case CatchLook.Bottle:
                Color glass = StreetPalette.Hex(0x5a9a70);
                c.Rect(4, 8, 12, 5, glass);
                c.Rect(16, 9, 5, 3, glass);
                c.Rect(21, 9, 2, 3, StreetPalette.Hex(0x8a8a90));
                c.Line(6, 9, 13, 9, StreetPalette.Hex(0xd8f0e0));
                break;
            case CatchLook.Line:
                Color cord = StreetPalette.Hex(0xd8d4c0);
                c.Ellipse(4, 6, 14, 7, cord);
                c.Ellipse(6, 7, 10, 5, new Color(0, 0, 0, 0));
                c.Line(6, 12, 18, 6, cord);
                c.Line(8, 6, 16, 13, cord.Darkened(0.2f));
                c.Set(19, 5, StreetPalette.Steel.Light);
                c.Set(20, 6, StreetPalette.Steel.Light);
                c.Rect(3, 11, 3, 2, StreetPalette.Hex(0x4c7a3a));
                break;
            case CatchLook.Jar:
                Color jam = StreetPalette.Hex(0xa03848);
                c.Rect(7, 4, 10, 10, jam);
                c.Rect(8, 5, 2, 8, StreetPalette.Hex(0xe0a0a8));
                c.Rect(8, 2, 8, 3, StreetPalette.Steel.Mid);
                c.Rect(10, 7, 6, 4, StreetPalette.Hex(0xe8e0c8));
                break;
            case CatchLook.NailTin:
                StreetRamp box = StreetRamp.Hex(0x7a7a58);
                c.Rect(5, 7, 14, 7, box.Mid);
                c.Rect(5, 7, 14, 2, box.Light);
                c.Rect(5, 12, 14, 2, box.Dark);
                c.Line(8, 7, 7, 2, StreetPalette.Steel.Light);
                c.Line(11, 7, 12, 3, StreetPalette.Steel.Mid);
                c.Line(15, 7, 16, 2, StreetPalette.Steel.Light);
                c.Rect(10, 10, 4, 2, StreetPalette.Hex(0x9c5a30));
                break;
            case CatchLook.Radio:
                Color casing = StreetPalette.Hex(0x3a4450);
                c.Rect(4, 5, 16, 9, casing);
                c.Rect(4, 5, 16, 2, casing.Lightened(0.25f));
                c.Ellipse(6, 8, 6, 5, StreetPalette.Hex(0x1c2028));
                c.Rect(14, 8, 4, 2, StreetPalette.Hex(0xc8a050));
                c.Line(17, 5, 21, 0, StreetPalette.Steel.Light);
                c.Rect(3, 12, 4, 2, StreetPalette.Hex(0x4c7a3a));
                break;
            case CatchLook.LunchTin:
                Color paint = StreetPalette.Hex(0x3a6ab8);
                c.Rect(4, 6, 16, 8, paint);
                c.Rect(4, 6, 16, 2, paint.Lightened(0.3f));
                c.Rect(4, 9, 16, 1, paint.Darkened(0.3f));
                c.Rect(9, 3, 6, 1, StreetPalette.Steel.Mid);
                c.Rect(9, 4, 1, 2, StreetPalette.Steel.Mid);
                c.Rect(14, 4, 1, 2, StreetPalette.Steel.Mid);
                c.Rect(11, 10, 2, 3, StreetPalette.Steel.Light);
                break;
        }

        c.Outline(StreetPalette.Outline);
        return c;
    }

    // A fish on its side with its head to the left, flat on the ground or arched with the middle lifted.
    private static void BankFish(PixelCanvas c, bool flop, int length, int depth, int back, int belly, int fin)
    {
        Color body = StreetPalette.Hex(back);
        Color under = StreetPalette.Hex(belly);
        Color tail = StreetPalette.Hex(fin);
        int left = (CatchWidth - length - 3) / 2;
        int top = CatchHeight - depth - 1;
        for (int i = 0; i < length; i++)
        {
            float t = (i + 0.5f) / length;
            int half = Math.Max(1, (int)MathF.Round(MathF.Sin(MathF.PI * (0.1f + (t * 0.82f))) * depth / 2f));
            int rise = flop ? (int)MathF.Round(MathF.Sin(MathF.PI * t) * 3f) : 0;
            int middle = top + (depth / 2) - rise;
            c.Rect(left + i, middle - half, 1, half, body);
            c.Rect(left + i, middle, 1, half, under);
        }

        int end = left + length;
        int centre = top + (depth / 2);
        c.Polygon([new(end - 1, centre), new(end + 3, centre - 4 - (flop ? 2 : 0)), new(end + 2, centre), new(end + 3, centre + 3 - (flop ? 2 : 0))], tail);
        int eye = top + (depth / 2) - 1 - (flop ? 1 : 0);
        c.Set(left + 2, eye, StreetPalette.Hex(0xf6f6f2));
        c.Set(left + 3, eye, StreetPalette.Hex(0x14161c));
    }

    private static void Onions(PixelCanvas c, int variant, int stage)
    {
        StreetRamp leaf = StreetRamp.Hex(0x6a9a52);
        c.Ellipse(5, 26, 30, 8, StreetPalette.Hex(0x4a3826));
        c.Ellipse(8, 27, 24, 4, StreetPalette.Hex(0x6a5238));
        (int X, int Height)[] plants = [(11, 17), (19, 22), (27, 15)];
        foreach ((int x, int height) in plants)
        {
            int tall = stage == ForageLook.PlantRipe ? height - (variant * 2) : stage == ForageLook.PlantSprouting ? 8 : 0;
            if (tall == 0)
            {
                // Pulled: a hole in the bed and a limp leaf left behind.
                c.Ellipse(x - 3, 28, 6, 3, StreetPalette.Hex(0x2c2016));
                c.Line(x + 2, 29, x + 6, 31, leaf.Dark);
                continue;
            }

            c.Line(x, 28, x - 4, 28 - tall + 4, leaf.Dark, 2);
            c.Line(x, 28, x + 4, 28 - tall + 2, leaf.Mid, 2);
            c.Line(x, 28, x, 28 - tall, leaf.Light, 2);
            if (stage != ForageLook.PlantRipe)
            {
                continue;
            }

            // The bulb shoulders out of the soil and a round seed head tops the middle stalk.
            c.Ellipse(x - 4, 24, 9, 7, StreetPalette.Hex(0xc8a468));
            c.Rect(x - 2, 25, 2, 3, StreetPalette.Hex(0xf0dca8));
            c.Ellipse(x - 3, 26 - tall - 3, 6, 5, StreetPalette.Hex(variant == 0 ? 0xe0d0ec : 0xeeeee0));
        }
    }

    private static void AppleTree(PixelCanvas c, int variant, int stage)
    {
        StreetRamp leaf = StreetRamp.Hex(0x4e8240);
        RandomNumberGenerator r = StreetPalette.Random(9760 + variant);
        c.Ellipse(14, 71, 28, 6, StreetPalette.Hex(0x4a5a34));
        StreetFoliage.Trunk(c, r, 25, 75, 6, 34, StreetPalette.Bark);
        StreetFoliage.Bough(c, r, 27, 48, 13, 32, 3, StreetPalette.Bark);
        StreetFoliage.Bough(c, r, 29, 46, 44, 30, 3, StreetPalette.Bark);
        StreetFoliage.Bough(c, r, 28, 44, 28, 18, 3, StreetPalette.Bark);
        StreetFoliage.Crown(c, r, [(28, 24, 18, 13), (15, 32, 12, 10), (41, 31, 12, 10), (20, 14, 11, 9), (37, 15, 11, 9), (29, 10, 10, 7), (28, 36, 15, 9), (13, 42, 8, 6), (43, 41, 8, 6)], leaf);
        if (stage == ForageLook.PlantRipe)
        {
            Color apple = variant == 0 ? StreetPalette.Hex(0xd03a30) : StreetPalette.Hex(0xe0b434);
            foreach ((int x, int y) in new[] { (11, 31), (17, 17), (25, 33), (30, 9), (40, 21), (45, 33), (20, 42), (36, 39), (28, 22), (12, 43) })
            {
                c.Rect(x, y, 3, 3, apple);
                c.Set(x, y, apple.Lightened(0.5f));
                c.Set(x + 1, y - 1, StreetPalette.Bark.Dark);
            }

            // A windfall or two in the grass.
            c.Rect(16, 72, 3, 3, apple.Darkened(0.2f));
            c.Rect(38, 73, 3, 3, apple.Darkened(0.2f));
            return;
        }

        c.Rect(38, 73, 2, 2, StreetPalette.Hex(0x8a5a30));
        if (stage == ForageLook.PlantSprouting)
        {
            // Hard green fruit setting where the ripe ones were picked.
            foreach ((int x, int y) in new[] { (12, 32), (19, 18), (41, 22), (31, 37), (33, 10) })
            {
                c.Rect(x, y, 2, 2, StreetPalette.Hex(0xb8d870));
            }
        }
    }

    private static void Nettles(PixelCanvas c, int variant, int stage)
    {
        StreetRamp leaf = StreetRamp.Hex(0x3e7a44);
        c.Ellipse(6, 28, 28, 6, StreetPalette.Hex(0x3a3a24));
        (int X, int Top)[] stems = [(9, 14), (15, 7), (21, 11), (27, 5), (32, 16)];
        for (int i = 0; i < stems.Length; i++)
        {
            (int x, int top) = stems[i];
            int tip = stage == ForageLook.PlantRipe ? top + (variant * ((i % 2) + 1)) : stage == ForageLook.PlantSprouting ? 20 + (i % 3) : 25;
            c.Line(x, 30, x, tip, leaf.Dark);

            // Pairs of toothed leaves down the stem.
            for (int y = tip + 1; y < 28; y += 4)
            {
                c.Polygon([new(x, y + 1), new(x - 5, y), new(x - 3, y + 3), new(x, y + 3)], (i + y) % 2 == 0 ? leaf.Mid : leaf.Light);
                c.Polygon([new(x, y + 1), new(x + 5, y), new(x + 3, y + 3), new(x, y + 3)], (i + y) % 2 == 0 ? leaf.Light : leaf.Mid);
                c.Set(x - 5, y + 1, leaf.Glint);
            }

            if (stage == ForageLook.PlantRipe && i % 2 == 1)
            {
                // Strings of pale flower beads hang under the tops.
                c.Set(x - 2, tip + 3, StreetPalette.Hex(0xe0e8c0));
                c.Set(x + 2, tip + 4, StreetPalette.Hex(0xe0e8c0));
                c.Set(x - 3, tip + 5, StreetPalette.Hex(0xe0e8c0));
            }
        }
    }
}
