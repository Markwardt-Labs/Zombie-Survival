namespace Markwardt.ZombieSurvival;

/// <summary>The sorts of trap a player can set; numbers match the network form.</summary>
public enum TrapKind : byte
{
    /// <summary>Snaps shut on a zombie, holding it in place and hurting it.</summary>
    Bear = 0,

    /// <summary>Hurts a zombie badly once and breaks.</summary>
    Spike = 1,

    /// <summary>A wind-up alarm that draws zombies to it while it rings.</summary>
    Noise = 2,

    /// <summary>Cans on a wire: clatters when a zombie passes and tells the owner.</summary>
    Tripwire = 3,

    /// <summary>Scattered spikes that hold a zombie for a moment and hurt it a little.</summary>
    Caltrops = 4,
}
