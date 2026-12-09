namespace Markwardt.ZombieSurvival;

/// <summary>Further marks people painted or pasted on the walls and billboards of the shut city. Shapes only, never words.</summary>
internal static class StreetTags
{
    // One tag across the wall of StreetStructures.GraffitiWall (70 wide); tag 0 is the original one drawn there.
    public static void Paint(PixelCanvas c, int tag, Color first, Color second)
    {
        switch (tag)
        {
            case 1:
                // The searchers' mark: a cross with a count in each quarter.
                c.Line(20, 10, 50, 36, first, 3);
                c.Line(50, 10, 20, 36, first, 3);
                c.Rect(33, 8, 2, 6, second);
                c.Rect(37, 8, 2, 6, second);
                c.Rect(12, 20, 2, 8, second);
                c.Rect(56, 22, 8, 2, second);
                c.Rect(32, 32, 7, 6, second);
                break;
            case 2:
                // A skull.
                c.Ellipse(24, 8, 22, 20, StreetPalette.Hex(0xd8d4c4));
                c.Rect(29, 24, 12, 8, StreetPalette.Hex(0xd8d4c4));
                c.Ellipse(28, 15, 6, 7, StreetPalette.Soot);
                c.Ellipse(37, 15, 6, 7, StreetPalette.Soot);
                c.Polygon([new(35, 22), new(32, 26), new(38, 26)], StreetPalette.Soot);
                for (int x = 31; x < 40; x += 3)
                {
                    c.Rect(x, 28, 1, 4, StreetPalette.Soot);
                }

                c.Line(12, 30, 22, 24, first, 2);
                c.Line(58, 30, 48, 24, first, 2);
                break;
            case 3:
                // A watching eye.
                c.Polygon([new(10, 22), new(35, 8), new(60, 22), new(35, 36)], first);
                c.Polygon([new(16, 22), new(35, 12), new(54, 22), new(35, 32)], StreetPalette.Hex(0xd8d4c4));
                c.Ellipse(27, 14, 17, 17, second);
                c.Ellipse(31, 18, 9, 9, StreetPalette.Soot);
                c.Set(33, 19, StreetPalette.Hex(0xffffff));
                break;
            case 4:
                // A crown over an arrow.
                c.Polygon([new(16, 26), new(16, 8), new(27, 18), new(35, 6), new(43, 18), new(54, 8), new(54, 26)], first);
                c.Line(12, 34, 52, 34, second, 3);
                c.Polygon([new(50, 28), new(62, 34), new(50, 40)], second);
                break;
            case 5:
                // Fat bubble lettering, three letters' worth of it.
                foreach ((int x, Color paint) in new[] { (8, first), (26, second), (44, first) })
                {
                    c.Ellipse(x, 11, 19, 24, StreetPalette.Soot);
                    c.Ellipse(x + 2, 13, 15, 20, paint);
                    c.Ellipse(x + 7, 19, 5, 8, StreetPalette.Concrete.Mid);
                    c.Rect(x + 4, 16, 3, 3, paint.Highlighted(0.4f));
                }

                break;
            case 6:
                // A warning: a triangle and the way to go.
                c.Polygon([new(24, 8), new(40, 36), new(8, 36)], first);
                c.Rect(23, 17, 3, 11, StreetPalette.Soot);
                c.Rect(23, 31, 3, 3, StreetPalette.Soot);
                c.Line(44, 24, 62, 24, second, 4);
                c.Polygon([new(56, 14), new(66, 24), new(56, 34)], second);
                break;
            default:
                // Two figures holding hands and a heart over them.
                foreach (int x in new[] { 22, 44 })
                {
                    c.Ellipse(x - 3, 16, 7, 7, second);
                    c.Line(x, 22, x, 32, second, 2);
                    c.Line(x, 32, x - 5, 40, second, 2);
                    c.Line(x, 32, x + 5, 40, second, 2);
                }

                c.Line(22, 26, 44, 26, second, 2);
                c.Ellipse(27, 6, 9, 9, first);
                c.Ellipse(34, 6, 9, 9, first);
                c.Polygon([new(27, 11), new(43, 11), new(35, 20)], first);
                break;
        }
    }

    // What the weeks did to a billboard: torn paper, a board nailed over it, a mark, a notice or a blank where the paper came off.
    public static void Weather(PixelCanvas c, int state)
    {
        switch (state)
        {
            case 3:
                StreetRamp back = StreetPalette.Concrete;
                c.Polygon([new(c.Width - 30, 5), new(c.Width - 3, 5), new(c.Width - 3, 36), new(c.Width - 12, 22), new(c.Width - 17, 27)], back.Mid);
                c.Polygon([new(c.Width - 17, 27), new(c.Width - 12, 22), new(c.Width - 8, 42), new(c.Width - 15, 40)], StreetPalette.Hex(0xc8c0ac));
                break;
            case 4:
                StreetRamp wood = StreetPalette.WoodGrey;
                for (int i = 0; i < 3; i++)
                {
                    int y = 10 + (i * 10);
                    c.Line(5, y + (i % 2 * 4), c.Width - 6, y + 3 - (i % 2 * 4), wood.Mid, 5);
                    c.Set(9, y + 2, StreetPalette.Iron.Deep);
                    c.Set(c.Width - 11, y + 2, StreetPalette.Iron.Deep);
                }

                break;
            case 5:
                c.Line(14, 8, 52, 40, StreetPalette.Hex(0xc03a34), 3);
                c.Line(52, 8, 14, 40, StreetPalette.Hex(0xc03a34), 3);
                break;
            case 6:
                int x = c.Width / 2;
                c.Rect(x - 12, 9, 26, 30, StreetPalette.Hex(0xe0dccc));
                c.Ellipse(x - 5, 12, 12, 12, StreetPalette.Hex(0xb03830));
                c.Rect(x, 14, 2, 6, StreetPalette.Hex(0xe0dccc));
                c.Rect(x, 21, 2, 2, StreetPalette.Hex(0xe0dccc));
                for (int y = 28; y < 37; y += 3)
                {
                    c.Rect(x - 9, y, 20, 1, StreetPalette.Soot);
                }

                break;
            case 7:
                c.Rect(3, 5, c.Width - 6, 38, StreetPalette.Concrete.Mid);
                c.Polygon([new(3, 5), new(24, 5), new(16, 17), new(3, 28)], StreetPalette.Hex(0x4a7a8a));
                c.Polygon([new(c.Width - 22, 42), new(c.Width - 4, 24), new(c.Width - 4, 42)], StreetPalette.Hex(0xb05a3a));
                for (int y = 12; y < 42; y += 8)
                {
                    c.Rect(3, y, c.Width - 6, 1, StreetPalette.Concrete.Dark);
                }

                break;
        }
    }
}
