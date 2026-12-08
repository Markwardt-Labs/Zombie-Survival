namespace Markwardt.ZombieSurvival;

/// <summary>Where one location is and what to call it. It is resolved from the city, so every peer has the same one.</summary>
public sealed record LocationInfo
{
    /// <summary>Gets the id.</summary>
    public required LocationId Id { get; init; }

    /// <summary>Gets the name shown in the list and on the compass.</summary>
    public required string Name { get; init; }

    /// <summary>Gets a short word for what it is, such as <c>Source</c> or the noun of a place.</summary>
    public required string Noun { get; init; }

    /// <summary>Gets the building it is in, or minus one for a node.</summary>
    public int Building { get; init; } = -1;

    /// <summary>Gets the street or tunnel zone where it is reached.</summary>
    public required int Zone { get; init; }

    /// <summary>Gets the x in that zone.</summary>
    public required float X { get; init; }

    /// <summary>Gets the point on the city-wide plane, which the compass points at.</summary>
    public required Vector2 Point { get; init; }

    /// <summary>Gets the district it lies in.</summary>
    public required District District { get; init; }

    /// <summary>Gets the source group that gates it: 1 to 5 for a source, the group of Communications for a specialist, and zero for locations with no group.</summary>
    public int Group { get; init; }
}
