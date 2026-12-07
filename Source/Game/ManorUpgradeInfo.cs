namespace Markwardt.ZombieSurvival;

/// <summary>What an upgrade is called, what it costs and what it needs first.</summary>
public sealed record ManorUpgradeInfo
{
    public required ManorUpgrade Upgrade { get; init; }

    public required string Name { get; init; }

    public required string Description { get; init; }

    public required Dictionary<string, int> Cost { get; init; }

    public ManorUpgrade? Requires { get; init; }
}
