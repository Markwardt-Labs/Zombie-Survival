namespace Markwardt.ZombieSurvival;

/// <summary>The pure rules of walking off: nobody and nothing that was seen to be there is taken away while still in view.</summary>
public static class DepartureRules
{
    /// <summary>The walking speed of someone leaving, in pixels a second.</summary>
    public static readonly float Speed = 34f;

    /// <summary>The longest a walker is drawn, however long they are watched.</summary>
    public static readonly float LongestSeconds = 30f;

    /// <summary>Returns the way someone leaves: along the street, away from the watcher.</summary>
    public static float Away(float x, float watcherX)
        => x >= watcherX ? 1f : -1f;

    /// <summary>Returns the next place of a walker: onward in their direction, and drifting at half pace toward the clear lane of the road.</summary>
    public static Vector2 Step(Vector2 at, float direction, float laneY, float dt)
    {
        float drift = Speed * 0.5f * dt;
        return at + new Vector2(direction * Speed * dt, Math.Clamp(laneY - at.Y, -drift, drift));
    }

    /// <summary>Returns whether the walker is no longer drawn: out of view, gone from the zone or watched for too long.</summary>
    public static bool WalkerGone(float age, bool here, bool inView)
        => !here || !inView || age >= LongestSeconds;

    /// <summary>Returns whether the whole departure can be cleared away: what was left standing stays for as long as anyone here looks at it.</summary>
    public static bool Cleared(bool walkerGone, bool leftSomething, bool here, bool leftInView)
        => walkerGone && (!leftSomething || !here || !leftInView);
}
