namespace Markwardt.ZombieSurvival;

public static partial class CritterArt
{
    // The round sixteen animals. Every one faces right. The cormorant has five frames (0 stands with its wings spread to dry, 1 preens with them folded, 2 walks, 3 and 4 fly), the rooster four (0 stands, 1 crows, 2 and 3 walk) and the cockroach four (0 still, 1 feelers twitch, 2 and 3 scuttle).
    private static PixelCanvas PaintSixteenth(CritterKind kind, int variant, int frame)
        => kind switch
        {
            CritterKind.Cormorant => Cormorant(variant, frame),
            CritterKind.Rooster => Rooster(variant, frame),
            _ => Roach(variant, frame),
        };

    private static PixelCanvas Cormorant(int variant, int frame)
    {
        PixelCanvas c = new(20, 22);
        Color body = variant == 1 ? StreetPalette.Hex(0x3a3028) : StreetPalette.Hex(0x1e2a32);
        Color sheen = body.Highlighted(0.22f);
        Color wing = body.Highlighted(0.1f);
        Color face = StreetPalette.Hex(0xd8a030);
        Color beak = StreetPalette.Hex(0x8a8478);
        Color foot = StreetPalette.Hex(0x2a2a30);
        if (frame >= 3)
        {
            int lift = frame == 3 ? 0 : 6;
            c.Ellipse(5, 10, 10, 4, body);
            c.Polygon([new(7, 11), new(2, 4 + lift), new(9, 6 + lift), new(12, 11)], wing);
            c.Polygon([new(10, 11), new(16, 4 + lift), new(19, 7 + lift), new(14, 12)], wing.Shadowed(0.2f));
            c.Line(14, 11, 17, 8, body, 2);
            c.Rect(17, 6, 3, 2, body);
            c.Rect(19, 7, 1, 1, face);
            c.Line(5, 13, 1, 15, body, 1);
            return c;
        }

        bool spread = frame == 0;
        int headY = frame == 1 ? 7 : 2;
        c.Ellipse(6, 8, 8, 10, body);
        c.Ellipse(8, 10, 4, 6, sheen);
        if (spread)
        {
            // The wings hang open on both sides, drying: a ragged ladder of dark feathers.
            c.Polygon([new(7, 9), new(0, 8), new(0, 15), new(2, 17), new(7, 16)], wing);
            c.Polygon([new(13, 9), new(19, 8), new(19, 15), new(17, 17), new(13, 16)], wing.Shadowed(0.2f));
            c.Set(2, 12, sheen);
            c.Set(4, 14, sheen);
            c.Set(17, 12, sheen);
        }
        else
        {
            c.Ellipse(7, 10, 5, 6, wing);
        }

        c.Polygon([new(7, 17), new(5, 21), new(10, 19)], body);
        c.Line(11, headY + 3, 11, 9, body, 2);
        c.Ellipse(10, headY, 4, 4, body.Highlighted(0.08f));
        c.Rect(13, headY + 1, 3, 1, beak);
        c.Set(15, headY + 2, beak.Shadowed(0.3f));
        c.Rect(12, headY + 2, 1, 1, face);
        c.Set(11, headY + 1, StreetPalette.Hex(0xe8f0f0));
        int step = frame == 2 ? 1 : 0;
        c.Rect(8 - step, 18, 1, 3, foot);
        c.Rect(11 + step, 18, 1, 3, foot);
        c.Rect(7 - step, 21, 3, 1, foot);
        c.Rect(11 + step, 21, 3, 1, foot);
        return c;
    }

    private static PixelCanvas Rooster(int variant, int frame)
    {
        PixelCanvas c = new(18, 20);
        Color body = variant == 1 ? StreetPalette.Hex(0xe8e0d0) : StreetPalette.Hex(0xa8502a);
        Color breast = variant == 1 ? StreetPalette.Hex(0xf2ece0) : StreetPalette.Hex(0x3a2a2a);
        Color plume = variant == 1 ? StreetPalette.Hex(0xc8c0b0) : StreetPalette.Hex(0x2a5a4a);
        Color red = StreetPalette.Hex(0xc8342c);
        Color beak = StreetPalette.Hex(0xe0b030);
        int bob = frame == 3 ? 1 : 0;
        int crow = frame == 1 ? 1 : 0;
        int headY = crow == 1 ? 0 : 3 + bob;
        c.Ellipse(3, 7 + bob, 9, 8, body);
        c.Ellipse(8, 9 + bob, 5, 5, breast);
        c.Ellipse(4, 9 + bob, 5, 4, body.Shadowed(0.2f));
        c.Polygon([new(3, 9 + bob), new(0, 3), new(2, 1), new(5, 4), new(5, 9 + bob)], plume);
        c.Line(1, 2, 3, 6, plume.Highlighted(0.25f), 1);
        c.Line(11, 9 + bob, 12, headY + 4, body, 3);
        c.Ellipse(11, headY, 4, 4, body.Highlighted(0.08f));
        c.Rect(12, headY - 1, 3, 1, red);
        c.Set(13, headY - 2, red);
        c.Rect(15, headY + 2, 2, 1, beak);
        if (crow == 1)
        {
            c.Rect(15, headY + 3, 2, 1, beak.Shadowed(0.2f));
        }

        c.Rect(14, headY + 3 + crow, 1, 2, red);
        c.Set(13, headY + 1, StreetPalette.Hex(0x14121a));
        int step = frame == 2 ? 1 : frame == 3 ? -1 : 0;
        c.Rect(5 + step, 15 + bob, 1, 4, beak.Shadowed(0.2f));
        c.Rect(9 - step, 15 + bob, 1, 4, beak.Shadowed(0.2f));
        c.Rect(4 + step, 19, 3, 1, beak.Shadowed(0.2f));
        c.Rect(9 - step, 19, 3, 1, beak.Shadowed(0.2f));
        return c;
    }

    private static PixelCanvas Roach(int variant, int frame)
    {
        PixelCanvas c = new(11, 6);
        Color shell = variant == 1 ? StreetPalette.Hex(0x2e2218) : StreetPalette.Hex(0x5a3418);
        c.Ellipse(1, 2, 7, 3, shell);
        c.Line(2, 3, 6, 3, shell.Highlighted(0.3f), 1);
        c.Ellipse(7, 2, 3, 3, shell.Shadowed(0.2f));
        int twitch = frame == 1 ? 1 : 0;
        c.Line(9, 3, 10, 1 - twitch < 0 ? 0 : 1 - twitch, shell.Highlighted(0.2f), 1);
        c.Line(9, 3, 10, 0, shell.Highlighted(0.2f), 1);
        int step = frame >= 2 ? (frame == 2 ? 1 : -1) : 0;
        c.Set(2 + step, 5, shell.Shadowed(0.2f));
        c.Set(4 - step, 5, shell.Shadowed(0.2f));
        c.Set(6 + step, 5, shell.Shadowed(0.2f));
        c.Set(8 - step, 5, shell.Shadowed(0.2f));
        return c;
    }
}
