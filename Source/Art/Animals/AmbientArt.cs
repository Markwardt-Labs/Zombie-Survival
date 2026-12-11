namespace Markwardt.ZombieSurvival;

/// <summary>
/// The painted pieces of the ambient life of the streets: perched and flying crows, bats, rats, vertical blade signs (plain and lit neon) and soft light halos. Painting is plain CPU work cached per key behind a <see cref="Lazy{T}"/>, so it can be started on a worker
/// (<see cref="Prepare"/>) and the texture is only made, on the main thread, by <see cref="Texture"/>.
/// </summary>
public static class AmbientArt
{
    private static readonly ConcurrentDictionary<string, Lazy<Image>> images = [];

    private static readonly Dictionary<string, Texture2D> textures = [];

    /// <summary>The neon tube colors of the lit signs.</summary>
    public static readonly Color[] NeonColors = [StreetPalette.Hex(0xff4a8a), StreetPalette.Hex(0x4adfff), StreetPalette.Hex(0x5aff7a), StreetPalette.Hex(0xffb040), StreetPalette.Hex(0xff4a3a)];

    /// <summary>Returns the key of a crow frame: 0 and 1 perched (still and head down), 2 and 3 flying (wings up and down).</summary>
    public static string Crow(int frame)
        => $"crow:{frame}";

    /// <summary>Returns the key of a bat frame, 0 or 1.</summary>
    public static string Bat(int frame)
        => $"bat:{frame}";

    /// <summary>Returns the key of a rat frame, 0 or 1.</summary>
    public static string Rat(int frame)
        => $"rat:{frame}";

    /// <summary>Returns the key of a soft halo, warm or cool.</summary>
    public static string Halo(bool warm)
        => warm ? "halo:warm" : "halo:cool";

    /// <summary>Returns the key of the halo of a lamp tone, standard or wide (the halo of a bright lamp).</summary>
    public static string Halo(LampTone tone, bool wide)
        => $"halo:{tone.ToString().ToLowerInvariant()}:{(wide ? "wide" : "std")}";

    /// <summary>Returns the key of the lamp bolted over a front door that still has a light: a hooded bulb in the color it burns.</summary>
    public static string Fixture(LampTone tone)
        => $"fixture:{tone.ToString().ToLowerInvariant()}";

    /// <summary>Returns the key of the flat pool of light a lamp or a neon sign throws on the ground: a soft white ellipse, tinted by the node that shows it.</summary>
    public static string Pool(bool wide)
        => wide ? "pool:wide" : "pool:std";

    /// <summary>Returns the key of a vertical blade sign: the text reads downward, in one of the neon colors; lit gives the tubes alone for the additive night layer. A sign on a right hand corner has its bracket on the right and its letters still the right way round.</summary>
    public static string Blade(string text, int color, bool lit, bool bracketRight = false)
        => $"blade:{text}:{color % NeonColors.Length}:{(lit ? 1 : 0)}:{(bracketRight ? 1 : 0)}";

    /// <summary>Returns the key of a frame of a looping ambient sprite (flag, flame, steam, drip, vent, hanging sign, smoke or blinking light).</summary>
    public static string Loop(AmbientLoopKind kind, int frame, int variant = 0)
        => $"loop:{kind}:{frame}:{variant}";

    /// <summary>Returns how many frames a looping ambient sprite has.</summary>
    public static int LoopFrames(AmbientLoopKind kind)
        => AmbientLoops.Frames(kind);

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
        PixelCanvas canvas = parts[0] switch
        {
            "crow" => PaintCrow(int.Parse(parts[1], System.Globalization.CultureInfo.InvariantCulture)),
            "bat" => PaintBat(int.Parse(parts[1], System.Globalization.CultureInfo.InvariantCulture)),
            "rat" => PaintRat(int.Parse(parts[1], System.Globalization.CultureInfo.InvariantCulture)),
            "halo" => parts.Length > 2 ? PaintHalo(Enum.Parse<LampTone>(parts[1], true), parts[2] == "wide") : PaintHalo(parts[1] == "warm" ? LampTone.Warm : LampTone.Cool, false),
            "pool" => PaintPool(parts[1] == "wide"),
            "fixture" => PaintFixture(Enum.Parse<LampTone>(parts[1], true)),
            "loop" => AmbientLoopArt.Paint(Enum.Parse<AmbientLoopKind>(parts[1]), int.Parse(parts[2], System.Globalization.CultureInfo.InvariantCulture), int.Parse(parts[3], System.Globalization.CultureInfo.InvariantCulture)),
            _ => PaintBlade(parts[1], int.Parse(parts[2], System.Globalization.CultureInfo.InvariantCulture), parts[3] == "1", parts[4] == "1"),
        };
        return canvas.Image;
    }

    private static readonly Color crowBody = StreetPalette.Hex(0x1e1e2a);

    private static readonly Color crowSheen = StreetPalette.Hex(0x3a4264);

    private static PixelCanvas PaintCrow(int frame)
    {
        PixelCanvas c = new(16, 12);
        if (frame < 2)
        {
            c.Ellipse(2, 3, 9, 6, crowBody);
            c.Rect(8, frame == 0 ? 1 : 3, 4, 4, crowBody);
            c.Rect(11, frame == 0 ? 2 : 4, 3, 1, StreetPalette.Hex(0x6a6a5a));
            c.Rect(9, frame == 0 ? 2 : 4, 1, 1, StreetPalette.Hex(0xd8d0b0));
            c.Polygon([new(2, 5), new(0, 9), new(5, 8)], crowBody);
            c.Rect(5, 8, 1, 3, StreetPalette.Hex(0x4a3a30));
            c.Rect(7, 8, 1, 3, StreetPalette.Hex(0x4a3a30));
            c.Line(4, 4, 8, 4, crowSheen, 1);
            c.Set(3, 3, crowSheen);
        }
        else
        {
            bool up = frame == 2;
            c.Ellipse(4, 5, 8, 4, crowBody);
            c.Rect(11, 5, 3, 3, crowBody);
            c.Rect(13, 6, 3, 1, StreetPalette.Hex(0x6a6a5a));
            c.Polygon(up ? [new(5, 6), new(2, 0), new(9, 5)] : [new(5, 7), new(2, 11), new(9, 8)], crowBody);
            c.Polygon(up ? [new(8, 6), new(8, 0), new(12, 5)] : [new(8, 7), new(9, 11), new(12, 8)], crowSheen);
            c.Polygon([new(4, 6), new(0, 7), new(4, 8)], crowBody);
        }

        c.Outline(StreetPalette.Hex(0x0e0e16));
        return c;
    }

    private static PixelCanvas PaintBat(int frame)
    {
        PixelCanvas c = new(14, 8);
        Color body = StreetPalette.Hex(0x14121e);
        c.Ellipse(5, 3, 4, 4, body);
        c.Set(5, 2, body);
        c.Set(8, 2, body);
        if (frame == 0)
        {
            c.Polygon([new(5, 4), new(0, 0), new(2, 4), new(3, 6)], body);
            c.Polygon([new(8, 4), new(13, 0), new(11, 4), new(10, 6)], body);
        }
        else
        {
            c.Polygon([new(5, 4), new(0, 6), new(3, 7), new(4, 6)], body);
            c.Polygon([new(8, 4), new(13, 6), new(10, 7), new(9, 6)], body);
        }

        return c;
    }

    private static PixelCanvas PaintRat(int frame)
    {
        PixelCanvas c = new(11, 6);
        Color fur = StreetPalette.Hex(0x4a4038);
        c.Ellipse(2, 1, 7, 4, fur);
        c.Rect(8, 2, 3, 2, fur.Highlighted(0.1f));
        c.Set(10, 3, StreetPalette.Hex(0x2a1e1e));
        c.Set(9, 2, StreetPalette.Hex(0xc03a34));
        c.Line(0, 4, 2, 3, StreetPalette.Hex(0x8a6a5a), 1);
        c.Set(8, 1, StreetPalette.Hex(0x8a6a5a));
        int legs = frame == 0 ? 0 : 2;
        c.Rect(3 + legs, 5, 1, 1, fur.Shadowed(0.3f));
        c.Rect(6 - legs, 5, 1, 1, fur.Shadowed(0.3f));
        c.Outline(StreetPalette.Hex(0x1a1414));
        return c;
    }

    private static PixelCanvas PaintFixture(LampTone tone)
    {
        PixelCanvas c = new(13, 12);
        Color ink = StreetPalette.Hex(0x14141c);
        Color iron = StreetPalette.Hex(0x3a3c48);
        Color shine = StreetPalette.Hex(0x6a6e7e);
        Color glass = ToneColor(tone).Mixed(new Color(0.62f, 0.64f, 0.68f), 0.35f);
        c.Rect(4, 0, 5, 3, iron);
        c.Rect(4, 0, 5, 1, shine);
        c.Rect(3, 3, 7, 1, iron);
        c.Rect(1, 4, 11, 2, iron);
        c.Rect(1, 4, 11, 1, shine);
        c.Rect(3, 6, 7, 3, glass);
        c.Rect(4, 6, 2, 2, glass.Lightened(0.4f));
        c.Rect(4, 9, 5, 1, glass.Darkened(0.25f));
        c.Rect(5, 10, 3, 1, iron);
        c.Outline(ink);
        return c;
    }

    private static PixelCanvas PaintHalo(LampTone lampTone, bool wide)
    {
        int size = (wide ? LampPlan.WideHaloRadius : LampPlan.HaloRadius) * 2;
        float half = (size - 1) / 2f;
        PixelCanvas c = new(size, size);
        Color tint = ToneColor(lampTone);
        float strength = wide ? 0.5f : 0.55f;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float d = MathF.Sqrt(((x - half) * (x - half)) + ((y - half) * (y - half))) / (size / 2f);
                if (d < 1f)
                {
                    float a = MathF.Pow(1f - d, 2f) * strength;
                    c.Image.SetPixel(x, y, new Color(tint.R, tint.G, tint.B, a));
                }
            }
        }

        return c;
    }

    /// <summary>Returns the color of the light of a lamp tone.</summary>
    public static Color ToneColor(LampTone lampTone)
        => lampTone switch
        {
            LampTone.Warm => StreetPalette.Hex(0xffb868),
            LampTone.Sodium => StreetPalette.Hex(0xffa238),
            LampTone.Green => StreetPalette.Hex(0xa0f0a8),
            LampTone.Rose => StreetPalette.Hex(0xff90b8),
            LampTone.Red => StreetPalette.Hex(0xff4030),
            _ => StreetPalette.Hex(0xb8d8ff),
        };

    private static PixelCanvas PaintPool(bool wide)
    {
        int width = (wide ? LampPlan.WidePoolWidth : LampPlan.PoolWidth) * 2;
        int height = (wide ? LampPlan.WidePoolHeight : LampPlan.PoolHeight) * 2;
        PixelCanvas c = new(width, height);
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                float dx = (x + 0.5f - (width / 2f)) / (width / 2f);
                float dy = (y + 0.5f - (height / 2f)) / (height / 2f);
                float d = MathF.Sqrt((dx * dx) + (dy * dy));
                if (d < 1f)
                {
                    c.Image.SetPixel(x, y, new Color(1f, 1f, 1f, MathF.Pow(1f - d, 1.6f) * 0.55f));
                }
            }
        }

        return c;
    }

    // A wide letter (M, N or W) stays centred on the blade.
    private static int Overhang(char letter)
        => (PixelFont.GlyphWidth(letter) - 3) / 2;

    private static PixelCanvas PaintBlade(string text, int color, bool lit, bool bracketRight)
    {
        string letters = text.Replace(" ", string.Empty, StringComparison.Ordinal);
        int height = (letters.Length * 6) + 8;
        int width = 18;
        PixelCanvas c = new(width, height);
        // Where a part of a given width starts when the bracket is on the right: the parts are mirrored, the letters are not.
        int At(int x, int span) => bracketRight ? width - x - span : x;
        int letterX = At(10, 3);
        Color tube = NeonColors[color % NeonColors.Length];
        if (lit)
        {
            for (int i = 0; i < letters.Length; i++)
            {
                PixelText.Draw(c, letters[i].ToString(), letterX - Overhang(letters[i]), 5 + (i * 6), tube);
            }

            c.Rect(At(7, 9), 3, 9, 1, tube);
            c.Rect(At(7, 9), height - 3, 9, 1, tube);
            c.Rect(At(7, 1), 3, 1, height - 5, tube);
            c.Rect(At(15, 1), 3, 1, height - 5, tube);
            Image glow = c.Image;
            Color[] source = [.. Enumerable.Range(0, width * height).Select(i => glow.GetPixel(i % width, i / width))];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    if (source[(y * width) + x].A > 0f)
                    {
                        continue;
                    }

                    bool near = false;
                    for (int dy = -1; dy <= 1 && !near; dy++)
                    {
                        for (int dx = -1; dx <= 1 && !near; dx++)
                        {
                            int nx = x + dx;
                            int ny = y + dy;
                            near = nx >= 0 && ny >= 0 && nx < width && ny < height && source[(ny * width) + nx].A > 0f;
                        }
                    }

                    if (near)
                    {
                        glow.SetPixel(x, y, new Color(tube.R, tube.G, tube.B, 0.35f));
                    }
                }
            }

            return c;
        }

        StreetRamp iron = StreetPalette.IronDark;
        c.Rect(At(0, 8), 1, 8, 2, iron.Mid);
        c.Rect(At(0, 8), 1, 8, 1, iron.Light);
        c.Rect(At(2, 1), 3, 1, 3, iron.Dark);
        StreetPaint.Slab(c, At(6, 11), 3, 11, height - 4, iron);
        c.Rect(At(8, 7), 5, 7, height - 8, StreetPalette.Hex(0x1e1c26));
        for (int i = 0; i < letters.Length; i++)
        {
            PixelText.Draw(c, letters[i].ToString(), letterX - Overhang(letters[i]), 5 + (i * 6), tube.Shadowed(0.62f));
        }

        c.Outline(StreetPalette.Outline);
        return c;
    }
}
