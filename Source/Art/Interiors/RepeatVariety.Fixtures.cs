namespace Markwardt.ZombieSurvival;

internal static partial class RepeatVariety
{
    private static void ServerRack(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        c.Part(0, 0, 30, 68, InteriorPalette.Plastic);
        c.Rect(2, 68, 5, 2, InteriorPalette.DarkSteel.Deep);
        c.Rect(23, 68, 5, 2, InteriorPalette.DarkSteel.Deep);
        if (look == 1)
        {
            // Closed mesh door with a few lamps showing through.
            c.Rect(3, 3, 24, 62, Hex(0x14161c));
            for (int y = 4; y < 64; y += 3)
            {
                for (int x = 4 + (y % 2); x < 26; x += 3)
                {
                    c.Set(x, y, InteriorPalette.DarkSteel.Mid);
                }
            }

            for (int i = 0; i < 6; i++)
            {
                c.Set(r.RandiRange(5, 24), 8 + (i * 9), i % 3 == 0 ? Hex(0xe0a030) : Hex(0x4ae06a));
            }

            c.Rect(24, 30, 2, 10, InteriorPalette.Steel.Light);
        }
        else if (look == 2)
        {
            // Pulled apart: patch leads hanging in loops.
            for (int row = 0; row < 6; row++)
            {
                int y = 5 + (row * 10);
                c.Part(3, y, 24, 6, InteriorPalette.DarkSteel);
                for (int x = 5; x < 24; x += 4)
                {
                    c.Rect(x, y + 2, 2, 2, Hex(0x14161c));
                }
            }

            foreach (int color in new[] { 0x3a7ac8, 0xd8b030, 0xb8483a, 0x3a9a5a })
            {
                int x0 = r.RandiRange(5, 12);
                int x1 = r.RandiRange(16, 24);
                int y0 = 8 + r.RandiRange(0, 30);
                int low = y0 + r.RandiRange(12, 24);
                c.Line(x0, y0, (x0 + x1) / 2, low, Hex(color));
                c.Line((x0 + x1) / 2, low, x1, y0 + 6, Hex(color));
            }
        }
        else
        {
            // Stripped for parts: empty bays and a drive on the floor of it.
            c.Rect(3, 3, 24, 62, Hex(0x1a1c24));
            c.Rect(4, 3, 1, 62, InteriorPalette.Steel.Dark);
            c.Rect(25, 3, 1, 62, InteriorPalette.Steel.Dark);
            c.Part(5, 6, 20, 8, InteriorPalette.Enamel);
            c.Rect(7, 9, 10, 1, InteriorPalette.DarkSteel.Dark);
            c.Polygon([new(5, 24), new(25, 30), new(24, 36), new(5, 30)], InteriorPalette.DarkSteel.Mid);
            c.Part(5, 48, 20, 7, InteriorPalette.DarkSteel);
            c.Set(22, 51, Hex(0x7a2a2a));
            c.Part(9, 59, 10, 5, InteriorPalette.Steel);
        }

        c.Dust(0, 0, 30, 70, r, 0.25f);
    }

    private static void RadioRack(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        InteriorMat frame = look == 1 ? InteriorPalette.WoodMat(r) : InteriorPalette.DarkSteel;
        c.Rect(1, 2, 3, 64, frame.Mid);
        c.Rect(26, 2, 3, 64, frame.Dark);
        if (look == 1)
        {
            // Open wooden shelves with sets of different ages.
            foreach (int y in new[] { 20, 40, 60 })
            {
                c.Part(0, y, 30, 3, frame);
            }

            c.Round(4, 6, 22, 14, InteriorPalette.WoodMat(r));
            c.Ellipse(7, 9, 9, 9, Hex(0xc8a860));
            c.Rect(18, 11, 5, 1, Hex(0x2a2224));
            c.Rect(18, 14, 5, 1, Hex(0x2a2224));
            c.Part(5, 29, 20, 11, InteriorPalette.Steel);
            c.Rect(7, 31, 9, 4, Hex(0xe8b040));
            c.Knob(19, 32, InteriorPalette.DarkSteel.Dark);
            c.Knob(19, 36, InteriorPalette.DarkSteel.Dark);
            c.Line(8, 29, 22, 22, InteriorPalette.Steel.Light);
            c.Part(6, 50, 9, 10, Mat(0x4a5a3a));
            c.Rect(8, 45, 1, 5, InteriorPalette.Steel.Mid);
            c.Part(17, 53, 8, 7, InteriorPalette.Cardboard);
        }
        else
        {
            // A signal set with a headset on its hook and an aerial lead.
            c.Part(3, 4, 24, 20, Mat(0x4a5a3a));
            c.Rect(6, 7, 11, 6, Hex(0x14201a));
            c.Line(7, 10, 10, 8, Hex(0x4ae06a));
            c.Line(10, 8, 13, 12, Hex(0x4ae06a));
            c.Line(13, 12, 16, 9, Hex(0x4ae06a));
            for (int x = 7; x < 25; x += 6)
            {
                c.Knob(x, 18, InteriorPalette.Steel.Light);
            }

            c.Part(3, 27, 24, 4, InteriorPalette.DarkSteel);
            c.Line(8, 31, 8, 40, InteriorPalette.Rubber.Mid);
            c.Round(5, 40, 6, 8, InteriorPalette.Rubber);
            c.Round(14, 40, 6, 8, InteriorPalette.Rubber);
            c.Line(8, 40, 16, 40, InteriorPalette.Rubber.Light);
            c.Line(22, 24, 18, 62, Hex(0xb8883a));
            c.Part(4, 52, 22, 12, Mat(0x4a4a3a));
            c.Rect(7, 55, 6, 6, Hex(0x2a2a20));
            c.Rect(17, 57, 7, 1, Hex(0xd8d0b0));
        }

        c.Dust(0, 0, 30, 66, r, 0.25f);
    }

    private static void BreakerCabinet(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        InteriorMat body = PickMat(r, 0x6a7a70, 0x7a7e86, 0x5f6670);
        c.Part(0, 0, 46, 66, body);
        c.Rect(2, 66, 6, 2, body.Deep);
        c.Rect(38, 66, 6, 2, body.Deep);
        if (look == 1)
        {
            // Door open on rows of switches, a few thrown.
            c.Rect(4, 4, 30, 58, Hex(0x20222a));
            for (int row = 0; row < 5; row++)
            {
                for (int i = 0; i < 4; i++)
                {
                    int x = 7 + (i * 7);
                    int y = 8 + (row * 11);
                    bool thrown = r.Randf() < 0.25f;
                    c.Part(x, y, 5, 8, InteriorPalette.Plastic);
                    c.Rect(x + 1, thrown ? y + 4 : y + 1, 3, 3, thrown ? Hex(0xc84a34) : Hex(0xd8d8d0));
                }
            }

            c.Part(35, 2, 11, 62, InteriorMat.From(body.Light));
            c.Rect(37, 8, 7, 12, Hex(0xe8e4d4));
            for (int y = 10; y < 19; y += 3)
            {
                c.Rect(38, y, 5, 1, Hex(0x3a3340));
            }
        }
        else
        {
            // A big knife switch, hazard stripes and meters.
            for (int i = 0; i < 2; i++)
            {
                int x = 6 + (i * 20);
                c.Ellipse(x, 6, 14, 14, Hex(0xd8d4c0));
                c.Line(x + 7, 13, x + (i == 0 ? 3 : 11), 9, Hex(0x2a2224));
            }

            c.Part(14, 26, 18, 22, InteriorPalette.DarkSteel);
            c.Line(23, 44, 30, 28, Hex(0xb8352c), 3);
            c.Round(27, 24, 7, 7, Mat(0x2a2a30));
            c.Rect(2, 52, 42, 10, Hex(0xe0b830));
            for (int x = 0; x < 32; x += 9)
            {
                c.Polygon([new(x + 2, 62), new(x + 7, 52), new(x + 11, 52), new(x + 6, 62)], Hex(0x2a2224));
            }
        }

        c.Grime(0, 0, 46, 68, r, 0.1f, 0.07f);
        c.Dust(0, 0, 46, 68, r, 0.25f);
    }

    private static void GearLocker(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        InteriorMat body = PickMat(r, 0x5a6648, 0x5f6670, 0x6a6258);
        c.Rect(2, 64, 5, 2, body.Deep);
        c.Rect(35, 64, 5, 2, body.Deep);
        if (look == 1)
        {
            // One side stands open on a helmet, a vest and boots.
            c.Part(0, 0, 42, 64, body);
            c.Rect(3, 3, 19, 58, Hex(0x20222a));
            c.Rect(3, 16, 19, 2, body.Dark);
            c.Round(6, 7, 13, 10, Mat(0x4a5a34));
            c.Polygon([new(7, 22), new(10, 20), new(12, 24), new(14, 20), new(17, 22), new(18, 40), new(6, 40)], Hex(0x6a6248));
            c.Rect(8, 32, 4, 4, Hex(0x4a4432));
            c.Rect(13, 32, 4, 4, Hex(0x4a4432));
            c.Part(5, 53, 7, 8, Mat(0x2a2420));
            c.Part(13, 53, 7, 8, Mat(0x2a2420));
            for (int y = 6; y < 20; y += 3)
            {
                c.Rect(25, y, 13, 1, body.Deep);
            }

            c.Rect(24, 34, 2, 6, InteriorPalette.Steel.Light);
        }
        else
        {
            // A low pair of lockers with a duffel and an ammunition tin on top.
            c.Part(0, 22, 42, 42, body);
            c.Rect(21, 24, 1, 38, body.Deep);
            c.Rect(5, 28, 12, 2, body.Deep);
            c.Rect(26, 28, 12, 2, body.Deep);
            c.Rect(17, 42, 2, 6, InteriorPalette.Steel.Light);
            c.Rect(23, 42, 2, 6, InteriorPalette.Steel.Light);
            c.Polygon([new(9, 34), new(12, 34), new(12, 39), new(9, 39)], Hex(0xd8d0b0));
            InteriorMat bag = PickMat(r, 0x6a6a44, 0x3a4a5a);
            c.Round(1, 9, 26, 14, bag);
            c.Rect(8, 9, 2, 14, bag.Dark);
            c.Rect(18, 9, 2, 14, bag.Dark);
            c.Part(29, 12, 12, 10, Mat(0x4a5a34));
            c.Rect(32, 15, 6, 2, Hex(0xe0c040));
        }

        c.Grime(0, 0, 42, 66, r, 0.1f, 0.07f);
        c.Dust(0, 0, 42, 66, r, 0.25f);
    }

    private static void BigCrate(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        InteriorMat wood = PickMat(r, 0x9a7a4c, 0x84693f, 0xa88a5a);
        InteriorMat beam = InteriorMat.From(wood.Mid.Shadowed(0.22f));
        if (look == 1)
        {
            // Lid prised off and leaning, straw and tins showing.
            c.Part(0, 12, 42, 36, wood);
            for (int y = 18; y < 46; y += 7)
            {
                c.Rect(2, y, 38, 1, wood.Deep);
            }

            c.Part(0, 12, 5, 36, beam);
            c.Part(37, 12, 5, 36, beam);
            Color straw = Hex(0xd8b860);
            for (int i = 0; i < 40; i++)
            {
                int x = r.RandiRange(2, 38);
                int y = r.RandiRange(8, 13);
                c.Line(x, y, x + r.RandiRange(-3, 3), y - r.RandiRange(1, 3), straw.Darkened(r.RandfRange(0f, 0.3f)));
            }

            c.Part(10, 6, 7, 7, InteriorPalette.Steel);
            c.Part(21, 8, 7, 6, InteriorPalette.Steel);
            c.Polygon([new(40, 47), new(44, 6), new(50, 7), new(47, 47)], beam.Mid);
            c.Line(44, 7, 41, 46, beam.Light);
        }
        else if (look == 2)
        {
            // Plywood shipping case bound with steel straps, arrows up.
            InteriorMat ply = Mat(0xb89a68);
            c.Part(0, 4, 50, 44, ply);
            foreach (int x in new[] { 9, 38 })
            {
                c.Rect(x, 4, 3, 44, InteriorPalette.DarkSteel.Mid);
                c.Rect(x, 4, 1, 44, InteriorPalette.DarkSteel.Hi);
            }

            Color ink = Hex(0x2a2224);
            foreach (int x in new[] { 17, 28 })
            {
                c.Polygon([new(x + 3, 12), new(x + 7, 18), new(x - 1, 18)], ink);
                c.Rect(x + 2, 18, 3, 8, ink);
            }

            c.Rect(15, 30, 20, 2, ink);
            c.Rect(18, 36, 14, 7, Hex(0xe0d8c0));
            c.Rect(20, 38, 10, 1, ink);
            c.Rect(20, 40, 7, 1, ink);
        }
        else
        {
            // A slatted crate under a thrown dust sheet.
            c.Part(2, 8, 46, 40, wood);
            for (int x = 8; x < 46; x += 8)
            {
                c.Rect(x, 10, 2, 36, wood.Deep);
            }

            c.Part(2, 28, 46, 5, beam);
            c.Part(2, 42, 46, 6, beam);
            InteriorMat sheet = PickMat(r, 0xb8b4a4, 0x7a8a96);
            c.Polygon([new(0, 20), new(4, 4), new(18, 1), new(44, 3), new(50, 14), new(49, 34), new(42, 20), new(32, 24), new(22, 15), new(10, 18), new(4, 32)], sheet.Mid);
            c.Line(4, 4, 18, 1, sheet.Hi);
            c.Line(18, 1, 44, 3, sheet.Light);
            c.Line(12, 5, 10, 16, sheet.Dark);
            c.Line(30, 4, 31, 21, sheet.Dark);
            c.Line(45, 8, 47, 30, sheet.Dark);
        }

        c.Grime(0, 0, 50, 48, r, 0.14f, 0.08f);
        c.Dust(0, 0, 50, 48, r, 0.3f);
    }

    private static void ChalkBoard(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        Color chalk = Hex(0xe8e4d4);
        Color yellow = Hex(0xe8c040);
        Color slate = look % 2 == 0 ? Hex(0x20262a) : Hex(0x24342c);
        c.Part(0, 0, 40, 30, wood);
        c.Rect(2, 2, 36, 26, slate);
        if (look == 1)
        {
            // Today's drink: a foaming mug and its price.
            c.Rect(7, 10, 11, 14, chalk);
            c.Rect(9, 12, 7, 10, Hex(0xc89030));
            c.Rect(18, 13, 4, 2, chalk);
            c.Rect(20, 13, 2, 8, chalk);
            c.Rect(18, 19, 4, 2, chalk);
            c.Ellipse(6, 6, 6, 5, chalk);
            c.Ellipse(11, 5, 7, 6, chalk);
            c.Rect(26, 9, 8, 2, yellow);
            c.Rect(26, 18, 3, 5, chalk);
            c.Rect(31, 18, 4, 5, chalk);
            c.Rect(32, 19, 2, 3, slate);
        }
        else if (look == 2)
        {
            // A scoreboard: two columns of tallies.
            c.Rect(19, 4, 1, 22, chalk);
            c.Rect(4, 8, 32, 1, chalk);
            c.Rect(7, 4, 7, 2, yellow);
            c.Rect(25, 4, 7, 2, Hex(0x8ac8e0));
            foreach (int left in new[] { 4, 22 })
            {
                int groups = r.RandiRange(2, 5);
                for (int g = 0; g < groups; g++)
                {
                    int x = left + ((g % 2) * 8);
                    int y = 11 + ((g / 2) * 6);
                    for (int i = 0; i < 4; i++)
                    {
                        c.Rect(x + (i * 2), y, 1, 4, chalk);
                    }

                    c.Line(x - 1, y + 3, x + 7, y, chalk);
                }
            }
        }
        else if (look == 3)
        {
            // A pie of the day, one slice gone.
            c.Rect(10, 4, 20, 2, yellow);
            c.Ellipse(8, 9, 18, 16, chalk);
            c.Ellipse(10, 11, 14, 12, Hex(0xc87a40));
            c.Polygon([new(17, 17), new(27, 11), new(27, 21)], slate);
            c.Line(17, 17, 10, 13, chalk);
            c.Line(17, 17, 13, 23, chalk);
            c.Rect(30, 12, 5, 1, chalk);
            c.Rect(30, 16, 5, 1, chalk);
            c.Rect(30, 20, 4, 1, chalk);
        }
        else
        {
            // Half wiped, then a map sketched over it with a cross.
            c.Rect(4, 5, 16, 9, slate.Lightened(0.12f));
            c.Line(5, 22, 14, 18, chalk);
            c.Line(14, 18, 17, 9, chalk);
            c.Line(17, 9, 27, 12, chalk);
            c.Rect(8, 24, 5, 2, chalk.Darkened(0.35f));
            c.Line(28, 8, 34, 14, Hex(0xe0605a), 2);
            c.Line(34, 8, 28, 14, Hex(0xe0605a), 2);
            c.Ellipse(3, 20, 5, 5, chalk);
        }

        c.Dots(2, 2, 36, 26, slate.Highlighted(0.14f), 20, r);
        c.Dust(2, 2, 36, 26, r, 0.2f);
    }

    private static void MenuBoard(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        if (look == 1)
        {
            // Lit panels with pictures of the food.
            c.Part(0, 0, 56, 30, InteriorPalette.DarkSteel);
            for (int i = 0; i < 3; i++)
            {
                int x = 2 + (i * 18);
                c.Rect(x, 3, 16, 20, i == 1 ? Hex(0xe8dca8) : Hex(0xd8d4c0));
                c.Rect(x + 2, 25, 12, 2, Hex(0xe8c040));
            }

            c.Round(4, 8, 12, 5, Mat(0xc88a40));
            c.Rect(4, 12, 12, 2, Hex(0x4a8a3a));
            c.Round(4, 14, 12, 5, Mat(0xc88a40));
            c.Polygon([new(23, 9), new(33, 9), new(31, 20), new(25, 20)], Hex(0xb8352c));
            for (int x = 24; x < 33; x += 2)
            {
                c.Rect(x, 5, 1, 4, Hex(0xe8b840));
            }

            c.Polygon([new(41, 10), new(50, 10), new(48, 20), new(43, 20)], Hex(0x3a78b0));
            c.Rect(46, 5, 1, 5, Hex(0xc84a4a));
        }
        else if (look == 2)
        {
            // Black letter board, white tiles with prices in a column, some fallen out.
            c.Part(0, 0, 56, 30, InteriorPalette.Steel);
            c.Rect(2, 2, 52, 26, Hex(0x15161c));
            for (int row = 0; row < 5; row++)
            {
                int y = 4 + (row * 5);
                int x = 5;
                while (x < 34)
                {
                    int word = r.RandiRange(2, 6);
                    for (int i = 0; i < word && x < 38; i++, x += 3)
                    {
                        if (r.Randf() < 0.9f)
                        {
                            c.Rect(x, y, 2, 3, Hex(0xe8e8e0));
                        }
                    }

                    x += 3;
                }

                c.Rect(44, y, 2, 3, Hex(0xe8c040));
                c.Rect(48, y, 2, 3, Hex(0xe8c040));
            }
        }
        else
        {
            // Wooden slats on hooks, one hanging by a single nail.
            c.Rect(2, 2, 52, 2, InteriorPalette.DarkSteel.Mid);
            for (int i = 0; i < 3; i++)
            {
                int y = 6 + (i * 8);
                if (i == 2)
                {
                    c.Polygon([new(5, y), new(48, y + 2), new(48, y + 8), new(5, y + 6)], wood.Mid);
                    c.Line(10, y + 3, 40, y + 4, wood.Deep);
                    continue;
                }

                c.Rect(10, y - 3, 1, 3, InteriorPalette.Steel.Dark);
                c.Rect(45, y - 3, 1, 3, InteriorPalette.Steel.Dark);
                c.Part(5, y, 46, 7, wood);
                c.Rect(9, y + 3, r.RandiRange(14, 26), 1, Hex(0xe8dcb8));
                c.Rect(40, y + 2, 6, 3, Hex(0xe8dcb8));
            }
        }

        c.Dust(0, 0, 56, 30, r, 0.2f);
    }

    private static void ShopSign(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        Color gold = Hex(0xe8d070);
        if (look == 1)
        {
            // An oval board with a loaf.
            InteriorMat rim = PickMat(r, 0x6a3a2a, 0x2a4a3a);
            c.Ellipse(1, 0, 38, 16, rim.Dark);
            c.Ellipse(3, 1, 34, 14, rim.Mid);
            c.Ellipse(10, 4, 20, 10, Hex(0xc88a40));
            for (int x = 15; x < 27; x += 4)
            {
                c.Line(x, 6, x + 2, 9, Hex(0xe8c890));
            }

            c.Rect(5, 7, 3, 2, gold);
            c.Rect(32, 7, 3, 2, gold);
        }
        else if (look == 2)
        {
            // Pressed tin with three bottles.
            InteriorMat tin = PickMat(r, 0xd8d0b8, 0xb8d0c8);
            c.Part(0, 1, 40, 14, tin);
            c.Rect(2, 3, 36, 1, Hex(0xa8403c));
            c.Rect(2, 12, 36, 1, Hex(0xa8403c));
            for (int i = 0; i < 3; i++)
            {
                int x = 10 + (i * 8);
                Color glass = i == 0 ? Hex(0x3a6a4a) : i == 1 ? Hex(0x8a5a2a) : Hex(0x3a5a86);
                c.Rect(x, 7, 5, 5, glass);
                c.Rect(x + 1, 4, 3, 3, glass);
            }

            foreach (int x in new[] { 2, 37 })
            {
                c.Set(x, 2, InteriorPalette.Steel.Dark);
                c.Set(x, 13, InteriorPalette.Steel.Dark);
            }

            c.Dots(0, 1, 40, 14, Hex(0x8a5a3a), 7, r);
        }
        else
        {
            // A scrolled iron bracket holding a shield with a key.
            c.Rect(0, 0, 40, 2, InteriorPalette.DarkSteel.Mid);
            c.Line(0, 8, 8, 1, InteriorPalette.DarkSteel.Light);
            c.Rect(14, 2, 1, 2, InteriorPalette.DarkSteel.Light);
            c.Rect(28, 2, 1, 2, InteriorPalette.DarkSteel.Light);
            InteriorMat field = PickMat(r, 0x2a2a44, 0x6a2a30);
            c.Polygon([new(10, 3), new(33, 3), new(31, 11), new(21, 16), new(12, 11)], field.Mid);
            c.Rect(11, 4, 21, 1, gold);
            c.Ellipse(14, 6, 6, 6, gold);
            c.Ellipse(16, 8, 2, 2, field.Mid);
            c.Rect(20, 8, 9, 2, gold);
            c.Rect(26, 10, 1, 2, gold);
            c.Rect(28, 10, 1, 2, gold);
        }
    }

    private static void Extinguisher(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        InteriorMat red = Mat(0xa8322e);
        if (look == 1)
        {
            // Carbon dioxide bottle with its black horn.
            c.Round(0, 5, 7, 17, red);
            c.Rect(2, 2, 3, 3, InteriorPalette.Steel.Mid);
            c.Rect(0, 1, 6, 2, InteriorPalette.DarkSteel.Mid);
            c.Line(5, 3, 8, 8, InteriorPalette.Rubber.Mid);
            c.Polygon([new(7, 8), new(9, 8), new(10, 17), new(6, 17)], InteriorPalette.Rubber.Mid);
            c.Rect(1, 11, 5, 4, Hex(0x2a2a30));
        }
        else if (look == 2)
        {
            // A glazed wall cabinet with the glass starred.
            c.Part(0, 1, 10, 21, red);
            c.Rect(2, 3, 6, 15, Hex(0x2a3440));
            c.Rect(3, 7, 4, 10, red.Light);
            c.Rect(4, 5, 2, 2, InteriorPalette.Steel.Light);
            c.Line(2, 4, 7, 10, Hex(0xc4dce8));
            c.Line(5, 7, 3, 11, Hex(0xc4dce8));
            c.Rect(3, 20, 4, 1, Hex(0xd8d0b8));
        }
        else
        {
            // A fire blanket in its pouch with the pull tapes showing.
            c.Part(0, 2, 10, 15, red);
            c.Rect(2, 5, 6, 5, Hex(0xe0dccc));
            c.Rect(3, 7, 4, 1, red.Mid);
            c.Rect(2, 17, 2, 5, Hex(0x2a2a30));
            c.Rect(6, 17, 2, 5, Hex(0x2a2a30));
            c.Rect(0, 2, 10, 1, red.Hi);
        }

        c.Dust(0, 0, 10, 22, r, 0.25f);
    }

    private static void FirstAid(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        if (look == 1)
        {
            // A red box left open and nearly empty.
            InteriorMat red = Mat(0xa8322e);
            c.Part(0, 1, 13, 18, red);
            c.Rect(2, 3, 9, 14, Hex(0xd8d8d0));
            c.Rect(2, 10, 9, 1, Hex(0x8a8a86));
            c.Rect(3, 6, 4, 4, Hex(0xe8e4d4));
            c.Rect(7, 14, 3, 3, Hex(0x3a78b0));
            c.Part(13, 2, 7, 16, red);
            c.Rect(15, 8, 3, 1, Hex(0xe8e8e0));
            c.Rect(16, 7, 1, 3, Hex(0xe8e8e0));
        }
        else
        {
            // A round cornered tin with two latches.
            c.Round(0, 2, 20, 16, Mat(0xdcdcd0));
            c.Rect(8, 5, 4, 10, Hex(0xb8352c));
            c.Rect(5, 8, 10, 4, Hex(0xb8352c));
            c.Rect(3, 17, 3, 3, InteriorPalette.Steel.Mid);
            c.Rect(14, 17, 3, 3, InteriorPalette.Steel.Mid);
            c.Rect(7, 0, 6, 2, InteriorPalette.DarkSteel.Mid);
        }

        c.Dust(0, 0, 20, 20, r, 0.25f);
    }

    private static void WallVent(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        if (look == 1)
        {
            // A square housing with a still fan behind its guard.
            c.Part(6, 0, 16, 14, InteriorPalette.Steel);
            c.Ellipse(8, 1, 12, 12, Hex(0x15171c));
            c.Polygon([new(14, 7), new(11, 2), new(15, 2)], InteriorPalette.DarkSteel.Light);
            c.Polygon([new(14, 7), new(19, 7), new(17, 11)], InteriorPalette.DarkSteel.Light);
            c.Polygon([new(14, 7), new(9, 10), new(9, 6)], InteriorPalette.DarkSteel.Light);
            c.Rect(8, 7, 12, 1, InteriorPalette.Steel.Mid);
            c.Knob(14, 7, InteriorPalette.Steel.Light);
        }
        else
        {
            // The cover hangs by one screw off a dark duct.
            c.Rect(2, 1, 20, 10, Hex(0x101216));
            c.Rect(2, 1, 20, 2, Hex(0x2a2a30));
            c.Polygon([new(6, 2), new(27, 7), new(25, 13), new(4, 8)], InteriorPalette.Steel.Mid);
            c.Line(6, 4, 25, 9, InteriorPalette.Steel.Deep);
            c.Line(5, 6, 24, 11, InteriorPalette.Steel.Deep);
            c.Line(6, 2, 27, 7, InteriorPalette.Steel.Hi);
            c.Set(6, 3, Hex(0x2a2224));
        }

        c.Dust(0, 0, 28, 14, r, 0.25f);
    }

    private static void WallDamage(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        Color dark = Hex(0x1a181e);
        if (look == 1)
        {
            // A spray of bullet holes with chipped plaster round each.
            for (int i = 0; i < 7; i++)
            {
                int x = 1 + (i * 3) + r.RandiRange(0, 3);
                int y = 3 + r.RandiRange(0, 18) - (i % 2 * 2);
                y = Math.Clamp(y, 1, 23);
                c.Ellipse(x, y, 5, 5, Hex(0x9a9284));
                c.Rect(x + 1, y + 1, 3, 3, dark);
                c.Set(x + 4, y + 4, Hex(0x6a6258));
            }
        }
        else if (look == 2)
        {
            // A long crack forking down the wall, its crumbs below.
            c.Line(13, 0, 16, 7, dark);
            c.Line(16, 7, 12, 13, dark);
            c.Line(12, 13, 17, 20, dark);
            c.Line(17, 20, 15, 27, dark);
            c.Line(16, 7, 24, 11, dark);
            c.Line(24, 11, 27, 18, dark);
            c.Line(12, 13, 4, 17, dark);
            c.Polygon([new(12, 12), new(17, 14), new(14, 18)], Hex(0x7a4a3a));
            c.Dots(8, 22, 16, 6, InteriorPalette.Dust, 9, r);
        }
        else
        {
            // Four gouges dragged down through the paint, bloodied.
            for (int i = 0; i < 4; i++)
            {
                int x = 5 + (i * 6);
                c.Line(x + 3, 2 + i, x, 20 + i, dark, 2);
                c.Line(x + 4, 3 + i, x + 2, 18 + i, Hex(0xb5ab98));
            }

            c.Ellipse(3, 18, 8, 6, InteriorPalette.Blood.WithAlpha(0.85f));
            c.Rect(5, 23, 1, 4, InteriorPalette.Blood);
            c.Rect(9, 22, 1, 3, InteriorPalette.Blood);
        }
    }

    private static void SheetedBody(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        if (look == 1)
        {
            // Zipped into a black bag with a paper tag.
            Color bag = Hex(0x2e3038);
            c.Polygon([new(2, 12), new(2, 7), new(6, 4), new(13, 5), new(24, 3), new(34, 6), new(42, 6), new(44, 12), new(24, 13)], bag);
            c.Line(6, 5, 12, 6, Hex(0x5a5e6a));
            c.Line(16, 5, 24, 4, Hex(0x5a5e6a));
            c.Line(6, 8, 40, 9, Hex(0x8a8e96));
            c.Rect(40, 8, 2, 2, Hex(0xc8c8c0));
            c.Rect(35, 10, 5, 3, Hex(0xe8dcb0));
        }
        else if (look == 2)
        {
            // Under a short sheet: a hand slipped out and boots at the end.
            Color sheet = Hex(0xcfcabc);
            c.Polygon([new(2, 11), new(4, 6), new(10, 4), new(16, 7), new(27, 5), new(34, 8), new(34, 13), new(6, 13)], sheet);
            c.Line(10, 5, 15, 7, sheet.Lightened(0.15f));
            c.Line(17, 8, 19, 12, sheet.Darkened(0.15f));
            c.Line(27, 6, 30, 12, sheet.Darkened(0.15f));
            c.Rect(34, 9, 7, 4, Hex(0x3a4a6a));
            c.Rect(40, 7, 5, 6, Hex(0x3a2a20));
            c.Rect(20, 11, 3, 2, Hex(0xb89478));
            c.Rect(22, 13, 4, 1, Hex(0xb89478));
        }
        else
        {
            // A patterned blanket pulled over, bare feet showing.
            InteriorMat blanket = PickMat(r, 0x7a3a34, 0x3a5a6a, 0x5a6a3a);
            c.Polygon([new(2, 12), new(3, 6), new(9, 3), new(16, 6), new(32, 5), new(38, 9), new(38, 13), new(6, 13)], blanket.Mid);
            for (int x = 8; x < 37; x += 6)
            {
                c.Line(x, 6, x + 1, 12, blanket.Light);
            }

            c.Line(5, 9, 37, 10, blanket.Dark);
            c.Rect(38, 9, 4, 3, Hex(0xb89478));
            c.Rect(41, 7, 3, 4, Hex(0xb89478));
            c.Ellipse(14, 8, 9, 4, InteriorPalette.Blood.WithAlpha(0.6f));
        }

        c.Dust(0, 0, 46, 14, r, 0.12f);
    }

    private static void Footprints(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        if (look == 3)
        {
            // Someone limping: one shoe, a dragged toe and drops between.
            for (int i = 0; i < 3; i++)
            {
                int x = 2 + (i * 12);
                Color shoe = InteriorPalette.Blood.WithAlpha(0.85f - (i * 0.2f));
                c.Rect(x, 1, 4, 3, shoe);
                c.Rect(x + 5, 2, 2, 2, shoe);
                c.Rect(x + 1, 7, 7, 1, InteriorPalette.Blood.WithAlpha(0.5f - (i * 0.1f)));
                c.Set(x + 9, 4 + r.RandiRange(0, 2), InteriorPalette.Blood);
            }

            return;
        }

        if (look == 4)
        {
            // A dog went through it.
            for (int i = 0; i < 5; i++)
            {
                int x = 2 + (i * 7);
                int y = 2 + (i % 2 * 4);
                Color paw = InteriorPalette.Blood.WithAlpha(0.85f - (i * 0.12f));
                c.Rect(x, y, 2, 3, paw);
                c.Set(x + 3, y - 1, paw);
                c.Set(x + 4, y + 1, paw);
                c.Set(x + 3, y + 3, paw);
            }

            return;
        }

        for (int i = 0; i < 5; i++)
        {
            int x = 1 + (i * 7);
            int y = 1 + (i % 2 * 5);
            Color blood = InteriorPalette.Blood.WithAlpha(0.85f - (i * 0.12f));
            if (look == 1)
            {
                // Bare feet: heel, arch and toes.
                c.Rect(x, y + 1, 2, 2, blood);
                c.Rect(x + 2, y + 2, 1, 1, blood);
                c.Rect(x + 3, y, 2, 3, blood);
                c.Set(x + 5, y, blood);
                c.Set(x + 5, y + 2, blood);
            }
            else
            {
                // A heavy tread, ridges and a gap at the instep.
                c.Rect(x, y, 2, 4, blood);
                for (int bar = 0; bar < 3; bar++)
                {
                    c.Rect(x + 3 + (bar * 2), y, 1, 4, blood);
                }
            }
        }

        if (r.Randf() < 0.5f)
        {
            c.Dots(0, 0, 36, 10, InteriorPalette.Blood.WithAlpha(0.6f), 3, r);
        }
    }

    private static void DragMarks(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        Color blood = InteriorPalette.Blood;
        int bend = r.RandiRange(-1, 1);
        if (look == 1)
        {
            // Two heel tracks ending in a pool.
            c.Line(0, 2, 30, 3 + bend, blood.WithAlpha(0.55f), 1);
            c.Line(3, 7, 30, 6 + bend, blood.WithAlpha(0.65f), 1);
            c.Ellipse(27, 1, 13, 8, blood.WithAlpha(0.75f));
            c.Ellipse(31, 3, 5, 3, blood.Darkened(0.25f).WithAlpha(0.8f));
        }
        else
        {
            // One broad smear with hand marks clawing alongside.
            c.Line(2, 5, 37, 5 + bend, blood.WithAlpha(0.45f), 4);
            c.Line(6, 5, 32, 5 + bend, blood.Darkened(0.2f).WithAlpha(0.5f), 1);
            foreach (int x in new[] { 9, 22 })
            {
                int y = x == 9 ? 0 : 7;
                c.Rect(x, y + 1, 3, 2, blood.WithAlpha(0.85f));
                for (int finger = 0; finger < 3; finger++)
                {
                    c.Rect(x + 3, y + finger, 2, 1, blood.WithAlpha(finger == 1 ? 0.85f : 0.65f));
                }
            }
        }
    }
}
