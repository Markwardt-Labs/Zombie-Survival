namespace Markwardt.ZombieSurvival;

/// <summary>What a gate looks like and how it behaves.</summary>
public enum GateKind
{
    FrontDoor,
    BackDoor,
    Alley,
    ManorGate,
    HouseDoor,

    /// <summary>Stairs in a back wall that lead up to the floor above.</summary>
    StairsUp,

    /// <summary>Stairs in a back wall that lead down to the floor below.</summary>
    StairsDown,

    /// <summary>The stairs from a Midtown street down into the subway tunnel.</summary>
    SubwayEntrance,

    /// <summary>The stairs of a subway station up to a Downtown street.</summary>
    StationStairs,

    /// <summary>The edge of the collapsed Medical District, joined to Downtown like an alley.</summary>
    RubbleEdge,

    /// <summary>A manhole and ladder between a street and a sewer tunnel.</summary>
    Manhole,

    /// <summary>The way down to the large sewers, crossed by sewer boat.</summary>
    LargeSewer,

    /// <summary>A hidden way into the catacombs that only a scout finds.</summary>
    Catacomb,

    /// <summary>A fixed steel ladder between a street and the roof of a building, with no door.</summary>
    RoofLadder,

    /// <summary>A caged steel ladder down the back wall of a building, between its roof and the bottom edge of the street above, with no door.</summary>
    BackLadder,
}
