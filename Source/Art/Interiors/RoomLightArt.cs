namespace Markwardt.ZombieSurvival;

/// <summary>The pictures of the lights inside buildings: the fixtures that stand on their own (candle stubs, a lantern, a fluorescent tube, an emergency lamp, a neon sign) and the bright parts that show over them and over lit furniture (flames, a screen, a lamp shade, lantern glass, neon strokes). Made on demand and kept in a small cache.</summary>
public static class RoomLightArt
{
    private static readonly int cacheLimit = 64;

    private static readonly Dictionary<string, Texture2D> cache = [];

    /// <summary>Gets a candle flame three pixels wide and five tall; its bottom middle sits on the wick.</summary>
    public static Texture2D Flame => Cached("flame", () =>
    {
        PixelCanvas c = new(3, 5);
        c.Set(1, 0, new Color(1f, 0.75f, 0.3f, 0.8f));
        c.Rect(0, 2, 3, 2, new Color(1f, 0.6f, 0.2f));
        c.Rect(1, 1, 1, 3, new Color(1f, 0.92f, 0.6f));
        c.Set(1, 4, new Color(0.9f, 0.4f, 0.15f));
        return c;
    });

    /// <summary>Gets three candle stubs in a puddle of wax, stood on the floor.</summary>
    public static Texture2D Candles => Cached("candles", () =>
    {
        PixelCanvas c = new(14, 10);
        Color wax = new(0.82f, 0.77f, 0.63f);
        c.Rect(1, 8, 12, 2, wax.Darkened(0.3f));
        c.Rect(3, 8, 8, 1, wax.Darkened(0.12f));
        foreach ((int x, int top) in new[] { (2, 4), (6, 1), (10, 5) })
        {
            c.Rect(x, top, 3, 9 - top, wax);
            c.Rect(x, top, 1, 9 - top, wax.Lightened(0.25f));
            c.Rect(x + 2, top + 1, 1, 8 - top, wax.Darkened(0.2f));
            c.Set(x + 1, top - 1, new Color(0.15f, 0.12f, 0.1f));
        }

        return c;
    });

    /// <summary>Gets an oil lantern with a wire handle; its glass is at (3, 5) and four by six.</summary>
    public static Texture2D Lantern => Cached("lantern", () =>
    {
        PixelCanvas c = new(10, 15);
        Color iron = new(0.25f, 0.25f, 0.29f);
        c.Line(2, 3, 4, 0, iron);
        c.Line(5, 0, 7, 3, iron);
        c.Rect(1, 3, 8, 2, iron);
        c.Rect(2, 5, 6, 7, new Color(0.2f, 0.24f, 0.28f));
        c.Rect(1, 5, 1, 7, iron);
        c.Rect(8, 5, 1, 7, iron);
        c.Rect(1, 12, 8, 3, iron);
        c.Rect(1, 12, 8, 1, iron.Lightened(0.25f));
        return c;
    });

    /// <summary>Gets a fluorescent tube fitting for a wall.</summary>
    public static Texture2D Tube => Cached("tube", () =>
    {
        PixelCanvas c = new(36, 8);
        Color housing = new(0.55f, 0.57f, 0.6f);
        c.Rect(0, 0, 36, 4, housing.Darkened(0.35f));
        c.Rect(1, 1, 34, 2, housing);
        c.Rect(2, 4, 3, 3, housing.Darkened(0.45f));
        c.Rect(31, 4, 3, 3, housing.Darkened(0.45f));
        c.Rect(5, 4, 26, 2, new Color(0.62f, 0.68f, 0.7f));
        return c;
    });

    /// <summary>Gets a red emergency lamp in a wire cage.</summary>
    public static Texture2D Emergency => Cached("emergency", () =>
    {
        PixelCanvas c = new(12, 12);
        Color iron = new(0.22f, 0.22f, 0.26f);
        c.Rect(0, 8, 12, 4, iron);
        c.Rect(1, 9, 10, 1, iron.Lightened(0.2f));
        c.Rect(3, 2, 6, 6, new Color(0.45f, 0.1f, 0.1f));
        c.Rect(4, 1, 4, 1, new Color(0.45f, 0.1f, 0.1f));
        c.Rect(2, 0, 1, 8, iron);
        c.Rect(9, 0, 1, 8, iron);
        c.Rect(2, 0, 8, 1, iron);
        return c;
    });

    /// <summary>Gets a neon sign board with its glass tubes dark.</summary>
    public static Texture2D NeonBoard => Cached("neonboard", () =>
    {
        PixelCanvas c = new(32, 14);
        c.Rect(0, 0, 32, 14, new Color(0.2f, 0.19f, 0.23f));
        c.Rect(2, 2, 28, 10, new Color(0.08f, 0.07f, 0.1f));
        Letters(c, 6, 4, new Color(0.35f, 0.3f, 0.36f));
        return c;
    });

    /// <summary>Gets the lit strokes of <see cref="NeonBoard"/> in a colour.</summary>
    public static Texture2D NeonStrokes(Color color)
        => Cached($"neonstrokes{color.ToRgba32()}", () =>
        {
            PixelCanvas c = new(32, 14);
            Letters(c, 6, 4, color);
            return c;
        });

    /// <summary>Gets a lit screen of a size: a dim backlight with rows of text for a monitor, or a bright picture for a television.</summary>
    public static Texture2D Screen(int width, int height, bool television, int seed)
        => Cached($"screen{width}x{height}{television}{seed % 4}", () =>
        {
            PixelCanvas c = new(width, height);
            SeededRandom random = SeededRandom.From(seed % 4, 9723);
            Color back = television ? new Color(0.3f, 0.45f, 0.75f) : new Color(0.07f, 0.26f, 0.17f);
            c.Rect(0, 0, width, height, back);
            if (television)
            {
                for (int y = 1; y < height; y += 2)
                {
                    c.Rect(0, y, width, 1, back.Darkened(0.2f));
                }

                // A head and shoulders left on air.
                c.Ellipse((width / 2) - 3, height / 6, 6, Math.Max(4, height / 2), back.Lightened(0.55f));
                c.Rect((width / 2) - 5, height * 2 / 3, 10, height - (height * 2 / 3), back.Lightened(0.4f));
            }
            else
            {
                for (int y = 1; y < height - 1; y += 3)
                {
                    c.Rect(1, y, random.Int(width / 3, Math.Max((width / 3) + 1, width - 2)), 1, new Color(0.45f, 0.95f, 0.6f));
                }

                c.Rect(1, height - 2, 2, 1, new Color(0.8f, 1f, 0.85f));
            }

            return c;
        });

    /// <summary>Gets the lit shade of a floor lamp.</summary>
    public static Texture2D Shade => Cached("shade", () =>
    {
        PixelCanvas c = new(14, 14);
        for (int y = 0; y < 12; y++)
        {
            int half = 3 + (y * 3 / 12);
            c.Rect(7 - half, y + 1, half * 2, 1, new Color(1f, 0.8f, 0.48f, 0.75f));
            c.Rect(7 - (half / 2), y + 1, half, 1, new Color(1f, 0.93f, 0.7f, 0.9f));
        }

        c.Rect(1, 13, 12, 1, new Color(1f, 0.85f, 0.55f, 0.5f));
        return c;
    });

    /// <summary>Gets the glow of the glass of a lantern, four by six pixels.</summary>
    public static Texture2D Glass => Cached("glass", () =>
    {
        PixelCanvas c = new(4, 6);
        c.Rect(0, 0, 4, 6, new Color(1f, 0.62f, 0.25f, 0.85f));
        c.Rect(1, 1, 2, 4, new Color(1f, 0.9f, 0.6f));
        return c;
    });

    /// <summary>Gets the bright strip of a fluorescent tube.</summary>
    public static Texture2D TubeGlow => Cached("tubeglow", () =>
    {
        PixelCanvas c = new(26, 2);
        c.Rect(0, 0, 26, 2, new Color(0.92f, 1f, 0.98f));
        c.Rect(0, 1, 26, 1, new Color(0.75f, 0.9f, 0.92f));
        return c;
    });

    /// <summary>Gets the glowing bulb of an emergency lamp.</summary>
    public static Texture2D Bulb => Cached("bulb", () =>
    {
        PixelCanvas c = new(6, 7);
        c.Rect(0, 1, 6, 6, new Color(1f, 0.25f, 0.18f, 0.85f));
        c.Rect(1, 0, 4, 1, new Color(1f, 0.25f, 0.18f, 0.85f));
        c.Rect(2, 2, 2, 3, new Color(1f, 0.7f, 0.55f));
        return c;
    });

    /// <summary>Gets the bright strokes of a painted neon sign prop: every pixel inside its board that is not the dark of the board.</summary>
    public static Texture2D NeonOfProp(string key, Texture2D prop)
        => Cached($"neonprop{key}", () =>
        {
            Image image = prop.GetImage();
            PixelCanvas c = new(image.GetWidth(), image.GetHeight());
            for (int y = 3; y < image.GetHeight() - 3; y++)
            {
                for (int x = 3; x < image.GetWidth() - 3; x++)
                {
                    Color pixel = image.GetPixel(x, y);
                    float max = Math.Max(pixel.R, Math.Max(pixel.G, pixel.B));
                    if (pixel.A > 0.5f && max > 0.22f)
                    {
                        c.Set(x, y, new Color(Math.Min(1f, pixel.R * 2f), Math.Min(1f, pixel.G * 2f), Math.Min(1f, pixel.B * 2f)));
                    }
                }
            }

            return c;
        });

    /// <summary>Returns the average colour of the drawn pixels of a picture of lit tubes, brought up to full brightness, for the light they throw.</summary>
    public static Color ColorOf(Texture2D tubes)
    {
        Image image = tubes.GetImage();
        Color sum = new(0f, 0f, 0f);
        for (int y = 0; y < image.GetHeight(); y++)
        {
            for (int x = 0; x < image.GetWidth(); x++)
            {
                Color pixel = image.GetPixel(x, y);
                if (pixel.A > 0.5f)
                {
                    sum += pixel with { A = 0f };
                }
            }
        }

        float most = Math.Max(sum.R, Math.Max(sum.G, sum.B));
        return most <= 0f ? new Color(1f, 0.5f, 0.6f) : new Color(sum.R / most, sum.G / most, sum.B / most);
    }

    /// <summary>Draws the word OPEN in tubes four pixels wide and six tall, one pixel apart, from a top left corner.</summary>
    public static void Letters(PixelCanvas c, int left, int top, Color color)
    {
        string[] rows =
        [
            ".###..###..####.#..#",
            "#...#.#..#.#....##.#",
            "#...#.#..#.#....##.#",
            "#...#.###..###..#.##",
            "#...#.#....#....#.##",
            ".###..#....####.#..#",
        ];
        for (int y = 0; y < rows.Length; y++)
        {
            for (int x = 0; x < rows[y].Length; x++)
            {
                if (rows[y][x] == '#')
                {
                    c.Set(left + x, top + y, color);
                }
            }
        }
    }

    private static Texture2D Cached(string key, Func<PixelCanvas> paint)
    {
        if (!cache.TryGetValue(key, out Texture2D? texture))
        {
            if (cache.Count >= cacheLimit)
            {
                cache.Clear();
            }

            texture = paint().ToTexture();
            cache[key] = texture;
        }

        return texture;
    }
}
