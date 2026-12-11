namespace Markwardt.ZombieSurvival;

/// <summary>What spreads under a body on the ground.</summary>
public enum PoolKind
{
    /// <summary>Dark blood.</summary>
    Blood,

    /// <summary>The green seep of a rotting or swollen body.</summary>
    Ooze,

    /// <summary>The water out of a drowned one.</summary>
    Water,

    /// <summary>The soot under a charred one.</summary>
    Ash,
}

/// <summary>Something that slipped from a body as it fell. It is dressing and cannot be picked up.</summary>
public enum CorpseLitter
{
    /// <summary>Nothing.</summary>
    None,

    /// <summary>One shoe.</summary>
    Shoe,

    /// <summary>A pair of glasses.</summary>
    Glasses,

    /// <summary>A bunch of keys.</summary>
    Keys,

    /// <summary>A wallet fallen open.</summary>
    Wallet,

    /// <summary>A cracked phone.</summary>
    Phone,

    /// <summary>A photograph.</summary>
    Photo,

    /// <summary>A dented lunch tin.</summary>
    LunchTin,

    /// <summary>A chain of identity tags.</summary>
    DogTags,

    /// <summary>A badge off a uniform.</summary>
    Badge,

    /// <summary>A bottle of pills.</summary>
    Pills,

    /// <summary>A wilted bunch of flowers.</summary>
    Flowers,
}

/// <summary>The pure rules of how a body lies: what spreads under it, how fast, what fell from it and when the flies find it. All of it comes from the zombie's id and sheet, so every machine shows the same.</summary>
public static class CorpseRules
{
    /// <summary>The seconds after which flies gather over a body.</summary>
    public static readonly float FlySeconds = 45f;

    /// <summary>The seconds after which what spread under a body has dried.</summary>
    public static readonly float DrySeconds = 60f;

    /// <summary>The most bodies a save keeps.</summary>
    public static readonly int KeptCorpses = 40;

    /// <summary>How near along a zone a player must be for a body to be kept before fresher ones elsewhere.</summary>
    public static readonly float KeptNear = 900f;

    /// <summary>The seconds of life a body needs left to be worth keeping.</summary>
    public static readonly float KeptMargin = 10f;

    /// <summary>The bodies left lying in the world before those nobody is looking at are cleared, oldest first.</summary>
    public static readonly int LyingCorpses = 100;

    /// <summary>The most bodies left lying at all, past which the oldest go even in view.</summary>
    public static readonly int MostCorpses = 160;

    /// <summary>The seconds a body lies before it may be cleared, so that it has fallen and bled first.</summary>
    public static readonly float SettleSeconds = 8f;

    /// <summary>Returns which of the bodies to clear, as places in the list. Down to <see cref="LyingCorpses"/> only bodies out of every player's view go; those in view go only while more than <see cref="MostCorpses"/> would be left. The oldest go first.</summary>
    public static List<int> Surplus(IReadOnlyList<(float Age, bool InView)> bodies)
    {
        int excess = bodies.Count - LyingCorpses;
        if (excess <= 0)
        {
            return [];
        }

        IEnumerable<int> Oldest(bool inView)
            => Enumerable.Range(0, bodies.Count).Where(i => bodies[i].InView == inView && bodies[i].Age >= SettleSeconds).OrderByDescending(i => bodies[i].Age);

        List<int> gone = [.. Oldest(false).Take(excess)];
        gone.AddRange(Oldest(true).Take(Math.Max(0, bodies.Count - gone.Count - MostCorpses)));
        return gone;
    }

    /// <summary>Returns the bodies a save keeps: those near a player first, then the freshest, at most <see cref="KeptCorpses"/>.</summary>
    public static List<CorpseSave> Keep(IEnumerable<(CorpseSave Corpse, bool Near)> bodies)
        => [.. bodies.Where(b => b.Corpse.Age < ZombieActor.CorpseLifetime - KeptMargin).OrderByDescending(b => b.Near).ThenBy(b => b.Corpse.Age).Take(KeptCorpses).Select(b => b.Corpse)];

    /// <summary>Returns how long a body has lain as one of four steps, for a machine that first sees it later: fresh, the pool spread, the flies come, the pool dried.</summary>
    public static int AgeStep(float seconds)
        => seconds < 5f ? 0 : seconds < FlySeconds ? 1 : seconds < DrySeconds ? 2 : 3;

    /// <summary>Returns the seconds a body of an age step has lain at least.</summary>
    public static float AgeOfStep(int step)
        => step switch { <= 0 => 0f, 1 => 5f, 2 => FlySeconds, _ => DrySeconds };

    /// <summary>The number of different shapes of a pool.</summary>
    public static readonly int PoolShapes = 4;

    /// <summary>The percentage of bodies that drop something.</summary>
    public static readonly int LitterShare = 45;

    /// <summary>Returns what spreads under the body of a kind in an outfit.</summary>
    public static PoolKind PoolOf(ZombieKind kind, int outfit, bool charred)
        => charred || kind == ZombieKind.Burned || outfit == 32 ? PoolKind.Ash
            : kind is ZombieKind.Drowned or ZombieKind.Swimmer || outfit == 33 ? PoolKind.Water
            : kind is ZombieKind.Rotter or ZombieKind.Bloater or ZombieKind.Miasma or ZombieKind.Spitter ? PoolKind.Ooze
            : PoolKind.Blood;

    /// <summary>Returns how far a pool has spread, from 0 (not yet) to 3, by the seconds the body has lain.</summary>
    public static int Stage(float seconds)
        => seconds < 0.6f ? 0 : seconds < 1.8f ? 1 : seconds < 4.5f ? 2 : 3;

    /// <summary>Returns where the chest of a body lies from its feet, in pixels toward the way it faced.</summary>
    public static float ChestOffset(ZombieFall fall)
        => fall switch { ZombieFall.OnBack => -11f, ZombieFall.Crumple => 3f, ZombieFall.Sprawl => 9f, _ => 7f };

    /// <summary>Returns which shape of pool a body gets.</summary>
    public static int ShapeOf(int id)
        => Hash(id, 61) % PoolShapes;

    /// <summary>Returns what slipped from a body: what its clothes would have carried.</summary>
    public static CorpseLitter LitterOf(int id, ZombieKind kind, int outfit)
    {
        if (!ZombieTraits.Applies(kind) || Hash(id, 67) % 100 >= LitterShare)
        {
            return CorpseLitter.None;
        }

        CorpseLitter[] pool = outfit switch
        {
            3 or 36 => [CorpseLitter.LunchTin, CorpseLitter.LunchTin, CorpseLitter.Keys],
            2 or 19 => [CorpseLitter.DogTags, CorpseLitter.DogTags, CorpseLitter.Photo],
            7 or 15 or 30 => [CorpseLitter.Badge, CorpseLitter.Keys, CorpseLitter.Wallet],
            1 or 14 or 28 => [CorpseLitter.Pills, CorpseLitter.Glasses, CorpseLitter.Shoe],
            6 or 20 or 31 => [CorpseLitter.Phone, CorpseLitter.Wallet, CorpseLitter.Glasses],
            37 => [CorpseLitter.Flowers, CorpseLitter.Flowers, CorpseLitter.Shoe],
            _ => [CorpseLitter.Shoe, CorpseLitter.Glasses, CorpseLitter.Keys, CorpseLitter.Wallet, CorpseLitter.Phone, CorpseLitter.Photo],
        };
        return pool[Hash(id, 71) % pool.Length];
    }

    /// <summary>Returns where litter lies from the feet of a body, in pixels: x toward the way it faced, y down the lane.</summary>
    public static Vector2 LitterOffset(int id, ZombieFall fall)
    {
        float side = Hash(id, 73) % 2 == 0 ? 1f : -1f;
        return new Vector2(ChestOffset(fall) + (side * (8 + (Hash(id, 79) % 9))), 1 + (Hash(id, 83) % 4));
    }

    private static int Hash(int id, int salt)
    {
        unchecked
        {
            uint h = ((uint)id * 2654435761u) ^ ((uint)salt * 3266489917u);
            h ^= h >> 15;
            h *= 2246822519u;
            h ^= h >> 13;
            return (int)(h & 0x7FFFFFFF);
        }
    }
}
