namespace Markwardt.ZombieSurvival;

/// <summary>The cosmetic feats of the pets. They change nothing about the pace or the economy of the game.</summary>
internal static class AchievementsPets
{
    public static IReadOnlyList<Achievement> All { get; } =
    [
        new() { Id = "new_friend", Name = "A New Friend", Description = "Win the trust of a stray pet.", Stat = PlayStat.PetsBefriended, Target = 1 },
        new() { Id = "menagerie", Name = "Menagerie", Description = "Win the trust of 5 stray pets.", Stat = PlayStat.PetsBefriended, Target = 5 },
    ];
}
