namespace Markwardt.ZombieSurvival;

/// <summary>A building project at the base, unlocked by connecting a source and paid for from the base storage.</summary>
public sealed record BaseProject
{
    public required string Id { get; init; }

    public required string Name { get; init; }

    public required string Description { get; init; }

    /// <summary>Gets the source that must be connected before the project can be built.</summary>
    public required SourceKind Requires { get; init; }

    public required Dictionary<string, int> Cost { get; init; }

    /// <summary>Gets how much the project helps the base hold out in a raid.</summary>
    public int Defense { get; init; }

    /// <summary>Gets how much the project draws raiders; every upgrade makes raids stronger.</summary>
    public int Threat { get; init; } = 1;
}
