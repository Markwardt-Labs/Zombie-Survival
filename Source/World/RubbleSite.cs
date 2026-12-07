namespace Markwardt.ZombieSurvival;

/// <summary>A heap of rubble that blocks the whole width of a collapsed street until a demolitions specialist clears it.</summary>
public sealed class RubbleSite
{
    /// <summary>Gets the number of the heap in the city, which is what the saved and sent state refers to.</summary>
    public required int Id { get; init; }

    public required int Zone { get; init; }

    /// <summary>Gets the x of the middle of the heap.</summary>
    public required float X { get; init; }

    /// <summary>Gets the ground it blocks, across the whole walkable depth of the street.</summary>
    public required Rect2 Block { get; init; }
}
