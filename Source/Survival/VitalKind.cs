namespace Markwardt.ZombieSurvival;

/// <summary>The short lived conditions of the local player that food, drink and medicine start or stop.</summary>
public enum VitalKind : byte
{
    /// <summary>A wound that keeps bleeding: a little damage every second until it stops or is bound.</summary>
    Bleeding,

    /// <summary>A slow heal: some health every second.</summary>
    Mending,

    /// <summary>Breath comes back faster.</summary>
    Rested,

    /// <summary>The cold of a cold snap does less.</summary>
    Warm,

    /// <summary>Steadier nerves: hits hurt a little less.</summary>
    Steady,

    /// <summary>A clotted wound: no new bleeding.</summary>
    Clotted,

    /// <summary>Dulled pain: hits hurt a little less.</summary>
    Numb,

    /// <summary>A stimulant: breath comes back faster, and a crash follows when it ends.</summary>
    Jittery,

    /// <summary>Drowsy: breath comes back slower.</summary>
    Drowsy,
}
