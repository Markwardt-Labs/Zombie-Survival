namespace Markwardt.ZombieSurvival;

/// <summary>The small painted pieces that show how the campaign has changed the city: vines, grime and broken glass on the fronts, the marks of the dead, the tidying of the living, litter and weeds on the ground and the memorials of the crew. Painting is plain CPU work cached per key behind a <see cref="Lazy{T}"/>, so it can run on a worker; the texture is only made, on the main thread, by <see cref="Texture"/>.</summary>
public static class CampaignArt
{
    /// <summary>The most textures kept; the cache is emptied when it is full.</summary>
    public static readonly int MostTextures = 220;

    private static readonly ConcurrentDictionary<string, Lazy<Image>> images = [];

    private static readonly Dictionary<string, Texture2D> textures = [];

    // The few pieces drawn straight onto the ground are never dropped: a drawn layer does not hold on to a texture.
    private static readonly Dictionary<string, Texture2D> groundTextures = [];

    private static readonly int[] vineHeights = [44, 76, 116];

    /// <summary>Gets how many textures are cached right now.</summary>
    public static int CachedTextures => textures.Count + groundTextures.Count;

    /// <summary>Returns the key of a climbing vine of a size from one to three.</summary>
    public static string Vine(int look, int size)
        => $"vine:{Math.Abs(look) % 3}:{Math.Clamp(size, 1, 3)}";

    /// <summary>Returns the key of the dirt that runs down under a window of a width.</summary>
    public static string Grime(int look, int width)
        => $"grime:{Math.Abs(look) % 3}:{Bucket(width, 8, 48)}";

    /// <summary>Returns the key of the broken pane that covers a window of a width and height.</summary>
    public static string Smashed(int look, int width, int height)
        => $"smash:{Math.Abs(look) % 3}:{Bucket(width, 6, 64)}:{Bucket(height, 6, 48)}";

    /// <summary>Returns the key of a tuft of weeds.</summary>
    public static string Weeds(int look)
        => $"weeds:{Math.Abs(look) % 4}";

    /// <summary>Returns the key of a streak of rust running down a wall.</summary>
    public static string Rust(int look)
        => $"rust:{Math.Abs(look) % 3}";

    /// <summary>Returns the key of a patch of damp and mildew on a wall.</summary>
    public static string Stain(int look)
        => $"stain:{Math.Abs(look) % 4}";

    /// <summary>Returns the key of grass and ivy sprouting from a window ledge.</summary>
    public static string Sprout(int look)
        => $"sprout:{Math.Abs(look) % 3}";

    /// <summary>Returns the key of a handwritten note with the face of someone missing, fresh or bleached.</summary>
    public static string Missing(int look, bool faded)
        => $"missing:{Math.Abs(look) % 4}:{(faded ? 1 : 0)}";

    /// <summary>Returns the key of a bloody hand mark or smear.</summary>
    public static string Gore(int look)
        => $"gore:{Math.Abs(look) % 4}";

    /// <summary>Returns the key of a torn cloth hanging from a window.</summary>
    public static string Rags(int look)
        => $"rags:{Math.Abs(look) % 3}";

    /// <summary>Returns the key of a mass of cloth, sticks and bones stuck high on a wall.</summary>
    public static string Nest(int look)
        => $"nest:{Math.Abs(look) % 2}";

    /// <summary>Returns the key of a heap of furniture somebody dragged against the wall.</summary>
    public static string Heap(int look)
        => $"heap:{Math.Abs(look) % 3}";

    /// <summary>Returns the key of a pot of greens.</summary>
    public static string Planter(int look)
        => $"planter:{Math.Abs(look) % 3}";

    /// <summary>Returns the key of a broom leaning on a wall.</summary>
    public static string Broom()
        => "broom";

    /// <summary>Returns the key of a box of greens under a window of a width.</summary>
    public static string WindowBox(int look, int width)
        => $"box:{Math.Abs(look) % 3}:{Bucket(width, 10, 44)}";

    /// <summary>Returns the key of washing on a line of a width.</summary>
    public static string Washing(int look, int width)
        => $"washing:{Math.Abs(look) % 3}:{Bucket(width, 28, 72)}";

    /// <summary>Returns the key of a small memorial with a name painted on its board.</summary>
    public static string Memorial(string name)
        => $"memorial:{name}";

    /// <summary>Returns the key of a drift of fallen leaves.</summary>
    public static string Leaves(int look)
        => $"leaves:{Math.Abs(look) % 6}";

    /// <summary>Returns the key of a patch of moss.</summary>
    public static string Moss(int look)
        => $"moss:{Math.Abs(look) % 3}";

    /// <summary>Returns the key of dragged blood on the pavement.</summary>
    public static string Drag(int look)
        => $"drag:{Math.Abs(look) % 3}";

    /// <summary>Returns the key of a scrap of paper or cloth on the ground.</summary>
    public static string Scrap(int look)
        => $"scrap:{Math.Abs(look) % 4}";

    /// <summary>Returns the image of a key, painting it on the spot unless a background job has it.</summary>
    public static Image ImageOf(string key)
        => images.GetOrAdd(key, k => new Lazy<Image>(() => Paint(k))).Value;

    /// <summary>Returns the texture of a key, made on the main thread on first use.</summary>
    public static Texture2D Texture(string key)
    {
        if (!textures.TryGetValue(key, out Texture2D? texture))
        {
            if (textures.Count >= MostTextures)
            {
                textures.Clear();
            }

            texture = ImageTexture.CreateFromImage(ImageOf(key));
            textures[key] = texture;
        }

        return texture;
    }

    /// <summary>Returns the texture of a piece that is painted straight onto the ground, kept for good. There is a small fixed number of them.</summary>
    public static Texture2D GroundTexture(string key)
    {
        if (!groundTextures.TryGetValue(key, out Texture2D? texture))
        {
            texture = ImageTexture.CreateFromImage(ImageOf(key));
            groundTextures[key] = texture;
        }

        return texture;
    }

    private static int Bucket(int value, int low, int high)
        => Math.Clamp((value + 1) / 2 * 2, low, high);

    private static int Number(string[] parts, int index)
        => int.Parse(parts[index], System.Globalization.CultureInfo.InvariantCulture);

    private static Image Paint(string key)
    {
        string[] parts = key.Split(':');
        PixelCanvas canvas = parts[0] switch
        {
            "vine" => PaintVine(Number(parts, 1), Number(parts, 2)),
            "grime" => PaintGrime(Number(parts, 1), Number(parts, 2)),
            "smash" => PaintSmashed(Number(parts, 1), Number(parts, 2), Number(parts, 3)),
            "weeds" => PaintWeeds(Number(parts, 1)),
            "rust" => PaintRust(Number(parts, 1)),
            "stain" => PaintStain(Number(parts, 1)),
            "sprout" => PaintSprout(Number(parts, 1)),
            "missing" => PaintMissing(Number(parts, 1), Number(parts, 2) == 1),
            "gore" => PaintGore(Number(parts, 1)),
            "rags" => PaintRags(Number(parts, 1)),
            "nest" => PaintNest(Number(parts, 1)),
            "heap" => PaintHeap(Number(parts, 1)),
            "planter" => PaintPlanter(Number(parts, 1)),
            "broom" => PaintBroom(),
            "box" => PaintWindowBox(Number(parts, 1), Number(parts, 2)),
            "washing" => PaintWashing(Number(parts, 1), Number(parts, 2)),
            "memorial" => PaintMemorial(parts.Length > 1 ? parts[1] : string.Empty),
            "leaves" => PaintLeaves(Number(parts, 1)),
            "moss" => PaintMoss(Number(parts, 1)),
            "drag" => PaintDrag(Number(parts, 1)),
            "scrap" => PaintScrap(Number(parts, 1)),
            _ => new PixelCanvas(1, 1),
        };
        return canvas.Image;
    }

    private static void Leaf(PixelCanvas c, int x, int y, SeededRandom random)
    {
        StreetRamp leaf = StreetPalette.Leaf;
        Color color = random.Chance(0.3f) ? leaf.Light : random.Chance(0.5f) ? leaf.Mid : leaf.Dark;
        c.Rect(x, y, 2, 2, color);
        c.Set(x + (random.Chance(0.5f) ? 2 : -1), y + 1, color.Darkened(0.2f));
    }

    private static PixelCanvas PaintVine(int look, int size)
    {
        int height = vineHeights[size - 1];
        PixelCanvas c = new(20, height);
        SeededRandom random = SeededRandom.From(7100, look, size);
        float x = 9f;
        for (int y = height - 1; y > 1; y--)
        {
            x = Math.Clamp(x + random.Range(-0.8f, 0.8f), 5f, 14f);
            c.Set((int)x, y, StreetPalette.Bark.Dark);
            if (y > height / 2)
            {
                c.Set((int)x + 1, y, StreetPalette.Bark.Mid);
            }

            // The leaves are thick at the root and thin out toward the tip.
            float spread = 2f + (6f * y / height);
            if (random.Chance(0.55f + (0.35f * y / height)))
            {
                Leaf(c, (int)(x + random.Range(-spread, spread)), y + random.Int(-2, 2), random);
            }
        }

        return c;
    }

    private static PixelCanvas PaintGrime(int look, int width)
    {
        PixelCanvas c = new(width, 18);
        SeededRandom random = SeededRandom.From(7200, look, width);
        Color dirt = StreetPalette.Hex(0x1a1410);
        for (int x = 0; x < width; x += 1)
        {
            if (!random.Chance(0.55f))
            {
                continue;
            }

            int run = random.Int(4, 18);
            for (int y = 0; y < run; y++)
            {
                c.Set(x, y, new Color(dirt, 0.42f * (1f - ((float)y / run))));
            }
        }

        c.Rect(0, 0, width, 1, new Color(dirt, 0.4f));
        return c;
    }

    private static PixelCanvas PaintSmashed(int look, int width, int height)
    {
        PixelCanvas c = new(width, height);
        SeededRandom random = SeededRandom.From(7300, look, (width * 100) + height);
        Color hole = StreetPalette.Hex(0x0e0c14);
        Color shard = StreetPalette.Glass.Light;
        c.Rect(0, 0, width, height, hole);
        // Teeth of glass left standing round the frame.
        for (int x = 0; x < width; x += 3)
        {
            int top = random.Int(1, Math.Max(2, height / 3));
            int bottom = random.Int(1, Math.Max(2, height / 3));
            c.Polygon([new Vector2I(x, 0), new Vector2I(Math.Min(width - 1, x + 3), 0), new Vector2I(x + random.Int(0, 3), top)], StreetPalette.Glass.Mid);
            c.Polygon([new Vector2I(x, height - 1), new Vector2I(Math.Min(width - 1, x + 3), height - 1), new Vector2I(x + random.Int(0, 3), height - 1 - bottom)], StreetPalette.Glass.Dark);
            c.Set(x + 1, 0, shard);
        }

        c.Line(random.Int(0, width), 0, random.Int(0, width), height - 1, new Color(shard, 0.55f));
        c.Line(0, random.Int(0, height), width / 2, height / 2, new Color(shard, 0.4f));
        c.Frame(0, 0, width, height, new Color(StreetPalette.Hex(0x2a2026), 0.9f));
        return c;
    }

    private static PixelCanvas PaintWeeds(int look)
    {
        PixelCanvas c = new(14, 11);
        SeededRandom random = SeededRandom.From(7400, look);
        StreetRamp leaf = StreetPalette.Leaf;
        for (int i = 0; i < 11; i++)
        {
            int x = random.Int(2, 12);
            int tip = Math.Clamp(x + random.Int(-4, 5), 0, 13);
            int top = random.Int(0, 7);
            c.Line(x, 10, tip, top, i % 3 == 0 ? leaf.Light : i % 3 == 1 ? leaf.Mid : leaf.Dark);
        }

        if (look == 3)
        {
            c.Set(5, 2, StreetPalette.Hex(0xf0d860));
            c.Set(9, 3, StreetPalette.Hex(0xf0f0e0));
        }

        return c;
    }

    private static PixelCanvas PaintRust(int look)
    {
        PixelCanvas c = new(7, 34);
        SeededRandom random = SeededRandom.From(7500, look);
        StreetRamp rust = StreetPalette.Rust;
        c.Rect(1, 0, 5, 3, rust.Dark);
        c.Rect(2, 0, 3, 2, rust.Mid);
        for (int x = 1; x < 6; x++)
        {
            int run = random.Int(8, 34);
            for (int y = 2; y < run; y++)
            {
                c.Set(x, y, new Color(rust.Mid, 0.55f * (1f - ((float)y / run))));
            }
        }

        return c;
    }

    private static PixelCanvas PaintStain(int look)
    {
        PixelCanvas c = new(34, 22);
        SeededRandom random = SeededRandom.From(7550, look);
        Color damp = StreetPalette.Hex(0x26301c);
        for (int blot = 0; blot < 7; blot++)
        {
            int w = random.Int(6, 16);
            int h = random.Int(4, 11);
            c.Ellipse(random.Int(0, 34 - w), random.Int(6, 22 - h + 1), w, h, new Color(damp, 0.2f));
        }

        for (int i = 0; i < 46; i++)
        {
            c.Set(random.Int(1, 33), random.Int(3, 22), new Color(i % 3 == 0 ? StreetPalette.Leaf.Mid : damp, 0.55f));
        }

        return c;
    }

    private static PixelCanvas PaintSprout(int look)
    {
        PixelCanvas c = new(16, 15);
        SeededRandom random = SeededRandom.From(7560, look);
        StreetRamp leaf = StreetPalette.Leaf;
        for (int i = 0; i < 9; i++)
        {
            int x = random.Int(3, 13);
            c.Line(x, 6, x + random.Int(-3, 4), random.Int(0, 5), i % 2 == 0 ? leaf.Light : leaf.Mid);
        }

        c.Rect(2, 6, 12, 2, leaf.Dark);
        for (int i = 0; i < 4; i++)
        {
            int x = 2 + (i * 3) + random.Int(0, 2);
            int end = random.Int(9, 15);
            c.Line(x, 8, x + random.Int(-1, 2), end, leaf.Mid);
            Leaf(c, x, end - 2, random);
        }

        return c;
    }

    private static PixelCanvas PaintMissing(int look, bool faded)
    {
        PixelCanvas c = new(11, 14);
        Color[] papers = [StreetPalette.Hex(0xe8e2c8), StreetPalette.Hex(0xd8e0d8), StreetPalette.Hex(0xe8d0b8), StreetPalette.Hex(0xe0d8e0)];
        Color paper = papers[look];
        Color ink = StreetPalette.Hex(0x2a2430);
        Color hair = look % 2 == 0 ? StreetPalette.Hex(0x4a2c1c) : StreetPalette.Hex(0x181418);
        Color skin = look < 2 ? StreetPalette.Hex(0xc89874) : StreetPalette.Hex(0x8a5c40);
        c.Rect(0, 0, 11, 14, paper);
        c.Rect(1, 1, 9, 1, StreetPalette.Hex(0xa02c28));
        c.Rect(3, 3, 5, 5, skin);
        c.Rect(3, 3, 5, 2, hair);
        if (look % 2 == 1)
        {
            c.Rect(2, 4, 1, 4, hair);
            c.Rect(8, 4, 1, 4, hair);
        }

        c.Set(4, 6, ink);
        c.Set(6, 6, ink);
        c.Rect(2, 9, 7, 1, ink.Lightened(0.2f));
        c.Rect(2, 11, 6, 1, ink.Lightened(0.35f));
        c.Set(0, 13, new Color(0, 0, 0, 0));
        c.Put(0, 13, new Color(0, 0, 0, 0));
        c.Put(10, 0, new Color(0, 0, 0, 0));
        if (faded)
        {
            Bleach(c, 0.62f);
        }

        return c;
    }

    private static void Bleach(PixelCanvas c, float amount)
    {
        Color sun = StreetPalette.Hex(0xe8e0c8);
        for (int y = 0; y < c.Height; y++)
        {
            for (int x = 0; x < c.Width; x++)
            {
                Color at = c.Get(x, y);
                if (at.A > 0f)
                {
                    c.Put(x, y, at.Lerp(sun, amount) with { A = at.A });
                }
            }
        }
    }

    private static PixelCanvas PaintGore(int look)
    {
        PixelCanvas c = new(11, 15);
        Color blood = StreetPalette.Blood;
        Color dark = blood.Darkened(0.35f);
        if (look < 2)
        {
            // A hand print: a palm and four fingers dragged down.
            c.Ellipse(2, 3, 6, 5, blood);
            for (int i = 0; i < 4; i++)
            {
                c.Rect(2 + (i * 2) - (i / 3), look == 0 ? 0 : 1, 1, 4, i % 2 == 0 ? blood : dark);
            }

            c.Rect(8, 5, 2, 1, dark);
            c.Rect(3, 8, 1, 5, new Color(blood, 0.8f));
            c.Rect(5, 8, 1, 3, new Color(blood, 0.7f));
        }
        else
        {
            SeededRandom random = SeededRandom.From(7600, look);
            c.Ellipse(1, 1, 8, 6, blood);
            c.Ellipse(3, 2, 5, 4, dark);
            for (int i = 0; i < 6; i++)
            {
                int x = random.Int(1, 10);
                c.Rect(x, 6, 1, random.Int(2, 9), new Color(blood, 0.75f));
                c.Set(random.Int(0, 11), random.Int(0, 15), blood);
            }
        }

        return c;
    }

    private static PixelCanvas PaintRags(int look)
    {
        PixelCanvas c = new(14, 30);
        SeededRandom random = SeededRandom.From(7700, look);
        Color[] cloths = [StreetPalette.Hex(0x8a8274), StreetPalette.Hex(0x6a4a52), StreetPalette.Hex(0x4c5a50)];
        c.Rect(1, 0, 12, 2, StreetPalette.WoodDark.Dark);
        for (int strip = 0; strip < 4; strip++)
        {
            int x = 1 + (strip * 3) + random.Int(0, 2);
            int length = random.Int(10, 30);
            Color cloth = cloths[(look + strip) % cloths.Length];
            for (int y = 1; y < length; y++)
            {
                int sway = (int)MathF.Round(MathF.Sin((y + strip) * 0.35f));
                c.Rect(x + sway, y, y > length - 4 ? 1 : 2, 1, y % 5 == 0 ? cloth.Darkened(0.25f) : cloth);
            }
        }

        // The cloth is tied into a net between the strips.
        for (int i = 0; i < 4; i++)
        {
            c.Line(2, 4 + (i * 4), 11, 6 + (i * 3), new Color(StreetPalette.Hex(0xb8b0a0), 0.5f));
        }

        return c;
    }

    private static PixelCanvas PaintNest(int look)
    {
        PixelCanvas c = new(30, 24);
        SeededRandom random = SeededRandom.From(7800, look);
        c.Ellipse(3, 4, 24, 16, StreetPalette.Hex(0x2c2226));
        c.Ellipse(6, 6, 17, 11, StreetPalette.Hex(0x41323a));
        for (int i = 0; i < 26; i++)
        {
            int x = random.Int(2, 27);
            int y = random.Int(3, 20);
            Color stick = i % 3 == 0 ? StreetPalette.WoodGrey.Mid : i % 3 == 1 ? StreetPalette.WoodDark.Mid : StreetPalette.Hex(0x7a6a68);
            c.Line(x, y, x + random.Int(-7, 8), y + random.Int(-5, 6), stick);
        }

        for (int i = 0; i < 5; i++)
        {
            int x = random.Int(6, 22);
            c.Line(x, random.Int(14, 20), x + random.Int(-1, 2), random.Int(20, 24), StreetPalette.Hex(0x6a4a52));
        }

        c.Rect(12, 9, 3, 3, StreetPalette.Hex(0xd8d0bc));
        c.Set(12, 10, StreetPalette.Outline);
        c.Set(14, 10, StreetPalette.Outline);
        c.Rect(18, 13, 5, 1, StreetPalette.Hex(0xd8d0bc));
        c.Ellipse(8, 12, 5, 4, new Color(StreetPalette.Blood, 0.85f));
        return c;
    }

    private static PixelCanvas PaintHeap(int look)
    {
        PixelCanvas c = new(34, 28);
        StreetRamp wood = look == 1 ? StreetPalette.WoodGrey : StreetPalette.Wood;
        // A mattress on end, a chair on its side and planks across them.
        c.Rect(2, 4, 11, 23, StreetPalette.Cloth.Mid);
        c.Rect(2, 4, 11, 2, StreetPalette.Cloth.Light);
        c.Rect(2, 12, 11, 1, StreetPalette.Cloth.Dark);
        c.Rect(2, 19, 11, 1, StreetPalette.Cloth.Dark);
        c.Rect(15, 16, 16, 11, wood.Dark);
        c.Rect(16, 17, 14, 9, wood.Mid);
        c.Rect(16, 21, 14, 1, wood.Dark);
        c.Rect(22, 18, 2, 2, StreetPalette.Steel.Light);
        c.Line(18, 15, 18, 5, wood.Mid, 2);
        c.Line(27, 15, 29, 7, wood.Mid, 2);
        c.Line(18, 6, 29, 8, wood.Light, 2);
        c.Line(1, 24, 32, 13 + look, wood.Dark, 4);
        c.Line(1, 24, 32, 13 + look, wood.Light, 2);
        c.Line(6, 11, 31, 25, wood.Dark, 3);
        c.Line(6, 11, 31, 25, wood.Mid, 2);
        c.Set(8, 22, StreetPalette.Steel.Light);
        c.Set(26, 16, StreetPalette.Steel.Light);
        c.Outline(StreetPalette.OutlineWarm);
        return c;
    }

    private static PixelCanvas PaintPlanter(int look)
    {
        PixelCanvas c = new(14, 19);
        StreetRamp leaf = StreetPalette.Leaf;
        StreetRamp pot = look == 2 ? StreetPalette.Steel : StreetPalette.Rust;
        SeededRandom random = SeededRandom.From(7900, look);
        c.Polygon([new Vector2I(2, 11), new Vector2I(11, 11), new Vector2I(10, 18), new Vector2I(3, 18)], pot.Mid);
        c.Rect(1, 10, 12, 2, pot.Light);
        c.Rect(3, 17, 8, 1, pot.Dark);
        for (int i = 0; i < 18; i++)
        {
            Leaf(c, random.Int(2, 11), random.Int(2, 9), random);
        }

        Color bloom = StreetPalette.Hex(look == 0 ? 0xf08a8a : look == 1 ? 0xf0d060 : 0xc8a0e8);
        c.Rect(4, 3, 2, 2, bloom);
        c.Rect(9, 5, 2, 2, bloom);
        c.Set(7, 1, bloom.Lightened(0.3f));
        c.Line(7, 10, 7, 4, leaf.Dark);
        c.Outline(StreetPalette.OutlineLeaf);
        return c;
    }

    private static PixelCanvas PaintBroom()
    {
        PixelCanvas c = new(10, 30);
        c.Line(8, 0, 3, 21, StreetPalette.Wood.Light, 2);
        c.Rect(1, 20, 6, 3, StreetPalette.Rust.Mid);
        Color straw = StreetPalette.Hex(0xd8b860);
        for (int i = 0; i < 6; i++)
        {
            c.Line(1 + i, 23, i == 0 ? 0 : i + 1, 29, i % 2 == 0 ? straw : straw.Darkened(0.25f));
        }

        c.Outline(StreetPalette.OutlineWarm);
        return c;
    }

    private static PixelCanvas PaintWindowBox(int look, int width)
    {
        PixelCanvas c = new(width, 10);
        SeededRandom random = SeededRandom.From(8000, look, width);
        StreetRamp wood = StreetPalette.Wood;
        c.Rect(0, 5, width, 5, wood.Dark);
        c.Rect(1, 5, width - 2, 3, wood.Mid);
        c.Rect(1, 5, width - 2, 1, wood.Light);
        for (int x = 1; x < width - 2; x += 2)
        {
            Leaf(c, x, random.Int(1, 4), random);
        }

        Color bloom = StreetPalette.Hex(look == 0 ? 0xf08a8a : look == 1 ? 0xf0f0e0 : 0xf0c040);
        for (int x = 3; x < width - 3; x += 6)
        {
            c.Rect(x, random.Int(1, 3), 2, 2, bloom);
        }

        return c;
    }

    private static PixelCanvas PaintWashing(int look, int width)
    {
        PixelCanvas c = new(width, 18);
        SeededRandom random = SeededRandom.From(8100, look, width);
        Color[] cloths = [StreetPalette.Hex(0xe8e4d8), StreetPalette.Hex(0x7a9ac0), StreetPalette.Hex(0xc87060), StreetPalette.Hex(0xd8c070), StreetPalette.Hex(0x8ab080)];
        Color rope = StreetPalette.Hex(0xd0c8b8);
        for (int x = 0; x < width; x++)
        {
            int sag = (int)MathF.Round(3f * MathF.Sin(MathF.PI * x / Math.Max(1, width - 1)));
            c.Set(x, 1 + sag, rope);
        }

        for (int x = 4; x < width - 8; x += random.Int(9, 13))
        {
            int sag = (int)MathF.Round(3f * MathF.Sin(MathF.PI * (x + 4) / Math.Max(1, width - 1)));
            Color cloth = cloths[random.Int(0, cloths.Length)];
            int top = 2 + sag;
            if (random.Chance(0.4f))
            {
                // A shirt, with its sleeves.
                c.Rect(x, top, 8, 4, cloth);
                c.Rect(x + 2, top + 4, 4, 6, cloth);
                c.Rect(x + 2, top + 9, 4, 1, cloth.Darkened(0.2f));
                c.Rect(x + 3, top, 2, 1, cloth.Darkened(0.35f));
            }
            else
            {
                int length = random.Int(7, 11);
                c.Rect(x, top, 7, length, cloth);
                c.Rect(x, top + length - 1, 7, 1, cloth.Darkened(0.25f));
                c.Rect(x + 2, top, 1, length, cloth.Lightened(0.12f));
            }

            c.Set(x + 1, top - 1, StreetPalette.WoodGrey.Dark);
            c.Set(x + 6, top - 1, StreetPalette.WoodGrey.Dark);
        }

        return c;
    }

    // A board on a stake with the name painted on it, a candle at its foot and a few flowers.
    private static PixelCanvas PaintMemorial(string name)
    {
        int width = Math.Max(17, PixelText.Measure(name) + 6);
        PixelCanvas c = new(width, 27);
        int middle = width / 2;
        StreetRamp wood = StreetPalette.WoodGrey;
        c.Rect(middle - 1, 2, 3, 22, wood.Dark);
        c.Rect(middle, 2, 1, 22, wood.Mid);
        c.Rect(middle - 5, 5, 11, 3, wood.Mid);
        c.Rect(middle - 5, 5, 11, 1, wood.Light);
        c.Rect(0, 10, width, 9, wood.Dark);
        c.Rect(1, 11, width - 2, 7, StreetPalette.Hex(0xd8ccae));
        PixelText.DrawCentered(c, name, middle, 12, StreetPalette.Hex(0x2a1c1c));
        // A candle stub with its flame, and flowers laid down.
        c.Rect(2, 22, 3, 4, StreetPalette.Hex(0xe8e0c8));
        c.Rect(2, 25, 3, 1, StreetPalette.Hex(0xa89c84));
        c.Set(3, 21, StreetPalette.Hex(0xf0a030));
        c.Set(3, 20, StreetPalette.Hex(0xfff0a0));
        c.Line(width - 8, 25, width - 3, 22, StreetPalette.Leaf.Mid);
        c.Rect(width - 4, 20, 3, 3, StreetPalette.Hex(0xd84a5a));
        c.Rect(width - 8, 22, 2, 2, StreetPalette.Hex(0xf0f0e0));
        c.Rect(middle - 3, 24, 7, 2, StreetPalette.Concrete.Dark);
        c.Outline(StreetPalette.OutlineWarm);
        return c;
    }

    private static PixelCanvas PaintLeaves(int look)
    {
        PixelCanvas c = new(24, 9);
        SeededRandom random = SeededRandom.From(8200, look);
        int[] colors = [0xa8702c, 0x8a4a24, 0xc89a38, 0x6a5a28, 0x9a5a30];
        int count = 7 + (look * 2);
        for (int i = 0; i < count; i++)
        {
            int x = 11 + (int)(random.Range(-10f, 10f) * random.Range(0.4f, 1f));
            int y = 4 + random.Int(-3, 4);
            Color color = StreetPalette.Hex(colors[random.Int(0, colors.Length)]);
            c.Rect(x, y, 2, 1, color);
            c.Set(x + random.Int(-1, 2), y + 1, color.Darkened(0.3f));
        }

        return c;
    }

    private static PixelCanvas PaintMoss(int look)
    {
        PixelCanvas c = new(26, 9);
        SeededRandom random = SeededRandom.From(8300, look);
        for (int i = 0; i < 90; i++)
        {
            float x = random.Range(-1f, 1f);
            float y = random.Range(-1f, 1f);
            if ((x * x) + (y * y) <= 1f)
            {
                c.Set(13 + (int)(x * 12f), 4 + (int)(y * 4f), new Color(i % 2 == 0 ? StreetPalette.Leaf.Mid : StreetPalette.Leaf.Dark, 0.75f));
            }
        }

        return c;
    }

    private static PixelCanvas PaintDrag(int look)
    {
        PixelCanvas c = new(34, 10);
        SeededRandom random = SeededRandom.From(8400, look);
        Color blood = StreetPalette.Blood.Darkened(0.15f);
        for (int x = 0; x < 32; x++)
        {
            float fade = 1f - (x / 40f);
            int y = 4 + (int)MathF.Round(MathF.Sin(x * 0.18f) * 2f);
            c.Set(x, y, new Color(blood, 0.85f * fade));
            c.Set(x, y + 1, new Color(blood, 0.65f * fade));
            if (random.Chance(0.3f))
            {
                c.Set(x, y + random.Int(-3, 5), new Color(blood, 0.7f * fade));
            }
        }

        c.Ellipse(0, 2, 8, 6, new Color(blood, 0.8f));
        return c;
    }

    private static PixelCanvas PaintScrap(int look)
    {
        PixelCanvas c = new(8, 6);
        Color[] colors = [StreetPalette.Hex(0xd8d4c4), StreetPalette.Hex(0xb8a888), StreetPalette.Hex(0x8a9aa8), StreetPalette.Hex(0xa86858)];
        Color color = colors[look];
        c.Polygon([new Vector2I(1, 1), new Vector2I(6, look % 2), new Vector2I(7, 4), new Vector2I(2, 5)], color);
        c.Line(2, 2, 5, 3, color.Darkened(0.35f));
        return c;
    }
}
