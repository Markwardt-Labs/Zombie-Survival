namespace Markwardt.ZombieSurvival;

/// <summary>How a player opens a locked container, from the gentlest to the roughest.</summary>
public enum LockMethod
{
    /// <summary>Nothing in the bag opens it.</summary>
    None,

    /// <summary>A key of the right id, or the old key for an ordinary lock.</summary>
    Key,

    /// <summary>A lockpick set.</summary>
    Lockpick,

    /// <summary>Prying it open with a crowbar, hammer or screwdriver in the hand.</summary>
    Force,
}
