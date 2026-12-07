namespace Markwardt.ZombieSurvival;

/// <summary>A gap in a partition wall between two rooms of a floor that anyone can walk through. There is no door and no zone change.</summary>
/// <param name="X">The x of the wall for a wall running front to back, or the middle of the gap for a wall running side to side.</param>
/// <param name="Y">The middle of the gap for a wall running front to back, or the y of the wall for a wall running side to side.</param>
/// <param name="HalfWidth">Half the width of the gap.</param>
/// <param name="Horizontal">Whether the wall runs side to side, joining a room to the one in front of or behind it.</param>
/// <param name="From">Where the wall piece starts along its length.</param>
/// <param name="To">Where the wall piece ends along its length.</param>
public sealed record Doorway(float X, float Y, float HalfWidth, bool Horizontal = false, float From = 0f, float To = 0f);
