namespace Markwardt.ZombieSurvival;

/// <summary>A place that is not a building where an outpost can be claimed: a subway station, the rubble checkpoint or a tunnel junction. Its id is <see cref="CampaignState.NodeBase"/> plus its index, so outposts keep one kind of id.</summary>
public sealed record RouteNode
{
    public required int Id { get; init; }

    public required string Name { get; init; }

    public required RouteNodeKind Kind { get; init; }

    /// <summary>Gets the zone the node stands in, a tunnel or the Medical street.</summary>
    public required int Zone { get; init; }

    /// <summary>Gets the x of the node in its zone.</summary>
    public required float X { get; init; }

    /// <summary>Gets the point of the node on the city-wide plane.</summary>
    public required Vector2 Plane { get; init; }
}
