namespace Markwardt.ZombieSurvival;

/// <summary>The pure rules of the visible base defenders: who stands guard, where, and who answers a blow.</summary>
public static class DefenderPlan
{
    /// <summary>The most guards drawn at once.</summary>
    public static readonly int MaxDefenders = 6;

    /// <summary>The distance of the line of guards below the building line.</summary>
    public static readonly float LineOffsetY = 60f;

    /// <summary>The gap between two guards in the line.</summary>
    public static readonly float Spacing = 34f;

    /// <summary>Returns the guards that stand in front of the base: the roster members with the guard role, lowest id first, up to the limit.</summary>
    public static List<SurvivorMember> Select(IEnumerable<SurvivorMember> members)
        => members.Where(m => m.Role == SurvivorRole.Guard).OrderBy(m => m.Id).Take(MaxDefenders).ToList();

    /// <summary>Returns the standing place of the guard at an index of a line of a count in front of a door.</summary>
    public static Vector2 Slot(int index, int count, float doorX, int baseY)
        => new(MathF.Round(doorX + ((index - ((count - 1) / 2f)) * Spacing)), baseY + LineOffsetY);

    /// <summary>Returns whether the figures are shown: a raid or the final raid is on and the viewer stands in the street of the base.</summary>
    public static bool Visible(bool raid, bool finalRaid, bool viewerInBaseStreet)
        => (raid || finalRaid) && viewerInBaseStreet;

    /// <summary>Returns the indexes of up to a count of the guards standing nearest to an x, nearest first.</summary>
    public static List<int> Nearest(IReadOnlyList<float> guardX, float x, int count)
        => Enumerable.Range(0, guardX.Count).OrderBy(i => Math.Abs(guardX[i] - x)).Take(count).ToList();

    /// <summary>Returns where a shot leaves the rifle of a guard, from their feet: the end of the barrel at the shoulder.</summary>
    public static Vector2 Muzzle(float side)
        => new(side * 28f, -30f);

    /// <summary>Returns whether a blow at a distance is a melee swing (a slash) rather than a shot (a tracer).</summary>
    public static bool IsMelee(float distance)
        => distance <= 60f;
}
