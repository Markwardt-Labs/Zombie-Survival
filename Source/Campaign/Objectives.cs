namespace Markwardt.ZombieSurvival;

/// <summary>The catalog of objectives. A tier opens once most of the one before it is done, so there is always something near to aim for.</summary>
public static class Objectives
{
    public static IReadOnlyList<Objective> All { get; } =
    [
        new() { Id = "search3", Name = "Search 3 containers", Stat = ObjectiveStat.Searched, Target = 3, Tier = 1, Reward = new() { ["cloth"] = 3 } },
        new() { Id = "kill5", Name = "Put down 5 zombies", Stat = ObjectiveStat.Kills, Target = 5, Tier = 1, Reward = new() { ["bandage"] = 2 } },
        new() { Id = "clear1", Name = "Clear a building of zombies", Stat = ObjectiveStat.Cleared, Target = 1, Tier = 1, Reward = new() { ["planks"] = 4, ["nails"] = 6 } },
        new() { Id = "craft1", Name = "Make something at the base", Stat = ObjectiveStat.Crafted, Target = 1, Tier = 1, Reward = new() { ["tape"] = 2 } },
        new() { Id = "search12", Name = "Search 12 containers", Stat = ObjectiveStat.Searched, Target = 12, Tier = 2, Reward = new() { ["beans"] = 3, ["water"] = 3 } },
        new() { Id = "kill20", Name = "Put down 20 zombies", Stat = ObjectiveStat.Kills, Target = 20, Tier = 2, Reward = new() { ["painkillers"] = 2, ["bar"] = 3 } },
        new() { Id = "clear3", Name = "Clear 3 buildings", Stat = ObjectiveStat.Cleared, Target = 3, Tier = 2, Reward = new() { ["scrap"] = 8, ["nails"] = 8 } },
        new() { Id = "connect1", Name = "Connect a source to the base", Stat = ObjectiveStat.Connected, Target = 1, Tier = 2, Reward = new() { ["planks"] = 8, ["scrap"] = 6 } },
        new() { Id = "outpost1", Name = "Claim an outpost", Stat = ObjectiveStat.Outposts, Target = 1, Tier = 2, Reward = new() { ["sandbags"] = 4, ["rope"] = 2 } },
        new() { Id = "project1", Name = "Finish a base project", Stat = ObjectiveStat.Projects, Target = 1, Tier = 2, Reward = new() { ["nails"] = 10, ["glue"] = 2 } },
        new() { Id = "recruit1", Name = "Recruit a survivor", Stat = ObjectiveStat.Survivors, Target = 1, Tier = 2, Reward = new() { ["beans"] = 4, ["soup"] = 2 } },
        new() { Id = "horde1", Name = "Survive a horde", Stat = ObjectiveStat.Hordes, Target = 1, Tier = 2, Reward = new() { ["medkit"] = 1, ["adrenaline"] = 1 } },
        new() { Id = "craft8", Name = "Make 8 things at the base", Stat = ObjectiveStat.Crafted, Target = 8, Tier = 3, Reward = new() { ["gears"] = 3, ["electronics"] = 2 } },
        new() { Id = "kill60", Name = "Put down 60 zombies", Stat = ObjectiveStat.Kills, Target = 60, Tier = 3, Reward = new() { ["medkit"] = 1, ["sheet"] = 3 } },
        new() { Id = "clear8", Name = "Clear 8 buildings", Stat = ObjectiveStat.Cleared, Target = 8, Tier = 3, Reward = new() { ["bricks"] = 6, ["sheet"] = 3 } },
        new() { Id = "search30", Name = "Search 30 containers", Stat = ObjectiveStat.Searched, Target = 30, Tier = 3, Reward = new() { ["battery"] = 3, ["electronics"] = 2 } },
        new() { Id = "connect3", Name = "Connect 3 sources", Stat = ObjectiveStat.Connected, Target = 3, Tier = 3, Reward = new() { ["fuel"] = 2, ["chemicals"] = 2 } },
        new() { Id = "outpost3", Name = "Hold 3 outposts", Stat = ObjectiveStat.Outposts, Target = 3, Tier = 3, Reward = new() { ["planks"] = 12, ["nails"] = 12, ["sandbags"] = 6 } },
        new() { Id = "project4", Name = "Finish 4 base projects", Stat = ObjectiveStat.Projects, Target = 4, Tier = 3, Reward = new() { ["scrap"] = 12, ["bricks"] = 6 } },
        new() { Id = "recruit4", Name = "Recruit 4 survivors", Stat = ObjectiveStat.Survivors, Target = 4, Tier = 3, Reward = new() { ["meal"] = 3, ["tea"] = 2 } },
        new() { Id = "group1", Name = "Connect every Group 1 source", Stat = ObjectiveStat.Groups, Target = 2, Tier = 3, Reward = new() { ["medkit"] = 2, ["katana"] = 1 } },
        new() { Id = "kill150", Name = "Put down 150 zombies", Stat = ObjectiveStat.Kills, Target = 150, Tier = 4, Reward = new() { ["sledge"] = 1, ["medkit"] = 2 } },
        new() { Id = "clear20", Name = "Clear 20 buildings", Stat = ObjectiveStat.Cleared, Target = 20, Tier = 4, Reward = new() { ["riotshield"] = 1, ["sheet"] = 6 } },
        new() { Id = "connect6", Name = "Connect 6 sources", Stat = ObjectiveStat.Connected, Target = 6, Tier = 4, Reward = new() { ["fuel"] = 4, ["gears"] = 6, ["electronics"] = 4 } },
        new() { Id = "horde3", Name = "Survive 3 hordes", Stat = ObjectiveStat.Hordes, Target = 3, Tier = 4, Reward = new() { ["adrenaline"] = 2, ["medkit"] = 2 } },
        new() { Id = "recruit8", Name = "Recruit 8 survivors", Stat = ObjectiveStat.Survivors, Target = 8, Tier = 4, Reward = new() { ["meal"] = 6, ["soup"] = 4, ["purified"] = 4 } },
        new() { Id = "group2", Name = "Connect every Group 2 source", Stat = ObjectiveStat.Groups, Target = 3, Tier = 4, Reward = new() { ["radiopart"] = 2, ["lockpick"] = 1, ["medkit"] = 3 } },
        new() { Id = "spec1", Name = "Recruit a specialist", Stat = ObjectiveStat.Specialists, Target = 1, Tier = 5, Reward = new() { ["medkit"] = 2, ["electronics"] = 4 } },
        new() { Id = "group3", Name = "Connect every Group 3 source", Stat = ObjectiveStat.Groups, Target = 4, Tier = 5, Reward = new() { ["battery"] = 4, ["electronics"] = 6, ["adrenaline"] = 2 } },
        new() { Id = "power1", Name = "Build a power project", Stat = ObjectiveStat.PowerProjects, Target = 1, Tier = 5, Reward = new() { ["fuel"] = 3, ["gears"] = 6, ["wire"] = 8 } },
        new() { Id = "infirmary1", Name = "Build the Infirmary", Stat = ObjectiveStat.Infirmary, Target = 1, Tier = 5, Reward = new() { ["medkit"] = 3, ["antiseptic"] = 4 } },
        new() { Id = "lab1", Name = "Build the Laboratory", Stat = ObjectiveStat.Laboratory, Target = 1, Tier = 5, Reward = new() { ["chemicals"] = 6, ["electronics"] = 6, ["meal"] = 4 } },
        new() { Id = "research1", Name = "Research a zombie power", Stat = ObjectiveStat.Powers, Target = 1, Tier = 5, Reward = new() { ["adrenaline"] = 2, ["purified"] = 4 } },
        new() { Id = "connect9", Name = "Connect 9 sources", Stat = ObjectiveStat.Connected, Target = 9, Tier = 5, Reward = new() { ["generatorpart"] = 1, ["gears"] = 8, ["sheet"] = 6 } },
        new() { Id = "kill400", Name = "Put down 400 zombies", Stat = ObjectiveStat.Kills, Target = 400, Tier = 5, Reward = new() { ["bodyarmor"] = 1, ["medkit"] = 3 } },
        new() { Id = "specall", Name = "Recruit all four specialists", Stat = ObjectiveStat.Specialists, Target = 4, Tier = 6, Reward = new() { ["riotgear"] = 1, ["medkit"] = 3, ["adrenaline"] = 3 } },
        new() { Id = "group4", Name = "Connect every Group 4 source", Stat = ObjectiveStat.Groups, Target = 5, Tier = 6, Reward = new() { ["steelplate"] = 1, ["turretkit"] = 1, ["fuel"] = 4 } },
        new() { Id = "research4", Name = "Research 4 zombie powers", Stat = ObjectiveStat.Powers, Target = 4, Tier = 6, Reward = new() { ["medkit"] = 4, ["meal"] = 6, ["tea"] = 4 } },
        new() { Id = "research8", Name = "Research all 8 zombie powers", Stat = ObjectiveStat.Powers, Target = 8, Tier = 6, Reward = new() { ["chainsaw"] = 1, ["medkit"] = 5, ["adrenaline"] = 4 } },
        new() { Id = "power3", Name = "Build the generator, fence and turret", Stat = ObjectiveStat.PowerProjects, Target = 3, Tier = 6, Reward = new() { ["battery"] = 6, ["electronics"] = 8, ["railoil"] = 2 } },
        new() { Id = "heavy2", Name = "Build 2 heavy projects", Stat = ObjectiveStat.HeavyProjects, Target = 2, Tier = 6, Reward = new() { ["sheet"] = 8, ["bricks"] = 10, ["steelplate"] = 1 } },
        new() { Id = "retake1", Name = "Retake a lost outpost", Stat = ObjectiveStat.Retaken, Target = 1, Tier = 6, Reward = new() { ["sandbags"] = 8, ["medkit"] = 2, ["bodyarmor"] = 1 } },
        new() { Id = "beacon1", Name = "Build a beacon part", Stat = ObjectiveStat.BeaconParts, Target = 1, Tier = 6, Reward = new() { ["fuel"] = 4, ["gears"] = 8, ["electronics"] = 8 } },
    ];

    /// <summary>Returns the highest tier open for a set of finished objectives: the first, then each once three quarters of the previous tier are done.</summary>
    public static int OpenTier(IReadOnlySet<string> done)
    {
        int tier = 1;
        int top = All.Max(o => o.Tier);
        while (tier < top)
        {
            List<Objective> inTier = All.Where(o => o.Tier == tier).ToList();
            if (inTier.Count(o => done.Contains(o.Id)) * 4 < inTier.Count * 3)
            {
                break;
            }

            tier++;
        }

        return tier;
    }

    /// <summary>Returns the objectives that are open now and not yet finished.</summary>
    public static IEnumerable<Objective> Open(IReadOnlySet<string> done)
    {
        int tier = OpenTier(done);
        return All.Where(o => o.Tier <= tier && !done.Contains(o.Id));
    }

    /// <summary>Returns the value of a stat from a set of counters.</summary>
    public static int Value(ObjectiveStat stat, IReadOnlyDictionary<ObjectiveStat, int> stats)
        => stats.GetValueOrDefault(stat);

    /// <summary>Returns the objectives that are open and have just been met.</summary>
    public static List<Objective> Met(IReadOnlySet<string> done, IReadOnlyDictionary<ObjectiveStat, int> stats)
        => Open(done).Where(o => Value(o.Stat, stats) >= o.Target).ToList();
}
