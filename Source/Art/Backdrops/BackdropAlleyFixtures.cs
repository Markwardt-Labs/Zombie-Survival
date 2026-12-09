namespace Markwardt.ZombieSurvival;

/// <summary>The round thirteen alley fixtures that lie on the floor: a puddle, a cat, rats or a cardboard bed. The alley has no walls of its own, so nothing is hung beside the opening. They are picked from the style key without changing it.</summary>
internal static partial class BackdropAlleys
{
    /// <summary>Returns which floor fixture, from 0 (none) to 4, an alley style has.</summary>
    internal static int FloorFixture(int styleKey)
        => (FacadeCanvas.Hash(styleKey, 77, 5) / 16) % 5;

    private static void Fixtures(PixelCanvas c, RandomNumberGenerator r, int styleKey)
    {
        switch (FloorFixture(styleKey))
        {
            case 1:
                Puddle(c);
                break;
            case 2:
                Cat(c, r);
                break;
            case 3:
                Rats(c);
                break;
            case 4:
                CardboardBed(c, r);
                break;
        }
    }

    private static void Puddle(PixelCanvas c)
    {
        c.Ellipse(16, 157, 30, 7, BackdropPalette.Hex(0x1c2832).WithAlpha(0.8f));
        c.Ellipse(19, 158, 24, 5, BackdropPalette.Hex(0x3a5468).WithAlpha(0.85f));
        c.Rect(24, 159, 8, 1, BackdropPalette.Hex(0x9ab8c8).WithAlpha(0.7f));
        c.Rect(34, 160, 5, 1, BackdropPalette.Hex(0x7a9ab0).WithAlpha(0.6f));
    }

    private static void Cat(PixelCanvas c, RandomNumberGenerator r)
    {
        Color fur = BackdropPalette.Pick(r, [BackdropPalette.Hex(0x1c1c22), BackdropPalette.Hex(0xb8742e), BackdropPalette.Hex(0x8a8a90)]);
        int x = 29;
        int y = 150;
        c.Ellipse(x, y + 6, 9, 6, BackdropPalette.Soot.WithAlpha(0.5f));
        c.Ellipse(x, y, 8, 9, fur);
        c.Ellipse(x + 1, y - 5, 6, 6, fur);
        c.Polygon([new(x + 1, y - 5), new(x + 2, y - 8), new(x + 3, y - 5)], fur);
        c.Polygon([new(x + 5, y - 5), new(x + 6, y - 8), new(x + 7, y - 5)], fur);
        c.Set(x + 3, y - 3, BackdropPalette.Hex(0xd8d060));
        c.Set(x + 5, y - 3, BackdropPalette.Hex(0xd8d060));
        c.Line(x + 8, y + 6, x + 12, y + 3, fur);
        c.Line(x + 12, y + 3, x + 12, y, fur);
    }

    private static void Rats(PixelCanvas c)
    {
        foreach ((int x, int y, bool left) in new[] { (24, 160, false), (33, 163, true), (40, 158, false) })
        {
            Color fur = BackdropPalette.Hex(0x4a4448);
            c.Ellipse(x, y, 6, 3, fur);
            c.Rect(left ? x - 1 : x + 5, y, 2, 2, BackdropPalette.Hex(0x5a5458));
            c.Set(left ? x - 1 : x + 6, y, BackdropPalette.Hex(0xc03a34));
            c.Line(left ? x + 6 : x - 4, y + 1, left ? x + 10 : x, y + 2, BackdropPalette.Hex(0x8a6a68));
        }
    }

    private static void CardboardBed(PixelCanvas c, RandomNumberGenerator r)
    {
        BackdropRamp card = BackdropRamp.Hex(0x9a7a52);
        c.Rect(18, 158, 22, 5, card.Dark);
        c.Rect(18, 157, 22, 1, card.Light);
        c.Rect(22, 155, 14, 3, card.Mid);
        c.Rect(26, 154, 10, 2, BackdropPalette.Hex(0x6a7a52));
        c.Ellipse(20, 154, 6, 4, BackdropPalette.Hex(0xb8a88a));
        c.Rect(17 + r.RandiRange(0, 2), 163, 5, 1, card.Deep);
    }
}
