namespace Markwardt.ZombieSurvival;

/// <summary>A small software canvas the figure painters draw on before the result becomes a texture. Painters draw in a <c>width</c> by <c>height</c> body area; the side and top margins around it hold whatever reaches further, such as a swung weapon.</summary>
internal sealed class FigureBuffer(int width, int height, int side = 0, int above = 0)
{
    private static readonly Vector2 light = new Vector2(-0.55f, -0.83f).Normalized();

    private static readonly int spareArrays = 8;

    private static readonly (int X, int Y)[] neighbors = [(0, 1), (-1, 0), (1, 0), (0, -1)];

    // Pixel arrays handed back by painters, one stack per painting thread: a sheet is dozens of canvases, which otherwise made megabytes of garbage and long collection pauses while the game ran.
    [ThreadStatic]
    private static Stack<Color[]>? free;

    // The bytes of a picture on their way into an image, which keeps its own copy of them.
    [ThreadStatic]
    private static byte[]? bytes;

    private Color[] main = Take((width + (side * 2)) * (height + above));

    private Color[]? layer;

    private Color[]? spare;

    // What has been drawn on, so the passes over the canvas skip the empty margins around a figure.
    private Rect2I drawn;

    private Rect2I grouped;

    /// <summary>Gets the width of the whole canvas, margins included.</summary>
    public int Width { get; } = width + (side * 2);

    /// <summary>Gets the height of the whole canvas, margin included.</summary>
    public int Height { get; } = height + above;

    public static Vector2 Light => light;

    /// <summary>Gets or sets the skin color of the figure being drawn, so that skin is shaded by keeping its hue instead of the cool shift used for cloth, which turns skin grey.</summary>
    public Color? Skin { get; set; }

    public static Color Tone(Color baseColor, int level)
        => level switch
        {
            0 => baseColor.Highlighted(0.17f),
            1 => baseColor,
            2 => baseColor.Shadowed(0.2f),
            _ => baseColor.Shadowed(0.38f),
        };

    /// <summary>Shades a color; skin gets warm shadows that stay saturated and everything else gets the usual cool ones.</summary>
    public Color Shade(Color baseColor, int level)
    {
        if (Skin is not Color skin || !IsSkin(baseColor, skin))
        {
            return Tone(baseColor, level);
        }

        return level switch
        {
            0 => baseColor.Lightened(0.08f),
            1 => baseColor,
            2 => new Color(baseColor.R * 0.94f, baseColor.G * 0.88f, baseColor.B * 0.84f, baseColor.A),
            _ => new Color(baseColor.R * 0.84f, baseColor.G * 0.72f, baseColor.B * 0.66f, baseColor.A),
        };
    }

    public static int Level(float s) => s >= 0.42f ? 0 : s >= -0.2f ? 1 : s >= -0.55f ? 2 : 3;

    internal static bool IsSkin(Color color, Color skin)
    {
        float hue = Math.Abs(color.H - skin.H);
        hue = Math.Min(hue, 1f - hue);
        return hue < 0.045f && Math.Abs(color.S - skin.S) < 0.2f;
    }

    public bool InBounds(int x, int y) => x >= -side && y >= -above && x < Width - side && y < Height - above;

    public Color Get(int x, int y) => InBounds(x, y) ? main[Index(x, y)] : default;

    public bool Solid(int x, int y) => InBounds(x, y) && main[Index(x, y)].A > 0.5f;

    public void Put(int x, int y, Color color)
    {
        if (InBounds(x, y) && color.A > 0f)
        {
            (layer ?? main)[Index(x, y)] = color;
            Rect2I pixel = new(x + side, y + above, 1, 1);
            if (layer == null)
            {
                drawn = drawn.HasArea() ? drawn.Expand(pixel.Position).Expand(pixel.End) : pixel;
            }
            else
            {
                grouped = grouped.HasArea() ? grouped.Expand(pixel.Position).Expand(pixel.End) : pixel;
            }
        }
    }

    /// <summary>Starts a group; everything drawn until End is composed as one shape.</summary>
    public void Begin()
    {
        layer = spare ?? Take(Width * Height);
        spare = null;
        grouped = default;
    }

    /// <summary>Pastes the group and darkens the already drawn pixels around it so it separates from what is below.</summary>
    public void End(float contour)
    {
        Color[] l = layer ?? throw new InvalidOperationException();
        layer = null;
        if (contour > 0f)
        {
            List<int> darken = [];
            Rect2I around = grouped.HasArea() ? grouped.Grow(1).Intersection(new Rect2I(0, 0, Width, Height)) : default;
            for (int y = around.Position.Y; y < around.End.Y; y++)
            {
                for (int x = around.Position.X; x < around.End.X; x++)
                {
                    if (l[(y * Width) + x].A > 0f)
                    {
                        continue;
                    }

                    bool touches = (x > 0 && l[(y * Width) + x - 1].A > 0f) || (x < Width - 1 && l[(y * Width) + x + 1].A > 0f)
                        || (y > 0 && l[((y - 1) * Width) + x].A > 0f) || (y < Height - 1 && l[((y + 1) * Width) + x].A > 0f);
                    if (touches && main[(y * Width) + x].A > 0.5f)
                    {
                        darken.Add((y * Width) + x);
                    }
                }
            }

            foreach (int index in darken)
            {
                main[index] = Skin is Color skin && IsSkin(main[index], skin)
                    ? new Color(main[index].R * (1f - (contour * 0.7f)), main[index].G * (1f - (contour * 0.95f)), main[index].B * (1f - contour), main[index].A)
                    : main[index].Shadowed(contour);
            }
        }

        // The group is pasted and wiped, so the next one starts on a clean layer without a new allocation.
        for (int y = grouped.Position.Y; y < grouped.End.Y; y++)
        {
            for (int x = grouped.Position.X; x < grouped.End.X; x++)
            {
                int i = (y * Width) + x;
                if (l[i].A > 0f)
                {
                    main[i] = l[i];
                    l[i] = default;
                }
            }
        }

        if (grouped.HasArea())
        {
            drawn = drawn.HasArea() ? drawn.Merge(grouped) : grouped;
        }

        spare = l;
    }

    public void Capsule(Vector2 a, Vector2 b, float ra, float rb, Func<float, float, Color> paint, bool capA = true, bool capB = true)
    {
        Vector2 ab = b - a;
        float len2 = ab.LengthSquared();
        float len = MathF.Sqrt(len2);
        Vector2 dir = len > 0.001f ? ab / len : new Vector2(1f, 0f);
        Vector2 perp = new(-dir.Y, dir.X);
        float rmax = MathF.Max(ra, rb) + 1f;
        int x0 = (int)MathF.Floor(MathF.Min(a.X, b.X) - rmax);
        int x1 = (int)MathF.Ceiling(MathF.Max(a.X, b.X) + rmax);
        int y0 = (int)MathF.Floor(MathF.Min(a.Y, b.Y) - rmax);
        int y1 = (int)MathF.Ceiling(MathF.Max(a.Y, b.Y) + rmax);
        for (int y = y0; y <= y1; y++)
        {
            for (int x = x0; x <= x1; x++)
            {
                Vector2 p = new(x + 0.5f, y + 0.5f);
                float tr = len2 > 0.0001f ? (p - a).Dot(ab) / len2 : 0f;
                if ((tr < 0f && !capA) || (tr > 1f && !capB))
                {
                    continue;
                }

                float t = Math.Clamp(tr, 0f, 1f);
                Vector2 c = a + (ab * t);
                float r = ra + ((rb - ra) * t);
                Vector2 off = p - c;
                float d = off.Length();
                if (d > r)
                {
                    continue;
                }

                Color color = paint(t, off.Dot(perp) / MathF.Max(r, 0.01f));
                if (color.A <= 0f)
                {
                    continue;
                }

                float s = d < 0.001f ? 0.3f : off.Dot(light) / d * MathF.Min(1f, d / r * 1.25f);
                Put(x, y, Shade(color, Level(s)));
            }
        }
    }

    public void Polygon(IReadOnlyList<Vector2> points, Func<int, int, Color> paint)
    {
        int x0 = (int)MathF.Floor(points.Min(p => p.X));
        int x1 = (int)MathF.Ceiling(points.Max(p => p.X));
        int y0 = (int)MathF.Floor(points.Min(p => p.Y));
        int y1 = (int)MathF.Ceiling(points.Max(p => p.Y));
        bool[,] mask = new bool[x1 - x0 + 3, y1 - y0 + 3];
        for (int y = y0; y <= y1; y++)
        {
            for (int x = x0; x <= x1; x++)
            {
                mask[x - x0 + 1, y - y0 + 1] = Inside(points, x + 0.5f, y + 0.5f);
            }
        }

        BevelFill(mask, x0 - 1, y0 - 1, paint);
    }

    /// <summary>Fills a polygon given in a rotated frame (origin, angle, scale) with paint receiving the local coordinates.</summary>
    public void LocalPolygon(Vector2 origin, float angle, float scale, IReadOnlyList<Vector2> local, Func<float, float, Color> paint)
    {
        Vector2 axis = new(MathF.Cos(angle), MathF.Sin(angle));
        Vector2 perp = new(-axis.Y, axis.X);
        List<Vector2> world = local.Select(p => origin + (((axis * p.X) + (perp * p.Y)) * scale)).ToList();
        Polygon(world, (x, y) =>
        {
            Vector2 d = (new Vector2(x + 0.5f, y + 0.5f) - origin) / scale;
            return paint(d.Dot(axis), d.Dot(perp));
        });
    }

    public void Ellipse(float cx, float cy, float rx, float ry, Func<float, float, Color> paint)
    {
        for (int y = (int)MathF.Floor(cy - ry - 1f); y <= (int)MathF.Ceiling(cy + ry + 1f); y++)
        {
            for (int x = (int)MathF.Floor(cx - rx - 1f); x <= (int)MathF.Ceiling(cx + rx + 1f); x++)
            {
                float u = (x + 0.5f - cx) / rx;
                float v = (y + 0.5f - cy) / ry;
                float d2 = (u * u) + (v * v);
                if (d2 > 1f)
                {
                    continue;
                }

                Color color = paint(u, v);
                if (color.A <= 0f)
                {
                    continue;
                }

                float d = MathF.Sqrt(d2);
                float s = d < 0.001f ? 0.3f : new Vector2(u, v).Dot(light) / d * MathF.Min(1f, d * 1.25f);
                Put(x, y, Shade(color, Level(s)));
            }
        }
    }

    public void Line(Vector2 a, Vector2 b, Color color)
    {
        int steps = (int)MathF.Ceiling(MathF.Max(MathF.Abs(b.X - a.X), MathF.Abs(b.Y - a.Y)));
        for (int i = 0; i <= steps; i++)
        {
            Vector2 p = steps == 0 ? a : a.Lerp(b, i / (float)steps);
            Put((int)MathF.Floor(p.X), (int)MathF.Floor(p.Y), color);
        }
    }

    public void Stamp(Vector2 p, Color color) => Put((int)MathF.Floor(p.X), (int)MathF.Floor(p.Y), color);

    public void Outline()
    {
        List<(int Index, Color Color)> edge = [];
        Rect2I around = drawn.HasArea() ? drawn.Grow(1).Intersection(new Rect2I(0, 0, Width, Height)) : default;
        for (int y = around.Position.Y - above; y < around.End.Y - above; y++)
        {
            for (int x = around.Position.X - side; x < around.End.X - side; x++)
            {
                if (main[Index(x, y)].A > 0.5f)
                {
                    continue;
                }

                Color? neighbor = null;
                foreach ((int dx, int dy) in neighbors)
                {
                    if (Solid(x + dx, y + dy))
                    {
                        Color c = Get(x + dx, y + dy);
                        neighbor = neighbor is null || c.Luminance < neighbor.Value.Luminance ? c : neighbor;
                    }
                }

                if (neighbor is not null)
                {
                    edge.Add((Index(x, y), neighbor.Value.Darkened(0.68f).Mixed(new Color(0.12f, 0.08f, 0.16f), 0.45f)));
                }
            }
        }

        foreach ((int index, Color color) in edge)
        {
            main[index] = color;
        }

        drawn = around;
    }

    /// <summary>Gets the lowest row holding a pixel in body coordinates, or minus one when empty.</summary>
    public int BottomRow()
    {
        for (int y = Height - 1; y >= 0; y--)
        {
            for (int x = 0; x < Width; x++)
            {
                if (main[(y * Width) + x].A > 0.5f)
                {
                    return y - above;
                }
            }
        }

        return -1;
    }

    public Image ToImage()
    {
        byte[] data = bytes?.Length == Width * Height * 4 ? bytes : bytes = new byte[Width * Height * 4];
        for (int i = 0; i < main.Length; i++)
        {
            Color c = main[i];
            data[i * 4] = (byte)MathF.Round(Math.Clamp(c.R, 0f, 1f) * 255f);
            data[(i * 4) + 1] = (byte)MathF.Round(Math.Clamp(c.G, 0f, 1f) * 255f);
            data[(i * 4) + 2] = (byte)MathF.Round(Math.Clamp(c.B, 0f, 1f) * 255f);
            data[(i * 4) + 3] = c.A > 0.5f ? (byte)255 : (byte)0;
        }

        return Image.CreateFromData(Width, Height, false, Image.Format.Rgba8, data);
    }

    public ImageTexture ToTexture() => ImageTexture.CreateFromImage(ToImage());

    /// <summary>Returns the finished picture and hands the canvas back for the next one, so it must not be used afterwards.</summary>
    public Image Flatten()
    {
        Image image = ToImage();
        Recycle();
        return image;
    }

    /// <summary>Hands the pixel arrays back for the next canvas on this thread, after which this one must not be used.</summary>
    public void Recycle()
    {
        Give(main);
        if (spare != null)
        {
            Give(spare);
        }

        main = [];
        spare = null;
    }

    private static Color[] Take(int length)
    {
        if (free != null && free.TryPop(out Color[]? array) && array.Length == length)
        {
            Array.Clear(array);
            return array;
        }

        return new Color[length];
    }

    private static void Give(Color[] array)
    {
        free ??= new();
        if (free.Count < spareArrays)
        {
            free.Push(array);
        }
    }

    private int Index(int x, int y) => ((y + above) * Width) + x + side;

    private static bool Inside(IReadOnlyList<Vector2> points, float px, float py)
    {
        bool inside = false;
        for (int i = 0, j = points.Count - 1; i < points.Count; j = i++)
        {
            Vector2 a = points[i];
            Vector2 b = points[j];
            if ((a.Y > py) != (b.Y > py) && px < ((b.X - a.X) * (py - a.Y) / (b.Y - a.Y)) + a.X)
            {
                inside = !inside;
            }
        }

        return inside;
    }

    private void BevelFill(bool[,] mask, int originX, int originY, Func<int, int, Color> paint)
    {
        for (int my = 1; my < mask.GetLength(1) - 1; my++)
        {
            for (int mx = 1; mx < mask.GetLength(0) - 1; mx++)
            {
                if (!mask[mx, my])
                {
                    continue;
                }

                int x = originX + mx;
                int y = originY + my;
                Color color = paint(x, y);
                if (color.A <= 0f)
                {
                    continue;
                }

                int level = !mask[mx, my - 1] || !mask[mx - 1, my] ? 0 : !mask[mx, my + 1] || !mask[mx + 1, my] ? 2 : 1;
                if (level == 0 && (!mask[mx, my + 1] || !mask[mx + 1, my]))
                {
                    level = 1;
                }

                Put(x, y, Shade(color, level));
            }
        }
    }
}
