namespace Markwardt.ZombieSurvival;

/// <summary>A long term feat that is unlocked once a counter of the game reaches a target. It is checked against a snapshot of the counters, so it needs nothing of the running game.</summary>
public sealed record Achievement
{
    public required string Id { get; init; }

    public required string Name { get; init; }

    public required string Description { get; init; }

    /// <summary>Gets the counter the feat is measured by.</summary>
    public required PlayStat Stat { get; init; }

    /// <summary>Gets the value of the counter that unlocks it.</summary>
    public required int Target { get; init; }

    /// <summary>Returns whether a snapshot of the counters unlocks it.</summary>
    public bool IsMet(IReadOnlyDictionary<PlayStat, int> snapshot)
        => Value(snapshot) >= Target;

    /// <summary>Returns the counter in a snapshot, never above the target.</summary>
    public int Progress(IReadOnlyDictionary<PlayStat, int> snapshot)
        => Math.Min(Target, Value(snapshot));

    private int Value(IReadOnlyDictionary<PlayStat, int> snapshot)
        => snapshot.GetValueOrDefault(Stat);
}
