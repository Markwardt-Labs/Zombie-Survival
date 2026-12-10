namespace Markwardt.ZombieSurvival;

/// <summary>The achievements of the seventh wave.</summary>
internal static class AchievementsSeventh
{
    public static IReadOnlyList<Achievement> All { get; } =
    [
        new() { Id = "long_reach", Name = "Long Reach", Description = "Hold 3 of the weapons from the pitchfork and war hammer to the weighted cane and hedge shears.", Stat = PlayStat.SeventhArms, Target = 3 },
        new() { Id = "odds_and_ends", Name = "Odds and Ends", Description = "Hold all 10 weapons from the pitchfork and war hammer to the weighted cane and hedge shears.", Stat = PlayStat.SeventhArms, Target = 10 },
        new() { Id = "dressed_for_it", Name = "Dressed for It", Description = "Hold 3 of the coats, caps and plates, from the wool cap and oilskin coat to the tire plate.", Stat = PlayStat.SeventhWear, Target = 3 },
        new() { Id = "full_wardrobe", Name = "The Full Wardrobe", Description = "Hold all 10 coats, caps and plates, from the wool cap and oilskin coat to the tire plate.", Stat = PlayStat.SeventhWear, Target = 10 },
        new() { Id = "kettle_on", Name = "Kettle On", Description = "Hold 8 of the teas, pills, stews, ciders and cures, from cough syrup to salt pork.", Stat = PlayStat.SeventhRemedies, Target = 8 },
        new() { Id = "the_apothecary", Name = "The Apothecary", Description = "Hold all 15 teas, pills, stews, ciders and cures, from cough syrup to salt pork.", Stat = PlayStat.SeventhRemedies, Target = 15 },
        new() { Id = "right_coat", Name = "The Right Coat", Description = "Meet rough weather in clothing that suits it.", Stat = PlayStat.Dressed, Target = 1 },
        new() { Id = "weather_wise", Name = "Weather Wise", Description = "Meet rough weather in fitting clothing 10 times.", Stat = PlayStat.Dressed, Target = 10 },
        new() { Id = "good_dog", Name = "Good Dog", Description = "See your dog show you something it found.", Stat = PlayStat.DogTricks, Target = 1 },
        new() { Id = "clever_dog", Name = "Clever Dog", Description = "See your dog show you what it knows 25 times.", Stat = PlayStat.DogTricks, Target = 25 },
        new() { Id = "odd_noises", Name = "Odd Noises", Description = "Hear a hymn, a whistle, a rattle or a crash out in the city.", Stat = PlayStat.SeventhCues, Target = 1 },
        new() { Id = "city_choir", Name = "City Choir", Description = "Hear a hymn, whistle, rattle, crash or other odd noise 12 times.", Stat = PlayStat.SeventhCues, Target = 12 },
        new() { Id = "knock_at_gate", Name = "A Knock at the Gate", Description = "Receive a caller at the gate of the base.", Stat = PlayStat.Visitors, Target = 1 },
        new() { Id = "slow_day", Name = "A Slow Day", Description = "Get through a day at the base with nothing happening.", Stat = PlayStat.QuietDays, Target = 1 },
        new() { Id = "easy_week", Name = "An Easy Week", Description = "Get through 7 quiet days at the base.", Stat = PlayStat.QuietDays, Target = 7 },
        new() { Id = "papers_in_order", Name = "Papers in Order", Description = "Pass an inspection of the base.", Stat = PlayStat.Inspections, Target = 1 },
        new() { Id = "long_peace", Name = "The Long Peace", Description = "Repel 5 raids after the beacon is won.", Stat = PlayStat.AftermathRaids, Target = 5 },
        new() { Id = "loose_lips", Name = "Loose Lips", Description = "Hear a rumor from someone you meet.", Stat = PlayStat.RumorsHeard, Target = 1 },
        new() { Id = "tales_told", Name = "Tales Told", Description = "Hear 8 rumors.", Stat = PlayStat.RumorsHeard, Target = 8 },
        new() { Id = "ten_days_gone", Name = "Ten Days Gone", Description = "Live through the first ten days of the siege.", Stat = PlayStat.Escalation, Target = 1 },
        new() { Id = "friend_of_traders", Name = "Friend of the Traders", Description = "Earn the trust of the traders.", Stat = PlayStat.TraderRank, Target = 3 },
        new() { Id = "friend_of_wardens", Name = "Friend of the Wardens", Description = "Earn the trust of the wardens.", Stat = PlayStat.WardenRank, Target = 3 },
        new() { Id = "ash_in_the_wind", Name = "Ash in the Wind", Description = "Make the Ashen afraid of you.", Stat = PlayStat.AshenRank, Target = 3 },
        new() { Id = "new_work", Name = "New Work", Description = "Hand in 10 canvass, cull, haul, vigil, courier or reclaim jobs.", Stat = PlayStat.SeventhJobs, Target = 10 },
        new() { Id = "curious_places", Name = "Curious Places", Description = "Visit 6 of the weaver, smokehouse, cider house, apothecary, plate shop and farrier yard.", Stat = PlayStat.SeventhPlaces, Target = 6 },
        new() { Id = "more_hands", Name = "More Hands", Description = "Build all 8 of the projects from the drying rack to the herb loft.", Stat = PlayStat.SeventhProjects, Target = 8 },
    ];
}
