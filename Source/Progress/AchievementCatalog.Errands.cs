namespace Markwardt.ZombieSurvival;

/// <summary>The achievements of the errands done out in the streets.</summary>
internal static class AchievementsErrands
{
    public static IReadOnlyList<Achievement> All { get; } =
    [
        new() { Id = "left_standing", Name = "Left Standing", Description = "Finish an errand out in the streets: a grave, notices, a lantern or a pump.", Stat = PlayStat.Errands, Target = 1 },
        new() { Id = "somebody_remembers", Name = "Somebody Remembers", Description = "Finish 8 errands out in the streets.", Stat = PlayStat.Errands, Target = 8 },
    ];
}
