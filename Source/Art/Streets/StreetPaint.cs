namespace Markwardt.ZombieSurvival;

/// <summary>Small shaded shapes shared by the street prop painters.</summary>
internal static class StreetPaint
{
    /// <summary>A box lit from the upper left.</summary>
    public static void Slab(PixelCanvas c, int x, int y, int w, int h, StreetRamp r)
    {
        c.Rect(x, y, w, h, r.Mid);
        c.Rect(x, y, w, 1, r.Light);
        c.Rect(x, y, 1, h, r.Light);
        c.Rect(x, y + h - 1, w, 1, r.Dark);
        c.Rect(x + w - 1, y, 1, h, r.Dark);
    }

    /// <summary>A vertical cylinder.</summary>
    public static void Cyl(PixelCanvas c, int x, int y, int w, int h, StreetRamp r)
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
    public static void HCyl(PixelCanvas c, int x, int y, int w, int h, StreetRamp r)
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

    /// <summary>A shaded ellipse.</summary>
    public static void Disc(PixelCanvas c, int x, int y, int w, int h, StreetRamp r)
    {
        c.Ellipse(x, y, w, h, r.Dark);
        c.Ellipse(x, y, w - 1, h - 1, r.Mid);
        if (w >= 6 && h >= 6)
        {
            c.Ellipse(x + 1, y + 1, (w / 2) + 1, (h / 2) + 1, r.Light);
        }
    }

    /// <summary>A thick stroke whose left or top side is lit and right or bottom side is shaded.</summary>
    public static void Stroke(PixelCanvas c, int x0, int y0, int x1, int y1, int t, StreetRamp r)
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

    /// <summary>A stroke through several points.</summary>
    public static void Poly(PixelCanvas c, IReadOnlyList<Vector2I> points, int t, StreetRamp r)
    {
        for (int i = 0; i + 1 < points.Count; i++)
        {
            Stroke(c, points[i].X, points[i].Y, points[i + 1].X, points[i + 1].Y, t, r);
        }
    }

    /// <summary>Paints an irregular blotch only onto pixels that are already drawn.</summary>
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
                    c.Put(x, y, color);
                }
            }
        }
    }

    /// <summary>Draws a jagged line of cracks on drawn pixels.</summary>
    public static void Crack(PixelCanvas c, int x, int y, int length, Color color, RandomNumberGenerator random, int dirX = 1, int dirY = 1)
    {
        for (int i = 0; i < length; i++)
        {
            if (c.Get(x, y).A > 0.5f)
            {
                c.Put(x, y, color);
            }

            float roll = random.Randf();
            if (roll < 0.45f)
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

    /// <summary>Darkens whatever is painted on the left, right and top edge of a sprite into outline: there is no room for the outline outside it, so a bumper or an awning that reaches the edge would end without one.</summary>
    public static void SealBorder(PixelCanvas c)
    {
        for (int y = 0; y < c.Height; y++)
        {
            Seal(c, 0, y);
            Seal(c, c.Width - 1, y);
        }

        for (int x = 1; x < c.Width - 1; x++)
        {
            Seal(c, x, 0);
        }
    }

    private static void Seal(PixelCanvas c, int x, int y)
    {
        Color color = c.Get(x, y);
        if (color.A >= 0.6f && color.Luminance > 0.14f)
        {
            c.Put(x, y, color.Mixed(StreetPalette.Outline, 0.82f).WithAlpha(1f));
        }
    }

    /// <summary>Lights left and top edges and shades right and bottom edges of everything drawn.</summary>
    public static void EdgeShade(PixelCanvas c, float light = 0.22f, float dark = 0.3f)
    {
        PixelCanvas snap = c.Copy();
        for (int y = 0; y < c.Height; y++)
        {
            for (int x = 0; x < c.Width; x++)
            {
                Color color = snap.Get(x, y);
                if (color.A < 0.5f)
                {
                    continue;
                }

                if (snap.Get(x - 1, y).A < 0.5f || snap.Get(x, y - 1).A < 0.5f)
                {
                    c.Put(x, y, color.Highlighted(light));
                }
                else if (snap.Get(x + 1, y).A < 0.5f || snap.Get(x, y + 1).A < 0.5f)
                {
                    c.Put(x, y, color.Shadowed(dark));
                }
            }
        }
    }

    /// <summary>Scatters lighter and darker pixels over drawn pixels that have exactly the given color.</summary>
    public static void Retone(PixelCanvas c, Color from, Color lighter, Color darker, RandomNumberGenerator random, float amount)
    {
        PixelCanvas snap = c.Copy();
        for (int y = 0; y < c.Height; y++)
        {
            for (int x = 0; x < c.Width; x++)
            {
                if (snap.Get(x, y) == from && random.Randf() < amount)
                {
                    c.Put(x, y, random.Randf() < 0.55f ? lighter : darker);
                }
            }
        }
    }

    /// <summary>A rounded clump of leaves with a dark rim and a lit upper left.</summary>
    public static void Puff(PixelCanvas c, int cx, int cy, int rx, int ry, StreetRamp r)
    {
        c.Ellipse(cx - rx, cy - ry, rx * 2, ry * 2, r.Dark);
        c.Ellipse(cx - rx, cy - ry, (rx * 2) - 1, (ry * 2) - 1, r.Mid);
        if (rx >= 3)
        {
            c.Ellipse(cx - rx + 1, cy - ry + 1, rx + 1, ry + 1, r.Light);
        }

        if (rx >= 5)
        {
            c.Ellipse(cx - rx + 2, cy - ry + 2, rx - 1, ry - 1, r.Glint.Mixed(r.Light, 0.4f));
        }
    }

    /// <summary>Planks laid side by side with grain and nail heads.</summary>
    public static void Boards(PixelCanvas c, int x, int y, int w, int h, StreetRamp r, RandomNumberGenerator random, bool vertical)
    {
        int count = Math.Max(1, (vertical ? w : h) / 5);
        int size = (vertical ? w : h) / count;
        for (int i = 0; i < count; i++)
        {
            StreetRamp tone = StreetRamp.Of(random.Randf() < 0.5f ? r.Mid : r.Mid.Mixed(r.Dark, 0.3f));
            if (vertical)
            {
                Slab(c, x + (i * size), y, size, h, tone);
                for (int k = 0; k < 2; k++)
                {
                    int gx = x + (i * size) + 1 + random.RandiRange(0, Math.Max(0, size - 3));
                    int gy = y + random.RandiRange(1, Math.Max(1, h - 6));
                    c.Rect(gx, gy, 1, random.RandiRange(2, 5), tone.Dark);
                }
            }
            else
            {
                Slab(c, x, y + (i * size), w, size, tone);
                for (int k = 0; k < 2; k++)
                {
                    int gy = y + (i * size) + 1 + random.RandiRange(0, Math.Max(0, size - 3));
                    int gx = x + random.RandiRange(1, Math.Max(1, w - 6));
                    c.Rect(gx, gy, random.RandiRange(2, 6), 1, tone.Dark);
                }
            }
        }
    }

    /// <summary>A glass pane in dusk colors with a lit streak, optionally cracked or shattered.</summary>
    public static void Pane(PixelCanvas c, IReadOnlyList<Vector2I> corners, RandomNumberGenerator random, bool broken)
    {
        c.Polygon(corners, StreetPalette.Glass.Dark);
        int minX = corners.Min(p => p.X);
        int maxX = corners.Max(p => p.X);
        int minY = corners.Min(p => p.Y);
        int maxY = corners.Max(p => p.Y);
        for (int y = minY; y <= maxY; y++)
        {
            for (int x = minX; x <= maxX; x++)
            {
                if (c.Get(x, y) != StreetPalette.Glass.Dark)
                {
                    continue;
                }

                int diag = x + (y * 2);
                if ((diag % 11) is 0 or 1)
                {
                    c.Put(x, y, StreetPalette.Glass.Light.Mixed(StreetPalette.Hex(0xc09878), 0.35f));
                }
                else if (y < minY + ((maxY - minY) / 2))
                {
                    c.Put(x, y, StreetPalette.Glass.Mid);
                }
            }
        }

        if (broken)
        {
            int cx = random.RandiRange(minX + 2, Math.Max(minX + 2, maxX - 2));
            int cy = random.RandiRange(minY + 2, Math.Max(minY + 2, maxY - 2));
            for (int i = 0; i < 5; i++)
            {
                int dx = random.RandiRange(-1, 1);
                int dy = random.RandiRange(-1, 1);
                if (dx == 0 && dy == 0)
                {
                    dx = 1;
                }

                for (int s = 0; s < random.RandiRange(3, 7); s++)
                {
                    int px = cx + (dx * s);
                    int py = cy + (dy * s);
                    if (c.Get(px, py).A > 0.5f && c.Get(px, py) != StreetPalette.Outline)
                    {
                        c.Put(px, py, StreetPalette.Glass.Glint);
                    }
                }
            }

            for (int i = 0; i < 3; i++)
            {
                int px = random.RandiRange(minX, maxX);
                int py = random.RandiRange(minY, maxY);
                if (c.Get(px, py) == StreetPalette.Glass.Dark || c.Get(px, py) == StreetPalette.Glass.Mid)
                {
                    c.Put(px, py, StreetPalette.Soot);
                }
            }
        }
    }
}
