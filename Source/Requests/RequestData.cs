namespace Markwardt.ZombieSurvival;

/// <summary>The part of the requests that is saved and sent to other players.</summary>
public sealed record RequestData
{
    public List<SurvivorRequest> Active { get; init; } = [];

    /// <summary>Gets how many requests each survivor, by roster id, has finished.</summary>
    public Dictionary<int, int> Done { get; init; } = [];

    public int NextId { get; init; } = 1;

    /// <summary>Gets the seconds until the next request.</summary>
    public float Next { get; init; } = 600f;

    public int Completed { get; init; }

    public int Failed { get; init; }

    /// <summary>Gets what finished errands have left standing in the streets.</summary>
    public List<ErrandWork> Works { get; init; } = [];

    /// <summary>Gets the item of the last finished request of each survivor, by roster id; empty for a request that asked for none.</summary>
    public Dictionary<int, string> Delivered { get; init; } = [];
}
