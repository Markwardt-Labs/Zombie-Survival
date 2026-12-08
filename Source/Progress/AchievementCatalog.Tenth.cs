namespace Markwardt.ZombieSurvival;

/// <summary>The achievements of the tenth wave.</summary>
internal static class AchievementsTenth
{
    public static IReadOnlyList<Achievement> All { get; } =
    [
        new() { Id = "jam_session", Name = "Jam Session", Description = "Hold a jar of jam, a jar of pickles or a sleeve of ginger snaps.", Stat = PlayStat.TenthFoods, Target = 1 },
        new() { Id = "cupboard_full", Name = "The Cupboard Is Full", Description = "Hold all 3 of the new jars and biscuits.", Stat = PlayStat.TenthFoods, Target = 3 },
        new() { Id = "chalk_and_glass", Name = "Chalk and Glass", Description = "Hold a stick of chalk and a signal mirror.", Stat = PlayStat.TenthTools, Target = 2 },
        new() { Id = "small_finds_all", Name = "Small Finds, All Six", Description = "Hold all 6 of the new small finds.", Stat = PlayStat.TenthItems, Target = 6 },
        new() { Id = "first_bite", Name = "First Bite", Description = "Eat or drink one of the new small finds.", Stat = PlayStat.TenthUsed, Target = 1 },
        new() { Id = "sticky_fingers", Name = "Sticky Fingers", Description = "Eat or drink 12 of the new small finds.", Stat = PlayStat.TenthUsed, Target = 12 },
        new() { Id = "sweet_tooth", Name = "Sweet Tooth", Description = "Eat or drink 40 of the new small finds.", Stat = PlayStat.TenthUsed, Target = 40 },
        new() { Id = "odd_boxes", Name = "Odd Boxes", Description = "Search a pile of moving boxes, a yard sale, a shed, a basket, a well, a toolbox, a bike, a cooler, a bench or a harbor locker.", Stat = PlayStat.TenthFinds, Target = 1 },
        new() { Id = "yard_hunter", Name = "Yard Hunter", Description = "Search 6 of those finds.", Stat = PlayStat.TenthFinds, Target = 6 },
        new() { Id = "every_corner", Name = "Every Corner", Description = "Search 20 of those finds.", Stat = PlayStat.TenthFinds, Target = 20 },
        new() { Id = "small_sounds", Name = "Small Sounds", Description = "Hear a kettle, bottles, a clock, a lid, a vane, a tarp, a barrel or a lamp out in the city.", Stat = PlayStat.TenthCues, Target = 1 },
        new() { Id = "ear_to_the_city", Name = "Ear to the City", Description = "Hear 8 of those sounds.", Stat = PlayStat.TenthCues, Target = 8 },
        new() { Id = "city_orchestra", Name = "The City Orchestra", Description = "Hear 24 of those sounds.", Stat = PlayStat.TenthCues, Target = 24 },
        new() { Id = "far_afield", Name = "The Long Haul", Description = "Walk 25 km.", Stat = PlayStat.Distance, Target = 250 },
        new() { Id = "a_season_in_ruins", Name = "A Season in Ruins", Description = "Live through 25 nights.", Stat = PlayStat.Nights, Target = 25 },
        new() { Id = "nothing_missed", Name = "Nothing Missed", Description = "Search 200 containers.", Stat = PlayStat.Searched, Target = 200 },
        new() { Id = "workbench_veteran", Name = "Workbench Veteran", Description = "Make 100 things at the base.", Stat = PlayStat.Crafted, Target = 100 },
        new() { Id = "line_cook", Name = "Line Cook", Description = "Cook 60 dishes.", Stat = PlayStat.Cooked, Target = 60 },
        new() { Id = "beloved_neighbour", Name = "Beloved Neighbour", Description = "Finish 30 survivor requests.", Stat = PlayStat.Requests, Target = 30 },
        new() { Id = "market_regular", Name = "Market Regular", Description = "Trade with the travelers 25 times.", Stat = PlayStat.Barters, Target = 25 },
    ];
}
