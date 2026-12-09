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
            ZombieKind.Runner => new ZombieStats { Health = 26, Speed = 108, Damage = 7, Cooldown = 0.95f, Detect = 270, Reach = 15, DoorDamage = 4, Resist = 0f, Tenacity = 0.9f },
            ZombieKind.Brute => new ZombieStats { Health = 150, Speed = 60, Damage = 24, Cooldown = 1.9f, Detect = 200, Reach = 22, DoorDamage = 18, Resist = 0.75f, Tenacity = 2.5f },
            ZombieKind.Riot => new ZombieStats { Health = 90, Speed = 54, Damage = 14, Cooldown = 1.6f, Detect = 190, Reach = 19, DoorDamage = 8, Resist = 0.7f, Tenacity = 2.0f, Armor = 0.6f },
            ZombieKind.Screamer => new ZombieStats { Health = 30, Speed = 62, Damage = 7, Cooldown = 1.3f, Detect = 330, Reach = 15, DoorDamage = 3, Resist = 0f, Tenacity = 0.8f, Standoff = 150f },
            ZombieKind.Bloater => new ZombieStats { Health = 110, Speed = 44, Damage = 10, Cooldown = 1.8f, Detect = 190, Reach = 20, DoorDamage = 7, Resist = 0.5f, Tenacity = 1.5f },
            ZombieKind.Crawler => new ZombieStats { Health = 34, Speed = 44, Damage = 6, Cooldown = 1.5f, Detect = 220, Reach = 15, DoorDamage = 3, Resist = 0f, Tenacity = 1.2f },
            ZombieKind.Burned => new ZombieStats { Health = 34, Speed = 100, Damage = 9, Cooldown = 1.0f, Detect = 260, Reach = 15, DoorDamage = 4, Resist = 0f, Tenacity = 0.9f },
            ZombieKind.Stalker => new ZombieStats { Health = 38, Speed = 94, Damage = 11, Cooldown = 1.1f, Detect = 150, Reach = 15, DoorDamage = 3, Resist = 0f, Tenacity = 1.0f },
            ZombieKind.Soldier => new ZombieStats { Health = 130, Speed = 62, Damage = 18, Cooldown = 1.5f, Detect = 210, Reach = 19, DoorDamage = 7, Resist = 0.65f, Tenacity = 2.2f, Armor = 0.4f },
            ZombieKind.Drowned => new ZombieStats { Health = 64, Speed = 64, Damage = 8, Cooldown = 1.2f, Detect = 210, Reach = 16, DoorDamage = 4, Resist = 0.2f, Tenacity = 1.2f },
            ZombieKind.HiveMother => new ZombieStats { Health = 240, Speed = 4, Damage = 16, Cooldown = 1.7f, Detect = 260, Reach = 26, DoorDamage = 5, Resist = 0.9f, Tenacity = 3f, Armor = 0.25f },
            ZombieKind.Swimmer => new ZombieStats { Health = 44, Speed = 90, Damage = 8, Cooldown = 1.1f, Detect = 240, Reach = 17, DoorDamage = 3, Resist = 0f, Tenacity = 1.1f },
            ZombieKind.Grinder => new ZombieStats { Health = 260, Speed = 50, Damage = 34, Cooldown = 2.3f, Detect = 190, Reach = 26, DoorDamage = 8, Resist = 0.85f, Tenacity = 3f, Armor = 0.2f },
            ZombieKind.Revenant => new ZombieStats { Health = 120, Speed = 66, Damage = 15, Cooldown = 1.2f, Detect = 230, Reach = 17, DoorDamage = 6, Resist = 0.5f, Tenacity = 2.5f, Armor = 0.3f },
            ZombieKind.Spitter => new ZombieStats { Health = 30, Speed = 64, Damage = 6, Cooldown = 1.4f, Detect = 280, Reach = 15, DoorDamage = 3, Resist = 0f, Tenacity = 0.9f, Standoff = 190f },
            ZombieKind.Sapper => new ZombieStats { Health = 72, Speed = 70, Damage = 11, Cooldown = 1.5f, Detect = 210, Reach = 18, DoorDamage = 30, Resist = 0.4f, Tenacity = 1.8f },
            ZombieKind.Howler => new ZombieStats { Health = 34, Speed = 58, Damage = 6, Cooldown = 1.4f, Detect = 340, Reach = 15, DoorDamage = 3, Resist = 0f, Tenacity = 0.9f, Standoff = 170f },
            ZombieKind.Ripper => new ZombieStats { Health = 52, Speed = 98, Damage = 9, Cooldown = 0.85f, Detect = 240, Reach = 17, DoorDamage = 4, Resist = 0.15f, Tenacity = 1.3f },
            ZombieKind.Prowler => new ZombieStats { Health = 30, Speed = 112, Damage = 8, Cooldown = 0.9f, Detect = 250, Reach = 15, DoorDamage = 3, Resist = 0f, Tenacity = 1.0f },
            ZombieKind.Sludge => new ZombieStats { Health = 84, Speed = 46, Damage = 9, Cooldown = 1.7f, Detect = 180, Reach = 18, DoorDamage = 6, Resist = 0.4f, Tenacity = 1.4f },
            ZombieKind.Lurker => new ZombieStats { Health = 40, Speed = 98, Damage = 12, Cooldown = 1.0f, Detect = 140, Reach = 15, DoorDamage = 4, Resist = 0f, Tenacity = 1.1f },
            ZombieKind.Rotter => new ZombieStats { Health = 58, Speed = 40, Damage = 7, Cooldown = 1.6f, Detect = 170, Reach = 18, DoorDamage = 5, Resist = 0.3f, Tenacity = 1.2f },
            ZombieKind.Mauler => new ZombieStats { Health = 105, Speed = 78, Damage = 21, Cooldown = 1.3f, Detect = 220, Reach = 20, DoorDamage = 14, Resist = 0.5f, Tenacity = 2f },
            ZombieKind.Swarmer => new ZombieStats { Health = 16, Speed = 102, Damage = 5, Cooldown = 0.8f, Detect = 230, Reach = 14, DoorDamage = 2, Resist = 0f, Tenacity = 0.6f },
            ZombieKind.Miasma => new ZombieStats { Health = 76, Speed = 38, Damage = 6, Cooldown = 1.8f, Detect = 170, Reach = 19, DoorDamage = 5, Resist = 0.35f, Tenacity = 1.4f },
            ZombieKind.Juggernaut => new ZombieStats { Health = 190, Speed = 52, Damage = 26, Cooldown = 1.9f, Detect = 200, Reach = 24, DoorDamage = 8, Resist = 0.8f, Tenacity = 3f, Armor = 0.3f },
            ZombieKind.Pitcher => new ZombieStats { Health = 46, Speed = 58, Damage = 12, Cooldown = 3.2f, Detect = 270, Reach = 15, DoorDamage = 3, Resist = 0f, Tenacity = 1.1f, Standoff = 200f },
            ZombieKind.Bellringer => new ZombieStats { Health = 64, Speed = 44, Damage = 7, Cooldown = 1.8f, Detect = 230, Reach = 17, DoorDamage = 4, Resist = 0.25f, Tenacity = 1.4f },
            ZombieKind.Shroud => new ZombieStats { Health = 82, Speed = 40, Damage = 10, Cooldown = 1.8f, Detect = 140, Reach = 17, DoorDamage = 4, Resist = 0.4f, Tenacity = 1.5f },
            ZombieKind.Gnawer => new ZombieStats { Health = 40, Speed = 98, Damage = 12, Cooldown = 1.0f, Detect = 150, Reach = 15, DoorDamage = 5, Resist = 0f, Tenacity = 1.1f },
            ZombieKind.Welder => new ZombieStats { Health = 78, Speed = 56, Damage = 13, Cooldown = 1.5f, Detect = 190, Reach = 18, DoorDamage = 22, Resist = 0.35f, Tenacity = 1.6f },
            ZombieKind.Angler => new ZombieStats { Health = 52, Speed = 52, Damage = 8, Cooldown = 1.7f, Detect = 220, Reach = 36, DoorDamage = 3, Resist = 0f, Tenacity = 1.1f },
            ZombieKind.Orderly => new ZombieStats { Health = 70, Speed = 46, Damage = 8, Cooldown = 1.5f, Detect = 200, Reach = 17, DoorDamage = 4, Resist = 0.25f, Tenacity = 1.4f },
            ZombieKind.Warden => new ZombieStats { Health = 430, Speed = 56, Damage = 36, Cooldown = 2.2f, Detect = 230, Reach = 28, DoorDamage = 8, Resist = 0.9f, Tenacity = 4f, Armor = 0.4f },
            _ => new ZombieStats { Health = 42, Speed = 70, Damage = 9, Cooldown = 1.4f, Detect = 200, Reach = 16, DoorDamage = 6, Resist = 0.1f, Tenacity = 1f },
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
