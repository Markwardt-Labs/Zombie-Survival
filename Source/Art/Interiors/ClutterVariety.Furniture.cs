namespace Markwardt.ZombieSurvival;

internal static partial class ClutterVariety
{
    private static void PlantStand(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        if (look == 3)
        {
            // A spider plant on a stool, its runners hanging.
            c.Part(3, 26, 16, 4, wood);
            c.Part(4, 30, 3, 14, wood);
            c.Part(15, 30, 3, 14, wood);
            c.Rect(6, 37, 10, 1, wood.Dark);
            c.Part(6, 17, 10, 9, Mat(0x6a7a8a));
            Color[] greens = [Hex(0x5a8a4a), Hex(0x7aaa5a), Hex(0xa8c878), Hex(0x3a6a3a)];
            for (int i = 0; i < 13; i++)
            {
                int tip = r.RandiRange(0, 21);
                int top = r.RandiRange(5, 14);
                int fall = top + r.RandiRange(4, 16);
                Color green = InteriorPalette.Pick(r, greens);
                int mid = (11 + tip) / 2;
                c.Line(11, 18, mid, top, green);
                c.Line(mid, top, tip, fall, green);
            }
        }
        else if (look == 4)
        {
            // Whatever it was, nobody watered it.
            c.Part(8, 28, 6, 14, wood);
            c.Part(4, 40, 14, 4, wood);
            c.Part(3, 26, 16, 3, wood);
            c.Round(5, 16, 12, 11, Mat(0x7a8a98));
            c.Rect(6, 17, 10, 2, Hex(0x3a2c24));
            Color dry = Hex(0x9a7a4a);
            foreach ((int x, int y) in new[] { (1, 12), (4, 3), (10, 0), (16, 5), (20, 13), (7, 8), (15, 11) })
            {
                c.Line(11, 17, x, y, Hex(0x6a5236));
                c.Rect(x, y, 2, 3, dry);
                c.Set(x + 1, y + 3, Hex(0xb89a60));
            }

            c.Rect(2, 43, 3, 1, dry);
            c.Rect(18, 42, 2, 1, dry);
        }
        else
        {
            // A rubber plant with broad glossy leaves in a deep pot.
            InteriorMat leaf = Mat(0x3a6a42);
            InteriorMat clay = Mat(0x9a5a3c);
            c.Line(11, 32, 10, 6, Hex(0x5a4a30), 2);
            foreach ((int x, int y, int w) in new[] { (1, 24, 10), (12, 20, 10), (0, 15, 10), (12, 11, 9), (2, 6, 9), (9, 0, 8), (11, 27, 9) })
            {
                c.Ellipse(x, y, w, 6, leaf.Dark);
                c.Ellipse(x, y, w - 1, 5, leaf.Mid);
                c.Line(x + 2, y + 2, x + w - 3, y + 3, leaf.Light);
                c.Set(x + 3, y + 1, leaf.Hi);
            }

            c.Polygon([new(4, 32), new(18, 32), new(16, 44), new(6, 44)], clay.Mid);
            c.Part(3, 31, 16, 4, clay);
            c.Rect(7, 36, 2, 7, clay.Light);
        }

        c.Dust(0, 0, 22, 44, r, 0.1f);
    }

    private static void SmallPlant(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        InteriorMat clay = Mat(0x9a5a3c);
        InteriorMat green = Mat(0x5a8a4a);
        if (look == 3)
        {
            // A round barrel cactus with one bloom.
            c.Round(1, 7, 12, 11, green);
            for (int x = 3; x < 12; x += 3)
            {
                c.Rect(x, 9, 1, 8, green.Dark);
                c.Set(x + 1, 10, Hex(0xe8e0b8));
                c.Set(x + 1, 14, Hex(0xe8e0b8));
            }

            c.Rect(6, 5, 3, 3, Hex(r.Randf() < 0.5f ? 0xe0507a : 0xe8c040));
            c.Part(2, 17, 10, 9, clay);
            c.Rect(1, 17, 12, 2, clay.Light);
        }
        else if (look == 4)
        {
            // A prickly pear of flat paddles.
            c.Round(4, 9, 6, 9, green);
            c.Round(1, 3, 5, 8, green);
            c.Round(8, 5, 6, 7, green);
            c.Round(5, 0, 4, 6, green);
            foreach ((int x, int y) in new[] { (3, 5), (10, 7), (6, 12), (7, 2), (8, 15) })
            {
                c.Set(x, y, Hex(0xe8e0b8));
            }

            c.Rect(10, 3, 2, 2, Hex(0xd84a5a));
            c.Part(2, 17, 10, 9, Mat(0x6a7a8a));
            c.Rect(1, 17, 12, 2, Hex(0x9aaab8));
        }
        else
        {
            // Succulents planted out in an old food tin.
            InteriorMat leaf = Mat(0x7aa08a);
            foreach ((int x, int y) in new[] { (1, 11), (7, 9) })
            {
                c.Line(x + 3, y + 5, x, y + 1, leaf.Mid, 2);
                c.Line(x + 3, y + 5, x + 6, y + 1, leaf.Light, 2);
                c.Line(x + 3, y + 5, x + 3, y - 1, leaf.Mid, 2);
                c.Set(x + 3, y - 2, Hex(0xc87a8a));
            }

            c.Part(2, 15, 10, 11, InteriorPalette.Steel);
            c.Rect(2, 18, 10, 5, InteriorPalette.Pick(r, InteriorPalette.LabelColors));
            c.Rect(4, 20, 6, 1, Hex(0xe8e4d4));
        }
    }

    private static void TallPlant(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        InteriorMat clay = Mat(0x9a5a3c);
        InteriorMat zinc = Mat(0x7a828e);
        if (look == 3)
        {
            // A snake plant of tall banded blades.
            foreach ((int x0, int x1, int top) in new[] { (7, 2, 6), (9, 8, 1), (11, 14, 3), (8, 5, 12), (12, 17, 11), (10, 11, 9) })
            {
                c.Line(x0, 25, x1, top, Hex(0x3a6a42), 3);
                c.Line(x0, 25, x1, top, Hex(0x8aa850));
                for (int y = top + 4; y < 23; y += 5)
                {
                    int x = x1 + (int)MathF.Round((x0 - x1) * (y - top) / (float)(25 - top));
                    c.Set(x, y, Hex(0x25482e));
                }
            }

            c.Part(4, 23, 12, 11, clay);
            c.Rect(3, 23, 14, 2, clay.Light);
        }
        else if (look == 4)
        {
            // A little fig tree in a tub.
            InteriorMat leaf = Mat(0x4f7a3a);
            c.Line(10, 26, 10, 10, Hex(0x6a4a30), 2);
            c.Line(10, 16, 5, 9, Hex(0x6a4a30));
            c.Line(10, 14, 15, 8, Hex(0x6a4a30));
            foreach ((int x, int y) in new[] { (0, 5), (11, 4), (5, 0), (7, 7), (2, 11), (12, 11), (9, 2) })
            {
                c.Ellipse(x, y, 7, 6, leaf.Dark);
                c.Ellipse(x, y, 5, 4, leaf.Mid);
                c.Rect(x + 1, y + 1, 2, 1, leaf.Hi);
            }

            c.Part(3, 25, 14, 9, InteriorPalette.WoodMat(r));
            c.Rect(3, 28, 14, 1, InteriorPalette.DarkSteel.Mid);
        }
        else
        {
            // Drooping and half dead, leaves on the floor.
            InteriorMat sick = Mat(0x8a8a44);
            Color brown = Hex(0x8a6a3a);
            foreach ((int x, int y, int fall, Color color) in new[] { (2, 10, 22, sick.Mid), (17, 8, 20, sick.Dark), (6, 5, 14, sick.Light), (14, 4, 16, brown), (4, 15, 30, brown) })
            {
                c.Line(10, 24, (10 + x) / 2, y - 2, Hex(0x5a4a30));
                c.Line((10 + x) / 2, y - 2, x, y, color, 2);
                c.Line(x, y, x < 10 ? x - 1 : x + 1, Math.Min(fall, 28), color, 2);
            }

            c.Part(5, 23, 11, 11, zinc);
            c.Rect(4, 23, 13, 2, zinc.Light);
            c.Rect(0, 32, 3, 2, brown);
            c.Rect(16, 33, 3, 1, sick.Dark);
        }
    }

    private static void Chair(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        if (look == 3)
        {
            // A spindle back kitchen chair with a bowed top rail.
            c.Round(2, 0, 14, 5, wood);
            for (int x = 4; x < 14; x += 3)
            {
                c.Rect(x, 4, 1, 11, wood.Light);
                c.Rect(x + 1, 4, 1, 11, wood.Dark);
            }

            c.Part(1, 14, 16, 4, wood);
            c.Line(4, 18, 2, 27, wood.Mid, 2);
            c.Line(13, 18, 15, 27, wood.Dark, 2);
            c.Rect(4, 22, 10, 1, wood.Dark);
        }
        else if (look == 4)
        {
            // A folding steel chair.
            InteriorMat seat = PickMat(r, 0x5a6a7a, 0x6a6a5a, 0x7a3a3a);
            c.Line(3, 2, 14, 27, InteriorPalette.Steel.Mid, 2);
            c.Line(14, 15, 4, 27, InteriorPalette.Steel.Dark, 2);
            c.Line(3, 2, 3, 15, InteriorPalette.Steel.Light, 2);
            c.Line(13, 2, 13, 15, InteriorPalette.Steel.Dark, 2);
            c.Part(2, 2, 14, 6, seat);
            c.Part(1, 14, 16, 3, seat);
        }
        else
        {
            // A padded dining chair with a coat left over its back.
            InteriorMat pad = InteriorPalette.FabricMat(r);
            c.Part(3, 1, 12, 16, wood);
            c.Round(5, 3, 8, 10, pad);
            c.Round(1, 14, 16, 5, pad);
            c.Part(2, 19, 3, 9, wood);
            c.Part(13, 19, 3, 9, wood);
            InteriorMat coat = PickMat(r, 0x3a4a62, 0x5a4a3a, 0x6a3a38);
            c.Polygon([new(8, 0), new(17, 1), new(18, 12), new(15, 17), new(13, 8), new(8, 4)], coat.Mid);
            c.Line(9, 1, 16, 2, coat.Light);
            c.Line(15, 5, 16, 14, coat.Dark);
        }

        c.Dust(0, 0, 18, 28, r, 0.2f);
    }

    private static void FallenChair(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        if (look == 3)
        {
            // Broken: the back snapped off and a leg gone.
            c.Part(1, 11, 13, 4, wood);
            c.Line(3, 14, 2, 17, wood.Dark, 2);
            c.Line(11, 14, 13, 17, wood.Dark, 2);
            c.Polygon([new(13, 15), new(20, 6), new(22, 9), new(17, 17)], wood.Mid);
            c.Line(16, 13, 20, 8, wood.Light);
            c.Line(7, 17, 13, 16, wood.Dark, 2);
            c.Line(14, 10, 15, 8, wood.Light);
        }
        else if (look == 4)
        {
            // A steel chair tipped on its back, legs in the air.
            InteriorMat seat = PickMat(r, 0x5a6a7a, 0x6a6a5a, 0x7a3a3a);
            c.Line(3, 16, 5, 4, InteriorPalette.Steel.Mid, 2);
            c.Line(11, 16, 15, 4, InteriorPalette.Steel.Dark, 2);
            c.Part(1, 14, 19, 4, seat);
            c.Part(15, 8, 4, 8, seat);
            c.Rect(5, 7, 9, 1, InteriorPalette.Steel.Dark);
            c.Rect(4, 3, 3, 2, InteriorPalette.Rubber.Mid);
            c.Rect(14, 3, 3, 2, InteriorPalette.Rubber.Mid);
        }
        else
        {
            // A round stool on its side.
            c.Ellipse(1, 4, 8, 13, wood.Deep);
            c.Ellipse(2, 5, 6, 11, wood.Mid);
            c.Ellipse(3, 6, 3, 6, wood.Light);
            c.Line(7, 6, 20, 3, wood.Mid, 2);
            c.Line(7, 14, 20, 16, wood.Dark, 2);
            c.Line(8, 10, 21, 10, wood.Mid, 2);
            c.Line(15, 5, 15, 14, wood.Dark);
        }

        c.Grime(0, 0, 22, 18, r, 0.15f, 0.08f);
    }

    private static void Table(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        InteriorMat dark = InteriorMat.From(wood.Dark);

        void Legs()
        {
            c.Part(4, 14, 5, 16, dark);
            c.Part(55, 14, 5, 16, dark);
        }

        if (look == 3)
        {
            // A checked cloth, a bowl and a jug.
            InteriorMat cloth = PickMat(r, 0xa84a4a, 0x4a6a9a, 0x5a8a5a);
            Legs();
            c.Part(0, 9, 64, 11, Mat(0xd8d4c4));
            for (int x = 2; x < 62; x += 8)
            {
                c.Rect(x, 10, 4, 4, cloth.Mid);
                c.Rect(x + 4, 14, Math.Min(4, 62 - x - 4), 4, cloth.Mid);
            }

            c.Rect(1, 10, 62, 1, Hex(0xf0ece0));
            c.Ellipse(16, 5, 14, 6, Hex(0x7a8aa8));
            c.Ellipse(18, 5, 10, 3, Hex(0x3a4458));
            c.Round(42, 1, 8, 10, Mat(0xc8b890));
            c.Rect(49, 3, 3, 4, Hex(0x9a8a68));
        }
        else if (look == 4)
        {
            // A trestle table with a map spread on it and a candle stuck to the corner.
            c.Line(6, 14, 12, 28, dark.Mid, 3);
            c.Line(14, 14, 8, 28, dark.Dark, 3);
            c.Line(50, 14, 56, 28, dark.Mid, 3);
            c.Line(58, 14, 52, 28, dark.Dark, 3);
            c.Part(0, 9, 64, 7, wood);
            c.Rect(1, 10, 62, 1, wood.Hi);
            c.Polygon([new(12, 11), new(18, 6), new(44, 6), new(48, 11)], Hex(0xd8cca8));
            c.Line(19, 10, 28, 8, Hex(0xa8483a));
            c.Line(28, 8, 40, 9, Hex(0xa8483a));
            c.Rect(30, 6, 1, 5, Hex(0x8a8468));
            c.Rect(24, 7, 3, 2, Hex(0x5a7a8a));
            c.Rect(55, 4, 3, 6, Hex(0xd8d0b0));
            c.Set(56, 2, Hex(0x3a3238));
            c.Rect(54, 9, 5, 1, Hex(0xd8d0b0));
        }
        else
        {
            // A meal left where it was: plates, a pan and a tipped cup.
            Legs();
            c.Rect(9, 20, 46, 2, dark.Dark);
            c.Part(0, 10, 64, 6, wood);
            c.Planks(1, 11, 62, 4, wood, r, 2);
            c.Rect(1, 11, 62, 1, wood.Hi);
            foreach (int x in new[] { 6, 43 })
            {
                c.Ellipse(x, 7, 15, 4, Hex(0xe4e0d4));
                c.Ellipse(x + 3, 8, 9, 2, Hex(0xa89a70));
            }

            c.Part(24, 5, 12, 6, InteriorPalette.DarkSteel);
            c.Rect(36, 6, 7, 2, InteriorPalette.DarkSteel.Dark);
            c.Rect(26, 4, 8, 2, Hex(0x8a5a3a));
            c.Part(57, 7, 6, 4, Mat(0xb8483a));
            c.Rect(22, 12, 8, 2, Hex(0x6a4a30));
        }

        c.Grime(0, 0, 64, 30, r, 0.1f, 0.07f);
        c.Dust(0, 0, 64, 30, r, 0.25f);
    }

    private static void HandTruck(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        InteriorMat frame = look == 4 ? Mat(0xa8342c) : look == 5 ? Mat(0xc0a040) : Mat(0x3a5a8a);

        // The two rails with their grips, the toe plate and a wheel.
        c.Part(3, 2, 3, 38, frame);
        c.Part(9, 2, 3, 38, frame);
        c.Rect(2, 0, 5, 3, InteriorPalette.Rubber.Mid);
        c.Rect(8, 0, 5, 3, InteriorPalette.Rubber.Mid);
        for (int y = 8; y < 36; y += 9)
        {
            c.Rect(5, y, 5, 2, frame.Dark);
        }

        c.Part(6, 38, 14, 3, frame);
        c.Ellipse(1, 35, 9, 9, InteriorPalette.Rubber.Mid);
        c.Ellipse(4, 38, 3, 3, InteriorPalette.Steel.Light);
        if (look == 3)
        {
            // Two boxes strapped on.
            c.Part(5, 25, 14, 13, InteriorPalette.Cardboard);
            c.Rect(11, 25, 2, 13, InteriorPalette.Cardboard.Light);
            c.Part(6, 14, 12, 11, InteriorPalette.Cardboard);
            c.Rect(8, 18, 8, 3, Hex(0xe8e4d4));
            c.Rect(5, 29, 14, 1, Hex(0x2a2224));
        }
        else if (look == 4)
        {
            // A sack slumped on the plate.
            InteriorMat sack = Mat(0xb8a070);
            c.Round(5, 23, 14, 15, sack);
            c.Rect(8, 20, 7, 4, sack.Mid);
            c.Rect(8, 22, 7, 1, Hex(0x5a3a2a));
            c.Rect(8, 29, 8, 4, sack.Dark);
        }
        else
        {
            // A keg held with a strap.
            InteriorMat keg = Mat(0x8a929c);
            c.Round(6, 20, 13, 18, keg);
            c.Rect(7, 23, 11, 2, keg.Dark);
            c.Rect(7, 33, 11, 2, keg.Dark);
            c.Rect(9, 21, 2, 16, keg.Hi);
            c.Rect(3, 28, 16, 2, Hex(0x2a2224));
        }

        c.Grime(0, 0, 20, 44, r, 0.12f, 0.09f);
    }

    private static void MopBucket(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        Color handle = Hex(0x9a7a4c);
        if (look == 3)
        {
            // A yellow wheeled bucket with its wringer.
            InteriorMat yellow = Mat(0xd8b028);
            c.Line(16, 1, 11, 15, handle, 2);
            c.Part(10, 9, 9, 7, InteriorMat.From(yellow.Dark));
            c.Rect(15, 5, 2, 6, InteriorPalette.DarkSteel.Mid);
            c.Part(1, 13, 18, 10, yellow);
            c.Rect(2, 14, 8, 2, Hex(0x3a4a52));
            c.Rect(4, 18, 7, 2, yellow.Deep);
            c.Ellipse(2, 21, 5, 5, InteriorPalette.Rubber.Mid);
            c.Ellipse(13, 21, 5, 5, InteriorPalette.Rubber.Mid);
        }
        else if (look == 4)
        {
            // A zinc pail with a string mop slopped over the side.
            InteriorMat zinc = Mat(0x8a929c);
            c.Line(14, 1, 7, 12, handle, 2);
            c.Polygon([new(2, 12), new(17, 12), new(15, 25), new(4, 25)], zinc.Mid);
            c.Rect(2, 11, 16, 2, zinc.Hi);
            c.Rect(5, 15, 2, 9, zinc.Light);
            c.Rect(13, 15, 2, 9, zinc.Dark);
            for (int x = 4; x < 13; x += 2)
            {
                c.Line(7, 10, x - 2, 14 + r.RandiRange(0, 6), Hex(x % 4 == 0 ? 0xb8b09c : 0x9a9284));
            }
        }
        else
        {
            // A cleaner's caddy of bottles with a cloth over the handle.
            c.Rect(9, 4, 2, 12, InteriorPalette.Plastic.Light);
            c.Rect(6, 4, 8, 2, InteriorPalette.Plastic.Light);
            c.Bottle(2, 6, 14, Hex(0x3a8ab0), true);
            c.Bottle(6, 9, 11, Hex(0xd0a83c), true);
            c.Bottle(12, 7, 13, Hex(0x5a9a5a), true);
            c.Bottle(15, 11, 9, Hex(0xb8483a), true);
            c.Part(0, 17, 20, 9, PickMat(r, 0x3a5a8a, 0x6a6a72, 0xb8403a));
            c.Polygon([new(11, 4), new(17, 5), new(16, 14), new(12, 11)], Hex(0xc8c0a0));
        }

        c.Grime(0, 0, 20, 26, r, 0.12f, 0.08f);
    }

    private static void Broom(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        if (look == 3)
        {
            // A wide yard broom.
            c.Rect(5, 0, 1, 37, wood.Light);
            c.Rect(6, 0, 1, 37, wood.Dark);
            c.Part(0, 36, 12, 4, wood);
            for (int x = 0; x < 12; x += 2)
            {
                c.Rect(x, 40, 1, 4, Hex(0x5a4a38));
                c.Rect(x + 1, 40, 1, 3, Hex(0x8a7048));
            }
        }
        else if (look == 4)
        {
            // A long handled dustpan with its brush clipped on.
            InteriorMat pan = PickMat(r, 0x3a5a8a, 0xb8403a, 0x4a4c56);
            c.Rect(3, 2, 2, 34, InteriorPalette.Steel.Mid);
            c.Rect(2, 0, 4, 4, pan.Mid);
            c.Polygon([new(0, 34), new(9, 34), new(12, 43), new(0, 43)], pan.Mid);
            c.Rect(0, 42, 12, 1, pan.Light);
            c.Rect(8, 8, 1, 22, wood.Mid);
            c.Part(6, 28, 5, 4, wood);
            c.Rect(6, 32, 5, 4, Hex(0xc8a850));
        }
        else
        {
            // A squeegee and a cloth mop stood together.
            c.Line(3, 2, 4, 38, wood.Mid, 2);
            c.Rect(0, 0, 8, 2, InteriorPalette.Rubber.Mid);
            c.Rect(0, 2, 8, 1, InteriorPalette.Steel.Light);
            c.Line(9, 0, 8, 33, InteriorPalette.Steel.Light);
            for (int x = 4; x < 12; x++)
            {
                c.Line(8, 32, x, 39 + r.RandiRange(0, 4), Hex(x % 2 == 0 ? 0xd8d4c4 : 0xa8a494));
            }

            c.Rect(6, 31, 5, 3, InteriorPalette.DarkSteel.Mid);
        }

        c.Dust(0, 0, 12, 44, r, 0.1f);
    }
}
