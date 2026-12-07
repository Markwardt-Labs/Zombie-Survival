namespace Markwardt.ZombieSurvival;

/// <summary>The achievements and the pure rule for which of them a snapshot of the counters unlocks.</summary>
public static class AchievementCatalog
{
    public static IReadOnlyList<Achievement> All { get; } =
    [
        new() { Id = "first_blood", Name = "First Blood", Description = "Put down your first zombie.", Stat = ObjectiveStat.Kills, Target = 1 },
        new() { Id = "centurion", Name = "Centurion", Description = "Put down 100 zombies.", Stat = ObjectiveStat.Kills, Target = 100 },
        new() { Id = "reaper", Name = "Reaper", Description = "Put down 1000 zombies.", Stat = ObjectiveStat.Kills, Target = 1000 },
        new() { Id = "pack_rat", Name = "Pack Rat", Description = "Search 50 containers.", Stat = ObjectiveStat.Searched, Target = 50 },
        new() { Id = "tinkerer", Name = "Tinkerer", Description = "Make 25 things at the base.", Stat = ObjectiveStat.Crafted, Target = 25 },
        new() { Id = "home_sweet_home", Name = "Home Sweet Home", Description = "Make a building your base.", Stat = ObjectiveStat.BaseSet, Target = 1 },
        new() { Id = "connected", Name = "Connected", Description = "Connect a source to the base.", Stat = ObjectiveStat.Connected, Target = 1 },
        new() { Id = "neighbourhood_watch", Name = "Neighbourhood Watch", Description = "Hold three outposts at once.", Stat = ObjectiveStat.Outposts, Target = 3 },
        new() { Id = "underground", Name = "Underground", Description = "Hold a subway station or tunnel junction.", Stat = ObjectiveStat.StationsHeld, Target = 1 },
        new() { Id = "rubble_rouser", Name = "Rubble Rouser", Description = "Clear a blockage on a route.", Stat = ObjectiveStat.BlockagesCleared, Target = 1 },
        new() { Id = "down_the_drain", Name = "Down the Drain", Description = "Cross a tunnel from end to end.", Stat = ObjectiveStat.Tunnels, Target = 1 },
        new() { Id = "bone_collector", Name = "Bone Collector", Description = "Put down 12 kinds of zombie.", Stat = ObjectiveStat.KindsKilled, Target = 12 },
        new() { Id = "complete_collection", Name = "Complete Collection", Description = "Put down every kind of zombie.", Stat = ObjectiveStat.KindsKilled, Target = 16 },
        new() { Id = "champion", Name = "Champion of the City", Description = "Win the final raid.", Stat = ObjectiveStat.FinalRaid, Target = 1 },
        new() { Id = "no_hits", Name = "No Hits Taken", Description = "Survive a horde without anyone taking damage.", Stat = ObjectiveStat.NoHitHordes, Target = 1 },
        new() { Id = "hold_the_line", Name = "Hold the Line", Description = "Repel 5 raids on the base.", Stat = ObjectiveStat.RaidsRepelled, Target = 5 },
        new() { Id = "giant_slayer", Name = "Giant Slayer", Description = "Kill a source guardian.", Stat = ObjectiveStat.ElitesKilled, Target = 1 },
        new() { Id = "liberator", Name = "Liberator", Description = "Free both districts held by enemy survivors.", Stat = ObjectiveStat.CampsFreed, Target = 2 },
        new() { Id = "full_house", Name = "Full House", Description = "Have 8 survivors in the base.", Stat = ObjectiveStat.Survivors, Target = 8 },
        new() { Id = "full_roster", Name = "Full Roster", Description = "Recruit all four specialists.", Stat = ObjectiveStat.Specialists, Target = 4 },
        new() { Id = "fire_team", Name = "Fire Team", Description = "Go out with a party of three survivors.", Stat = ObjectiveStat.PartySize, Target = 3 },
        new() { Id = "good_neighbour", Name = "Good Neighbour", Description = "Finish 10 survivor requests.", Stat = ObjectiveStat.Requests, Target = 10 },
        new() { Id = "bookworm", Name = "Bookworm", Description = "Read 30 different notes.", Stat = ObjectiveStat.Notes, Target = 30 },
        new() { Id = "master_of_one", Name = "Master of One", Description = "Reach level 10 in a skill.", Stat = ObjectiveStat.SkillMax, Target = 10 },
        new() { Id = "jack_of_all_trades", Name = "Jack of All Trades", Description = "Reach 25 skill levels in all.", Stat = ObjectiveStat.SkillTotal, Target = 25 },
        new() { Id = "grand_tour", Name = "Grand Tour", Description = "Visit every district of the city.", Stat = ObjectiveStat.Districts, Target = 8 },
        new() { Id = "marathon", Name = "Marathon", Description = "Walk 10 km.", Stat = ObjectiveStat.Distance, Target = 100 },
        new() { Id = "night_owl", Name = "Night Owl", Description = "Live through 10 nights.", Stat = ObjectiveStat.Nights, Target = 10 },
        new() { Id = "clean_living", Name = "Clean Living", Description = "Drink safe water 10 times.", Stat = ObjectiveStat.SafeWater, Target = 10 },
        new() { Id = "mad_scientist", Name = "Mad Scientist", Description = "Research all 8 zombie powers.", Stat = ObjectiveStat.Powers, Target = 8 },
        new() { Id = "gone_fishing", Name = "Gone Fishing", Description = "Catch 10 fish.", Stat = ObjectiveStat.FishCaught, Target = 10 },
        new() { Id = "forager", Name = "Forager", Description = "Gather from plants, wrecks, rain barrels and snares 25 times.", Stat = ObjectiveStat.Gathered, Target = 25 },
        new() { Id = "mans_best_friend", Name = "Man's Best Friend", Description = "Win the trust of a stray dog.", Stat = ObjectiveStat.DogsBefriended, Target = 1 },
    ];

    /// <summary>Returns the achievement with an id, or null.</summary>
    public static Achievement? Find(string id)
        => All.FirstOrDefault(a => a.Id == id);

    /// <summary>Returns the achievements a snapshot unlocks that are not unlocked yet.</summary>
    public static List<Achievement> Unlockable(IReadOnlySet<string> unlocked, IReadOnlyDictionary<ObjectiveStat, int> snapshot)
        => All.Where(a => !unlocked.Contains(a.Id) && a.IsMet(snapshot)).ToList();
}
