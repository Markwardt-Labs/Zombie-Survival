namespace Markwardt.ZombieSurvival;

/// <summary>The saved and synced form of the dogs of the game.</summary>
public sealed record DogData
{
    /// <summary>Gets the befriended dogs.</summary>
    public List<DogSave> Members { get; init; } = [];

    /// <summary>Gets the ids of every stray that was ever befriended, so a dog never turns up again.</summary>
    public List<int> Adopted { get; init; } = [];
}

/// <summary>The stored form of one befriended dog.</summary>
public sealed record DogSave
{
    public int Id { get; init; }

    public string Breed { get; init; } = nameof(DogBreed.Mutt);

    public string Name { get; init; } = string.Empty;

    public string Owner { get; init; } = string.Empty;

    public bool AtBase { get; init; }

    public float FedLeft { get; init; } = DogRules.MealSeconds;

    public float Health { get; init; } = DogRules.MaxHealth;

    /// <summary>Gets the seconds a hurt dog has lain, or a negative number for one on its feet.</summary>
    public float DownFor { get; init; } = -1f;

    /// <summary>Gets the name of the <see cref="DogCommand"/>; saves without it follow.</summary>
    public string Command { get; init; } = nameof(DogCommand.Follow);
}
