namespace Markwardt.ZombieSurvival;

public static partial class SocialArt
{
    /// <summary>The colours of the armbands by role: idle, guard, crafter, medic, farmer, engineer, outpost keeper, party member.</summary>
    public static readonly Color[] BandColors =
    [
        StreetPalette.Hex(0xc8c4b0),
        StreetPalette.Hex(0x3a6ea5),
        StreetPalette.Hex(0xd08a2e),
        StreetPalette.Hex(0xd04a4a),
        StreetPalette.Hex(0x5aa04a),
        StreetPalette.Hex(0xe0c040),
        StreetPalette.Hex(0x8a5ac0),
        StreetPalette.Hex(0x30b0b0),
    ];

    /// <summary>The cloth colours of the three factions: gold for traders, blue for wardens, red for the Ashen.</summary>
    public static readonly Color[] FactionColors =
    [
        StreetPalette.Hex(0xd8a93a),
        StreetPalette.Hex(0x3a6ea5),
        StreetPalette.Hex(0xa82a24),
    ];

    private static PixelCanvas PaintBand(int look)
    {
        PixelCanvas c = new(6, 4);
        StreetRamp cloth = StreetRamp.Of(BandColors[Math.Clamp(look, 0, BandColors.Length - 1)]);
        c.Rect(0, 0, 5, 3, cloth.Mid);
        c.Rect(0, 0, 5, 1, cloth.Light);
        c.Rect(0, 2, 5, 1, cloth.Dark);
        c.Set(5, 1, cloth.Dark);
        c.Set(5, 3, cloth.Dark);
        c.Set(2, 1, look == 3 ? Colors.White : cloth.Light);
        c.Outline(StreetPalette.Outline);
        return c;
    }

    // A small work prop that stands by each specialist: what they work with, on a crate or a stand.
    private static PixelCanvas PaintTool(int specialist)
    {
        PixelCanvas c = new(24, 20);
        StreetRamp wood = StreetPalette.Wood;
        StreetRamp steel = StreetPalette.Steel;
        switch (specialist)
        {
            case 0:
                c.Rect(2, 10, 20, 8, wood.Mid);
                c.Rect(2, 10, 20, 1, wood.Light);
                c.Rect(2, 16, 20, 2, wood.Dark);
                c.Rect(5, 3, 3, 7, steel.Mid);
                c.Rect(4, 3, 5, 1, steel.Light);
                c.Rect(5, 8, 3, 2, steel.Dark);
                c.Ellipse(12, 5, 5, 5, StreetPalette.Hex(0x7fd0a0));
                c.Rect(13, 2, 3, 3, StreetPalette.Hex(0xc8e8f0));
                c.Rect(18, 7, 3, 3, StreetPalette.Hex(0xd0a0e0));
                break;
            case 1:
                c.Rect(2, 11, 20, 7, steel.Dark);
                c.Rect(2, 11, 20, 1, steel.Light);
                c.Rect(3, 7, 10, 4, StreetPalette.Rust.Mid);
                c.Rect(3, 7, 10, 1, StreetPalette.Rust.Light);
                c.Rect(7, 5, 2, 2, steel.Mid);
                c.Line(14, 9, 20, 3, steel.Light, 2);
                c.Rect(19, 2, 3, 3, steel.Mid);
                c.Set(20, 3, StreetPalette.Outline);
                c.Rect(4, 13, 16, 1, StreetPalette.Hex(0xe0c040));
                break;
            case 2:
                c.Rect(3, 8, 16, 10, StreetPalette.Hex(0x7a3a2a));
                c.Rect(3, 8, 16, 1, StreetPalette.Hex(0xa05a42));
                c.Rect(3, 17, 16, 1, StreetPalette.Hex(0x4a2018));
                c.Rect(5, 11, 12, 2, StreetPalette.Hex(0xe0c040));
                c.Line(11, 8, 15, 2, StreetPalette.Hex(0x3a3034));
                c.Set(15, 1, StreetPalette.Hex(0xffb040));
                c.Set(16, 1, StreetPalette.Hex(0xfff0a0));
                c.Rect(20, 13, 3, 5, StreetPalette.Hex(0xb03a2e));
                break;
            default:
                c.Rect(2, 12, 20, 6, wood.Mid);
                c.Rect(2, 12, 20, 1, wood.Light);
                c.Rect(4, 8, 14, 4, StreetPalette.Hex(0xe0d2a8));
                c.Rect(4, 8, 14, 1, StreetPalette.Hex(0xf4ecc8));
                c.Line(6, 10, 10, 9, StreetPalette.Hex(0x8a4a2c));
                c.Line(10, 9, 15, 11, StreetPalette.Hex(0x8a4a2c));
                c.Set(14, 10, StreetPalette.Hex(0xc03a34));
                c.Rect(18, 6, 2, 3, steel.Dark);
                c.Rect(21, 6, 2, 3, steel.Dark);
                c.Rect(19, 8, 3, 1, steel.Mid);
                break;
        }

        c.Outline(StreetPalette.OutlineWarm);
        return c;
    }

    // A flag on a pole: gold with a coin for traders, blue with a star for wardens, red with a skull for the Ashen.
    private static PixelCanvas PaintFlag(int faction)
    {
        PixelCanvas c = new(18, 34);
        StreetRamp cloth = StreetRamp.Of(FactionColors[Math.Clamp(faction, 0, 2)]);
        c.Rect(2, 0, 2, 34, StreetPalette.WoodDark.Mid);
        c.Rect(2, 0, 1, 34, StreetPalette.WoodDark.Light);
        c.Rect(4, 2, 13, 11, cloth.Mid);
        c.Rect(4, 2, 13, 1, cloth.Light);
        c.Rect(4, 12, 13, 1, cloth.Dark);
        c.Rect(14, 2, 3, 11, cloth.Dark);
        c.Set(16, 2, new Color(0, 0, 0, 0));
        c.Set(16, 12, new Color(0, 0, 0, 0));
        c.Set(15, 7, new Color(0, 0, 0, 0));
        Color emblem = faction == 0 ? StreetPalette.Hex(0xfff0b0) : StreetPalette.Hex(0xf0e8d0);
        switch (faction)
        {
            case 0:
                c.Ellipse(7, 4, 6, 6, StreetPalette.Hex(0x8a5a1c));
                c.Ellipse(8, 5, 4, 4, emblem);
                break;
            case 1:
                c.Line(10, 4, 10, 10, emblem);
                c.Line(7, 6, 13, 6, emblem);
                c.Line(8, 4, 12, 10, emblem);
                c.Line(12, 4, 8, 10, emblem);
                break;
            default:
                c.Ellipse(7, 3, 6, 5, emblem);
                c.Rect(8, 8, 4, 2, emblem);
                c.Set(8, 5, StreetPalette.Outline);
                c.Set(11, 5, StreetPalette.Outline);
                break;
        }

        c.Rect(1, 33, 4, 1, StreetPalette.WoodDark.Dark);
        c.Outline(StreetPalette.OutlineWarm);
        return c;
    }

    // A string of small triangular pennants, one for each rank earned with a faction.
    private static PixelCanvas PaintPennants(int faction, int rank)
    {
        int width = 4 + (rank * 8);
        PixelCanvas c = new(width, 14);
        StreetRamp cloth = StreetRamp.Of(FactionColors[Math.Clamp(faction, 0, 2)]);
        c.Line(0, 1, width - 1, 3, StreetPalette.WoodDark.Dark);
        for (int i = 0; i < rank; i++)
        {
            int x = 3 + (i * 8);
            int top = 1 + ((x * 2) / Math.Max(1, width - 1));
            c.Polygon([new Vector2I(x, top + 1), new Vector2I(x + 6, top + 1), new Vector2I(x + 3, top + 9)], cloth.Mid);
            c.Line(x, top + 1, x + 6, top + 1, cloth.Light);
            c.Set(x + 3, top + 4, rank == 4 && i == 3 ? StreetPalette.Hex(0xfff0b0) : cloth.Dark);
        }

        c.Outline(StreetPalette.OutlineWarm);
        return c;
    }

    // A ragged tent of three cloths, red and black for the Ashen camps.
    private static PixelCanvas PaintTent(int look)
    {
        PixelCanvas c = new(46, 32);
        StreetRamp cloth = StreetRamp.Of(look switch { 0 => StreetPalette.Hex(0x7a2a24), 1 => StreetPalette.Hex(0x4a4238), _ => StreetPalette.Hex(0x5a3a4a) });
        c.Ellipse(2, 26, 42, 6, new Color(0f, 0f, 0f, 0.28f));
        c.Polygon([new Vector2I(3, 28), new Vector2I(23, 3), new Vector2I(43, 28)], cloth.Mid);
        c.Polygon([new Vector2I(23, 3), new Vector2I(43, 28), new Vector2I(23, 28)], cloth.Dark);
        c.Line(23, 3, 3, 28, cloth.Light);
        c.Polygon([new Vector2I(17, 28), new Vector2I(23, 14), new Vector2I(29, 28)], StreetPalette.Hex(0x1e1418));
        c.Line(8, 22, 12, 18, StreetPalette.Hex(0x1e1418));
        c.Set(10, 21, StreetPalette.Hex(0xc8b890));
        c.Line(34, 20, 38, 24, cloth.Deep);
        c.Rect(22, 1, 2, 3, StreetPalette.WoodDark.Mid);
        c.Outline(StreetPalette.Outline);
        return c;
    }

    // The burners' fuel drums with a siphon hose and cans on scorched ground, or the poachers' rack of stretched hides with a brace of birds.
    private static PixelCanvas PaintGangGear(bool burners)
    {
        PixelCanvas c = new(40, 36);
        c.Ellipse(1, 29, 38, 7, new Color(0f, 0f, 0f, 0.28f));
        if (burners)
        {
            c.Ellipse(3, 29, 34, 6, StreetPalette.Hex(0x221c1c));
            StreetRamp red = StreetRamp.Hex(0x9a3424);
            StreetRamp rust = StreetRamp.Hex(0x6a4a30);
            foreach ((int x, int y, StreetRamp ramp) in new[] { (4, 8, red), (17, 12, rust) })
            {
                c.Rect(x, y, 13, 32 - y, ramp.Mid);
                c.Rect(x, y, 3, 32 - y, ramp.Light);
                c.Rect(x + 10, y, 3, 32 - y, ramp.Dark);
                c.Ellipse(x, y - 2, 13, 5, ramp.Dark);
                c.Rect(x, y + 5, 13, 2, StreetPalette.Iron.Mid);
                c.Rect(x, 26, 13, 2, StreetPalette.Iron.Mid);
                c.Rect(x + 4, y + 10, 5, 5, StreetPalette.Hex(0xe8c030));
                c.Set(x + 6, y + 11, StreetPalette.Hex(0x2a2024));
                c.Set(x + 6, y + 13, StreetPalette.Hex(0x2a2024));
            }

            c.Line(10, 6, 18, 2, StreetPalette.Iron.Dark);
            c.Line(18, 2, 33, 24, StreetPalette.Iron.Dark);
            StreetRamp can = StreetRamp.Hex(0x4a5a34);
            c.Rect(30, 23, 8, 10, can.Mid);
            c.Rect(30, 23, 2, 10, can.Light);
            c.Rect(32, 21, 4, 2, can.Dark);
            c.Line(31, 25, 36, 31, can.Dark);
        }
        else
        {
            StreetRamp pole = StreetPalette.WoodDark;
            c.Rect(3, 4, 2, 29, pole.Mid);
            c.Rect(35, 4, 2, 29, pole.Mid);
            c.Rect(3, 4, 1, 29, pole.Light);
            c.Rect(35, 4, 1, 29, pole.Light);
            c.Rect(1, 5, 38, 2, pole.Dark);
            Color hide = StreetPalette.Hex(0xa8804e);
            c.Polygon([new Vector2I(7, 8), new Vector2I(12, 10), new Vector2I(18, 8), new Vector2I(17, 16), new Vector2I(19, 26), new Vector2I(13, 22), new Vector2I(6, 26), new Vector2I(8, 16)], hide);
            c.Line(12, 11, 12, 21, hide.Darkened(0.25f));
            c.Line(7, 7, 7, 8, StreetPalette.Hex(0xd8ccb0));
            c.Line(18, 7, 18, 8, StreetPalette.Hex(0xd8ccb0));
            foreach (int x in new[] { 23, 29 })
            {
                c.Line(x + 2, 7, x + 2, 12, StreetPalette.Hex(0xd8ccb0));
                c.Ellipse(x, 11, 5, 11, StreetPalette.Hex(0x6a5240));
                c.Ellipse(x + 1, 20, 4, 4, StreetPalette.Hex(0x3a6a50));
                c.Set(x + 2, 23, StreetPalette.Hex(0xd8a030));
                c.Line(x + 1, 13, x + 1, 18, StreetPalette.Hex(0x8a7050));
            }
        }

        c.Outline(StreetPalette.Outline);
        return c;
    }

    private static PixelCanvas PaintFire(bool lit)
    {
        PixelCanvas c = new(22, 24);
        c.Ellipse(1, 15, 20, 7, new Color(0f, 0f, 0f, 0.3f));
        for (int i = 0; i < 8; i++)
        {
            float angle = i / 8f * MathF.Tau;
            c.Rect(10 + (int)(MathF.Cos(angle) * 7f), 17 + (int)(MathF.Sin(angle) * 2.4f), 3, 3, StreetPalette.Concrete.Mid);
            c.Set(10 + (int)(MathF.Cos(angle) * 7f), 17 + (int)(MathF.Sin(angle) * 2.4f), StreetPalette.Concrete.Light);
        }

        c.Line(7, 17, 15, 14, StreetPalette.WoodDark.Mid, 2);
        c.Line(7, 14, 15, 17, StreetPalette.Wood.Dark, 2);
        if (lit)
        {
            c.Polygon([new Vector2I(7, 15), new Vector2I(11, 3), new Vector2I(15, 15)], StreetPalette.Hex(0xe86a1c));
            c.Polygon([new Vector2I(9, 15), new Vector2I(11, 7), new Vector2I(13, 15)], StreetPalette.Hex(0xffc040));
            c.Polygon([new Vector2I(10, 15), new Vector2I(11, 10), new Vector2I(12, 15)], StreetPalette.Hex(0xfff0b0));
        }
        else
        {
            c.Ellipse(7, 14, 9, 4, StreetPalette.Hex(0x2a2428));
            c.Set(9, 14, StreetPalette.Hex(0x6a5a50));
            c.Set(13, 15, StreetPalette.Hex(0x6a5a50));
        }

        c.Outline(StreetPalette.Outline);
        return c;
    }
}
