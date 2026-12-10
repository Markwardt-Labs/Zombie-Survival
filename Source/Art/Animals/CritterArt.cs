namespace Markwardt.ZombieSurvival;

/// <summary>
/// The painted frames of the small street animals (<see cref="CritterKind"/>): cats in six coats, pigeons, sparrows and gulls, squirrels, frogs and raccoons. Every animal faces right and is flipped to face left. Painting is plain CPU work cached per key behind a <see cref="Lazy{T}"/>, so a worker can start it
/// (<see cref="Prepare"/>) and the texture is only made, on the main thread, by <see cref="Texture"/>. There are a few dozen small images in all.
/// </summary>
public static partial class CritterArt
{
    private static readonly ConcurrentDictionary<string, Lazy<Image>> images = [];

    private static readonly Dictionary<string, Texture2D> textures = [];

    private static readonly Color outline = StreetPalette.Hex(0x16121a);

    /// <summary>Returns the key of a frame of an animal: <paramref name="variant"/> picks the coat or plumage and <paramref name="frame"/> the pose (see <see cref="CritterRules.Frames"/>).</summary>
    public static string Key(CritterKind kind, int variant, int frame)
        => $"critter:{kind}:{variant}:{frame}";

    /// <summary>Starts painting every frame of a kind and look in the background. Safe on any thread.</summary>
    public static void Prepare(CritterKind kind, int variant)
    {
        for (int frame = 0; frame < CritterRules.Frames(kind); frame++)
        {
            string key = Key(kind, variant, frame);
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
        CritterKind kind = Enum.Parse<CritterKind>(parts[1]);
        int variant = int.Parse(parts[2], System.Globalization.CultureInfo.InvariantCulture);
        int frame = int.Parse(parts[3], System.Globalization.CultureInfo.InvariantCulture);
        PixelCanvas canvas = kind switch
        {
            CritterKind.Cat => Cat(variant, frame),
            CritterKind.Pigeon => Bird(frame, 12, 10, Pigeon(variant)),
            CritterKind.Sparrow => Bird(frame, 9, 8, Sparrow(variant)),
            CritterKind.Gull => Bird(frame, 16, 12, Gull(variant)),
            CritterKind.Squirrel => Squirrel(variant, frame),
            CritterKind.Frog => Frog(variant, frame),
            CritterKind.Raccoon => Raccoon(variant, frame),
            _ => PaintNinth(kind, variant, frame),
        };
        canvas.Outline(outline);
        return canvas.Image;
    }

    private readonly record struct Plumage(Color Body, Color Head, Color Belly, Color Wing, Color Beak, Color Leg);

    private static Plumage Pigeon(int variant)
        => variant switch
        {
            1 => new Plumage(StreetPalette.Hex(0xe8e6e0), StreetPalette.Hex(0xd0cec8), StreetPalette.Hex(0xf4f2ee), StreetPalette.Hex(0xc8c4bc), StreetPalette.Hex(0xe0a090), StreetPalette.Hex(0xd07a70)),
            2 => new Plumage(StreetPalette.Hex(0x8a6a58), StreetPalette.Hex(0x4a5a6a), StreetPalette.Hex(0xa08470), StreetPalette.Hex(0x5a4438), StreetPalette.Hex(0xc8c0b0), StreetPalette.Hex(0xc06a68)),
            _ => new Plumage(StreetPalette.Hex(0x8a8e9a), StreetPalette.Hex(0x4e5a74), StreetPalette.Hex(0xa4a8b4), StreetPalette.Hex(0x5e6270), StreetPalette.Hex(0xc8c0b0), StreetPalette.Hex(0xc06a68)),
        };

    private static Plumage Sparrow(int variant)
        => variant == 1
            ? new Plumage(StreetPalette.Hex(0x9a8a78), StreetPalette.Hex(0x7a6a58), StreetPalette.Hex(0xc4baa8), StreetPalette.Hex(0x6a5a48), StreetPalette.Hex(0x4a4038), StreetPalette.Hex(0xa87a68))
            : new Plumage(StreetPalette.Hex(0x9a6a40), StreetPalette.Hex(0x7a5a3a), StreetPalette.Hex(0xcaba98), StreetPalette.Hex(0x5a4028), StreetPalette.Hex(0x4a4038), StreetPalette.Hex(0xa87a68));

    private static Plumage Gull(int variant)
        => variant == 1
            ? new Plumage(StreetPalette.Hex(0xb0a090), StreetPalette.Hex(0x9a8a7a), StreetPalette.Hex(0xd8ccbc), StreetPalette.Hex(0x6a5a4c), StreetPalette.Hex(0x3a3430), StreetPalette.Hex(0xc09088))
            : new Plumage(StreetPalette.Hex(0xe8ecf0), StreetPalette.Hex(0xf6f8fa), StreetPalette.Hex(0xf6f8fa), StreetPalette.Hex(0x8a94a4), StreetPalette.Hex(0xe8b040), StreetPalette.Hex(0xe8a070));

    // One bird painter for the pigeon, the sparrow and the gull: the body, head, tail and legs sit at fractions of the frame. Frames: 0 stands, 1 pecks, 2 walks, 3 flies with the wings up, 4 with the wings down.
    private static PixelCanvas Bird(int frame, int w, int h, Plumage p)
    {
        PixelCanvas c = new(w, h);
        bool flying = frame >= 3;
        int bodyY = (int)(h * (flying ? 0.38f : 0.3f));
        int bodyH = (int)(h * (flying ? 0.38f : 0.5f));
        int bodyW = (int)(w * 0.66f);
        int headY = frame == 1 ? (int)(h * 0.36f) : (int)(h * 0.05f) + (flying ? (int)(h * 0.15f) : 0);
        int headX = frame == 1 ? bodyW - 1 : (int)(w * 0.6f);
        int headS = Math.Max(3, (int)(w * 0.32f));
        c.Polygon([new Vector2I(1, bodyY + 1), new Vector2I(0, bodyY + bodyH), new Vector2I(3, bodyY + (bodyH / 2))], p.Wing);
        c.Ellipse(1, bodyY, bodyW, bodyH, p.Body);
        c.Ellipse(2, bodyY + (bodyH / 2), bodyW - 2, Math.Max(2, bodyH / 2), p.Belly);
        c.Ellipse(headX, headY, headS, headS, p.Head);
        c.Set(headX + headS, headY + (headS / 2), p.Beak);
        if (frame == 1)
        {
            c.Set(headX + headS, headY + (headS / 2) + 1, p.Beak);
        }

        c.Set(headX + headS - 2, headY + 1, StreetPalette.Hex(0xf0e0c0));
        if (!flying)
        {
            int legY = bodyY + bodyH;
            int step = frame == 2 ? 1 : 0;
            c.Line((w / 3) - step, legY, (w / 3) - (step * 2), h - 1, p.Leg);
            c.Line((w / 2) + step, legY, (w / 2) + (step * 2), h - 1, p.Leg);
            c.Line(2, bodyY + 1, bodyW - 1, bodyY + 2, p.Wing);
        }
        else
        {
            int mid = bodyW / 2;
            if (frame == 3)
            {
                c.Polygon([new Vector2I(mid, bodyY + 1), new Vector2I(mid - 3, 0), new Vector2I(mid + 3, 0), new Vector2I(mid + 4, bodyY + 2)], p.Wing);
            }
            else
            {
                c.Polygon([new Vector2I(mid, bodyY + bodyH - 1), new Vector2I(mid - 3, h - 1), new Vector2I(mid + 3, h - 1), new Vector2I(mid + 4, bodyY + bodyH - 2)], p.Wing);
            }
        }

        return c;
    }

    /// <summary>Returns where the eyes of an animal sit in a frame facing right (see <see cref="CritterRules.EyesShine"/>): the leading pixel and how far behind it the second one is, zero when only one shows.</summary>
    public static (Vector2I At, int Pair) EyesOf(CritterKind kind, int frame)
        => kind switch
        {
            CritterKind.Cat => frame <= 1 ? (new(12, 3), 2) : frame == 5 ? (new(14, 6), 0) : (new(14, 3), 0),
            CritterKind.Raccoon => (new(16, frame == 1 ? 5 : 2), 2),
            CritterKind.Fox => (new(18, frame == 1 ? 6 : 3), 0),
            CritterKind.Opossum => (new(12, frame == 1 ? 5 : 3), 0),
            CritterKind.Rat => (new(11, frame == 1 ? 3 : 1), 0),
            CritterKind.Owl => (new(9, frame == 1 ? 5 : 1), 2),
            _ => (new(11, frame == 1 ? 5 : 4), 0),
        };

    // Cats, 16 x 14. Frames: 0 sits, 1 sits and licks a paw, 2 and 3 walk, 4 sleeps curled up, 5 arches its back.
    private static PixelCanvas Cat(int variant, int frame)
    {
        PixelCanvas c = new(16, 14);
        Color coat = CatCoat(variant);
        Color belly = coat.Highlighted(0.2f);
        if (frame <= 1)
        {
            c.Ellipse(3, 5, 8, 9, coat);
            c.Ellipse(8, 0, 7, 6, coat);
            c.Set(8, 0, coat.Shadowed(0.2f));
            c.Set(14, 0, coat.Shadowed(0.2f));
            c.Rect(5, 9, 4, 5, belly);
            c.Rect(9, 11, 2, 3, coat.Shadowed(0.1f));
            c.Line(3, 12, frame == 0 ? 0 : 1, frame == 0 ? 10 : 5, coat.Shadowed(0.1f), 2);
            c.Set(12, 3, StreetPalette.Hex(0xd8e060));
            c.Set(10, 3, StreetPalette.Hex(0xd8e060));
            c.Set(11, 4, StreetPalette.Hex(0xd88080));
            if (frame == 1)
            {
                c.Rect(10, 6, 2, 3, coat.Highlighted(0.1f));
                c.Set(11, 5, belly);
            }
        }
        else if (frame <= 3)
        {
            // The legs pass close in pairs and then stretch apart; four evenly spaced legs would read as a comb.
            int step = frame == 2 ? 1 : -2;
            c.Ellipse(2, 4, 10, 5, coat);
            c.Ellipse(11, 2, 5, 5, coat);
            c.Set(11, 2, coat.Shadowed(0.2f));
            c.Set(15, 2, coat.Shadowed(0.2f));
            c.Rect(4, 8, 1, 4, coat.Shadowed(0.15f));
            c.Rect(4 + step, 9, 1, 4, coat);
            c.Rect(10, 8, 1, 4, coat.Shadowed(0.15f));
            c.Rect(10 - step, 9, 1, 4, coat);
            c.Line(2, 5, 0, 1, coat.Shadowed(0.1f), 1);
            c.Set(14, 3, StreetPalette.Hex(0xd8e060));
        }
        else if (frame == 5)
        {
            // Back up high, head low, tail straight up and stiff legs.
            c.Ellipse(3, 2, 9, 7, coat);
            c.Rect(5, 0, 1, 2, coat.Highlighted(0.15f));
            c.Rect(7, 0, 1, 2, coat.Highlighted(0.15f));
            c.Rect(9, 0, 1, 2, coat.Highlighted(0.15f));
            c.Ellipse(10, 5, 6, 5, coat);
            c.Set(10, 4, coat.Shadowed(0.2f));
            c.Set(15, 4, coat.Shadowed(0.2f));
            c.Rect(3, 7, 2, 7, coat.Shadowed(0.15f));
            c.Rect(10, 8, 2, 6, coat);
            c.Rect(0, 0, 2, 7, coat.Shadowed(0.1f));
            c.Rect(1, 5, 3, 2, coat);
            c.Set(14, 6, StreetPalette.Hex(0xd8e060));
            c.Set(12, 6, StreetPalette.Hex(0xd8e060));
            c.Set(15, 8, StreetPalette.Hex(0xd88080));
        }
        else
        {
            c.Ellipse(1, 6, 13, 7, coat);
            c.Ellipse(9, 7, 6, 5, coat.Shadowed(0.06f));
            c.Set(10, 7, coat.Shadowed(0.25f));
            c.Set(14, 7, coat.Shadowed(0.25f));
            c.Line(2, 12, 11, 12, coat.Shadowed(0.2f));
            c.Set(12, 9, StreetPalette.Hex(0x2a2220));
        }

        CatPattern(c, variant);
        return c;
    }

    private static Color CatCoat(int variant)
        => variant switch
        {
            1 => StreetPalette.Hex(0x2a2830),
            2 => StreetPalette.Hex(0xe6e2da),
            3 => StreetPalette.Hex(0xd88a3a),
            4 => StreetPalette.Hex(0xece6dc),
            5 => StreetPalette.Hex(0x7a808c),
            _ => StreetPalette.Hex(0x8a7a62),
        };

    // Coat markings painted over the silhouette: tabby stripes, calico patches, a ginger tabby's soft stripes and white socks on the grey cat.
    private static void CatPattern(PixelCanvas c, int variant)
    {
        for (int y = 0; y < c.Height; y++)
        {
            for (int x = 0; x < c.Width; x++)
            {
                Color pixel = c.Get(x, y);
                if (pixel.A < 0.5f)
                {
                    continue;
                }

                switch (variant)
                {
                    case 0 when (x + (y * 2)) % 4 == 0:
                        c.Put(x, y, pixel.Shadowed(0.35f));
                        break;
                    case 3 when (x + (y * 2)) % 5 == 0:
                        c.Put(x, y, pixel.Shadowed(0.18f));
                        break;
                    case 4 when (((x / 3) * 7) + ((y / 3) * 5)) % 4 == 0:
                        c.Put(x, y, StreetPalette.Hex(0xd88a3a));
                        break;
                    case 4 when (((x / 3) * 3) + ((y / 3) * 11)) % 7 == 1:
                        c.Put(x, y, StreetPalette.Hex(0x2a2830));
                        break;
                    case 5 when y >= c.Height - 3 && pixel.A > 0.5f:
                        c.Put(x, y, StreetPalette.Hex(0xe0dcd4));
                        break;
                }
            }
        }
    }

    // Squirrels, 14 x 12. Frames: 0 sits upright, 1 sits and nibbles, 2 and 3 run.
    private static PixelCanvas Squirrel(int variant, int frame)
    {
        PixelCanvas c = new(14, 12);
        Color fur = variant == 1 ? StreetPalette.Hex(0xa85a30) : StreetPalette.Hex(0x8a8c94);
        Color belly = variant == 1 ? StreetPalette.Hex(0xe0c8a0) : StreetPalette.Hex(0xd8d4cc);
        if (frame <= 1)
        {
            c.Ellipse(0, 0, 5, 11, fur.Shadowed(0.08f));
            c.Ellipse(3, 5, 6, 7, fur);
            c.Ellipse(7, 2, 5, 5, fur);
            c.Rect(5, 8, 3, 4, belly);
            c.Set(7, 2, fur.Shadowed(0.25f));
            c.Set(10, 1, fur.Shadowed(0.25f));
            c.Set(11, 4, StreetPalette.Hex(0x1a1414));
            c.Set(12, 5, StreetPalette.Hex(0x2a1e1e));
            if (frame == 1)
            {
                c.Rect(9, 7, 2, 2, StreetPalette.Hex(0x7a5a3a));
            }
        }
        else
        {
            int swing = frame == 2 ? 1 : -1;
            c.Ellipse(0, 1, 5, 7, fur.Shadowed(0.08f));
            c.Ellipse(3, 5, 8, 4, fur);
            c.Ellipse(9, 3, 5, 4, fur);
            c.Set(9, 3, fur.Shadowed(0.25f));
            c.Rect(4 - swing, 9, 1, 3, fur.Shadowed(0.2f));
            c.Rect(9 + swing, 9, 1, 3, fur.Shadowed(0.2f));
            c.Set(12, 4, StreetPalette.Hex(0x1a1414));
        }

        return c;
    }

    // Frogs, 9 x 6. Frames: 0 sits, 1 sits with the throat swollen, 2 leaps.
    private static PixelCanvas Frog(int variant, int frame)
    {
        PixelCanvas c = new(9, 6);
        Color skin = variant == 1 ? StreetPalette.Hex(0x7a6a3a) : StreetPalette.Hex(0x4a9a44);
        if (frame == 2)
        {
            c.Ellipse(1, 1, 7, 3, skin);
            c.Line(0, 5, 3, 3, skin.Shadowed(0.2f));
            c.Line(6, 3, 8, 1, skin.Shadowed(0.1f));
            c.Set(7, 1, StreetPalette.Hex(0xe8e0a0));
        }
        else
        {
            c.Ellipse(1, 2, 7, 4, skin);
            c.Rect(5, 1, 2, 2, skin.Highlighted(0.1f));
            c.Set(6, 1, StreetPalette.Hex(0xe8e0a0));
            c.Rect(2, 3, 3, 2, skin.Highlighted(0.18f));
            if (frame == 1)
            {
                c.Ellipse(6, 3, 3, 3, skin.Highlighted(0.3f));
            }
        }

        return c;
    }

    // Raccoons, 18 x 12. Frames: 0 stands, 1 sniffs low, 2 and 3 walk. A pale face with a dark bandit mask and ringed tail make it read at a glance.
    private static PixelCanvas Raccoon(int variant, int frame)
    {
        PixelCanvas c = new(18, 12);
        Color fur = variant == 1 ? StreetPalette.Hex(0x6a645c) : StreetPalette.Hex(0x7c7e88);
        Color dark = StreetPalette.Hex(0x26242a);
        Color face = StreetPalette.Hex(0xc4c4c8);
        int headY = frame == 1 ? 4 : 1;
        c.Ellipse(3, 2, 10, 6, fur);
        c.Ellipse(4, 3, 7, 3, fur.Highlighted(0.12f));
        c.Ellipse(12, headY, 6, 5, face);
        c.Set(12, headY - 1, dark);
        c.Set(13, headY - 1, fur);
        c.Set(16, headY - 1, dark);
        c.Set(15, headY - 1, fur);
        c.Rect(12, headY + 1, 5, 2, dark);
        c.Set(14, headY + 1, StreetPalette.Hex(0xf0f0d0));
        c.Set(16, headY + 1, StreetPalette.Hex(0xf0f0d0));
        c.Set(17, headY + 3, dark);
        for (int i = 0; i < 5; i++)
        {
            c.Rect(i, 3 + (i / 3), 1, 4, i % 2 == 0 ? fur.Shadowed(0.1f) : dark);
        }

        int swing = frame == 2 ? 1 : frame == 3 ? -1 : 0;
        c.Rect(5 - swing, 7, 2, 5, dark);
        c.Rect(8 + swing, 7, 2, 5, fur.Shadowed(0.3f));
        c.Rect(10 + swing, 7, 2, 5, dark);
        c.Rect(13 - swing, 7, 2, 5, fur.Shadowed(0.3f));
        return c;
    }
}
