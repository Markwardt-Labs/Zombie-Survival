namespace Markwardt.ZombieSurvival;

/// <summary>What a waiting survivor does about the zombies around them.</summary>
public enum SurvivorStance
{
    /// <summary>No threat close by: stand idle, cower in a held building or walk back to their post.</summary>
    Calm,

    /// <summary>Face the nearest zombie and swing at it.</summary>
    Fight,

    /// <summary>Run away from the zombies.</summary>
    Flee,
}
