namespace Markwardt.ZombieSurvival;

/// <summary>The small painted pieces that show the state of the world in the streets: chalk marks and claw scratches on a facade, a cracked window, the pile that blocks a route, scattered crates after a theft, a toppled lantern and a dropped bag. Painting is plain CPU work cached per key behind a <see cref="Lazy{T}"/>, so it can run on a worker; the texture is only made, on the main thread, by <see cref="Texture"/>.</summary>
public static class WorldMarkArt
{
    /// <summary>How many looks of each facade mark there are.</summary>
    public static readonly int Variants = 3;

    private static readonly ConcurrentDictionary<string, Lazy<Image>> images = [];

    private static readonly Dictionary<string, Texture2D> textures = [];

    /// <summary>Returns the key of the chalk cross a cleared building carries beside its door, in one of the looks.</summary>
    public static string Chalk(int variant)
        => $"chalk:{Math.Abs(variant) % Variants}";

    /// <summary>Returns the key of the claw scratches an infested building carries on the wall beside its door; heavy ones are deeper and darker.</summary>
    public static string Scratches(int variant, bool heavy)
        => $"scratch:{Math.Abs(variant) % Variants}:{(heavy ? 1 : 0)}";

    /// <summary>Returns the key of the cracked pane a horde building shows in a ground floor window.</summary>
    public static string Crack(int variant)
        => $"crack:{Math.Abs(variant) % Variants}";

    /// <summary>Returns the key of the pile of rubble and wrecked planks that blocks a route.</summary>
    public static string Pile(int variant)
        => $"pile:{Math.Abs(variant) % Variants}";

    /// <summary>Returns the key of the scattered empty crates and boxes left after a theft.</summary>
    public static string Crates(int variant)
        => $"crates:{Math.Abs(variant) % Variants}";

    /// <summary>Returns the key of a toppled lantern, lit or burnt out.</summary>
    public static string Lantern(bool lit)
        => $"lantern:{(lit ? 1 : 0)}";

    /// <summary>Returns the key of a standing post lantern that shows the risk of a route: 0 green, 1 amber, 2 red.</summary>
    public static string Post(int rating)
        => $"post:{Math.Clamp(rating, 0, 2)}";

    /// <summary>Returns the key of a dropped bag of belongings.</summary>
    public static string Bag(int variant)
        => $"bag:{Math.Abs(variant) % Variants}";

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

    private static int Number(string[] parts, int index)
        => int.Parse(parts[index], System.Globalization.CultureInfo.InvariantCulture);

    private static Image Paint(string key)
    {
        string[] parts = key.Split(':');
        PixelCanvas canvas = parts[0] switch
        {
            "chalk" => PaintChalk(Number(parts, 1)),
            "scratch" => PaintScratches(Number(parts, 1), Number(parts, 2) == 1),
            "crack" => PaintCrack(Number(parts, 1)),
            "pile" => PaintPile(Number(parts, 1)),
            "crates" => PaintCrates(Number(parts, 1)),
            "lantern" => PaintLantern(Number(parts, 1) == 1),
            "post" => PaintPost(Number(parts, 1)),
            "bag" => PaintBag(Number(parts, 1)),
            _ => new PixelCanvas(1, 1),
        };
        return canvas.Image;
    }

    private static PixelCanvas PaintChalk(int variant)
    {
        PixelCanvas c = new(17, 17);
        Color chalk = new(0.97f, 0.96f, 0.9f);
        Color faint = new(0.93f, 0.92f, 0.86f, 0.6f);
        Color shadow = new(0.1f, 0.08f, 0.08f, 0.55f);

        // Thick strokes over a shadow, so the cross reads on pale plaster as well as on brick from across the street.
        c.Line(3, 4, 13, 14, shadow, 2);
        c.Line(13, 4, 3, 14, shadow, 2);
        c.Line(2, 2, 12, 12, chalk, 2);
        c.Line(12, 2, 2, 12, chalk, 2);
        if (variant == 1)
        {
            c.Frame(0, 0, 17, 17, faint);
        }
        else if (variant == 2)
        {
            for (int i = 0; i < 3; i++)
            {
                c.Line(3 + (i * 4), 14, 4 + (i * 4), 15, chalk);
            }
        }

        return c;
    }

    private static PixelCanvas PaintScratches(int variant, bool heavy)
    {
        PixelCanvas c = new(14, 20);
        SeededRandom random = new(7100 + variant);
        Color deep = heavy ? new Color(0.12f, 0.08f, 0.07f, 0.9f) : new Color(0.2f, 0.16f, 0.14f, 0.7f);
        Color edge = heavy ? new Color(0.62f, 0.5f, 0.42f, 0.55f) : new Color(0.68f, 0.6f, 0.52f, 0.4f);
        int claws = heavy ? 5 : 3;
        for (int i = 0; i < claws; i++)
        {
            int x = 1 + (i * (heavy ? 2 : 3)) + random.Int(0, 2);
            int length = random.Int(10, 18);
            int lean = random.Int(2, 5);
            c.Line(x, 1, Math.Min(13, x + lean), length, deep);
            c.Line(x + 1, 1, Math.Min(13, x + lean + 1), length, edge);
        }

        if (heavy)
        {
            for (int i = 0; i < 4; i++)
            {
                c.Set(random.Int(1, 13), random.Int(14, 19), new Color(0.4f, 0.06f, 0.06f, 0.75f));
            }
        }

        return c;
    }

    private static PixelCanvas PaintCrack(int variant)
    {
        PixelCanvas c = new(11, 11);
        Color line = new(0.9f, 0.94f, 1f, 0.9f);
        Color dark = new(0.1f, 0.12f, 0.16f, 0.8f);
        int cx = 5;
        int cy = 5;
        (int X, int Y)[] tips = variant switch
        {
            0 => [(0, 1), (10, 2), (9, 10), (1, 9), (5, 0)],
            1 => [(1, 0), (10, 4), (7, 10), (0, 7), (10, 9)],
            _ => [(3, 0), (10, 1), (10, 8), (4, 10), (0, 5)],
        };
        foreach ((int x, int y) in tips)
        {
            c.Line(cx, cy, x, y, dark);
            c.Line(cx + 1, cy, x + (x < cx ? 0 : 1), y, line);
        }

        c.Set(cx, cy, line);
        c.Set(cx - 1, cy + 1, dark);
        return c;
    }

    private static PixelCanvas PaintPile(int variant)
    {
        PixelCanvas c = new(76, 36);
        SeededRandom random = new(7200 + variant);
        Color outline = StreetPalette.Outline;
        Color[] stone = [new Color(0.46f, 0.45f, 0.47f), new Color(0.38f, 0.37f, 0.4f), new Color(0.55f, 0.53f, 0.52f)];
        c.Ellipse(2, 26, 72, 10, new Color(0f, 0f, 0f, 0.3f));
        for (int i = 0; i < 26; i++)
        {
            int w = random.Int(8, 16);
            int h = random.Int(6, 12);
            float mid = 38f;
            int x = (int)(mid + (random.Range(-1f, 1f) * 26f)) - (w / 2);
            int y = 28 - h - (int)((1f - (MathF.Abs(x + (w / 2) - mid) / 38f)) * random.Range(2f, 14f));
            Color fill = random.Pick(stone);
            c.Rect(x, y, w, h, outline);
            c.Rect(x + 1, y + 1, w - 2, h - 2, fill);
            c.Rect(x + 1, y + 1, w - 2, 1, fill.Lightened(0.2f));
        }

        for (int i = 0; i < 6; i++)
        {
            int x = random.Int(10, 64);
            int y = random.Int(4, 16);
            c.Line(x, y + 8, x + random.Int(-8, 9), y, StreetPalette.WoodDark.Mid, 2);
            c.Line(x + 1, y + 7, x + random.Int(-6, 7), y + 1, StreetPalette.Wood.Mid, 1);
        }

        if (variant == 1)
        {
            c.Rect(26, 4, 20, 3, StreetPalette.Rust.Mid);
            c.Rect(26, 4, 20, 1, StreetPalette.Rust.Light);
        }
        else if (variant == 2)
        {
            c.Rect(12, 8, 6, 10, StreetPalette.Steel.Mid);
            c.Rect(12, 8, 6, 1, StreetPalette.Steel.Light);
        }

        return c;
    }

    private static PixelCanvas PaintCrates(int variant)
    {
        PixelCanvas c = new(44, 20);
        SeededRandom random = new(7300 + variant);
        c.Ellipse(1, 13, 42, 6, new Color(0f, 0f, 0f, 0.25f));
        (int X, int Y, int W, int H, bool Tilt)[] boxes = variant switch
        {
            0 => [(2, 8, 14, 9, false), (22, 10, 12, 8, true), (34, 12, 8, 6, false)],
            1 => [(4, 11, 12, 7, true), (18, 7, 15, 10, false), (36, 13, 7, 5, false)],
            _ => [(1, 12, 9, 6, false), (12, 9, 13, 9, false), (28, 11, 13, 7, true)],
        };
        foreach ((int x, int y, int w, int h, bool tilt) in boxes)
        {
            c.Rect(x, y, w, h, StreetPalette.Outline);
            c.Rect(x + 1, y + 1, w - 2, h - 2, StreetPalette.Wood.Mid);
            c.Rect(x + 1, y + 1, w - 2, 1, StreetPalette.Wood.Light);
            c.Rect(x + 2, y + 2, w - 4, h - 3, StreetPalette.WoodDark.Dark);
            c.Line(x, y + 1, x + w - 1, y + 1, StreetPalette.Wood.Light);
            if (tilt)
            {
                c.Line(x + 1, y, x + w - 3, y - 4, StreetPalette.Wood.Light, 1);
                c.Line(x + 1, y - 1, x + w - 3, y - 5, StreetPalette.Outline);
            }
        }

        for (int i = 0; i < 6; i++)
        {
            c.Set(random.Int(0, 44), random.Int(16, 20), new Color(0.78f, 0.74f, 0.62f, 0.8f));
        }

        return c;
    }

    // A storm lantern lying on its side: the fuel tank to the left, the caged glass, the hood and the bail thrown out to the right, over what ran out of it.
    private static PixelCanvas PaintLantern(bool lit)
    {
        PixelCanvas c = new(26, 14);
        c.Ellipse(1, 10, 24, 4, new Color(0f, 0f, 0f, 0.35f));
        c.Ellipse(11, 10, 14, 3, new Color(0.2f, 0.12f, 0.06f, 0.9f));
        Color tin = new(0.72f, 0.2f, 0.14f);
        c.Rect(1, 3, 7, 9, StreetPalette.Outline);
        c.Rect(2, 4, 5, 7, tin);
        c.Rect(2, 4, 5, 1, tin.Lightened(0.35f));
        c.Rect(2, 9, 5, 2, tin.Darkened(0.3f));
        c.Rect(8, 3, 9, 9, StreetPalette.Outline);
        c.Rect(8, 4, 9, 7, lit ? new Color(1f, 0.82f, 0.4f) : new Color(0.28f, 0.3f, 0.32f));
        c.Rect(9, 6, 6, 3, lit ? new Color(1f, 0.96f, 0.7f) : new Color(0.42f, 0.46f, 0.5f));
        c.Rect(8, 4, 9, 1, tin.Darkened(0.15f));
        c.Rect(8, 10, 9, 1, tin.Darkened(0.3f));
        c.Rect(12, 4, 1, 7, tin.Darkened(0.2f));
        c.Rect(17, 4, 3, 7, StreetPalette.Outline);
        c.Rect(17, 5, 2, 5, tin);
        Color wire = StreetPalette.Steel.Light;
        c.Line(19, 4, 23, 2, wire);
        c.Line(23, 2, 24, 8, wire);
        c.Line(24, 8, 19, 10, wire);
        return c;
    }

    private static PixelCanvas PaintPost(int rating)
    {
        PixelCanvas c = new(9, 24);
        Color lamp = rating switch { 0 => new Color(0.4f, 0.95f, 0.5f), 1 => new Color(1f, 0.8f, 0.3f), _ => new Color(1f, 0.28f, 0.22f) };
        c.Rect(4, 8, 1, 15, StreetPalette.Outline);
        c.Rect(3, 22, 3, 2, StreetPalette.Iron.Dark);
        c.Rect(1, 1, 7, 8, StreetPalette.Outline);
        c.Rect(2, 2, 5, 6, lamp.Darkened(0.35f));
        c.Rect(3, 3, 3, 4, lamp);
        c.Rect(3, 3, 3, 1, lamp.Lightened(0.5f));
        c.Rect(2, 0, 5, 1, StreetPalette.Iron.Mid);
        return c;
    }

    private static PixelCanvas PaintBag(int variant)
    {
        PixelCanvas c = new(14, 12);
        c.Ellipse(0, 8, 14, 4, new Color(0f, 0f, 0f, 0.3f));
        Color cloth = variant switch { 0 => new Color(0.5f, 0.38f, 0.24f), 1 => new Color(0.32f, 0.4f, 0.28f), _ => new Color(0.42f, 0.3f, 0.34f) };
        c.Ellipse(1, 3, 12, 8, StreetPalette.Outline);
        c.Ellipse(2, 4, 10, 6, cloth);
        c.Rect(4, 2, 6, 3, StreetPalette.Outline);
        c.Rect(5, 3, 4, 2, cloth.Darkened(0.2f));
        c.Rect(3, 5, 4, 1, cloth.Lightened(0.25f));
        c.Set(10, 7, cloth.Darkened(0.25f));
        c.Line(5, 2, 9, 2, new Color(0.85f, 0.75f, 0.45f));
        return c;
    }
}
