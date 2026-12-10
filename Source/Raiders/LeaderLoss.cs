namespace Markwardt.ZombieSurvival;

/// <summary>What the fall of a leader does to one of the band.</summary>
public enum LeaderLoss : byte
{
    /// <summary>Breaks and runs.</summary>
    Flee,

    /// <summary>Stands shaken and fights on poorly.</summary>
    Falter,

    /// <summary>Flies at whoever did it.</summary>
    Rage,
}
