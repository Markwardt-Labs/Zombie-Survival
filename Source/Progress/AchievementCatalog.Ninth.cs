namespace Markwardt.ZombieSurvival;

/// <summary>The achievements of the ninth wave.</summary>
internal static class AchievementsNinth
{
    public static IReadOnlyList<Achievement> All { get; } =
    [
        new() { Id = "kitchen_tools", Name = "Odd Tools", Description = "Hold 3 of the odd weapons, from the bayonet and meat hook to the skillet and lug wrench.", Stat = PlayStat.NinthArms, Target = 3 },
        new() { Id = "full_drawer", Name = "The Full Drawer", Description = "Hold all 8 odd weapons, from the bayonet and meat hook to the skillet and lug wrench.", Stat = PlayStat.NinthArms, Target = 8 },
        new() { Id = "soft_armor", Name = "Soft Armor", Description = "Hold 3 of the motorcycle helmet, bandana, balaclava, bomber jacket, life vest and padded vest.", Stat = PlayStat.NinthWear, Target = 3 },
        new() { Id = "layered_up", Name = "Layered Up", Description = "Hold the motorcycle helmet, bandana, balaclava, bomber jacket, life vest and padded vest.", Stat = PlayStat.NinthWear, Target = 6 },
        new() { Id = "small_comforts", Name = "Small Comforts", Description = "Hold 3 of the felt socks, grip wrap, recipe cards, hand warmers, umbrella and camp stove.", Stat = PlayStat.NinthGear, Target = 3 },
        new() { Id = "well_provided", Name = "Well Provided", Description = "Hold the felt socks, grip wrap, recipe cards, hand warmers, umbrella and camp stove.", Stat = PlayStat.NinthGear, Target = 6 },
        new() { Id = "hot_plate", Name = "Hot Plate", Description = "Cook a dish at the kitchen of the base.", Stat = PlayStat.Cooked, Target = 1 },
        new() { Id = "short_order", Name = "Short Order", Description = "Cook 25 dishes.", Stat = PlayStat.Cooked, Target = 25 },
        new() { Id = "full_table", Name = "A Full Table", Description = "Hold 6 kinds of cooked dish, from fried eggs and pancakes to rabbit pie and hash browns.", Stat = PlayStat.NinthDishes, Target = 6 },
        new() { Id = "cooks_book", Name = "The Cook's Book", Description = "Hold all 11 cooked dishes, from fried eggs and pancakes to rabbit pie and hash browns.", Stat = PlayStat.NinthDishes, Target = 11 },
        new() { Id = "kitchen_cure", Name = "Kitchen Cure", Description = "Hold 3 of the healing ointment, fever brew, poppy tea, honey lozenge and nettle tea.", Stat = PlayStat.NinthRemedies, Target = 3 },
        new() { Id = "medicine_shelf", Name = "The Medicine Shelf", Description = "Hold the healing ointment, fever brew, poppy tea, honey lozenge and nettle tea.", Stat = PlayStat.NinthRemedies, Target = 5 },
        new() { Id = "swarm_breaker", Name = "Swarm Breaker", Description = "Put down 25 swarmers.", Stat = PlayStat.SwarmersKilled, Target = 25 },
        new() { Id = "breathe_easy", Name = "Breathe Easy", Description = "Put down 10 miasmas.", Stat = PlayStat.MiasmasKilled, Target = 10 },
        new() { Id = "immovable", Name = "Not So Immovable", Description = "Put down 3 juggernauts.", Stat = PlayStat.JuggernautsKilled, Target = 3 },
        new() { Id = "basket_case", Name = "Basket Case", Description = "Search a basket, sack, cart or barrel of food left in the city.", Stat = PlayStat.NinthFinds, Target = 1 },
        new() { Id = "pantry_raider", Name = "Pantry Raider", Description = "Search 10 baskets, sacks, carts or barrels of food left in the city.", Stat = PlayStat.NinthFinds, Target = 10 },
        new() { Id = "fresh_noises", Name = "Fresh Noises", Description = "Hear a bell, a creak, an owl or a clap out in the city.", Stat = PlayStat.NinthCues, Target = 1 },
        new() { Id = "night_choir", Name = "The Night Choir", Description = "Hear a bell, creak, owl, clap or other night noise 12 times.", Stat = PlayStat.NinthCues, Target = 12 },
        new() { Id = "errand_runner", Name = "Errand Runner", Description = "Hand in 10 ration, supper, pantry, watch, canvass or bounty jobs.", Stat = PlayStat.NinthJobs, Target = 10 },
        new() { Id = "regulars", Name = "Regulars", Description = "Visit 6 of the greengrocer, butcher, camp supplier, herb room, cookhouse and garage.", Stat = PlayStat.NinthPlaces, Target = 6 },
        new() { Id = "hen_and_hearth", Name = "Hen and Hearth", Description = "Build all 8 of the kitchen and company projects.", Stat = PlayStat.NinthProjects, Target = 8 },
        new() { Id = "a_toast", Name = "A Toast", Description = "Sit down to a feast at the base.", Stat = PlayStat.Feasts, Target = 1 },
        new() { Id = "seen_off", Name = "Seen Off", Description = "Hold a funeral at the base.", Stat = PlayStat.Funerals, Target = 1 },
        new() { Id = "i_do", Name = "I Do", Description = "See two survivors of the base marry.", Stat = PlayStat.Weddings, Target = 1 },
    ];
}
