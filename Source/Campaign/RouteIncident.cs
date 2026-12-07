namespace Markwardt.ZombieSurvival;

/// <summary>What can happen on a link of the supply route.</summary>
public enum RouteIncident
{
    /// <summary>Zombies of the district fall on the node.</summary>
    Ambush,

    /// <summary>Rubble or wrecks block the path until a player clears it.</summary>
    Blocked,

    /// <summary>Hostile survivors carry off part of the base storage.</summary>
    Theft,
}
