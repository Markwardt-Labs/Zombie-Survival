namespace Markwardt.ZombieSurvival;

/// <summary>The pure rules of the thrown weapons: a knife, an axe, a javelin and bolas. They are used from the bag, fly along the lane at the first zombie ahead and are spent.</summary>
public static class ThrowRules
{
    /// <summary>The seconds between two throws.</summary>
    public static readonly float Cooldown = 0.45f;

    /// <summary>The seconds from the start of a throw until the thing leaves the hand.</summary>
    public static readonly float ReleaseSeconds = 0.14f;

    /// <summary>Returns the seconds a thrown weapon takes to fly a distance.</summary>
    public static float FlightSeconds(float distance)
        => Math.Clamp(distance / 480f, 0.18f, 0.45f);

    /// <summary>Returns the seconds after the throw started when it reaches a target at a distance, of a flight that ends at the landing distance: a javelin passes the nearer target first.</summary>
    public static float ArrivalSeconds(float target, float landing)
        => ReleaseSeconds + (FlightSeconds(landing) * Math.Clamp(target / Math.Max(1f, landing), 0f, 1f));

    /// <summary>Gets every thrown weapon.</summary>
    public static IReadOnlyList<ThrowSpec> All { get; } =
    [
        new("throwingknife", 18f, 230f, 0, new MeleeEffect(2f, 4f, 1f, 0f, 0f), 0f),
        new("throwingaxe", 36f, 190f, 0, new MeleeEffect(0f, 0f, 0f, 0.8f, 1f), 0f),
        new("javelin", 32f, 280f, 1, default, 0f),
        new("bolas", 3f, 210f, 1, default, 3.5f),
        new("darts", 7f, 200f, 0, new MeleeEffect(1.5f, 3f, 0.5f, 0f, 0f), 0f),
        new("castnet", 1f, 170f, 2, default, 3f),
    ];

    /// <summary>The first flight look of the thrown weapons; the looks below it are the thrown gadgets.</summary>
    public static readonly int LookBase = 10;

    /// <summary>Returns the flight look of a thrown weapon, in the order of <see cref="All"/>, or -1 for anything else.</summary>
    public static int LookOf(string itemId)
    {
        for (int i = 0; i < All.Count; i++)
        {
            if (All[i].Id == itemId)
            {
                return LookBase + i;
            }
        }

        return -1;
    }

    /// <summary>Returns the spec of a thrown weapon, or null when the item is not one.</summary>
    public static ThrowSpec? Of(string itemId)
        => All.FirstOrDefault(s => s.Id == itemId);

    /// <summary>Returns the chance that a thrown weapon that hit can be picked up again from the body: a knife or a javelin about half of the time, an axe more often, bolas rarely since the cord is torn.</summary>
    public static float RecoveryChance(string itemId)
        => itemId switch
        {
            "throwingknife" => 0.5f,
            "throwingaxe" => 0.6f,
            "javelin" => 0.45f,
            "darts" => 0.35f,
            _ => 0.25f,
        };

    /// <summary>Returns whether a thrown weapon that hit comes back to its thrower, given the marksmanship bonus on the chance and a roll from 0 to 1.</summary>
    public static bool Recovered(string itemId, float bonus, float roll)
        => roll < Math.Clamp(RecoveryChance(itemId) + bonus, 0f, 0.9f);

    /// <summary>Returns the name of the sound of a throw.</summary>
    public static string SoundOf(string itemId)
        => itemId switch
        {
            "throwingknife" => "knifethrow",
            "throwingaxe" => "axethrow",
            "javelin" => "javelinthrow",
            "darts" => "dartthrow",
            "castnet" => "netthrow",
            _ => "bolasthrow",
        };

    /// <summary>Returns whether an item is thrown.</summary>
    public static bool IsThrown(string itemId)
        => Of(itemId) != null;
}
