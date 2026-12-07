namespace Markwardt.ZombieSurvival;

/// <summary>A survivor waiting in a building to be recruited. Planned from the seed, so every peer has the same ones.</summary>
public sealed record SurvivorEncounter
{
    /// <summary>Gets the id, which is the building the survivor waits in. It is the same once recruited.</summary>
    public required int Id { get; init; }

    /// <summary>Gets the zone of the room the survivor stands in.</summary>
    public required int Zone { get; init; }

    /// <summary>Gets where the survivor stands in the zone.</summary>
    public required Vector2 Position { get; init; }

    public required string Name { get; init; }

    public required SurvivorTrade Trade { get; init; }

    public required string Personality { get; init; }

    public required SurvivorLook Look { get; init; }

    /// <summary>Gets what must be paid to recruit, empty when the survivor just joins.</summary>
    public required IReadOnlyList<SurvivorCost> Cost { get; init; }
}
