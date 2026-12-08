namespace Markwardt.ZombieSurvival;

/// <summary>A stray pet waiting to be befriended, planned from the seed so every machine agrees.</summary>
public sealed record PetSpot
{
    /// <summary>Gets the id, which becomes the id of the pet once it is befriended.</summary>
    public required int Id { get; init; }

    /// <summary>Gets the zone it waits in: a street, or a room for somebody's lost pet.</summary>
    public required int Zone { get; init; }

    /// <summary>Gets the foot of the animal at home.</summary>
    public required Vector2 Position { get; init; }

    public required PetSpecies Species { get; init; }

    public required int Variant { get; init; }

    public required string Name { get; init; }

    /// <summary>Gets whether it waits indoors.</summary>
    public bool Indoor { get; init; }
}
