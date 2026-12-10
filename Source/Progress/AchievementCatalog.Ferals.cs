namespace Markwardt.ZombieSurvival;

/// <summary>The feats of dealing with the wild dogs and of the things left in room scenes.</summary>
internal static class AchievementsFerals
{
    public static IReadOnlyList<Achievement> All { get; } =
    [
        new() { Id = "pack_broken", Name = "Top Dog", Description = "Break a pack of wild dogs.", Stat = PlayStat.PacksRouted, Target = 1 },
        new() { Id = "pack_hunter", Name = "Streets Swept", Description = "Break 4 packs of wild dogs.", Stat = PlayStat.PacksRouted, Target = 4 },
        new() { Id = "peace_offering", Name = "Peace Offering", Description = "Throw food to wild dogs 3 times.", Stat = PlayStat.FeralsFed, Target = 3 },
        new() { Id = "den_robber", Name = "Let Sleeping Dogs Lie", Description = "Search 3 dens of wild dogs.", Stat = PlayStat.DensSearched, Target = 3 },
        new() { Id = "keepsake", Name = "Something to Remember", Description = "Take what was left behind in a room somebody fled.", Stat = PlayStat.Keepsakes, Target = 1 },
        new() { Id = "keepsakes", Name = "Other People's Days", Description = "Take what was left behind in 12 rooms.", Stat = PlayStat.Keepsakes, Target = 12 },
    ];
}
