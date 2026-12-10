namespace Markwardt.ZombieSurvival;

/// <summary>A fast byte buffer canvas for painting a facade, converted to a texture once at the end.</summary>
internal sealed class FacadeCanvas
{
    private readonly byte[] data;

    public FacadeCanvas(int width, int height)
    {
        Width = width;
        Height = height;
        data = new byte[width * height * 4];
    }

    public int Width { get; }

    public int Height { get; }

    public static int Hash(int a, int b, int seed)
    {
        unchecked
        {
            int h = (a * 374761393) + (b * 668265263) + (seed * 1274126177);
            h = (h ^ (h >> 13)) * 1274126177;
            return (h ^ (h >> 16)) & 0x7fffffff;
        }
    }

    public bool In(int x, int y)
        => x >= 0 && y >= 0 && x < Width && y < Height;

    public bool Solid(int x, int y)
        => In(x, y) && data[(((y * Width) + x) * 4) + 3] > 0;

    public Color Get(int x, int y)
    {
        if (!In(x, y))
        {
            return new Color(0, 0, 0, 0);
        }

        int i = ((y * Width) + x) * 4;
        return new Color(data[i] / 255f, data[i + 1] / 255f, data[i + 2] / 255f, data[i + 3] / 255f);
    }

    public void Clear(int x, int y)
    {
        if (In(x, y))
        {
            int i = ((y * Width) + x) * 4;
            data[i] = 0;
            data[i + 1] = 0;
            data[i + 2] = 0;
            data[i + 3] = 0;
        }
    }

    /// <summary>Writes a pixel; a translucent color is blended over an opaque pixel and ignored over empty space.</summary>
    public void Set(int x, int y, Color color)
    {
        if (!In(x, y) || color.A <= 0.01f)
        {
            return;
        }

        int i = ((y * Width) + x) * 4;
        if (color.A >= 0.99f)
        {
            data[i] = ToByte(color.R);
            data[i + 1] = ToByte(color.G);
            data[i + 2] = ToByte(color.B);
            data[i + 3] = 255;
            return;
        }

        if (data[i + 3] == 0)
        {
            return;
        }

        float a = color.A;
        data[i] = ToByte((color.R * a) + (data[i] / 255f * (1f - a)));
        data[i + 1] = ToByte((color.G * a) + (data[i + 1] / 255f * (1f - a)));
        data[i + 2] = ToByte((color.B * a) + (data[i + 2] / 255f * (1f - a)));
    }

    /// <summary>Writes a see through pixel that stays see through over empty space, for smoke against the sky.</summary>
    public void SetSoft(int x, int y, Color color)
    {
        if (Solid(x, y) || !In(x, y))
        {
            Set(x, y, color);
            return;
        }

        int i = ((y * Width) + x) * 4;
        data[i] = ToByte(color.R);
        data[i + 1] = ToByte(color.G);
        data[i + 2] = ToByte(color.B);
        data[i + 3] = ToByte(color.A);
    }

    /// <summary>Writes a pixel only where something is already painted.</summary>
    public void SetOver(int x, int y, Color color)
    {
        if (Solid(x, y))
        {
            Set(x, y, color);
        }
    }

    public void Rect(int x, int y, int width, int height, Color color)
    {
        int x0 = Math.Max(x, 0);
        int x1 = Math.Min(x + width, Width);
        int y0 = Math.Max(y, 0);
        int y1 = Math.Min(y + height, Height);
        if (color.A >= 0.99f)
        {
            byte r = ToByte(color.R);
            byte g = ToByte(color.G);
            byte b = ToByte(color.B);
            for (int py = y0; py < y1; py++)
            {
                int i = ((py * Width) + x0) * 4;
                for (int px = x0; px < x1; px++)
                {
                    data[i++] = r;
                    data[i++] = g;
                    data[i++] = b;
                    data[i++] = 255;
                }
            }

            return;
        }

        for (int py = y0; py < y1; py++)
        {
            for (int px = x0; px < x1; px++)
            {
                Set(px, py, color);
            }
        }
    }

    public void Frame(int x, int y, int width, int height, Color color)
    {
        Rect(x, y, width, 1, color);
        Rect(x, y + height - 1, width, 1, color);
        Rect(x, y, 1, height, color);
        Rect(x + width - 1, y, 1, height, color);
    }

    public void HLine(int x, int y, int length, Color color)
        => Rect(x, y, length, 1, color);

    /// <summary>Fills a box lit from the upper left using a ramp.</summary>
    public void Bevel(int x, int y, int width, int height, Ramp ramp)
    {
        Rect(x, y, width, height, ramp.Base);
        Rect(x, y, width, 1, ramp.Light);
        Rect(x, y, 1, height, ramp.Light);
        Rect(x, y + height - 1, width, 1, ramp.Shade);
        Rect(x + width - 1, y, 1, height, ramp.Shade);
        Set(x, y, ramp.High);
    }

    public void Line(int x0, int y0, int x1, int y1, Color color)
    {
        int dx = Math.Abs(x1 - x0);
        int dy = -Math.Abs(y1 - y0);
        int sx = x0 < x1 ? 1 : -1;
        int sy = y0 < y1 ? 1 : -1;
        int error = dx + dy;
        while (true)
        {
            Set(x0, y0, color);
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

    public void Ellipse(int x, int y, int width, int height, Color color)
    {
        float cx = x + (width / 2f);
        float cy = y + (height / 2f);
        float rx = width / 2f;
        float ry = height / 2f;
        for (int py = y; py < y + height; py++)
        {
            for (int px = x; px < x + width; px++)
            {
                float nx = (px + 0.5f - cx) / rx;
                float ny = (py + 0.5f - cy) / ry;
                if ((nx * nx) + (ny * ny) <= 1f)
                {
                    Set(px, py, color);
                }
            }
        }
    }

    public void Polygon(Vector2I[] points, Color color)
    {
        int minY = int.MaxValue;
        int maxY = int.MinValue;
        foreach (Vector2I p in points)
        {
            minY = Math.Min(minY, p.Y);
            maxY = Math.Max(maxY, p.Y);
        }

        Span<float> crossings = stackalloc float[16];
        for (int py = minY; py <= maxY; py++)
        {
            int count = 0;
            for (int i = 0; i < points.Length && count < 16; i++)
            {
                Vector2I a = points[i];
                Vector2I b = points[(i + 1) % points.Length];
                if ((a.Y <= py && b.Y > py) || (b.Y <= py && a.Y > py))
                {
                    crossings[count++] = a.X + ((py - a.Y) / (float)(b.Y - a.Y) * (b.X - a.X));
                }
            }

            crossings[..count].Sort();
            for (int i = 0; i + 1 < count; i += 2)
            {
                int from = (int)MathF.Round(crossings[i]);
                int to = (int)MathF.Round(crossings[i + 1]);
                Rect(from, py, to - from, 1, color);
            }
        }
    }

    /// <summary>The horizontal inset of an arched top at a given row from the top of an arch with the given width.</summary>
    public static int ArchInset(int width, int row)
    {
        float radius = width / 2f;
        if (row >= radius)
        {
            return 0;
        }

        float dy = radius - row - 0.5f;
        return (int)MathF.Round(radius - MathF.Sqrt(Math.Max(0f, (radius * radius) - (dy * dy))));
    }

    /// <summary>Fills a rectangle that may have an arched top, coloring every pixel through a shader.</summary>
    public void Shape(int x, int y, int width, int height, bool arch, Func<int, int, Color> shader)
    {
        for (int row = 0; row < height; row++)
        {
            int inset = arch ? ArchInset(width, row) : 0;
            for (int px = x + inset; px < x + width - inset; px++)
            {
                Set(px, y + row, shader(px, y + row));
            }
        }
    }

    public void Shape(int x, int y, int width, int height, bool arch, Color color)
    {
        for (int row = 0; row < height; row++)
        {
            int inset = arch ? ArchInset(width, row) : 0;
            Rect(x + inset, y + row, width - (2 * inset), 1, color);
        }
    }

    public void Speckle(int x, int y, int width, int height, Color baseColor, int seed, float amount, float strength)
    {
        int limit = (int)(amount * 1000f);
        for (int py = y; py < y + height; py++)
        {
            for (int px = x; px < x + width; px++)
            {
                int hash = Hash(px, py, seed);
                if (hash % 1000 < limit && Solid(px, py))
                {
                    Set(px, py, (hash / 1000 % 2 == 0) ? baseColor.Darkened(strength) : baseColor.Lightened(strength));
                }
            }
        }
    }

    public void Outline(Color color)
    {
        List<int> edge = [];
        for (int py = 0; py < Height; py++)
        {
            for (int px = 0; px < Width; px++)
            {
                if (Solid(px, py))
                {
                    continue;
                }

                if (Solid(px - 1, py) || Solid(px + 1, py) || Solid(px, py - 1) || Solid(px, py + 1))
                {
                    edge.Add((py * Width) + px);
                }
            }
        }

        byte r = ToByte(color.R);
        byte g = ToByte(color.G);
        byte b = ToByte(color.B);
        foreach (int index in edge)
        {
            int i = index * 4;
            data[i] = r;
            data[i + 1] = g;
            data[i + 2] = b;
            data[i + 3] = 255;
        }
    }

    public void Blit(FacadeCanvas source, int x, int y, Func<int, int>? columnShift = null)
    {
        for (int py = 0; py < source.Height; py++)
        {
            for (int px = 0; px < source.Width; px++)
            {
                if (source.Solid(px, py))
                {
                    Set(x + px, y + py + (columnShift?.Invoke(px) ?? 0), source.Get(px, py));
                }
            }
        }
    }

    public Image ToImage()
        => Image.CreateFromData(Width, Height, false, Image.Format.Rgba8, data);

    public ImageTexture ToTexture()
        => ImageTexture.CreateFromImage(ToImage());

    public void Save(string path, int scale)
    {
        Image image = Image.CreateFromData(Width, Height, false, Image.Format.Rgba8, data);
        if (scale > 1)
        {
            image.Resize(Width * scale, Height * scale, Image.Interpolation.Nearest);
        }

        image.SavePng(path);
    }

    private static byte ToByte(float value)
        => (byte)Math.Clamp((int)MathF.Round(value * 255f), 0, 255);
}
