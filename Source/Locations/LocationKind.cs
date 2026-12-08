namespace Markwardt.ZombieSurvival;

/// <summary>What a location on the Locations page is. The values are saved by name, so new kinds are appended.</summary>
public enum LocationKind
{
    /// <summary>One of the special sources, in a building.</summary>
    Source,

    /// <summary>One of the four specialists, at their home building.</summary>
    Specialist,

    /// <summary>A special place with a keeper and a service.</summary>
    Place,

    /// <summary>A survivor in hiding who is not recruited yet.</summary>
    Survivor,

    /// <summary>The base of the players.</summary>
    Base,

    /// <summary>A claimed building.</summary>
    Outpost,

    /// <summary>A station, checkpoint or tunnel junction, claimed or not.</summary>
    Node,
}
