namespace Markwardt.ZombieSurvival;

/// <summary>Something the local player can do where they stand.</summary>
public sealed record Interaction
{
    public required string Prompt { get; init; }

    public required Action Primary { get; init; }

    public string? SecondaryPrompt { get; init; }

    public Action? Secondary { get; init; }

    /// <summary>Gets the action of the brace key, which starts pushing furniture against a door.</summary>
    public Action? Brace { get; init; }

    /// <summary>Gets the action of the remove key, which takes a barricade off a door.</summary>
    public Action? Remove { get; init; }
}
