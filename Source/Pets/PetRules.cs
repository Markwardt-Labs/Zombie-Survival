namespace Markwardt.ZombieSurvival;

/// <summary>Where a new pet goes.</summary>
public enum PetJoin : byte
{
    /// <summary>It follows the player who befriended it.</summary>
    Follow,

    /// <summary>It stays at the base, because the player already has all the followers they can have.</summary>
    Base,

    /// <summary>There is no room for it anywhere.</summary>
    Refused,
}

/// <summary>The limits and distances of pets. A pet is only company: nothing here touches stats, loot, noise, morale or the pace of the game.</summary>
public static class PetRules
{
    /// <summary>The most pets that follow one player at once.</summary>
    public static readonly int MaxFollowing = 6;

    /// <summary>The most pets kept at the base.</summary>
    public static readonly int MaxAtBase = 24;

    /// <summary>The seconds E is held to win the trust of a stray.</summary>
    public static readonly float TameSeconds = 1.6f;

    /// <summary>The seconds when the player carries something the species likes. It is never used up.</summary>
    public static readonly float TameSecondsFed = 0.8f;

    /// <summary>How far to the side a stray can be and still be reached.</summary>
    public static readonly float TameReachX = 46f;

    /// <summary>How far in depth a stray can be and still be reached.</summary>
    public static readonly float TameReachY = 30f;

    /// <summary>The distance the host allows between a player and the pet they befriend, to forgive lag.</summary>
    public static readonly float HostReach = 110f;

    /// <summary>The distance along the owner's path between two followers.</summary>
    public static readonly float Spacing = 21f;

    /// <summary>The distance behind the owner of the first follower.</summary>
    public static readonly float FirstGap = 22f;

    /// <summary>The distance from its owner at which a follower is put back beside them.</summary>
    public static readonly float SnapDistance = 320f;

    /// <summary>How far a stray or a pet at the base wanders from its spot.</summary>
    public static readonly float WanderRadius = 54f;

    /// <summary>The seconds between two idle sounds anywhere near the player.</summary>
    public static readonly float CallInterval = 16f;

    /// <summary>The distance within which a zombie that hunts makes the pets hide.</summary>
    public static readonly float DangerRadius = 300f;

    /// <summary>The fraction of the volume an idle call plays at, so it stays soft.</summary>
    public static readonly float CallVolume = 0.32f;

    /// <summary>Returns where a new pet goes: with its befriender when they have room, otherwise to the base when there is one.</summary>
    public static PetJoin Join(int following, int atBase, bool hasBase)
    {
        if (following < MaxFollowing)
        {
            return PetJoin.Follow;
        }

        return hasBase && atBase < MaxAtBase ? PetJoin.Base : PetJoin.Refused;
    }

    /// <summary>Returns whether a new stray can be befriended at all by a player with some followers.</summary>
    public static bool CanBefriend(int following, int atBase, bool hasBase)
        => Join(following, atBase, hasBase) != PetJoin.Refused;

    /// <summary>Returns whether a follower can be sent to stay at the base.</summary>
    public static bool CanSendHome(int atBase, bool hasBase)
        => hasBase && atBase < MaxAtBase;

    /// <summary>Returns whether a pet at the base can be taken along.</summary>
    public static bool CanTakeAlong(int following)
        => following < MaxFollowing;

    /// <summary>Returns the seconds E is held to befriend a stray: shorter when the player carries a food it likes.</summary>
    public static float TameTime(bool hasFood)
        => hasFood ? TameSecondsFed : TameSeconds;

    /// <summary>Returns the item the player carries that a species likes, or null. <paramref name="count"/> says how many of an item the bag holds.</summary>
    public static string? LikedFood(PetSpecies species, Func<string, int> count)
        => PetCatalog.Info(species).Food.FirstOrDefault(id => count(id) > 0);

    /// <summary>Returns the place of a follower behind its owner along the owner's path: the first stands <see cref="FirstGap"/> behind and each next one <see cref="Spacing"/> further.</summary>
    public static float TrailDistance(int index)
        => FirstGap + (Math.Max(0, index) * Spacing);

    /// <summary>Returns the side step of a follower from the line of its owner's path, from -6 to 6 pixels, the same for a pet every time.</summary>
    public static float Lateral(int petId, int index)
    {
        int hash = Math.Abs((petId * 31) + (index * 17)) % 5;
        return (hash - 2) * 3f;
    }

    /// <summary>Returns where a pet at rest stands around its owner: followers fan out to either side, nearer to the owner for the earlier ones.</summary>
    public static Vector2 GatherOffset(int index, int petId)
    {
        float side = index % 2 == 0 ? -1f : 1f;
        float x = side * (20f + ((index / 2) * 15f));
        float y = ((petId % 3) - 1) * 5f;
        return new Vector2(x, y);
    }

    /// <summary>Returns where a pet that walks from a point toward another ends up: it goes in short steps, slides along a blocker or the edge of the floor instead of through it, and stays where it is when it cannot go on. A pet that stands on the floor clear of every blocker therefore never leaves it.</summary>
    public static Vector2 Step(ZoneInfo zone, Vector2 from, Vector2 to)
    {
        Vector2 at = from;
        int steps = Math.Max(1, (int)Math.Ceiling(from.DistanceTo(to) / 3f));
        Vector2 stride = (to - from) / steps;
        for (int i = 0; i < steps; i++)
        {
            Vector2 next = at + stride;
            if (zone.CanMoveBody(at, next))
            {
                at = next;
            }
            else if (zone.CanMoveBody(at, new Vector2(next.X, at.Y)))
            {
                at = new Vector2(next.X, at.Y);
            }
            else if (zone.CanMoveBody(at, new Vector2(at.X, next.Y)))
            {
                at = new Vector2(at.X, next.Y);
            }
            else
            {
                break;
            }
        }

        return at;
    }

    /// <summary>Returns the key of the idle call of a species.</summary>
    public static string Voice(PetSpecies species)
        => PetCatalog.Info(species).Voice;

    /// <summary>Returns whether a pet may make an idle sound: nothing hunts near, the player is not busy and the last call was long enough ago.</summary>
    public static bool MayCall(bool danger, float sinceLastCall)
        => !danger && sinceLastCall >= CallInterval;

    /// <summary>Returns whether a pet is a target for zombies or anything else that fights: never.</summary>
    public static bool Targetable => false;
}
