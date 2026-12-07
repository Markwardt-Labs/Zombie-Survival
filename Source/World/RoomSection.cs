namespace Markwardt.ZombieSurvival;

/// <summary>One room of a floor: a block of the floor between partition walls, with its own kind of room. A floor is a grid of these, one or two rows deep.</summary>
/// <param name="X0">Left edge.</param>
/// <param name="X1">Right edge.</param>
/// <param name="Type">The kind of room.</param>
/// <param name="Seed">Seed of its looks.</param>
/// <param name="Y0">Where the room starts at the back, which is the back wall for the back row.</param>
/// <param name="Y1">Where the room ends at the front, which is the front wall for the front row.</param>
/// <param name="Row">0 for the back row, which has the back wall and its windows, 1 for the front row, which has the front wall.</param>
public sealed record RoomSection(float X0, float X1, RoomType Type, int Seed, float Y0, float Y1, int Row = 0)
{
    /// <summary>Gets the width of the room.</summary>
    public float Width => X1 - X0;

    /// <summary>Gets the depth of the room.</summary>
    public float Depth => Y1 - Y0;
}
