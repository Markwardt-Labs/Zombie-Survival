namespace Markwardt.ZombieSurvival;

/// <summary>How tough and dangerous each rank of hostile survivor is. This table is the one place to tune them.</summary>
public sealed record HostileStats
{
    public required float Health { get; init; }

    public required float Speed { get; init; }

    public required float Damage { get; init; }

    /// <summary>Gets the seconds between swings.</summary>
    public required float Cooldown { get; init; }

    public required float Reach { get; init; }

    /// <summary>Gets how far away a player is noticed.</summary>
    public required float Detect { get; init; }

    public required float DoorDamage { get; init; }

    /// <summary>Gets the share of knockback that is shrugged off.</summary>
    public required float Resist { get; init; }

    /// <summary>Returns the stats of a rank.</summary>
    public static HostileStats For(HostileKind kind)
        => kind switch
        {
            HostileKind.Leader => new HostileStats { Health = 120, Speed = 48, Damage = 16, Cooldown = 1.4f, Reach = 26, Detect = 260, DoorDamage = 12, Resist = 0.6f },
            HostileKind.Raider => new HostileStats { Health = 55, Speed = 52, Damage = 11, Cooldown = 1.3f, Reach = 24, Detect = 240, DoorDamage = 9, Resist = 0.3f },
            _ => new HostileStats { Health = 38, Speed = 54, Damage = 8, Cooldown = 1.2f, Reach = 22, Detect = 240, DoorDamage = 7, Resist = 0.15f },
        };

    /// <summary>Returns the stats of a rank with the health scaled up for how far the campaign has come, as zombies are.</summary>
    public static HostileStats For(HostileKind kind, int group)
    {
        HostileStats stats = For(kind);
        return stats with { Health = stats.Health * ZombieRoster.HealthFactor(group) };
    }

    /// <summary>Returns the weapon a hostile of a rank and look carries: a gang member carries one of the arms of the gang; otherwise bats and pipes for scouts, machetes and crowbars for raiders, a machete for a leader.</summary>
    public static string WeaponItem(HostileKind kind, int variant)
        => HostileGangs.Arms(HostileGangs.Of(variant)) is { Count: > 0 } arms ? arms[Math.Abs(HostileGangs.Plain(variant)) % arms.Count] : kind switch
        {
            HostileKind.Leader => "machete",
            HostileKind.Raider => variant % 2 == 0 ? "machete" : "crowbar",
            _ => variant % 2 == 0 ? "bat" : "pipe",
        };
}
