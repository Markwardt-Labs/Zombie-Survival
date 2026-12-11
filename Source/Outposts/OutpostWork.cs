namespace Markwardt.ZombieSurvival;

/// <summary>The thing built at one outpost and what it holds.</summary>
public sealed class OutpostWork
{
    /// <summary>Gets or sets the outpost: a building or a route node, numbered as in <see cref="CampaignState"/>.</summary>
    public int Outpost { get; set; }

    /// <summary>Gets or sets what was built.</summary>
    public OutpostWorkKind Kind { get; set; }

    /// <summary>Gets or sets how many things wait to be taken.</summary>
    public int Stock { get; set; }

    /// <summary>Gets or sets the share of the next thing already gathered.</summary>
    public float Progress { get; set; }

    /// <summary>Gets or sets the seconds a watch fire burns yet.</summary>
    public float Fuel { get; set; }

    /// <summary>Gets or sets how many times it has been emptied, which seeds what turns up next.</summary>
    public int Takes { get; set; }

    /// <summary>Gets whether a watch fire is alight.</summary>
    [JsonIgnore]
    public bool Lit => Kind == OutpostWorkKind.WatchFire && Fuel > 0f;
}

/// <summary>The works of all outposts as they are saved and sent to other players.</summary>
public sealed record OutpostWorkData
{
    public List<OutpostWork> Works { get; init; } = [];
}
