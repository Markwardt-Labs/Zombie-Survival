namespace Markwardt.ZombieSurvival;

internal static partial class AmbientLoopArt
{
    private static PixelCanvas PaintNinth(AmbientLoopKind kind, int frame)
        => kind switch
        {
            AmbientLoopKind.LampMoths => LampMoths(frame),
            AmbientLoopKind.SignalBlink => SignalBlink(frame),
            AmbientLoopKind.TorchFlame => TorchFlame(frame),
            AmbientLoopKind.PatioGlow => PatioGlow(frame),
            AmbientLoopKind.BoilSteam => BoilSteam(frame),
            AmbientLoopKind.TankVent => TankVent(frame),
            AmbientLoopKind.HopperDust => HopperDust(frame),
            AmbientLoopKind.RoofBeacon => RoofBeacon(frame),
            AmbientLoopKind.HangingPlant => HangingPlant(frame),
            _ => StackPlume(frame),
        };

    private static PixelCanvas LampMoths(int frame)
    {
        PixelCanvas c = new(14, 12);
        Color wing = StreetPalette.Hex(0xe8e0c8);
        (int X, int Y)[][] path = [[(3, 3), (10, 6), (6, 9)], [(5, 2), (9, 8), (4, 8)], [(8, 3), (11, 7), (3, 6)]];
        foreach ((int x, int y) in path[frame % 3])
        {
            c.Set(x, y, wing);
            c.Set(x + 1, y, frame % 2 == 0 ? wing.Shadowed(0.35f) : wing);
            c.Set(x, y + 1, StreetPalette.Soot);
        }

        return c;
    }

    private static PixelCanvas SignalBlink(int frame)
    {
        PixelCanvas c = new(6, 6);
        Color lamp = frame switch { 0 => StreetPalette.Hex(0x4a3a24), 1 => StreetPalette.Hex(0xd88a30), _ => StreetPalette.Hex(0xffc860) };
        c.Rect(1, 1, 4, 4, lamp);
        c.Rect(0, 0, 6, 1, StreetPalette.Iron.Dark);
        c.Rect(2, 5, 2, 1, StreetPalette.Iron.Dark);
        return c;
    }

    private static PixelCanvas TorchFlame(int frame)
    {
        PixelCanvas c = new(10, 14);
        int h = 6 + (frame * 3 % 5);
        Color outer = StreetPalette.Hex(0xe8661c);
        Color inner = StreetPalette.Hex(0xffd860);
        c.Polygon([new(2, 13), new(5, 13 - h), new(8, 13)], outer);
        c.Polygon([new(4, 13), new(5, 13 - (h - 2) + (frame % 2)), new(6, 13)], inner);
        c.Set(5, 13 - h - 1, outer.WithAlpha(0.6f));
        return c;
    }

    private static PixelCanvas PatioGlow(int frame)
    {
        PixelCanvas c = new(12, 12);
        Color heat = StreetPalette.Hex(0xff9a40);
        for (int i = 0; i < 3; i++)
        {
            float t = ((i / 3f) + (frame * 0.33f)) % 1f;
            int y = 10 - (int)(t * 9f);
            int r = 2 + (int)(t * 2f);
            c.Ellipse(6 - r + (int)MathF.Round(MathF.Sin(t * 6f + i)), y - 1, (r * 2) + 1, 3, heat.WithAlpha(0.55f - (t * 0.4f)));
        }

        c.Rect(5, 9, 2, 2, StreetPalette.Hex(0xffe0a0));
        return c;
    }

    private static PixelCanvas BoilSteam(int frame)
    {
        PixelCanvas c = new(14, 18);
        Puffs(c, frame, 7, 17, StreetPalette.Hex(0xe0e4e8), 3);
        return c;
    }

    private static PixelCanvas TankVent(int frame)
    {
        PixelCanvas c = new(12, 16);
        Puffs(c, frame, 6, 15, StreetPalette.Hex(0xc8ccc4), 3);
        return c;
    }

    private static PixelCanvas HopperDust(int frame)
    {
        PixelCanvas c = new(14, 12);
        Color dust = StreetPalette.Hex(0xb8a888);
        for (int i = 0; i < 5; i++)
        {
            float t = ((i / 5f) + (frame * 0.2f)) % 1f;
            c.Set(3 + (i * 2) + (int)MathF.Round(MathF.Sin((t * 4f) + i)), 11 - (int)(t * 10f), dust.WithAlpha(0.9f - (t * 0.6f)));
        }

        return c;
    }

    private static PixelCanvas RoofBeacon(int frame)
    {
        PixelCanvas c = new(6, 10);
        c.Rect(2, 3, 2, 7, StreetPalette.Iron.Mid);
        Color lamp = frame switch { 0 => StreetPalette.Hex(0x4a2a2a), 1 => StreetPalette.Hex(0xd04a40), _ => StreetPalette.Hex(0xff8a7a) };
        c.Rect(1, 0, 4, 3, lamp);
        c.Outline(outline);
        return c;
    }

    private static PixelCanvas HangingPlant(int frame)
    {
        PixelCanvas c = new(10, 16);
        int sway = (frame % 3) - 1;
        c.Line(5, 0, 5 + sway, 5, StreetPalette.Hex(0x8a7a5e), 1);
        c.Rect(2 + sway, 5, 6, 4, StreetPalette.Brick.Mid);
        Color leaf = StreetPalette.Leaf.Light;
        c.Polygon([new(2 + sway, 6), new(0 + sway, 12), new(3 + sway, 9)], leaf);
        c.Polygon([new(8 + sway, 6), new(10 + sway, 13 - (frame % 2)), new(7 + sway, 9)], StreetPalette.Leaf.Mid);
        c.Polygon([new(4 + sway, 8), new(5 + sway, 15), new(6 + sway, 8)], leaf);
        c.Outline(outline);
        return c;
    }

    private static PixelCanvas StackPlume(int frame)
    {
        PixelCanvas c = new(16, 34);
        Puffs(c, frame, 8, 33, StreetPalette.Hex(0x6a666c), 5);
        return c;
    }
}
