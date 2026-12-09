namespace Markwardt.ZombieSurvival;

public static partial class CritterArt
{
    // The round eleven animals. Every one faces right. The heron has five frames (0 stands, 1 strikes, 2 walks, 3 and 4 fly), the goose three (0 stands, 1 grazes, 2 walks), the hen and the opossum four (0 stands, 1 pecks or sniffs, 2 and 3 walk).
    private static PixelCanvas PaintEleventh(CritterKind kind, int variant, int frame)
        => kind switch
        {
            CritterKind.Hen => Hen(variant, frame),
            CritterKind.Heron => Heron(variant, frame),
            CritterKind.Opossum => Opossum(variant, frame),
            CritterKind.Goose => Goose(variant, frame),
            _ => PaintSixteenth(kind, variant, frame),
        };

    private static PixelCanvas Hen(int variant, int frame)
    {
        PixelCanvas c = new(13, 12);
        Color body = variant == 1 ? StreetPalette.Hex(0xe8e0d0) : StreetPalette.Hex(0x9a5a30);
        Color wing = body.Shadowed(0.2f);
        Color red = StreetPalette.Hex(0xc03a30);
        int bob = frame == 3 ? 1 : 0;
        int headY = frame == 1 ? 5 : 2 + bob;
        c.Ellipse(1, 3 + bob, 9, 7, body);
        c.Ellipse(3, 5 + bob, 5, 3, wing);
        c.Polygon([new(2, 4 + bob), new(0, 1 + bob), new(1, 6 + bob)], body.Shadowed(0.3f));
        c.Ellipse(8, headY, 4, 4, body.Highlighted(0.1f));
        c.Rect(9, headY - 1, 2, 1, red);
        c.Rect(12, headY + 2, 1, 1, StreetPalette.Hex(0xe0a030));
        c.Set(11, headY + 1, StreetPalette.Hex(0x14121a));
        c.Set(10, headY + 3, red);
        int step = frame == 2 ? 1 : frame == 3 ? -1 : 0;
        c.Rect(4 + step, 10, 1, 2, StreetPalette.Hex(0xd0a040));
        c.Rect(7 - step, 10, 1, 2, StreetPalette.Hex(0xd0a040));
        return c;
    }

    private static PixelCanvas Heron(int variant, int frame)
    {
        PixelCanvas c = new(18, 26);
        Color body = variant == 1 ? StreetPalette.Hex(0xc8ccd0) : StreetPalette.Hex(0x7a8a9a);
        Color neck = body.Highlighted(0.15f);
        Color beak = StreetPalette.Hex(0xd8b040);
        Color leg = StreetPalette.Hex(0x7a7040);
        if (frame >= 3)
        {
            int lift = frame == 3 ? 0 : 6;
            c.Ellipse(4, 10, 10, 5, body);
            c.Polygon([new(5, 11), new(1, 4 + lift), new(7, 6 + lift), new(11, 11)], body.Shadowed(0.15f));
            c.Polygon([new(9, 11), new(15, 4 + lift), new(17, 8 + lift), new(13, 13)], body.Shadowed(0.25f));
            c.Line(13, 11, 15, 7, neck, 2);
            c.Rect(15, 5, 3, 2, neck);
            c.Rect(17, 6, 1, 1, beak);
            c.Line(4, 14, 0, 18, leg, 1);
            c.Line(5, 14, 1, 19, leg, 1);
            return c;
        }

        int strike = frame == 1 ? 8 : 0;
        c.Ellipse(3, 12, 10, 6, body);
        c.Polygon([new(3, 13), new(0, 17), new(4, 16)], body.Shadowed(0.25f));
        c.Ellipse(5, 14, 6, 3, body.Shadowed(0.15f));
        c.Line(12, 14, 13, 6 + strike, neck, 2);
        c.Rect(12, 4 + strike, 4, 3, neck.Highlighted(0.1f));
        c.Rect(16, 5 + strike, 2, 1, beak);
        c.Set(14, 5 + strike, StreetPalette.Hex(0x14121a));
        c.Set(12, 3 + strike, StreetPalette.Hex(0x2a2a34));
        int step = frame == 2 ? 2 : 0;
        c.Rect(6 - step, 18, 1, 8, leg);
        c.Rect(9 + step, 18, 1, 8, leg);
        c.Rect(5 - step, 25, 3, 1, leg);
        c.Rect(9 + step, 25, 3, 1, leg);
        return c;
    }

    private static PixelCanvas Opossum(int variant, int frame)
    {
        PixelCanvas c = new(16, 9);
        Color fur = variant == 1 ? StreetPalette.Hex(0x6a6258) : StreetPalette.Hex(0xb8b4aa);
        Color face = StreetPalette.Hex(0xe8e4dc);
        Color pink = StreetPalette.Hex(0xe0a0a0);
        int headY = frame == 1 ? 4 : 2;
        c.Ellipse(4, 1, 8, 6, fur);
        c.Ellipse(4, 3, 6, 3, fur.Highlighted(0.12f));
        c.Polygon([new(11, headY), new(15, headY + 2), new(11, headY + 4)], face);
        c.Set(15, headY + 2, pink);
        c.Set(12, headY + 1, StreetPalette.Hex(0x14121a));
        c.Set(10, headY - 1 < 0 ? 0 : headY - 1, fur.Shadowed(0.4f));
        c.Line(4, 4, 0, frame >= 2 ? 2 : 6, pink.Shadowed(0.2f), 1);
        int step = frame == 2 ? 1 : 0;
        c.Rect(5 - step, 7, 1, 2, fur.Shadowed(0.35f));
        c.Rect(10 + step, 7, 1, 2, fur.Shadowed(0.35f));
        return c;
    }

    private static PixelCanvas Goose(int variant, int frame)
    {
        PixelCanvas c = new(18, 16);
        Color body = variant == 1 ? StreetPalette.Hex(0x9a9288) : StreetPalette.Hex(0xe8e8e0);
        Color beak = StreetPalette.Hex(0xe08a28);
        int headY = frame == 1 ? 8 : 0;
        c.Ellipse(1, 6, 13, 7, body);
        c.Ellipse(3, 8, 8, 4, body.Shadowed(0.15f));
        c.Polygon([new(2, 8), new(0, 6), new(3, 10)], body.Shadowed(0.25f));
        c.Line(12, 8, 14, 3 + headY, body.Highlighted(0.05f), 2);
        c.Ellipse(13, 1 + headY, 4, 4, body.Highlighted(0.1f));
        c.Rect(16, 3 + headY, 2, 1, beak);
        c.Set(15, 2 + headY, StreetPalette.Hex(0x14121a));
        int step = frame == 2 ? 1 : 0;
        c.Rect(5 - step, 13, 1, 3, beak.Shadowed(0.2f));
        c.Rect(9 + step, 13, 1, 3, beak.Shadowed(0.2f));
        return c;
    }
}
