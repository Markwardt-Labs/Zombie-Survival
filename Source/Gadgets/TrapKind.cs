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

    /// <summary>A rolled out bedroll: a rest spot and respawn point for its owner that never goes off, until a zombie finds it.</summary>
    Bedroll = 5,

    /// <summary>A rack of broken glass: the zombie that steps on it bleeds and stumbles.</summary>
    Glass = 6,

    /// <summary>A jar of fuel on a tripwire: the zombie that trips it is caught in a burst of flame.</summary>
    Fire = 7,

    /// <summary>A set down oil lantern: it gives light, draws wandering dead to it and never goes off.</summary>
    Lantern = 8,
}
