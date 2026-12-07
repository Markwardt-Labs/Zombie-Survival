namespace Markwardt.ZombieSurvival;

/// <summary>The pure rules for counting what the players do: distance, tunnels, nights and safe drinks.</summary>
public static class ProgressRules
{
    /// <summary>How many pixels make a metre.</summary>
    public static readonly float PixelsPerMetre = 20f;

    /// <summary>The farthest a player can move between two looks and still have walked it; bigger jumps are doors and teleports.</summary>
    public static readonly float MaxStep = 160f;

    /// <summary>The hour the night ends at, when a night counts as lived through.</summary>
    public static readonly float DawnHour = 6.3f;

    /// <summary>The share of a tunnel that has to lie between the place a player entered and where they are for it to count as crossed.</summary>
    public static readonly float CrossShare = 0.7f;

    /// <summary>Returns the metres walked in one step, or zero for a jump.</summary>
    public static float Walked(float fromX, float toX)
    {
        float step = Math.Abs(toX - fromX);
        return step > 0f && step <= MaxStep ? step / PixelsPerMetre : 0f;
    }

    /// <summary>Returns the metres walked in a step on the plane of one zone, which counts depth too.</summary>
    public static float Walked(Vector2 from, Vector2 to)
    {
        float step = from.DistanceTo(to);
        return step > 0f && step <= MaxStep ? step / PixelsPerMetre : 0f;
    }

    /// <summary>Returns whether a player who came into a tunnel at one x and now stands at another has crossed it.</summary>
    public static bool Crossed(float entryX, float x, float width)
        => width > 0f && Math.Abs(x - entryX) >= width * CrossShare;

    /// <summary>Returns whether the night ended between two readings of the clock, which wraps at 24.</summary>
    public static bool DawnPassed(float previous, float now)
        => previous < DawnHour && now >= DawnHour && now - previous < 12f;

    /// <summary>Returns whether drinking an item was a drink of safe water: purified and clean water and tea always, plain water and soda once the base has safe water.</summary>
    public static bool IsSafeDrink(string item, bool safeWater)
        => item is "purified" or "cleanwater" or "tea" || (safeWater && item is "water" or "soda");

    /// <summary>Returns the stat value for metres walked, in hundreds of metres.</summary>
    public static int DistanceUnits(float metres)
        => (int)(metres / 100f);

    /// <summary>Returns the stat value for seconds played, in units of ten minutes.</summary>
    public static int PlayUnits(double seconds)
        => (int)(seconds / 600.0);

    /// <summary>Returns a distance of metres for display, such as 850 m or 2.4 km.</summary>
    public static string FormatDistance(float metres)
        => metres < 1000f ? $"{(int)metres} m" : $"{(metres / 1000f).ToString("0.0", System.Globalization.CultureInfo.InvariantCulture)} km";

    /// <summary>Returns a time of seconds for display, such as 1:05:09.</summary>
    public static string FormatTime(double seconds)
    {
        TimeSpan span = TimeSpan.FromSeconds(Math.Max(0.0, seconds));
        return $"{(int)span.TotalHours}:{span.Minutes:00}:{span.Seconds:00}";
    }
}
