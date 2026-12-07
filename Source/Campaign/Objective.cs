namespace Markwardt.ZombieSurvival;

/// <summary>A small goal between the big milestones: reach a count of something and the base storage gets a reward.</summary>
public sealed record Objective
{
    public required string Id { get; init; }

    public required string Name { get; init; }

    public required ObjectiveStat Stat { get; init; }

    public required int Target { get; init; }

    public required Dictionary<string, int> Reward { get; init; }

    /// <summary>Gets the order to show it in; objectives are grouped in tiers that open as earlier tiers fill up.</summary>
    public required int Tier { get; init; }
}
