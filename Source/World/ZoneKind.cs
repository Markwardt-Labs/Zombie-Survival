namespace Markwardt.ZombieSurvival;

/// <summary>The sort of place a zone is.</summary>
public enum ZoneKind
{
    Street,
    Yard,
    Room,

    /// <summary>A horizontal strip under the city: a subway line, sewer, large sewer or catacomb. It has no sky and is dark.</summary>
    Tunnel,

    /// <summary>The open-air roof of a building: walkable, under the sky, reached by a stair hut from the top floor or by a ladder up the facade.</summary>
    Roof,
}
