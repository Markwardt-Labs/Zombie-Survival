namespace Markwardt.ZombieSurvival;

/// <summary>Something the local player can do where they stand.</summary>
public sealed record Interaction
{
    public required string Prompt { get; init; }

    public required Action Primary { get; init; }

    public string? SecondaryPrompt { get; init; }

    public Action? Secondary { get; init; }
}
