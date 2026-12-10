namespace Markwardt.ZombieSurvival;

/// <summary>The hints of the flashbang, the set down lantern, the pipe bomb and the nail gun: each waits until the thing has been in the bag.</summary>
internal static class HintPlanThirteenth
{
    public static IReadOnlyList<Hint> All { get; } =
    [
        new() { Id = "flashbang", Title = "Blind them and go", Text = "A flashbang thrown into a knot of the dead leaves them reeling and they forget you for a few seconds. Use the time to hit them or to slip past. The bang still carries.", When = c => c.Seen("flashbang") },
        new() { Id = "pipebomb", Title = "Let them gather", Text = "A pipe bomb hisses for a few seconds before it blows, and the dead walk up to the sound. Throw it into a crowd or ahead of one. Its roar is heard a long way off.", When = c => c.Seen("pipebomb") },
        new() { Id = "nailgun", Title = "Nailed down", Text = "A nail gun shoots the same nails you build with. It does little harm, but it pins a zombie where it stands: pin the nearest and the rest have to come around.", When = c => c.Seen("nailgun") },
        new() { Id = "setlantern", Title = "Leave a light behind", Text = "An oil lantern can be set down lit. It needs no battery, and wandering dead drift to it, which makes it a good thing to put beside a trap and a poor one to sleep next to.", When = c => c.Seen("oillantern") },
    ];
}
