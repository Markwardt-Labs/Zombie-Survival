namespace Markwardt.ZombieSurvival;

/// <summary>What a player is expected to bring to a horde at a point of the campaign: damage a second, how many zombies a swing reaches, the damage of one hit and the share of damage armor stops.</summary>
/// <param name="Dps">The damage a second of the best weapon in reach at that point (a bat or crowbar at the start, an axe or machete in Midtown, guns from Downtown on).</param>
/// <param name="HitFactor">How much faster a crowd goes down than one target does, since a swing or a shot reaches more than one.</param>
/// <param name="HitDamage">The damage of one hit, which decides whether the armor of a zombie stops it (<see cref="ZombieStats.HeavyHit"/>).</param>
/// <param name="Armor">The share of the damage taken that worn armor stops.</param>
public sealed record PlayerPower(float Dps, float HitFactor, float HitDamage, float Armor);

/// <summary>A pure estimate of how much a horde costs a player, in health points, from the stats of its zombies: the time it takes to put each one down times what the zombies in contact do in that time. A player has <see cref="PlayerHealth"/> health, so the cost divided by it is the load.</summary>
public static class HordePower
{
    /// <summary>The health of a player.</summary>
    public static readonly float PlayerHealth = 100f;

    /// <summary>How many zombies are on a player at the same time in the open street, when the player has no wall, door or chokepoint to hold them off.</summary>
    public static readonly float Contact = 2.5f;

    /// <summary>The share of a zombie's blows that land, since knockback, stagger and wind-ups spoil most of them.</summary>
    public static readonly float Exposure = 0.3f;

    private static readonly PlayerPower[] players =
    [
        new(34f, 1.5f, 20f, 0f),
        new(44f, 1.6f, 30f, 0.15f),
        new(60f, 1.5f, 32f, 0.2f),
        new(70f, 1.5f, 34f, 0.25f),
        new(110f, 1.4f, 36f, 0.42f),
        new(118f, 1.4f, 38f, 0.45f),
        new(120f, 1.4f, 40f, 0.46f),
        new(125f, 1.4f, 42f, 0.48f),
    ];

    /// <summary>Returns the power of a player in a district tier (0 for the first district): the weapons and armor the base projects, the loot of that district and the pacing of <see cref="EconomyModel"/> (groups connected at about 45, 95, 165, 255 and 540 minutes) put in reach.</summary>
    public static PlayerPower PlayerAt(int tier)
        => players[Math.Clamp(tier, 0, players.Length - 1)];

    /// <summary>Returns the health points one zombie of a kind costs a player of a power: the seconds it takes to kill (its health over the damage a second, with light hits cut by its armor) times its damage a second, the zombies in contact and the share of blows that land, less the armor the player wears.</summary>
    public static float Cost(ZombieKind kind, int group, PlayerPower player)
    {
        ZombieStats stats = ZombieStats.For(kind, group);
        float landed = Math.Max(0.15f, stats.Absorb(player.HitDamage) / player.HitDamage);
        float seconds = stats.Health / (player.Dps * player.HitFactor * landed);
        return seconds * (stats.Damage / stats.Cooldown) * Contact * Exposure * (1f - player.Armor);
    }

    /// <summary>Returns the load of a horde: the health points its zombies cost together over the health of a player, where the zombies that are not active count half since they join the fight late and one by one.</summary>
    public static float Load(IReadOnlyList<ZombieKind> kinds, int group, PlayerPower player, float activeShare)
    {
        float cost = 0f;
        foreach (ZombieKind kind in kinds)
        {
            cost += Cost(kind, group, player);
        }

        return cost * (0.5f + (0.5f * Math.Clamp(activeShare, 0f, 1f))) / PlayerHealth;
    }

    /// <summary>Replaces the costliest zombies of a horde with walkers until its load is within a limit, so a roll of heavy kinds never goes past what the tier calls for. The count stays the same, and the first zombie (a leader) is kept.</summary>
    public static List<ZombieKind> Trim(IReadOnlyList<ZombieKind> kinds, int group, PlayerPower player, float activeShare, float maxLoad)
    {
        List<ZombieKind> result = [.. kinds];
        float walker = Cost(ZombieKind.Walker, group, player);
        while (Load(result, group, player, activeShare) > maxLoad)
        {
            int worst = -1;
            float worstCost = walker + 0.01f;
            for (int i = 1; i < result.Count; i++)
            {
                float cost = Cost(result[i], group, player);
                if (cost > worstCost)
                {
                    worst = i;
                    worstCost = cost;
                }
            }

            if (worst < 0)
            {
                break;
            }

            result[worst] = ZombieKind.Walker;
        }

        return result;
    }
}
