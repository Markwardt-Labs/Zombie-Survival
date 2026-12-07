namespace Markwardt.ZombieSurvival;

/// <summary>The part of the campaign that is saved and sent to other players.</summary>
public sealed record CampaignData
{
    public int Base { get; init; } = -1;

    public List<int> Outposts { get; init; } = [];

    public List<string> Projects { get; init; } = [];

    public List<string> Done { get; init; } = [];

    public int Kills { get; init; }

    public int Crafted { get; init; }

    /// <summary>Gets the counters the objectives are measured against, as the host last saw them.</summary>
    public Dictionary<string, int> Stats { get; init; } = [];
}
