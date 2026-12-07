namespace Markwardt.ZombieSurvival;

/// <summary>What a special source is: its group, district, the buildings that can hold it and what connecting it unlocks.</summary>
public sealed record SourceDef
{
    public required SourceKind Kind { get; init; }

    public required string Name { get; init; }

    /// <summary>Gets the group, from 1 to 5; a group must be fully connected before the next is revealed.</summary>
    public required int Group { get; init; }

    public required District District { get; init; }

    /// <summary>Gets the building kinds that can hold the source, best match first.</summary>
    public required BuildingType[] Buildings { get; init; }

    public required string Unlocks { get; init; }
}
