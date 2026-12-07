namespace Markwardt.ZombieSurvival;

/// <summary>One thing that can be made at the base.</summary>
public sealed record Recipe
{
    public required string Output { get; init; }

    public int Count { get; init; } = 1;

    public required Dictionary<string, int> Inputs { get; init; }

    /// <summary>Gets the base project that must be built, or null for recipes any base can do.</summary>
    public string? Station { get; init; }

    /// <summary>Gets the special source that must be connected for the recipe, or null when none is needed.</summary>
    public SourceKind? Source { get; init; }

    /// <summary>Gets how many engineers must be working at the base, for advanced recipes.</summary>
    public int Engineers { get; init; }

    /// <summary>Gets a stable id for the recipe.</summary>
    public string Id => Output;
}
