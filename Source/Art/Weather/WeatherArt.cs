namespace Markwardt.ZombieSurvival;

/// <summary>
/// The tiny painted sprites of the weather: leaves, paper scraps, snow flakes, dust grains, ash flecks, heat wisps, fog banks, rain splashes and hail pellets. Painting is plain CPU work cached per key behind a <see cref="Lazy{T}"/> so it can run on a worker
/// (<see cref="Prepare"/>); the texture is made, on the main thread, by <see cref="Texture"/>. There are a few dozen keys in all, so the caches stay small.
/// </summary>
public static class WeatherArt
{
    private static readonly ConcurrentDictionary<string, Lazy<Image>> images = [];

    private static readonly Dictionary<string, Texture2D> textures = [];

    private static readonly Color[] leafColors = [StreetPalette.Hex(0xc8782c), StreetPalette.Hex(0x8a6a2a), StreetPalette.Hex(0x6a7a32)];

    /// <summary>Returns the key of a weather sprite look.</summary>
    public static string Key(WeatherSprite sprite, int variant, int frame = 0)
        => $"{sprite}:{variant}:{frame}";

    /// <summary>Returns the key of a rain splash (frame 0 or 1) or, with <paramref name="pellet"/>, a hail pellet.</summary>
    public static string Splash(int frame, bool pellet = false)
        => pellet ? "Pellet:0:0" : $"Splash:0:{frame}";

    /// <summary>Returns every key the sprites of a weather use, so a worker can paint them ahead.</summary>
    public static IEnumerable<string> KeysOf(WorldEventKind kind)
    {
        foreach (ParticleSpec spec in WeatherParticles.Of(kind).DistinctBy(s => (s.Sprite, s.Variant)))
        {
            for (int frame = 0; frame < WeatherParticles.Frames(spec.Sprite); frame++)
            {
                yield return Key(spec.Sprite, spec.Variant, frame);
            }
        }

        if (kind is WorldEventKind.DustStorm or WorldEventKind.Heatwave)
        {
            yield return Key(WeatherSprite.Mote, 0);
        }

        if (WorldEventPlan.Rains(kind))
        {
            yield return Splash(0);
            yield return Splash(1);
            yield return Splash(0, true);
        }
    }

    /// <summary>Starts painting the sprites of a weather in the background. Safe on any thread.</summary>
    public static void Prepare(WorldEventKind kind)
    {
        foreach (string key in KeysOf(kind).ToList())
        {
            WorkerPool.Art.Run(() => Painted(key).Value);
        }
    }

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
        WeatherSprite? sprite = Enum.TryParse(parts[0], out WeatherSprite parsed) ? parsed : null;
        int variant = int.Parse(parts[1], System.Globalization.CultureInfo.InvariantCulture);
        int frame = int.Parse(parts[2], System.Globalization.CultureInfo.InvariantCulture);
        PixelCanvas canvas = sprite switch
        {
            WeatherSprite.Leaf => Leaf(variant, frame),
            WeatherSprite.Paper => Paper(variant, frame),
            WeatherSprite.Flake => Flake(variant),
            WeatherSprite.Mote => Mote(variant),
            WeatherSprite.Ash => Ash(variant),
            WeatherSprite.Wisp => Wisp(variant),
            WeatherSprite.Bank => Bank(variant),
            _ => parts[0] == "Pellet" ? Pellet() : RainSplash(frame),
        };
        return canvas.Image;
    }

    private static PixelCanvas Leaf(int variant, int frame)
    {
        PixelCanvas c = new(6, 5);
        Color body = leafColors[variant % leafColors.Length];
        if (frame == 0)
        {
            c.Rect(1, 1, 4, 2, body);
            c.Set(0, 2, body.Shadowed(0.3f));
            c.Set(5, 1, body.Shadowed(0.2f));
            c.Set(2, 1, body.Highlighted(0.2f));
        }
        else
        {
            c.Rect(1, 2, 3, 2, body);
            c.Set(4, 1, body.Highlighted(0.1f));
            c.Set(0, 3, body.Shadowed(0.3f));
            c.Set(3, 3, body.Shadowed(0.2f));
        }

        return c;
    }

    private static PixelCanvas Paper(int variant, int frame)
    {
        PixelCanvas c = new(6, 5);
        Color sheet = variant == 0 ? StreetPalette.Hex(0xe4e0cc) : StreetPalette.Hex(0xd2c89a);
        if (frame == 0)
        {
            c.Rect(0, 0, 5, 4, sheet);
            c.Line(1, 1, 3, 1, sheet.Shadowed(0.35f));
            c.Line(1, 2, 3, 2, sheet.Shadowed(0.25f));
            c.Set(4, 0, sheet.Shadowed(0.2f));
        }
        else
        {
            c.Rect(0, 1, 5, 2, sheet.Shadowed(0.06f));
            c.Set(5, 2, sheet.Shadowed(0.2f));
            c.Line(1, 1, 3, 1, sheet.Shadowed(0.3f));
        }

        return c;
    }

    private static PixelCanvas Flake(int variant)
    {
        PixelCanvas c = new(3, 3);
        Color snow = new(0.94f, 0.97f, 1f);
        c.Set(1, 1, snow);
        if (variant == 1)
        {
            c.Set(0, 1, snow with { A = 0.7f });
            c.Set(2, 1, snow with { A = 0.7f });
            c.Set(1, 0, snow with { A = 0.7f });
            c.Set(1, 2, snow with { A = 0.7f });
        }

        return c;
    }

    private static PixelCanvas Mote(int variant)
    {
        PixelCanvas c = new(3, 2);
        Color dust = variant == 0 ? StreetPalette.Hex(0xc8a470) : StreetPalette.Hex(0xa8865a);
        c.Set(0, 0, dust with { A = 0.8f });
        c.Set(1, 0, dust);
        c.Set(2, 1, dust with { A = 0.55f });
        return c;
    }

    private static PixelCanvas Ash(int variant)
    {
        PixelCanvas c = new(2, 2);
        Color ash = variant == 0 ? new Color(0.5f, 0.48f, 0.46f) : new Color(0.32f, 0.3f, 0.3f);
        c.Set(0, 0, ash);
        c.Set(1, 1, ash with { A = 0.6f });
        return c;
    }

    // A faint wavering wisp: a thin line that bends, brighter in the middle, to be drawn at a low opacity.
    private static PixelCanvas Wisp(int variant)
    {
        PixelCanvas c = new(30, 8);
        int length = 16 + (variant * 5);
        for (int x = 0; x < length; x++)
        {
            float t = x / (float)(length - 1);
            float level = MathF.Sin(t * MathF.PI);
            int y = 3 + (int)MathF.Round(MathF.Sin((t * 6.28f * (1 + variant)) + variant) * 1.6f);
            c.Set(3 + x, y, new Color(1f, 0.96f, 0.84f, 0.85f * level));
        }

        return c;
    }

    // A soft bank of fog: an ellipse that fades out to every side, with a flatter lower edge.
    private static PixelCanvas Bank(int variant)
    {
        int w = 200;
        int h = 44;
        PixelCanvas c = new(w, h);
        SeededRandom random = SeededRandom.From(8802, variant);
        float[] lumps = [.. Enumerable.Range(0, 4).Select(_ => random.Range(0.55f, 1f))];
        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                float dx = (x - ((w - 1) / 2f)) / (w / 2f);
                float dy = (y - ((h - 1) * (variant == 0 ? 0.52f : 0.58f))) / (h / 2f);
                float lump = lumps[Math.Clamp((int)((x / (float)w) * lumps.Length), 0, lumps.Length - 1)];
                float d = MathF.Sqrt((dx * dx) + (dy * dy / (lump * lump)));
                if (d < 1f)
                {
                    float a = MathF.Pow(1f - d, 1.4f);
                    c.Put(x, y, new Color(1f, 1f, 1f, a));
                }
            }
        }

        return c;
    }

    private static PixelCanvas RainSplash(int frame)
    {
        PixelCanvas c = new(7, 3);
        Color water = new(0.8f, 0.88f, 1f);
        if (frame == 0)
        {
            c.Set(3, 1, water);
            c.Set(2, 2, water with { A = 0.6f });
            c.Set(4, 2, water with { A = 0.6f });
        }
        else
        {
            c.Set(1, 2, water with { A = 0.7f });
            c.Set(5, 2, water with { A = 0.7f });
            c.Set(2, 1, water with { A = 0.5f });
            c.Set(4, 1, water with { A = 0.5f });
        }

        return c;
    }

    private static PixelCanvas Pellet()
    {
        PixelCanvas c = new(2, 2);
        c.Rect(0, 0, 2, 2, new Color(0.92f, 0.96f, 1f));
        c.Set(1, 1, new Color(0.7f, 0.78f, 0.9f));
        return c;
    }
}
