namespace Markwardt.ZombieSurvival;

/// <summary>What a zombie power is called, what researching it costs from the storage and how long it takes.</summary>
public sealed record ZombiePowerDef
{
    public required ZombiePower Power { get; init; }

    public required string Name { get; init; }

    public required string Description { get; init; }

    public required Dictionary<string, int> Cost { get; init; }

    /// <summary>Gets the seconds of lab work the research takes.</summary>
    public required float Seconds { get; init; }
}
