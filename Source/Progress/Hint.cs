namespace Markwardt.ZombieSurvival;

/// <summary>A gentle tip that unlocks once its condition holds and is then kept in the Journal.</summary>
public sealed record Hint
{
    public required string Id { get; init; }

    /// <summary>Gets the short title shown in the Hints page of the Journal.</summary>
    public required string Title { get; init; }

    /// <summary>Gets the full advice.</summary>
    public required string Text { get; init; }

    /// <summary>Gets the condition under which the hint is useful.</summary>
    public required Func<HintContext, bool> When { get; init; }
}
