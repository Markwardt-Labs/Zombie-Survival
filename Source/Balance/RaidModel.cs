namespace Markwardt.ZombieSurvival;

/// <summary>A base at one point of the campaign, described by what the raid rules read: the defense of its projects, its guards, and what draws raiders.</summary>
/// <param name="Name">The name for reports.</param>
/// <param name="Group">The group of sources revealed, which scales the zombies.</param>
/// <param name="Survivors">Everyone on the roster, specialists included.</param>
/// <param name="Guards">The guard strength, where a soldier counts double.</param>
/// <param name="ProjectDefense">The defense of the built projects.</param>
/// <param name="Threat">The threat of the built projects plus one for every claimed outpost.</param>
/// <param name="Sources">The sources connected.</param>
/// <param name="MannedOutposts">The outposts with a keeper.</param>
public sealed record BaseBuild(string Name, int Group, int Survivors, int Guards, int ProjectDefense, int Threat, int Sources, int MannedOutposts)
{
    /// <summary>Gets the defense against an ordinary raid: projects and guards.</summary>
    public int Defense => ProjectDefense + Guards;

    /// <summary>Gets the defense against the final raid, which also counts sources and manned outposts.</summary>
    public int FinalDefense => BeaconPlan.Defense(ProjectDefense, Guards, Sources, MannedOutposts);
}

/// <summary>How a raid went in the pure tick simulation.</summary>
/// <param name="Total">The raiders that came.</param>
/// <param name="Left">The raiders still alive when the raid ended.</param>
/// <param name="Seconds">The seconds it took to put them all down, or the time limit when it did not.</param>
public sealed record RaidOutcome(int Total, int Left, float Seconds)
{
    /// <summary>Gets whether every raider was put down.</summary>
    public bool Held => Left == 0;
}

/// <summary>Models the defense of a base against ordinary raids and the final raid with the real rules, a tick at a time, without players fighting.</summary>
public static class RaidModel
{
    /// <summary>The share of the survivors a sensible player puts on guard duty.</summary>
    public static readonly float GuardShare = 0.5f;

    /// <summary>The share of guards who are soldiers and count double, from one trade in seven.</summary>
    public static readonly float SoldierShare = 1f / 7f;

    /// <summary>The share of the projects a reasonable base has built by a group.</summary>
    public static readonly float BuiltShare = 0.5f;

    /// <summary>Returns the base a reasonable player has when a group is connected: guards on half the survivors, half of the projects built in the order they are bought, and an outpost kept for each one claimed.</summary>
    public static BaseBuild Reasonable(int group)
    {
        List<BaseProject> projects = Built(group).Take((int)MathF.Ceiling(Built(group).Count * BuiltShare)).ToList();
        int outposts = EconomyPlan.OutpostsPerGroup.Take(group).Sum();
        int regular = SurvivorRoster.BaseCapacity + SurvivorRoster.FoodCapacity + outposts;
        int specialists = group >= 3 ? 4 : 0;
        int guards = (int)MathF.Round(regular * GuardShare * (1f + SoldierShare));
        return new BaseBuild($"Reasonable, group {group}", group, regular + specialists, guards, projects.Sum(p => p.Defense), projects.Sum(p => p.Threat) + outposts, SourceCatalog.All.Count(s => s.Group <= group), outposts);
    }

    /// <summary>Returns the base of a player who built every project that adds no defense and put nobody on guard: all the threat and none of the protection.</summary>
    public static BaseBuild Bare(int group)
    {
        List<BaseProject> projects = Built(group).Where(p => p.Defense == 0).ToList();
        int outposts = EconomyPlan.OutpostsPerGroup.Take(group).Sum();
        int regular = SurvivorRoster.BaseCapacity + SurvivorRoster.FoodCapacity + outposts;
        return new BaseBuild($"Bare, group {group}", group, regular, 0, 0, projects.Sum(p => p.Threat) + outposts, SourceCatalog.All.Count(s => s.Group <= group), outposts);
    }

    /// <summary>Returns the base with every project built, half the survivors on guard and every source and outpost held.</summary>
    public static BaseBuild Full()
    {
        int outposts = EconomyPlan.OutpostsPerGroup.Sum();
        int regular = SurvivorRoster.BaseCapacity + SurvivorRoster.FoodCapacity + outposts;
        int guards = (int)MathF.Round(regular * GuardShare * (1f + SoldierShare));
        return new BaseBuild("Fully developed", SourceCatalog.GroupCount, regular + 4, guards, BaseProjects.All.Sum(p => p.Defense), BaseProjects.All.Sum(p => p.Threat) + outposts, SourceCatalog.All.Count, outposts);
    }

    /// <summary>Returns the base that built the three beacon parts and nothing else, with every source connected and a few outposts kept and nobody on guard.</summary>
    public static BaseBuild BareBeacon()
    {
        int outposts = 4;
        List<BaseProject> parts = BaseProjects.All.Where(p => p.Id is "beacontower" or "sirenarray" or "beaconlink").ToList();
        return new BaseBuild("Bare, beacon parts only", SourceCatalog.GroupCount, SurvivorRoster.BaseCapacity + SurvivorRoster.FoodCapacity + outposts, 0, 0, parts.Sum(p => p.Threat) + outposts, SourceCatalog.All.Count, outposts);
    }

    /// <summary>Plays one ordinary raid against a base: the raiders come at once and the defenders put some down every tick until the raid ends.</summary>
    public static RaidOutcome Raid(BaseBuild build, bool playersPresent, RaidType type = RaidType.Standard)
    {
        int total = RaidPlan.Count(build.Threat, build.Group, 1, type);
        int left = total;
        float seconds = 0f;
        while (left > 0 && seconds + RaidPlan.DefenseTick <= RaidPlan.Duration)
        {
            seconds += RaidPlan.DefenseTick;
            left -= Math.Min(left, RaidPlan.Kills(build.Defense, playersPresent, type));
        }

        return new RaidOutcome(total, left, seconds);
    }

    /// <summary>Returns the seconds a base has to spare against a raid of a type: the raid time less the time it took to put every raider down, or minus one when it did not hold.</summary>
    public static float Spare(BaseBuild build, bool playersPresent, RaidType type)
    {
        RaidOutcome outcome = Raid(build, playersPresent, type);
        return outcome.Held ? RaidPlan.Duration - outcome.Seconds : -1f;
    }

    /// <summary>Plays the final raid: the waves come every wave interval, the defenders put down the closest raiders every tick, and the base falls when the time limit is reached with any alive.</summary>
    public static RaidOutcome FinalRaid(BaseBuild build, bool playersPresent)
    {
        int total = BeaconPlan.Count(build.Threat);
        int wave = 0;
        float nextWave = 0f;
        int alive = 0;
        int spawned = 0;
        float clock = 0f;
        float tick = 0f;
        float step = 0.5f;
        while (clock < BeaconPlan.TimeLimit)
        {
            clock += step;
            nextWave -= step;
            if (wave < BeaconPlan.Waves && nextWave <= 0f)
            {
                nextWave = BeaconPlan.WaveInterval;
                int size = BeaconPlan.WaveSize(total, wave);
                alive += size;
                spawned += size;
                wave++;
            }

            tick += step;
            if (tick >= BeaconPlan.DefenseTick && alive > 0)
            {
                tick = 0f;
                alive -= Math.Min(alive, BeaconPlan.Kills(build.FinalDefense, playersPresent));
            }

            if (wave >= BeaconPlan.Waves && alive == 0)
            {
                return new RaidOutcome(spawned, 0, clock);
            }
        }

        return new RaidOutcome(total, alive, BeaconPlan.TimeLimit);
    }

    private static List<BaseProject> Built(int group)
        => EconomyPlan.Purchases.Where(p => p.Group <= group && BaseProjects.Find(p.Id) != null).Select(p => BaseProjects.Find(p.Id)!).ToList();
}
