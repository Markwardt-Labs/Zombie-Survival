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

    /// <summary>Returns whether a kind belongs to one of the later districts: it never comes from the group based pool, only from <see cref="DistrictPool"/> or an elite plan.</summary>
    public static bool IsDistrictKind(ZombieKind kind)
        => kind >= ZombieKind.Stalker;

    /// <summary>Returns how much denser the zombies are in a district: nothing in the first two, then ten percent more for each district, at most sixty percent.</summary>
    public static float DistrictDensity(District district)
        => district <= District.Midtown ? 1f : Math.Min(1.6f, 1f + (0.1f * ((int)district - 1)));

    /// <summary>Returns the share of special kinds in a later district for a setting, before the campaign group adds to it; the first two districts have none of their own.</summary>
    public static float DistrictShare(ZombieSetting setting, District district)
    {
        if (district <= District.Midtown)
        {
            return 0f;
        }

        float basic = 0.3f + (0.04f * ((int)district - (int)District.Downtown));
        return setting switch
        {
            ZombieSetting.Horde => Math.Min(0.75f, basic * 1.2f),
            ZombieSetting.Building => basic * 0.8f,
            _ => basic,
        };
    }

    /// <summary>Returns the special kinds a district has and the odds among them. The first two districts keep the group based pool, the others have their own kinds from the start. Warden is never in a pool, and a hive mother never joins a horde.</summary>
    public static IReadOnlyList<(ZombieKind Kind, float Weight)> DistrictPool(District district, int group)
        => district switch
        {
            District.Suburbs or District.Midtown => Pool(group).Where(IsSpecial).Select(k => (k, SpecialWeight(k))).Where(p => p.Item2 > 0f).ToList(),
            District.Downtown => [(ZombieKind.Stalker, 3f), (ZombieKind.Screamer, 2f), (ZombieKind.Howler, 0.8f), (ZombieKind.Prowler, 1f), (ZombieKind.Lurker, 1.2f), (ZombieKind.Swarmer, 1.2f), (ZombieKind.Bellringer, 0.8f)],
            District.Medical => [(ZombieKind.Crawler, 3f), (ZombieKind.Bloater, 2f), (ZombieKind.Burned, 2f), (ZombieKind.Spitter, 1.6f), (ZombieKind.Sludge, 0.8f), (ZombieKind.Rotter, 1.2f), (ZombieKind.Miasma, 1f), (ZombieKind.Shroud, 1f), (ZombieKind.Orderly, 1.2f)],
            District.Military => [(ZombieKind.Soldier, 3f), (ZombieKind.Drowned, 2f), (ZombieKind.Sapper, 1f), (ZombieKind.Mauler, 0.8f), (ZombieKind.Juggernaut, 0.5f), (ZombieKind.Shroud, 0.7f), (ZombieKind.Pitcher, 0.7f), (ZombieKind.Welder, 0.6f)],
            District.Industrial => [(ZombieKind.Brute, 3f), (ZombieKind.HiveMother, 0.6f), (ZombieKind.Sapper, 1.8f), (ZombieKind.Spitter, 1f), (ZombieKind.Sludge, 1f), (ZombieKind.Mauler, 1.2f), (ZombieKind.Rotter, 0.8f), (ZombieKind.Miasma, 0.8f), (ZombieKind.Juggernaut, 0.5f), (ZombieKind.Pitcher, 1f), (ZombieKind.Gnawer, 1f), (ZombieKind.Welder, 1.2f)],
            District.Waterfront => [(ZombieKind.Swimmer, 3f), (ZombieKind.Grinder, 1f), (ZombieKind.Ripper, 0.9f), (ZombieKind.Prowler, 0.8f), (ZombieKind.Lurker, 0.8f), (ZombieKind.Swarmer, 1f), (ZombieKind.Gnawer, 0.8f), (ZombieKind.Angler, 1.2f)],
            _ => [(ZombieKind.Revenant, 1f), (ZombieKind.Ripper, 0.7f), (ZombieKind.Howler, 0.6f), (ZombieKind.Prowler, 0.8f), (ZombieKind.Lurker, 1f), (ZombieKind.Swarmer, 1.2f), (ZombieKind.Juggernaut, 0.4f), (ZombieKind.Bellringer, 1f)],
        };

    /// <summary>Returns the first group at which a kind shows up.</summary>
    public static int UnlockGroup(ZombieKind kind)
        => kind switch
        {
            ZombieKind.Riot => 2,
            ZombieKind.Screamer or ZombieKind.Bloater => 3,
            ZombieKind.Crawler or ZombieKind.Burned => 4,
            ZombieKind.Stalker => 3,
            ZombieKind.Soldier or ZombieKind.Drowned or ZombieKind.HiveMother or ZombieKind.Sapper => 4,
            ZombieKind.Spitter => 3,
            ZombieKind.Howler => 3,
            ZombieKind.Ripper => 4,
            ZombieKind.Prowler or ZombieKind.Sludge or ZombieKind.Lurker or ZombieKind.Rotter => 3,
            ZombieKind.Mauler or ZombieKind.Miasma => 4,
            ZombieKind.Swarmer => 3,
            ZombieKind.Juggernaut => 5,
            ZombieKind.Pitcher => 3,
            ZombieKind.Bellringer or ZombieKind.Shroud or ZombieKind.Gnawer or ZombieKind.Welder => 4,
            ZombieKind.Angler or ZombieKind.Orderly => 3,
            ZombieKind.Swimmer or ZombieKind.Grinder or ZombieKind.Revenant or ZombieKind.Warden => 5,
            _ => 1,
        };

    /// <summary>Returns the kinds that can turn up at a group.</summary>
    public static IReadOnlyList<ZombieKind> Pool(int group)
        => Enum.GetValues<ZombieKind>().Where(k => !IsDistrictKind(k) && UnlockGroup(k) <= Clamp(group)).ToList();

    /// <summary>Returns how much more health zombies have at a group: about six percent for each group past the first.</summary>
    public static float HealthFactor(int group)
        => 1f + (0.06f * (Clamp(group) - 1));

    /// <summary>The player's walking speed in pixels per second, which the zombie speeds are set against.</summary>
    public static readonly float PlayerWalk = 84f;

    /// <summary>The player's sprinting speed in pixels per second.</summary>
    public static readonly float PlayerSprint = 136f;

    /// <summary>Keeps a zombie's speed in its band after the per zombie and per group scaling: a slow zombie never quite reaches walking pace (at most 80), a fast one stays between 92 and 126, above walking and below sprinting.</summary>
    public static float LimitSpeed(float baseSpeed, float kindSpeed)
        => kindSpeed > PlayerWalk ? Math.Clamp(baseSpeed, 92f, 126f) : Math.Min(baseSpeed, 80f);

    /// <summary>Returns how much faster zombies move at a group: about three percent for each group past the first.</summary>
    public static float SpeedFactor(int group)
        => 1f + (0.03f * (Clamp(group) - 1));

    /// <summary>Returns how many more zombies there are at a group: eight percent for each group past the first.</summary>
    public static float DensityFactor(int group)
        => 1f + (0.08f * (Clamp(group) - 1));

    /// <summary>Scales a zombie count for the group, rounding to nearest and never going past the cap unless the count already did.</summary>
    public static int Scale(int count, int group, int cap)
        => Math.Max(count, Math.Min(cap, (int)MathF.Round(count * DensityFactor(group))));

    /// <summary>Scales a zombie count for the group and for how dense the district is; the first two districts scale exactly as <see cref="Scale(int, int, int)"/>.</summary>
    public static int Scale(int count, int group, int cap, District district)
    {
        float density = DistrictDensity(district);
        return Math.Max(count, Math.Min((int)MathF.Round(cap * density), (int)MathF.Round(count * DensityFactor(group) * density)));
    }

    /// <summary>Scales a zombie count for the group, the district and the number of players: the co-op factor (<see cref="CoopRules.ZombieFactor(int)"/>) multiplies the group density and the cap alike. One player scales exactly as <see cref="Scale(int, int, int, District)"/>, and the result is never below it.</summary>
    public static int Scale(int count, int group, int cap, District district, int players)
    {
        int single = Scale(count, group, cap, district);
        if (players <= 1)
        {
            return single;
        }

        float density = DistrictDensity(district);
        int ceiling = CoopRules.ScaleCap((int)MathF.Round(cap * density), players);
        int dense = (int)MathF.Round(count * DensityFactor(group) * density * CoopRules.ZombieFactor(players), MidpointRounding.AwayFromZero);
        return Math.Max(single, Math.Max(CoopRules.Scale(count, players), Math.Min(ceiling, dense)));
    }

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

    /// <summary>Picks a kind for a setting, a district and a group from a roll between zero and one. The first two districts roll exactly as <see cref="Roll(ZombieSetting, int, float)"/>.</summary>
    public static ZombieKind Roll(District district, ZombieSetting setting, int group, float roll)
    {
        if (district <= District.Midtown)
        {
            return Roll(setting, group, roll);
        }

        float share = Math.Max(DistrictShare(setting, district), SpecialShare(setting, group));
        float clamped = Math.Clamp(roll, 0f, 0.99999f);
        if (clamped < share)
        {
            List<(ZombieKind Kind, float Weight)> pool = DistrictPool(district, group).Where(p => setting != ZombieSetting.Horde || p.Kind is not (ZombieKind.HiveMother or ZombieKind.Lurker or ZombieKind.Gnawer)).ToList();
            float point = clamped / share * pool.Sum(p => p.Weight);
            foreach ((ZombieKind kind, float weight) in pool)
            {
                point -= weight;
                if (point < 0f)
                {
                    return kind;
                }
            }

            return pool[^1].Kind;
        }

        float runner = setting switch
        {
            ZombieSetting.Horde => 0.22f,
            ZombieSetting.Building => 0.15f,
            _ => 0.18f,
        };
        return (clamped - share) / (1f - share) < runner ? ZombieKind.Runner : ZombieKind.Walker;
    }

    /// <summary>Returns whether a kind of zombie wakes up from lying or hiding rather than walking in the open.</summary>
    public static bool Ambushes(ZombieKind kind)
        => kind is ZombieKind.Crawler or ZombieKind.Stalker or ZombieKind.Swimmer or ZombieKind.Lurker or ZombieKind.Gnawer;

    /// <summary>Returns whether an ambusher waits out of sight, as a stalker does in the dark, instead of lying where it can be seen.</summary>
    public static bool HidesInDark(ZombieKind kind)
        => kind == ZombieKind.Stalker;

    /// <summary>Returns how close a player has to come before a dormant zombie of a kind rises; a stalker also reacts to a flashlight from much further away.</summary>
    public static float WakeRadius(ZombieKind kind, bool hidden, bool flashlight)
        => kind switch
        {
            ZombieKind.Stalker => flashlight ? 150f : 72f,
            ZombieKind.Swimmer => 84f,
            ZombieKind.Lurker => 44f,
            ZombieKind.Gnawer => 58f,
            ZombieKind.Crawler => 52f,
            _ => hidden ? 40f : 48f,
        };

    /// <summary>Returns the kind whose figure is painted for a kind: the spitter and the sapper reuse the walker's frames and differ in outfit and tint.</summary>
    public static ZombieKind LookKind(ZombieKind kind)
        => kind switch { ZombieKind.Spitter or ZombieKind.Sapper or ZombieKind.Ripper or ZombieKind.Sludge or ZombieKind.Lurker => ZombieKind.Walker, ZombieKind.Rotter => ZombieKind.Bloater, ZombieKind.Mauler => ZombieKind.Brute, ZombieKind.Howler => ZombieKind.Screamer, ZombieKind.Prowler or ZombieKind.Swarmer => ZombieKind.Runner, ZombieKind.Miasma => ZombieKind.Bloater, ZombieKind.Juggernaut => ZombieKind.Brute, ZombieKind.Pitcher or ZombieKind.Bellringer or ZombieKind.Shroud or ZombieKind.Gnawer or ZombieKind.Welder or ZombieKind.Angler or ZombieKind.Orderly => ZombieKind.Walker, _ => kind };

    /// <summary>The kinds that are drawn on a figure they share with another kind, each with anatomy or gear of its own.</summary>
    public static readonly ZombieKind[] MutatedKinds = [ZombieKind.Spitter, ZombieKind.Sapper, ZombieKind.Ripper, ZombieKind.Sludge, ZombieKind.Lurker, ZombieKind.Rotter, ZombieKind.Mauler, ZombieKind.Howler, ZombieKind.Prowler];

    /// <summary>Returns the anatomy or gear a kind is drawn with on top of the figure it shares (see <see cref="FigureLook.Mutation"/>), or 0 when its own figure is enough.</summary>
    public static int MutationOf(ZombieKind kind)
        => kind switch
        {
            ZombieKind.Spitter => 1,
            ZombieKind.Sapper => 2,
            ZombieKind.Ripper => 3,
            ZombieKind.Sludge => 4,
            ZombieKind.Lurker => 5,
            ZombieKind.Rotter => 6,
            ZombieKind.Mauler => 7,
            ZombieKind.Howler => 8,
            ZombieKind.Prowler => 9,
            ZombieKind.Pitcher => 10,
            ZombieKind.Bellringer => 11,
            ZombieKind.Shroud => 12,
            ZombieKind.Gnawer => 13,
            ZombieKind.Juggernaut => 14,
            ZombieKind.Welder => 15,
            ZombieKind.Angler => 16,
            ZombieKind.Orderly => 17,
            _ => 0,
        };

    /// <summary>The four kinds of the bosses round, each drawn on the walker with a mutation of its own (<see cref="MutationOf"/>): the pitcher with a sack of rubble, the bellringer with a hand bell, the shroud wrapped in plastic sheeting and the gnawer with worn claws and a coat of dust.</summary>
    public static readonly ZombieKind[] BossMutatedKinds = [ZombieKind.Pitcher, ZombieKind.Bellringer, ZombieKind.Shroud, ZombieKind.Gnawer];

    /// <summary>The three kinds of round fifteen, each drawn on the walker with a mutation of its own: the welder with a mask, apron, gas bottle and torch, the angler with waders, a sou'wester and a long boat hook, and the orderly with a smock, a cap and an IV stand.</summary>
    public static readonly ZombieKind[] DistrictMutatedKinds = [ZombieKind.Welder, ZombieKind.Angler, ZombieKind.Orderly];

    /// <summary>Returns the body build a kind always has (the lurker is long limbed), or null when its variant decides.</summary>
    public static int? BuildOf(ZombieKind kind)
        => kind == ZombieKind.Lurker ? 6 : null;

    /// <summary>Returns the outfit a kind always wears (scrubs for a spitter, hi-vis for a sapper), or null when its district decides.</summary>
    public static int? OutfitOf(ZombieKind kind)
        => kind switch
        {
            ZombieKind.Spitter => 1,
            ZombieKind.Sapper => 3,
            ZombieKind.Ripper => 5,
            ZombieKind.Sludge => 11,
            ZombieKind.Lurker => 12,
            ZombieKind.Orderly => 1,
            _ => null,
        };

    /// <summary>Returns the color the figure of a kind is multiplied by: a sickly green for a spitter, a dusty orange for a sapper, white for the rest.</summary>
    public static Color Tint(ZombieKind kind)
        => kind switch
        {
            ZombieKind.Spitter => new Color(0.74f, 1f, 0.58f),
            ZombieKind.Sapper => new Color(1f, 0.82f, 0.62f),
            ZombieKind.Howler => new Color(0.78f, 0.74f, 1f),
            ZombieKind.Ripper => new Color(1f, 0.7f, 0.66f),
            ZombieKind.Prowler => new Color(0.5f, 0.52f, 0.66f),
            ZombieKind.Sludge => new Color(0.66f, 0.78f, 0.5f),
            ZombieKind.Lurker => new Color(0.74f, 0.78f, 0.74f),
            ZombieKind.Rotter => new Color(0.84f, 0.86f, 0.5f),
            ZombieKind.Mauler => new Color(1f, 0.66f, 0.6f),
            ZombieKind.Swarmer => new Color(0.86f, 0.78f, 0.6f),
            ZombieKind.Miasma => new Color(0.9f, 0.92f, 0.46f),
            ZombieKind.Juggernaut => new Color(0.62f, 0.64f, 0.7f),
            ZombieKind.Pitcher => new Color(0.94f, 0.86f, 0.76f),
            ZombieKind.Bellringer => new Color(0.84f, 0.8f, 0.92f),
            ZombieKind.Shroud => new Color(0.82f, 0.9f, 0.92f),
            ZombieKind.Gnawer => new Color(0.72f, 0.7f, 0.66f),
            ZombieKind.Welder => new Color(0.92f, 0.86f, 0.78f),
            ZombieKind.Angler => new Color(0.78f, 0.9f, 0.92f),
            ZombieKind.Orderly => new Color(0.9f, 0.96f, 0.96f),
            _ => Colors.White,
        };

    /// <summary>Returns how many zombies a lead of a kind brings with it: swarmers come in packs of three to five from a roll between zero and one, everything else alone.</summary>
    public static int PackSize(ZombieKind kind, float roll)
        => kind == ZombieKind.Swarmer ? 3 + (int)MathF.Floor(Math.Clamp(roll, 0f, 0.999f) * 3f) : 1;

    /// <summary>Returns the factor on how far a zombie notices a player: a stalker sees a flashlight twice as far.</summary>
    public static float DetectFactor(ZombieKind kind, bool flashlight)
        => kind == ZombieKind.Stalker && flashlight ? 2f : 1f;

    /// <summary>Returns the factor on speed a kind has in a kind of zone: a drowned zombie is half as fast again in the water of the sewers, a swimmer a quarter in the large sewer.</summary>
    public static float WaterSpeed(ZombieKind kind, ZoneKind zone, AccessType access)
    {
        if (zone != ZoneKind.Tunnel)
        {
            return 1f;
        }

        return kind switch
        {
            ZombieKind.Drowned when access is AccessType.Sewer or AccessType.LargeSewer => 1.5f,
            ZombieKind.Swimmer when access == AccessType.LargeSewer => 1.25f,
            _ => 1f,
        };
    }
}
