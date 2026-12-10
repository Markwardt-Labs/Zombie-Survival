namespace Markwardt.ZombieSurvival;

/// <summary>The pure rules of the hostile gangs: which crew a band is, how a gang rides in the variant of a hostile, what it does to the stats and when it runs.</summary>
public static class HostileGangs
{
    /// <summary>The bits of the variant that hold the plain variant, the face and build.</summary>
    public static readonly int VariantBits = 3;

    /// <summary>The share of ambushes and looter bands that are a gang rather than ordinary raiders.</summary>
    public static readonly float GangShare = 0.45f;

    /// <summary>Returns the gang riding in a variant.</summary>
    public static HostileGang Of(int variant)
        => Enum.IsDefined((HostileGang)Math.Clamp(variant >> VariantBits, 0, 255)) ? (HostileGang)(variant >> VariantBits) : HostileGang.None;

    /// <summary>Returns a variant without its gang.</summary>
    public static int Plain(int variant)
        => variant & ((1 << VariantBits) - 1);

    /// <summary>Returns a plain variant joined with a gang.</summary>
    public static int Join(int variant, HostileGang gang)
        => Plain(variant) | ((int)gang << VariantBits);

    /// <summary>Returns the crews that work a district.</summary>
    public static IReadOnlyList<HostileGang> Of(District district)
        => district switch
        {
            District.Midtown => [HostileGang.Toll, HostileGang.Butchers],
            District.Downtown => [HostileGang.Toll, HostileGang.Wardens, HostileGang.Convicts],
            District.Medical => [HostileGang.Wardens, HostileGang.Butchers],
            District.Military => [HostileGang.Burners, HostileGang.Wardens, HostileGang.Convicts],
            District.Industrial => [HostileGang.Burners, HostileGang.Butchers, HostileGang.Convicts],
            District.Waterfront => [HostileGang.Toll, HostileGang.Poachers, HostileGang.Wreckers],
            District.OldTown => [HostileGang.Poachers, HostileGang.Harvesters],
            _ => [HostileGang.Poachers, HostileGang.Harvesters],
        };

    /// <summary>Returns the gang a band is: the camps are held by the same crew every time (burners in the Industrial Zone, poachers in Old Town), an ambush or a looter band is a gang of its district for a share of the bands, from a stable roll of the world seed and the band, and scouts are always the ordinary raiders.</summary>
    public static HostileGang Pick(District district, HostileBandKind kind, int seed, int bandId)
    {
        if (kind == HostileBandKind.Scouts)
        {
            return HostileGang.None;
        }

        if (kind == HostileBandKind.Camp)
        {
            return district switch
            {
                District.Industrial => HostileGang.Burners,
                District.OldTown => HostileGang.Poachers,
                _ => HostileGang.None,
            };
        }

        SeededRandom random = SeededRandom.From(seed, 975, bandId);
        if (!random.Chance(GangShare))
        {
            return HostileGang.None;
        }

        IReadOnlyList<HostileGang> crews = Of(district);
        return crews[random.Int(0, crews.Count)];
    }

    /// <summary>Returns the stats of a hostile in a gang: poachers are quick and thin, burners and wardens tough, wardens hit lighter and toll crews steady; butchers hit hardest, wreckers reach further, convicts are quick and hard to shove and harvesters notice from further off.</summary>
    public static HostileStats Scale(HostileStats stats, HostileGang gang)
        => gang switch
        {
            HostileGang.Toll => stats with { Health = stats.Health * 1.1f, Speed = stats.Speed * 0.95f },
            HostileGang.Poachers => stats with { Health = stats.Health * 0.85f, Speed = stats.Speed * 1.12f },
            HostileGang.Burners => stats with { Health = stats.Health * 1.25f, Speed = stats.Speed * 0.9f, Damage = stats.Damage * 1.1f },
            HostileGang.Wardens => stats with { Health = stats.Health * 1.2f, Damage = stats.Damage * 0.9f },
            HostileGang.Butchers => stats with { Health = stats.Health * 1.1f, Speed = stats.Speed * 0.92f, Damage = stats.Damage * 1.2f },
            HostileGang.Wreckers => stats with { Reach = stats.Reach * 1.2f, Cooldown = stats.Cooldown * 1.1f },
            HostileGang.Convicts => stats with { Speed = stats.Speed * 1.08f, Resist = Math.Min(0.8f, stats.Resist + 0.15f) },
            HostileGang.Harvesters => stats with { Health = stats.Health * 0.95f, Detect = stats.Detect * 1.2f, Reach = stats.Reach * 1.1f },
            _ => stats,
        };

    /// <summary>Returns whether a gang holds the ground it stands on instead of chasing: toll crews and wardens never leave their post for long.</summary>
    public static bool HoldsPost(HostileGang gang)
        => gang is HostileGang.Toll or HostileGang.Wardens;

    /// <summary>Returns the share of health at which a member of a gang that is not guarding a post runs: poachers early, butchers late, burners, wardens and the chain gang never.</summary>
    public static float FleeShare(HostileGang gang)
        => gang switch
        {
            HostileGang.Poachers => 0.65f,
            HostileGang.Burners or HostileGang.Wardens or HostileGang.Convicts => 0f,
            HostileGang.Butchers => 0.35f,
            _ => 0.5f,
        };

    /// <summary>Returns whether a hostile of a gang runs at this health.</summary>
    public static bool ShouldFlee(HostileGang gang, float health, float maxHealth)
    {
        float share = FleeShare(gang);
        return share > 0f && maxHealth > 0f && health > 0f && health <= maxHealth * share;
    }

    /// <summary>Returns what a member of a gang does when the leader of its band falls: burners and the chain gang fly into a rage, whoever holds a post is shaken but stays, and the rest who ever run, run.</summary>
    public static LeaderLoss OnLeaderLost(HostileGang gang, bool guarding)
        => gang is HostileGang.Burners or HostileGang.Convicts ? LeaderLoss.Rage
            : !guarding && FleeShare(gang) > 0f ? LeaderLoss.Flee
            : LeaderLoss.Falter;

    /// <summary>Returns the factor on the walking speed of a hostile in a mood.</summary>
    public static float PaceFactor(HostileMood mood)
        => mood switch { HostileMood.Raging => 1.2f, HostileMood.Faltering => 0.75f, _ => 1f };

    /// <summary>Returns the factor on the seconds between two blows of a hostile in a mood.</summary>
    public static float CooldownFactor(HostileMood mood)
        => mood switch { HostileMood.Raging => 0.7f, HostileMood.Faltering => 1.4f, _ => 1f };

    /// <summary>The seconds one who falters stands shaken before fighting on.</summary>
    public static readonly float ShakenSeconds = 1.8f;

    /// <summary>Returns how far a hit member of a gang calls the rest of its band: wardens shout down the whole street.</summary>
    public static float AlertRadius(HostileGang gang)
        => gang == HostileGang.Wardens ? 760f : 520f;

    /// <summary>Returns the weapons the members of a gang carry, which their face and build pick from; empty for the ordinary raiders, who go by rank.</summary>
    public static IReadOnlyList<string> Arms(HostileGang gang)
        => gang switch
        {
            HostileGang.Toll => ["pipe", "wrench", "rebarclub"],
            HostileGang.Poachers => ["boarspear", "bushknife", "hatchet"],
            HostileGang.Burners => ["axe", "crowbar", "halligan"],
            HostileGang.Wardens => ["policebaton", "tonfa", "baton"],
            HostileGang.Butchers => ["cleaver", "meathook", "bonesaw"],
            HostileGang.Wreckers => ["boathook", "harpoon", "quarterstaff"],
            HostileGang.Convicts => ["shovel", "pickaxe", "bicyclechain"],
            HostileGang.Harvesters => ["pitchfork", "sickle", "billhook"],
            _ => [],
        };

    /// <summary>Returns the extra thing a gang member may be carrying besides the usual drop, or null for ordinary raiders.</summary>
    public static (string Id, int Count)? Keepsake(HostileGang gang)
        => gang switch
        {
            HostileGang.Toll => ("scrap", 3),
            HostileGang.Poachers => ("rabbit", 1),
            HostileGang.Burners => ("fuel", 1),
            HostileGang.Wardens => ("battery", 2),
            HostileGang.Butchers => ("jerky", 3),
            HostileGang.Wreckers => ("rope", 2),
            HostileGang.Convicts => ("lockpick", 1),
            HostileGang.Harvesters => ("pumpkin", 1),
            _ => null,
        };

    /// <summary>Returns the name of a gang for docs and logs.</summary>
    public static string NameOf(HostileGang gang)
        => gang switch
        {
            HostileGang.Toll => "Toll crew",
            HostileGang.Poachers => "Poachers",
            HostileGang.Burners => "Burners",
            HostileGang.Wardens => "Rogue wardens",
            HostileGang.Butchers => "Butchers",
            HostileGang.Wreckers => "Wreckers",
            HostileGang.Convicts => "Chain gang",
            HostileGang.Harvesters => "Harvesters",
            _ => "Raiders",
        };
}
