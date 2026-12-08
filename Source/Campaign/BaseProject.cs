namespace Markwardt.ZombieSurvival;

/// <summary>A building project at the base, unlocked by connecting a source (and often a specialist) and paid for from the base storage.</summary>
public sealed record BaseProject
{
    public required string Id { get; init; }

    public required string Name { get; init; }

    public required string Description { get; init; }

    /// <summary>Gets the source that must be connected before the project can be built.</summary>
    public required SourceKind Requires { get; init; }

    /// <summary>Gets the specialist who must be recruited before the project can be built, or null.</summary>
    public Specialist? NeedsSpecialist { get; init; }

    /// <summary>Gets the id of the project that must be built first, or null.</summary>
    public string? NeedsProject { get; init; }

    /// <summary>Gets the id of a second project that must be built first, or null.</summary>
    public string? AlsoNeedsProject { get; init; }

    public required Dictionary<string, int> Cost { get; init; }

    /// <summary>Gets whether the project is a comfort that the campaign pacing does not count: it is priced from item values and bought when the base can spare the loot.</summary>
    public bool Optional { get; init; }

    /// <summary>Gets whether the project is only offered once the beacon has been won: a sandbox goal for the days after the story.</summary>
    public bool PostVictory { get; init; }

    /// <summary>Gets how much the project helps the base hold out in a raid.</summary>
    public int Defense { get; init; }

    /// <summary>Gets how much the project draws raiders; every upgrade makes raids stronger.</summary>
    public int Threat { get; init; } = 1;
}
