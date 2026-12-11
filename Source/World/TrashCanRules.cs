namespace Markwardt.ZombieSurvival;

/// <summary>The pure rules of the trash cans of the streets: one that is not burning can be tipped out once for what is in it, which leaves it lying in its rubbish and rings out loud enough for the dead near to come. Everything follows from the prop the city already has, so nothing new is generated.</summary>
public static class TrashCanRules
{
    /// <summary>The prop id of a street trash can.</summary>
    public static readonly string PropId = "trash_can";

    /// <summary>The prompt to tip a can out.</summary>
    public static readonly string Prompt = "E  Tip out the trash can";

    /// <summary>The seconds of work it takes, before difficulty and skill.</summary>
    public static readonly float Seconds = 1.2f;

    /// <summary>The sound everyone near hears when a can goes over.</summary>
    public static readonly string Sound = "clatter";

    /// <summary>How far the dead hear a can that was knocked over.</summary>
    public static readonly float Noise = 150f;

    /// <summary>The share of <see cref="Noise"/> left when it is lowered by somebody who crouches.</summary>
    public static readonly float QuietShare = 0.35f;

    /// <summary>How long the dead drawn by the noise keep coming to it.</summary>
    public static readonly float LureSeconds = 4f;

    private static readonly float burningShare = 0.4f;

    private static readonly float emptyShare = 0.35f;

    private static readonly float secondShare = 0.15f;

    private static readonly (string Id, float Weight)[] contents =
    [
        ("scrap", 3f), ("cloth", 2.5f), ("bottle", 2.5f), ("bar", 1f), ("beans", 0.7f), ("nails", 0.8f), ("wire", 0.6f), ("tape", 0.5f), ("battery", 0.4f), ("soda", 0.6f),
    ];

    /// <summary>Gets the ids of everything a can may hold.</summary>
    public static IEnumerable<string> Contents => contents.Select(c => c.Id);

    /// <summary>Returns whether somebody set a fire in the can with this seed.</summary>
    public static bool Burns(int seed)
        => SeededRandom.From(seed, 77).Chance(burningShare);

    /// <summary>Returns whether a street prop is a can that can be tipped out: nobody reaches into a burning one.</summary>
    public static bool CanTip(StreetProp prop)
        => prop.Id == PropId && !Burns(prop.Seed);

    /// <summary>Returns which way the can with this seed goes over: true with its mouth to the right.</summary>
    public static bool FallsRight(int seed)
        => SeededRandom.From(seed, 78).Chance(0.5f);

    /// <summary>Returns how far the clatter carries.</summary>
    public static float NoiseOf(bool crouched)
        => crouched ? Noise * QuietShare : Noise;

    /// <summary>Returns the key of a can in the set of tipped ones.</summary>
    public static string Key(int zone, int prop)
        => $"{zone}:{prop}";

    /// <summary>Rolls what falls out of a can: often nothing worth keeping, now and then two things.</summary>
    public static List<(string Id, int Count)> Loot(SeededRandom random)
    {
        List<(string Id, int Count)> found = [];
        float roll = random.Float();
        if (roll < emptyShare)
        {
            return found;
        }

        int things = roll > 1f - secondShare ? 2 : 1;
        List<float> weights = contents.Select(c => c.Weight).ToList();
        for (int i = 0; i < things; i++)
        {
            string id = contents[random.Weighted(weights)].Id;
            int at = found.FindIndex(f => f.Id == id);
            if (at >= 0)
            {
                found[at] = (id, found[at].Count + 1);
            }
            else
            {
                found.Add((id, 1));
            }
        }

        return found;
    }
}
