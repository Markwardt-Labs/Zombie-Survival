namespace Markwardt.ZombieSurvival;

public static partial class CritterArt
{
    // The round eight animals. Every one faces right. Birds and the butterfly have five frames (0 stands, 1 pecks or rests, 2 walks, 3 and 4 fly), the duck and the crab three, the others four (0 stands, 1 sniffs, 2 and 3 walk).
    private static PixelCanvas PaintNinth(CritterKind kind, int variant, int frame)
        => kind switch
        {
            CritterKind.Crow => Bird(frame, 14, 11, variant == 1 ? new Plumage(StreetPalette.Hex(0x8a8e94), StreetPalette.Hex(0x22222a), StreetPalette.Hex(0x9ea2a8), StreetPalette.Hex(0x2a2a32), StreetPalette.Hex(0x4a4a52), StreetPalette.Hex(0x4a4a52)) : new Plumage(StreetPalette.Hex(0x2a2a34), StreetPalette.Hex(0x34343e), StreetPalette.Hex(0x3e3e4a), StreetPalette.Hex(0x1e1e26), StreetPalette.Hex(0x6a6a72), StreetPalette.Hex(0x4a4a52))),
            CritterKind.Duck => Duck(variant, frame),
            CritterKind.Owl => Bird(frame, 12, 12, variant == 1 ? new Plumage(StreetPalette.Hex(0xc8b890), StreetPalette.Hex(0xd8ccaa), StreetPalette.Hex(0xe8e0c8), StreetPalette.Hex(0x8a7a58), StreetPalette.Hex(0xe0b040), StreetPalette.Hex(0xb09870)) : new Plumage(StreetPalette.Hex(0x8a6a48), StreetPalette.Hex(0x9a7a56), StreetPalette.Hex(0xc8b090), StreetPalette.Hex(0x5a4430), StreetPalette.Hex(0xe0b040), StreetPalette.Hex(0xb09870))),
            CritterKind.Rat => Rat(variant, frame),
            CritterKind.Rabbit => Rabbit(variant, frame),
            CritterKind.Hedgehog => Hedgehog(variant, frame),
            CritterKind.Fox => Fox(variant, frame),
            CritterKind.Lizard => Lizard(variant, frame),
            CritterKind.Crab => Crab(variant, frame),
            CritterKind.Butterfly => Butterfly(variant, frame),
            _ => PaintEleventh(kind, variant, frame),
        };

    private static PixelCanvas Duck(int variant, int frame)
    {
        PixelCanvas c = new(14, 10);
        Color body = variant == 1 ? StreetPalette.Hex(0xe8e4d8) : StreetPalette.Hex(0x7a6a50);
        Color head = variant == 1 ? StreetPalette.Hex(0xf4f0e4) : StreetPalette.Hex(0x2a6a4a);
        Color beak = StreetPalette.Hex(0xe8b030);
        int headY = frame == 1 ? 4 : 0;
        c.Ellipse(1, 3, 10, 5, body);
        c.Ellipse(3, 5, 6, 3, body.Highlighted(0.2f));
        c.Polygon([new(1, 4), new(0, 3), new(2, 5)], body.Shadowed(0.2f));
        c.Ellipse(9, headY, 4, 4, head);
        c.Rect(12, headY + 2, 2, 1, beak);
        c.Set(11, headY + 1, StreetPalette.Hex(0x14121a));
        int step = frame == 2 ? 1 : 0;
        c.Rect(4 - step, 8, 1, 2, beak.Shadowed(0.2f));
        c.Rect(7 + step, 8, 1, 2, beak.Shadowed(0.2f));
        return c;
    }

    private static PixelCanvas Rat(int variant, int frame)
    {
        PixelCanvas c = new(14, 6);
        Color fur = variant == 1 ? StreetPalette.Hex(0x8a7a6a) : StreetPalette.Hex(0x5a5258);
        Color tail = StreetPalette.Hex(0xc09088);
        int headY = frame == 1 ? 3 : 1;
        c.Ellipse(4, 1, 7, 4, fur);
        c.Ellipse(9, headY, 5, 3, fur.Highlighted(0.1f));
        c.Set(13, headY + 1, StreetPalette.Hex(0xe8a0a0));
        c.Set(11, headY, StreetPalette.Hex(0xd8c8c0));
        c.Set(10, headY - 1 < 0 ? 0 : headY - 1, fur.Shadowed(0.3f));
        c.Line(4, 3, 0, frame >= 2 ? 1 : 4, tail, 1);
        int step = frame == 2 ? 1 : 0;
        c.Rect(5 - step, 5, 1, 1, fur.Shadowed(0.3f));
        c.Rect(9 + step, 5, 1, 1, fur.Shadowed(0.3f));
        return c;
    }

    private static PixelCanvas Rabbit(int variant, int frame)
    {
        PixelCanvas c = new(14, 12);
        Color fur = variant == 1 ? StreetPalette.Hex(0xd8d0c4) : StreetPalette.Hex(0x9a8068);
        Color belly = StreetPalette.Hex(0xe8e0d4);
        bool hop = frame >= 2;
        int lift = hop ? (frame == 2 ? 2 : 1) : 0;
        c.Ellipse(2, 4 - lift, 8, 6, fur);
        c.Ellipse(3, 7 - lift, 5, 3, belly);
        c.Ellipse(8, (frame == 1 ? 5 : 2) - lift, 5, 4, fur.Highlighted(0.1f));
        c.Rect(9, (frame == 1 ? 1 : 0) - lift < 0 ? 0 : (frame == 1 ? 1 : 0) - lift, 1, 3, fur);
        c.Rect(11, (frame == 1 ? 2 : 0) - lift < 0 ? 0 : (frame == 1 ? 2 : 0) - lift, 1, 3, fur.Shadowed(0.15f));
        c.Set(11, (frame == 1 ? 6 : 3) - lift, StreetPalette.Hex(0x14121a));
        c.Set(13, (frame == 1 ? 7 : 4) - lift, StreetPalette.Hex(0xe0a0a0));
        c.Set(1, 6 - lift, belly);
        c.Rect(3, 10 - lift, 3, 1, fur.Shadowed(0.2f));
        return c;
    }

    private static PixelCanvas Hedgehog(int variant, int frame)
    {
        PixelCanvas c = new(12, 8);
        Color spine = variant == 1 ? StreetPalette.Hex(0x6a5a48) : StreetPalette.Hex(0x4a4036);
        Color face = StreetPalette.Hex(0xc8a888);
        c.Ellipse(1, 0, 9, 7, spine);
        for (int x = 2; x < 10; x += 2)
        {
            c.Set(x, 0, spine.Lightened(0.3f));
            c.Set(x - 1, 1, spine.Lightened(0.2f));
        }

        c.Ellipse(8, frame == 1 ? 4 : 3, 4, 3, face);
        c.Set(11, frame == 1 ? 5 : 4, StreetPalette.Hex(0x14121a));
        c.Set(10, frame == 1 ? 4 : 3, StreetPalette.Hex(0x14121a));
        int step = frame == 2 ? 1 : frame == 3 ? -1 : 0;
        c.Rect(3 - step, 7, 1, 1, face);
        c.Rect(7 + step, 7, 1, 1, face);
        return c;
    }

    private static PixelCanvas Fox(int variant, int frame)
    {
        PixelCanvas c = new(22, 12);
        Color fur = variant == 1 ? StreetPalette.Hex(0xc8c4bc) : StreetPalette.Hex(0xc8642a);
        Color white = StreetPalette.Hex(0xf0e8dc);
        Color dark = StreetPalette.Hex(0x2a2220);
        int headY = frame == 1 ? 5 : 2;
        c.Ellipse(5, 3, 10, 5, fur);
        c.Ellipse(7, 5, 6, 3, white);
        c.Ellipse(14, headY, 6, 4, fur.Highlighted(0.08f));
        c.Polygon([new(15, headY), new(16, headY - 2), new(17, headY)], fur);
        c.Polygon([new(18, headY), new(19, headY - 2), new(20, headY + 1)], dark);
        c.Rect(19, headY + 2, 3, 1, white);
        c.Set(21, headY + 2, dark);
        c.Set(18, headY + 1, dark);
        c.Polygon([new(5, 4), new(0, frame >= 2 ? 3 : 5), new(1, 8), new(5, 7)], fur.Highlighted(0.05f));
        c.Set(0, frame >= 2 ? 3 : 5, white);
        int step = frame == 2 ? 1 : frame == 3 ? -1 : 0;
        c.Rect(6 + step, 8, 1, 4, dark);
        c.Rect(9 - step, 8, 1, 4, fur.Shadowed(0.4f));
        c.Rect(12 + step, 8, 1, 4, dark);
        c.Rect(14 - step, 8, 1, 4, fur.Shadowed(0.4f));
        return c;
    }

    private static PixelCanvas Lizard(int variant, int frame)
    {
        PixelCanvas c = new(14, 5);
        Color skin = variant == 1 ? StreetPalette.Hex(0x9a8a58) : StreetPalette.Hex(0x5a8a3a);
        int y = frame == 1 ? 2 : 1;
        c.Ellipse(4, y, 6, 3, skin);
        c.Ellipse(9, y, 4, 3, skin.Highlighted(0.15f));
        c.Set(11, y, StreetPalette.Hex(0x14121a));
        c.Line(4, y + 1, 0, frame >= 2 ? y : y + 2, skin.Shadowed(0.15f), 1);
        int step = frame == 2 ? 1 : 0;
        c.Rect(5 - step, y + 3, 1, 1, skin.Shadowed(0.3f));
        c.Rect(9 + step, y + 3, 1, 1, skin.Shadowed(0.3f));
        return c;
    }

    private static PixelCanvas Crab(int variant, int frame)
    {
        PixelCanvas c = new(10, 6);
        Color shell = variant == 1 ? StreetPalette.Hex(0xb88a68) : StreetPalette.Hex(0xc8503a);
        c.Ellipse(2, 2, 6, 3, shell);
        c.Rect(1, frame == 1 ? 0 : 1, 2, 2, shell.Highlighted(0.2f));
        c.Rect(7, frame == 1 ? 1 : 0, 2, 2, shell.Highlighted(0.2f));
        c.Set(3, 1, StreetPalette.Hex(0xf0f0e8));
        c.Set(6, 1, StreetPalette.Hex(0xf0f0e8));
        int step = frame == 2 ? 1 : 0;
        foreach (int x in new[] { 2, 4, 6 })
        {
            c.Set(x + step - (x == 6 ? 1 : 0), 5, shell.Shadowed(0.3f));
        }

        return c;
    }

    private static PixelCanvas Butterfly(int variant, int frame)
    {
        PixelCanvas c = new(8, 7);
        Color wing = variant == 1 ? StreetPalette.Hex(0xf0e060) : StreetPalette.Hex(0xe8782a);
        Color edge = StreetPalette.Hex(0x2a2220);
        int spread = frame switch { 3 => 3, 4 => 1, 2 => 2, 1 => 1, _ => 0 };
        int wingW = frame == 1 ? 3 : 4;
        c.Rect(3, 2, 2, 4, edge);
        if (spread == 0)
        {
            c.Rect(2, 1, 4, 4, wing);
            c.Rect(3, 1, 2, 4, edge);
        }
        else
        {
            c.Ellipse(frame == 1 ? 1 : 0, 3 - spread + 1, wingW, 3 + spread, wing);
            c.Ellipse(4, 3 - spread + 1, wingW, 3 + spread, wing);
            c.Set(1, 4, edge);
            c.Set(6, 4, edge);
        }

        c.Set(3, 0, edge);
        c.Set(4, 0, edge);
        return c;
    }
}
