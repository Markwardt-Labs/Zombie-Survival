namespace Markwardt.ZombieSurvival;

/// <summary>Small shaded shapes and effects shared by the backdrop painters.</summary>
internal static class BackdropPaint
{
    private static readonly int[] Bayer = [0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5];

    public static float Threshold(int x, int y)
        => (Bayer[((y & 3) * 4) + (x & 3)] + 0.5f) / 16f;

    /// <summary>A box lit from the upper left.</summary>
    public static void Slab(PixelCanvas c, int x, int y, int w, int h, BackdropRamp r)
    {
        c.Rect(x, y, w, h, r.Mid);
        c.Rect(x, y, w, 1, r.Light);
        c.Rect(x, y, 1, h, r.Light);
        c.Rect(x, y + h - 1, w, 1, r.Dark);
        c.Rect(x + w - 1, y, 1, h, r.Dark);
    }

    /// <summary>A vertical cylinder.</summary>
    public static void Cyl(PixelCanvas c, int x, int y, int w, int h, BackdropRamp r)
    {
        for (int i = 0; i < w; i++)
        {
            float t = (i + 0.5f) / w;
            Color color = t < 0.3f ? r.Light : t < 0.62f ? r.Mid : t < 0.85f ? r.Dark : r.Deep;
            if (w >= 5 && i == 1)
            {
                color = r.Glint;
            }

            c.Rect(x + i, y, 1, h, color);
        }
    }

    /// <summary>A horizontal cylinder.</summary>
    public static void HCyl(PixelCanvas c, int x, int y, int w, int h, BackdropRamp r)
    {
        for (int i = 0; i < h; i++)
        {
            float t = (i + 0.5f) / h;
            Color color = t < 0.3f ? r.Light : t < 0.62f ? r.Mid : t < 0.85f ? r.Dark : r.Deep;
            if (h >= 5 && i == 1)
            {
                color = r.Glint;
            }

            c.Rect(x, y + i, w, 1, color);
        }
    }

    /// <summary>A thick stroke whose left or top side is lit and right or bottom side is shaded.</summary>
    public static void Stroke(PixelCanvas c, int x0, int y0, int x1, int y1, int t, BackdropRamp r)
    {
        int dx = x1 - x0;
        int dy = y1 - y0;
        int n = Math.Max(Math.Abs(dx), Math.Abs(dy));
        bool steep = Math.Abs(dy) >= Math.Abs(dx);
        int half = t / 2;
        for (int i = 0; i <= n; i++)
        {
            int x = n == 0 ? x0 : (int)MathF.Round(x0 + (dx * i / (float)n));
            int y = n == 0 ? y0 : (int)MathF.Round(y0 + (dy * i / (float)n));
            if (steep)
            {
                c.Rect(x - half, y, t, 1, r.Mid);
                c.Set(x - half, y, r.Light);
                if (t > 1)
                {
                    c.Set(x - half + t - 1, y, r.Dark);
                }
            }
            else
            {
                c.Rect(x, y - half, 1, t, r.Mid);
                c.Set(x, y - half, r.Light);
                if (t > 1)
                {
                    c.Set(x, y - half + t - 1, r.Dark);
                }
            }
        }
    }

    /// <summary>A soft dithered glow. The city has no power, so this paints nothing; the signature stays for callers.</summary>
    public static void Halo(PixelCanvas c, int cx, int cy, int rx, int ry, Color color, float strength = 0.5f)
    {
    }

    /// <summary>Dark reflective glass: a cool blue-grey pane with a subtle lighter diagonal glint.</summary>
    public static void DarkGlass(PixelCanvas c, int x, int y, int w, int h)
    {
        for (int py = 0; py < h; py++)
        {
            c.Rect(x, y + py, w, 1, BackdropPalette.GlassDark.Mixed(BackdropPalette.GlassDeep, py / (float)Math.Max(1, h - 1)));
        }

        Color glint = BackdropPalette.GlassDark.Mixed(BackdropPalette.Moon, 0.22f);
        for (int py = 1; py < h - 1; py++)
        {
            int gx = x + w - 3 - (py * (w - 4) / Math.Max(1, h));
            if (gx > x && gx < x + w - 1)
            {
                c.Set(gx, y + py, glint);
                if ((py & 3) < 2 && gx + 1 < x + w)
                {
                    c.Set(gx + 1, y + py, glint.Shadowed(0.15f));
                }
            }
        }
    }

    /// <summary>Paints an irregular blotch only onto pixels that are already drawn, blending the color over them.</summary>
    public static void Blotch(PixelCanvas c, int cx, int cy, int rx, int ry, Color color, RandomNumberGenerator random, float roughness = 0.6f)
    {
        for (int y = cy - ry - 1; y <= cy + ry + 1; y++)
        {
            for (int x = cx - rx - 1; x <= cx + rx + 1; x++)
            {
                float nx = (x - cx) / (float)Math.Max(1, rx);
                float ny = (y - cy) / (float)Math.Max(1, ry);
                float d = (nx * nx) + (ny * ny) + ((random.Randf() - 0.5f) * roughness);
                if (d <= 1f && c.Get(x, y).A > 0.5f)
                {
                    c.Set(x, y, color);
                }
            }
        }
    }

    /// <summary>A vertical drip streak, fading out as it runs down.</summary>
    public static void Streak(PixelCanvas c, int x, int y, int length, Color color, RandomNumberGenerator random)
    {
        int px = x;
        for (int i = 0; i < length; i++)
        {
            float fade = 1f - (i / (float)length);
            if (random.Randf() < fade * 0.95f + 0.05f)
            {
                c.Set(px, y + i, color.WithAlpha(color.A * (0.35f + (fade * 0.65f))));
            }

            if (random.Randf() < 0.08f)
            {
                px += random.Randf() < 0.5f ? -1 : 1;
            }
        }
    }

    /// <summary>Draws a jagged crack on drawn pixels.</summary>
    public static void Crack(PixelCanvas c, int x, int y, int length, Color color, RandomNumberGenerator random, int dirX = 1, int dirY = 1)
    {
        for (int i = 0; i < length; i++)
        {
            if (c.Get(x, y).A > 0.5f)
            {
                c.Put(x, y, color);
            }

            float roll = random.Randf();
            if (roll < 0.35f)
            {
                x += dirX;
            }
            else if (roll < 0.9f)
            {
                y += dirY;
            }
            else
            {
                x += dirX;
                y += dirY;
            }
        }
    }

    /// <summary>Writes a pixel with the x coordinate wrapped around the canvas width.</summary>
    public static void Wrap(PixelCanvas c, int x, int y, Color color)
        => c.Set(((x % c.Width) + c.Width) % c.Width, y, color);

    /// <summary>Returns a copy turned by an angle in degrees, in a larger canvas, with nearest sampling.</summary>
    public static PixelCanvas Rotated(PixelCanvas source, float degrees)
    {
        float rad = degrees * MathF.PI / 180f;
        float cos = MathF.Cos(rad);
        float sin = MathF.Sin(rad);
        int w = (int)MathF.Ceiling((MathF.Abs(source.Width * cos) + MathF.Abs(source.Height * sin)) + 1);
        int h = (int)MathF.Ceiling((MathF.Abs(source.Width * sin) + MathF.Abs(source.Height * cos)) + 1);
        PixelCanvas result = new(w, h);
        float scx = source.Width / 2f;
        float scy = source.Height / 2f;
        float rcx = w / 2f;
        float rcy = h / 2f;
        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                float dx = x + 0.5f - rcx;
                float dy = y + 0.5f - rcy;
                int sx = (int)MathF.Floor((dx * cos) + (dy * sin) + scx);
                int sy = (int)MathF.Floor((-dx * sin) + (dy * cos) + scy);
                Color color = source.Get(sx, sy);
                if (color.A > 0.5f)
                {
                    result.Put(x, y, color);
                }
            }
        }

        return result;
    }

    /// <summary>Returns a copy turned upside down.</summary>
    public static PixelCanvas FlippedVertical(PixelCanvas source)
    {
        PixelCanvas result = new(source.Width, source.Height);
        for (int y = 0; y < source.Height; y++)
        {
            for (int x = 0; x < source.Width; x++)
            {
                result.Put(x, y, source.Get(x, source.Height - 1 - y));
            }
        }

        return result;
    }

    /// <summary>Darkens the bottom rows of an opaque canvas toward the ground and the top rows toward the sky, by row only so it tiles.</summary>
    public static void VerticalGrime(PixelCanvas c, float topAmount, int topRows, float bottomAmount, int bottomRows)
    {
        for (int y = 0; y < c.Height; y++)
        {
            float amount = 0f;
            if (y < topRows)
            {
                amount = topAmount * (1f - (y / (float)topRows));
            }
            else if (y >= c.Height - bottomRows)
            {
                amount = bottomAmount * ((y - (c.Height - bottomRows)) / (float)bottomRows);
            }

            if (amount <= 0.01f)
            {
                continue;
            }

            for (int x = 0; x < c.Width; x++)
            {
                if (amount > Threshold(x, y) * 0.5f + 0.02f)
                {
                    Color color = c.Get(x, y);
                    c.Put(x, y, color.Darkened(Math.Min(0.4f, amount * 0.9f)));
                }
            }
        }
    }
}
