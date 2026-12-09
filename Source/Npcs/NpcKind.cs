namespace Markwardt.ZombieSurvival;

/// <summary>The kinds of human figure that the host simulates as a <see cref="NpcBody"/> so that zombies can hunt them and they can fight, run and die. Waiting survivors and party members have their own actors.</summary>
public enum NpcKind
{
    /// <summary>The person of a special location.</summary>
    Resident = 1,

    /// <summary>The wandering trader at a stall.</summary>
    Trader = 2,

    /// <summary>A stranger met in a street.</summary>
    Stranger = 3,

    /// <summary>A person of a street encounter.</summary>
    Encounter = 4,

    /// <summary>A recruited survivor at work in the base.</summary>
    Crew = 5,

    /// <summary>A second or third resident of a special location who lives beside its keeper.</summary>
    Hand = 6,
}
