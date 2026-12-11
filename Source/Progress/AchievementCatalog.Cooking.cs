namespace Markwardt.ZombieSurvival;

/// <summary>The achievements of cooking over a campfire.</summary>
internal static class AchievementsCooking
{
    public static IReadOnlyList<Achievement> All { get; } =
    [
        new() { Id = "hot_meal", Name = "Something Hot", Description = "Take a meal off a campfire before it burns.", Stat = PlayStat.CampfireMeals, Target = 1 },
        new() { Id = "trail_cook", Name = "Trail Cook", Description = "Take 25 meals off a campfire before they burn.", Stat = PlayStat.CampfireMeals, Target = 25 },
    ];
}
