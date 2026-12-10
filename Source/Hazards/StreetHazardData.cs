namespace Markwardt.ZombieSurvival;

/// <summary>What has happened to the street hazards, as it is saved and sent to a joining player.</summary>
public sealed record StreetHazardData
{
    /// <summary>Gets the cars whose alarm has run its battery flat.</summary>
    public List<int> Spent { get; init; } = [];

    /// <summary>Gets the puddles of fuel that have burned.</summary>
    public List<int> Burnt { get; init; } = [];

    /// <summary>Gets the spills whose can has been drained.</summary>
    public List<int> Drained { get; init; } = [];

    /// <summary>Gets the seconds left of the alarms ringing now, sent to a joining player only.</summary>
    public Dictionary<int, float> Ringing { get; init; } = [];

    /// <summary>Gets the seconds left of the fires burning now, sent to a joining player only.</summary>
    public Dictionary<int, float> Burning { get; init; } = [];
}
