namespace Markwardt.ZombieSurvival;

internal static partial class AmbientLoopArt
{
    private static PixelCanvas PaintEighth(AmbientLoopKind kind, int frame)
        => kind switch
        {
            AmbientLoopKind.ChimneySmoke => ChimneySmoke(frame),
            AmbientLoopKind.RadarSweep => RadarSweep(frame),
            AmbientLoopKind.EngineLights => EngineLights(frame),
            AmbientLoopKind.TramSpark => TramSpark(frame),
            AmbientLoopKind.Bunting => Bunting(frame),
            AmbientLoopKind.GasFlare => GasFlare(frame),
            AmbientLoopKind.RoofSteam => RoofSteam(frame),
            AmbientLoopKind.Weathervane => Weathervane(frame),
            AmbientLoopKind.HangingLantern => HangingLantern(frame),
            AmbientLoopKind.BuoyLight => BuoyLight(frame),
            _ => PaintNinth(kind, frame),
        };

    private static void Puffs(PixelCanvas c, int frame, int x, int baseY, Color color, int count)
    {
        for (int i = 0; i < count; i++)
        {
            float t = ((i / (float)count) + (frame * 0.25f)) % 1f;
            int y = baseY - (int)(t * (baseY - 2));
            int sway = (int)MathF.Round(MathF.Sin((t * 5f) + i) * 2f);
            int r = 1 + (int)(t * 2.4f);
            c.Ellipse(x + sway - r, y - r, (r * 2) + 1, (r * 2) + 1, color.WithAlpha(0.85f - (t * 0.55f)));
        }
    }

    private static PixelCanvas ChimneySmoke(int frame)
    {
        PixelCanvas c = new(14, 30);
        StreetPaint.Slab(c, 3, 21, 8, 9, StreetPalette.Brick);
        c.Rect(2, 20, 10, 2, StreetPalette.Brick.Dark);
        Puffs(c, frame, 7, 19, StreetPalette.Hex(0xb8b4b0), 4);
        c.Outline(outline);
        return c;
    }

    private static PixelCanvas RadarSweep(int frame)
    {
        PixelCanvas c = new(20, 20);
        StreetRamp metal = StreetPalette.Steel;
        c.Rect(9, 10, 2, 9, metal.Dark);
        c.Rect(5, 17, 10, 3, metal.Mid);
        int[] widths = [16, 11, 5, 8];
        int w = widths[frame % 4];
        c.Ellipse(10 - (w / 2), 2, w, 8, metal.Light);
        c.Ellipse(10 - (w / 2) + 1, 3, Math.Max(1, w - 2), 6, metal.Mid);
        c.Rect(9, 0, 2, 4, metal.Dark);
        c.Set(10, 0, StreetPalette.RedLight);
        c.Outline(outline);
        return c;
    }

    private static PixelCanvas EngineLights(int frame)
    {
        PixelCanvas c = new(12, 6);
        Color red = StreetPalette.Hex(0xff3a30);
        Color blue = StreetPalette.Hex(0x3a6aff);
        Color dim = StreetPalette.Hex(0x3a3440);
        c.Rect(0, 1, 12, 4, StreetPalette.Soot);
        c.Rect(1, 0, 4, 5, frame == 0 ? red : dim);
        c.Rect(7, 0, 4, 5, frame == 2 ? blue : dim);
        if (frame == 0)
        {
            c.Rect(0, 0, 6, 1, red.Lightened(0.4f));
        }

        if (frame == 2)
        {
            c.Rect(6, 0, 6, 1, blue.Lightened(0.4f));
        }

        return c;
    }

    private static PixelCanvas TramSpark(int frame)
    {
        PixelCanvas c = new(10, 10);
        Color spark = StreetPalette.Hex(0xc8e8ff);
        c.Set(5, 5, spark);
        if (frame >= 1)
        {
            c.Line(5, 5, 8, 2, spark, 1);
            c.Line(5, 5, 2, 3, spark.Mixed(StreetPalette.Hex(0x6aa8ff), 0.5f), 1);
        }

        if (frame == 2)
        {
            c.Line(5, 5, 5, 0, spark, 1);
            c.Line(5, 5, 9, 7, spark, 1);
            c.Line(5, 5, 1, 8, spark.Mixed(StreetPalette.Hex(0x6aa8ff), 0.5f), 1);
        }

        return c;
    }

    private static PixelCanvas Bunting(int frame)
    {
        PixelCanvas c = new(30, 12);
        Color rope = StreetPalette.Hex(0xc8c0b0);
        Color[] flags = [StreetPalette.Hex(0xc8403a), StreetPalette.Hex(0xe8d040), StreetPalette.Hex(0x3a78c8), StreetPalette.Hex(0xe8e4dc), StreetPalette.Hex(0x4a9a52)];
        for (int x = 0; x < 30; x++)
        {
            c.Set(x, 1 + (int)MathF.Round(MathF.Sin(x / 29f * MathF.PI) * 2f), rope);
        }

        for (int i = 0; i < 6; i++)
        {
            int x = 2 + (i * 5);
            int y = 2 + (int)MathF.Round(MathF.Sin((x - 1) / 29f * MathF.PI) * 2f);
            int sway = ((frame + i) % 3) - 1;
            c.Polygon([new(x, y), new(x + 4, y), new(x + 2 + sway, y + 6)], flags[i % flags.Length]);
        }

        c.Outline(outline);
        return c;
    }

    private static PixelCanvas GasFlare(int frame)
    {
        PixelCanvas c = new(12, 30);
        StreetPaint.Cyl(c, 4, 14, 4, 16, StreetPalette.Iron);
        c.Rect(3, 12, 6, 3, StreetPalette.Iron.Dark);
        int h = 8 + (frame * 3 % 7);
        Color outer = StreetPalette.Hex(0xe86a1c);
        Color inner = StreetPalette.Hex(0xffd860);
        c.Polygon([new(3, 12), new(6 - frame, 12 - h), new(9, 12)], outer);
        c.Polygon([new(4, 12), new(6, 12 - (h * 2 / 3)), new(8, 12)], inner);
        c.Outline(outline);
        return c;
    }

    private static PixelCanvas RoofSteam(int frame)
    {
        PixelCanvas c = new(14, 28);
        StreetPaint.Cyl(c, 5, 20, 4, 8, StreetPalette.Steel);
        c.Rect(4, 19, 6, 2, StreetPalette.Steel.Light);
        Puffs(c, frame, 7, 18, StreetPalette.Hex(0xe4e8ec), 3);
        c.Outline(outline);
        return c;
    }

    private static PixelCanvas Weathervane(int frame)
    {
        PixelCanvas c = new(16, 20);
        Color iron = StreetPalette.Hex(0x2a2c34);
        c.Rect(7, 6, 2, 14, iron);
        c.Rect(3, 9, 10, 1, iron);
        c.Rect(7, 8, 2, 3, StreetPalette.Hex(0xb8944a));
        int dir = frame - 1;
        c.Polygon([new(7, 4), new(12 + dir, 3), new(14 + (dir * 2), 5), new(12 + dir, 7), new(7, 6)], iron);
        c.Polygon([new(7, 4), new(2 - dir, 1), new(3 - dir, 5), new(7, 6)], iron.Lightened(0.15f));
        c.Set(8, 5, StreetPalette.Hex(0xb8944a));
        c.Outline(outline);
        return c;
    }

    private static PixelCanvas HangingLantern(int frame)
    {
        PixelCanvas c = new(8, 14);
        Color iron = StreetPalette.Hex(0x2a2c34);
        c.Rect(0, 0, 7, 1, iron);
        int sway = frame - 1;
        c.Line(5, 1, 4 + sway, 4, iron, 1);
        c.Rect(2 + sway, 4, 5, 2, iron);
        c.Rect(2 + sway, 6, 5, 6, StreetPalette.Hex(0xffd070));
        c.Rect(3 + sway, 7, 3, 3, StreetPalette.Hex(0xfff0b0));
        c.Rect(2 + sway, 12, 5, 1, iron);
        c.Outline(outline);
        return c;
    }

    private static PixelCanvas BuoyLight(int frame)
    {
        PixelCanvas c = new(6, 8);
        c.Rect(1, 3, 4, 5, StreetPalette.Hex(0xc8403a));
        c.Rect(1, 5, 4, 1, StreetPalette.Hex(0xe8e4dc));
        Color lamp = frame switch { 0 => StreetPalette.Hex(0x4a3a3a), 1 => StreetPalette.Hex(0xff8a60), _ => StreetPalette.Hex(0xffe8a0) };
        c.Rect(2, 0, 2, 3, lamp);
        return c;
    }
}
