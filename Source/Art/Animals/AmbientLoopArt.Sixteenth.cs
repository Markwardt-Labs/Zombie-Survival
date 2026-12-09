namespace Markwardt.ZombieSurvival;

internal static partial class AmbientLoopArt
{
    private static PixelCanvas PaintSixteenth(AmbientLoopKind kind, int frame)
        => kind switch
        {
            AmbientLoopKind.FlySwarm => FlySwarm(frame),
            AmbientLoopKind.StreetMoths => StreetMoths(frame),
            _ => RoofCat(frame),
        };

    // Six or seven dark specks that circle a point, each on its own lazy loop, so the cloud shifts shape from frame to frame.
    private static PixelCanvas FlySwarm(int frame)
    {
        PixelCanvas c = new(18, 12);
        Color fly = StreetPalette.Hex(0x14121a);
        for (int i = 0; i < 7; i++)
        {
            float angle = (frame * 0.9f) + (i * 0.9f);
            float radius = 3f + (i % 3) * 1.6f;
            int x = 9 + (int)MathF.Round(MathF.Cos(angle) * (radius + 1.5f));
            int y = 6 + (int)MathF.Round(MathF.Sin(angle * (i % 2 == 0 ? 1f : -1f)) * radius * 0.6f);
            c.Rect(x, y, 2, 1, fly);
            c.Set(x, y - 1, StreetPalette.Hex(0xb8c4d0));
            if ((i + frame) % 2 == 0)
            {
                c.Set(x + 1, y + 1, StreetPalette.Hex(0xb8c4d0));
            }
        }

        return c;
    }

    // Pale moths that flutter round a lamp head, a few pixels of wing at a time.
    private static PixelCanvas StreetMoths(int frame)
    {
        PixelCanvas c = new(20, 16);
        Color wing = StreetPalette.Hex(0xefe6c8);
        (int X, int Y)[][] path = [[(4, 4), (14, 9), (9, 12), (16, 3)], [(7, 3), (12, 10), (5, 9), (15, 5)], [(10, 2), (16, 8), (4, 11), (12, 4)]];
        foreach ((int x, int y) in path[frame % 3])
        {
            c.Set(x, y, wing);
            c.Set(x + 1, y, frame % 2 == 0 ? wing.Shadowed(0.4f) : wing);
            c.Set(x, y - 1, frame % 2 == 0 ? wing : wing.Shadowed(0.4f));
        }

        return c;
    }

    // A cat sitting on the ridge in profile, facing right: frame 0 sits with the tail hanging, frame 1 curls the tail over its back, frame 2 turns the head toward the street with its eyes open.
    private static PixelCanvas RoofCat(int frame)
    {
        PixelCanvas c = new(16, 14);
        Color fur = StreetPalette.Hex(0x4a4650);
        Color light = fur.Highlighted(0.2f);
        c.Ellipse(3, 5, 9, 8, fur);
        c.Ellipse(5, 6, 4, 4, light);
        int headX = frame == 2 ? 10 : 9;
        c.Ellipse(headX, 1, 6, 6, fur);
        c.Polygon([new(headX, 2), new(headX, 0), new(headX + 2, 1)], fur);
        c.Polygon([new(headX + 4, 1), new(headX + 5, 0), new(headX + 5, 3)], fur);
        c.Set(headX + 4, 3, frame == 2 ? StreetPalette.Hex(0xe8d060) : StreetPalette.Hex(0x1a1820));
        c.Set(headX + 2, 3, frame == 1 ? StreetPalette.Hex(0x1a1820) : StreetPalette.Hex(0xe8d060));
        if (frame == 1)
        {
            c.Line(3, 10, 1, 5, fur, 2);
            c.Line(1, 5, 4, 3, fur, 2);
        }
        else
        {
            c.Line(3, 11, 0, 12, fur, 2);
            if (frame == 2)
            {
                c.Set(0, 11, fur);
            }
        }

        c.Rect(10, 11, 2, 3, fur.Shadowed(0.15f));
        return c;
    }
}
