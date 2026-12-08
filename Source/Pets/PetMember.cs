namespace Markwardt.ZombieSurvival;

/// <summary>A befriended pet: what it is, what it is called and where it stays. It carries no health, hunger or stats.</summary>
public sealed class PetMember
{
    /// <summary>Gets the id, which is the number of the stray it was.</summary>
    public required int Id { get; init; }

    /// <summary>Gets the species.</summary>
    public required PetSpecies Species { get; init; }

    /// <summary>Gets the coat or plumage, below <see cref="PetCatalog.Variants"/>.</summary>
    public required int Variant { get; init; }

    /// <summary>Gets the name.</summary>
    public required string Name { get; init; }

    /// <summary>Gets or sets the name of the player it follows; empty for a pet kept at the base.</summary>
    public string Owner { get; set; } = string.Empty;

    /// <summary>Gets the name of the player who befriended it.</summary>
    public string Befriender { get; init; } = string.Empty;

    /// <summary>Gets or sets whether the pet stays at the base.</summary>
    public bool AtBase { get; set; }
}
