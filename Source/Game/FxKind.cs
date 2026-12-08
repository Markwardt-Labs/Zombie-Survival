namespace Markwardt.ZombieSurvival;

/// <summary>Kinds of short visual bursts.</summary>
public enum FxKind : byte
{
    Blood = 0,
    Dust = 1,
    Wood = 2,
    Scare = 3,
    Spark = 4,

    /// <summary>A few slow grains of dust kicked up by a sprinting step; local only, never sent to peers.</summary>
    Puff = 5,

    /// <summary>A faint ground ring for a quiet noise, about 110 px wide to each side.</summary>
    RingNear = 6,

    /// <summary>A faint ground ring for a loud noise, about 240 px to each side.</summary>
    RingMid = 7,

    /// <summary>A faint ground ring for a very loud noise, about 480 px to each side.</summary>
    RingFar = 8,

    /// <summary>A parked car that blinks its lamps while its alarm rings.</summary>
    CarAlarm = 9,

    /// <summary>A pair of blinking lamps over an alarm trap.</summary>
    AlarmLamp = 10,

    /// <summary>The dust ring of a grinder's death blast, 130 px to each side; started far above the other numbers so neighbours never clash.</summary>
    Shock = 40,

    /// <summary>A recoverable arrow, bolt or blade stuck where it hit, which lifts toward the shooter.</summary>
    AmmoKept = 41,

    /// <summary>A lost arrow, bolt or blade that snaps and fades where it hit.</summary>
    AmmoLost = 42,

    /// <summary>A soft warm glow rings the bed or bedroll when a respawn point is set and where a player gets up.</summary>
    RestGlow = 43,
}
