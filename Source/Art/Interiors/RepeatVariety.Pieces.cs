namespace Markwardt.ZombieSurvival;

internal static partial class RepeatVariety
{
    private static void StoneBust(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        InteriorMat stone = PickMat(r, 0xb8b4a8, 0x9a9a9e, 0xc8c0ac);
        c.Part(2, 34, 20, 18, stone);
        c.Rect(0, 32, 24, 3, stone.Light);
        c.Rect(0, 49, 24, 3, stone.Dark);
        if (look == 1)
        {
            // A long haired figure with a laurel, nose long gone.
            c.Polygon([new(2, 32), new(7, 25), new(17, 25), new(22, 32)], stone.Mid);
            c.Round(4, 6, 16, 22, InteriorMat.From(stone.Dark));
            c.Ellipse(7, 8, 10, 15, stone.Mid);
            c.Rect(9, 14, 2, 1, stone.Deep);
            c.Rect(13, 14, 2, 1, stone.Deep);
            c.Rect(10, 19, 4, 1, stone.Deep);
            for (int x = 6; x < 18; x += 3)
            {
                c.Ellipse(x, 7, 4, 3, Hex(0x7a8a4a));
            }
        }
        else
        {
            // Knocked headless, the head lying on the plinth beside the stump.
            c.Polygon([new(3, 32), new(6, 22), new(18, 22), new(21, 32)], stone.Mid);
            c.Polygon([new(9, 22), new(10, 19), new(12, 21), new(15, 18), new(15, 22)], stone.Deep);
            c.Ellipse(11, 24, 13, 9, stone.Dark);
            c.Ellipse(11, 24, 12, 8, stone.Mid);
            c.Rect(15, 27, 1, 2, stone.Deep);
            c.Rect(18, 28, 1, 2, stone.Deep);
        }

        c.Dots(0, 0, 24, 52, Hex(0x6a8a5a), 4, r);
        c.Dust(0, 0, 24, 52, r, 0.25f);
    }

    private static void StandingMirror(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        Color glass = Hex(0x9ab4c0);
        c.Part(1, 53, 8, 5, wood);
        c.Part(13, 53, 8, 5, wood);
        if (look == 1)
        {
            // An oval cheval glass swinging between two posts.
            c.Rect(1, 10, 3, 44, wood.Mid);
            c.Rect(18, 10, 3, 44, wood.Dark);
            c.Ellipse(3, 1, 16, 50, wood.Light);
            c.Ellipse(5, 4, 12, 44, glass);
            c.Line(7, 20, 12, 8, Hex(0xdceaf0), 1);
            c.Line(9, 38, 14, 26, Hex(0xc4d8e0), 1);
            c.Knob(1, 24, InteriorPalette.Brass.Mid);
            c.Knob(18, 24, InteriorPalette.Brass.Mid);
        }
        else
        {
            // Half covered by a sheet thrown over its top.
            c.Part(2, 3, 18, 52, wood);
            c.Rect(5, 6, 12, 46, glass);
            c.Line(7, 44, 15, 32, Hex(0xdceaf0), 1);
            Color sheet = Hex(0xd8d4c4);
            c.Polygon([new(1, 5), new(6, 1), new(18, 1), new(21, 6), new(20, 34), new(15, 22), new(11, 30), new(7, 18), new(2, 26)], sheet);
            c.Line(8, 3, 9, 18, sheet.Darkened(0.18f), 1);
            c.Line(15, 3, 16, 24, sheet.Darkened(0.18f), 1);
        }

        c.Dust(0, 0, 22, 58, r, 0.25f);
    }

    private static void Washer(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        InteriorMat body = InteriorPalette.Enamel;
        c.Part(1, 2, 30, 36, body);
        c.Rect(3, 38, 4, 2, InteriorPalette.DarkSteel.Mid);
        c.Rect(25, 38, 4, 2, InteriorPalette.DarkSteel.Mid);
        c.Rect(2, 10, 28, 1, body.Dark);
        c.Rect(4, 4, 8, 4, body.Dark);
        c.Knob(22, 6, InteriorPalette.Steel.Light);
        c.Ellipse(6, 14, 20, 20, InteriorPalette.Steel.Mid);
        c.Ellipse(9, 17, 14, 14, Hex(0x1c2630));
        if (look == 1)
        {
            // Door swung open, wet washing slumping out.
            c.Ellipse(0, 15, 9, 18, InteriorPalette.Steel.Light);
            c.Ellipse(2, 18, 5, 12, Hex(0x7aa0b0));
            InteriorMat shirt = InteriorPalette.FabricMat(r);
            c.Polygon([new(10, 24), new(22, 22), new(24, 29), new(20, 38), new(15, 33), new(12, 36), new(9, 29)], shirt.Mid);
            c.Line(11, 25, 21, 23, shirt.Light);
            c.Rect(18, 28, 4, 8, Hex(0xd8d4c8));
        }
        else
        {
            // Out of order: a card taped across the dead door and a basket on top.
            c.Ellipse(11, 19, 6, 4, Hex(0x4a5a6a));
            c.Rect(7, 20, 18, 9, Hex(0xe0d8b0));
            c.Line(9, 22, 22, 27, Hex(0xa8322e), 2);
            c.Line(22, 22, 9, 27, Hex(0xa8322e), 2);
            c.Rect(6, 19, 4, 2, Hex(0x8a8a92));
            c.Rect(22, 28, 4, 2, Hex(0x8a8a92));
            c.Part(9, 0, 14, 4, InteriorPalette.Cardboard);
        }

        c.Grime(0, 0, 32, 40, r, 0.1f, 0.07f);
        c.Dust(0, 0, 32, 40, r, 0.2f);
    }

    private static void Tire(PixelCanvas c, int x, int y, int size)
    {
        c.Ellipse(x, y, size, size, InteriorPalette.Rubber.Deep);
        c.Ellipse(x + 1, y + 1, size - 2, size - 2, InteriorPalette.Rubber.Mid);
        c.Ellipse(x + (size / 4), y + (size / 4), size / 2, size / 2, InteriorPalette.Steel.Mid);
        c.Ellipse(x + (size / 3) + 1, y + (size / 3) + 1, (size / 4) + 1, (size / 4) + 1, Hex(0x1c1620));
    }

    private static void TireStack(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        if (look == 1)
        {
            // Two stood on edge and one leaning on them.
            Tire(c, 0, 8, 17);
            Tire(c, 11, 8, 17);
            Tire(c, 6, 13, 17);
        }
        else
        {
            // A short stack with a bare rim and a lug wrench on top.
            for (int i = 0; i < 2; i++)
            {
                int y = 12 + (i * 9);
                c.Round(0, y, 28, 9, InteriorPalette.Rubber);
                c.Rect(3, y + 3, 22, 2, InteriorPalette.Rubber.Dark);
                for (int x = 3; x < 25; x += 3)
                {
                    c.Rect(x, y + 6, 2, 2, InteriorPalette.Rubber.Deep);
                }
            }

            c.Ellipse(4, 5, 20, 9, InteriorPalette.Steel.Dark);
            c.Ellipse(5, 4, 18, 8, InteriorPalette.Steel.Light);
            c.Ellipse(11, 6, 6, 3, Hex(0x1c1620));
            c.Line(2, 11, 24, 2, InteriorPalette.DarkSteel.Hi, 2);
            c.Line(8, 3, 16, 11, InteriorPalette.DarkSteel.Light, 1);
        }

        c.Dust(0, 0, 28, 30, r, 0.3f);
    }

    private static void AmmoCrates(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        InteriorMat olive = PickMat(r, 0x5a6648, 0x6a6a4a);
        Color stencil = Hex(0xe0d070);
        if (look == 1)
        {
            // One crate open on rows of cartridges, its lid stood behind.
            c.Part(5, 0, 28, 14, olive);
            c.Rect(8, 4, 20, 1, stencil);
            c.Part(1, 14, 36, 16, olive);
            c.Rect(3, 16, 32, 5, Hex(0x20241c));
            for (int x = 4; x < 34; x += 3)
            {
                c.Rect(x, 15, 2, 5, InteriorPalette.Brass.Mid);
                c.Rect(x, 14, 2, 2, Hex(0xc87a40));
            }

            c.Rect(8, 25, 14, 1, stencil);
        }
        else
        {
            // Small steel tins heaped on a long box.
            c.Part(0, 18, 38, 12, olive);
            c.Rect(6, 23, 18, 1, stencil);
            c.Rect(28, 22, 4, 3, Hex(0xb8403a));
            foreach ((int x, int y) in new[] { (2, 8), (15, 8), (26, 9), (9, 0) })
            {
                c.Part(x, y, 11, 10, PickMat(r, 0x4a5a34, 0x5f6670));
                c.Rect(x + 3, y - 1 < 0 ? 0 : y - 1, 5, 1, InteriorPalette.DarkSteel.Light);
                c.Rect(x + 2, y + 4, 7, 1, stencil);
            }
        }

        c.Grime(0, 0, 38, 30, r, 0.1f, 0.07f);
        c.Dust(0, 0, 38, 30, r, 0.25f);
    }

    private static void IndoorPuddle(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        int w = c.Width;
        int h = c.Height;
        Color water = new(0.2f, 0.27f, 0.33f, 0.7f);
        Color glint = new(0.82f, 0.9f, 0.96f, 0.6f);
        if (look == 1)
        {
            // Splashes trailing off toward a drip.
            c.Ellipse(0, 3, w / 2, h - 4, water);
            c.Ellipse(w / 2, 2, w / 4, h / 3, water);
            c.Ellipse((3 * w) / 4, h / 2, w / 5, h / 4, water);
            c.Rect(3, h / 2, w / 5, 1, glint);
            c.Set(w - 2, 3, glint);
        }
        else
        {
            // Water through the ceiling: a round pool with rings and fallen plaster.
            c.Ellipse(2, 1, w - 4, h - 2, water);
            c.Ellipse(w / 3, h / 4, w / 3, h / 2, new Color(0.46f, 0.58f, 0.68f, 0.6f));
            c.Ellipse((w / 3) + 2, (h / 4) + 1, (w / 3) - 4, (h / 2) - 2, water);
            for (int i = 0; i < 5; i++)
            {
                c.Rect(r.RandiRange(4, w - 7), r.RandiRange(2, h - 4), r.RandiRange(1, 3), r.RandiRange(1, 2), Hex(0xb8b0a0));
            }
        }
    }

    private static void MedicalScale(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        InteriorMat body = look == 1 ? InteriorPalette.Enamel : InteriorPalette.DarkSteel;
        if (look == 1)
        {
            // A digital scale: a flat deck and a thin post with a lit readout.
            c.Part(0, 39, 16, 5, InteriorPalette.Steel);
            c.Rect(2, 40, 12, 1, InteriorPalette.Rubber.Mid);
            c.Rect(7, 12, 2, 27, body.Dark);
            c.Part(2, 4, 12, 9, body);
            c.Rect(4, 6, 8, 3, Hex(0x1c3028));
            c.Rect(5, 7, 2, 1, Hex(0x4ae06a));
            c.Rect(8, 7, 3, 1, Hex(0x4ae06a));
        }
        else
        {
            // A round dial on a column over a ribbed plate.
            c.Part(1, 38, 14, 6, body);
            c.Rect(3, 39, 10, 1, body.Hi);
            c.Rect(6, 17, 4, 21, InteriorPalette.Steel.Mid);
            c.Rect(6, 17, 1, 21, InteriorPalette.Steel.Hi);
            c.Ellipse(0, 2, 16, 16, body.Mid);
            c.Ellipse(2, 4, 12, 12, Hex(0xe8e4d4));
            c.Rect(8, 5, 1, 2, body.Dark);
            c.Rect(3, 10, 2, 1, body.Dark);
            c.Rect(11, 10, 2, 1, body.Dark);
            c.Line(8, 10, 11, 6, Hex(0xa8322e));
        }

        c.Dust(0, 0, 16, 44, r, 0.25f);
    }
}
