namespace Markwardt.ZombieSurvival;

/// <summary>A place where a player can act on an encounter: a point on the ground and how far from it they may stand.</summary>
public sealed record EncounterSpot(string Id, Vector2 Point, float ReachX, float ReachY)
{
    /// <summary>Returns whether a player at a point is close enough to use the spot.</summary>
    public bool Reaches(Vector2 position)
        => Math.Abs(position.X - Point.X) <= ReachX && Math.Abs(position.Y - Point.Y) <= ReachY;
}
