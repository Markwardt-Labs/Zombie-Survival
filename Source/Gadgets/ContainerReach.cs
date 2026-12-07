namespace Markwardt.ZombieSurvival;

/// <summary>Decides when a player is close enough to a piece of furniture to search it, and whether that beats a staircase that is also within reach.</summary>
public static class ContainerReach
{
    /// <summary>Returns whether a point is inside the search window of a container, from its use point and the width of its prop.</summary>
    public static bool Reaches(Vector2 usePoint, float propWidth, Vector2 point)
        => Math.Abs(usePoint.X - point.X) <= (propWidth / 2f) + 10f && Math.Abs(usePoint.Y - point.Y) <= 15f;

    /// <summary>Returns the distance score used to pick between containers that both reach the player: the nearer one wins.</summary>
    public static float Score(Vector2 usePoint, Vector2 point)
        => Math.Abs(usePoint.X - point.X) + Math.Abs(usePoint.Y - point.Y);

    /// <summary>Returns whether an unsearched container in reach wins over a staircase also in reach. Once the furniture has been searched the stairs are the only thing left to do there.</summary>
    public static bool BeatsStairs(bool reaches, bool searched)
        => reaches && !searched;
}
