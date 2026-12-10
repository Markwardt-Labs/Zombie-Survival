namespace Markwardt.ZombieSurvival;

/// <summary>Painters for bedroom and bathroom furniture.</summary>
internal static class BedBathProps
{
    public static void Bed(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        InteriorMat cover = InteriorPalette.FabricMat(r);
        InteriorMat sheet = InteriorMat.Hex(0xc9c4b2);
        c.Part(0, 4, 7, 32, wood);
        c.Part(1, 1, 5, 5, InteriorMat.From(wood.Light));
        c.Rect(2, 8, 3, 16, wood.Dark);
        c.Rect(2, 8, 1, 16, wood.Light);
        c.Part(61, 15, 7, 21, wood);
        c.Part(62, 12, 5, 4, InteriorMat.From(wood.Light));
        c.Part(6, 24, 56, 6, wood);
        c.Rect(8, 26, 52, 1, wood.Light);
        c.Part(6, 15, 56, 10, sheet);
        c.Round(7, 7, 18, 10, InteriorMat.Hex(0xd8d4c4));
        c.Rect(10, 9, 11, 1, InteriorMat.Hex(0xd8d4c4).Hi);
        c.Rect(14, 14, 8, 1, InteriorMat.Hex(0xd8d4c4).Dark);
        c.Round(21, 12, 41, 14, cover);
        c.Rect(21, 12, 3, 14, cover.Dark);
        c.Rect(24, 13, 1, 12, cover.Light);
        for (int i = 0; i < 5; i++)
        {
            int x = r.RandiRange(27, 58);
            int y = r.RandiRange(14, 21);
            c.Line(x, y, x + r.RandiRange(2, 5), y + r.RandiRange(-1, 2), cover.Dark);
            c.Line(x + 1, y - 1, x + 4, y - 1, cover.Light);
        }

        c.Rect(23, 22, 38, 2, cover.Dark);
        c.Rect(23, 23, 38, 1, InteriorPalette.Hex(0xd8c898).Shadowed(0.1f));
        c.Rect(21, 20, 40, 1, cover.Dark.Shadowed(0.1f));
        c.Rect(7, 30, 54, 1, wood.Deep);
        c.Part(1, 34, 5, 2, wood);
        c.Part(62, 34, 5, 2, wood);
        if (r.Randf() < 0.4f)
        {
            c.Rect(46, 15, 14, 3, sheet.Light);
        }

        if (r.Randf() < 0.4f)
        {
            c.Rect(34, 17, 4, 3, InteriorPalette.Stain.Mixed(cover.Mid, 0.4f));
        }

        c.Grime(6, 7, 56, 24, r, 0.12f, 0.06f);
        c.Dust(0, 0, 68, 36, r, 0.25f);
    }

    public static void Nightstand(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(0, 6, 20, 16, wood);
        c.Part(0, 5, 20, 3, InteriorMat.From(wood.Light));
        c.Part(2, 9, 16, 7, wood);
        c.Rect(4, 10, 12, 1, wood.Light);
        c.Knob(9, 12, InteriorPalette.Brass.Mid);
        c.Part(2, 17, 16, 4, InteriorMat.From(wood.Dark));
        c.Part(2, 21, 3, 3, wood);
        c.Part(15, 21, 3, 3, wood);
        int kind = r.RandiRange(0, 2);
        if (kind == 0)
        {
            c.Part(10, 0, 8, 6, InteriorPalette.Plastic);
            c.Rect(12, 1, 4, 2, InteriorPalette.Hex(0x3a6a4a));
            c.Set(14, 2, InteriorPalette.Hex(0xc8403a));
        }
        else if (kind == 1)
        {
            c.Part(3, 2, 10, 4, InteriorMat.From(InteriorPalette.Pick(r, InteriorPalette.BookColors)));
            c.Rect(4, 3, 8, 1, InteriorPalette.Hex(0xd0c8a8));
            c.Part(14, 1, 4, 5, InteriorPalette.Glass);
        }
        else
        {
            c.Rect(8, 2, 2, 3, InteriorPalette.Brass.Mid);
            c.Round(4, 0, 10, 3, InteriorMat.Hex(0xb8a888));
        }

        c.Dust(0, 0, 20, 24, r, 0.3f);
    }

    public static void Wardrobe(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(0, 0, 38, 66, wood);
        c.Part(0, 0, 38, 6, InteriorMat.From(wood.Light));
        c.Rect(2, 2, 34, 1, wood.Hi);
        c.Part(0, 59, 38, 7, wood);
        c.Rect(3, 59, 32, 1, wood.Deep);
        bool ajar = r.Randf() < 0.5f;
        c.Part(3, 8, 15, 49, wood);
        if (ajar)
        {
            c.Rect(20, 9, 15, 47, InteriorPalette.Hex(0x16121a));
            c.Rect(20, 16, 15, 1, InteriorPalette.Steel.Dark);
            for (int i = 0; i < 4; i++)
            {
                int x = 21 + (i * 4);
                InteriorMat cloth = InteriorPalette.FabricMat(r);
                c.Line(x + 1, 16, x + 1, 17, InteriorPalette.Steel.Mid);
                c.Rect(x, 17, 3, r.RandiRange(18, 30), cloth.Dark);
                c.Rect(x, 17, 1, 18, cloth.Mid);
            }

            c.Part(31, 8, 5, 49, wood);
            c.Rect(32, 9, 1, 46, wood.Light);
        }
        else
        {
            c.Part(19, 8, 16, 49, wood);
            c.Rect(21, 11, 12, 43, wood.Mid.Shadowed(0.06f));
            c.Frame(21, 11, 12, 43, wood.Dark);
        }

        c.Rect(5, 11, 11, 43, wood.Mid.Shadowed(0.06f));
        c.Frame(5, 11, 11, 43, wood.Dark);
        if (r.Randf() < 0.5f)
        {
            c.Rect(7, 14, 7, 36, InteriorPalette.Glass.Mid);
            c.Line(8, 28, 12, 17, InteriorPalette.Glass.Hi);
            c.Rect(7, 14, 7, 1, InteriorPalette.Glass.Hi);
            c.Frame(6, 13, 9, 38, wood.Dark);
        }

        c.Knob(15, 30, InteriorPalette.Brass.Mid);
        if (!ajar)
        {
            c.Knob(21, 30, InteriorPalette.Brass.Mid);
        }

        c.Knob(17, 61, InteriorPalette.Brass.Mid);
        c.Part(2, 63, 4, 3, InteriorMat.From(wood.Dark));
        c.Part(32, 63, 4, 3, InteriorMat.From(wood.Dark));
        c.Dust(0, 0, 38, 66, r, 0.2f);
    }

    public static void Dresser(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(0, 10, 44, 24, wood);
        c.Part(0, 8, 44, 4, InteriorMat.From(wood.Light));
        c.Rect(1, 9, 42, 1, wood.Hi);
        for (int i = 0; i < 3; i++)
        {
            int y = 13 + (i * 7);
            c.Part(2, y, 40, 7, wood);
            c.Rect(4, y + 1, 36, 1, wood.Light);
            c.Rect(3, y + 5, 38, 1, wood.Dark);
            c.Knob(11, y + 3, InteriorPalette.Brass.Mid);
            c.Knob(31, y + 3, InteriorPalette.Brass.Mid);
        }

        c.Part(2, 34, 4, 4, InteriorMat.From(wood.Dark));
        c.Part(38, 34, 4, 4, InteriorMat.From(wood.Dark));
        if (r.Randf() < 0.55f)
        {
            c.Part(15, 0, 14, 9, InteriorPalette.Brass);
            c.Rect(17, 2, 10, 5, InteriorPalette.Glass.Mid);
            c.Line(18, 6, 22, 2, InteriorPalette.Glass.Hi);
        }
        else
        {
            c.Part(6, 3, 8, 6, InteriorMat.From(InteriorPalette.Pick(r, InteriorPalette.PaintColors)));
            c.Part(30, 4, 5, 5, InteriorPalette.Glass);
            c.Rect(36, 5, 4, 4, InteriorPalette.Hex(0xc8b890));
        }

        c.Dust(0, 0, 44, 38, r, 0.3f);
    }

    public static void Toilet(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat porc = InteriorMat.From(InteriorPalette.Pick(r, [InteriorPalette.Hex(0xc8c8c0), InteriorPalette.Hex(0xb8b4a0), InteriorPalette.Hex(0xa0b4b0)]));
        c.Part(3, 0, 14, 12, porc);
        c.Part(2, 0, 16, 3, porc);
        c.Rect(13, 4, 3, 2, InteriorPalette.Steel.Mid);
        c.Set(13, 4, InteriorPalette.Steel.Hi);
        c.Part(1, 11, 18, 6, porc);
        c.Rect(3, 12, 14, 3, porc.Dark);
        c.Rect(3, 12, 14, 1, porc.Hi);
        c.Part(4, 17, 12, 8, porc);
        c.Part(5, 25, 10, 5, porc);
        c.Rect(7, 27, 6, 1, porc.Dark);
        c.Dots(4, 12, 12, 16, InteriorPalette.Stain, 3, r);
        c.Dust(0, 0, 20, 30, r, 0.3f);
    }

    public static void Bathtub(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat porc = InteriorMat.From(InteriorPalette.Pick(r, [InteriorPalette.Hex(0xc8c8c0), InteriorPalette.Hex(0xb8b4a0), InteriorPalette.Hex(0xa0b4b0)]));
        c.Part(0, 4, 60, 6, porc);
        c.Rect(2, 5, 56, 1, porc.Hi);
        c.Rect(2, 8, 56, 1, porc.Dark);
        c.Part(1, 10, 58, 14, porc);
        c.Part(5, 13, 50, 8, InteriorMat.From(porc.Mid.Shadowed(0.05f)));
        c.Rect(7, 14, 46, 1, porc.Light);
        for (int x = 3; x < 58; x += 2)
        {
            c.Set(x, 24, porc.Deep);
        }

        c.Part(3, 24, 6, 4, InteriorPalette.Brass);
        c.Part(51, 24, 6, 4, InteriorPalette.Brass);
        c.Rect(5, 0, 2, 5, InteriorPalette.Steel.Mid);
        c.Rect(3, 0, 6, 2, InteriorPalette.Steel.Mid);
        c.Rect(3, 0, 6, 1, InteriorPalette.Steel.Hi);
        c.Knob(10, 2, InteriorPalette.Hex(0x4a78b0));
        c.Rect(44, 1, 12, 4, InteriorMat.From(InteriorPalette.Pick(r, InteriorPalette.PaintColors)).Mid);
        c.Rect(44, 1, 12, 1, InteriorPalette.Hex(0xd8d0c0));
        c.Rect(48, 5, 8, 4, InteriorMat.From(InteriorPalette.Pick(r, InteriorPalette.PaintColors)).Dark);
        c.Dots(2, 5, 56, 20, InteriorPalette.Hex(0x5a6a40), 5, r);
        c.Dust(0, 0, 60, 28, r, 0.3f);
    }

    public static void BathSink(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat porc = InteriorMat.From(InteriorPalette.Pick(r, [InteriorPalette.Hex(0xc8c8c0), InteriorPalette.Hex(0xb8b4a0), InteriorPalette.Hex(0xa0b4b0)]));
        c.Part(8, 14, 8, 18, porc);
        c.Part(5, 31, 14, 5, porc);
        c.Part(0, 6, 24, 9, porc);
        c.Rect(2, 7, 20, 1, porc.Hi);
        c.Rect(3, 9, 18, 3, porc.Dark);
        c.Rect(10, 1, 4, 6, InteriorPalette.Steel.Mid);
        c.Rect(9, 1, 6, 2, InteriorPalette.Steel.Mid);
        c.Rect(9, 1, 6, 1, InteriorPalette.Steel.Hi);
        c.Knob(2, 4, InteriorPalette.Hex(0x4a78b0));
        c.Knob(20, 4, InteriorPalette.Hex(0xb04a46));
        c.Rect(11, 11, 2, 2, porc.Deep);
        c.Dots(2, 8, 20, 6, InteriorPalette.Stain, 2, r);
        c.Dust(0, 0, 24, 36, r, 0.3f);
    }

    public static void MedicineCabinet(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat frame = InteriorMat.Hex(0xc4c6c0);
        c.Part(0, 0, 22, 26, frame);
        c.Rect(3, 3, 16, 20, InteriorPalette.Glass.Mid.Shadowed(0.1f));
        c.Frame(2, 2, 18, 22, frame.Dark);
        c.Line(4, 12, 11, 4, InteriorPalette.Glass.Hi);
        c.Line(5, 17, 15, 5, InteriorPalette.Glass.Light);
        c.Rect(3, 3, 16, 1, InteriorPalette.Glass.Hi);
        c.Rect(3, 21, 16, 2, InteriorPalette.Glass.Dark);
        if (r.Randf() < 0.5f)
        {
            int x = r.RandiRange(8, 13);
            c.Line(x, 6, x + 3, 12, InteriorPalette.Hex(0x1c2024));
            c.Line(x + 3, 12, x + 1, 18, InteriorPalette.Hex(0x1c2024));
            c.Line(x + 3, 12, x + 7, 14, InteriorPalette.Hex(0x1c2024));
        }

        c.Rect(18, 12, 1, 3, InteriorPalette.Steel.Dark);
        c.Rect(7, 8, 5, 1, InteriorPalette.Hex(0xa8483a));
        c.Dust(0, 0, 22, 26, r, 0.3f);
    }
}
