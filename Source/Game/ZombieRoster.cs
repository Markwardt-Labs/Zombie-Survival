namespace Markwardt.ZombieSurvival;

/// <summary>Where a zombie is being placed, since each place has its own mix of kinds.</summary>
public enum ZombieSetting
{
    Street,
    Building,
    Horde,
}

/// <summary>Which kinds of zombie exist at each campaign group, how many there are and how strong they are; all pure numbers.</summary>
public static class ZombieRoster
{
    /// <summary>The last group, past which nothing scales further.</summary>
    public static readonly int MaxGroup = 5;

    /// <summary>Returns a group limited to the range that exists.</summary>
    public static int Clamp(int group)
        => Math.Clamp(group, 1, MaxGroup);

    /// <summary>Returns whether a kind is one of the added ones that only turn up later in the campaign.</summary>
    public static bool IsSpecial(ZombieKind kind)
        => kind >= ZombieKind.Riot;

    /// <summary>Returns the first group at which a kind shows up.</summary>
    public static int UnlockGroup(ZombieKind kind)
        => kind switch
        {
            ZombieKind.Riot => 2,
            ZombieKind.Screamer or ZombieKind.Bloater => 3,
            ZombieKind.Crawler or ZombieKind.Burned => 4,
            _ => 1,
        };

    /// <summary>Returns the kinds that can turn up at a group.</summary>
    public static IReadOnlyList<ZombieKind> Pool(int group)
        => Enum.GetValues<ZombieKind>().Where(k => UnlockGroup(k) <= Clamp(group)).ToList();

    /// <summary>Returns how much more health zombies have at a group: about six percent for each group past the first.</summary>
    public static float HealthFactor(int group)
        => 1f + (0.06f * (Clamp(group) - 1));

    /// <summary>Returns how much faster zombies move at a group: about three percent for each group past the first.</summary>
    public static float SpeedFactor(int group)
        => 1f + (0.03f * (Clamp(group) - 1));

    /// <summary>Returns how many more zombies there are at a group: eight percent for each group past the first.</summary>
    public static float DensityFactor(int group)
        => 1f + (0.08f * (Clamp(group) - 1));

    /// <summary>Scales a zombie count for the group, rounding to nearest and never going past the cap unless the count already did.</summary>
    public static int Scale(int count, int group, int cap)
        => Math.Max(count, Math.Min(cap, (int)MathF.Round(count * DensityFactor(group))));

    /// <summary>Returns the share of zombies in a setting that are of the special kinds unlocked so far.</summary>
    public static float SpecialShare(ZombieSetting setting, int group)
    {
        int steps = Clamp(group) - 1;
        return setting switch
        {
            ZombieSetting.Horde => Math.Min(0.42f, steps * 0.1f),
            ZombieSetting.Building => Math.Min(0.26f, steps * 0.065f),
            _ => Math.Min(0.3f, steps * 0.075f),
        };
    }

    /// <summary>Returns the odds among the special kinds; the ones with the most gear or the most fire turn up a little more often.</summary>
    public static float SpecialWeight(ZombieKind kind)
        => kind switch
        {
            ZombieKind.Riot => 3f,
            ZombieKind.Burned => 3f,
            ZombieKind.Screamer or ZombieKind.Bloater or ZombieKind.Crawler => 2f,
            _ => 0f,
        };

    /// <summary>Picks a kind for a setting and group from a roll between zero and one.</summary>
    public static ZombieKind Roll(ZombieSetting setting, int group, float roll)
    {
        float share = SpecialShare(setting, group);
        float clamped = Math.Clamp(roll, 0f, 0.99999f);
        if (clamped < share)
        {
            List<ZombieKind> kinds = Pool(group).Where(IsSpecial).ToList();
            float total = kinds.Sum(SpecialWeight);
            float point = clamped / share * total;
            foreach (ZombieKind kind in kinds)
            {
                point -= SpecialWeight(kind);
                if (point < 0f)
                {
                    return kind;
                }
            }

            return kinds[^1];
        }

        (float runner, float brute) = setting switch
        {
            ZombieSetting.Horde => (0.22f, 0.07f),
            ZombieSetting.Building => (0.15f, 0f),
            _ => (0.18f, 0.03f),
        };
        float basic = (clamped - share) / (1f - share);
        return basic < brute ? ZombieKind.Brute : basic < brute + runner ? ZombieKind.Runner : ZombieKind.Walker;
    }

    /// <summary>Returns whether a kind of zombie wakes up from lying or hiding rather than walking in the open.</summary>
    public static bool Ambushes(ZombieKind kind)
        => kind == ZombieKind.Crawler;
}
