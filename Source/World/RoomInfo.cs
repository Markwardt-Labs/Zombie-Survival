namespace Markwardt.ZombieSurvival;

/// <summary>One room of an interior: its use and the stretch of the back wall it covers.</summary>
public sealed record RoomInfo
{
    public required RoomType Type { get; init; }

    public required float X0 { get; init; }

    public required float X1 { get; init; }

    public required int Seed { get; init; }
}
