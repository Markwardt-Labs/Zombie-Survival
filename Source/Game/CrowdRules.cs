namespace Markwardt.ZombieSurvival;

/// <summary>How often a walking zombie looks where it is going, and how hard a packed crowd pushes apart.</summary>
public static class CrowdRules
{
    /// <summary>The shortest time between two looks along the way of one zombie.</summary>
    public static readonly float LookSeconds = 0.18f;

    /// <summary>How much longer than <see cref="LookSeconds"/> a zombie may take, so a crowd does not look in the same tick.</summary>
    public static readonly float LookSpread = 0.1f;

    /// <summary>How far a goal may move before the last look at the way to it is of no use.</summary>
    public static readonly float GoalMoved = 24f;

    /// <summary>The looks along the way that one physics tick answers.</summary>
    public static readonly int LooksPerTick = 12;

    /// <summary>The route searches that one physics tick answers.</summary>
    public static readonly int RoutesPerTick = 2;

    /// <summary>The time until a zombie asks again for a way round it was refused.</summary>
    public static readonly float RouteRetry = 0.05f;

    /// <summary>The most a packed crowd pushes one of its own in a tick, in pushes of one neighbour.</summary>
    public static readonly float MostPush = 3f;

    /// <summary>Returns the time until the next look of a zombie, from a number in 0 to 1.</summary>
    public static float NextLook(float roll)
        => LookSeconds + (LookSpread * roll);

    /// <summary>Returns whether the last look along the way no longer holds: it is old, the zombie is somewhere else or the goal has moved.</summary>
    public static bool NeedsLook(bool otherZone, float age, float every, Vector2 lookedAt, Vector2 goal)
        => otherZone || age >= every || lookedAt.DistanceSquaredTo(goal) > GoalMoved * GoalMoved;
}
