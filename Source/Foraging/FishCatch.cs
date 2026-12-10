namespace Markwardt.ZombieSurvival;

/// <summary>What a cast brings up: one of several kinds of catch from the water, or junk.</summary>
public sealed record FishCatch
{
    /// <summary>Gets the name shown in the message, such as "a perch".</summary>
    public required string Name { get; init; }

    /// <summary>Gets the item that goes into the bag.</summary>
    public required string Item { get; init; }

    public required int Count { get; init; }

    /// <summary>Gets whether it is a fish (or a crayfish) rather than junk.</summary>
    public required bool IsFish { get; init; }

    /// <summary>Gets the picture it makes lying on the bank.</summary>
    public required CatchLook Look { get; init; }
}
