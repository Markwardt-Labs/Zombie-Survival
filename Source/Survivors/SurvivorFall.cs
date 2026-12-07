namespace Markwardt.ZombieSurvival;

/// <summary>What happens to a waiting survivor after a blow.</summary>
public enum SurvivorFall
{
    /// <summary>The survivor still stands.</summary>
    Stands,

    /// <summary>A specialist is knocked down and gets up again later, so the campaign cannot lose one.</summary>
    Down,

    /// <summary>A regular survivor is dead for good.</summary>
    Dead,
}
