namespace Markwardt.ZombieSurvival;

/// <summary>How the loss of a leader has left a hostile; the numbers are the network form.</summary>
public enum HostileMood : byte
{
    /// <summary>As ever.</summary>
    Steady = 0,

    /// <summary>Shaken: sweating and stooped, slower to move and to strike.</summary>
    Faltering = 1,

    /// <summary>Wild: flushed and snorting, faster to move and to strike.</summary>
    Raging = 2,
}
