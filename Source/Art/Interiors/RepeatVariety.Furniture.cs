namespace Markwardt.ZombieSurvival;

internal static partial class RepeatVariety
{
    private static void Stool(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        if (look == 1)
        {
            // Padded vinyl on a chrome post.
            InteriorMat seat = PickMat(r, 0xa8403c, 0x2a6a6a, 0x3a3a44);
            c.Round(1, 0, 12, 6, seat);
            c.Rect(1, 5, 12, 1, InteriorPalette.Steel.Hi);
            c.Rect(6, 6, 2, 13, InteriorPalette.Steel.Light);
            c.Rect(7, 6, 1, 13, InteriorPalette.Steel.Dark);
            c.Rect(3, 13, 8, 1, InteriorPalette.Steel.Mid);
            c.Ellipse(2, 18, 10, 4, InteriorPalette.Steel.Mid);
        }
        else if (look == 2)
        {
            // A low three legged stool with a cushion.
            InteriorMat wood = InteriorPalette.WoodMat(r);
            c.Line(4, 10, 1, 21, wood.Mid, 2);
            c.Line(9, 10, 12, 21, wood.Mid, 2);
            c.Line(7, 10, 7, 20, wood.Dark, 2);
            c.Part(1, 8, 12, 3, wood);
            c.Round(2, 4, 10, 5, InteriorPalette.FabricMat(r));
        }
        else
        {
            // A milk crate turned over to sit on.
            InteriorMat crate = PickMat(r, 0x3a6aa8, 0xb87a30, 0x4a7a4a);
            c.Part(1, 9, 12, 13, crate);
            for (int x = 3; x < 12; x += 3)
            {
                c.Rect(x, 12, 2, 3, crate.Deep);
                c.Rect(x, 17, 2, 3, crate.Deep);
            }

            c.Rect(2, 10, 10, 1, crate.Hi);
            c.Part(2, 6, 10, 3, InteriorPalette.Cardboard);
        }

        c.Dust(0, 0, 14, 22, r, 0.2f);
    }

    private static void TrashCan(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        if (look == 1)
        {
            // Rounded steel pedal bin.
            c.Part(3, 6, 12, 18, InteriorPalette.Enamel);
            c.Round(3, 1, 12, 8, InteriorPalette.Steel);
            c.Rect(4, 7, 10, 1, InteriorPalette.DarkSteel.Mid);
            c.Rect(5, 9, 1, 13, InteriorPalette.Enamel.Hi);
            c.Part(6, 23, 6, 3, InteriorPalette.DarkSteel);
        }
        else if (look == 2)
        {
            // Tall plastic bin with a swing lid.
            InteriorMat body = PickMat(r, 0xa89878, 0x5a6a8a, 0x7a4a4a);
            c.Polygon([new(2, 8), new(16, 8), new(14, 26), new(4, 26)], body.Mid);
            c.Rect(4, 10, 2, 14, body.Light);
            c.Polygon([new(2, 8), new(4, 2), new(14, 2), new(16, 8)], body.Light);
            c.Rect(5, 3, 8, 4, body.Dark);
            c.Line(5, 4, 12, 6, body.Hi);
            c.Rect(2, 8, 14, 2, body.Deep);
            c.Rect(8, 15, 3, 4, Hex(0xd8d0b8));
        }
        else
        {
            // Wire basket heaped with balled paper.
            Color paper = Hex(0xe0dccc);
            c.Rect(3, 9, 12, 17, Hex(0x24262e));
            for (int i = 0; i < 6; i++)
            {
                int x = 3 + r.RandiRange(0, 8);
                int y = 6 + r.RandiRange(0, 14);
                c.Ellipse(x, y, 4, 4, paper.Darkened(r.RandfRange(0f, 0.25f)));
            }

            for (int x = 3; x < 16; x += 3)
            {
                c.Line(x, 10, x == 3 ? 4 : x - 1, 25, InteriorPalette.Steel.Mid);
            }

            c.Rect(2, 9, 14, 2, InteriorPalette.Steel.Light);
            c.Rect(3, 18, 12, 1, InteriorPalette.Steel.Mid);
            c.Rect(4, 25, 10, 1, InteriorPalette.Steel.Dark);
            c.Ellipse(12, 22, 5, 4, paper);
        }

        c.Grime(0, 0, 18, 26, r, 0.12f, 0.07f);
        c.Dust(0, 0, 18, 26, r, 0.2f);
    }

    private static void ChairBase(PixelCanvas c)
    {
        c.Rect(9, 19, 2, 6, InteriorPalette.Steel.Mid);
        c.Rect(9, 19, 1, 6, InteriorPalette.Steel.Hi);
        c.Line(10, 25, 2, 28, InteriorPalette.Plastic.Mid, 2);
        c.Line(10, 25, 17, 28, InteriorPalette.Plastic.Mid, 2);
        c.Part(0, 28, 3, 2, InteriorPalette.Rubber);
        c.Part(17, 28, 3, 2, InteriorPalette.Rubber);
        c.Rect(9, 28, 3, 2, InteriorPalette.Rubber.Mid);
    }

    private static void OfficeChair(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        ChairBase(c);
        if (look == 1)
        {
            // Tall buttoned leather.
            InteriorMat hide = PickMat(r, 0x5a3424, 0x26242a);
            c.Round(4, 0, 12, 17, hide);
            c.Rect(6, 2, 8, 1, hide.Light);
            for (int y = 5; y < 13; y += 4)
            {
                c.Set(8, y, hide.Deep);
                c.Set(11, y, hide.Deep);
            }

            c.Round(2, 15, 16, 5, hide);
            c.Part(0, 11, 4, 5, hide);
            c.Part(16, 11, 4, 5, hide);
        }
        else if (look == 2)
        {
            // Mesh back on a bent spine, no arms.
            c.Rect(5, 1, 10, 11, InteriorPalette.Plastic.Mid);
            c.Rect(6, 2, 8, 9, Hex(0x1a1c22));
            for (int y = 3; y < 11; y += 2)
            {
                c.Rect(6, y, 8, 1, InteriorPalette.DarkSteel.Mid);
            }

            c.Rect(9, 11, 2, 4, InteriorPalette.Plastic.Light);
            c.Round(3, 14, 14, 5, PickMat(r, 0x2a6a8a, 0x8a5a2a));
        }
        else
        {
            // Someone's coat still over the back and a mug on the seat.
            InteriorMat coat = InteriorPalette.FabricMat(r);
            c.Round(3, 3, 14, 12, InteriorPalette.Plastic);
            c.Round(1, 14, 18, 5, InteriorPalette.Plastic);
            c.Polygon([new(3, 2), new(14, 2), new(17, 8), new(16, 18), new(13, 18), new(13, 9), new(6, 10), new(5, 21), new(1, 20), new(1, 8)], coat.Mid);
            c.Line(4, 3, 13, 3, coat.Light);
            c.Line(3, 9, 2, 19, coat.Dark);
            c.Rect(8, 10, 4, 4, Hex(0xd8d4c8));
            c.Set(12, 11, Hex(0xd8d4c8));
        }

        c.Dust(0, 0, 20, 30, r, 0.25f);
    }

    private static void ToppledChair(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        if (look == 1)
        {
            // A moulded shell chair tipped over, steel legs in the air.
            InteriorMat shell = PickMat(r, 0xc07a30, 0x4a7a9a, 0xd0ccc0);
            c.Line(11, 13, 22, 4, InteriorPalette.Steel.Mid, 2);
            c.Line(14, 18, 25, 11, InteriorPalette.Steel.Dark, 2);
            c.Round(1, 14, 18, 8, shell);
            c.Round(9, 7, 7, 14, shell);
            c.Rect(3, 15, 10, 1, shell.Hi);
        }
        else if (look == 2)
        {
            // Smashed: a seat on two legs and the third lying where it flew.
            InteriorMat wood = InteriorPalette.WoodMat(r);
            c.Polygon([new(5, 11), new(18, 15), new(17, 18), new(4, 14)], wood.Mid);
            c.Line(5, 11, 18, 15, wood.Hi);
            c.Line(6, 14, 5, 21, wood.Dark, 2);
            c.Line(16, 17, 18, 21, wood.Dark, 2);
            c.Line(6, 11, 4, 1, wood.Mid, 2);
            c.Line(11, 13, 10, 5, wood.Mid, 2);
            c.Line(4, 2, 10, 5, wood.Light, 2);
            c.Line(18, 20, 25, 18, wood.Mid, 2);
            c.Set(21, 21, wood.Light);
            c.Set(15, 20, wood.Light);
        }
        else
        {
            // A swivel chair down on its side.
            InteriorMat fab = PickMat(r, 0x3a3d48, 0x4a5a70, 0x5a3a3a);
            c.Round(0, 10, 12, 12, fab);
            c.Round(8, 13, 6, 9, fab);
            c.Rect(13, 16, 7, 2, InteriorPalette.Steel.Mid);
            c.Line(20, 17, 24, 9, InteriorPalette.Plastic.Mid, 2);
            c.Line(20, 17, 24, 20, InteriorPalette.Plastic.Mid, 2);
            c.Line(20, 17, 16, 10, InteriorPalette.Plastic.Light, 2);
            c.Part(23, 7, 3, 3, InteriorPalette.Rubber);
            c.Part(22, 19, 3, 3, InteriorPalette.Rubber);
            c.Part(14, 8, 3, 3, InteriorPalette.Rubber);
        }

        c.Dust(0, 0, 26, 22, r, 0.2f);
    }

    private static void Wheel(PixelCanvas c, int x, int y, int size)
    {
        c.Ellipse(x, y, size, size, InteriorPalette.Rubber.Mid);
        c.Ellipse(x + 2, y + 2, size - 4, size - 4, InteriorPalette.Steel.Dark);
        c.Ellipse(x + 3, y + 3, size - 6, size - 6, Hex(0x2a2c34));
        c.Rect(x + (size / 2), y + 2, 1, size - 4, InteriorPalette.Steel.Light);
        c.Rect(x + 2, y + (size / 2), size - 4, 1, InteriorPalette.Steel.Light);
    }

    private static void Wheelchair(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        if (look == 1)
        {
            // Folded up narrow, one big wheel in front of the other.
            c.Line(6, 3, 10, 22, InteriorPalette.Steel.Mid, 2);
            c.Line(15, 5, 12, 22, InteriorPalette.Steel.Dark, 2);
            c.Part(6, 6, 9, 14, PickMat(r, 0x3a3e48, 0x4a3a3a));
            c.Part(2, 2, 6, 3, InteriorPalette.Plastic);
            c.Part(13, 3, 6, 3, InteriorPalette.Plastic);
            Wheel(c, 7, 18, 14);
            Wheel(c, 2, 20, 14);
        }
        else
        {
            // A plaid blanket and a pillow left in it.
            InteriorMat blanket = PickMat(r, 0x8a3a34, 0x3a6a5a, 0x4a5a8a);
            c.Part(2, 4, 5, 15, InteriorPalette.Plastic);
            c.Part(0, 1, 6, 3, InteriorPalette.Plastic);
            c.Round(4, 8, 9, 8, Mat(0xd8d4c4));
            c.Polygon([new(5, 14), new(20, 16), new(22, 27), new(13, 25), new(8, 20)], blanket.Mid);
            c.Line(8, 15, 14, 24, blanket.Light);
            c.Line(14, 16, 19, 26, blanket.Light);
            c.Line(7, 18, 21, 22, blanket.Dark);
            Wheel(c, 1, 18, 16);
            c.Ellipse(18, 29, 5, 5, InteriorPalette.Rubber.Mid);
            c.Set(20, 31, InteriorPalette.Steel.Mid);
            c.Line(18, 22, 20, 30, InteriorPalette.Steel.Mid);
        }

        c.Dust(0, 0, 24, 34, r, 0.2f);
    }

    private static void Gurney(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        c.Line(8, 22, 54, 30, InteriorPalette.Steel.Dark, 2);
        c.Line(54, 22, 8, 30, InteriorPalette.Steel.Mid, 2);
        c.Part(4, 28, 8, 4, InteriorPalette.Rubber);
        c.Part(50, 28, 8, 4, InteriorPalette.Rubber);
        c.Part(6, 20, 50, 3, InteriorPalette.Steel);
        if (look == 1)
        {
            // Bare mattress, straps unbuckled and the back raised.
            InteriorMat pad = PickMat(r, 0x4a6a7a, 0x3a4a44, 0x6a5a4a);
            c.Part(16, 14, 46, 6, pad);
            c.Polygon([new(1, 6), new(6, 3), new(19, 14), new(15, 19)], pad.Mid);
            c.Line(2, 6, 16, 17, pad.Light);
            foreach (int x in new[] { 28, 44 })
            {
                c.Rect(x, 14, 3, 6, Hex(0x1c1c22));
                c.Rect(x, 19, 3, 6, Hex(0x1c1c22));
                c.Rect(x, 24, 3, 2, InteriorPalette.Steel.Hi);
            }

            c.Ellipse(34, 15, 9, 4, InteriorPalette.Blood.WithAlpha(0.7f));
        }
        else
        {
            // Made up and waiting, with a drip bag on its pole.
            InteriorMat sheet = Mat(0xd8dcd8);
            c.Part(0, 13, 62, 7, sheet);
            c.Part(2, 8, 13, 6, Mat(0xe8e8e0));
            InteriorMat fold = PickMat(r, 0x4a8a6a, 0xb86a3a, 0x5a6a9a);
            c.Part(38, 10, 16, 5, fold);
            c.Rect(40, 12, 12, 1, fold.Light);
            c.Rect(58, 0, 1, 20, InteriorPalette.Steel.Light);
            c.Rect(54, 0, 5, 1, InteriorPalette.Steel.Light);
            c.Part(52, 1, 5, 7, InteriorPalette.Glass);
            c.Line(54, 8, 46, 13, Hex(0x9ac0d4));
        }

        c.Dust(0, 0, 62, 32, r, 0.2f);
    }

    private static void Nightstand(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        if (look == 1)
        {
            // Drawer pulled out with a sock hanging from it.
            c.Part(1, 6, 18, 16, wood);
            c.Part(0, 4, 20, 3, InteriorMat.From(wood.Light));
            c.Rect(3, 9, 14, 6, wood.Deep);
            c.Part(1, 12, 18, 5, wood);
            c.Knob(9, 13, InteriorPalette.Brass.Mid);
            c.Rect(5, 10, 5, 2, Hex(0xd8d4c8));
            c.Rect(13, 11, 3, 8, Hex(0x8a3a44));
            c.Rect(13, 18, 5, 2, Hex(0x8a3a44));
            c.Part(2, 22, 3, 2, wood);
            c.Part(15, 22, 3, 2, wood);
            c.Part(3, 0, 7, 4, InteriorPalette.Glass);
        }
        else if (look == 2)
        {
            // A small round table under a cloth, with a framed photo.
            InteriorMat cloth = InteriorPalette.FabricMat(r);
            c.Polygon([new(1, 9), new(19, 9), new(18, 22), new(14, 19), new(10, 23), new(6, 19), new(2, 22)], cloth.Mid);
            c.Rect(1, 8, 18, 2, cloth.Light);
            c.Line(6, 10, 6, 18, cloth.Dark);
            c.Line(13, 10, 14, 18, cloth.Dark);
            c.Rect(9, 21, 2, 3, wood.Dark);
            c.Part(5, 1, 9, 7, wood);
            c.Rect(7, 3, 5, 3, Hex(0x9ac0d4));
            c.Set(9, 4, Hex(0xc8a080));
        }
        else
        {
            // Two fruit crates stacked, with a candle stub and paperbacks.
            InteriorMat slat = InteriorPalette.WoodMat(r);
            for (int i = 0; i < 2; i++)
            {
                int y = 8 + (i * 8);
                c.Part(1 + i, y, 17, 8, slat);
                c.Rect(3 + i, y + 3, 13, 2, slat.Deep);
            }

            c.Rect(5, 2, 3, 6, Hex(0xe8e0c8));
            c.Set(6, 0, Hex(0xf0a030));
            c.Set(6, 1, Hex(0xf0e060));
            c.Rect(10, 5, 8, 2, InteriorPalette.Pick(r, InteriorPalette.BookColors));
            c.Rect(11, 7, 7, 1, InteriorPalette.Pick(r, InteriorPalette.BookColors));
        }

        c.Dust(0, 0, 20, 24, r, 0.25f);
    }

    private static void WaterCooler(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        InteriorMat body = look == 3 ? InteriorPalette.Plastic : Mat(0xb8bcc0);
        InteriorMat water = Mat(0x6ea0c8);
        c.Part(1, 16, 14, 26, body);
        c.Rect(3, 19, 10, 5, body.Dark);
        c.Rect(4, 26, 3, 3, Hex(0x4a78b0));
        c.Rect(9, 26, 3, 3, Hex(0xb04a46));
        c.Rect(3, 31, 10, 2, InteriorPalette.Steel.Dark);
        if (look == 1)
        {
            // The bottle is gone: a bare funnel and a sleeve of paper cups.
            c.Rect(3, 13, 10, 3, body.Dark);
            c.Rect(5, 14, 6, 2, Hex(0x15171c));
            for (int y = 3; y < 13; y += 3)
            {
                c.Polygon([new(9, y), new(14, y), new(13, y + 3), new(10, y + 3)], Hex(0xe8e4d8));
                c.Rect(9, y, 5, 1, Hex(0xc8c4b8));
            }

            c.Rect(3, 35, 10, 5, body.Dark);
        }
        else if (look == 2)
        {
            // Nearly drunk dry, with cups dropped on the tray.
            c.Round(2, 0, 12, 17, InteriorPalette.Glass);
            c.Rect(5, 0, 6, 2, water.Deep);
            c.Rect(3, 12, 10, 4, water.Mid);
            c.Rect(3, 12, 10, 1, water.Hi);
            c.Rect(3, 3, 1, 8, Hex(0xd8e8f0));
            c.Rect(5, 29, 3, 3, Hex(0xe8e4d8));
            c.Rect(8, 40, 6, 2, Hex(0xe8e4d8));
            c.Rect(3, 35, 10, 5, body.Dark);
        }
        else
        {
            // A dark cabinet model with a green bottle and an open locker below.
            InteriorMat green = Mat(0x5a9a7a);
            c.Round(2, 1, 12, 16, green);
            c.Rect(5, 0, 6, 3, green.Deep);
            c.Rect(3, 4, 1, 10, green.Hi);
            c.Rect(3, 9, 10, 1, green.Dark);
            c.Rect(3, 34, 10, 7, Hex(0x15171c));
            c.Rect(4, 36, 3, 5, Hex(0x8ab4cc));
            c.Rect(8, 37, 3, 4, Hex(0xc07a38));
        }

        c.Dust(0, 0, 16, 42, r, 0.25f);
    }

    private static void Pew(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(5, 2, 58, 15, InteriorMat.From(wood.Mid.Shadowed(0.1f)));
        c.Rect(6, 3, 56, 2, wood.Light);
        c.Part(5, 15, 58, 4, wood);
        c.Rect(6, 16, 56, 1, wood.Hi);
        c.Part(5, 19, 58, 5, InteriorMat.From(wood.Dark));
        foreach (int x in new[] { 0, 61 })
        {
            c.Part(x, 2, 7, 24, wood);
            c.Round(x, 0, 7, 5, wood);
        }

        if (look == 1)
        {
            // Carved panels along the back, with hymn books and a hat left behind.
            for (int x = 9; x < 58; x += 13)
            {
                c.Rect(x, 6, 10, 8, wood.Dark);
                c.Rect(x + 2, 8, 6, 4, wood.Mid);
            }

            c.Part(14, 12, 6, 4, Mat(0x6a2a30));
            c.Part(21, 13, 6, 3, Mat(0x2a3a5a));
            c.Rect(43, 13, 11, 2, Hex(0x2a2a30));
            c.Round(45, 9, 7, 5, Mat(0x3a3a42));
        }
        else if (look == 3)
        {
            // Plank backed, with kneeling cushions and a dropped candle.
            for (int x = 8; x < 60; x += 5)
            {
                c.Rect(x, 5, 1, 10, wood.Dark);
            }

            foreach (int x in new[] { 12, 30, 47 })
            {
                c.Part(x, 20, 11, 5, PickMat(r, 0x6a2a30, 0x2a4a3a, 0x3a3a6a));
                c.Rect(x + 2, 22, 7, 1, InteriorPalette.Brass.Mid);
            }

            c.Rect(53, 14, 8, 2, Hex(0xe8e0c8));
            c.Set(61, 14, Hex(0x2a2224));
        }
        else if (look == 4)
        {
            // A length of the back kicked out, splinters on the seat and a coat left over the end.
            c.Rect(18, 3, 17, 11, wood.Deep);
            c.Polygon([new(18, 3), new(23, 3), new(20, 9)], wood.Mid);
            c.Polygon([new(35, 14), new(29, 14), new(35, 6)], wood.Mid);
            c.Line(21, 13, 33, 10, wood.Light);
            c.Line(24, 15, 30, 17, wood.Hi);
            InteriorMat coat = PickMat(r, 0x4a5a44, 0x5a3a34, 0x34405a);
            c.Polygon([new(50, 1), new(62, 0), new(64, 17), new(57, 24), new(52, 18)], coat.Mid);
            c.Line(53, 3, 56, 18, coat.Dark);
            c.Line(60, 2, 62, 15, coat.Light);
        }
        else if (look == 5)
        {
            // Left for somebody: wilted flowers, a framed picture and three candles.
            c.Part(26, 6, 12, 11, InteriorPalette.Brass);
            c.Rect(28, 8, 8, 7, Hex(0xb8a890));
            c.Rect(30, 9, 4, 3, Hex(0x6a4a3a));
            foreach (int x in new[] { 12, 17, 45 })
            {
                c.Rect(x, 9, 3, 7, Hex(0xe8e0c8));
                c.Set(x + 1, 8, Hex(0xf0a030));
            }

            c.Line(41, 17, 55, 13, Hex(0x4a6a3a));
            c.Ellipse(53, 10, 5, 5, Hex(0xc8a0a0));
            c.Ellipse(49, 11, 5, 4, Hex(0xd8d0b0));
            c.Ellipse(57, 13, 4, 4, Hex(0x9a6a7a));
        }
        else
        {
            // Split back and a blanket where somebody slept.
            c.Line(24, 3, 30, 9, wood.Deep);
            c.Line(30, 9, 27, 14, wood.Deep);
            c.Line(25, 3, 31, 9, wood.Light);
            InteriorMat blanket = InteriorPalette.FabricMat(r);
            c.Polygon([new(34, 11), new(46, 9), new(58, 12), new(60, 24), new(52, 22), new(50, 17), new(34, 17)], blanket.Mid);
            c.Line(35, 11, 46, 10, blanket.Light);
            c.Line(46, 10, 57, 12, blanket.Light);
            c.Line(52, 14, 55, 21, blanket.Dark);
            c.Round(8, 10, 14, 6, Mat(0xc8c0b0));
        }

        c.Dust(0, 0, 68, 26, r, 0.25f);
    }

    private static void SchoolDesk(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        InteriorMat steel = InteriorPalette.DarkSteel;
        c.Rect(3, 11, 2, 13, steel.Mid);
        c.Rect(21, 11, 2, 13, steel.Mid);
        c.Rect(3, 19, 20, 1, steel.Dark);
        c.Part(1, 7, 24, 5, wood);
        c.Rect(2, 8, 22, 1, wood.Hi);
        if (look == 1)
        {
            // The lid propped open on a jumble.
            c.Polygon([new(3, 7), new(5, 0), new(23, 0), new(23, 7)], wood.Dark);
            c.Rect(5, 1, 17, 1, wood.Light);
            c.Rect(5, 5, 7, 2, Hex(0xe8e4d4));
            c.Rect(14, 4, 6, 3, InteriorPalette.Pick(r, InteriorPalette.BookColors));
        }
        else if (look == 2)
        {
            // A stack of exercise books and a satchel on the hook.
            for (int i = 0; i < 3; i++)
            {
                c.Rect(4 + i, 5 - (i * 2), 10, 2, InteriorPalette.Pick(r, InteriorPalette.BookColors));
            }

            c.Line(15, 6, 21, 4, Hex(0xe0b830));
            InteriorMat bag = PickMat(r, 0x8a3a34, 0x3a5a8a);
            c.Round(15, 12, 9, 9, bag);
            c.Rect(17, 15, 5, 1, bag.Light);
        }
        else if (look == 3)
        {
            // A drawing and spilled crayons.
            c.Rect(5, 4, 11, 4, Hex(0xe8e4d4));
            c.Ellipse(6, 4, 4, 4, Hex(0xe8c040));
            c.Rect(11, 6, 4, 1, Hex(0x4a8a4a));
            c.Rect(17, 6, 4, 1, Hex(0xb8352c));
            c.Rect(19, 4, 4, 1, Hex(0x3a6aa8));
            c.Rect(16, 23, 4, 1, Hex(0xe08030));
        }
        else
        {
            // A chair set upside down on the desk for the night.
            c.Line(7, 3, 7, 0, steel.Light, 1);
            c.Line(18, 3, 18, 0, steel.Light, 1);
            c.Part(5, 3, 16, 4, InteriorPalette.WoodMat(r));
        }

        c.Dust(0, 0, 26, 24, r, 0.2f);
    }
}
