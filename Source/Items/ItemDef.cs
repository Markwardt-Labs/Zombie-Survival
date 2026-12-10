namespace Markwardt.ZombieSurvival;

/// <summary>Static description of a kind of item.</summary>
public sealed record ItemDef
{
    public required string Id { get; init; }

    public required string Name { get; init; }

    public required ItemKind Kind { get; init; }

    public required string Description { get => KeyBindings.Fill(field); init; }

    public int MaxStack { get; init; } = 1;

    public WeaponStyle Style { get; init; }

    public float Damage { get; init; }

    public float Reach { get; init; }

    public float Cooldown { get; init; }

    public float Knockback { get; init; }

    public int Durability { get; init; }

    /// <summary>Gets the noise of a swing when it is louder than the usual, so zombies notice it from further away; 0 for the usual.</summary>
    public float Loudness { get; init; }

    /// <summary>Gets the share of damage taken that is stopped while the item is in the bag, such as 0.25 for steel plate.</summary>
    public float DamageReduction { get; init; }

    public float Heal { get; init; }

    public float Stamina { get; init; }

    public bool IsWeapon => Kind == ItemKind.Weapon;

    public bool IsTool => Kind == ItemKind.Tool;

    public bool IsUsable => Kind is ItemKind.Medicine or ItemKind.Food;
}
