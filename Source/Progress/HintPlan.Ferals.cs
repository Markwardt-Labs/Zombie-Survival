namespace Markwardt.ZombieSurvival;

/// <summary>The hints of the wild dogs, which wait until a pack has been seen, and after them those of what came later.</summary>
internal static class HintPlanFerals
{
    public static IReadOnlyList<Hint> All { get; } =
    [
        new() { Id = "ferals", Title = "Wild dogs", Text = "A growl and raised hackles are a warning: back away, or creep with {crouch}, and the pack lets you be. If it charges, gunfire, a firecracker, a flare or any fire drives it off, and food thrown with {interact} buys you quiet. Your traps catch them too. Losing half its dogs breaks a pack.", When = c => c.SawFerals },
        new() { Id = "feralden", Title = "Where the dogs sleep", Text = "A pack drags things back to its den, a nest of rags and bones on the pavement. Search it while the dogs are away, busy eating or dead.", When = c => c.SawFerals && c.Get(PlayStat.DensSearched) == 0 },
        new() { Id = "roomscene", Title = "Left as it was", Text = "Some rooms still show what happened in them: a dinner left half eaten, a last stand, a child's fort. Stand at one to look with {interact}, and take what somebody left behind with {secondary}. Each can be taken once.", When = c => c.SawScene && c.Get(PlayStat.Keepsakes) == 0 },
    ];
}
