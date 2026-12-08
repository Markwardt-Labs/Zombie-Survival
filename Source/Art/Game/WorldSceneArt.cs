namespace Markwardt.ZombieSurvival;

/// <summary>The painted props of the world scenes (<see cref="WorldSceneKind"/>): bells, a buoy, a generator, a gate, a cart, a tower, a shutter, dogs, an owl, a tin can and music notes. Painting is plain CPU work cached per key behind a <see cref="Lazy{T}"/>, so it can run on a worker; the texture is made on the main thread by <see cref="Texture"/>.</summary>
public static class WorldSceneArt
{
    private static readonly ConcurrentDictionary<string, Lazy<Image>> images = [];

    private static readonly Dictionary<string, Texture2D> textures = [];

    /// <summary>Returns the key of a bell hanging from its crown: 0 is the church bell, 1 the school bell.</summary>
    public static string Bell(int look)
        => $"bell:{look % 2}";

    /// <summary>Returns the key of the bell buoy.</summary>
    public static string Buoy
        => "buoy";

    /// <summary>Returns the key of the generator.</summary>
    public static string Generator
        => "gen";

    /// <summary>Returns the key of the iron gate leaf.</summary>
    public static string Gate
        => "gate";

    /// <summary>Returns the key of the rattling cart.</summary>
    public static string Cart
        => "cart";

    /// <summary>Returns the key of the scaffold tower.</summary>
    public static string Tower
        => "tower";

    /// <summary>Returns the key of the roller shutter.</summary>
    public static string Shutter
        => "shutter";

    /// <summary>Returns the key of a sitting dog with its head back: 0 or 1.</summary>
    public static string Dog(int look)
        => $"dog:{look % 2}";

    /// <summary>Returns the key of the owl.</summary>
    public static string Owl
        => "owl";

    /// <summary>Returns the key of the tin can.</summary>
    public static string Can
        => "can";

    /// <summary>Returns the key of a music note: 0 or 1.</summary>
    public static string Note(int look)
        => $"note:{look % 2}";

    /// <summary>Starts painting an image in the background. Safe on any thread.</summary>
    public static void Prepare(string key)
        => WorkerPool.Art.Run(() => Painted(key).Value);

    /// <summary>Returns the image of a key, painting it on the spot unless a background job has it.</summary>
    public static Image ImageOf(string key)
        => Painted(key).Value;

    /// <summary>Returns the texture of a key, made on the main thread on first use.</summary>
    public static Texture2D Texture(string key)
    {
        if (!textures.TryGetValue(key, out Texture2D? texture))
        {
            texture = ImageTexture.CreateFromImage(ImageOf(key));
            textures[key] = texture;
        }

        return texture;
    }

    private static Lazy<Image> Painted(string key)
        => images.GetOrAdd(key, k => new Lazy<Image>(() => Paint(k)));

    private static Image Paint(string key)
    {
        string[] parts = key.Split(':');
        int look = parts.Length > 1 ? int.Parse(parts[1], System.Globalization.CultureInfo.InvariantCulture) : 0;
        PixelCanvas canvas = parts[0] switch
        {
            "bell" => PaintBell(look == 1),
            "buoy" => PaintBuoy(),
            "gen" => PaintGenerator(),
            "gate" => PaintGate(),
            "cart" => PaintCart(),
            "tower" => PaintTower(),
            "shutter" => PaintShutter(),
            "dog" => PaintDog(look),
            "owl" => PaintOwl(),
            "can" => PaintCan(),
            "note" => PaintNote(look),
            _ => new PixelCanvas(1, 1),
        };
        return canvas.Image;
    }

    private static PixelCanvas PaintBell(bool school)
    {
        PixelCanvas c = new(18, 22);
        Color brass = school ? StreetPalette.Hex(0xb8923a).Highlighted(0.05f) : StreetPalette.Hex(0x9a7a3a);
        Color outline = StreetPalette.Outline;
        c.Rect(5, 0, 8, 3, outline);
        c.Rect(6, 1, 6, 1, StreetPalette.Iron.Light);
        c.Rect(8, 3, 2, 3, outline);
        c.Polygon([new Vector2I(4, 17), new Vector2I(6, 8), new Vector2I(8, 5), new Vector2I(10, 5), new Vector2I(12, 8), new Vector2I(14, 17)], outline);
        c.Polygon([new Vector2I(5, 16), new Vector2I(7, 9), new Vector2I(8, 7), new Vector2I(10, 7), new Vector2I(11, 9), new Vector2I(13, 16)], brass);
        c.Rect(7, 8, 1, 7, brass.Lightened(0.35f));
        c.Rect(3, 16, 12, 2, outline);
        c.Rect(4, 16, 10, 1, brass.Darkened(0.2f));
        c.Rect(8, 18, 2, 3, outline);
        c.Set(8, 20, StreetPalette.Iron.Light);
        return c;
    }

    private static PixelCanvas PaintBuoy()
    {
        PixelCanvas c = new(16, 26);
        Color outline = StreetPalette.Outline;
        c.Rect(7, 0, 2, 4, outline);
        c.Polygon([new Vector2I(8, 3), new Vector2I(3, 18), new Vector2I(13, 18)], outline);
        c.Polygon([new Vector2I(8, 5), new Vector2I(5, 17), new Vector2I(11, 17)], new Color(0.82f, 0.2f, 0.18f));
        c.Rect(5, 10, 6, 3, new Color(0.92f, 0.92f, 0.9f));
        c.Rect(2, 18, 12, 4, outline);
        c.Rect(3, 18, 10, 2, StreetPalette.Iron.Mid);
        c.Rect(7, 21, 2, 4, outline);
        c.Set(8, 24, new Color(0.9f, 0.76f, 0.3f));
        return c;
    }

    private static PixelCanvas PaintGenerator()
    {
        PixelCanvas c = new(26, 18);
        Color outline = StreetPalette.Outline;
        c.Ellipse(1, 13, 24, 5, new Color(0f, 0f, 0f, 0.3f));
        c.Rect(2, 4, 22, 12, outline);
        c.Rect(3, 5, 20, 10, new Color(0.78f, 0.55f, 0.2f));
        c.Rect(3, 5, 20, 2, new Color(0.9f, 0.7f, 0.3f));
        c.Rect(3, 13, 20, 2, new Color(0.5f, 0.34f, 0.12f));
        c.Rect(5, 8, 8, 4, outline);
        c.Rect(6, 9, 6, 2, new Color(0.2f, 0.24f, 0.28f));
        for (int i = 0; i < 4; i++)
        {
            c.Rect(15 + (i * 2), 8, 1, 4, outline);
        }

        c.Rect(20, 0, 3, 5, outline);
        c.Rect(21, 1, 1, 3, StreetPalette.Iron.Light);
        c.Rect(3, 16, 3, 2, outline);
        c.Rect(20, 16, 3, 2, outline);
        c.Set(22, 7, new Color(1f, 0.3f, 0.2f));
        return c;
    }

    private static PixelCanvas PaintGate()
    {
        PixelCanvas c = new(26, 34);
        Color outline = StreetPalette.Outline;
        Color iron = StreetPalette.Iron.Mid;
        c.Rect(0, 0, 3, 34, outline);
        c.Rect(1, 1, 1, 33, StreetPalette.Iron.Light);
        c.Rect(23, 0, 3, 34, outline);
        c.Rect(24, 1, 1, 33, StreetPalette.Iron.Light);
        c.Rect(3, 4, 20, 2, outline);
        c.Rect(3, 26, 20, 2, outline);
        for (int x = 5; x < 23; x += 4)
        {
            c.Rect(x, 5, 2, 23, outline);
            c.Rect(x, 5, 1, 23, iron);
            c.Set(x, 4, StreetPalette.Iron.Light);
        }

        c.Line(3, 6, 22, 26, StreetPalette.Rust.Dark);
        c.Rect(10, 14, 6, 5, outline);
        c.Rect(11, 15, 4, 3, StreetPalette.Rust.Light);
        return c;
    }

    private static PixelCanvas PaintCart()
    {
        PixelCanvas c = new(34, 22);
        Color outline = StreetPalette.Outline;
        c.Ellipse(2, 17, 30, 5, new Color(0f, 0f, 0f, 0.3f));
        c.Rect(4, 5, 24, 10, outline);
        c.Rect(5, 6, 22, 8, StreetPalette.Wood.Mid);
        c.Rect(5, 6, 22, 1, StreetPalette.Wood.Light);
        for (int x = 9; x < 27; x += 5)
        {
            c.Rect(x, 6, 1, 8, StreetPalette.WoodDark.Dark);
        }

        c.Line(27, 8, 33, 3, outline, 2);
        c.Line(27, 8, 33, 3, StreetPalette.Wood.Light);
        c.Ellipse(8, 12, 8, 8, outline);
        c.Ellipse(9, 13, 6, 6, StreetPalette.Iron.Mid);
        c.Set(12, 16, outline);
        c.Ellipse(20, 12, 8, 8, outline);
        c.Ellipse(21, 13, 6, 6, StreetPalette.Iron.Mid);
        c.Set(24, 16, outline);
        c.Rect(7, 3, 6, 3, new Color(0.55f, 0.5f, 0.4f));
        c.Rect(16, 2, 7, 4, new Color(0.45f, 0.4f, 0.34f));
        return c;
    }

    private static PixelCanvas PaintTower()
    {
        PixelCanvas c = new(18, 70);
        Color outline = StreetPalette.Outline;
        Color pipe = StreetPalette.Steel.Mid;
        c.Rect(2, 0, 2, 70, outline);
        c.Rect(14, 0, 2, 70, outline);
        c.Rect(2, 0, 1, 70, pipe);
        c.Rect(14, 0, 1, 70, pipe);
        for (int y = 4; y < 68; y += 12)
        {
            c.Line(3, y, 15, y + 12, outline);
            c.Line(15, y, 3, y + 12, outline);
            c.Rect(0, y + 10, 18, 3, outline);
            c.Rect(1, y + 11, 16, 1, StreetPalette.Wood.Mid);
        }

        return c;
    }

    private static PixelCanvas PaintShutter()
    {
        PixelCanvas c = new(34, 30);
        Color outline = StreetPalette.Outline;
        c.Rect(0, 0, 34, 30, outline);
        for (int y = 1; y < 29; y += 3)
        {
            c.Rect(1, y, 32, 2, y % 6 == 1 ? StreetPalette.Steel.Mid : StreetPalette.Steel.Dark);
            c.Rect(1, y, 32, 1, StreetPalette.Steel.Light);
        }

        c.Rect(14, 24, 6, 3, outline);
        c.Rect(15, 25, 4, 1, StreetPalette.Rust.Light);
        return c;
    }

    private static PixelCanvas PaintDog(int look)
    {
        PixelCanvas c = new(16, 16);
        Color outline = StreetPalette.Outline;
        Color fur = look == 0 ? new Color(0.42f, 0.3f, 0.2f) : new Color(0.22f, 0.2f, 0.22f);
        c.Ellipse(1, 13, 14, 3, new Color(0f, 0f, 0f, 0.3f));
        c.Ellipse(2, 7, 9, 8, outline);
        c.Ellipse(3, 8, 7, 6, fur);
        c.Rect(7, 2, 5, 8, outline);
        c.Rect(8, 3, 3, 6, fur);
        c.Rect(10, 1, 4, 3, outline);
        c.Rect(10, 2, 3, 1, fur.Lightened(0.15f));
        c.Rect(7, 1, 2, 3, outline);
        c.Set(8, 2, fur.Darkened(0.2f));
        c.Rect(3, 12, 2, 3, outline);
        c.Rect(8, 12, 2, 3, outline);
        c.Set(13, 3, new Color(0.9f, 0.9f, 0.9f));
        return c;
    }

    private static PixelCanvas PaintOwl()
    {
        PixelCanvas c = new(12, 14);
        Color outline = StreetPalette.Outline;
        Color feather = new(0.5f, 0.4f, 0.3f);
        c.Ellipse(1, 3, 10, 11, outline);
        c.Ellipse(2, 4, 8, 9, feather);
        c.Rect(2, 2, 2, 3, outline);
        c.Rect(8, 2, 2, 3, outline);
        c.Rect(3, 3, 6, 4, feather.Lightened(0.15f));
        c.Rect(3, 5, 2, 2, new Color(1f, 0.85f, 0.3f));
        c.Rect(7, 5, 2, 2, new Color(1f, 0.85f, 0.3f));
        c.Set(4, 6, outline);
        c.Set(8, 6, outline);
        c.Set(6, 7, new Color(0.85f, 0.6f, 0.2f));
        c.Rect(4, 9, 4, 3, feather.Lightened(0.3f));
        return c;
    }

    private static PixelCanvas PaintCan()
    {
        PixelCanvas c = new(7, 18);
        Color outline = StreetPalette.Outline;
        c.Rect(3, 0, 1, 8, new Color(0.75f, 0.7f, 0.6f));
        c.Rect(1, 8, 5, 8, outline);
        c.Rect(2, 9, 3, 6, StreetPalette.Steel.Mid);
        c.Rect(2, 9, 1, 6, StreetPalette.Steel.Light);
        c.Rect(2, 11, 3, 1, new Color(0.7f, 0.2f, 0.18f));
        return c;
    }

    private static PixelCanvas PaintNote(int look)
    {
        PixelCanvas c = new(7, 9);
        Color ink = new(0.96f, 0.94f, 0.86f);
        Color edge = new(0.1f, 0.08f, 0.12f, 0.8f);
        if (look == 0)
        {
            c.Rect(1, 6, 3, 2, edge);
            c.Rect(2, 6, 2, 1, ink);
            c.Rect(3, 1, 1, 6, ink);
            c.Rect(4, 1, 2, 1, ink);
            c.Set(5, 2, ink);
        }
        else
        {
            c.Rect(0, 6, 3, 2, edge);
            c.Rect(1, 6, 2, 1, ink);
            c.Rect(4, 7, 3, 2, edge);
            c.Rect(5, 7, 2, 1, ink);
            c.Rect(2, 1, 1, 6, ink);
            c.Rect(6, 2, 1, 6, ink);
            c.Rect(2, 1, 5, 1, ink);
        }

        return c;
    }
}
