namespace Markwardt.ZombieSurvival;

/// <summary>The painted frames of one wild dog, all facing right and sharing the foot point of <see cref="DogArt"/>.</summary>
public sealed record FeralFrames
{
    /// <summary>Gets the resting frames.</summary>
    public required Texture2D[] Lie { get; init; }

    /// <summary>Gets the standing frames.</summary>
    public required Texture2D[] Stand { get; init; }

    /// <summary>Gets the roaming frames, nose low.</summary>
    public required Texture2D[] Prowl { get; init; }

    /// <summary>Gets the warning frames: head low, hackles up, teeth bared.</summary>
    public required Texture2D[] Growl { get; init; }

    /// <summary>Gets the gallop.</summary>
    public required Texture2D[] Run { get; init; }

    /// <summary>Gets the snap.</summary>
    public required Texture2D[] Bite { get; init; }

    /// <summary>Gets the reel from a blow.</summary>
    public required Texture2D[] Hurt { get; init; }

    /// <summary>Gets the dead body in its blood.</summary>
    public required Texture2D[] Dead { get; init; }

    /// <summary>Gets the frames of eating off the ground.</summary>
    public required Texture2D[] Eat { get; init; }

    /// <summary>Gets the heaving of a dog caught in a trap.</summary>
    public required Texture2D[] Held { get; init; }

    /// <summary>Returns the frames that show a state.</summary>
    public Texture2D[] Of(FeralState state)
        => state switch
        {
            FeralState.Lie => Lie,
            FeralState.Prowl => Prowl,
            FeralState.Growl => Growl,
            FeralState.Run or FeralState.Flee => Run,
            FeralState.Bite => Bite,
            FeralState.Hurt => Hurt,
            FeralState.Dead => Dead,
            FeralState.Eat => Eat,
            FeralState.Held => Held,
            _ => Stand,
        };
}

/// <summary>Paints the wild dogs: the dog builds and breeds of the friendly dogs gone to the bad, muddy, thin, scarred and mangy, with their own postures.</summary>
public static class FeralArt
{
    private static readonly Dictionary<(DogBreed, int, int, bool), FeralFrames> cache = [];

    /// <summary>Returns the frames of a wild dog, painted the first time.</summary>
    public static FeralFrames Frames(FeralDog dog)
    {
        (DogBreed, int, int, bool) key = (dog.Breed, dog.Coat, dog.Trait, dog.Alpha);
        if (!cache.TryGetValue(key, out FeralFrames? frames))
        {
            frames = Build(dog);
            cache[key] = frames;
        }

        return frames;
    }

    /// <summary>Paints one frame of a wild dog in a state.</summary>
    public static PixelCanvas Paint(FeralDog dog, FeralState state, int frame)
    {
        DogPose[] poses = Poses(state);
        DogPose pose = poses[frame % poses.Length];
        PixelCanvas c = DogArt.Paint(dog.Breed, pose, dog.Coat, dog.Trait);
        Ruin(c, dog);
        if (dog.Alpha)
        {
            Mane(c);
        }

        if (state == FeralState.Dead)
        {
            PixelCanvas laid = new(DogArt.Width, DogArt.Height);
            laid.Ellipse(8, DogArt.FeetY - 3, 30, 5, StreetPalette.Hex(0x4a1216));
            laid.Ellipse(24, DogArt.FeetY - 2, 16, 3, StreetPalette.Hex(0x6a1a1e));
            laid.Blit(c, 0, 0);
            return laid;
        }

        return c;
    }

    /// <summary>Returns how many frames a state has.</summary>
    public static int Count(FeralState state)
        => Poses(state).Length;

    private static DogPose[] Poses(FeralState state)
        => state switch
        {
            FeralState.Lie => [new DogPose { Lie = true, Rest = 2, Tail = 0 }, new DogPose { Lie = true, Rest = 2, Tail = 0, Bob = 1 }],
            FeralState.Prowl =>
            [
                new DogPose { Walk = 0f, HeadUp = -5, Tail = 0, Gaunt = true },
                new DogPose { Walk = 0.25f, HeadUp = -6, Tail = 0, Bob = 1, Gaunt = true },
                new DogPose { Walk = 0.5f, HeadUp = -5, Tail = 0, Gaunt = true },
                new DogPose { Walk = 0.75f, HeadUp = -6, Tail = 0, Bob = 1, Gaunt = true },
            ],
            FeralState.Growl =>
            [
                new DogPose { HeadUp = -4, Mouth = true, Tail = 2, Bristle = 3, Gaunt = true, Lunge = 1 },
                new DogPose { HeadUp = -5, Mouth = true, Tail = 2, Bristle = 4, Gaunt = true, Lunge = 1, Bob = 1 },
            ],
            FeralState.Run or FeralState.Flee =>
            [
                new DogPose { Walk = 0f, Run = true, Tail = 1, Gaunt = true, HeadUp = -2 },
                new DogPose { Walk = 0.25f, Run = true, Tail = 1, Gaunt = true, HeadUp = -3, Bob = -1 },
                new DogPose { Walk = 0.5f, Run = true, Tail = 1, Gaunt = true, HeadUp = -2, Bob = -2 },
                new DogPose { Walk = 0.75f, Run = true, Tail = 1, Gaunt = true, HeadUp = -3, Bob = -1 },
            ],
            FeralState.Bite =>
            [
                new DogPose { Lunge = 3, Mouth = true, Walk = 0.25f, Bristle = 3, Gaunt = true, Tail = 2 },
                new DogPose { Lunge = 6, Mouth = false, Walk = 0.5f, Bristle = 3, Gaunt = true, Tail = 2, HeadUp = -2 },
            ],
            FeralState.Hurt => [new DogPose { HeadUp = 3, Mouth = true, Tail = 0, Lunge = -2, Bob = 1, Gaunt = true }],
            FeralState.Dead => [new DogPose { Lie = true, Rest = 0, Tail = 0 }],
            FeralState.Held =>
            [
                new DogPose { HeadUp = 4, Mouth = true, Tail = 0, Lunge = -3, Bob = 1, Gaunt = true },
                new DogPose { HeadUp = -6, Mouth = true, Tail = 0, Lunge = 2, Bristle = 3, Gaunt = true },
            ],
            FeralState.Eat =>
            [
                new DogPose { HeadUp = -10, Mouth = true, Tail = 1, Gaunt = true },
                new DogPose { HeadUp = -11, Mouth = false, Tail = 0, Gaunt = true },
            ],
            _ => [new DogPose { Tail = 0, Gaunt = true, HeadUp = -2 }, new DogPose { Tail = 0, Gaunt = true, HeadUp = -2, Bob = 1 }],
        };

    // Mud over the coat, bald patches of mange and old scars, in places that belong to the dog and not to the frame's pixels.
    private static void Ruin(PixelCanvas c, FeralDog dog)
    {
        Color mud = StreetPalette.Hex(0x4a3b2a);
        for (int y = 0; y < c.Height; y++)
        {
            for (int x = 0; x < c.Width; x++)
            {
                Color color = c.Get(x, y);
                if (color.A < 0.5f || color.IsEqualApprox(StreetPalette.OutlineWarm))
                {
                    continue;
                }

                // The legs and belly carry the most of the road.
                float dirt = y > 22 ? 0.42f : 0.2f;
                c.Put(x, y, color.Mixed(mud, dirt));
            }
        }

        for (int i = 0; i < (dog.Alpha ? 3 : 2); i++)
        {
            int x = 11 + (int)(FigureMath.Hash(dog.Id, i, 41) * 14f);
            int y = 15 + (int)(FigureMath.Hash(dog.Id, i, 42) * 5f);
            Spot(c, x, y, StreetPalette.Hex(0x8a6258));
            Spot(c, x + 1, y, StreetPalette.Hex(0x75503f));
            Spot(c, x, y + 1, StreetPalette.Hex(0x8a6258));
        }

        if (dog.Alpha || dog.Id % 3 == 1)
        {
            for (int i = 0; i < 4; i++)
            {
                Spot(c, 13 + i, 14 + (i / 2) + (dog.Id % 2), StreetPalette.Hex(0xd8b0a0));
            }
        }
    }

    // The leader's ruff: a grizzled hump of long fur over the neck and shoulders, rounder and far bigger than the thin hackles any growling dog raises, with a red collar left from its tame days. It follows the top of whatever the pose put in those columns.
    private static void Mane(PixelCanvas c)
    {
        Color fur = StreetPalette.Hex(0x2a201d);
        Color grey = StreetPalette.Hex(0xb4a89a);
        Color collar = StreetPalette.Hex(0xc4251c);
        Color lit = StreetPalette.Hex(0x4a3a32);
        int[] tall = [1, 2, 4, 4, 6, 5, 7, 6, 7, 5, 4, 2];
        for (int i = 0; i < tall.Length; i++)
        {
            int x = 16 + i;
            int top = 0;
            while (top < c.Height && c.Get(x, top).A < 0.5f)
            {
                top++;
            }

            if (top >= c.Height)
            {
                continue;
            }

            for (int y = top + 1; y < top + 5; y++)
            {
                Spot(c, x, y, fur);
            }

            int highest = Math.Max(1, top - tall[i]);
            for (int y = highest; y <= top; y++)
            {
                bool tip = y <= highest + 1 && i % 3 != 1;
                bool strand = ((x * 3) + y) % 5 == 0;
                c.Put(x, y, tip ? grey : strand ? lit : fur);
            }

            c.Put(x, highest - 1, StreetPalette.OutlineWarm);
        }

        int neck = 0;
        while (neck < c.Height && c.Get(28, neck).A < 0.5f)
        {
            neck++;
        }

        for (int i = 0; i < 6; i++)
        {
            Spot(c, 25 + (i / 2), neck + 6 + i, collar);
            Spot(c, 26 + (i / 2), neck + 6 + i, collar.Darkened(0.35f));
        }
    }

    // Marks only the dog itself, never the air or its outline.
    private static void Spot(PixelCanvas c, int x, int y, Color color)
    {
        if (x >= 0 && x < c.Width && y >= 0 && y < c.Height && c.Get(x, y) is { A: > 0.5f } under && !under.IsEqualApprox(StreetPalette.OutlineWarm))
        {
            c.Put(x, y, color);
        }
    }

    private static FeralFrames Build(FeralDog dog)
    {
        Texture2D[] Make(FeralState state)
            => Enumerable.Range(0, Count(state)).Select(i => (Texture2D)Paint(dog, state, i).ToTexture()).ToArray();

        return new FeralFrames
        {
            Lie = Make(FeralState.Lie),
            Stand = Make(FeralState.Stand),
            Prowl = Make(FeralState.Prowl),
            Growl = Make(FeralState.Growl),
            Run = Make(FeralState.Run),
            Bite = Make(FeralState.Bite),
            Hurt = Make(FeralState.Hurt),
            Dead = Make(FeralState.Dead),
            Eat = Make(FeralState.Eat),
            Held = Make(FeralState.Held),
        };
    }
}
