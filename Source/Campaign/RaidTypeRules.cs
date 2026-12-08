namespace Markwardt.ZombieSurvival;

/// <summary>The pure rules of the raid types: which one comes by group, hour, weather and the shape of the street, how many raiders it brings, what they are made of and how the defenders fare against them.</summary>
public static class RaidTypeRules
{
    /// <summary>Every type that is not the ordinary raid.</summary>
    public static readonly RaidType[] Special = [RaidType.CrawlerTide, RaidType.ArmoredPush, RaidType.RunnerSwarm, RaidType.TunnelSiege, RaidType.NightRaid, RaidType.ScreamerHorde, RaidType.SpitterVolley];

    /// <summary>The hour night raids start at.</summary>
    public static readonly float NightStart = 20.5f;

    /// <summary>The hour night raids end at.</summary>
    public static readonly float NightEnd = 5.5f;

    /// <summary>Returns whether an hour of the day is dark enough for a night raid.</summary>
    public static bool IsNight(float hour)
        => hour >= NightStart || hour < NightEnd;

    /// <summary>Returns the factor on the raider count of the base formula; the types that bring tougher raiders bring fewer, and crawlers and runners more.</summary>
    public static float CountFactor(RaidType type)
        => type switch
        {
            RaidType.CrawlerTide => 1.1f,
            RaidType.ArmoredPush => 0.7f,
            RaidType.RunnerSwarm => 1.1f,
            RaidType.TunnelSiege => 1f,
            RaidType.NightRaid => 0.9f,
            RaidType.ScreamerHorde => 1f,
            RaidType.SpitterVolley => 0.85f,
            _ => 1f,
        };

    /// <summary>Returns the factor on how many raiders the defenders put down in a tick: low crawlers and fragile runners fall faster, armor and spit hold them up.</summary>
    public static float KillFactor(RaidType type)
        => type switch
        {
            RaidType.CrawlerTide => 1.2f,
            RaidType.ArmoredPush => 0.8f,
            RaidType.RunnerSwarm => 1.1f,
            RaidType.TunnelSiege => 0.95f,
            RaidType.NightRaid => 0.9f,
            RaidType.SpitterVolley => 0.9f,
            _ => 1f,
        };

    /// <summary>Returns how much heavier a type is on the defense than the ordinary raid: its count factor over its kill factor.</summary>
    public static float Load(RaidType type)
        => CountFactor(type) / KillFactor(type);

    /// <summary>Returns the raiders a type brings from the count of the base formula, never fewer than one for a raid that comes.</summary>
    public static int Count(RaidType type, int baseCount)
        => baseCount <= 0 ? 0 : Math.Max(1, (int)MathF.Round(baseCount * CountFactor(type)));

    /// <summary>Returns how many raiders the defenders put down in a tick against a type.</summary>
    public static int Kills(int ordinaryKills, RaidType type)
        => ordinaryKills <= 0 ? 0 : Math.Max(1, (int)MathF.Round(ordinaryKills * KillFactor(type)));

    /// <summary>Returns where the raiders of a type come from.</summary>
    public static RaidApproach Approach(RaidType type)
        => type switch
        {
            RaidType.RunnerSwarm => RaidApproach.BothEnds,
            RaidType.TunnelSiege => RaidApproach.Gates,
            _ => RaidApproach.Front,
        };

    /// <summary>Returns when the raiders of a type arrive: all at once, except that a screamer calls two more waves.</summary>
    public static IReadOnlyList<RaidWave> Waves(RaidType type)
        => type == RaidType.ScreamerHorde ? [new(0f, 0.4f), new(14f, 0.3f), new(32f, 0.3f)] : [new(0f, 1f)];

    /// <summary>Returns the raiders that lead a type: they come with the first wave and are not part of the shares.</summary>
    public static IReadOnlyList<ZombieKind> Leaders(RaidType type, int total)
        => type == RaidType.ScreamerHorde ? (total >= 24 ? [ZombieKind.Screamer, ZombieKind.Screamer] : [ZombieKind.Screamer]) : [];

    /// <summary>Returns what the rest of the raiders of a type are made of: a kind and its share, where no kind means whatever the district rolls.</summary>
    public static IReadOnlyList<(ZombieKind? Kind, float Share)> Mix(RaidType type, int group)
        => type switch
        {
            RaidType.CrawlerTide => [(ZombieKind.Crawler, 0.7f), (ZombieKind.Walker, 0.2f), (null, 0.1f)],
            RaidType.ArmoredPush => group >= 3 ? [(ZombieKind.Riot, 0.35f), (ZombieKind.Soldier, 0.35f), (ZombieKind.Brute, 0.1f), (null, 0.2f)] : [(ZombieKind.Riot, 0.5f), (ZombieKind.Brute, 0.3f), (null, 0.2f)],
            RaidType.RunnerSwarm => group >= 2 ? [(ZombieKind.Runner, 0.7f), (ZombieKind.Burned, 0.1f), (null, 0.2f)] : [(ZombieKind.Runner, 0.8f), (null, 0.2f)],
            RaidType.TunnelSiege => [(ZombieKind.Stalker, 0.2f), (ZombieKind.Crawler, 0.15f), (ZombieKind.Walker, 0.15f), (null, 0.5f)],
            RaidType.NightRaid => [(ZombieKind.Stalker, 0.35f), (ZombieKind.Runner, 0.25f), (null, 0.4f)],
            RaidType.ScreamerHorde => [(ZombieKind.Walker, 0.4f), (null, 0.6f)],
            RaidType.SpitterVolley => [(ZombieKind.Spitter, group >= 4 ? 0.4f : 0.25f), (ZombieKind.Walker, 0.3f), (null, 1f - 0.3f - (group >= 4 ? 0.4f : 0.25f))],
            _ => [(null, 1f)],
        };

    /// <summary>Returns the kinds a raid of a type and a size is made of, a count for each (no kind means the district's ordinary roll); the counts always add up to the total.</summary>
    public static IReadOnlyList<(ZombieKind? Kind, int Count)> Compose(RaidType type, int total, int group)
    {
        List<(ZombieKind? Kind, int Count)> result = [];
        int left = Math.Max(0, total);
        foreach (IGrouping<ZombieKind, ZombieKind> leaders in Leaders(type, total).GroupBy(k => k))
        {
            int amount = Math.Min(left, leaders.Count());
            if (amount > 0)
            {
                result.Add((leaders.Key, amount));
                left -= amount;
            }
        }

        IReadOnlyList<(ZombieKind? Kind, float Share)> mix = Mix(type, group);
        int[] counts = new int[mix.Count];
        float[] remainders = new float[mix.Count];
        int given = 0;
        for (int i = 0; i < mix.Count; i++)
        {
            float exact = left * mix[i].Share;
            counts[i] = (int)MathF.Floor(exact);
            remainders[i] = exact - counts[i];
            given += counts[i];
        }

        foreach (int index in Enumerable.Range(0, mix.Count).OrderByDescending(i => remainders[i]).ThenBy(i => i).Take(left - given))
        {
            counts[index]++;
        }

        for (int i = 0; i < mix.Count; i++)
        {
            if (counts[i] > 0)
            {
                result.Add((mix[i].Kind, counts[i]));
            }
        }

        return result;
    }

    /// <summary>Returns whether a type can come at all: by group, whether it is night and whether the base street has a way down to a tunnel.</summary>
    public static bool Eligible(RaidType type, int group, float hour, bool tunnelGates)
        => type switch
        {
            RaidType.Standard => true,
            RaidType.CrawlerTide or RaidType.RunnerSwarm => group >= 2,
            RaidType.ArmoredPush or RaidType.ScreamerHorde => group >= 3,
            RaidType.TunnelSiege => group >= 3 && tunnelGates,
            RaidType.NightRaid => group >= 2 && IsNight(hour),
            RaidType.SpitterVolley => group >= 4,
            _ => false,
        };

    /// <summary>Returns the weight of each type that can come, from the group, the hour, the weather of the world event and the kind of the last raid, which is less likely to come twice.</summary>
    public static IReadOnlyList<(RaidType Type, float Weight)> Weights(int group, float hour, WorldEventKind weather, bool tunnelGates, RaidType last = RaidType.Standard)
    {
        bool night = IsNight(hour);
        bool wet = WorldEventPlan.Rains(weather) || weather == WorldEventKind.Fog;
        List<(RaidType, float)> list = [(RaidType.Standard, 5f)];
        foreach (RaidType type in Special.Where(t => Eligible(t, group, hour, tunnelGates)))
        {
            float weight = type switch
            {
                RaidType.CrawlerTide => wet ? 3f : 1.5f,
                RaidType.ArmoredPush => night ? 1f : 2f,
                RaidType.RunnerSwarm => night ? 0.8f : 2f,
                RaidType.TunnelSiege => 2.5f,
                RaidType.NightRaid => 6f,
                RaidType.ScreamerHorde => 2f,
                RaidType.SpitterVolley => wet ? 3f : 2f,
                _ => 1f,
            };
            list.Add((type, weight));
        }

        return list.Select(w => (w.Item1, w.Item1 == last && last != RaidType.Standard ? w.Item2 * 0.3f : w.Item2)).ToList();
    }

    /// <summary>Picks the type of the next raid from a roll between zero and one.</summary>
    public static RaidType Choose(int group, float hour, WorldEventKind weather, bool tunnelGates, RaidType last, float roll)
    {
        IReadOnlyList<(RaidType Type, float Weight)> weights = Weights(group, hour, weather, tunnelGates, last);
        float pick = Math.Clamp(roll, 0f, 0.9999f) * weights.Sum(w => w.Weight);
        foreach ((RaidType type, float weight) in weights)
        {
            pick -= weight;
            if (pick < 0f)
            {
                return type;
            }
        }

        return RaidType.Standard;
    }

    /// <summary>Returns the sounds the warning of a type plays, with a volume each: what the survivors hear before the raid, and the only announcement there is.</summary>
    public static IReadOnlyList<(string Sound, float Volume)> Telegraph(RaidType type)
        => type switch
        {
            RaidType.CrawlerTide => [("howlswell", 1f)],
            RaidType.ArmoredPush => [("warhorn", 1f)],
            RaidType.RunnerSwarm => [("sirenwail", 0.9f)],
            RaidType.TunnelSiege => [("rumble", 1f), ("raidhorn", 0.5f)],
            RaidType.NightRaid => [("howlswell", 0.8f), ("raidhorn", 0.6f)],
            RaidType.ScreamerHorde => [("scream", 0.9f), ("raidhorn", 0.6f)],
            RaidType.SpitterVolley => [("hiss", 0.8f), ("raidhorn", 0.7f)],
            _ => [("raidhorn", 1f)],
        };
}
