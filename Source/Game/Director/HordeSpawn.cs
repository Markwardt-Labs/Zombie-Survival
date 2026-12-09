namespace Markwardt.ZombieSurvival;

/// <summary>The pure rules of where and when the zombies of a horde are put down.</summary>
public static class HordeSpawn
{
    /// <summary>How far from a player, along the street, a zombie must be to be out of every camera: half the 640 px view plus a margin.</summary>
    public static readonly float OutOfView = 440f;

    /// <summary>The farthest from a player along the street that a horde zombie is put.</summary>
    public static readonly float MaxDistance = 900f;

    /// <summary>Splits a count among the places players are in, by how many players are in each: every place gets at least one when the count allows, and the shares add up to the count.</summary>
    public static int[] Split(int count, IReadOnlyList<int> weights)
    {
        int[] shares = new int[weights.Count];
        if (weights.Count == 0 || count <= 0)
        {
            return shares;
        }

        int total = Math.Max(1, weights.Sum());
        int given = 0;
        for (int i = 0; i < weights.Count; i++)
        {
            shares[i] = count * weights[i] / total;
            given += shares[i];
        }

        for (int i = 0; given < count; i = (i + 1) % weights.Count)
        {
            shares[i]++;
            given++;
        }

        if (count >= weights.Count)
        {
            for (int i = 0; i < shares.Length; i++)
            {
                if (shares[i] == 0)
                {
                    int donor = Array.IndexOf(shares, shares.Max());
                    shares[donor]--;
                    shares[i]++;
                }
            }
        }

        return shares;
    }

    /// <summary>Returns the side of the anchor a zombie comes from, minus one for the left and one for the right, or zero for a street end; the number is the order of the zombie in the horde.</summary>
    public static int Side(HordeArrival arrival, int order, SeededRandom random)
        => arrival switch
        {
            HordeArrival.Left => -1,
            HordeArrival.Right => 1,
            HordeArrival.Both => order % 2 == 0 ? -1 : 1,
            HordeArrival.Ends => 0,
            _ => random.Chance(0.5f) ? 1 : -1,
        };

    /// <summary>Returns how far from the anchor a zombie is put, along the street: out of view, spread by how tightly the horde comes together.</summary>
    public static float Distance(HordeCohesion cohesion, SeededRandom random)
        => cohesion switch
        {
            HordeCohesion.Tight => random.Range(OutOfView + 40f, OutOfView + 130f),
            HordeCohesion.Stream => random.Range(OutOfView + 40f, MaxDistance),
            _ => random.Range(OutOfView + 40f, OutOfView + 300f),
        };

    /// <summary>Returns the seconds after the start of the horde at which a zombie of a wave is put down: waves come a gap apart and the zombies of a wave trickle out two at a time every 0.28 seconds, as ever.</summary>
    public static float At(int wave, int inWave, float gap)
        => (wave * gap) + (inWave / 2 * 0.28f);

    /// <summary>Returns the wave each of the zombies is in, the first waves larger: a count over waves in order.</summary>
    public static int[] Waves(int count, int waves)
    {
        int[] result = new int[count];
        int w = Math.Max(1, waves);
        for (int i = 0; i < count; i++)
        {
            result[i] = Math.Min(w - 1, i * w / Math.Max(1, count));
        }

        return result;
    }

    /// <summary>Returns whether a point of a street is out of the view of every player in it, by x positions.</summary>
    public static bool IsOutOfView(float x, IEnumerable<float> playerXs)
        => playerXs.All(p => Math.Abs(p - x) >= OutOfView);
}
