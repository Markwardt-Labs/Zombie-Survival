namespace Markwardt.ZombieSurvival;

/// <summary>The achievements of the pipe bomb, the flashbang, the nail gun and the set down lantern.</summary>
internal static class AchievementsThirteenth
{
    public static IReadOnlyList<Achievement> All { get; } =
    [
        new() { Id = "short_fuse", Name = "Short Fuse", Description = "Put down 10 zombies with pipe bombs.", Stat = PlayStat.BombKills, Target = 10 },
        new() { Id = "demolition_night", Name = "Demolition Night", Description = "Put down 60 zombies with pipe bombs.", Stat = PlayStat.BombKills, Target = 60 },
        new() { Id = "lights_out", Name = "Lights Out", Description = "Daze 15 zombies with flashbangs.", Stat = PlayStat.Dazed, Target = 15 },
        new() { Id = "nailed_down", Name = "Nailed Down", Description = "Nail 25 zombies to the ground with the nail gun.", Stat = PlayStat.Pinned, Target = 25 },
        new() { Id = "leave_a_light_on", Name = "Leave a Light On", Description = "Set down an oil lantern.", Stat = PlayStat.LanternsSet, Target = 1 },
    ];
}
