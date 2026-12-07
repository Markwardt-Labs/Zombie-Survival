namespace Markwardt.ZombieSurvival;

/// <summary>One hidden stash of a building: which furniture of its ground floor hides it, how, and where to stand to search for it. Planned from the seed, so every peer agrees.</summary>
public sealed record SecretPlan
{
    /// <summary>Gets the building, which also names the entry of the searched set.</summary>
    public required int Building { get; init; }

    /// <summary>Gets the zone of the ground floor that holds the hiding spot.</summary>
    public required int Zone { get; init; }

    /// <summary>Gets the index of the prop that hides the stash, among the props of the zone.</summary>
    public required int PropIndex { get; init; }

    public required SecretKind Kind { get; init; }

    /// <summary>Gets the point to stand at to search.</summary>
    public required Vector2 Use { get; init; }

    /// <summary>Gets the district of the building, which decides the loot.</summary>
    public required District District { get; init; }
}
