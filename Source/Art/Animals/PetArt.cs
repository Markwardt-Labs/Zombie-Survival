namespace Markwardt.ZombieSurvival;

/// <summary>The textures of one look of one pet species for every clip, all facing right (the pet flips to face left).</summary>
/// <param name="Clips">The frames of each <see cref="PetClip"/>.</param>
public sealed record PetFrames(IReadOnlyDictionary<PetClip, Texture2D[]> Clips)
{
    /// <summary>Returns the frames of a clip.</summary>
    public Texture2D[] Of(PetClip clip)
        => Clips[clip];
}

/// <summary>
/// The painted frames of the pets (<see cref="PetSpecies"/>). Cats and pigeons reuse the street animals of <see cref="CritterArt"/>; every other species is painted here with a few shared painters (four legged animals, birds and the turtle) and a palette per look. Painting is plain CPU work cached per key behind a
/// <see cref="Lazy{T}"/>, so a worker can start it (<see cref="Prepare"/>) and the texture is only made, on the main thread, when a pet is shown. A look has at most <see cref="Clips"/> clips of two to four frames and there are fewer than fifty looks in all, so the caches stay small. Every sprite stands on its bottom row.
/// </summary>
public static partial class PetArt
{
    /// <summary>The clips that are painted, in order.</summary>
    public static readonly IReadOnlyList<PetClip> Clips = [PetClip.Idle, PetClip.Walk, PetClip.Rest, PetClip.Nap, PetClip.Flutter];

    private static readonly ConcurrentDictionary<string, Lazy<Image>> images = [];

    private static readonly Dictionary<string, Texture2D> textures = [];

    private static readonly Dictionary<(PetSpecies, int), PetFrames> sets = [];

    private static readonly Color outline = StreetPalette.Hex(0x16121a);

    /// <summary>Returns the number of frames a clip of a species has: 2 for standing, resting, sleeping and fluttering, 4 for walking.</summary>
    public static int FrameCount(PetSpecies species, PetClip clip)
        => clip == PetClip.Walk ? 4 : 2;

    /// <summary>Returns the key of a frame.</summary>
    public static string Key(PetSpecies species, int variant, PetClip clip, int frame)
        => $"pet:{species}:{variant}:{clip}:{frame}";

    /// <summary>Starts painting every frame of a look in the background. Safe on any thread.</summary>
    public static void Prepare(PetSpecies species, int variant)
    {
        foreach (PetClip clip in Clips)
        {
            for (int frame = 0; frame < FrameCount(species, clip); frame++)
            {
                string key = Key(species, variant, clip, frame);
                WorkerPool.Art.Run(() => Painted(key).Value);
            }
        }
    }

    /// <summary>Returns the image of a key, painting it on the spot unless a background job has it.</summary>
    public static Image ImageOf(string key)
        => Painted(key).Value;

    /// <summary>Returns the image of a frame.</summary>
    public static Image ImageOf(PetSpecies species, int variant, PetClip clip, int frame)
        => Painted(Key(species, variant, clip, frame)).Value;

    /// <summary>Returns the textures of a look, made on the main thread on first use.</summary>
    public static PetFrames Frames(PetSpecies species, int variant)
    {
        int look = Math.Clamp(variant, 0, PetCatalog.Variants(species) - 1);
        if (!sets.TryGetValue((species, look), out PetFrames? set))
        {
            Dictionary<PetClip, Texture2D[]> clips = [];
            foreach (PetClip clip in Clips)
            {
                clips[clip] = Enumerable.Range(0, FrameCount(species, clip)).Select(f => Texture(Key(species, look, clip, f))).ToArray();
            }

            set = new PetFrames(clips);
            sets[(species, look)] = set;
        }

        return set;
    }

    /// <summary>Returns the picture a pet shows in the journal and on menus: its first idle frame.</summary>
    public static Texture2D Portrait(PetSpecies species, int variant)
        => Frames(species, variant).Of(PetClip.Idle)[0];

    private static Texture2D Texture(string key)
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
        PetSpecies species = Enum.Parse<PetSpecies>(parts[1]);
        int variant = int.Parse(parts[2], System.Globalization.CultureInfo.InvariantCulture);
        PetClip clip = Enum.Parse<PetClip>(parts[3]);
        int frame = int.Parse(parts[4], System.Globalization.CultureInfo.InvariantCulture);
        if (species is PetSpecies.Cat or PetSpecies.Pigeon)
        {
            return Reuse(species, variant, clip, frame);
        }

        PixelCanvas canvas = species switch
        {
            PetSpecies.Turtle => Turtle(variant, clip, frame),
            PetSpecies.Sparrow or PetSpecies.Canary or PetSpecies.Parrot or PetSpecies.Crow or PetSpecies.Chicken or PetSpecies.Duckling => Bird(BirdLookOf(species, variant), clip, frame),
            _ => Quad(QuadLookOf(species, variant), clip, frame),
        };
        canvas.Outline(outline);
        return canvas.Image;
    }

    // Cats and pigeons are the street animals: a cat sits (0), licks a paw (1), walks (2, 3) and sleeps (4); a pigeon stands (0), pecks (1), walks (2) and flies (3, 4).
    private static Image Reuse(PetSpecies species, int variant, PetClip clip, int frame)
    {
        CritterKind kind = species == PetSpecies.Cat ? CritterKind.Cat : CritterKind.Pigeon;
        int[] map = (species, clip) switch
        {
            (PetSpecies.Cat, PetClip.Idle) => [0, 1],
            (PetSpecies.Cat, PetClip.Walk) => [2, 3, 2, 3],
            (PetSpecies.Cat, PetClip.Rest) => [1, 0],
            (PetSpecies.Cat, PetClip.Nap) => [4, 4],
            (PetSpecies.Cat, _) => [2, 3],
            (_, PetClip.Idle) => [0, 1],
            (_, PetClip.Walk) => [2, 0, 2, 0],
            (_, PetClip.Rest) => [1, 0],
            (_, PetClip.Nap) => [0, 0],
            _ => [3, 4],
        };
        return Grounded(CritterArt.ImageOf(CritterArt.Key(kind, variant, map[frame])));
    }

    // A frame of the street animals may hover a few rows above the bottom, as a pigeon in flight does; a pet stands on its bottom row, so the picture is moved down onto it.
    private static Image Grounded(Image source)
    {
        int gap = source.GetHeight();
        for (int y = source.GetHeight() - 1; y >= 0 && gap == source.GetHeight(); y--)
        {
            for (int x = 0; x < source.GetWidth(); x++)
            {
                if (source.GetPixel(x, y).A >= 0.5f)
                {
                    gap = source.GetHeight() - 1 - y;
                    break;
                }
            }
        }

        if (gap == 0 || gap >= source.GetHeight())
        {
            return source;
        }

        Image shifted = Image.CreateEmpty(source.GetWidth(), source.GetHeight(), false, Image.Format.Rgba8);
        shifted.BlitRect(source, new Rect2I(0, 0, source.GetWidth(), source.GetHeight() - gap), new Vector2I(0, gap));
        return shifted;
    }
}
