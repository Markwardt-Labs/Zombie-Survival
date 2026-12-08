namespace Markwardt.ZombieSurvival;

/// <summary>Paints the lightning bolts and the rainbow of the sky: six bolt shapes (a forked bolt, a sheet bolt, a ribbon, a double strike, a short stab and a far bolt) and one faint rainbow arc. Plain CPU painting, so it is safe on a worker thread.</summary>
internal static class SkyBoltArt
{
    /// <summary>The number of bolt shapes.</summary>
    public static readonly int Variants = 6;

    /// <summary>The width of a bolt image.</summary>
    public static readonly int BoltWidth = 56;

    /// <summary>The height of a bolt image.</summary>
    public static readonly int BoltHeight = 120;

    /// <summary>Paints a bolt shape, white with a pale blue glow, from the top of the image down to the skyline.</summary>
    public static Image Bolt(int variant)
    {
        PixelCanvas c = new(BoltWidth, BoltHeight);
        RandomNumberGenerator r = StreetPalette.Random(8800 + variant);
        Color core = new(1f, 1f, 0.96f);
        Color glow = new(0.7f, 0.82f, 1f, 0.55f);
        switch (variant % Variants)
        {
            case 0:
                Strike(c, r, 26, 0, 110, 4, core, glow);
                Strike(c, r, 26, 40, 86, 5, core, glow, 1);
                Strike(c, r, 28, 60, 100, 4, core, glow, -1);
                break;
            case 1:
                Strike(c, r, 30, 0, 100, 3, core, glow);
                c.Ellipse(8, 0, 42, 14, new Color(0.8f, 0.88f, 1f, 0.16f));
                break;
            case 2:
                Ribbon(c, r, 24, core, glow);
                break;
            case 3:
                Strike(c, r, 14, 0, 100, 4, core, glow);
                Strike(c, r, 40, 0, 112, 4, core, glow);
                break;
            case 4:
                Strike(c, r, 28, 0, 62, 4, core, glow);
                break;
            default:
                Strike(c, r, 28, 14, 74, 2, core.WithAlpha(0.8f), glow.WithAlpha(0.3f));
                break;
        }

        return c.Image;
    }

    private static void Strike(PixelCanvas c, RandomNumberGenerator r, int x, int top, int bottom, int jag, Color core, Color glow, int lean = 0)
    {
        int cx = x;
        int y = top;
        while (y < bottom)
        {
            int step = r.RandiRange(5, 11);
            int nx = Math.Clamp(cx + r.RandiRange(-jag, jag) + lean, 3, c.Width - 4);
            int ny = Math.Min(bottom, y + step);
            c.Line(cx, y, nx, ny, glow, 3);
            c.Line(cx, y, nx, ny, core, 1);
            if (r.Randf() < 0.28f && ny < bottom - 12)
            {
                int bx = Math.Clamp(nx + (r.Randf() < 0.5f ? -1 : 1) * r.RandiRange(8, 16), 3, c.Width - 4);
                c.Line(nx, ny, bx, ny + r.RandiRange(8, 16), glow, 2);
                c.Line(nx, ny, bx, ny + r.RandiRange(8, 16), core.WithAlpha(0.8f), 1);
            }

            cx = nx;
            y = ny;
        }
    }

    private static void Ribbon(PixelCanvas c, RandomNumberGenerator r, int x, Color core, Color glow)
    {
        int cx = x;
        for (int y = 0; y < 100; y += 3)
        {
            int nx = x + (int)MathF.Round(MathF.Sin(y / 11f) * 9f) + r.RandiRange(-1, 1);
            c.Line(cx, y, nx, y + 3, glow, 4);
            c.Line(cx, y, nx, y + 3, core, 2);
            cx = nx;
        }
    }

    /// <summary>The width of the rainbow image.</summary>
    public static readonly int RainbowWidth = 360;

    /// <summary>The height of the rainbow image.</summary>
    public static readonly int RainbowHeight = 130;

    /// <summary>Paints a faint rainbow arc with a soft edge, which the sky shows only after rain.</summary>
    public static Image Rainbow()
    {
        PixelCanvas c = new(RainbowWidth, RainbowHeight);
        Color[] bands = [new(0.9f, 0.3f, 0.3f), new(0.95f, 0.6f, 0.3f), new(0.95f, 0.9f, 0.4f), new(0.4f, 0.8f, 0.45f), new(0.35f, 0.6f, 0.9f), new(0.5f, 0.4f, 0.8f)];
        float cx = RainbowWidth / 2f;
        float cy = RainbowHeight + 70f;
        for (int y = 0; y < RainbowHeight; y++)
        {
            for (int x = 0; x < RainbowWidth; x++)
            {
                float d = MathF.Sqrt(((x - cx) * (x - cx)) + ((y - cy) * (y - cy)));
                float t = (d - 160f) / 4f;
                if (t < 0f || t >= bands.Length)
                {
                    continue;
                }

                float edge = Math.Min(Math.Min(t, bands.Length - t), 1f);
                c.Set(x, y, bands[(int)t].WithAlpha(0.7f * edge));
            }
        }

        return c.Image;
    }
}
