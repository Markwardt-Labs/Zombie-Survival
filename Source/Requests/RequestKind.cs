namespace Markwardt.ZombieSurvival;

/// <summary>What a recruited survivor asks of the players.</summary>
public enum RequestKind
{
    /// <summary>Bring some of an item to the base storage.</summary>
    Fetch,

    /// <summary>Clear a building of zombies.</summary>
    Clear,

    /// <summary>Bring medicine for a sick survivor to the base storage.</summary>
    Medicine,

    /// <summary>Go into a building and look around.</summary>
    Scout,

    /// <summary>Survive the next raid without the base being breached.</summary>
    Defend,

    /// <summary>Find a lost keepsake hidden in a container of a building.</summary>
    Recover,
}
