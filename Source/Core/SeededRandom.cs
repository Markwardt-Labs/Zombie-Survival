namespace Markwardt.ZombieSurvival;

/// <summary>A small deterministic random generator that gives the same sequence on every machine.</summary>
public sealed class SeededRandom
{
    private ulong state;

    public SeededRandom(int seed)
        => state = (ulong)(uint)seed * 0x9E3779B97F4A7C15UL + 0x1234567UL;

    /// <summary>Creates a generator from a seed combined with extra values, so each use gets its own stream.</summary>
    public static SeededRandom From(int seed, params int[] parts)
    {
        ulong mix = (ulong)(uint)seed;
        foreach (int part in parts)
        {
            mix = (mix ^ (ulong)(uint)part) * 0x100000001B3UL;
            mix ^= mix >> 29;
        }

        return new SeededRandom((int)(mix ^ (mix >> 32)));
    }

    /// <summary>Returns the next 64 random bits.</summary>
    public ulong NextBits()
    {
        state += 0x9E3779B97F4A7C15UL;
        ulong z = state;
        z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL;
        z = (z ^ (z >> 27)) * 0x94D049BB133111EBUL;
        return z ^ (z >> 31);
    }

    /// <summary>Returns a value in [0, 1).</summary>
    public float Float()
        => (NextBits() >> 40) / (float)(1UL << 24);

    /// <summary>Returns an integer in [min, max).</summary>
    public int Int(int min, int max)
        => max <= min ? min : min + (int)(NextBits() % (ulong)(max - min));

    /// <summary>Returns a float in [min, max).</summary>
    public float Range(float min, float max)
        => min + ((max - min) * Float());

    /// <summary>Returns true with the given probability.</summary>
    public bool Chance(float probability)
        => Float() < probability;

    /// <summary>Picks one element.</summary>
    public T Pick<T>(IReadOnlyList<T> items)
        => items[Int(0, items.Count)];

    /// <summary>Picks an index by weights.</summary>
    public int Weighted(IReadOnlyList<float> weights)
    {
        float total = weights.Sum();
        float roll = Float() * total;
        for (int i = 0; i < weights.Count; i++)
        {
            roll -= weights[i];
            if (roll < 0f)
            {
                return i;
            }
        }

        return weights.Count - 1;
    }

    /// <summary>Shuffles a list in place.</summary>
    public void Shuffle<T>(IList<T> items)
    {
        for (int i = items.Count - 1; i > 0; i--)
        {
            int j = Int(0, i + 1);
            (items[i], items[j]) = (items[j], items[i]);
        }
    }
}
