namespace Markwardt.ZombieSurvival;

/// <summary>Rolls the <see cref="HordeSpec"/> of a horde from the world seed, the number of the horde and the time it is called, so a world gives the same hordes for the same play and every one differs from the last.</summary>
public static class HordeSpecs
{
    /// <summary>The kinds that never come in a horde: a hive mother cannot walk and a lurker or a gnawer lies in wait.</summary>
    private static readonly ZombieKind[] never = [ZombieKind.HiveMother, ZombieKind.Lurker, ZombieKind.Warden, ZombieKind.Gnawer];

    private static readonly ZombieKind[] packKinds = [ZombieKind.Swarmer, ZombieKind.Prowler, ZombieKind.Crawler, ZombieKind.Runner, ZombieKind.Burned, ZombieKind.Stalker, ZombieKind.Swimmer, ZombieKind.Ripper];

    private static readonly ZombieKind[] leaderKinds = [ZombieKind.Brute, ZombieKind.Riot, ZombieKind.Soldier, ZombieKind.Revenant, ZombieKind.Mauler, ZombieKind.Bloater, ZombieKind.Screamer, ZombieKind.Howler, ZombieKind.Bellringer];

    /// <summary>Returns the kinds a horde of a district may hold at a group: the group pool and the pool of the district, without the ones that cannot join a horde.</summary>
    public static List<ZombieKind> Allowed(District district, int group)
    {
        HashSet<ZombieKind> kinds = [.. ZombieRoster.Pool(group), .. ZombieRoster.DistrictPool(district, group).Select(p => p.Kind)];
        kinds.ExceptWith(never);
        return [.. kinds.OrderBy(k => (int)k)];
    }

    /// <summary>Rolls a horde. The count comes from the range of the tier, a little more at night and less in a storm, then the difficulty and the players scale it, and the cap on horde zombies alive (<see cref="HordeScaling.MaxAlive"/> for one player) limits it. One in four to three in four of the zombies are active.</summary>
    public static HordeSpec Roll(int seed, int index, int seconds, HordeProfile profile, District district, int players, bool night, bool storm, DifficultyRules difficulty)
    {
        SeededRandom random = SeededRandom.From(seed, index, seconds, 0x486F7264);
        List<ZombieKind> allowed = Allowed(district, profile.Group);
        float u = MathF.Pow(random.Float(), 1.4f);
        float weather = (night ? 1.15f : 1f) * (storm ? 0.85f : 1f);
        int count = Math.Max(1, (int)MathF.Round((profile.MinCount + ((profile.MaxCount - profile.MinCount) * u)) * weather));
        count = difficulty.Zombies(count);
        count = CoopRules.Scale(count, players);
        count = Math.Min(count, CoopRules.ScaleCap(HordeScaling.MaxAlive, players));

        float[] kindWeights = [.. profile.KindWeights];
        if (!PackAvailable(allowed))
        {
            kindWeights[(int)HordeKind.Pack] = 0f;
        }

        HordeKind kind = (HordeKind)random.Weighted(kindWeights);
        float share = random.Range(HordeSpec.MinActiveShare, HordeSpec.MaxActiveShare);
        int active = Math.Clamp((int)MathF.Round(count * share), (int)MathF.Ceiling(count * HordeSpec.MinActiveShare), (int)MathF.Floor(count * HordeSpec.MaxActiveShare));
        active = Math.Max(1, active);

        List<ZombieKind> kinds = Compose(kind, district, profile.Group, count, random);
        bool leader = random.Chance(profile.LeaderChance);
        if (leader && kinds.Count > 0)
        {
            kinds[0] = LeaderKind(allowed, random);
        }

        PlayerPower power = HordePower.PlayerAt(profile.Tier);
        float limit = profile.MaxLoad * CoopRules.ZombieFactor(players) * weather * difficulty.ZombieDensity;
        kinds = HordePower.Trim(kinds, profile.Group, power, active / (float)Math.Max(1, count), limit);

        HordeAggression aggression = (HordeAggression)random.Weighted([.. profile.AggressionWeights]);
        HordeArrival arrival = (HordeArrival)random.Weighted([0.2f, 0.2f, 0.3f, 0.1f, 0.2f]);
        HordeCohesion cohesion = (HordeCohesion)random.Weighted([0.25f, 0.5f, 0.25f]);
        int waves = Math.Clamp(1 + random.Weighted([.. HordeScaling.WaveWeights(profile.Tier)]), 1, Math.Max(1, count / 4));
        float gap = random.Range(10f, 25f);
        bool lure = random.Chance(profile.LureChance * (storm ? 1.5f : 1f));
        float lureSeconds = random.Range(20f, 35f);
        float duration = random.Range(profile.DurationMin, profile.DurationMax) + ((waves - 1) * gap) + (lure ? lureSeconds : 0f);

        return new HordeSpec
        {
            Index = index,
            Tier = profile.Tier,
            Group = profile.Group,
            Kind = kind,
            Kinds = kinds,
            Active = active,
            Aggression = aggression,
            Arrival = arrival,
            Cohesion = cohesion,
            Waves = waves,
            WaveGap = gap,
            Lure = lure,
            LureSeconds = lureSeconds,
            HasLeader = leader && kinds.Count > 0,
            Duration = duration,
            Night = night,
            Storm = storm,
        };
    }

    /// <summary>Returns whether the district and group have the small quick kinds a pack is made of.</summary>
    public static bool PackAvailable(IReadOnlyList<ZombieKind> allowed)
        => allowed.Contains(ZombieKind.Swarmer) || allowed.Contains(ZombieKind.Prowler) || allowed.Contains(ZombieKind.Crawler);

    /// <summary>Makes the kinds of a horde of a character: the district roll of <see cref="ZombieRoster.Roll(District, ZombieSetting, int, float)"/> filtered by how well each kind fits, so only kinds that exist at the group and in the district can come out.</summary>
    public static List<ZombieKind> Compose(HordeKind kind, District district, int group, int count, SeededRandom random)
    {
        List<ZombieKind> allowed = Allowed(district, group);
        List<ZombieKind> kinds = new(count);
        for (int i = 0; i < count; i++)
        {
            ZombieKind pick = Fallback(kind, allowed);
            for (int attempt = 0; attempt < 10; attempt++)
            {
                ZombieKind candidate = ZombieRoster.Roll(district, ZombieSetting.Horde, group, random.Float());
                if (allowed.Contains(candidate) && random.Chance(Affinity(kind, candidate)))
                {
                    pick = candidate;
                    break;
                }
            }

            kinds.Add(pick);
        }

        return kinds;
    }

    /// <summary>Returns how likely a kind of zombie is to be taken into a horde of a character, from zero to one.</summary>
    public static float Affinity(HordeKind horde, ZombieKind kind)
    {
        ZombieStats stats = ZombieStats.For(kind);
        return horde switch
        {
            HordeKind.Shamblers => stats.Speed <= 80f ? 1f : 0.08f,
            HordeKind.Stampede => stats.Speed > 85f ? 1f : 0.05f,
            HordeKind.Heavy => stats.Health >= 80f ? 1f : 0.15f,
            HordeKind.Pack => packKinds.Contains(kind) ? 1f : 0.05f,
            _ => 1f,
        };
    }

    /// <summary>Returns the kind a character falls back to when the roll finds none that fits.</summary>
    public static ZombieKind Fallback(HordeKind horde, IReadOnlyList<ZombieKind> allowed)
        => horde switch
        {
            HordeKind.Stampede => ZombieKind.Runner,
            HordeKind.Heavy => ZombieKind.Brute,
            HordeKind.Pack => packKinds.FirstOrDefault(allowed.Contains, ZombieKind.Runner),
            _ => ZombieKind.Walker,
        };

    /// <summary>Picks the kind of the leader of a horde from the tough kinds and the callers that exist in the district at the group; a brute is always possible.</summary>
    public static ZombieKind LeaderKind(IReadOnlyList<ZombieKind> allowed, SeededRandom random)
    {
        List<ZombieKind> options = [.. leaderKinds.Where(allowed.Contains)];
        if (options.Count == 0)
        {
            return ZombieKind.Brute;
        }

        return options[random.Weighted([.. options.Select(k => k == ZombieKind.Brute ? 3f : 1f)])];
    }
}
