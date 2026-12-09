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
            District.Midtown => [HostileGang.Toll],
            District.Downtown => [HostileGang.Toll, HostileGang.Wardens],
            District.Medical => [HostileGang.Wardens],
            District.Military => [HostileGang.Burners, HostileGang.Wardens],
            District.Industrial => [HostileGang.Burners],
            District.Waterfront => [HostileGang.Toll, HostileGang.Poachers],
            District.OldTown => [HostileGang.Poachers],
            _ => [HostileGang.Poachers],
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

    /// <summary>Returns the stats of a hostile in a gang: poachers are quick and thin, burners and wardens tough, wardens hit lighter and toll crews steady.</summary>
    public static HostileStats Scale(HostileStats stats, HostileGang gang)
        => gang switch
        {
            HostileGang.Toll => stats with { Health = stats.Health * 1.1f, Speed = stats.Speed * 0.95f },
            HostileGang.Poachers => stats with { Health = stats.Health * 0.85f, Speed = stats.Speed * 1.12f },
            HostileGang.Burners => stats with { Health = stats.Health * 1.25f, Speed = stats.Speed * 0.9f, Damage = stats.Damage * 1.1f },
            HostileGang.Wardens => stats with { Health = stats.Health * 1.2f, Damage = stats.Damage * 0.9f },
            _ => stats,
        };

    /// <summary>Returns whether a gang holds the ground it stands on instead of chasing: toll crews and wardens never leave their post for long.</summary>
    public static bool HoldsPost(HostileGang gang)
        => gang is HostileGang.Toll or HostileGang.Wardens;

    /// <summary>Returns the share of health at which a member of a gang that is not guarding a post runs: poachers early, burners and wardens never.</summary>
    public static float FleeShare(HostileGang gang)
        => gang switch
        {
            HostileGang.Poachers => 0.65f,
            HostileGang.Burners or HostileGang.Wardens => 0f,
            _ => 0.5f,
        };

    /// <summary>Returns whether a hostile of a gang runs at this health.</summary>
    public static bool ShouldFlee(HostileGang gang, float health, float maxHealth)
    {
        float share = FleeShare(gang);
        return share > 0f && maxHealth > 0f && health > 0f && health <= maxHealth * share;
    }

    /// <summary>Returns how far a hit member of a gang calls the rest of its band: wardens shout down the whole street.</summary>
    public static float AlertRadius(HostileGang gang)
        => gang == HostileGang.Wardens ? 760f : 520f;

    /// <summary>Returns the name of a gang for docs and logs.</summary>
    public static string NameOf(HostileGang gang)
        => gang switch
        {
            HostileGang.Toll => "Toll crew",
            HostileGang.Poachers => "Poachers",
            HostileGang.Burners => "Burners",
            HostileGang.Wardens => "Rogue wardens",
            _ => "Raiders",
        };
}
