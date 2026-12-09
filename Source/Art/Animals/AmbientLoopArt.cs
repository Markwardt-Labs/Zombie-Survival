namespace Markwardt.ZombieSurvival;

/// <summary>Paints the frames of the looping ambient sprites: flags, flames, steam, drips, vents, swaying signs, smoke and a blinking light. Plain CPU work, so it runs on workers like all ambient art.</summary>
internal static partial class AmbientLoopArt
{
    private static readonly Color outline = StreetPalette.Hex(0x1c1620);

    /// <summary>Paints one frame of a loop.</summary>
    public static PixelCanvas Paint(AmbientLoopKind kind, int frame, int variant)
        => kind switch
        {
            >= AmbientLoopKind.FlySwarm => PaintSixteenth(kind, frame),
            >= AmbientLoopKind.ScreenFlicker => PaintEleventh(kind, frame, variant),
            AmbientLoopKind.Flag => Flag(frame),
            AmbientLoopKind.Flame => Flame(frame),
            AmbientLoopKind.Steam => Steam(frame),
            AmbientLoopKind.Drip => Drip(frame),
            AmbientLoopKind.Vent => Vent(frame),
            AmbientLoopKind.HangingSign => HangingSign(frame, variant),
            AmbientLoopKind.Smoke => Smoke(frame),
            AmbientLoopKind.RadioBlink => Radio(frame),
            _ => PaintMore(kind, frame, variant),
        };

    private static PixelCanvas Flag(int frame)
    {
        PixelCanvas c = new(16, 30);
        StreetPaint.Cyl(c, 1, 3, 2, 27, StreetPalette.Steel);
        c.Ellipse(0, 1, 4, 4, StreetPalette.Hex(0xb89a48));
        Color red = StreetPalette.Hex(0x9a3a34);
        Color pale = StreetPalette.Hex(0xc8c0a8);
        float phase = frame * 2.1f;
        for (int x = 0; x < 12; x++)
        {
            int wave = (int)MathF.Round(MathF.Sin(phase + (x * 0.75f)) * (0.4f + (x * 0.12f)));
            for (int y = 0; y < 8; y++)
            {
                Color band = y is >= 3 and <= 4 ? pale : red;
                float shade = MathF.Cos(phase + (x * 0.75f)) * 0.14f;
                c.Set(4 + x, 3 + y + wave, shade >= 0 ? band.Highlighted(shade) : band.Shadowed(-shade));
            }
        }

        c.Outline(outline);
        return c;
    }

    private static PixelCanvas Flame(int frame)
    {
        PixelCanvas c = new(10, 14);
        int lean = frame - 1;
        Color outer = StreetPalette.Hex(0xc8602a);
        Color mid = StreetPalette.Hex(0xe8902a);
        Color core = StreetPalette.Hex(0xf0d060);
        c.Polygon([new(1, 13), new(1, 8), new(2 + lean, 4), new(4, 0 + (frame % 2)), new(5 + lean, 5), new(7, 2 + frame), new(8, 8), new(8, 13)], outer);
        c.Polygon([new(2, 13), new(2, 9), new(4 + lean, 5), new(5, 3 + (frame % 2)), new(6, 8), new(7, 13)], mid);
        c.Polygon([new(3, 13), new(3, 10), new(5, 7 - (frame % 2)), new(6, 10), new(6, 13)], core);
        c.Set(8 - frame, 1 + (frame * 2), core);
        return c;
    }

    private static PixelCanvas Steam(int frame)
    {
        PixelCanvas c = new(14, 24);
        for (int i = 0; i < 4; i++)
        {
            float t = ((i * 0.25f) + (frame * 0.0625f)) % 1f;
            int y = 21 - (int)(t * 20f);
            int radius = 2 + (int)(t * 3f);
            int x = 7 + (int)(MathF.Sin((t * 5f) + i) * 2.5f);
            float alpha = (1f - t) * 0.6f;
            c.Ellipse(x - radius, y - radius, radius * 2, radius * 2, StreetPalette.Hex(0xe0e4e8).WithAlpha(alpha));
            c.Ellipse(x - radius + 1, y - radius + 1, Math.Max(1, (radius * 2) - 3), Math.Max(1, (radius * 2) - 3), StreetPalette.Hex(0xf4f6f8).WithAlpha(alpha * 0.8f));
        }

        return c;
    }

    private static PixelCanvas Drip(int frame)
    {
        PixelCanvas c = new(6, 20);
        Color water = StreetPalette.Glass.Light;
        if (frame == 0)
        {
            c.Rect(2, 0, 2, 2, water);
            c.Set(2, 2, water.WithAlpha(0.7f));
        }
        else if (frame == 1)
        {
            c.Rect(2, 9, 2, 3, water);
            c.Set(2, 9, StreetPalette.Glass.Glint);
            c.Set(3, 8, water.WithAlpha(0.6f));
        }
        else
        {
            c.Set(1, 18, water.WithAlpha(0.8f));
            c.Set(4, 18, water.WithAlpha(0.8f));
            c.Rect(0, 19, 6, 1, water.WithAlpha(0.7f));
            c.Set(2, 17, StreetPalette.Glass.Glint.WithAlpha(0.8f));
            c.Set(3, 16, water.WithAlpha(0.5f));
        }

        return c;
    }

    private static PixelCanvas Vent(int frame)
    {
        PixelCanvas c = new(12, 14);
        StreetRamp metal = StreetPalette.Steel;
        c.Rect(2, 10, 8, 4, metal.Dark);
        c.Rect(2, 10, 8, 1, metal.Light);
        c.Ellipse(0, 0, 12, 12, metal.Mid);
        c.Ellipse(0, 0, 11, 11, metal.Light);
        for (int x = 1; x < 11; x++)
        {
            bool slat = (x + frame) % 4 < 2;
            for (int y = 2; y < 10; y++)
            {
                if (c.Get(x, y).A > 0.5f)
                {
                    c.Put(x, y, slat ? metal.Dark : metal.Light);
                }
            }
        }

        c.Rect(5, 0, 2, 2, metal.Glint);
        c.Outline(outline);
        return c;
    }

    private static PixelCanvas HangingSign(int frame, int variant)
    {
        PixelCanvas c = new(18, 22);
        int sway = frame switch { 1 => 1, 3 => -1, _ => 0 };
        StreetRamp iron = StreetPalette.IronDark;
        c.Rect(0, 1, 16, 2, iron.Mid);
        c.Line(1, 8, 8, 2, iron.Mid, 1);
        c.Rect(0, 0, 2, 12, iron.Dark);
        StreetRamp board = StreetRamp.Hex(variant switch { 0 => 0x8a6a3a, 1 => 0x4a5a6a, 2 => 0x5a3a3a, _ => 0x3a6a4a });
        int bx = 5 + sway;
        c.Line(bx + 1, 3, 6, 3, StreetPalette.Cloth.Dark, 1);
        c.Line(bx + 1, 3, bx + 1, 8, StreetPalette.Cloth.Dark, 1);
        c.Line(bx + 9, 3, bx + 9, 8, StreetPalette.Cloth.Dark, 1);
        c.Line(bx + 9, 3, 13, 3, StreetPalette.Cloth.Dark, 1);
        StreetPaint.Slab(c, bx, 8, 11, 12, board);
        Color mark = StreetPalette.Hex(0xe0d8b8);
        switch (variant)
        {
            case 0:
                c.Ellipse(bx + 2, 11, 7, 6, mark);
                c.Rect(bx + 3, 12, 5, 1, StreetPalette.Hex(0xb88a4a));
                break;
            case 1:
                c.Ellipse(bx + 2, 11, 7, 7, mark);
                c.Ellipse(bx + 4, 13, 3, 3, board.Mid);
                break;
            case 2:
                c.Rect(bx + 2, 11, 3, 6, mark);
                c.Rect(bx + 6, 11, 3, 6, mark.Shadowed(0.2f));
                c.Rect(bx + 5, 11, 1, 6, board.Deep);
                break;
            default:
                c.Rect(bx + 4, 10, 3, 8, mark);
                c.Rect(bx + 2, 12, 7, 3, mark);
                break;
        }

        c.Outline(outline);
        return c;
    }

    private static PixelCanvas Smoke(int frame)
    {
        PixelCanvas c = new(16, 30);
        for (int i = 0; i < 4; i++)
        {
            float t = ((i * 0.25f) + (frame * 0.0625f)) % 1f;
            int y = 27 - (int)(t * 25f);
            int radius = 2 + (int)(t * 4f);
            int x = 8 + (int)(MathF.Sin((t * 4f) + (i * 1.7f)) * 3f);
            float alpha = (1f - t) * 0.75f;
            Color tone = StreetPalette.Hex(0x4a4650).Mixed(StreetPalette.Hex(0x8a8a90), t);
            c.Ellipse(x - radius, y - radius, radius * 2, radius * 2, tone.WithAlpha(alpha));
            c.Ellipse(x - radius, y - radius, Math.Max(1, radius + 1), Math.Max(1, radius + 1), tone.Highlighted(0.2f).WithAlpha(alpha * 0.8f));
        }

        return c;
    }

    private static PixelCanvas Radio(int frame)
    {
        PixelCanvas c = new(7, 7);
        if (frame == 1)
        {
            c.Ellipse(0, 0, 7, 7, StreetPalette.Hex(0xff3a30).WithAlpha(0.35f));
            c.Ellipse(2, 2, 3, 3, StreetPalette.Hex(0xff5a48));
            c.Set(3, 3, StreetPalette.Hex(0xffd8c8));
        }
        else
        {
            c.Ellipse(2, 2, 3, 3, StreetPalette.Hex(0x5a1a1a));
            c.Set(3, 3, StreetPalette.Hex(0x7a2a2a));
        }

        return c;
    }
}
