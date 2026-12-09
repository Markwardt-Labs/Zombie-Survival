namespace Markwardt.ZombieSurvival;

public static partial class SocialArt
{
    /// <summary>Returns the key of the banner on the base front for a stage of the escalation: 1 whole, 2 frayed, 3 torn, 4 split, 5 shredded and scorched.</summary>
    public static string RaidBanner(int stage)
        => $"raidbanner:{Math.Clamp(stage, 1, 5)}";

    /// <summary>Returns the key of the flag that flies from the base after a raid was held, in one of three waving frames.</summary>
    public static string HeldFlag(int frame)
        => $"heldflag:{Math.Abs(frame) % 3}";

    /// <summary>Returns the key of a dark torchbearer standing in the street for a figure kind (see <see cref="RaidFigure"/>).</summary>
    public static string RaidFigureKey(RaidFigure figure)
        => $"raidfigure:{(int)figure}";

    // A raider seen against the dusk: a near black figure with a faint rim, one build for each kind, holding a torch pole up and out (the flame itself is a light added over it).
    private static PixelCanvas PaintRaidFigure(RaidFigure figure)
    {
        PixelCanvas c = new(18, 34);
        Color body = StreetPalette.Hex(0x0c0a10);
        Color rim = StreetPalette.Hex(0x2a2430);
        Color wood = StreetPalette.WoodDark.Mid;
        switch (figure)
        {
            case RaidFigure.Crawler:
                c.Ellipse(3, 24, 12, 7, body);
                c.Ellipse(11, 22, 6, 6, body);
                c.Rect(2, 30, 4, 2, body);
                c.Rect(13, 29, 3, 3, body);
                c.Rect(8, 12, 1, 12, wood);
                break;
            case RaidFigure.Shield:
                c.Rect(6, 8, 7, 22, body);
                c.Rect(7, 3, 5, 6, body);
                c.Rect(1, 10, 5, 19, rim);
                c.Rect(1, 10, 5, 1, StreetPalette.Hex(0x5a5460));
                c.Rect(6, 29, 3, 4, body);
                c.Rect(10, 29, 3, 4, body);
                c.Rect(15, 2, 1, 24, wood);
                break;
            case RaidFigure.Runner:
                c.Polygon([new Vector2I(6, 8), new Vector2I(13, 10), new Vector2I(11, 22), new Vector2I(5, 22)], body);
                c.Rect(10, 3, 5, 5, body);
                c.Line(6, 22, 3, 32, body);
                c.Line(11, 22, 15, 31, body);
                c.Line(12, 11, 16, 4, wood);
                break;
            case RaidFigure.Caller:
                c.Rect(6, 7, 6, 21, body);
                c.Rect(7, 2, 4, 5, body);
                c.Rect(6, 27, 2, 6, body);
                c.Rect(10, 27, 2, 6, body);
                c.Rect(14, 0, 1, 26, wood);
                c.Rect(12, 0, 2, 1, body);
                break;
            case RaidFigure.Spitter:
                c.Ellipse(4, 9, 10, 17, body);
                c.Ellipse(5, 4, 7, 6, body);
                c.Rect(5, 25, 3, 7, body);
                c.Rect(10, 25, 3, 7, body);
                c.Rect(15, 8, 1, 12, wood);
                break;
            default:
                c.Rect(6, 8, 6, 20, body);
                c.Rect(7, 3, 4, 5, body);
                c.Rect(6, 27, 2, 6, body);
                c.Rect(10, 27, 2, 6, body);
                c.Rect(14, 4, 1, 14, wood);
                break;
        }

        c.Outline(rim);
        return c;
    }

    // A cloth banner hung from a rod: the deeper the stage the more of its lower edge is torn away, and the last stages are split and scorched.
    private static PixelCanvas PaintRaidBanner(int stage)
    {
        PixelCanvas c = new(14, 34);
        StreetRamp cloth = StreetRamp.Of(StreetPalette.Hex(0x8a2c2a));
        Color soot = new(0.05f, 0.04f, 0.05f, 0.7f);
        c.Rect(0, 0, 14, 2, StreetPalette.WoodDark.Mid);
        c.Rect(0, 0, 14, 1, StreetPalette.Wood.Light);
        int[] bottoms = stage switch
        {
            1 => [32, 32, 32, 32, 32, 32, 32, 32, 32, 32, 32, 32],
            2 => [32, 31, 32, 30, 32, 32, 29, 32, 31, 32, 30, 32],
            3 => [31, 26, 32, 22, 28, 32, 18, 30, 32, 24, 29, 31],
            4 => [30, 24, 14, 12, 26, 32, 28, 15, 13, 24, 30, 31],
            _ => [26, 14, 20, 9, 22, 11, 24, 8, 19, 12, 22, 16],
        };
        for (int i = 0; i < bottoms.Length; i++)
        {
            int x = 1 + i;
            c.Rect(x, 2, 1, bottoms[i] - 2, i % 3 == 0 ? cloth.Dark : cloth.Mid);
            c.Rect(x, 2, 1, Math.Min(3, bottoms[i] - 2), cloth.Light);
        }

        if (stage >= 2)
        {
            c.Line(4, 6, 8, 18, cloth.Dark);
            c.Rect(5, 12, 3, 1, cloth.Dark);
        }
        else
        {
            c.Rect(4, 8, 6, 1, StreetPalette.Hex(0xe8d8a0));
            c.Rect(6, 8, 2, 7, StreetPalette.Hex(0xe8d8a0));
        }

        if (stage >= 5)
        {
            c.Ellipse(1, 2, 12, 12, soot);
            c.Ellipse(2, 16, 9, 8, soot);
        }

        c.Outline(StreetPalette.OutlineWarm);
        return c;
    }

    // The flag of a base that held: a plain pale cloth on a pole, three frames of it waving.
    private static PixelCanvas PaintHeldFlag(int frame)
    {
        PixelCanvas c = new(30, 36);
        StreetRamp cloth = StreetRamp.Of(StreetPalette.Hex(0x3e8a58));
        int sway = frame switch
        {
            1 => 2,
            2 => -1,
            _ => 0,
        };
        c.Rect(0, 0, 2, 36, StreetPalette.WoodDark.Mid);
        c.Rect(0, 0, 1, 36, StreetPalette.Wood.Mid);
        c.Polygon([new Vector2I(2, 2), new Vector2I(28, 4 + sway), new Vector2I(22, 9 + sway), new Vector2I(28, 14 - sway), new Vector2I(2, 15)], cloth.Mid);
        c.Line(2, 2, 28, 4 + sway, cloth.Light);
        c.Line(2, 15, 28, 14 - sway, cloth.Dark);
        c.Ellipse(6, 5, 6, 6, StreetPalette.Hex(0xf2ecc8));
        c.Outline(StreetPalette.OutlineWarm);
        return c;
    }
}
