namespace Markwardt.ZombieSurvival;

/// <summary>Builds the ground rectangles that props block, in one place so streets, rooms, set pieces, containers and braced furniture all follow the same rule.</summary>
/// <remarks>
/// Sprites are drawn with their bottom centre on the prop foot and sorted by that foot y; people sort by their own foot y. A blocker therefore spans the base of the prop from its back edge (foot y minus the foot depth) to the foot line plus <see cref="FrontMargin"/>, so a person who is stopped by it always has a foot y greater than the foot line (drawn over the prop base), never one where the prop still draws over them while they seem to stand in front of it. The margin also covers the rounding of prop positions and a tie in the sort.
/// </remarks>
public static class Colliders
{
    /// <summary>How far past the sort foot line a blocker reaches toward the camera.</summary>
    public static readonly float FrontMargin = 3f;

    /// <summary>Returns the blocker of a base of a width and depth whose foot middle is at a point.</summary>
    public static Rect2 Foot(float centerX, float footY, float width, float depth)
        => new(centerX - (width / 2f), footY - depth, width, depth + FrontMargin);

    /// <summary>Returns the blocker of an outdoor prop standing with its foot at a point.</summary>
    public static Rect2 Of(StreetPropDef def, Vector2 foot)
        => Foot(foot.X, foot.Y, def.FootWidth, def.FootDepth);

    /// <summary>Returns the blocker of a piece of furniture with its foot middle at an x and y.</summary>
    public static Rect2 Of(PropDef def, float x, float footY)
        => Foot(x, footY, def.Width, def.FootDepth);
}
