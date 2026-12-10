namespace Markwardt.ZombieSurvival;

public static partial class ItemIcons
{
    private static void PumpkinIcon(PixelCanvas c)
    {
        Color rind = StreetPalette.Hex(0xe07a1c);
        c.Ellipse(1, 7, 22, 15, rind.Darkened(0.22f));
        c.Ellipse(5, 6, 14, 17, rind);
        c.Ellipse(8, 7, 8, 15, rind.Lightened(0.16f));
        c.Line(5, 9, 5, 19, rind.Darkened(0.35f));
        c.Line(18, 9, 18, 19, rind.Darkened(0.35f));
        c.Rect(11, 3, 3, 5, StreetPalette.Hex(0x6a7a30));
        c.Line(13, 3, 17, 2, StreetPalette.Hex(0x8a9a40));
    }

    private static void TomatoIcon(PixelCanvas c)
    {
        Color skin = StreetPalette.Hex(0xd83428);
        c.Ellipse(3, 6, 18, 17, skin);
        c.Ellipse(6, 9, 5, 4, StreetPalette.Hex(0xff9a80));
        c.Ellipse(11, 15, 8, 6, skin.Darkened(0.18f));
        Color stalk = StreetPalette.Hex(0x4e8a40);
        c.Polygon([new(12, 8), new(6, 5), new(10, 7), new(9, 2), new(12, 6), new(15, 2), new(14, 7), new(18, 5)], stalk);
        c.Line(12, 6, 12, 2, stalk.Darkened(0.25f), 2);
    }

    private static void CornIcon(PixelCanvas c, bool roasted)
    {
        Color kernel = StreetPalette.Hex(roasted ? 0xc8902a : 0xe8c838);
        c.Polygon([new(15, 2), new(20, 4), new(21, 9), new(12, 19), new(7, 20), new(7, 14)], kernel);
        for (int i = 0; i < 5; i++)
        {
            c.Set(16 - (i * 2), 5 + (i * 2), kernel.Lightened(0.45f));
            c.Set(19 - (i * 2), 7 + (i * 2), kernel.Darkened(0.28f));
            c.Set(18 - (i * 2), 5 + (i * 2), kernel.Darkened(0.14f));
        }

        if (roasted)
        {
            foreach ((int x, int y) in new[] { (15, 6), (12, 11), (17, 8), (10, 15), (14, 12) })
            {
                c.Rect(x, y, 2, 2, StreetPalette.Hex(0x4a2810));
            }

            c.Line(7, 17, 2, 22, StreetPalette.Wood.Light, 2);
            c.Line(15, 2, 14, 0, StreetPalette.Hex(0xe8ecf0));
            return;
        }

        Color husk = StreetPalette.Hex(0x8aaa48);
        c.Polygon([new(7, 21), new(2, 12), new(8, 14), new(11, 17)], husk);
        c.Polygon([new(8, 22), new(18, 17), new(14, 15), new(9, 17)], husk.Darkened(0.2f));
        c.Line(7, 21, 3, 23, husk.Darkened(0.3f), 2);
        c.Line(19, 3, 23, 1, StreetPalette.Hex(0xb06830));
        c.Line(18, 2, 21, 0, StreetPalette.Hex(0xd89050));
    }

    private static void GrapesIcon(PixelCanvas c)
    {
        Color skin = StreetPalette.Hex(0x5a2a7a);
        c.Line(12, 2, 12, 6, StreetPalette.Hex(0x6a4a30), 2);
        c.Polygon([new(13, 4), new(18, 1), new(22, 4), new(18, 7)], StreetPalette.Hex(0x58883e));
        foreach ((int x, int y) in new[] { (4, 6), (10, 6), (16, 7), (6, 11), (12, 11), (9, 16), (15, 15), (11, 19) })
        {
            c.Ellipse(x, y, 6, 5, skin.Darkened((x + y) % 2 == 0 ? 0f : 0.15f));
            c.Set(x + 1, y + 1, skin.Lightened(0.5f));
        }
    }

    private static void RaisinsIcon(PixelCanvas c)
    {
        StreetRamp sack = StreetRamp.Hex(0xb89860);
        c.Ellipse(3, 10, 18, 13, sack.Dark);
        c.Rect(5, 10, 14, 9, sack.Mid);
        c.Line(6, 11, 7, 19, sack.Light);
        c.Ellipse(4, 7, 16, 7, sack.Light);
        Color raisin = StreetPalette.Hex(0x4a1e30);
        foreach ((int x, int y) in new[] { (7, 7), (11, 6), (14, 8), (9, 9), (17, 20), (2, 20), (20, 17) })
        {
            c.Rect(x, y, 3, 3, raisin);
            c.Set(x, y, raisin.Lightened(0.35f));
        }
    }

    private static void PumpkinSoup(PixelCanvas c)
    {
        Bowl(c, StreetPalette.Hex(0x8a5a38), StreetPalette.Hex(0xf09a20));
        c.Line(8, 12, 12, 11, StreetPalette.Hex(0xfff0d0));
        c.Line(12, 11, 15, 13, StreetPalette.Hex(0xfff0d0));
        c.Rect(16, 11, 2, 1, StreetPalette.Hex(0xf6efdc));
    }

    private static void TomatoSoup(PixelCanvas c)
    {
        Bowl(c, StreetPalette.Hex(0x5a6a8a), StreetPalette.Hex(0xc83020));
        c.Rect(8, 11, 2, 2, StreetPalette.Hex(0x5c8a46));
        c.Rect(14, 12, 2, 1, StreetPalette.Hex(0x5c8a46));
        c.Rect(11, 11, 3, 2, StreetPalette.Hex(0xe8604a));
    }

    // A steaming bowl seen from a little above, of a glaze and a soup colour.
    private static void Bowl(PixelCanvas c, Color glaze, Color soup)
    {
        c.Ellipse(2, 12, 20, 9, glaze.Darkened(0.3f));
        c.Rect(2, 12, 20, 5, glaze);
        c.Ellipse(2, 8, 20, 8, glaze.Lightened(0.25f));
        c.Ellipse(4, 9, 16, 6, soup);
        c.Line(8, 6, 9, 2, StreetPalette.Hex(0xd8dce4));
        c.Line(13, 6, 12, 1, StreetPalette.Hex(0xe8ecf0));
        c.Line(17, 7, 18, 4, StreetPalette.Hex(0xd8dce4));
    }

    private static void SeedsIcon(PixelCanvas c)
    {
        Color paper = StreetPalette.Hex(0xd8ccb0);
        c.Polygon([new(5, 9), new(19, 9), new(13, 23), new(11, 23)], paper);
        c.Line(8, 11, 12, 21, paper.Darkened(0.2f));
        Color seed = StreetPalette.Hex(0xe8d890);
        foreach ((int x, int y) in new[] { (6, 6), (10, 4), (14, 5), (16, 7), (9, 8), (13, 8), (2, 19), (19, 18) })
        {
            c.Ellipse(x, y, 4, 3, seed);
            c.Set(x + 2, y + 1, StreetPalette.Hex(0x9a7a30));
        }
    }
}
