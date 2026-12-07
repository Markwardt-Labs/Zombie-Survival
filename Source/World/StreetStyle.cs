namespace Markwardt.ZombieSurvival;

/// <summary>How the props of one district's street differ from the standard city street: its own pools and clusters, and optionally a band of the street that nothing blocks.</summary>
public sealed record StreetStyle
{
    public required string[] Back { get; init; }

    public required string[] Front { get; init; }

    public required string[] Road { get; init; }

    public required string[] Decals { get; init; }

    public required StreetPropPlacer.Cluster[] Clusters { get; init; }

    /// <summary>Gets the prop that stands along the back sidewalk at regular intervals.</summary>
    public string Lamp { get; init; } = "lamp_post";

    /// <summary>Gets the band of y values that no blocking prop may touch, so a path always stays open there.</summary>
    public (float Top, float Bottom)? FreeBand { get; init; }

    /// <summary>Returns every prop id the style uses.</summary>
    public IEnumerable<string> Ids()
        => Back.Concat(Front).Concat(Road).Concat(Decals).Concat(Clusters.SelectMany(c => c.Pieces.Select(p => p.Id))).Append(Lamp);
}
