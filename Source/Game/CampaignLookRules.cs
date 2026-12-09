namespace Markwardt.ZombieSurvival;

/// <summary>How a building front has been looked after as the campaign goes on.</summary>
public enum FrontCare : byte
{
    /// <summary>The manor or a lived-in special place, which have their own dressing.</summary>
    None = 0,

    /// <summary>Nobody lives there and no dead are known inside: weather and time do their work.</summary>
    Neglected,

    /// <summary>The dead are inside: the front gets worse.</summary>
    Infested,

    /// <summary>A horde is inside: the front is the worst on the street.</summary>
    Horde,

    /// <summary>The dead of the building were cleared: somebody starts to tidy up.</summary>
    Recovering,

    /// <summary>Held as an outpost: lived in again.</summary>
    Held,

    /// <summary>The base itself, which has its own dressing and only loses the decay.</summary>
    Base,

    /// <summary>A neighbour of the base, drawn into its recovery as the campaign grows.</summary>
    Surrounding,
}

/// <summary>Everything the outbreak and the player have done to one building front, as the art draws it.</summary>
/// <param name="Stage">How far the city has run down, from zero to four.</param>
/// <param name="Vines">The size of a climbing vine from one to three, or zero.</param>
/// <param name="Grime">How many windows have dirt running down under them.</param>
/// <param name="Smashed">How many windows are broken.</param>
/// <param name="Weeds">How many tufts grow at the foot of the wall.</param>
/// <param name="Rust">How many rust streaks run down the wall.</param>
/// <param name="Stains">How many patches of damp and mildew spread on the wall.</param>
/// <param name="Sprouts">How many window ledges have grown over.</param>
/// <param name="Missing">How many missing person notes are pasted by the door.</param>
/// <param name="Faded">Whether the paper on the wall is bleached by the sun.</param>
/// <param name="Gore">How many bloody hand marks and smears are on the wall.</param>
/// <param name="Rags">How many torn cloths hang from the upper windows.</param>
/// <param name="Nest">Whether a mass of cloth and sticks hangs high on the wall.</param>
/// <param name="Barricade">Whether furniture is heaped against the wall by someone who gave up.</param>
/// <param name="Planter">Whether a pot of greens stands by the door.</param>
/// <param name="Broom">Whether a broom leans by the door.</param>
/// <param name="WindowBox">Whether a box of greens hangs under a window.</param>
/// <param name="Laundry">Whether washing hangs on a line.</param>
/// <param name="Lantern">Whether a lantern hangs by the door and burns at night.</param>
public sealed record FrontDressing(
    int Stage,
    int Vines,
    int Grime,
    int Smashed,
    int Weeds,
    int Rust,
    int Stains,
    int Sprouts,
    int Missing,
    bool Faded,
    int Gore,
    int Rags,
    bool Nest,
    bool Barricade,
    bool Planter,
    bool Broom,
    bool WindowBox,
    bool Laundry,
    bool Lantern);

/// <summary>A place where someone died, in the terms the drawing needs.</summary>
/// <param name="X">The x of the memorial in its zone.</param>
/// <param name="Name">The name painted on its board.</param>
public sealed record MemorialSpot(float X, string Name);

/// <summary>Pure rules of how the days and the campaign change what the city looks like. Everything is derived from the seed, the day number and synced state, so every machine draws the same, and nothing here changes gameplay.</summary>
public static class CampaignLookRules
{
    /// <summary>The first day the posters and notes on the walls are bleached by the sun.</summary>
    public static readonly int FadeDay = 25;

    /// <summary>The first day missing person notes appear.</summary>
    public static readonly int MissingDay = 4;

    /// <summary>The distance in pixels between two memorials that stand side by side, a little more than the widest board.</summary>
    public static readonly float MemorialGap = 36f;

    /// <summary>The most characters of a name painted on a memorial board.</summary>
    public static readonly int NameLength = 7;

    private static readonly int[] stageDays = [4, 10, 20, 35];

    private static readonly float[] radius = [170f, 330f, 500f, 700f];

    /// <summary>Returns how far the city has run down on a day: zero on the first days, then one more from days 4, 10, 20 and 35, up to four.</summary>
    public static int DecayStage(int day)
        => stageDays.Count(d => day >= d);

    /// <summary>Returns how much the base has grown, from zero to three, by the projects built and the outposts held.</summary>
    public static int BaseLevel(int projects, int outposts)
        => Math.Clamp((projects / 3) + (outposts / 2), 0, radius.Length - 1);

    /// <summary>Returns how far along its street the recovery around the base reaches at a level.</summary>
    public static float BaseRadius(int level)
        => radius[Math.Clamp(level, 0, radius.Length - 1)];

    /// <summary>Returns how a front is looked after: special places and the manor keep their own look, the base and outposts are held, a cleared building recovers, one with dead inside gets worse, and a neighbour of the base joins its recovery. Hidden dead show as nothing, as the front marks do.</summary>
    public static FrontCare CareOf(FacadeMark mark, bool place, bool manor, bool isBase, bool outpost, bool nearBase)
    {
        if (place || manor)
        {
            return FrontCare.None;
        }

        if (isBase)
        {
            return FrontCare.Base;
        }

        if (outpost)
        {
            return FrontCare.Held;
        }

        return mark switch
        {
            FacadeMark.Cleared => nearBase ? FrontCare.Surrounding : FrontCare.Recovering,
            FacadeMark.Scratched => FrontCare.Infested,
            FacadeMark.Cracked => FrontCare.Horde,
            _ => nearBase ? FrontCare.Surrounding : FrontCare.Neglected,
        };
    }

    /// <summary>Returns whether people look after a front: no new boards, broken glass or weeds there.</summary>
    public static bool Tended(FrontCare care)
        => care is FrontCare.Recovering or FrontCare.Held or FrontCare.Base or FrontCare.Surrounding;

    /// <summary>Returns what a building front carries on a day.</summary>
    public static FrontDressing Dressing(int seed, int building, int day, FrontCare care)
    {
        int stage = DecayStage(day);
        bool faded = day >= FadeDay;
        int Roll(int salt)
            => (int)((((uint)unchecked((seed * 73856093) ^ (building * 19349663) ^ (salt * 83492791))) >> 3) % 100);
        int missing = care == FrontCare.None || day < MissingDay || Roll(1) >= 20 + (stage * 10)
            ? 0
            : 1 + (stage >= 3 ? 1 : 0) + (stage >= 4 && Roll(2) < 35 ? 1 : 0);
        FrontDressing empty = new(stage, 0, 0, 0, 0, 0, 0, 0, 0, false, 0, 0, false, false, false, false, false, false, false);
        if (care == FrontCare.None)
        {
            return empty;
        }

        if (care == FrontCare.Base)
        {
            // The base keeps what the people left by the door and nothing of the decay.
            return empty with { Faded = faded };
        }

        if (Tended(care))
        {
            bool held = care == FrontCare.Held;
            bool recovering = care == FrontCare.Recovering;
            return empty with
            {
                Grime = !held && stage >= 3 && Roll(3) < 50 ? 1 : 0,
                Missing = held ? Math.Min(1, missing) : missing,
                Faded = faded,
                Broom = held || Roll(4) < (recovering ? 70 : 35),
                Planter = held || Roll(5) < (recovering ? 55 : 70),
                WindowBox = held || (!recovering && Roll(6) < 45),
                Laundry = held ? Roll(7) < 85 : !recovering && Roll(7) < 50,
                Lantern = held,
            };
        }

        bool infested = care is FrontCare.Infested or FrontCare.Horde;
        bool horde = care == FrontCare.Horde;
        return empty with
        {
            Vines = stage >= 2 && Roll(8) < (stage - 1) * 22 ? Math.Clamp(stage - 1 - (Roll(9) < 40 ? 1 : 0), 1, 3) : 0,
            Grime = stage == 0 ? 0 : Math.Min(3, ((stage + 1) / 2) + (Roll(10) < 40 ? 1 : 0)),
            Smashed = stage >= 2 && Roll(11) < stage * 22 ? (stage >= 4 && Roll(12) < 55 ? 2 : 1) : 0,
            Weeds = stage == 0 ? 0 : Math.Max(1, stage - (Roll(13) < 35 ? 1 : 0)),
            Rust = stage >= 2 && Roll(14) < stage * 18 ? Math.Min(2, stage - 1) : 0,
            Stains = stage >= 2 ? Math.Min(3, stage - (Roll(16) < 40 ? 2 : 1)) : 0,
            Sprouts = stage >= 3 && Roll(17) < 70 ? stage - 2 + (Roll(18) < 30 ? 1 : 0) : 0,
            Missing = missing,
            Faded = faded,
            Gore = infested && stage >= 1 ? Math.Min(4, ((stage + 1) / 2) + (horde ? 1 : 0)) : 0,
            Rags = infested && stage >= 1 ? Math.Min(3, (stage / 2) + (horde ? 1 : 0)) : 0,
            Nest = infested && (stage >= 3 || (horde && stage >= 2)),
            Barricade = infested && stage >= 2 && (horde || Roll(15) < 55),
        };
    }

    /// <summary>Returns how strongly vehicles and ground collect rust and litter on a day, from zero to one.</summary>
    public static float Grit(int day)
        => DecayStage(day) / 4f;

    /// <summary>Returns the x nearest to a wanted one where a board of a half width is not hidden by anything in a list of covered stretches and keeps a gap from the boards already placed; the wanted x when nothing is free within reach.</summary>
    public static float ClearSpot(float wanted, float half, IReadOnlyList<(float From, float To)> covered, float low, float high)
    {
        for (int step = 0; step <= 40; step++)
        {
            foreach (float x in new[] { wanted + (step * 6f), wanted - (step * 6f) })
            {
                if (x >= low && x <= high && !covered.Any(c => x + half > c.From && x - half < c.To))
                {
                    return x;
                }
            }
        }

        return Math.Clamp(wanted, low, high);
    }

    /// <summary>Returns the places of the memorials of one zone: in order along the zone, pushed apart so two never stand in the same spot.</summary>
    public static List<MemorialSpot> Spots(IEnumerable<(float X, string Name)> fallen)
    {
        List<MemorialSpot> spots = [];
        foreach ((float x, string name) in fallen.OrderBy(f => f.X))
        {
            float at = spots.Count == 0 ? x : Math.Max(x, spots[^1].X + MemorialGap);
            spots.Add(new MemorialSpot(at, BoardName(name)));
        }

        return spots;
    }

    /// <summary>Returns the name as it is painted on a board: the first word, upper case, cut to fit.</summary>
    public static string BoardName(string name)
    {
        string first = name.Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? string.Empty;
        first = new string([.. first.ToUpperInvariant().Where(char.IsAsciiLetterOrDigit)]);
        return first.Length <= NameLength ? first : first[..NameLength];
    }
}
