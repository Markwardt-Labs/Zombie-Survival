namespace Markwardt.ZombieSurvival;

internal static partial class RepeatVariety
{
    private static void ShoppingCart(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        InteriorMat steel = InteriorPalette.Steel;
        InteriorMat rubber = InteriorPalette.Rubber;
        if (look == 1)
        {
            // Tipped on its side, two wheels in the air and the shopping spilled.
            c.Polygon([new(3, 12), new(20, 9), new(21, 29), new(4, 26)], Hex(0x4a4658));
            for (int y = 13; y < 27; y += 3)
            {
                c.Line(4, y, 20, y - 2, steel.Light);
            }

            for (int x = 5; x < 21; x += 4)
            {
                c.Line(x, 11, x + 1, 28, steel.Mid);
            }

            c.Line(20, 9, 24, 5, steel.Dark);
            c.Line(21, 29, 25, 27, steel.Dark);
            c.Part(24, 3, 4, 4, rubber);
            c.Part(25, 24, 4, 4, rubber);
            c.Part(0, 9, 3, 8, Mat(0xb8403a));
            c.Part(10, 24, 5, 6, steel);
            c.Part(17, 25, 7, 5, InteriorPalette.Cardboard);
            c.Rect(18, 27, 5, 1, InteriorPalette.Pick(r, InteriorPalette.LabelColors));
        }
        else if (look == 2)
        {
            // Somebody's whole life: a bedroll, jugs and a tarp piled high.
            c.Round(5, 0, 15, 9, PickMat(r, 0x4a6a4a, 0x7a4a3a, 0x4a5a7a));
            c.Rect(9, 1, 1, 7, Hex(0x2a2224));
            c.Part(18, 2, 6, 10, Mat(0x9fc0cc));
            c.Part(23, 5, 5, 8, Mat(0x8aa8b8));
            c.Polygon([new(5, 8), new(29, 8), new(26, 21), new(8, 21)], Hex(0x4a4658));
            for (int y = 11; y <= 20; y += 3)
            {
                c.Line(6, y, 28, y, steel.Light);
            }

            for (int x = 8; x < 28; x += 5)
            {
                c.Line(x, 8, x, 21, steel.Mid);
            }

            c.Line(1, 3, 6, 10, steel.Dark);
            c.Rect(7, 21, 20, 2, steel.Dark);
            c.Rect(9, 22, 1, 5, steel.Mid);
            c.Rect(24, 22, 1, 5, steel.Mid);
            c.Part(8, 26, 4, 4, rubber);
            c.Part(23, 26, 4, 4, rubber);
        }
        else
        {
            // A small red basket trolley with a pull handle.
            InteriorMat red = PickMat(r, 0xb8403a, 0x3a6a9a, 0x4a8a5a);
            c.Rect(3, 2, 2, 16, steel.Mid);
            c.Rect(1, 1, 8, 3, rubber.Mid);
            c.Polygon([new(5, 11), new(27, 11), new(24, 25), new(8, 25)], red.Mid);
            c.Rect(4, 10, 25, 3, red.Light);
            for (int x = 10; x < 24; x += 4)
            {
                c.Rect(x, 15, 2, 7, red.Deep);
            }

            c.Rect(12, 5, 5, 6, InteriorPalette.Cardboard.Mid);
            c.Rect(18, 3, 4, 8, Hex(0x5a8a5a));
            c.Part(8, 25, 5, 5, rubber);
            c.Part(20, 25, 5, 5, rubber);
        }

        c.Dust(0, 0, 30, 30, r, 0.2f);
    }

    private static void FloorStain(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        Color stain = InteriorPalette.Stain;
        if (look == 1)
        {
            // A run of drips leading away from a small pool.
            c.Ellipse(1, 3, 10, 6, stain.WithAlpha(0.6f));
            c.Ellipse(3, 4, 6, 3, stain.WithAlpha(0.8f));
            int x = 12;
            for (int i = 0; i < 4; i++)
            {
                int y = 3 + r.RandiRange(0, 3);
                c.Rect(x, y, 3 - (i / 2), 2, stain.WithAlpha(0.75f));
                x += 3 + (i / 2);
            }
        }
        else if (look == 2)
        {
            // The pale middle and dark rim of something that dried.
            c.Ellipse(2, 0, 22, 10, stain.WithAlpha(0.65f));
            c.Ellipse(4, 2, 18, 6, stain.WithAlpha(0.25f));
            c.Ellipse(8, 3, 7, 4, stain.WithAlpha(0.45f));
        }
        else
        {
            // A tin of paint that went over, with a boot print through it.
            Color paint = InteriorPalette.Pick(r, [Hex(0x5a7a8a), Hex(0x8a8a5a), Hex(0x8a5a4a)]);
            c.Ellipse(0, 2, 16, 7, paint.WithAlpha(0.85f));
            c.Ellipse(10, 4, 14, 5, paint.WithAlpha(0.85f));
            c.Rect(18, 1, 4, 2, paint.WithAlpha(0.8f));
            c.Ellipse(7, 3, 4, 5, stain.WithAlpha(0.7f));
            c.Rect(12, 4, 2, 3, stain.WithAlpha(0.7f));
        }
    }

    private static void WallMirror(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        Color glass = Hex(0x9fb2b8);
        if (look == 1)
        {
            // A cloth thrown over it, so nobody has to look.
            c.Part(0, 0, 22, 34, wood);
            c.Rect(3, 3, 16, 28, glass);
            InteriorMat cloth = PickMat(r, 0xb8ac98, 0x7a6a8a, 0x8a5a4a);
            c.Polygon([new(0, 0), new(22, 0), new(22, 20), new(17, 27), new(13, 18), new(8, 24), new(0, 17)], cloth.Mid);
            c.Line(4, 1, 6, 18, cloth.Dark);
            c.Line(14, 1, 17, 22, cloth.Dark);
            c.Line(9, 1, 10, 15, cloth.Light);
        }
        else if (look == 2)
        {
            // Half the glass gone, the backing board bare and shards left in the corners.
            c.Part(0, 0, 22, 34, InteriorPalette.Brass);
            c.Rect(3, 3, 16, 28, Hex(0x6a4e34));
            c.Polygon([new(3, 3), new(19, 3), new(19, 9), new(12, 14), new(9, 10), new(3, 19)], glass);
            c.Polygon([new(19, 31), new(10, 31), new(19, 21)], glass.Shadowed(0.1f));
            c.Line(6, 11, 11, 5, glass.Highlighted(0.4f), 2);
            c.Line(6, 24, 15, 24, Hex(0x4a3424));
        }
        else
        {
            // A plain strip frame with snapshots tucked round the edge.
            c.Part(2, 1, 18, 32, InteriorPalette.DarkSteel);
            c.Rect(4, 3, 14, 28, glass);
            c.Line(7, 18, 13, 9, glass.Highlighted(0.4f), 2);
            foreach ((int x, int y) in new[] { (0, 5), (15, 2), (16, 20), (0, 24) })
            {
                c.Rect(x, y, 6, 7, Hex(0xe8e0d0));
                c.Rect(x + 1, y + 1, 4, 4, InteriorPalette.Pick(r, InteriorPalette.LabelColors));
            }
        }

        c.Dust(0, 0, 22, 34, r, 0.3f);
    }

    private static void StonePillar(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        InteriorMat stone = Mat(0x98948a);
        c.Part(0, 76, 26, 8, stone);
        c.Part(0, 0, 26, 10, stone);
        c.Rect(2, 6, 22, 1, stone.Deep);
        if (look == 1)
        {
            // A plain round shaft hung with a faded banner and a guard rope.
            c.Part(5, 10, 16, 66, stone);
            c.Rect(8, 11, 2, 64, stone.Light);
            c.Rect(18, 11, 2, 64, stone.Dark);
            InteriorMat banner = PickMat(r, 0x7a2a30, 0x2a4a6a, 0x3a5a3a);
            c.Polygon([new(7, 16), new(19, 16), new(19, 52), new(13, 46), new(7, 52)], banner.Mid);
            c.Rect(7, 16, 12, 2, InteriorPalette.Brass.Mid);
            c.Ellipse(10, 24, 6, 6, InteriorPalette.Brass.Light);
            c.Rect(5, 62, 16, 2, Hex(0xa89060));
            c.Line(8, 64, 6, 70, Hex(0xa89060));
        }
        else
        {
            // Square, its facing broken away to the brick, with candle stubs at the foot.
            c.Part(3, 10, 20, 66, stone);
            c.Polygon([new(6, 26), new(15, 23), new(20, 34), new(17, 49), new(8, 45)], Hex(0x8a4a34));
            for (int y = 29; y < 46; y += 4)
            {
                c.Rect(8, y, 10, 1, Hex(0xc0b4a4));
                c.Rect(10 + (y % 3 * 2), y - 3, 1, 3, Hex(0xc0b4a4));
            }

            c.Line(15, 23, 18, 11, stone.Deep);
            c.Line(8, 45, 6, 68, stone.Deep);
            foreach (int x in new[] { 2, 7, 20 })
            {
                int tall = r.RandiRange(3, 7);
                c.Rect(x, 76 - tall, 3, tall, Hex(0xe8e0c8));
                c.Set(x + 1, 75 - tall, Hex(0xf0a030));
            }
        }

        c.Dust(0, 0, 26, 84, r, 0.25f);
    }
}
