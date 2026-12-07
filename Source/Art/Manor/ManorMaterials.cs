namespace Markwardt.ZombieSurvival;

/// <summary>Textured fills (stone, brick, slate, planks) and masking helpers for the manor art.</summary>
internal static class ManorMaterials
{
    /// <summary>Fills a box with courses of dressed stone blocks lit from the upper left.</summary>
    public static void StoneBlocks(PixelCanvas canvas, int x, int y, int w, int h, Color baseColor, Color mortar, RandomNumberGenerator random, int courseMin = 6, int courseMax = 9, int blockMin = 11, int blockMax = 22, float variation = 0.1f)
    {
        canvas.Rect(x, y, w, h, mortar);
        int cy = y;
        while (cy < y + h)
        {
            int ch = Math.Min(random.RandiRange(courseMin, courseMax), y + h - cy);
            int cx = x - random.RandiRange(0, blockMax - 1);
            while (cx < x + w)
            {
                int bw = random.RandiRange(blockMin, blockMax);
                Color tone = ManorPalette.Vary(baseColor, random, variation);
                int x0 = Math.Max(cx, x);
                int x1 = Math.Min(cx + bw, x + w);
                int bh = ch - 1;
                if (x1 - x0 > 1 && bh > 1)
                {
                    int innerW = (cx + bw <= x + w) ? bw - 1 : x1 - x0;
                    canvas.Rect(x0, cy, innerW, bh, tone);
                    canvas.Rect(x0, cy, innerW, 1, tone.Highlighted(0.16f));
                    if (cx >= x)
                    {
                        canvas.Rect(x0, cy, 1, bh, tone.Highlighted(0.08f));
                    }

                    canvas.Rect(x0, cy + bh - 1, innerW, 1, tone.Shadowed(0.16f));
                    if (cx + bw <= x + w)
                    {
                        canvas.Rect(x0 + innerW - 1, cy + 1, 1, bh - 1, tone.Shadowed(0.1f));
                    }

                    int dots = random.RandiRange(1, 4);
                    for (int i = 0; i < dots; i++)
                    {
                        int px = x0 + random.RandiRange(1, Math.Max(1, innerW - 2));
                        int py = cy + random.RandiRange(1, Math.Max(1, bh - 2));
                        canvas.Set(px, py, random.Randf() < 0.5f ? tone.Shadowed(0.14f) : tone.Highlighted(0.12f));
                    }

                    if (random.Randf() < 0.07f && innerW > 6 && bh > 4)
                    {
                        int px = x0 + random.RandiRange(2, innerW - 4);
                        canvas.Set(px, cy + 2, tone.Shadowed(0.3f));
                        canvas.Set(px + 1, cy + 3, tone.Shadowed(0.3f));
                    }
                }

                cx += bw;
            }

            cy += ch;
        }
    }

    /// <summary>Fills a box with a running bond of bricks in three tones with mortar lines.</summary>
    public static void Bricks(PixelCanvas canvas, int x, int y, int w, int h, Color baseColor, Color mortar, RandomNumberGenerator random, float variation = 0.1f)
    {
        canvas.Rect(x, y, w, h, mortar);
        int row = 0;
        for (int cy = y; cy < y + h; cy += 4, row++)
        {
            int offset = (row % 2) * 5;
            for (int cx = x - 10 + offset; cx < x + w; cx += 10)
            {
                Color tone = ManorPalette.Vary(baseColor, random, variation);
                for (int py = 0; py < 3; py++)
                {
                    Color line = py == 0 ? tone.Highlighted(0.1f) : (py == 2 ? tone.Shadowed(0.12f) : tone);
                    for (int px = 0; px < 9; px++)
                    {
                        int tx = cx + px;
                        int ty = cy + py;
                        if (tx >= x && tx < x + w && ty >= y && ty < y + h)
                        {
                            Color pixel = line;
                            if (px == 0)
                            {
                                pixel = pixel.Highlighted(0.06f);
                            }

                            canvas.Set(tx, ty, pixel);
                        }
                    }
                }

                if (random.Randf() < 0.1f)
                {
                    canvas.Set(cx + random.RandiRange(1, 7), cy + 1, tone.Shadowed(0.25f));
                }
            }
        }
    }

    /// <summary>Fills a box with overlapping slate shingles, with highlights and patches of moss.</summary>
    public static void Slate(PixelCanvas canvas, int x, int y, int w, int h, RandomNumberGenerator random, float moss = 0.05f)
    {
        canvas.Rect(x, y, w, h, ManorPalette.SlateDeep);
        int row = 0;
        for (int cy = y; cy < y + h; cy += 5, row++)
        {
            int offset = (row % 2) * 4;
            for (int cx = x - 8 + offset; cx < x + w; cx += 8)
            {
                Color tone = ManorPalette.Vary(ManorPalette.Slate, random, 0.13f);
                if (random.Randf() < moss)
                {
                    tone = tone.Mixed(ManorPalette.Moss, 0.55f);
                }

                for (int py = 0; py < 5; py++)
                {
                    for (int px = 0; px < 8; px++)
                    {
                        int tx = cx + px;
                        int ty = cy + py;
                        if (tx < x || tx >= x + w || ty < y || ty >= y + h)
                        {
                            continue;
                        }

                        Color pixel;
                        if (py == 0)
                        {
                            pixel = tone.Shadowed(0.4f);
                        }
                        else if (px == 0)
                        {
                            pixel = tone.Shadowed(0.35f);
                        }
                        else if (py == 1)
                        {
                            pixel = tone.Highlighted(0.22f);
                        }
                        else if (py == 4)
                        {
                            pixel = tone.Shadowed(0.22f);
                            if (px == 1 || px == 7)
                            {
                                pixel = tone.Shadowed(0.4f);
                            }
                        }
                        else
                        {
                            pixel = px == 1 ? tone.Highlighted(0.1f) : tone;
                        }

                        canvas.Set(tx, ty, pixel);
                    }
                }

                if (random.Randf() < 0.18f)
                {
                    canvas.Set(cx + random.RandiRange(2, 6), cy + random.RandiRange(2, 3), tone.Highlighted(0.3f));
                }

                if (random.Randf() < moss * 0.8f)
                {
                    canvas.Set(cx + random.RandiRange(2, 6), cy + 1, ManorPalette.Moss.Highlighted(0.1f));
                    canvas.Set(cx + random.RandiRange(2, 6), cy + 2, ManorPalette.Moss);
                }
            }
        }
    }

    /// <summary>Fills a box with horizontal wooden planks with grain.</summary>
    public static void Planks(PixelCanvas canvas, int x, int y, int w, int h, Color baseColor, RandomNumberGenerator random, int plankHeight = 5)
    {
        for (int cy = y; cy < y + h; cy += plankHeight)
        {
            Color tone = ManorPalette.Vary(baseColor, random, 0.1f);
            int ph = Math.Min(plankHeight, y + h - cy);
            canvas.Rect(x, cy, w, ph, tone);
            canvas.Rect(x, cy, w, 1, tone.Highlighted(0.14f));
            canvas.Rect(x, cy + ph - 1, w, 1, tone.Shadowed(0.35f));
            int grains = Math.Max(1, w / 12);
            for (int i = 0; i < grains; i++)
            {
                int gx = x + random.RandiRange(0, w - 4);
                canvas.Rect(gx, cy + random.RandiRange(1, Math.Max(1, ph - 2)), random.RandiRange(2, 5), 1, tone.Shadowed(0.14f));
            }

            int seam = x + random.RandiRange(4, Math.Max(5, w - 4));
            canvas.Rect(seam, cy + 1, 1, ph - 1, tone.Shadowed(0.4f));
        }
    }

    /// <summary>Copies the pixels of a source canvas onto a destination where the mask (in source coordinates) is true.</summary>
    public static void Stamp(PixelCanvas destination, PixelCanvas source, int x, int y, Func<int, int, bool> mask)
    {
        for (int py = 0; py < source.Height; py++)
        {
            for (int px = 0; px < source.Width; px++)
            {
                if (mask(px, py))
                {
                    Color color = source.Image.GetPixel(px, py);
                    if (color.A > 0f)
                    {
                        destination.Set(x + px, y + py, color);
                    }
                }
            }
        }
    }

    /// <summary>True when the point lies inside a box with a flat bottom and an elliptical arched top.</summary>
    public static bool InArch(int dx, int dy, int w, int archHeight)
    {
        if (dx < 0 || dx >= w || dy < 0)
        {
            return false;
        }

        if (dy >= archHeight)
        {
            return true;
        }

        float rx = w / 2f;
        float nx = (dx + 0.5f - rx) / rx;
        float ny = (archHeight - dy - 0.5f) / archHeight;
        return (nx * nx) + (ny * ny) <= 1f;
    }

    /// <summary>Fills an arched shape with one color.</summary>
    public static void FillArch(PixelCanvas canvas, int x, int y, int w, int h, int archHeight, Color color)
    {
        for (int py = 0; py < h; py++)
        {
            for (int px = 0; px < w; px++)
            {
                if (InArch(px, py, w, archHeight))
                {
                    canvas.Set(x + px, y + py, color);
                }
            }
        }
    }

    /// <summary>Scatters a few darker and lighter pixels, a cheap weathering pass.</summary>
    public static void Weather(PixelCanvas canvas, int x, int y, int w, int h, RandomNumberGenerator random, int stains, Color stainColor)
    {
        for (int i = 0; i < stains; i++)
        {
            int sx = x + random.RandiRange(0, w - 1);
            int sy = y + random.RandiRange(0, h - 8);
            int length = random.RandiRange(4, 14);
            for (int k = 0; k < length && sy + k < y + h; k++)
            {
                Color below = canvas.Get(sx, sy + k);
                if (below.A > 0.5f)
                {
                    canvas.Set(sx, sy + k, below.Mixed(stainColor, 0.22f));
                }
            }
        }
    }
}
