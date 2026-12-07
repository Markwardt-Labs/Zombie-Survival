namespace Markwardt.ZombieSurvival;

/// <summary>The saved and synced part of the elites: the sources whose guardian is dead.</summary>
public sealed record EliteData
{
    public List<string> Killed { get; init; } = [];
}
