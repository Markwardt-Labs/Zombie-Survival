namespace Markwardt.ZombieSurvival;

/// <summary>The achievements and the pure rule for which of them a snapshot of the counters unlocks.</summary>
public static class AchievementCatalog
{
    public static IReadOnlyList<Achievement> All { get; } =
    [
        new() { Id = "first_blood", Name = "First Blood", Description = "Put down your first zombie.", Stat = PlayStat.Kills, Target = 1 },
        new() { Id = "centurion", Name = "Centurion", Description = "Put down 100 zombies.", Stat = PlayStat.Kills, Target = 100 },
        new() { Id = "reaper", Name = "Reaper", Description = "Put down 1000 zombies.", Stat = PlayStat.Kills, Target = 1000 },
        new() { Id = "pack_rat", Name = "Pack Rat", Description = "Search 50 containers.", Stat = PlayStat.Searched, Target = 50 },
        new() { Id = "tinkerer", Name = "Tinkerer", Description = "Make 25 things at the base.", Stat = PlayStat.Crafted, Target = 25 },
        new() { Id = "home_sweet_home", Name = "Home Sweet Home", Description = "Make a building your base.", Stat = PlayStat.BaseSet, Target = 1 },
        new() { Id = "connected", Name = "Connected", Description = "Connect a source to the base.", Stat = PlayStat.Connected, Target = 1 },
        new() { Id = "neighbourhood_watch", Name = "Neighbourhood Watch", Description = "Hold three outposts at once.", Stat = PlayStat.Outposts, Target = 3 },
        new() { Id = "underground", Name = "Underground", Description = "Hold a subway station or tunnel junction.", Stat = PlayStat.StationsHeld, Target = 1 },
        new() { Id = "rubble_rouser", Name = "Rubble Rouser", Description = "Clear a blockage on a route.", Stat = PlayStat.BlockagesCleared, Target = 1 },
        new() { Id = "down_the_drain", Name = "Down the Drain", Description = "Cross a tunnel from end to end.", Stat = PlayStat.Tunnels, Target = 1 },
        new() { Id = "bone_collector", Name = "Bone Collector", Description = "Put down 12 kinds of zombie.", Stat = PlayStat.KindsKilled, Target = 12 },
        new() { Id = "complete_collection", Name = "Complete Collection", Description = "Put down every kind of zombie.", Stat = PlayStat.KindsKilled, Target = 18 },
        new() { Id = "champion", Name = "Champion of the City", Description = "Win the final raid.", Stat = PlayStat.FinalRaid, Target = 1 },
        new() { Id = "no_hits", Name = "No Hits Taken", Description = "Survive a horde without anyone taking damage.", Stat = PlayStat.NoHitHordes, Target = 1 },
        new() { Id = "hold_the_line", Name = "Hold the Line", Description = "Repel 5 raids on the base.", Stat = PlayStat.RaidsRepelled, Target = 5 },
        new() { Id = "giant_slayer", Name = "Giant Slayer", Description = "Kill a source guardian.", Stat = PlayStat.ElitesKilled, Target = 1 },
        new() { Id = "liberator", Name = "Liberator", Description = "Free both districts held by enemy survivors.", Stat = PlayStat.CampsFreed, Target = 2 },
        new() { Id = "full_house", Name = "Full House", Description = "Have 8 survivors in the base.", Stat = PlayStat.Survivors, Target = 8 },
        new() { Id = "full_roster", Name = "Full Roster", Description = "Recruit all four specialists.", Stat = PlayStat.Specialists, Target = 4 },
        new() { Id = "fire_team", Name = "Fire Team", Description = "Go out with a party of three survivors.", Stat = PlayStat.PartySize, Target = 3 },
        new() { Id = "good_neighbour", Name = "Good Neighbour", Description = "Finish 10 survivor requests.", Stat = PlayStat.Requests, Target = 10 },
        new() { Id = "bookworm", Name = "Bookworm", Description = "Read 30 different notes.", Stat = PlayStat.Notes, Target = 30 },
        new() { Id = "master_of_one", Name = "Master of One", Description = "Reach level 10 in a skill.", Stat = PlayStat.SkillMax, Target = 10 },
        new() { Id = "jack_of_all_trades", Name = "Jack of All Trades", Description = "Reach 25 skill levels in all.", Stat = PlayStat.SkillTotal, Target = 25 },
        new() { Id = "grand_tour", Name = "Grand Tour", Description = "Visit every district of the city.", Stat = PlayStat.Districts, Target = 8 },
        new() { Id = "marathon", Name = "Marathon", Description = "Walk 10 km.", Stat = PlayStat.Distance, Target = 100 },
        new() { Id = "night_owl", Name = "Night Owl", Description = "Live through 10 nights.", Stat = PlayStat.Nights, Target = 10 },
        new() { Id = "clean_living", Name = "Clean Living", Description = "Drink safe water 10 times.", Stat = PlayStat.SafeWater, Target = 10 },
        new() { Id = "mad_scientist", Name = "Mad Scientist", Description = "Research all 8 zombie powers.", Stat = PlayStat.Powers, Target = 8 },
        new() { Id = "gone_fishing", Name = "Gone Fishing", Description = "Catch 10 fish.", Stat = PlayStat.FishCaught, Target = 10 },
        new() { Id = "forager", Name = "Forager", Description = "Gather from plants, wrecks, rain barrels and snares 25 times.", Stat = PlayStat.Gathered, Target = 25 },
        new() { Id = "mans_best_friend", Name = "Man's Best Friend", Description = "Win the trust of a stray dog.", Stat = PlayStat.DogsBefriended, Target = 1 },
        new() { Id = "builder", Name = "Builder", Description = "Have 10 projects at the base.", Stat = PlayStat.Projects, Target = 10 },
        new() { Id = "master_builder", Name = "Master Builder", Description = "Have 20 projects at the base.", Stat = PlayStat.Projects, Target = 20 },
        new() { Id = "hard_days_work", Name = "A Hard Day's Work", Description = "Put down 500 zombies.", Stat = PlayStat.Kills, Target = 500 },
        new() { Id = "workshop", Name = "Workshop", Description = "Make 100 things at the base.", Stat = PlayStat.Crafted, Target = 100 },
        new() { Id = "scavenger", Name = "Scavenger", Description = "Search 200 containers.", Stat = PlayStat.Searched, Target = 200 },
        new() { Id = "crowded_house", Name = "Crowded House", Description = "Have 12 survivors in the base.", Stat = PlayStat.Survivors, Target = 12 },
        new() { Id = "long_walk", Name = "Long Walk", Description = "Walk 50 km.", Stat = PlayStat.Distance, Target = 500 },
        new() { Id = "night_shift", Name = "Night Shift", Description = "Live through 25 nights.", Stat = PlayStat.Nights, Target = 25 },
        new() { Id = "fortress", Name = "Fortress", Description = "Repel 15 raids on the base.", Stat = PlayStat.RaidsRepelled, Target = 15 },
        new() { Id = "dependable", Name = "Dependable", Description = "Finish 25 survivor requests.", Stat = PlayStat.Requests, Target = 25 },
        new() { Id = "archivist", Name = "Archivist", Description = "Read 60 different notes.", Stat = PlayStat.Notes, Target = 60 },
        new() { Id = "historian", Name = "Historian", Description = "Read 90 different notes.", Stat = PlayStat.Notes, Target = 90 },
        new() { Id = "well_rounded", Name = "Well Rounded", Description = "Reach 40 skill levels in all.", Stat = PlayStat.SkillTotal, Target = 40 },
        new() { Id = "polymath", Name = "Polymath", Description = "Reach level 10 in every skill.", Stat = PlayStat.SkillTotal, Target = 50 },
        new() { Id = "angler", Name = "Angler", Description = "Catch 50 fish.", Stat = PlayStat.FishCaught, Target = 50 },
        new() { Id = "homesteader", Name = "Homesteader", Description = "Gather from plants, wrecks, rain barrels and snares 100 times.", Stat = PlayStat.Gathered, Target = 100 },
        new() { Id = "learning_the_hard_way", Name = "Learning the Hard Way", Description = "Die five times.", Stat = PlayStat.Deaths, Target = 5 },
        new() { Id = "bandit_hunter", Name = "Bandit Hunter", Description = "Put down 25 hostile survivors.", Stat = PlayStat.HostilesKilled, Target = 25 },
        new() { Id = "guardian_bane", Name = "Guardian Bane", Description = "Kill 5 source guardians.", Stat = PlayStat.ElitesKilled, Target = 5 },
        new() { Id = "dedicated", Name = "Dedicated", Description = "Play for 10 hours.", Stat = PlayStat.PlayTime, Target = 60 },
        new() { Id = "network", Name = "Network", Description = "Hold six outposts at once.", Stat = PlayStat.Outposts, Target = 6 },
        new() { Id = "ambush_alley", Name = "Ambush Alley", Description = "Meet five ambushes on a route.", Stat = PlayStat.AmbushesMet, Target = 5 },
        new() { Id = "road_crew", Name = "Road Crew", Description = "Clear five blockages on routes.", Stat = PlayStat.BlockagesCleared, Target = 5 },
        new() { Id = "spit_take", Name = "Spit Take", Description = "Put down 10 spitters.", Stat = PlayStat.SpittersKilled, Target = 10 },
        new() { Id = "sapper_down", Name = "Breach Denied", Description = "Put down 5 sappers.", Stat = PlayStat.SappersKilled, Target = 5 },
        new() { Id = "contractor", Name = "Contractor", Description = "Hand in 5 contract jobs.", Stat = PlayStat.ContractsDone, Target = 5 },
        new() { Id = "reliable_hand", Name = "Reliable Hand", Description = "Hand in 20 contract jobs.", Stat = PlayStat.ContractsDone, Target = 20 },
        new() { Id = "pack_leader", Name = "Pack Leader", Description = "Win the trust of 3 stray dogs.", Stat = PlayStat.DogsBefriended, Target = 3 },
        new() { Id = "horde_breaker", Name = "Horde Breaker", Description = "Survive 10 hordes.", Stat = PlayStat.Hordes, Target = 10 },
        new() { Id = "exterminator", Name = "Exterminator", Description = "Put down 2500 zombies.", Stat = PlayStat.Kills, Target = 2500 },
        new() { Id = "hoarder", Name = "Hoarder", Description = "Search 500 containers.", Stat = PlayStat.Searched, Target = 500 },
        new() { Id = "master_craftsman", Name = "Master Craftsman", Description = "Make 250 things at the base.", Stat = PlayStat.Crafted, Target = 250 },
        new() { Id = "seasoned", Name = "Seasoned", Description = "Live through 50 nights.", Stat = PlayStat.Nights, Target = 50 },
        new() { Id = "trailblazer", Name = "Trailblazer", Description = "Walk 100 km.", Stat = PlayStat.Distance, Target = 1000 },
        new() { Id = "right_hand", Name = "Right Hand", Description = "Recruit two specialists.", Stat = PlayStat.Specialists, Target = 2 },
        new() { Id = "apprentice", Name = "Apprentice", Description = "Reach level 5 in a skill.", Stat = PlayStat.SkillMax, Target = 5 },
        new() { Id = "handyman", Name = "Handyman", Description = "Have 15 projects at the base.", Stat = PlayStat.Projects, Target = 15 },
        new() { Id = "green_thumb", Name = "Green Thumb", Description = "Gather from plants, wrecks, rain barrels and snares 250 times.", Stat = PlayStat.Gathered, Target = 250 },
    ];

    /// <summary>Returns the achievement with an id, or null.</summary>
    public static Achievement? Find(string id)
        => All.FirstOrDefault(a => a.Id == id);

    /// <summary>Returns the achievements a snapshot unlocks that are not unlocked yet.</summary>
    public static List<Achievement> Unlockable(IReadOnlySet<string> unlocked, IReadOnlyDictionary<PlayStat, int> snapshot)
        => All.Where(a => !unlocked.Contains(a.Id) && a.IsMet(snapshot)).ToList();
}
