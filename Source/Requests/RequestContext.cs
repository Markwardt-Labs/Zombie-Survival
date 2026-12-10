namespace Markwardt.ZombieSurvival;

/// <summary>What the world offers for a new request: the progress of the campaign and the places a request could be about.</summary>
public sealed record RequestContext
{
    /// <summary>Gets the number of the groups of sources revealed, which sets how rare the asked for items are.</summary>
    public int Group { get; init; } = 1;

    /// <summary>Gets the buildings that still hold zombies and could be cleared.</summary>
    public IReadOnlyList<int> Clear { get; init; } = [];

    /// <summary>Gets the buildings that could be scouted.</summary>
    public IReadOnlyList<int> Scout { get; init; } = [];

    /// <summary>Gets the containers a keepsake could be hidden in.</summary>
    public IReadOnlyList<RecoverSpot> Recover { get; init; } = [];

    /// <summary>Gets the free places in the streets an errand could be done at.</summary>
    public IReadOnlyList<ContractSpot> Spots { get; init; } = [];

    /// <summary>Gets whether another street hand pump may be mended.</summary>
    public bool CanMendPump { get; init; } = true;

    /// <summary>Gets whether a raid is expected, so that defending the base makes sense.</summary>
    public bool CanDefend { get; init; }
}
