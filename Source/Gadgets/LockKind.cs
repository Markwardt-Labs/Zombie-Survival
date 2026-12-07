namespace Markwardt.ZombieSurvival;

/// <summary>How a container is shut.</summary>
public enum LockKind
{
    /// <summary>An ordinary container anyone can search.</summary>
    None,

    /// <summary>A locked container that a lockpick set, a key or a forcing tool opens.</summary>
    Pick,

    /// <summary>A safe that only its own key opens.</summary>
    Key,
}
