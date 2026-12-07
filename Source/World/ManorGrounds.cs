namespace Markwardt.ZombieSurvival;

/// <summary>Where the manor estate stands: its walled yard, gate and house.</summary>
public sealed record ManorGrounds
{
    public required int BuildingId { get; init; }

    public required float X0 { get; init; }

    public required float X1 { get; init; }

    public required float GateLeft { get; init; }

    public required float GateRight { get; init; }

    public required float FenceY { get; init; }

    public required float HouseBaseY { get; init; }

    public required float HouseX { get; init; }

    public float GateX => (GateLeft + GateRight) / 2f;

    public Rect2 Yard => new(X0 + 20, HouseBaseY + 14, X1 - X0 - 40, FenceY + 10 - (HouseBaseY + 14));

    public Rect2 GateGap => new(GateLeft, FenceY - 3, GateRight - GateLeft, 6);
}
