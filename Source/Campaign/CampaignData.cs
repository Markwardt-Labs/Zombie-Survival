namespace Markwardt.ZombieSurvival;

/// <summary>The part of the campaign that is saved and sent to other players.</summary>
public sealed record CampaignData
{
    public int Base { get; init; } = -1;

    public List<int> Outposts { get; init; } = [];

    /// <summary>Gets the outposts the enemy took, which can be retaken.</summary>
    public List<int> Lost { get; init; } = [];

    /// <summary>Gets the outposts whose route link is blocked until a player clears it.</summary>
    public List<int> Blocked { get; init; } = [];

    public int Beacon { get; init; }

    /// <summary>Gets the day the final raid was won, or zero when it is not won or the day was not kept.</summary>
    public int WonDay { get; init; }

    /// <summary>Gets how many lost outposts were retaken.</summary>
    public int Retaken { get; init; }

    public List<string> Projects { get; init; } = [];

    /// <summary>Gets the zombie powers researched.</summary>
    public List<string> Powers { get; init; } = [];

    /// <summary>Gets the zombie power being researched, or null.</summary>
    public string? Researching { get; init; }

    /// <summary>Gets the seconds of lab work done on the power being researched.</summary>
    public float ResearchProgress { get; init; }

    public int Kills { get; init; }

    public int Crafted { get; init; }

    /// <summary>Gets the play counters as the host last saw them.</summary>
    public Dictionary<string, int> Stats { get; init; } = [];

    /// <summary>Gets the places where crew and players died.</summary>
    public List<MemorialData> Memorials { get; init; } = [];
}
