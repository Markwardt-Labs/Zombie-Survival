namespace Markwardt.ZombieSurvival;

/// <summary>The saved state of the living world systems: what the market remembers, which named weapons were found and the counters of the feats that nothing else keeps.</summary>
public sealed record LivingData
{
    /// <summary>Gets the market memory: item, units bought, units sold and the day of the last change.</summary>
    public List<string[]> Market { get; init; } = [];

    /// <summary>Gets the ids of the named weapons already found, which are never dropped again.</summary>
    public List<string> Legendary { get; init; } = [];

    /// <summary>Gets the counters by name.</summary>
    public Dictionary<string, int> Counters { get; init; } = [];

    /// <summary>Gets the raid types repelled, by name.</summary>
    public List<string> RaidTypes { get; init; } = [];

    /// <summary>Gets the things the other players of this game held, heard or found, for the shared feats.</summary>
    public List<string> Shared { get; init; } = [];
}
