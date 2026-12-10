namespace Markwardt.ZombieSurvival;

/// <summary>A befriended dog: who owns it, whether it guards the base, how long its last meal lasts and how hurt it is.</summary>
public sealed class DogMember
{
    /// <summary>Gets the id, which is the number of the stray it was.</summary>
    public required int Id { get; init; }

    public required DogBreed Breed { get; init; }

    public required string Name { get; init; }

    /// <summary>Gets or sets the name of the player it walks with; empty for a dog at the base.</summary>
    public string Owner { get; set; } = string.Empty;

    /// <summary>Gets or sets whether the dog guards the base gate.</summary>
    public bool AtBase { get; set; }

    /// <summary>Gets or sets the seconds its last meal still lasts; at zero or less it is hungry.</summary>
    public float FedLeft { get; set; } = DogRules.MealSeconds;

    /// <summary>Gets or sets the health.</summary>
    public float Health { get; set; } = DogRules.MaxHealth;

    /// <summary>Gets or sets the seconds a hurt dog has lain, or a negative number for one on its feet.</summary>
    public float DownFor { get; set; } = -1f;

    /// <summary>Gets or sets the seconds left before it is tried to feed a hungry dog from the stash again.</summary>
    public float Retry { get; set; }

    /// <summary>Gets or sets what the dog does while its owner walks on. A dog at the base always follows.</summary>
    public DogCommand Command { get; set; } = DogCommand.Follow;

    /// <summary>Gets whether the dog is too hungry to fight, bark or guard.</summary>
    public bool Hungry => DogRules.IsHungry(FedLeft);
}
