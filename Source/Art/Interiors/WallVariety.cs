namespace Markwardt.ZombieSurvival;

/// <summary>Further designs of the wall decorations every home and shop repeats: pictures, posters, calendars and clocks. Design 0 stays the original painter. Marks are shapes, never words.</summary>
internal static class WallVariety
{
    private static readonly Dictionary<string, Action<PixelCanvas, RandomNumberGenerator, int>> painters = new()
    {
        ["picture"] = Picture,
        ["poster"] = Poster,
        ["calendar"] = Calendar,
        ["wall_clock"] = Clock,
    };

    private static readonly Color ink = InteriorPalette.Hex(0x3a3340);

    private static readonly Color red = InteriorPalette.Hex(0xa8403c);

    private static readonly Color blue = InteriorPalette.Hex(0x3a5a86);

    private static readonly Color green = InteriorPalette.Hex(0x4e7a46);

    private static readonly Color gold = InteriorPalette.Hex(0xd8b050);

    private static readonly Color skin = InteriorPalette.Hex(0xc8a080);

    private static readonly Color cream = InteriorPalette.Hex(0xd8d0b8);

    /// <summary>How many looks each of these decorations has.</summary>
    public static readonly int Looks = 8;

    /// <summary>Returns whether a prop id has further designs.</summary>
    public static bool Has(string propId)
        => painters.ContainsKey(propId);

    public static void Paint(string propId, PixelCanvas c, RandomNumberGenerator r, int design)
        => painters[propId](c, r, design);

    private static void Picture(PixelCanvas c, RandomNumberGenerator r, int design)
    {
        InteriorMat frame = design % 3 == 0 ? InteriorPalette.DarkSteel : design % 3 == 1 ? InteriorPalette.Brass : InteriorPalette.WoodMat(r);
        c.Part(0, 0, 22, 26, frame);
        c.Rect(2, 2, 18, 22, cream);
        switch (design)
        {
            case 1:
                // A family, three heads over three shoulders.
                c.Rect(4, 4, 14, 18, InteriorPalette.Hex(0x7a8a98));
                foreach ((int x, int y, Color coat) in new[] { (4, 8, blue), (11, 7, red), (8, 13, green) })
                {
                    c.Ellipse(x + 1, y, 5, 5, skin);
                    c.Rect(x + 1, y, 5, 2, InteriorPalette.Hex(0x4a3224));
                    c.Rect(x, y + 5, 7, 4, coat);
                }

                break;
            case 2:
                // A boat on the water.
                c.Rect(4, 4, 14, 10, InteriorPalette.Hex(0xe0b070));
                c.Rect(4, 14, 14, 8, blue);
                c.Polygon([new(7, 15), new(16, 15), new(14, 18), new(9, 18)], ink);
                c.Rect(11, 6, 1, 9, ink);
                c.Polygon([new(12, 7), new(16, 13), new(12, 13)], cream);
                c.Rect(5, 20, 6, 1, InteriorPalette.Hex(0x8ab0c8));
                break;
            case 3:
                // A child's crayon house.
                c.Rect(3, 3, 16, 20, InteriorPalette.Hex(0xe8e4d4));
                c.Rect(6, 13, 8, 7, red);
                c.Polygon([new(4, 13), new(10, 7), new(16, 13)], blue);
                c.Rect(9, 16, 3, 4, ink);
                c.Ellipse(14, 4, 4, 4, gold);
                c.Line(3, 21, 18, 21, green, 2);
                break;
            case 4:
                // An old oval portrait.
                c.Rect(3, 3, 16, 20, InteriorPalette.Hex(0x4a3a30));
                c.Ellipse(5, 5, 12, 16, InteriorPalette.Hex(0xb8a488));
                c.Ellipse(8, 8, 6, 7, skin);
                c.Rect(7, 15, 8, 5, ink);
                c.Rect(8, 7, 6, 2, InteriorPalette.Hex(0x8a8478));
                break;
            case 5:
                // Fruit in a bowl.
                c.Rect(3, 3, 16, 20, InteriorPalette.Hex(0x3e3440));
                c.Ellipse(5, 9, 6, 6, red);
                c.Ellipse(11, 8, 6, 6, gold);
                c.Ellipse(9, 11, 5, 5, green);
                c.Polygon([new(4, 14), new(18, 14), new(15, 19), new(7, 19)], InteriorPalette.Hex(0x9a7448));
                break;
            case 6:
                // A cabin in the snow.
                c.Rect(3, 3, 16, 20, InteriorPalette.Hex(0x5a6a8a));
                c.Rect(3, 17, 16, 6, InteriorPalette.Hex(0xe4e8ee));
                c.Rect(7, 12, 8, 6, InteriorPalette.Hex(0x6a4a34));
                c.Polygon([new(5, 12), new(11, 7), new(17, 12)], InteriorPalette.Hex(0xf0f2f4));
                c.Rect(9, 14, 2, 2, gold);
                c.Polygon([new(3, 17), new(5, 10), new(7, 17)], InteriorPalette.Hex(0x2e4a3a));
                break;
            default:
                // A stitched sampler.
                c.Frame(3, 3, 16, 20, red);
                for (int x = 5; x < 17; x += 3)
                {
                    c.Rect(x, 5, 2, 2, blue);
                    c.Rect(x, 19, 2, 2, blue);
                }

                c.Rect(9, 9, 4, 8, red);
                c.Rect(7, 11, 8, 4, red);
                break;
        }

        c.Rect(2, 2, 18, 1, InteriorPalette.Hex(0x3a2a24).WithAlpha(0.35f));
        if (r.Randf() < 0.25f)
        {
            c.Line(13, 5, 19, 14, InteriorPalette.Hex(0x1c1620));
        }

        c.Dust(0, 0, 22, 26, r, 0.3f);
    }

    private static void Poster(PixelCanvas c, RandomNumberGenerator r, int design)
    {
        Color paper = design switch { 1 => InteriorPalette.Hex(0xd8b848), 2 => cream, 3 => InteriorPalette.Hex(0x9ac0c8), 4 => InteriorPalette.Hex(0x8a3a56), 5 => InteriorPalette.Hex(0x2a2c44), 6 => InteriorPalette.Hex(0xd07a38), _ => InteriorPalette.Hex(0xd0c8b0) };
        c.Rect(0, 0, 22, 32, paper);
        c.Rect(0, 0, 22, 1, paper.Highlighted(0.2f));
        c.Rect(21, 0, 1, 32, paper.Shadowed(0.2f));
        c.Rect(0, 31, 22, 1, paper.Shadowed(0.25f));
        switch (design)
        {
            case 1:
                // The way out: a figure and a thick arrow.
                c.Ellipse(4, 5, 5, 5, ink);
                c.Rect(5, 10, 3, 8, ink);
                c.Line(5, 17, 3, 23, ink, 2);
                c.Line(7, 17, 9, 23, ink, 2);
                c.Rect(10, 13, 7, 3, ink);
                c.Polygon([new(16, 9), new(21, 14), new(16, 19)], ink);
                c.Rect(3, 26, 16, 3, ink);
                break;
            case 2:
                // Somebody's missing: a photograph and lines under it.
                c.Rect(2, 2, 18, 4, red);
                c.Rect(5, 8, 12, 12, InteriorPalette.Hex(0x8a8a90));
                c.Ellipse(8, 9, 6, 7, skin);
                c.Rect(8, 9, 6, 2, ink);
                c.Rect(6, 16, 10, 4, blue);
                Lines(c, r, 22, ink);
                break;
            case 3:
                // Wash your hands.
                c.Rect(4, 10, 6, 10, skin);
                c.Rect(12, 10, 6, 10, skin.Shadowed(0.15f));
                for (int x = 5; x < 18; x += 4)
                {
                    c.Rect(x, 3, 2, 3, blue);
                    c.Rect(x + 1, 7, 1, 2, blue);
                }

                c.Rect(3, 20, 16, 2, blue);
                Lines(c, r, 24, ink);
                break;
            case 4:
                // A band's night out.
                c.Line(6, 22, 15, 5, gold, 2);
                c.Ellipse(3, 17, 10, 9, gold);
                c.Ellipse(6, 20, 3, 3, paper);
                c.Rect(13, 3, 5, 4, gold);
                Lines(c, r, 27, cream);
                break;
            case 5:
                // A film: a moon and a silhouette.
                c.Ellipse(5, 3, 13, 13, InteriorPalette.Hex(0xe8dca8));
                c.Ellipse(9, 10, 5, 6, InteriorPalette.Hex(0x14121c));
                c.Polygon([new(6, 24), new(11, 15), new(17, 24)], InteriorPalette.Hex(0x14121c));
                c.Rect(3, 26, 16, 3, red);
                break;
            case 6:
                // The quarantine mark.
                c.Ellipse(4, 4, 14, 14, ink);
                c.Ellipse(6, 6, 10, 10, paper);
                foreach ((int x, int y) in new[] { (9, 6), (6, 12), (12, 12) })
                {
                    c.Ellipse(x, y, 5, 5, ink);
                }

                c.Ellipse(10, 11, 3, 3, paper);
                c.Rect(3, 22, 16, 4, ink);
                Lines(c, r, 28, ink);
                break;
            default:
                // A sale of fruit and veg.
                c.Rect(2, 2, 18, 7, green);
                c.Ellipse(3, 12, 8, 8, red);
                c.Ellipse(11, 14, 8, 8, gold);
                c.Rect(6, 10, 2, 3, green);
                Lines(c, r, 24, ink);
                break;
        }

        c.Rect(0, 0, 3, 2, InteriorPalette.Hex(0xd8d4b8));
        c.Rect(19, 0, 3, 2, InteriorPalette.Hex(0xd8d4b8));
        if (r.Randf() < 0.35f)
        {
            for (int y = 26; y < 32; y++)
            {
                for (int x = 22 - (y - 25); x < 22; x++)
                {
                    c.Put(x, y, new Color(0, 0, 0, 0));
                }
            }
        }
    }

    private static void Lines(PixelCanvas c, RandomNumberGenerator r, int top, Color color)
    {
        for (int y = top; y < 30; y += 2)
        {
            c.Rect(3, y, r.RandiRange(9, 16), 1, color);
        }
    }

    private static void Calendar(PixelCanvas c, RandomNumberGenerator r, int design)
    {
        Color head = design % 3 == 0 ? blue : design % 3 == 1 ? green : red;
        c.Rect(0, 0, 18, 24, cream);
        c.Rect(17, 0, 1, 24, cream.Shadowed(0.2f));
        c.Rect(0, 23, 18, 1, cream.Shadowed(0.25f));
        c.Rect(0, 0, 18, 3, head);
        c.Set(4, 1, ink);
        c.Set(13, 1, ink);
        switch (design % 4)
        {
            case 0:
                // A beach.
                c.Rect(1, 4, 16, 5, InteriorPalette.Hex(0x7ab0c8));
                c.Rect(1, 9, 16, 3, gold);
                c.Ellipse(3, 4, 3, 3, cream);
                break;
            case 1:
                // A dog.
                c.Rect(1, 4, 16, 8, green);
                c.Ellipse(5, 5, 8, 7, InteriorPalette.Hex(0x9a6a40));
                c.Rect(4, 5, 2, 5, InteriorPalette.Hex(0x6a4428));
                c.Rect(12, 5, 2, 5, InteriorPalette.Hex(0x6a4428));
                c.Set(7, 8, ink);
                c.Set(10, 8, ink);
                c.Rect(8, 10, 2, 1, ink);
                break;
            case 2:
                // A car on a road.
                c.Rect(1, 4, 16, 8, InteriorPalette.Hex(0xc8a888));
                c.Rect(3, 8, 12, 3, red);
                c.Rect(6, 6, 6, 2, red);
                c.Ellipse(4, 10, 3, 3, ink);
                c.Ellipse(11, 10, 3, 3, ink);
                break;
            default:
                // A flower.
                c.Rect(1, 4, 16, 8, InteriorPalette.Hex(0x8a6a8a));
                c.Ellipse(5, 4, 8, 8, InteriorPalette.Hex(0xe0a0b8));
                c.Ellipse(7, 6, 4, 4, gold);
                break;
        }

        c.Rect(5, 13, 8, 1, ink);

        // The days are crossed off up to the day the calendar was left.
        int crossed = (design * 5) + r.RandiRange(0, 3);
        for (int row = 0; row < 4; row++)
        {
            for (int col = 0; col < 7; col++)
            {
                int day = (row * 7) + col;
                c.Set(2 + (col * 2), 16 + (row * 2), day < crossed % 28 ? red : ink.Mixed(cream, 0.3f));
            }
        }

        if (design == 5)
        {
            c.Ellipse(8, 17, 5, 5, red);
            c.Ellipse(9, 18, 3, 3, cream);
        }

        c.Dust(0, 0, 18, 24, r, 0.3f);
    }

    private static void Clock(PixelCanvas c, RandomNumberGenerator r, int design)
    {
        Color rim = design switch { 1 => InteriorPalette.WoodMat(r).Mid, 2 => red, 3 => InteriorPalette.Brass.Mid, 4 => InteriorPalette.Hex(0xc8c8c4), 5 => ink, 6 => blue, _ => InteriorPalette.WoodMat(r).Deep };
        bool square = design is 1 or 5 or 7;
        if (square)
        {
            c.Rect(0, 0, 14, 14, rim.Shadowed(0.3f));
            c.Rect(1, 1, 12, 12, rim);
        }
        else
        {
            c.Ellipse(0, 0, 14, 14, rim.Shadowed(0.3f));
            c.Ellipse(1, 1, 12, 12, rim);
        }

        if (design == 5)
        {
            // A radio clock gone dark.
            c.Rect(2, 4, 10, 6, InteriorPalette.Hex(0x1c2420));
            c.Rect(3, 6, 3, 2, InteriorPalette.Hex(0x3a5a3a));
            c.Rect(8, 6, 3, 2, InteriorPalette.Hex(0x3a5a3a));
            c.Set(7, 6, InteriorPalette.Hex(0x3a5a3a));
            return;
        }

        c.Ellipse(2, 2, 10, 10, design == 6 ? InteriorPalette.Hex(0xe8e4d0) : InteriorPalette.Hex(0xd0c8b0));
        foreach ((int x, int y) in new[] { (7, 3), (7, 10), (3, 7), (10, 7) })
        {
            c.Set(x, y, ink);
        }

        int hour = (design * 5) % 12;
        int minute = r.RandiRange(0, 11);
        if (design != 4)
        {
            c.Line(7, 7, 7 + (int)MathF.Round(MathF.Sin(hour * MathF.PI / 6f) * 2.5f), 7 - (int)MathF.Round(MathF.Cos(hour * MathF.PI / 6f) * 2.5f), ink);
            c.Line(7, 7, 7 + (int)MathF.Round(MathF.Sin(minute * MathF.PI / 6f) * 4f), 7 - (int)MathF.Round(MathF.Cos(minute * MathF.PI / 6f) * 4f), ink);
        }
        else
        {
            // The hands have dropped to the bottom of the glass.
            c.Line(5, 10, 10, 11, ink);
        }

        if (design is 3 or 7)
        {
            c.Line(2, 4, 8, 11, InteriorPalette.Hex(0xf0f0ec));
            c.Line(5, 7, 11, 5, InteriorPalette.Hex(0xf0f0ec));
        }

        c.Set(7, 7, red);
        c.Dust(0, 0, 14, 14, r, 0.3f);
    }
}
