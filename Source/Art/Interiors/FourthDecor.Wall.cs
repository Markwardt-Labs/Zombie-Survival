namespace Markwardt.ZombieSurvival;

internal static partial class FourthDecor
{
    private static readonly Color dried = InteriorPalette.Hex(0x5a1a1e);

    public static void MeatHooks(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(0, 0, 56, 4, InteriorPalette.Steel);
        for (int i = 0; i < 5; i++)
        {
            int x = 6 + (i * 11);
            c.Rect(x, 4, 1, 4, InteriorPalette.Steel.Dark);
            c.Set(x - 1, 8, InteriorPalette.Steel.Mid);
            c.Set(x, 9, InteriorPalette.Steel.Mid);
            if (r.Randf() < 0.6f)
            {
                InteriorMat meat = InteriorMat.Hex(r.Randf() < 0.5f ? 0xb86a62 : 0x9a4a46);
                int h = r.RandiRange(14, 22);
                c.Ellipse(x - 4, 9, 9, h, meat.Mid);
                c.Rect(x - 2, 11, 2, h - 6, meat.Light);
                c.Rect(x + 1, 12, 2, h - 6, meat.Dark);
                c.Rect(x, 9 + h, 1, 3, dried);
            }
        }

        c.Dust(0, 0, 56, 34, r, 0.15f);
    }

    public static void FireHoseCabinet(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat red = InteriorMat.Hex(0xa8302c);
        c.Part(0, 0, 22, 30, red);
        c.Rect(3, 3, 16, 24, InteriorPalette.Glass.Dark);
        c.Rect(3, 3, 16, 1, InteriorPalette.Glass.Hi);
        c.Ellipse(5, 6, 12, 12, InteriorPalette.Hex(0xd8d4c8));
        c.Ellipse(7, 8, 8, 8, InteriorPalette.Glass.Dark);
        c.Ellipse(9, 10, 4, 4, InteriorPalette.Steel.Mid);
        c.Rect(6, 20, 10, 4, InteriorPalette.Hex(0xd8d4c8));
        c.Rect(6, 22, 10, 1, InteriorPalette.Hex(0xb8b4a8));
        if (r.Randf() < 0.35f)
        {
            c.Line(4, 4, 14, 16, InteriorPalette.Glass.Hi, 1);
            c.Line(14, 16, 18, 14, InteriorPalette.Glass.Hi, 1);
        }

        c.Dust(0, 0, 22, 30, r, 0.3f);
    }

    public static void WallBloodSpray(PixelCanvas c, RandomNumberGenerator r)
    {
        Color blood = InteriorPalette.Blood;
        int cx = 8 + r.RandiRange(0, 6);
        c.Ellipse(cx, 8, 14, 9, blood.WithAlpha(0.7f));
        c.Ellipse(cx + 3, 10, 8, 5, blood.WithAlpha(0.8f));
        for (int i = 0; i < 16; i++)
        {
            int x = cx + r.RandiRange(-8, 18);
            int y = r.RandiRange(1, 14);
            c.Set(x, y, blood.WithAlpha(0.75f));
            if (r.Randf() < 0.3f)
            {
                c.Set(x + 1, y, blood.WithAlpha(0.6f));
            }
        }

        for (int i = 0; i < 4; i++)
        {
            int x = cx + 1 + (i * 3);
            int length = r.RandiRange(4, 12);
            c.Rect(x, 13, 1, length, blood.WithAlpha(0.7f));
            c.Set(x, 13 + length, blood.Shadowed(0.3f).WithAlpha(0.8f));
        }
    }

    public static void WallMold(PixelCanvas c, RandomNumberGenerator r)
    {
        Color[] tones = [InteriorPalette.Hex(0x2e3a2a), InteriorPalette.Hex(0x3e4a30), InteriorPalette.Hex(0x1e241e)];
        for (int i = 0; i < 6; i++)
        {
            int x = r.RandiRange(2, 24);
            int y = r.RandiRange(4, 20);
            c.Ellipse(x, y, r.RandiRange(5, 10), r.RandiRange(4, 8), tones[i % 3].WithAlpha(0.45f));
        }

        for (int i = 0; i < 24; i++)
        {
            c.Set(r.RandiRange(1, 34), r.RandiRange(1, 28), tones[r.RandiRange(0, 2)].WithAlpha(0.8f));
        }
    }

    public static void WallBulletHoles(PixelCanvas c, RandomNumberGenerator r)
    {
        Color plaster = InteriorPalette.Hex(0xc8c0ae);
        int count = r.RandiRange(4, 7);
        for (int i = 0; i < count; i++)
        {
            int x = 3 + (i * 3) + r.RandiRange(-1, 1);
            int y = 3 + r.RandiRange(0, 17);
            c.Rect(x, y, 2, 2, InteriorPalette.Hex(0x1a181e));
            c.Set(x - 1, y - 1, plaster.WithAlpha(0.6f));
            c.Set(x + 2, y + 2, plaster.WithAlpha(0.5f));
            c.Set(x + 1, y + 3, InteriorPalette.Hex(0x5a5248).WithAlpha(0.6f));
            if (r.Randf() < 0.4f)
            {
                c.Line(x, y, x + r.RandiRange(-4, 4), Math.Min(23, y + r.RandiRange(3, 6)), InteriorPalette.Hex(0x3a3640).WithAlpha(0.6f), 1);
            }
        }
    }

    public static void WallPennants(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Line(0, 1, 30, 5, InteriorPalette.Hex(0x3a3038), 1);
        c.Line(30, 5, 59, 1, InteriorPalette.Hex(0x3a3038), 1);
        for (int i = 0; i < 9; i++)
        {
            int x = 3 + (i * 6);
            int sag = (int)(4f * Math.Sin(Math.PI * x / 59.0));
            Color tone = InteriorPalette.Pick(r, [InteriorPalette.Hex(0xb8483a), InteriorPalette.Hex(0xd0aa30), InteriorPalette.Hex(0x4a78b0), InteriorPalette.Hex(0x4a8a5a), InteriorPalette.Hex(0xe0d8c0)]);
            c.Polygon([new Vector2I(x, 1 + sag), new Vector2I(x + 5, 1 + sag), new Vector2I(x + 2, 10 + sag)], tone);
            c.Rect(x, 1 + sag, 5, 1, tone.Highlighted(0.3f));
        }
    }

    public static void WallGraffitiTag(PixelCanvas c, RandomNumberGenerator r)
    {
        Color paint = InteriorPalette.Pick(r, [InteriorPalette.Hex(0xc8403a), InteriorPalette.Hex(0x3a8ac0), InteriorPalette.Hex(0xd8c030), InteriorPalette.Hex(0x58b058), InteriorPalette.Hex(0xe0e0e0)]);
        int x = 3;
        for (int i = 0; i < 5; i++)
        {
            int top = 6 + r.RandiRange(0, 4);
            c.Line(x, 22, x + 3, top, paint, 2);
            c.Line(x + 3, top, x + 7, 22 - r.RandiRange(0, 5), paint, 2);
            x += 7 + r.RandiRange(0, 1);
        }

        c.Line(2, 26, 40, 24, paint.Shadowed(0.2f), 1);
        c.Line(8, 4, 12, 1, paint, 1);
        c.Line(12, 1, 16, 4, paint, 1);
        for (int i = 0; i < 4; i++)
        {
            int dx = 4 + r.RandiRange(0, 34);
            c.Rect(dx, 23, 1, r.RandiRange(2, 6), paint.WithAlpha(0.8f));
        }
    }

    public static void WallJars(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(0, 17, 44, 5, wood);
        int x = 2;
        while (x < 40)
        {
            int w = Math.Min(r.RandiRange(4, 6), c.Width - 1 - x);
            int h = r.RandiRange(8, 14);
            Color contents = InteriorPalette.Pick(r, [InteriorPalette.Hex(0xc07a38), InteriorPalette.Hex(0x8a2f3a), InteriorPalette.Hex(0xd8c070), InteriorPalette.Hex(0x6a8a44), InteriorPalette.Hex(0xe0d8c0)]);
            c.Rect(x, 17 - h, w, h, InteriorPalette.Glass.Mid.WithAlpha(0.85f));
            c.Rect(x + 1, 19 - h, w - 2, h - 4, contents);
            c.Rect(x, 17 - h, w, 2, InteriorPalette.Steel.Dark);
            c.Rect(x, 17 - h, 1, h, InteriorPalette.Glass.Hi);
            x += w + r.RandiRange(0, 1);
        }

        c.Dust(0, 0, 44, 22, r, 0.3f);
    }

    public static void WallWaterStain(PixelCanvas c, RandomNumberGenerator r)
    {
        Color brown = InteriorPalette.Hex(0x6a5230);
        c.Ellipse(4, 2, 22, 9, brown.WithAlpha(0.35f));
        c.Ellipse(8, 3, 14, 6, brown.WithAlpha(0.35f));
        for (int i = 0; i < 5; i++)
        {
            int x = 6 + (i * 4) + r.RandiRange(0, 1);
            int length = r.RandiRange(8, 28);
            c.Rect(x, 8, 1 + (i % 2), length, brown.WithAlpha(0.3f));
            c.Rect(x, 8 + length - 2, 1, 2, brown.WithAlpha(0.5f));
        }
    }

    public static void FloorScuffs(PixelCanvas c, RandomNumberGenerator r)
    {
        for (int i = 0; i < 6; i++)
        {
            int x = r.RandiRange(1, 24);
            int y = r.RandiRange(1, 8);
            c.Line(x, y, x + r.RandiRange(4, 9), y + r.RandiRange(-1, 1), InteriorPalette.Hex(0x15121a).WithAlpha(0.28f), 1);
        }

        for (int i = 0; i < 5; i++)
        {
            c.Set(r.RandiRange(1, 32), r.RandiRange(1, 8), InteriorPalette.Dust.WithAlpha(0.3f));
        }
    }

    public static void FloorAsh(PixelCanvas c, RandomNumberGenerator r)
    {
        // A burnt out fire: a thin scorch under pale ash and charred sticks. A solid dark patch reads as a hole in the floor.
        Color scorch = InteriorPalette.Hex(0x2a2628);
        Color ash = InteriorPalette.Hex(0x8c867e);
        Color pale = InteriorPalette.Hex(0xb8b2a8);
        c.Ellipse(3, 2, 22, 8, scorch.WithAlpha(0.28f));
        c.Ellipse(7, 3, 15, 6, ash.WithAlpha(0.7f));
        c.Ellipse(10, 4, 8, 3, pale.WithAlpha(0.7f));
        c.Line(8, 8, 17, 4, scorch.WithAlpha(0.9f), 1);
        c.Line(12, 4, 21, 7, scorch.WithAlpha(0.9f), 1);
        for (int i = 0; i < 16; i++)
        {
            c.Set(r.RandiRange(1, 28), r.RandiRange(1, 10), (r.Randf() < 0.5f ? ash : pale).WithAlpha(0.75f));
        }
    }

    public static void DragMarks(PixelCanvas c, RandomNumberGenerator r)
    {
        Color blood = InteriorPalette.Blood;
        int bend = r.RandiRange(-2, 2);
        c.Line(1, 3, 38, 3 + bend, blood.WithAlpha(0.6f), 2);
        c.Line(2, 7, 37, 7 + bend, blood.WithAlpha(0.45f), 1);
        c.Ellipse(30, 2, 9, 6, blood.WithAlpha(0.7f));
        for (int i = 0; i < 5; i++)
        {
            c.Set(r.RandiRange(2, 30), r.RandiRange(1, 8), blood.WithAlpha(0.7f));
        }
    }

    public static void ShellCasings(PixelCanvas c, RandomNumberGenerator r)
    {
        Color brass = InteriorPalette.Brass.Light;
        for (int i = 0; i < 6; i++)
        {
            int x = r.RandiRange(1, 16);
            int y = r.RandiRange(1, 6);
            c.Set(x, y, brass);
            c.Set(x + 1, y, brass.Shadowed(0.35f));
        }
    }

    public static void PlayMat(PixelCanvas c, RandomNumberGenerator r)
    {
        Color[] tones = [InteriorPalette.Hex(0xc8403a), InteriorPalette.Hex(0x3a8ac0), InteriorPalette.Hex(0xd8c030), InteriorPalette.Hex(0x58b058)];
        int shift = r.RandiRange(0, 3);
        for (int row = 0; row < 3; row++)
        {
            for (int col = 0; col < 5; col++)
            {
                InteriorMat tile = InteriorMat.From(tones[(row + col + shift) % 4].Mixed(InteriorPalette.Dust, 0.15f));
                c.Rect(col * 8, 1 + (row * 6), 8, 6, tile.Mid);
                c.Rect(col * 8, 1 + (row * 6), 8, 1, tile.Light);
                c.Rect(col * 8, 6 + (row * 6), 8, 1, tile.Dark);
                c.Rect(col * 8 + 7, 1 + (row * 6), 1, 6, tile.Dark);
            }
        }

        c.Dust(0, 0, 40, 20, r, 0.2f);
    }
}
