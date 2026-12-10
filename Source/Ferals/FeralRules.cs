namespace Markwardt.ZombieSurvival;

/// <summary>The pure numbers and decisions of the wild dog packs: when they notice someone, how long they warn, what drives them off and when they give up.</summary>
public static class FeralRules
{
    /// <summary>Returns whether two dogs at rest on these spots would be drawn on top of each other.</summary>
    public static bool Crowds(Vector2 a, Vector2 b)
        => Math.Abs(a.X - b.X) < 36f && Math.Abs(a.Y - b.Y) < 14f;

    /// <summary>How close someone may come in daylight before a pack starts to growl, in pixels.</summary>
    public static readonly float DayNotice = 130f;

    /// <summary>The same by night, when the dogs are bolder.</summary>
    public static readonly float NightNotice = 180f;

    /// <summary>The share of the notice distance that is left for someone creeping.</summary>
    public static readonly float CrouchNotice = 0.6f;

    /// <summary>The seconds of growling before a pack charges someone who has not backed off.</summary>
    public static readonly float WarnSeconds = 2.8f;

    /// <summary>The least seconds of growling before a charge, even at someone who walks into the pack.</summary>
    public static readonly float MinWarnSeconds = 1.1f;

    /// <summary>Someone this close during a warning is charged as soon as the least warning is over.</summary>
    public static readonly float RushRadius = 52f;

    /// <summary>How much farther than the notice distance someone must stay for a warning to end in a charge: inside it, they did not back off.</summary>
    public static readonly float HoldMargin = 30f;

    /// <summary>How much farther than the notice distance counts as backing away, which calms the pack at once.</summary>
    public static readonly float CalmMargin = 80f;

    /// <summary>How far from the den a pack follows before it gives up.</summary>
    public static readonly float Leash = 460f;

    /// <summary>The seconds a pack loses sight of someone hidden before it gives up.</summary>
    public static readonly float LoseSeconds = 2.5f;

    /// <summary>The seconds a loud noise keeps a pack running.</summary>
    public static readonly float NoiseSeconds = 7f;

    /// <summary>The seconds a pack keeps away after a flame.</summary>
    public static readonly float FireSeconds = 4f;

    /// <summary>How close a flame must be to a dog to drive the pack off.</summary>
    public static readonly float FireReach = 90f;

    /// <summary>The smallest reach of a noise that frightens a dog; quieter things only turn heads.</summary>
    public static readonly float LoudNoise = 200f;

    /// <summary>The farthest a noise frightens a dog.</summary>
    public static readonly float MostNoiseReach = 340f;

    /// <summary>The seconds between two bites of one dog.</summary>
    public static readonly float BiteCooldown = 1.6f;

    /// <summary>The seconds a snap lasts.</summary>
    public static readonly float BiteSeconds = 0.45f;

    /// <summary>The seconds into a snap at which the teeth land.</summary>
    public static readonly float BiteLands = 0.22f;

    /// <summary>How far a snap reaches along the street.</summary>
    public static readonly float BiteReach = 26f;

    /// <summary>How far a snap reaches across the street.</summary>
    public static readonly float BiteDepth = 14f;

    /// <summary>The run of a hunting dog: faster than a walk, slower than a sprint.</summary>
    public static readonly float RunSpeed = 118f;

    /// <summary>The run of a frightened dog.</summary>
    public static readonly float FleeSpeed = 142f;

    /// <summary>The pace of a dog roaming.</summary>
    public static readonly float ProwlSpeed = 34f;

    /// <summary>The health of a dog.</summary>
    public static readonly float Health = 30f;

    /// <summary>The health of the pack leader.</summary>
    public static readonly float AlphaHealth = 44f;

    /// <summary>The seconds a dead dog lies before it is gone.</summary>
    public static readonly float CorpseSeconds = 90f;

    /// <summary>How near thrown food is useful: the player must be this close to a growling or charging dog.</summary>
    public static readonly float FeedRange = 230f;

    /// <summary>How far food is thrown.</summary>
    public static readonly float FeedThrow = 70f;

    /// <summary>The seconds a pack spends over thrown food.</summary>
    public static readonly float FeedSeconds = 11f;

    /// <summary>The seconds a fed pack leaves people alone.</summary>
    public static readonly float SatedSeconds = 150f;

    /// <summary>The seconds before a thinned pack dares to hunt again.</summary>
    public static readonly float BrokenSeconds = 420f;

    /// <summary>How far the barking of a charging pack carries to the dead.</summary>
    public static readonly float BarkLure = 220f;

    /// <summary>How near a zombie must come for a dog to go for it.</summary>
    public static readonly float ZombieReach = 70f;

    /// <summary>How near a living dog must be to keep someone out of the den.</summary>
    public static readonly float DenGuard = 110f;

    /// <summary>How close someone must be to search a den.</summary>
    public static readonly float DenReach = 28f;

    /// <summary>The share of its pace a lamed dog keeps.</summary>
    public static readonly float LimpPace = 0.45f;

    /// <summary>Returns how long a trap holds a dog fast: only jaws do.</summary>
    public static float TrapHold(TrapKind kind)
        => kind == TrapKind.Bear ? TrapRules.BearRootSeconds : 0f;

    /// <summary>Returns how long a dog that lives through a trap goes lame for, counted from when it is free.</summary>
    public static float TrapLimp(TrapKind kind)
        => kind switch
        {
            TrapKind.Bear or TrapKind.Spike => 25f,
            TrapKind.Caltrops => 16f,
            TrapKind.Glass => 12f,
            _ => 0f,
        };

    /// <summary>Returns how close someone may come before a pack growls.</summary>
    public static float Notice(bool night, bool crouched)
        => (night ? NightNotice : DayNotice) * (crouched ? CrouchNotice : 1f);

    /// <summary>Returns the damage of a snap, from a roll of zero to one.</summary>
    public static float BiteDamage(bool alpha, float roll)
        => alpha ? 8f + (roll * 3f) : 5f + (roll * 3f);

    /// <summary>Returns how far a noise frightens a dog, or zero when it is too quiet.</summary>
    public static float ScareReach(float noise)
        => noise < LoudNoise ? 0f : Math.Min(noise * 0.6f, MostNoiseReach);

    /// <summary>Returns whether a pack has lost so many that it breaks: at least one dead and no more than half left.</summary>
    public static bool Thinned(int total, int alive)
        => total > 1 && alive < total && alive * 2 <= total;

    /// <summary>Returns whether a death breaks a pack that still has dogs: it lost half of them (<see cref="Thinned"/>), or the one that died led it.</summary>
    public static bool Breaks(int total, int alive, bool leaderDied)
        => Thinned(total, alive) || (leaderDied && alive > 0);

    /// <summary>Returns the mood of a pack that is calm or warning, from how far the nearest person is (infinite for nobody) and how long it has been in its mood.</summary>
    public static PackMood Next(PackMood mood, float inMood, float distance, float notice)
    {
        if (mood == PackMood.Calm)
        {
            return distance <= notice ? PackMood.Warning : PackMood.Calm;
        }

        if (mood != PackMood.Warning)
        {
            return mood;
        }

        if (distance <= RushRadius && inMood >= MinWarnSeconds)
        {
            return PackMood.Hunting;
        }

        if (distance > notice + CalmMargin)
        {
            return PackMood.Calm;
        }

        if (inMood < WarnSeconds)
        {
            return PackMood.Warning;
        }

        return distance <= notice + HoldMargin ? PackMood.Hunting : PackMood.Warning;
    }

    /// <summary>Returns whether a hunting pack gives up: the quarry is gone, has been out of sight too long or has drawn the dogs too far from home.</summary>
    public static bool GivesUp(bool present, float unseenFor, float fromDen)
        => !present || unseenFor > LoseSeconds || fromDen > Leash;
}
