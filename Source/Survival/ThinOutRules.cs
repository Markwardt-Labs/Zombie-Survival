namespace Markwardt.ZombieSurvival;

/// <summary>One zombie of the crowd that lost a hidden player, as the chooser of who leaves first sees it.</summary>
/// <param name="Id">The zombie id.</param>
/// <param name="Distance">How far the zombie is from the hiding place.</param>
/// <param name="Attacking">Whether it is attacking or hunting someone else right now.</param>
/// <param name="SeenByOther">Whether a player who is not hiding can see it.</param>
/// <param name="Protected">Whether it is a kind or a state that never thins out: a boss, an elite, a horde zombie, one that sleeps.</param>
/// <param name="CanLeave">Whether it has room to walk out of everyone's view.</param>
public readonly record struct ThinCandidate(int Id, float Distance, bool Attacking, bool SeenByOther, bool Protected, bool CanLeave);

/// <summary>The pure rules of a crowd that loses interest in a player who hid from it: the curve of how many of the crowd remain after a number of seconds of hiding, who leaves first, when a zombie may vanish, the two notes the player gets. A zombie that gives up walks away and is removed only once nobody can see it, with no body, loot or kill.</summary>
public static class ThinOutRules
{
    /// <summary>How many seconds a chase is remembered: a player who hides within this long of being chased starts the thinning.</summary>
    public static readonly float ChaseMemory = 120f;

    /// <summary>How many seconds out of hiding the thinning is paused for, after which it is forgotten and a new crowd is counted.</summary>
    public static readonly float ResetAfter = 120f;

    /// <summary>The seconds of hiding after which the crowd is down to a quarter.</summary>
    public static readonly float QuarterAt = 180f;

    /// <summary>The seconds of hiding after which only a few are left.</summary>
    public static readonly float FewAt = 420f;

    /// <summary>The share of the crowd that remains at <see cref="QuarterAt"/>.</summary>
    public static readonly float QuarterShare = 0.25f;

    /// <summary>How many zombies are "a few": a crowd this small or smaller is not thinned.</summary>
    public static readonly int FewCount = 3;

    /// <summary>How far from the hiding place an awake zombie of the zone is when it counts as part of the crowd.</summary>
    public static readonly float NearRadius = 600f;

    /// <summary>The seconds between two looks at the crowd.</summary>
    public static readonly float Interval = 0.5f;

    /// <summary>How many zombies are sent away in one look at most.</summary>
    public static readonly int PerLook = 3;

    /// <summary>The seconds after which a zombie that was sent away and is still in view is given up on and left alone.</summary>
    public static readonly float StuckAfter = 60f;

    /// <summary>Half the width of what a player may see in pixels, with room for a wide window.</summary>
    public static readonly float ViewHalfWidth = 420f;

    /// <summary>Half the height of what a player may see in pixels, with room for a tall window.</summary>
    public static readonly float ViewHalfHeight = 240f;

    /// <summary>The extra pixels around the view in which a zombie is still not removed.</summary>
    public static readonly float ViewMargin = 80f;

    /// <summary>The width of the bands of distance in which zombies leave in a random order, farthest band first.</summary>
    public static readonly float DistanceBand = 80f;

    /// <summary>The note when a quarter is left.</summary>
    public static readonly string QuieterText = "The zombies sound quieter.";

    /// <summary>The note when a few are left.</summary>
    public static readonly string QuietText = "It is very quiet.";

    /// <summary>Returns how many remain of a crowd that counts as a few.</summary>
    public static int Few(int crowd)
        => Math.Min(crowd, FewCount);

    /// <summary>Returns how many of a crowd remain at <see cref="QuarterAt"/>: a quarter, never fewer than one more than a few, so the two notes of a crowd come apart, and never more than the crowd.</summary>
    public static int Quarter(int crowd)
        => crowd <= FewCount ? crowd : Math.Min(crowd, Math.Max((int)MathF.Ceiling((crowd * QuarterShare) - 0.001f), FewCount + 1));

    /// <summary>Returns how many of a crowd should remain after some seconds of hiding: all at the start, a quarter at <see cref="QuarterAt"/>, a few at <see cref="FewAt"/>, falling steadily in between and never rising.</summary>
    public static int Remaining(int crowd, float hiddenSeconds)
    {
        int few = Few(crowd);
        int quarter = Quarter(crowd);
        if (crowd <= few || hiddenSeconds <= 0f)
        {
            return crowd;
        }

        float value = hiddenSeconds < QuarterAt
            ? crowd - ((crowd - quarter) * hiddenSeconds / QuarterAt)
            : hiddenSeconds < FewAt ? quarter - ((quarter - few) * (hiddenSeconds - QuarterAt) / (FewAt - QuarterAt)) : few;
        return Math.Clamp((int)MathF.Ceiling(value - 0.001f), few, crowd);
    }

    /// <summary>Returns which note a crowd has reached with some zombies left: 0 for none, 1 for a quarter and 2 for a few. A crowd that is a few from the start never gets one.</summary>
    public static int Stage(int crowd, int remaining)
    {
        if (crowd > Few(crowd) && remaining <= Few(crowd))
        {
            return 2;
        }

        return crowd > Quarter(crowd) && remaining <= Quarter(crowd) ? 1 : 0;
    }

    /// <summary>Returns the text of the note of a stage, or an empty string for none.</summary>
    public static string Message(int stage)
        => stage switch { 1 => QuieterText, 2 => QuietText, _ => string.Empty };

    /// <summary>Returns the note the HUD shows for a stage: a skull and the text, without a caption or a chime.</summary>
    public static HudNote Note(int stage)
        => new("skull", null, Message(stage), false);

    /// <summary>Returns whether a kind of zombie can be thinned out: the bosses and the heavy guardians stay.</summary>
    public static bool Thins(ZombieKind kind)
        => kind is not (ZombieKind.HiveMother or ZombieKind.Warden or ZombieKind.Juggernaut or ZombieKind.Grinder);

    /// <summary>Returns whether a point is outside what a camera centered on a position can show, with the margin: a zombie there can vanish without anyone seeing.</summary>
    public static bool OutOfView(Vector2 point, Vector2 cameraCenter)
        => Math.Abs(point.X - cameraCenter.X) > ViewHalfWidth + ViewMargin || Math.Abs(point.Y - cameraCenter.Y) > ViewHalfHeight + ViewMargin;

    /// <summary>Returns the ids of the zombies to send away, at most a count, in the order they go: the farthest from the hiding place first in bands of <see cref="DistanceBand"/>, the order inside a band from the seed and the id. Zombies that attack someone, that a player in the open can see, that never thin out or that have no room to walk off are left out.</summary>
    public static List<int> Order(IEnumerable<ThinCandidate> candidates, int seed, int count)
        => [.. candidates
            .Where(c => !c.Attacking && !c.SeenByOther && !c.Protected && c.CanLeave)
            .OrderByDescending(c => (int)(c.Distance / DistanceBand))
            .ThenBy(c => SeededRandom.From(seed, c.Id).Float())
            .ThenBy(c => c.Id)
            .Take(Math.Max(0, count))
            .Select(c => c.Id)];
}
