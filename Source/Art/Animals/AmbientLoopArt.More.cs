namespace Markwardt.ZombieSurvival;

internal static partial class AmbientLoopArt
{
    private static PixelCanvas PaintMore(AmbientLoopKind kind, int frame, int variant)
        => kind switch
        {
            AmbientLoopKind.NeonFlicker => Neon(frame, variant),
            AmbientLoopKind.SpinFan => SpinFan(frame),
            AmbientLoopKind.FountainSplash => variant == 1 ? Drinking(frame) : Splash(frame),
            AmbientLoopKind.Campfire => Campfire(frame),
            AmbientLoopKind.Windsock => Windsock(frame),
            AmbientLoopKind.Clothesline => Clothesline(frame),
            AmbientLoopKind.RatTail => RatTail(frame),
            AmbientLoopKind.WireBirds => WireBirds(frame),
            AmbientLoopKind.CraneLight => CraneLight(frame),
            AmbientLoopKind.TrafficCycle => Traffic(frame),
            _ => PaintEighth(kind, frame),
        };

    private static PixelCanvas Neon(int frame, int variant)
    {
        string word = AmbientLoops.NeonWords[Math.Clamp(variant, 0, AmbientLoops.NeonWords.Length - 1)];
        Color tube = StreetPalette.Hex(variant switch { 0 => 0xff4a6a, 1 => 0x4ae0ff, _ => 0xffc040 });
        int w = PixelText.Measure(word) + 6;
        PixelCanvas c = new(w, 11);
        c.Rect(0, 0, w, 11, StreetPalette.Hex(0x1a1620));
        c.Rect(0, 0, w, 1, StreetPalette.Hex(0x3a3640));
        float level = frame switch { 0 => 1f, 1 => 0.45f, _ => 0.12f };
        Color lit = tube.Mixed(StreetPalette.Hex(0x2a2430), 1f - level);
        c.Frame(1, 1, w - 2, 9, lit.WithAlpha(0.55f + (0.45f * level)));
        PixelText.Draw(c, word, 3, 3, level > 0.3f ? lit.Lightened(0.15f * level) : lit);
        if (level > 0.3f)
        {
            c.Rect(3, 9, w - 6, 1, tube.WithAlpha(0.3f));
        }

        c.Outline(outline);
        return c;
    }

    private static PixelCanvas SpinFan(int frame)
    {
        PixelCanvas c = new(14, 12);
        StreetRamp metal = StreetPalette.Steel;
        c.Rect(1, 9, 12, 3, metal.Dark);
        c.Rect(1, 9, 12, 1, metal.Light);
        c.Ellipse(0, 0, 14, 11, metal.Mid);
        c.Ellipse(1, 1, 12, 9, StreetPalette.Soot);
        float angle = frame * MathF.PI / 4f;
        for (int blade = 0; blade < 2; blade++)
        {
            float a = angle + (blade * MathF.PI);
            int dx = (int)MathF.Round(MathF.Cos(a) * 5f);
            int dy = (int)MathF.Round(MathF.Sin(a) * 4f);
            c.Line(7, 5, 7 + dx, 5 + dy, metal.Light, 2);
        }

        c.Rect(6, 4, 2, 2, metal.Dark);
        c.Outline(outline);
        return c;
    }

    private static PixelCanvas Splash(int frame)
    {
        PixelCanvas c = new(16, 20);
        Color water = StreetPalette.Hex(0xcfe8f4);
        for (int jet = -1; jet <= 1; jet++)
        {
            int height = jet == 0 ? 14 : 9;
            for (int i = 0; i < 9; i++)
            {
                float t = ((i / 9f) + (frame * 0.25f)) % 1f;
                float y = 19f - (MathF.Sin(t * MathF.PI) * height);
                float x = 8f + (jet * t * 6f);
                c.Rect((int)MathF.Round(x), (int)MathF.Round(y), 2, t < 0.5f ? 2 : 1, t < 0.5f ? water : water.Shadowed(0.1f).WithAlpha(0.9f));
            }
        }

        c.Rect(7, 17, 2, 3, water.WithAlpha(0.9f));
        c.Set(3 + frame, 19, water.WithAlpha(0.7f));
        c.Set(12 - frame, 19, water.WithAlpha(0.7f));
        return c;
    }

    private static PixelCanvas Drinking(int frame)
    {
        PixelCanvas c = new(10, 8);
        Color water = StreetPalette.Hex(0xcfe8f4);
        int rise = 2 + frame;
        for (int i = 0; i < 6; i++)
        {
            float t = i / 5f;
            c.Set(2 + (int)(t * 5f), 7 - (int)MathF.Round(MathF.Sin(t * MathF.PI) * rise), water);
        }

        c.Set(8, 7, water.WithAlpha(0.7f));
        return c;
    }

    private static PixelCanvas Campfire(int frame)
    {
        PixelCanvas c = new(14, 16);
        Color log = StreetPalette.WoodDark.Mid;
        c.Line(1, 14, 12, 12, log, 2);
        c.Line(2, 12, 11, 15, StreetPalette.Wood.Mid, 2);
        c.Rect(0, 15, 3, 1, StreetPalette.Concrete.Dark);
        c.Rect(11, 15, 3, 1, StreetPalette.Concrete.Dark);
        int lean = frame - 1;
        Color outer = StreetPalette.Hex(0xc8602a);
        Color mid = StreetPalette.Hex(0xe8902a);
        Color core = StreetPalette.Hex(0xf0d060);
        c.Polygon([new(2, 13), new(2, 8), new(4 + lean, 3), new(7, frame % 2), new(9 + lean, 4), new(12, 9), new(11, 13)], outer);
        c.Polygon([new(4, 13), new(4, 9), new(6 + lean, 5), new(7, 3 + (frame % 2)), new(9, 9), new(9, 13)], mid);
        c.Polygon([new(5, 13), new(6, 9 - (frame % 2)), new(8, 13)], core);
        c.Set(10 - frame, 1 + frame, core);
        c.Set(3 + frame, 2, mid);
        return c;
    }

    private static PixelCanvas Windsock(int frame)
    {
        PixelCanvas c = new(18, 26);
        StreetPaint.Cyl(c, 1, 3, 2, 23, StreetPalette.Steel);
        c.Ellipse(0, 1, 4, 4, StreetPalette.Steel.Light);
        int lift = frame;
        for (int i = 0; i < 5; i++)
        {
            int x = 4 + (i * 2);
            int drop = Math.Max(0, ((4 - i) * (2 - lift)) / 2);
            int h = 6 - (i / 2);
            Color band = i % 2 == 0 ? StreetPalette.Hex(0xe86a24) : StreetPalette.Hex(0xe8e4dc);
            c.Rect(x, 3 + drop, 2, h, band);
            c.Rect(x, 3 + drop, 2, 1, band.Lightened(0.2f));
        }

        c.Outline(outline);
        return c;
    }

    private static PixelCanvas Clothesline(int frame)
    {
        PixelCanvas c = new(40, 18);
        Color rope = StreetPalette.Hex(0xc8c0b0);
        for (int x = 0; x < 40; x++)
        {
            c.Set(x, 1 + (int)MathF.Round(MathF.Sin(x / 39f * MathF.PI) * 2f), rope);
        }

        Color[] cloth = [StreetPalette.Hex(0xd8d4c8), StreetPalette.Hex(0x6a8ab0), StreetPalette.Hex(0xc87a6a), StreetPalette.Hex(0xe0c870)];
        for (int i = 0; i < 4; i++)
        {
            int sway = (frame + i) % 3 - 1;
            int x = 3 + (i * 9);
            int h = 8 + (i % 2 * 3);
            int w = 6;
            int sag = 2 + (int)MathF.Round(MathF.Sin((x + 3) / 39f * MathF.PI) * 2f);
            for (int y = 0; y < h; y++)
            {
                int shift = (y * sway) / 5;
                c.Rect(x + shift, sag + y, w, 1, y == 0 ? cloth[i].Lightened(0.2f) : cloth[i]);
                c.Set(x + shift + w - 1, sag + y, cloth[i].Shadowed(0.2f));
            }

            c.Set(x + 1, sag - 1, StreetPalette.Hex(0xa86a3a));
        }

        c.Outline(outline);
        return c;
    }

    private static PixelCanvas RatTail(int frame)
    {
        PixelCanvas c = new(12, 6);
        Color fur = StreetPalette.Hex(0x6a5a50);
        c.Ellipse(1, 1, 7, 4, fur);
        c.Ellipse(6, 2, 4, 3, fur.Lightened(0.1f));
        c.Set(9, 3, StreetPalette.Hex(0xd8a0a0));
        c.Set(8, 2, StreetPalette.Soot);
        c.Set(7, 1, StreetPalette.Hex(0xb89090));
        Color tail = StreetPalette.Hex(0xb08078);
        switch (frame)
        {
            case 0:
                c.Line(1, 4, 0, 5, tail, 1);
                break;
            case 1:
                c.Line(1, 3, 0, 2, tail, 1);
                c.Set(0, 1, tail);
                break;
            default:
                c.Line(1, 4, 0, 4, tail, 1);
                c.Set(0, 3, tail);
                break;
        }

        c.Outline(outline);
        return c;
    }

    private static PixelCanvas WireBirds(int frame)
    {
        PixelCanvas c = new(30, 14);
        Color wire = StreetPalette.Hex(0x2a2630);
        for (int x = 0; x < 30; x++)
        {
            c.Set(x, 9 + (int)MathF.Round(MathF.Sin(x / 29f * MathF.PI) * 2f), wire);
        }

        Color[] feathers = [StreetPalette.Hex(0x2a2a34), StreetPalette.Hex(0x4a4650), StreetPalette.Hex(0x3a323a)];
        for (int i = 0; i < 3; i++)
        {
            int x = 4 + (i * 9);
            int y = 9 + (int)MathF.Round(MathF.Sin((x + 2) / 29f * MathF.PI) * 2f);
            Color body = feathers[i];
            c.Ellipse(x, y - 5, 6, 5, body);
            int bob = (frame + i) % 3 == 0 ? 1 : 0;
            c.Ellipse(x + 4, y - 7 + bob, 3, 3, body.Lightened(0.08f));
            c.Set(x + 7, y - 6 + bob, StreetPalette.Hex(0xd8a030));
            c.Line(x, y - 3, x - 2, y - 1 + ((frame + i) % 2), body, 1);
            c.Set(x + 1, y, wire);
            c.Set(x + 3, y, wire);
        }

        return c;
    }

    private static PixelCanvas CraneLight(int frame)
    {
        PixelCanvas c = new(5, 5);
        if (frame == 0)
        {
            c.Ellipse(1, 1, 3, 3, StreetPalette.Hex(0x4a2a24));
            return c;
        }

        Color tone = frame == 1 ? StreetPalette.Hex(0xffa828) : StreetPalette.Hex(0xfff4e0);
        c.Ellipse(0, 0, 5, 5, tone.WithAlpha(0.35f));
        c.Ellipse(1, 1, 3, 3, tone);
        c.Set(2, 2, StreetPalette.Hex(0xffffff));
        return c;
    }

    private static PixelCanvas Traffic(int frame)
    {
        PixelCanvas c = new(6, 22);
        (int y, int rgb) = frame switch { 0 => (0, 0xff4036), 1 => (16, 0x3aff6a), _ => (8, 0xffd030) };
        Color tone = StreetPalette.Hex(rgb);
        c.Rect(0, y, 6, 6, tone.WithAlpha(0.3f));
        c.Rect(1, y + 1, 4, 4, tone);
        c.Set(1, y + 1, tone.Lightened(0.5f));
        return c;
    }
}
