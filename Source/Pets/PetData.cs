namespace Markwardt.ZombieSurvival;

/// <summary>The saved and synced form of the pets of the game. Every field has a default, so a save made before pets existed loads with none.</summary>
public sealed record PetData
{
    /// <summary>Gets the befriended pets.</summary>
    public List<PetSave> Members { get; init; } = [];

    /// <summary>Gets the ids of every stray that was ever befriended, so it never turns up again.</summary>
    public List<int> Befriended { get; init; } = [];
}

/// <summary>The stored form of one pet.</summary>
public sealed record PetSave
{
    public int Id { get; init; }

    public string Species { get; init; } = nameof(PetSpecies.Cat);

    public int Variant { get; init; }

    public string Name { get; init; } = string.Empty;

    public string Owner { get; init; } = string.Empty;

    public string Befriender { get; init; } = string.Empty;

    public bool AtBase { get; init; }
}
