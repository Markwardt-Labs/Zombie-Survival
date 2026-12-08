namespace Markwardt.ZombieSurvival;

/// <summary>A gap in a partition wall between two rooms of a floor fitted with a door. There is no zone change.</summary>
/// <param name="X">The x of the wall for a wall running front to back, or the middle of the gap for a wall running side to side.</param>
/// <param name="Y">The middle of the gap for a wall running front to back, or the y of the wall for a wall running side to side.</param>
/// <param name="HalfWidth">Half the width of the gap.</param>
/// <param name="Horizontal">Whether the wall runs side to side, joining a room to the one in front of or behind it.</param>
/// <param name="From">Where the wall piece starts along its length.</param>
/// <param name="To">Where the wall piece ends along its length.</param>
public sealed record Doorway(float X, float Y, float HalfWidth, bool Horizontal = false, float From = 0f, float To = 0f)
{
    /// <summary>Gets or sets the id of the door that fills the gap, shared with the ids of the doors between zones.</summary>
    public int DoorId { get; set; } = -1;

    /// <summary>Gets the footprint of the door when it is shut, which nothing can walk through.</summary>
    public Rect2 Block => Horizontal
        ? new Rect2(X - HalfWidth, Y - 5f, HalfWidth * 2f, 10f + Colliders.FrontMargin)
        : new Rect2(X - ZoneInfo.PartitionHalf, Y - HalfWidth, ZoneInfo.PartitionHalf * 2f, HalfWidth * 2f);

    /// <summary>Gets the side of the wall that the door swings toward when it is open, as minus one or one.</summary>
    public int Swing => (DoorId & 1) == 0 ? 1 : -1;
}
