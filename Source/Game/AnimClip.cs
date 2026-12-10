namespace Markwardt.ZombieSurvival;

/// <summary>Which animation of a figure is playing; numbers match the network form.</summary>
public enum AnimClip : byte
{
    Idle = 0,
    Walk = 1,
    Attack = 2,
    Hurt = 3,
    Die = 4,
    Rise = 5,
    Run = 6,

    /// <summary>Crouching and rummaging, shown while searching a container or pushing furniture.</summary>
    Search = 7,

    /// <summary>Sent only: an attack with the <see cref="FigureSwing.Heavy"/> chop.</summary>
    HeavySwing = 8,

    /// <summary>Sent only: an attack with the <see cref="FigureSwing.Whirl"/> turn.</summary>
    Whirl = 9,

    /// <summary>Sent only: an attack that is a <see cref="FigureSwing.Throw"/>.</summary>
    Throw = 10,

    /// <summary>Sent only: an attack that is a <see cref="FigureSwing.Backhand"/>.</summary>
    Backhand = 11,

    /// <summary>Sent only: an attack that is a <see cref="FigureSwing.Sweep"/>.</summary>
    Sweep = 12,

    /// <summary>Sent only: a search that is a <see cref="SearchStance.Stoop"/>.</summary>
    SearchStoop = 13,

    /// <summary>Sent only: a search that is a <see cref="SearchStance.Reach"/>.</summary>
    SearchReach = 14,
}
