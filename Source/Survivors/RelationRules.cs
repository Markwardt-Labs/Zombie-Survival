namespace Markwardt.ZombieSurvival;

/// <summary>How two survivors of the base feel about each other.</summary>
public enum Bond : byte
{
    /// <summary>Neither likes nor dislikes the other.</summary>
    None = 0,

    /// <summary>They enjoy each other's company.</summary>
    Friends = 1,

    /// <summary>They get on each other's nerves.</summary>
    Rivals = 2,
}

/// <summary>The pure rules of who likes whom at the base: a bond is rolled from the seed and the two ids, so every machine agrees and nothing is saved. A bond shapes what the pair chat about, how they sound, how a day lifts or lowers their mood and, for the rivals, an occasional fight.</summary>
public static class RelationRules
{
    /// <summary>The share of pairs that are friends before temperament is counted.</summary>
    public static readonly float FriendChance = 0.12f;

    /// <summary>The share of pairs that are rivals before temperament is counted.</summary>
    public static readonly float RivalChance = 0.08f;

    /// <summary>Returns the bond between two survivors from the seed, their ids and their temperaments. The pair is the same in either order.</summary>
    public static Bond Between(int seed, int a, Temperament ta, int b, Temperament tb)
    {
        if (a == b)
        {
            return Bond.None;
        }

        (int low, int high) = a < b ? (a, b) : (b, a);
        float roll = SeededRandom.From(seed, 8201, low, high).Float();
        bool social = ta == Temperament.Social && tb == Temperament.Social;
        bool lonerPair = ta == Temperament.Loner || tb == Temperament.Loner;
        bool mismatch = (ta == Temperament.Social && tb == Temperament.Loner) || (ta == Temperament.Loner && tb == Temperament.Social);
        float friends = FriendChance + (social ? 0.1f : 0f) - (lonerPair ? 0.06f : 0f);
        float rivals = RivalChance + (mismatch ? 0.07f : 0f);
        return roll < friends ? Bond.Friends : roll >= 1f - rivals ? Bond.Rivals : Bond.None;
    }

    /// <summary>Returns every pair with a bond, each once with the lower id first, in id order.</summary>
    public static IReadOnlyList<(int A, int B, Bond Bond)> Pairs(int seed, IReadOnlyList<(int Id, Temperament Temperament)> members)
    {
        List<(int A, int B, Bond Bond)> pairs = [];
        List<(int Id, Temperament Temperament)> ordered = [.. members.OrderBy(m => m.Id)];
        for (int i = 0; i < ordered.Count; i++)
        {
            for (int j = i + 1; j < ordered.Count; j++)
            {
                Bond bond = Between(seed, ordered[i].Id, ordered[i].Temperament, ordered[j].Id, ordered[j].Temperament);
                if (bond != Bond.None)
                {
                    pairs.Add((ordered[i].Id, ordered[j].Id, bond));
                }
            }
        }

        return pairs;
    }

    /// <summary>Returns what a survivor does in their idle hours with the bonds they have: a friend at the base draws them into talk, and a rival with no friend keeps to themselves.</summary>
    public static RoutineActivity Shape(RoutineActivity activity, bool hasFriend, bool hasRival)
    {
        if (activity is not (RoutineActivity.Chatting or RoutineActivity.Resting))
        {
            return activity;
        }

        return hasFriend ? RoutineActivity.Chatting : hasRival && activity == RoutineActivity.Chatting ? RoutineActivity.Resting : activity;
    }

    /// <summary>Returns the day a pair of friends marry, from the seed: somewhere between the twelfth and the fifty-second day. The wedding only happens if both are at the base that day.</summary>
    public static int WeddingDay(int seed, int a, int b)
    {
        (int low, int high) = a < b ? (a, b) : (b, a);
        return 12 + SeededRandom.From(seed, 8202, low, high).Int(0, 41);
    }
}
