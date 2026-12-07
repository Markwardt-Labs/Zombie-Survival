namespace Markwardt.ZombieSurvival;

/// <summary>One room of a floor: the stretch of the floor between two partition walls, with its own kind of room.</summary>
public sealed record RoomSection(float X0, float X1, RoomType Type, int Seed)
{
    /// <summary>Gets the width of the room.</summary>
    public float Width => X1 - X0;
}
