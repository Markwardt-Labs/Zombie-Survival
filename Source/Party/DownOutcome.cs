namespace Markwardt.ZombieSurvival;

/// <summary>What happens to a party member who lies downed.</summary>
public enum DownOutcome
{
    /// <summary>Keeps lying.</summary>
    Stay,

    /// <summary>Stands up and rejoins the fight.</summary>
    Stand,

    /// <summary>Leaves the party and goes back to the base.</summary>
    Leave,
}
