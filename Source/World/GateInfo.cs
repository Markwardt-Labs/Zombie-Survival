namespace Markwardt.ZombieSurvival;

/// <summary>One passage out of a zone. Every gate is paired with a gate on the opposite side of another zone.</summary>
public sealed class GateInfo
{
    public required int Id { get; init; }

    public required int ZoneId { get; init; }

    public required GateSide Side { get; init; }

    /// <summary>Gets the position along the edge: x for north and south gates, y for east and west gates.</summary>
    public required float Position { get; init; }

    public required GateKind Kind { get; init; }

    public required float HalfWidth { get; init; }

    public int Target { get; set; } = -1;

    /// <summary>Gets or sets the id of the shared door, or minus one when the passage has no door.</summary>
    public int DoorId { get; set; } = -1;

    public int BuildingId { get; init; } = -1;

    public bool HasDoor => DoorId >= 0;

    /// <summary>Gets whether the gate is a staircase to another floor.</summary>
    public bool IsStairs => Kind is GateKind.StairsUp or GateKind.StairsDown;

    /// <summary>Gets whether the gate is the ladder between a street and a roof.</summary>
    public bool IsLadder => Kind == GateKind.RoofLadder;

    /// <summary>Gets whether the gate is the ladder down the back of a building, between its roof and the street above.</summary>
    public bool IsBackLadder => Kind == GateKind.BackLadder;

    /// <summary>Gets whether the gate is an opening between two buildings of a street, which keeps a gap in the building line like an alley.</summary>
    public bool OpensBuildingLine => Side == GateSide.North && Kind is GateKind.Alley or GateKind.RubbleEdge;
}
