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

        // Goals of the later systems: skills, requests, notes, routes, districts, enemies and the long game. Rewards grow with the tier.
        new() { Id = "note1", Name = "Read a found note", Stat = ObjectiveStat.Notes, Target = 1, Tier = 2, Reward = new() { ["tape"] = 2, ["cloth"] = 2 } },
        new() { Id = "walk1", Name = "Walk 1 km through the city", Stat = ObjectiveStat.Distance, Target = 10, Tier = 2, Reward = new() { ["water"] = 2, ["bar"] = 2 } },
        new() { Id = "skill3", Name = "Reach level 3 in any skill", Stat = ObjectiveStat.SkillMax, Target = 3, Tier = 3, Reward = new() { ["bandage"] = 3, ["tape"] = 3 } },
        new() { Id = "request1", Name = "Finish a survivor request", Stat = ObjectiveStat.Requests, Target = 1, Tier = 3, Reward = new() { ["scrap"] = 6, ["gears"] = 2 } },
        new() { Id = "night1", Name = "Live through a night", Stat = ObjectiveStat.Nights, Target = 1, Tier = 3, Reward = new() { ["battery"] = 2, ["beans"] = 3 } },
        new() { Id = "district3", Name = "Visit 3 districts", Stat = ObjectiveStat.Districts, Target = 3, Tier = 3, Reward = new() { ["fuel"] = 1, ["wire"] = 4 } },
        new() { Id = "skill5", Name = "Reach level 5 in any skill", Stat = ObjectiveStat.SkillMax, Target = 5, Tier = 4, Reward = new() { ["adrenaline"] = 1, ["medkit"] = 1 } },
        new() { Id = "elite1", Name = "Kill a source guardian", Stat = ObjectiveStat.ElitesKilled, Target = 1, Tier = 4, Reward = new() { ["medkit"] = 2, ["sheet"] = 4 } },
        new() { Id = "notes10", Name = "Read 10 notes", Stat = ObjectiveStat.Notes, Target = 10, Tier = 4, Reward = new() { ["radiopart"] = 1, ["battery"] = 3 } },
        new() { Id = "party1", Name = "Take a survivor along as a party member", Stat = ObjectiveStat.PartySize, Target = 1, Tier = 4, Reward = new() { ["bandage"] = 4, ["beans"] = 4 } },
        new() { Id = "night3", Name = "Live through 3 nights", Stat = ObjectiveStat.Nights, Target = 3, Tier = 4, Reward = new() { ["meal"] = 3, ["tea"] = 2 } },
        new() { Id = "station1", Name = "Hold a station or tunnel junction", Stat = ObjectiveStat.StationsHeld, Target = 1, Tier = 5, Reward = new() { ["sandbags"] = 4, ["planks"] = 8, ["nails"] = 8 } },
        new() { Id = "block1", Name = "Clear a route blockage", Stat = ObjectiveStat.BlockagesCleared, Target = 1, Tier = 5, Reward = new() { ["medkit"] = 2, ["rope"] = 3 } },
        new() { Id = "raid1", Name = "Repel a raid on the base", Stat = ObjectiveStat.RaidsRepelled, Target = 1, Tier = 5, Reward = new() { ["sandbags"] = 6, ["medkit"] = 1 } },
        new() { Id = "district5", Name = "Visit 5 districts", Stat = ObjectiveStat.Districts, Target = 5, Tier = 5, Reward = new() { ["fuel"] = 2, ["electronics"] = 3 } },
        new() { Id = "hostile15", Name = "Put down 15 hostile survivors", Stat = ObjectiveStat.HostilesKilled, Target = 15, Tier = 5, Reward = new() { ["bodyarmor"] = 1, ["medkit"] = 2 } },
        new() { Id = "kinds8", Name = "Put down 8 kinds of zombie", Stat = ObjectiveStat.KindsKilled, Target = 8, Tier = 5, Reward = new() { ["adrenaline"] = 2, ["gears"] = 4 } },
        new() { Id = "safe10", Name = "Drink safe water 10 times", Stat = ObjectiveStat.SafeWater, Target = 10, Tier = 5, Reward = new() { ["purified"] = 4, ["tea"] = 3 } },
        new() { Id = "request5", Name = "Finish 5 survivor requests", Stat = ObjectiveStat.Requests, Target = 5, Tier = 5, Reward = new() { ["electronics"] = 4, ["medkit"] = 2 } },
        new() { Id = "skill8", Name = "Reach level 8 in any skill", Stat = ObjectiveStat.SkillMax, Target = 8, Tier = 6, Reward = new() { ["adrenaline"] = 3, ["medkit"] = 3 } },
        new() { Id = "party3", Name = "Travel with a party of three", Stat = ObjectiveStat.PartySize, Target = 3, Tier = 6, Reward = new() { ["bodyarmor"] = 1, ["meal"] = 6 } },
        new() { Id = "elite4", Name = "Kill 4 source guardians", Stat = ObjectiveStat.ElitesKilled, Target = 4, Tier = 6, Reward = new() { ["steelplate"] = 1, ["medkit"] = 3 } },
        new() { Id = "walk5", Name = "Walk 5 km", Stat = ObjectiveStat.Distance, Target = 50, Tier = 6, Reward = new() { ["fuel"] = 3, ["tea"] = 4 } },
        new() { Id = "tunnel1", Name = "Cross a tunnel from end to end", Stat = ObjectiveStat.Tunnels, Target = 1, Tier = 6, Reward = new() { ["battery"] = 4, ["sandbags"] = 4 } },
        new() { Id = "nohit1", Name = "Survive a horde without a scratch", Stat = ObjectiveStat.NoHitHordes, Target = 1, Tier = 6, Reward = new() { ["adrenaline"] = 3, ["medkit"] = 3 } },
        new() { Id = "kill800", Name = "Put down 800 zombies", Stat = ObjectiveStat.Kills, Target = 800, Tier = 7, Reward = new() { ["riotgear"] = 1, ["medkit"] = 4, ["adrenaline"] = 3 } },
        new() { Id = "skill10", Name = "Master a skill (level 10)", Stat = ObjectiveStat.SkillMax, Target = 10, Tier = 7, Reward = new() { ["steelplate"] = 1, ["medkit"] = 4, ["adrenaline"] = 3 } },
        new() { Id = "skilltotal25", Name = "Reach 25 skill levels in all", Stat = ObjectiveStat.SkillTotal, Target = 25, Tier = 7, Reward = new() { ["medkit"] = 4, ["electronics"] = 8, ["purified"] = 6 } },
        new() { Id = "request10", Name = "Finish 10 survivor requests", Stat = ObjectiveStat.Requests, Target = 10, Tier = 7, Reward = new() { ["generatorpart"] = 1, ["gears"] = 10, ["sheet"] = 8 } },
        new() { Id = "notes30", Name = "Read 30 notes", Stat = ObjectiveStat.Notes, Target = 30, Tier = 7, Reward = new() { ["radiopart"] = 2, ["battery"] = 6, ["tea"] = 6 } },
        new() { Id = "station3", Name = "Hold 3 stations or junctions", Stat = ObjectiveStat.StationsHeld, Target = 3, Tier = 7, Reward = new() { ["sandbags"] = 10, ["sheet"] = 8, ["bricks"] = 10 } },
        new() { Id = "block5", Name = "Clear 5 route blockages", Stat = ObjectiveStat.BlockagesCleared, Target = 5, Tier = 7, Reward = new() { ["medkit"] = 4, ["rope"] = 6, ["fuel"] = 4 } },
        new() { Id = "raid5", Name = "Repel 5 raids", Stat = ObjectiveStat.RaidsRepelled, Target = 5, Tier = 7, Reward = new() { ["turretkit"] = 1, ["sandbags"] = 12, ["medkit"] = 3 } },
        new() { Id = "hostile40", Name = "Put down 40 hostile survivors", Stat = ObjectiveStat.HostilesKilled, Target = 40, Tier = 7, Reward = new() { ["riotshield"] = 1, ["bodyarmor"] = 1, ["medkit"] = 4 } },
        new() { Id = "kinds12", Name = "Put down 12 kinds of zombie", Stat = ObjectiveStat.KindsKilled, Target = 12, Tier = 7, Reward = new() { ["adrenaline"] = 4, ["gears"] = 8, ["electronics"] = 6 } },
        new() { Id = "elite8", Name = "Kill 8 source guardians", Stat = ObjectiveStat.ElitesKilled, Target = 8, Tier = 7, Reward = new() { ["steelplate"] = 2, ["medkit"] = 5 } },
        new() { Id = "district7", Name = "Visit 7 districts", Stat = ObjectiveStat.Districts, Target = 7, Tier = 7, Reward = new() { ["fuel"] = 4, ["battery"] = 6, ["sheet"] = 6 } },
        new() { Id = "project12", Name = "Finish 12 base projects", Stat = ObjectiveStat.Projects, Target = 12, Tier = 7, Reward = new() { ["sheet"] = 10, ["bricks"] = 12, ["gears"] = 8 } },
        new() { Id = "night10", Name = "Live through 10 nights", Stat = ObjectiveStat.Nights, Target = 10, Tier = 7, Reward = new() { ["meal"] = 8, ["soup"] = 6, ["purified"] = 6 } },
        new() { Id = "district8", Name = "Visit every district", Stat = ObjectiveStat.Districts, Target = 8, Tier = 8, Reward = new() { ["railoil"] = 2, ["battery"] = 8, ["medkit"] = 5 } },
        new() { Id = "tunnel5", Name = "Cross 5 tunnels", Stat = ObjectiveStat.Tunnels, Target = 5, Tier = 8, Reward = new() { ["battery"] = 8, ["rope"] = 8, ["adrenaline"] = 4 } },
        new() { Id = "camp2", Name = "Free both districts held by the enemy", Stat = ObjectiveStat.CampsFreed, Target = 2, Tier = 8, Reward = new() { ["riotgear"] = 1, ["steelplate"] = 1, ["medkit"] = 6 } },
        new() { Id = "ambush5", Name = "Weather 5 ambushes on the routes", Stat = ObjectiveStat.AmbushesMet, Target = 5, Tier = 8, Reward = new() { ["medkit"] = 5, ["sandbags"] = 12, ["wire"] = 12 } },
        new() { Id = "horde10", Name = "Survive 10 hordes", Stat = ObjectiveStat.Hordes, Target = 10, Tier = 8, Reward = new() { ["chainsaw"] = 1, ["adrenaline"] = 5, ["medkit"] = 5 } },
        new() { Id = "skilltotal40", Name = "Reach 40 skill levels in all", Stat = ObjectiveStat.SkillTotal, Target = 40, Tier = 8, Reward = new() { ["medkit"] = 6, ["adrenaline"] = 5, ["purified"] = 8 } },
        new() { Id = "walk20", Name = "Walk 20 km", Stat = ObjectiveStat.Distance, Target = 200, Tier = 8, Reward = new() { ["fuel"] = 6, ["tea"] = 8, ["meal"] = 8 } },
        new() { Id = "request20", Name = "Finish 20 survivor requests", Stat = ObjectiveStat.Requests, Target = 20, Tier = 8, Reward = new() { ["turretkit"] = 1, ["generatorpart"] = 1, ["electronics"] = 10 } },
        new() { Id = "kill1500", Name = "Put down 1500 zombies", Stat = ObjectiveStat.Kills, Target = 1500, Tier = 8, Reward = new() { ["chainsaw"] = 1, ["bodyarmor"] = 2, ["medkit"] = 6 } },
        new() { Id = "safe50", Name = "Drink safe water 50 times", Stat = ObjectiveStat.SafeWater, Target = 50, Tier = 8, Reward = new() { ["purified"] = 12, ["medkit"] = 4 } },
        new() { Id = "elite15", Name = "Kill every source guardian", Stat = ObjectiveStat.ElitesKilled, Target = 15, Tier = 9, Reward = new() { ["steelplate"] = 3, ["riotgear"] = 1, ["medkit"] = 8 } },
        new() { Id = "kinds16", Name = "Put down every kind of zombie", Stat = ObjectiveStat.KindsKilled, Target = 16, Tier = 9, Reward = new() { ["chainsaw"] = 1, ["adrenaline"] = 6, ["medkit"] = 6 } },
        new() { Id = "skilltotal50", Name = "Master all five skills", Stat = ObjectiveStat.SkillTotal, Target = 50, Tier = 9, Reward = new() { ["steelplate"] = 2, ["medkit"] = 8, ["adrenaline"] = 8 } },
        new() { Id = "kill3000", Name = "Put down 3000 zombies", Stat = ObjectiveStat.Kills, Target = 3000, Tier = 9, Reward = new() { ["chainsaw"] = 1, ["riotgear"] = 1, ["steelplate"] = 2, ["medkit"] = 8 } },
        new() { Id = "raid15", Name = "Repel 15 raids", Stat = ObjectiveStat.RaidsRepelled, Target = 15, Tier = 9, Reward = new() { ["turretkit"] = 2, ["steelplate"] = 2, ["sandbags"] = 20 } },
        new() { Id = "nohit5", Name = "Survive 5 hordes without a scratch", Stat = ObjectiveStat.NoHitHordes, Target = 5, Tier = 9, Reward = new() { ["bodyarmor"] = 2, ["adrenaline"] = 8, ["medkit"] = 8 } },
        new() { Id = "hostile100", Name = "Put down 100 hostile survivors", Stat = ObjectiveStat.HostilesKilled, Target = 100, Tier = 9, Reward = new() { ["riotgear"] = 1, ["bodyarmor"] = 2, ["medkit"] = 8 } },
        new() { Id = "notes60", Name = "Read every note", Stat = ObjectiveStat.Notes, Target = 60, Tier = 9, Reward = new() { ["radiopart"] = 4, ["battery"] = 12, ["electronics"] = 12 } },
        new() { Id = "walk50", Name = "Walk 50 km", Stat = ObjectiveStat.Distance, Target = 500, Tier = 9, Reward = new() { ["railoil"] = 4, ["fuel"] = 10, ["meal"] = 12 } },
        new() { Id = "finalraid", Name = "Win the final raid", Stat = ObjectiveStat.FinalRaid, Target = 1, Tier = 9, Reward = new() { ["chainsaw"] = 1, ["riotgear"] = 1, ["steelplate"] = 3, ["medkit"] = 10 } },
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

    /// <summary>Returns the objectives that are open now and not yet finished, the lowest tier first.</summary>
    public static IEnumerable<Objective> Open(IReadOnlySet<string> done)
    {
        int tier = OpenTier(done);
        return All.Where(o => o.Tier <= tier && !done.Contains(o.Id)).OrderBy(o => o.Tier);
    }

    /// <summary>Returns the value of a stat from a set of counters.</summary>
    public static int Value(ObjectiveStat stat, IReadOnlyDictionary<ObjectiveStat, int> stats)
        => stats.GetValueOrDefault(stat);

    /// <summary>Returns the objectives that are open and have just been met.</summary>
    public static List<Objective> Met(IReadOnlySet<string> done, IReadOnlyDictionary<ObjectiveStat, int> stats)
        => Open(done).Where(o => Value(o.Stat, stats) >= o.Target).ToList();
}
