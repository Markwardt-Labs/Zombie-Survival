namespace Markwardt.ZombieSurvival;

/// <summary>The pure, seeded plan of what keeps the manor fence from being one segment copied: which dressing each segment wears and where stone pillars stand between them and down the sides of the yard. Only paint, so every peer sees the same fence.</summary>
public static class ManorFencePlan
{
    /// <summary>The number of dressings of a segment, with 0 the sound one.</summary>
    public static readonly int Variants = 6;

    /// <summary>The number of dressings of a pillar, with 0 the sound one.</summary>
    public static readonly int PostLooks = 4;

    /// <summary>The number of dressings of a piece of a side run, with 0 the sound one.</summary>
    public static readonly int SideVariants = 4;

    /// <summary>The depth of ground one piece of a side run covers.</summary>
    public static readonly int SideStep = 28;

    /// <summary>Returns the dressing of each segment of a stretch of front fence: about half are sound and two dressed ones beside each other never match.</summary>
    public static IReadOnlyList<int> Segments(int seed, int count)
        => Dressings(SeededRandom.From(seed, 9813), count, Variants, 0.5f);

    /// <summary>Returns the dressing of each piece of a side run, mostly sound.</summary>
    public static IReadOnlyList<int> Pieces(int seed, int count)
        => Dressings(SeededRandom.From(seed, 9814), count, SideVariants, 0.62f);

    /// <summary>Returns the segment boundaries of a stretch of front fence that carry a pillar, counted from its first segment: one every five to seven, never at either end.</summary>
    public static IReadOnlyList<int> Posts(int seed, int count)
    {
        SeededRandom random = SeededRandom.From(seed, 9815);
        List<int> posts = [];
        for (int at = random.Int(4, 7); at <= count - 3; at += random.Int(5, 8))
        {
            posts.Add(at);
        }

        return posts;
    }

    /// <summary>Returns the foot y of the pillars down one side of the yard, from the first by the house to short of the corner.</summary>
    public static IReadOnlyList<float> SidePosts(int seed, float from, float to)
    {
        SeededRandom random = SeededRandom.From(seed, 9816);
        List<float> posts = [];
        for (float y = from; y < to - 80f; y += MathF.Floor(random.Range(108f, 140f)))
        {
            posts.Add(y);
        }

        return posts;
    }

    /// <summary>Returns the dressing of a pillar from its place, mostly sound.</summary>
    public static int PostLook(int seed, int index)
    {
        SeededRandom random = SeededRandom.From(seed, 9817, index);
        return random.Chance(0.55f) ? 0 : random.Int(1, PostLooks);
    }

    private static List<int> Dressings(SeededRandom random, int count, int variants, float sound)
    {
        List<int> looks = [];
        int last = 0;
        for (int i = 0; i < count; i++)
        {
            int look = random.Chance(sound) ? 0 : random.Int(1, variants);
            if (look != 0 && look == last)
            {
                look = 0;
            }

            looks.Add(look);
            last = look;
        }

        return looks;
    }
}
