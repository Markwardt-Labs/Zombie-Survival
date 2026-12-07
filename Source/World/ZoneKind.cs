namespace Markwardt.ZombieSurvival;

/// <summary>The sort of place a zone is.</summary>
public enum ZoneKind
{
    Street,
    Yard,
    Room,

    /// <summary>A horizontal strip under the city: a subway line, sewer, large sewer or catacomb. It has no sky and is dark.</summary>
    Tunnel,
}
