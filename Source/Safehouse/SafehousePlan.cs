namespace Markwardt.ZombieSurvival;

/// <summary>One safehouse: a building with a safe bed and a supply cache on its ground floor. Planned from the seed, so every peer agrees.</summary>
public sealed record SafehousePlan
{
    /// <summary>Gets the building. It is also the respawn id stored for a player.</summary>
    public required int Building { get; init; }

    /// <summary>Gets the zone of the room that holds the bed and the cache.</summary>
    public required int Zone { get; init; }

    /// <summary>Gets the middle of the bed on the floor.</summary>
    public required Vector2 Bed { get; init; }

    /// <summary>Gets the foot of the supply cache.</summary>
    public required Vector2 Cache { get; init; }

    /// <summary>Gets the number of the cache among the containers of its room.</summary>
    public required int Container { get; init; }

    /// <summary>Gets where a player stands after respawning here: beside the bed, on the floor.</summary>
    public Vector2 SpawnPoint => Bed + new Vector2(0f, 14f);
}
