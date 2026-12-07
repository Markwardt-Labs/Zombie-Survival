namespace Markwardt.ZombieSurvival;

/// <summary>A hungry stray waiting in a street, planned from the seed so every machine agrees.</summary>
public sealed record DogSpot
{
    /// <summary>Gets the id, which becomes the id of the dog once it is befriended.</summary>
    public required int Id { get; init; }

    public required District District { get; init; }

    public required int Zone { get; init; }

    public required Vector2 Position { get; init; }

    public required DogBreed Breed { get; init; }

    public required string Name { get; init; }
}
