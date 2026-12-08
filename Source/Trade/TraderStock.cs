namespace Markwardt.ZombieSurvival;

/// <summary>The pure rules of the special stock a wandering trader brings from their region: three items for each district, one of which is on the cart on a given day, and only now and then.</summary>
public static class TraderStock
{
    /// <summary>The chance that a trader brings a regional special.</summary>
    public static readonly float BaseChance = 0.45f;

    /// <summary>The share a trade board adds to the chance.</summary>
    public static readonly float BoardChance = 0.2f;

    private static readonly Dictionary<District, string[]> regional = new()
    {
        [District.Suburbs] = ["eggs", "flour", "umbrella"],
        [District.Midtown] = ["rawbacon", "skillet", "recipecards"],
        [District.Downtown] = ["bomberjacket", "balaclava", "handwarmers"],
        [District.Medical] = ["ointment", "feverbrew", "poppytea"],
        [District.Military] = ["bayonet", "paddedvest", "motohelmet"],
        [District.Industrial] = ["lugwrench", "gripwrap", "tentpole"],
        [District.Waterfront] = ["gaffhook", "lifevest", "fishcakes"],
        [District.OldTown] = ["campstove", "cudgel", "honeylozenge"],
    };

    /// <summary>Returns the three items a trader of a district may bring.</summary>
    public static IReadOnlyList<string> Pool(District district)
        => regional[district];

    /// <summary>Returns every regional special of every district.</summary>
    public static IEnumerable<string> All()
        => regional.Values.SelectMany(v => v);

    /// <summary>Returns the chance that a trader brings a regional special, with a trade board and a scout's word.</summary>
    public static float Chance(bool tradeBoard, float scoutBonus)
        => Math.Clamp(BaseChance + (tradeBoard ? BoardChance : 0f) + scoutBonus, 0f, 1f);

    /// <summary>Returns the regional special on the cart on a day, or null when the trader brings none. The item turns over every two days and the roll is the same for the same seed, visit and day.</summary>
    public static string? Pick(int seed, int visit, District district, int day, float chance)
    {
        if (day <= 0 || SeededRandom.From(seed, 7212, visit, (int)district, day).Float() >= chance)
        {
            return null;
        }

        IReadOnlyList<string> pool = Pool(district);
        return pool[((day / 2) + (int)district) % pool.Count];
    }
}
