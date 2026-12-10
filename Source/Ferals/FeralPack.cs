namespace Markwardt.ZombieSurvival;

/// <summary>One dog of a pack as the city decided it: its number, looks and whether it leads or only comes out at night.</summary>
public sealed record FeralDog(int Id, DogBreed Breed, int Coat, int Trait, bool Alpha, bool NightOnly);

/// <summary>A pack of wild dogs: the street it holds, the spot of its den and its dogs.</summary>
public sealed record FeralPack
{
    /// <summary>Gets the street the pack lives in, which also names the pack: a street holds one.</summary>
    public required int Zone { get; init; }

    /// <summary>Gets where the den is.</summary>
    public required Vector2 Den { get; init; }

    /// <summary>Gets the dogs, the leader first.</summary>
    public required IReadOnlyList<FeralDog> Dogs { get; init; }

    /// <summary>Gets the seed of the den's looks.</summary>
    public required int Seed { get; init; }
}
