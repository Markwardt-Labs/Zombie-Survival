namespace Markwardt.ZombieSurvival;

/// <summary>Where the manor estate stands: the stretch of street 0 it fronts, its walled yard, gate and house.</summary>
public sealed record ManorGrounds
{
    public required int BuildingId { get; init; }

    public required int YardZone { get; init; }

    public required int StreetZone { get; init; }

    public required float SpanX0 { get; init; }

    public required float SpanX1 { get; init; }

    public required float StreetGateX { get; init; }

    public required float HouseX { get; init; }

    public required float HouseBaseY { get; init; }

    public required float YardGateX { get; init; }

    public required float FenceY { get; init; }

    public required int StreetGate { get; init; }

    public required int YardGate { get; init; }

    public required int HouseGate { get; init; }

    public List<YardDecor> Scenery { get; } = [];
}

/// <summary>A decoration in the manor yard.</summary>
public sealed record YardDecor
{
    public required string Kind { get; init; }

    public required Vector2 Foot { get; init; }

    public bool Flip { get; init; }

    public int Variant { get; init; }
}
