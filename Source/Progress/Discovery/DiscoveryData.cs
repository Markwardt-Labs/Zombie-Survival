namespace Markwardt.ZombieSurvival;

/// <summary>The saved form of <see cref="Discovery"/>, kept in the save of each player.</summary>
public sealed record DiscoveryData
{
    /// <summary>Gets the names of the flags raised.</summary>
    public List<string> Flags { get; init; } = [];

    /// <summary>Gets the ids of the items ever held.</summary>
    public List<string> Items { get; init; } = [];
}
