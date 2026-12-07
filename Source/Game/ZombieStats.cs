namespace Markwardt.ZombieSurvival;

/// <summary>How tough and dangerous each kind of zombie is.</summary>
public sealed record ZombieStats
{
    /// <summary>The damage of a single hit from which on it counts as heavy and ignores armor.</summary>
    public static readonly float HeavyHit = 24f;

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

    /// <summary>Gets the share of damage that light hits lose to armor, from zero to one; hits of <see cref="HeavyHit"/> or more go through.</summary>
    public float Armor { get; init; }

    /// <summary>Gets the distance a zombie that fights from afar tries to keep from its target, or zero to close in.</summary>
    public float Standoff { get; init; }

    /// <summary>Returns the stats of a kind.</summary>
    public static ZombieStats For(ZombieKind kind)
        => kind switch
        {
            ZombieKind.Runner => new ZombieStats { Health = 26, Speed = 70, Damage = 7, Cooldown = 0.95f, Detect = 270, Reach = 15, DoorDamage = 4, Resist = 0f, Tenacity = 0.9f },
            ZombieKind.Brute => new ZombieStats { Health = 150, Speed = 32, Damage = 24, Cooldown = 1.9f, Detect = 200, Reach = 22, DoorDamage = 18, Resist = 0.75f, Tenacity = 2.5f },
            ZombieKind.Riot => new ZombieStats { Health = 90, Speed = 22, Damage = 14, Cooldown = 1.6f, Detect = 190, Reach = 19, DoorDamage = 8, Resist = 0.7f, Tenacity = 2.0f, Armor = 0.6f },
            ZombieKind.Screamer => new ZombieStats { Health = 30, Speed = 36, Damage = 7, Cooldown = 1.3f, Detect = 330, Reach = 15, DoorDamage = 3, Resist = 0f, Tenacity = 0.8f, Standoff = 150f },
            ZombieKind.Bloater => new ZombieStats { Health = 110, Speed = 18, Damage = 10, Cooldown = 1.8f, Detect = 190, Reach = 20, DoorDamage = 7, Resist = 0.5f, Tenacity = 1.5f },
            ZombieKind.Crawler => new ZombieStats { Health = 34, Speed = 36, Damage = 6, Cooldown = 1.5f, Detect = 220, Reach = 15, DoorDamage = 3, Resist = 0f, Tenacity = 1.2f },
            ZombieKind.Burned => new ZombieStats { Health = 34, Speed = 62, Damage = 9, Cooldown = 1.0f, Detect = 260, Reach = 15, DoorDamage = 4, Resist = 0f, Tenacity = 0.9f },
            _ => new ZombieStats { Health = 42, Speed = 30, Damage = 9, Cooldown = 1.4f, Detect = 200, Reach = 16, DoorDamage = 6, Resist = 0.1f, Tenacity = 1f },
        };

    /// <summary>Returns the stats of a kind with the health scaled up for how far the campaign has come; speed is scaled where it is used.</summary>
    public static ZombieStats For(ZombieKind kind, int group)
    {
        ZombieStats stats = For(kind);
        return stats with { Health = stats.Health * ZombieRoster.HealthFactor(group) };
    }

    /// <summary>Returns the damage left after armor for a hit.</summary>
    public float Absorb(float damage)
        => damage >= HeavyHit ? damage : damage * (1f - Armor);
}
