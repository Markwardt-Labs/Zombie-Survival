namespace Markwardt.ZombieSurvival;

/// <summary>The text of the ending: the epilogue lines, who lived, the final numbers and the credits.</summary>
public sealed record Epilogue
{
    /// <summary>Gets the epilogue lines, 12 to 20 of them.</summary>
    public required IReadOnlyList<string> Lines { get; init; }

    /// <summary>Gets the line that names everyone who was at the base.</summary>
    public required string Survivors { get; init; }

    /// <summary>Gets the final numbers as pairs of a label and a value.</summary>
    public required IReadOnlyList<(string Label, string Value)> Stats { get; init; }

    /// <summary>Gets the line about the achievements.</summary>
    public required string Achievements { get; init; }

    /// <summary>Gets the credits, one line each.</summary>
    public required IReadOnlyList<string> Credits { get; init; }

    /// <summary>Gets the picture shown behind the ending, chosen from how the game went (see <see cref="MenuScenes.Ending"/>).</summary>
    public SceneKind Scene { get; init; } = SceneKind.BeaconLit;

    /// <summary>Gets the seed that paints the picture.</summary>
    public int SceneSeed { get; init; }
}
