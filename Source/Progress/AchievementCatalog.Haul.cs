namespace Markwardt.ZombieSurvival;

/// <summary>The feats of wheeling salvage home.</summary>
internal static class AchievementsHaul
{
    public static IReadOnlyList<Achievement> All { get; } =
    [
        new() { Id = "first_haul", Name = "Both Hands", Description = "Wheel a load of salvage into the stores.", Stat = PlayStat.Hauls, Target = 1 },
        new() { Id = "carter", Name = "Carter", Description = "Wheel 12 loads of salvage into the stores.", Stat = PlayStat.Hauls, Target = 12 },
        new() { Id = "quartermaster", Name = "Quartermaster", Description = "Wheel 36 loads of salvage into the stores.", Stat = PlayStat.Hauls, Target = 36 },
    ];
}
