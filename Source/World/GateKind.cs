namespace Markwardt.ZombieSurvival;

/// <summary>What a gate looks like and how it behaves.</summary>
public enum GateKind
{
    FrontDoor,
    BackDoor,
    RoomDoor,
    Alley,
    ManorGate,
    HouseDoor,

    /// <summary>Stairs in a back wall that lead up to the floor above.</summary>
    StairsUp,

    /// <summary>Stairs in a back wall that lead down to the floor below.</summary>
    StairsDown,
}
