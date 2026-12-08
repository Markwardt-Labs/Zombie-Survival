namespace Markwardt.ZombieSurvival;

/// <summary>The pure rules of the alarm beacon and the final raid.</summary>
public static class BeaconPlan
{
    public static readonly int Waves = 8;

    public static readonly float WaveInterval = 30f;

    /// <summary>The seconds the base has to put down the whole raid before the remaining zombies overrun it.</summary>
    public static readonly float TimeLimit = 540f;

    public static readonly float DefenseTick = 10f;

    /// <summary>The share of the storage lost when the base is overrun.</summary>
    public static readonly float OverrunLoss = 0.35f;

    /// <summary>Returns whether the beacon can be activated: every part built and no raid under way.</summary>
    public static string? Blocker(IEnumerable<string> built, BeaconPhase phase)
    {
        if (phase == BeaconPhase.Won)
        {
            return "The city is already safe";
        }

        if (phase == BeaconPhase.Raid)
        {
            return "The raid is under way";
        }

        return BaseProjects.BeaconCount(built) >= 3 ? null : "Build the beacon tower, the siren array and the power link first";
    }

    /// <summary>Returns the size of the raid: the whole city comes, more the more the base has grown, and more for every player past the first (<see cref="CoopRules"/>).</summary>
    public static int Count(int threat, int players = 1)
        => CoopRules.Scale(Math.Min(160, 70 + (4 * threat)), players);

    /// <summary>Returns how many zombies a wave holds.</summary>
    public static int WaveSize(int total, int wave)
        => wave >= Waves - 1 ? total - (total / Waves * (Waves - 1)) : total / Waves;

    /// <summary>Returns the defense of the base in the final raid: project defense, guards, every connected source and every manned outpost.</summary>
    public static int Defense(int projectDefense, int guards, int connectedSources, int mannedOutposts)
        => projectDefense + guards + (2 * connectedSources) + mannedOutposts;

    /// <summary>Returns how many zombies the defenders put down in a tick; players fighting take over part of the work.</summary>
    public static int Kills(int defense, bool playersPresent)
    {
        int strength = playersPresent ? defense * 2 / 3 : defense;
        return strength <= 0 ? 0 : strength / 12;
    }

    /// <summary>Returns how often a kind turns up in the raid: walkers and runners the most, a hive mother rarely and the warden never.</summary>
    public static float Weight(ZombieKind kind)
        => kind switch
        {
            ZombieKind.Walker => 4f,
            ZombieKind.Runner => 2f,
            ZombieKind.HiveMother => 0.3f,
            ZombieKind.Warden => 0f,
            _ => 1f,
        };

    /// <summary>Returns a zombie kind of the raid: every kind there is, with walkers and runners the most common.</summary>
    public static ZombieKind Roll(float roll)
    {
        ZombieKind[] kinds = Enum.GetValues<ZombieKind>();
        float[] weights = kinds.Select(Weight).ToArray();
        float pick = Math.Clamp(roll, 0f, 0.9999f) * weights.Sum();
        for (int i = 0; i < kinds.Length; i++)
        {
            pick -= weights[i];
            if (pick < 0f)
            {
                return kinds[i];
            }
        }

        return kinds[^1];
    }
}
