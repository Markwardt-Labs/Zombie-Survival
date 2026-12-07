namespace Markwardt.ZombieSurvival;

/// <summary>The job a recruited survivor does for the base.</summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum SurvivorRole
{
    Idle,
    Guard,
    Crafter,
    Medic,
    Farmer,
    Engineer,
    Outpost,

    /// <summary>Travels with a player as part of their party.</summary>
    Party,
}
