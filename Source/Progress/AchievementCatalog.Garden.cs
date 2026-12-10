namespace Markwardt.ZombieSurvival;

/// <summary>The achievements of the planter boxes and the signal pistol.</summary>
internal static class AchievementsGarden
{
    public static IReadOnlyList<Achievement> All { get; } =
    [
        new() { Id = "first_crop", Name = "First Crop", Description = "Harvest a planter box.", Stat = PlayStat.GardenHarvests, Target = 1 },
        new() { Id = "market_gardener", Name = "Market Gardener", Description = "Harvest 25 planter boxes.", Stat = PlayStat.GardenHarvests, Target = 25 },
        new() { Id = "send_for_help", Name = "Send for Help", Description = "Call the supply plane with a signal flare.", Stat = PlayStat.SupplyCalls, Target = 1 },
        new() { Id = "air_mail", Name = "Air Mail", Description = "Call the supply plane 10 times.", Stat = PlayStat.SupplyCalls, Target = 10 },
    ];
}
