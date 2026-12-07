namespace Markwardt.ZombieSurvival;

/// <summary>One planned member of a camp: who stands where around a source building.</summary>
public sealed record HostileSpawn
{
    /// <summary>Gets the stable id, which is also what is saved once the member is killed.</summary>
    public required int CampId { get; init; }

    public required District District { get; init; }

    /// <summary>Gets the source building the camp guards.</summary>
    public required int Building { get; init; }

    /// <summary>Gets the street zone the camp stands in.</summary>
    public required int Street { get; init; }

    public required Vector2 Position { get; init; }

    public required HostileKind Kind { get; init; }

    public required int Variant { get; init; }
}
