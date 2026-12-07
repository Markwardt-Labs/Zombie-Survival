namespace Markwardt.ZombieSurvival;

/// <summary>How tough and dangerous each kind of zombie is.</summary>
public sealed record ZombieStats
{
    public required float Health { get; init; }

    public required float Speed { get; init; }

    public required float Damage { get; init; }

    public required float Cooldown { get; init; }

    public required float Detect { get; init; }

    public required float Reach { get; init; }

    public required float DoorDamage { get; init; }

    public required float Resist { get; init; }

    /// <summary>How long the zombie keeps up a chase; stronger zombies are higher and give up later.</summary>
    public required float Tenacity { get; init; }

    /// <summary>Returns the stats of a kind.</summary>
    public static ZombieStats For(ZombieKind kind)
        => kind switch
        {
            ZombieKind.Runner => new ZombieStats { Health = 26, Speed = 70, Damage = 7, Cooldown = 0.95f, Detect = 270, Reach = 15, DoorDamage = 4, Resist = 0f, Tenacity = 0.9f },
            ZombieKind.Brute => new ZombieStats { Health = 150, Speed = 32, Damage = 24, Cooldown = 1.9f, Detect = 200, Reach = 22, DoorDamage = 18, Resist = 0.75f, Tenacity = 2.5f },
            _ => new ZombieStats { Health = 42, Speed = 30, Damage = 9, Cooldown = 1.4f, Detect = 200, Reach = 16, DoorDamage = 6, Resist = 0.1f, Tenacity = 1f },
        };
}
