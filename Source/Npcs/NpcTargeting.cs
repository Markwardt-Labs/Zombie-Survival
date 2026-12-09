namespace Markwardt.ZombieSurvival;

/// <summary>Picks which human a zombie goes after, so a pack that notices a player and the people around them splits up instead of all taking the nearest.</summary>
public static class NpcTargeting
{
    /// <summary>The key that means nobody.</summary>
    public static readonly int None = -1;

    /// <summary>How much farther than the nearest a human may be and still share the pack, and how many take part.</summary>
    public static readonly float WindowDistance = 170f;

    public static readonly int WindowCount = 6;

    /// <summary>The least and most seconds before a zombie looks around again.</summary>
    public static readonly float RetargetMin = 0.5f;

    public static readonly float RetargetMax = 1f;

    /// <summary>The share of the distance a player seems to be at, so a loud or close player is chosen a little more often.</summary>
    public static readonly float PlayerBias = 0.9f;

    /// <summary>One active horde zombie in about this many passes the players by for a person it can see who is not one.</summary>
    public static readonly int PassShare = 3;

    /// <summary>How far along the zone such a zombie sees a person to go after: about what is on screen around it.</summary>
    public static readonly float SightDistance = 420f;

    // Not the key of any human, so this draw of a zombie says nothing about whom it picks.
    private static readonly int passKey = -7;

    /// <summary>Returns whether a zombie, while it hunts with a horde, would rather go after people who are not players. It never changes for a zombie.</summary>
    public static bool PassesPlayersBy(int zombie)
        => Mix(zombie, passKey) % (uint)PassShare == 0;

    /// <summary>Returns a number from the zombie and a human that never changes, which orders the humans differently for each zombie.</summary>
    public static uint Mix(int zombie, int key)
    {
        uint h = ((uint)zombie * 2654435761u) ^ ((uint)key * 2246822519u);
        h ^= h >> 15;
        h *= 2246822519u;
        h ^= h >> 13;
        h *= 3266489917u;
        h ^= h >> 16;
        return h;
    }

    /// <summary>Returns the seconds until a zombie picks again, from its id and how many times it has.</summary>
    public static float RetargetDelay(int zombie, int round)
        => RetargetMin + ((RetargetMax - RetargetMin) * (Mix(zombie, round) % 1000u / 1000f));

    /// <summary>Returns the key of the human a zombie goes after, or <see cref="None"/> without candidates. One it can already hit is kept (or the nearest of those, a player first); otherwise one it already chose stays chosen while it is still among the nearest; otherwise the zombie takes the one the fewest others go after, with its own order breaking ties.</summary>
    public static int Pick(int zombie, int current, IReadOnlyList<TargetCandidate> candidates)
    {
        if (candidates.Count == 0)
        {
            return None;
        }

        float nearest = float.MaxValue;
        int reach = None;
        float reachDistance = float.MaxValue;
        bool currentInReach = false;
        foreach (TargetCandidate candidate in candidates)
        {
            nearest = Math.Min(nearest, candidate.Distance);
            if (candidate.InReach)
            {
                currentInReach |= candidate.Key == current;
                if (candidate.Distance < reachDistance)
                {
                    reachDistance = candidate.Distance;
                    reach = candidate.Key;
                }
            }
        }

        if (currentInReach)
        {
            return current;
        }

        if (reach != None)
        {
            return reach;
        }

        int best = None;
        long bestScore = long.MaxValue;
        int taken = 0;
        foreach (TargetCandidate candidate in candidates.OrderBy(c => c.Distance).ThenBy(c => c.Key))
        {
            if (candidate.Distance > nearest + WindowDistance || taken >= WindowCount)
            {
                break;
            }

            taken++;
            if (candidate.Key == current)
            {
                return current;
            }

            long score = ((long)candidate.Hunters << 32) | Mix(zombie, candidate.Key);
            if (score < bestScore)
            {
                bestScore = score;
                best = candidate.Key;
            }
        }

        return best;
    }
}
