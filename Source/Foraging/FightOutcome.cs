namespace Markwardt.ZombieSurvival;

/// <summary>How a fight on the line stands or ended.</summary>
public enum FightOutcome
{
    /// <summary>The fish is still on and in the water.</summary>
    Fighting,

    /// <summary>It was drawn up onto the bank.</summary>
    Landed,

    /// <summary>The line broke from reeling against a run.</summary>
    Snapped,

    /// <summary>The hook came out of slack line, or the fish took all of it.</summary>
    Slipped,
}
