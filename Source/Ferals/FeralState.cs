namespace Markwardt.ZombieSurvival;

/// <summary>What one wild dog is doing, as it shows on every machine. The numbers go over the network, so new values are only appended.</summary>
public enum FeralState : byte
{
    /// <summary>Curled up resting.</summary>
    Lie = 0,

    /// <summary>Standing about.</summary>
    Stand = 1,

    /// <summary>Roaming slowly with its nose down.</summary>
    Prowl = 2,

    /// <summary>Warning someone off: head low, hackles up, teeth bared.</summary>
    Growl = 3,

    /// <summary>Running at someone.</summary>
    Run = 4,

    /// <summary>Snapping.</summary>
    Bite = 5,

    /// <summary>Reeling from a blow.</summary>
    Hurt = 6,

    /// <summary>Lying dead.</summary>
    Dead = 7,

    /// <summary>Head down over thrown food.</summary>
    Eat = 8,

    /// <summary>Running with no threat in it: away from danger, or to thrown food.</summary>
    Flee = 9,

    /// <summary>Caught fast in a trap, heaving and yelping.</summary>
    Held = 10,
}

/// <summary>What a whole pack has decided. Only the host keeps it.</summary>
public enum PackMood
{
    /// <summary>Going about its own business round the den.</summary>
    Calm,

    /// <summary>Growling at someone who came too close, giving them time to back off.</summary>
    Warning,

    /// <summary>Running someone down.</summary>
    Hunting,

    /// <summary>Running from noise, fire or its own losses.</summary>
    Scattered,

    /// <summary>Busy with food that was thrown to it.</summary>
    Feeding,

    /// <summary>Full and no longer interested.</summary>
    Sated,
}
