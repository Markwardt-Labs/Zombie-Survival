namespace Markwardt.ZombieSurvival;

/// <summary>A small RGBA image with whole-pixel drawing operations, used to paint every sprite at run time.</summary>
public sealed class PixelCanvas
{
    public PixelCanvas(int width, int height)
    {
        Image = Godot.Image.CreateEmpty(width, height, false, Godot.Image.Format.Rgba8);
        Width = width;
        Height = height;
    }

    /// <summary>Gets the backing image.</summary>
    public Image Image { get; }

    /// <summary>Gets the width in pixels.</summary>
    public int Width { get; }

    /// <summary>Gets the height in pixels.</summary>
    public int Height { get; }

    /// <summary>Gets how many solid pixels were drawn past an edge and so lost, which a sprite painted at a fixed size should never do.</summary>
    public int Spilled { get; private set; }

    /// <summary>Reads a pixel; out of range reads are transparent.</summary>
    public Color Get(int x, int y)
        => InBounds(x, y) ? Image.GetPixel(x, y) : new Color(0, 0, 0, 0);

    /// <summary>Writes a pixel with alpha blending over what is there; out of range writes are ignored.</summary>
    public void Set(int x, int y, Color color)
    {
        if (color.A <= 0f)
        {
            return;
        }

        if (!InBounds(x, y))
        {
            Spilled += color.A > 0.5f ? 1 : 0;
            return;
        }

        if (color.A >= 0.999f)
        {
            Image.SetPixel(x, y, color);
            return;
        }

        Color below = Image.GetPixel(x, y);
        float alpha = color.A + (below.A * (1f - color.A));
        Color mixed = alpha <= 0f
            ? color
            : new Color(
                ((color.R * color.A) + (below.R * below.A * (1f - color.A))) / alpha,
                ((color.G * color.A) + (below.G * below.A * (1f - color.A))) / alpha,
                ((color.B * color.A) + (below.B * below.A * (1f - color.A))) / alpha,
                alpha);
        Image.SetPixel(x, y, mixed);
    }

    /// <summary>Writes a pixel replacing what is there, transparent included.</summary>
    public void Put(int x, int y, Color color)
    {
        if (InBounds(x, y))
        {
            Image.SetPixel(x, y, color);
        }
    }

    /// <summary>Cuts a rectangle out, leaving it transparent. Painting with a transparent color does nothing, so a hole needs this.</summary>
    public void Erase(int x, int y, int width, int height)
    {
        for (int py = y; py < y + height; py++)
        {
            for (int px = x; px < x + width; px++)
            {
                Put(px, py, new Color(0, 0, 0, 0));
            }
        }
    }

    /// <summary>Cuts an axis aligned ellipse out of whatever is there.</summary>
    public void EraseEllipse(int x, int y, int width, int height)
    {
        for (int py = y; py < y + height; py++)
        {
            for (int px = x; px < x + width; px++)
            {
                if (InEllipse(px, py, x, y, width, height))
                {
                    Put(px, py, new Color(0, 0, 0, 0));
                }
            }
        }
    }

    /// <summary>Draws the band of an ellipse that is <paramref name="insetX"/> thick at the sides and <paramref name="insetY"/> at top and bottom; what lies inside it stays as it was.</summary>
    public void Ring(int x, int y, int width, int height, int insetX, int insetY, Color color)
    {
        for (int py = y; py < y + height; py++)
        {
            for (int px = x; px < x + width; px++)
            {
                if (InEllipse(px, py, x, y, width, height) && !InEllipse(px, py, x + insetX, y + insetY, width - (2 * insetX), height - (2 * insetY)))
                {
                    Set(px, py, color);
                }
            }
        }
    }

    /// <summary>Fills a rectangle.</summary>
    public void Rect(int x, int y, int width, int height, Color color)
    {
        for (int py = y; py < y + height; py++)
        {
            for (int px = x; px < x + width; px++)
            {
                Set(px, py, color);
            }
        }
    }

    /// <summary>Draws a one pixel rectangle border.</summary>
    public void Frame(int x, int y, int width, int height, Color color)
    {
        Rect(x, y, width, 1, color);
        Rect(x, y + height - 1, width, 1, color);
        Rect(x, y, 1, height, color);
        Rect(x + width - 1, y, 1, height, color);
    }

    /// <summary>Draws a box with a light top and left edge and a dark bottom and right edge.</summary>
    public void Bevel(int x, int y, int width, int height, Color fill, float light = 0.18f, float dark = 0.28f)
    {
        Rect(x, y, width, height, fill);
        Rect(x, y, width, 1, fill.Lightened(light));
        Rect(x, y, 1, height, fill.Lightened(light * 0.5f));
        Rect(x, y + height - 1, width, 1, fill.Darkened(dark));
        Rect(x + width - 1, y, 1, height, fill.Darkened(dark * 0.6f));
    }

    /// <summary>Draws a line of the given thickness (1 is a plain pixel line).</summary>
    public void Line(int x0, int y0, int x1, int y1, Color color, int thickness = 1)
    {
        int dx = Math.Abs(x1 - x0);
        int dy = -Math.Abs(y1 - y0);
        int sx = x0 < x1 ? 1 : -1;
        int sy = y0 < y1 ? 1 : -1;
        int error = dx + dy;
        int half = thickness / 2;
        while (true)
        {
            if (thickness <= 1)
            {
                Set(x0, y0, color);
            }
            else
            {
                Rect(x0 - half, y0 - half, thickness, thickness, color);
            }

            if (x0 == x1 && y0 == y1)
            {
                break;
            }

            int doubled = 2 * error;
            if (doubled >= dy)
            {
                error += dy;
                x0 += sx;
            }

            if (doubled <= dx)
            {
                error += dx;
                y0 += sy;
            }
        }
    }

    /// <summary>Fills an axis aligned ellipse inside the given box.</summary>
    public void Ellipse(int x, int y, int width, int height, Color color)
    {
        for (int py = y; py < y + height; py++)
        {
            for (int px = x; px < x + width; px++)
            {
                if (InEllipse(px, py, x, y, width, height))
                {
                    Set(px, py, color);
                }
            }
        }
    }

    /// <summary>Fills a convex or concave polygon given by its corners.</summary>
    public void Polygon(IReadOnlyList<Vector2I> points, Color color)
    {
        int minY = points.Min(p => p.Y);
        int maxY = points.Max(p => p.Y);
        for (int py = minY; py <= maxY; py++)
        {
            List<float> crossings = [];
            for (int i = 0; i < points.Count; i++)
            {
                Vector2I a = points[i];
                Vector2I b = points[(i + 1) % points.Count];
                if ((a.Y <= py && b.Y > py) || (b.Y <= py && a.Y > py))
                {
                    crossings.Add(a.X + ((py - a.Y) / (float)(b.Y - a.Y) * (b.X - a.X)));
                }
            }

            crossings.Sort();
            for (int i = 0; i + 1 < crossings.Count; i += 2)
            {
                for (int px = (int)MathF.Round(crossings[i]); px < (int)MathF.Round(crossings[i + 1]); px++)
                {
                    Set(px, py, color);
                }
            }
        }
    }

    /// <summary>Sprinkles darker and lighter pixels over a box for texture, repeatably for a given seed.</summary>
    public void Speckle(int x, int y, int width, int height, Color baseColor, int seed, float amount = 0.15f, float strength = 0.12f)
    {
        RandomNumberGenerator random = new() { Seed = (ulong)seed };
        for (int py = y; py < y + height; py++)
        {
            for (int px = x; px < x + width; px++)
            {
                if (Get(px, py).A > 0.5f && random.Randf() < amount)
                {
                    Put(px, py, random.Randf() < 0.5f ? baseColor.Darkened(strength) : baseColor.Lightened(strength));
                }
            }
        }
    }

    /// <summary>Draws a checkerboard dither between two colors inside a box.</summary>
    public void Dither(int x, int y, int width, int height, Color a, Color b)
    {
        for (int py = y; py < y + height; py++)
        {
            for (int px = x; px < x + width; px++)
            {
                Set(px, py, ((px + py) & 1) == 0 ? a : b);
            }
        }
    }

    /// <summary>Copies another canvas on top of this one.</summary>
    public void Blit(PixelCanvas source, int x, int y, bool flipHorizontal = false)
    {
        for (int py = 0; py < source.Height; py++)
        {
            for (int px = 0; px < source.Width; px++)
            {
                Color color = source.Image.GetPixel(flipHorizontal ? source.Width - 1 - px : px, py);
                if (color.A > 0f)
                {
                    Set(x + px, y + py, color);
                }
            }
        }
    }

    /// <summary>Adds a one pixel border of the given color around every opaque shape, on transparent pixels only.</summary>
    public void Outline(Color color, bool diagonals = false)
    {
        List<Vector2I> edge = [];
        for (int py = 0; py < Height; py++)
        {
            for (int px = 0; px < Width; px++)
            {
                if (Image.GetPixel(px, py).A > 0.1f)
                {
                    continue;
                }

                bool touches = Get(px - 1, py).A > 0.5f || Get(px + 1, py).A > 0.5f || Get(px, py - 1).A > 0.5f || Get(px, py + 1).A > 0.5f;
                if (!touches && diagonals)
                {
                    touches = Get(px - 1, py - 1).A > 0.5f || Get(px + 1, py - 1).A > 0.5f || Get(px - 1, py + 1).A > 0.5f || Get(px + 1, py + 1).A > 0.5f;
                }

                if (touches)
                {
                    edge.Add(new Vector2I(px, py));
                }
            }
        }

        foreach (Vector2I point in edge)
        {
            Image.SetPixel(point.X, point.Y, color);
        }
    }

    /// <summary>Returns a copy of this canvas.</summary>
    public PixelCanvas Copy()
    {
        PixelCanvas copy = new(Width, Height);
        copy.Image.BlitRect(Image, new Rect2I(0, 0, Width, Height), Vector2I.Zero);
        return copy;
    }

    /// <summary>Creates a texture from the current pixels.</summary>
    public ImageTexture ToTexture()
        => ImageTexture.CreateFromImage(Image);

    /// <summary>Saves the canvas as a PNG, enlarged by a whole factor for easier viewing.</summary>
    public void Save(string path, int scale = 1)
    {
        Image copy = (Image)Image.Duplicate();
        if (scale > 1)
        {
            copy.Resize(Width * scale, Height * scale, Godot.Image.Interpolation.Nearest);
        }

        copy.SavePng(path);
    }

    private static bool InEllipse(int px, int py, int x, int y, int width, int height)
    {
        float nx = (px + 0.5f - x - (width / 2f)) / (width / 2f);
        float ny = (py + 0.5f - y - (height / 2f)) / (height / 2f);
        return (nx * nx) + (ny * ny) <= 1f;
    }

    private bool InBounds(int x, int y)
        => x >= 0 && y >= 0 && x < Width && y < Height;
}

/// <summary>Color helpers for shading sprites.</summary>
public static class ColorShading
{
    extension(Color color)
    {
        /// <summary>Mixes toward white.</summary>
        public Color Lightened(float amount)
            => new(color.R + ((1f - color.R) * amount), color.G + ((1f - color.G) * amount), color.B + ((1f - color.B) * amount), color.A);

        /// <summary>Mixes toward black.</summary>
        public Color Darkened(float amount)
            => new(color.R * (1f - amount), color.G * (1f - amount), color.B * (1f - amount), color.A);

        /// <summary>Returns the same color with another alpha.</summary>
        public Color WithAlpha(float alpha)
            => new(color.R, color.G, color.B, alpha);

        /// <summary>Mixes two colors; zero gives this color and one gives the other.</summary>
        public Color Mixed(Color other, float amount)
            => color.Lerp(other, amount);

        /// <summary>Shifts toward a cooler, darker shade for shadows.</summary>
        public Color Shadowed(float amount = 0.3f)
            => new Color(color.R * (1f - amount), color.G * (1f - amount * 0.85f), color.B * (1f - amount * 0.6f), color.A);

        /// <summary>Shifts toward a warmer, lighter shade for highlights.</summary>
        public Color Highlighted(float amount = 0.2f)
            => new Color(color.R + ((1f - color.R) * amount), color.G + ((1f - color.G) * amount * 0.9f), color.B + ((1f - color.B) * amount * 0.7f), color.A);
    }
}
