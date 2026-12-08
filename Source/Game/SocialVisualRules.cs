namespace Markwardt.ZombieSurvival;

/// <summary>How an occupied hiding place gives itself away.</summary>
public enum HideCue : byte
{
    /// <summary>A door left a finger ajar: wardrobes, lockers, closets and stalls.</summary>
    Door = 0,

    /// <summary>A lid propped up: crates, dumpsters and containers.</summary>
    Lid = 1,

    /// <summary>A blanket with a lump under it: beds.</summary>
    Bed = 2,

    /// <summary>A vehicle door off its latch.</summary>
    Vehicle = 3,
}

/// <summary>Which way the prices of a stall lean for the day.</summary>
public enum StallTrend : sbyte
{
    /// <summary>The goods are cheaper than usual.</summary>
    Down = -1,

    /// <summary>Prices are as usual.</summary>
    Level = 0,

    /// <summary>The goods are dearer than usual.</summary>
    Up = 1,
}

/// <summary>The pure rules of the small signs of people and days in the world: which cue a hiding place gives, how far a request bubble shows, the armband of a role, the dressing of a trader stall, the marks the days leave on building fronts and how a contract site is marked. Everything is cosmetic and seeded, so every machine draws the same.</summary>
public static class SocialVisualRules
{
    /// <summary>The distance in pixels within which the bubble of a request shows over a survivor, so nobody is nagged from across the base.</summary>
    public static readonly float BubbleRange = 200f;

    /// <summary>The most crates a stall shows.</summary>
    public static readonly int MostCrates = 5;

    /// <summary>The first day that leaves tally marks on the walls.</summary>
    public static readonly int FirstTallyDay = 5;

    /// <summary>Returns the cue a hiding place gives, by the id of its prop.</summary>
    public static HideCue CueOf(string propId)
        => propId switch
        {
            "bed" or "bunk_bed" or "hospital_bed" => HideCue.Bed,
            "big_crate" or "dumpster" or "shipping_container" => HideCue.Lid,
            "car" or "car_wreck" or "car_van" or "truck" => HideCue.Vehicle,
            _ => HideCue.Door,
        };

    /// <summary>Returns the armband look of a role: idle, guard, crafter, medic, farmer, engineer, outpost keeper and party member each get their own colour.</summary>
    public static int BandOf(SurvivorRole role)
        => Math.Clamp((int)role, 0, SocialArt.BandColors.Length - 1);

    /// <summary>Returns the glyph of the bubble over a survivor who has a request: the item asked for, or a sign for clearing, scouting and holding the base.</summary>
    public static string GlyphOf(SurvivorRequest request)
        => request.Kind switch
        {
            RequestKind.Fetch or RequestKind.Medicine or RequestKind.Recover => ItemCatalog.Exists(request.Item) ? $"item:{request.Item}" : "ask",
            RequestKind.Clear => "clear",
            RequestKind.Scout => "scout",
            RequestKind.Defend => "defend",
            _ => "ask",
        };

    /// <summary>Returns whether a request still shows its bubble: it is open, its goal is not reached yet and the player stands close.</summary>
    public static bool BubbleShows(bool open, bool met, float distance)
        => open && !met && distance <= BubbleRange;

    /// <summary>Returns the look of the work prop of a specialist.</summary>
    public static int ToolOf(Specialist specialist)
        => (int)specialist;

    /// <summary>Returns how many rank pennants a faction shows: none for rank zero, then one for each rank.</summary>
    public static int Pennants(int rank)
        => Math.Clamp(rank, 0, 4);

    /// <summary>Returns the dressing tier of a stall for a standing: none for strangers, bunting for the known, a flower pot for the trusted and a banner for the renowned.</summary>
    public static int StallTier(StandingTier tier)
        => tier switch
        {
            StandingTier.Stranger => 0,
            StandingTier.Known or StandingTier.Respected => 1,
            StandingTier.Trusted => 2,
            _ => 3,
        };

    /// <summary>Returns the tint of the awning of a stall for the district it stands in, so the stalls of the city do not all look alike: a little warmer in the suburbs, greener at the waterfront, greyer in the industrial quarter.</summary>
    public static Color StallTint(District district)
        => district switch
        {
            District.Suburbs => new Color(1f, 0.96f, 0.9f),
            District.Midtown => new Color(0.96f, 0.94f, 1f),
            District.Downtown => new Color(0.92f, 0.94f, 1f),
            District.Medical => new Color(0.9f, 1f, 0.96f),
            District.Military => new Color(0.9f, 0.96f, 0.86f),
            District.Industrial => new Color(0.92f, 0.9f, 0.88f),
            District.Waterfront => new Color(0.88f, 0.98f, 1f),
            _ => new Color(1f, 0.92f, 0.82f),
        };

    /// <summary>Returns which way the day's prices lean for the goods a stall offers, read the same way as the arrow over the stall: the mean wobble of the goods, with a dead zone so a quiet day reads level.</summary>
    public static StallTrend TrendOf(int seed, int day, IEnumerable<TradeOffer> offers)
        => CueRules.PriceMood(TradeMarket.DayMood(seed, day, offers.Where(o => !o.Special).Select(o => o.Give.Item))) switch
        {
            CueKind.PriceUp => StallTrend.Up,
            CueKind.PriceDown => StallTrend.Down,
            _ => StallTrend.Level,
        };

    /// <summary>Returns how many crates stand by a stall: the mean stock of its deals, one more for a glut and one fewer for scarcity.</summary>
    public static int CratesOf(IEnumerable<TradeOffer> offers, int pressure)
    {
        List<TradeOffer> list = [.. offers];
        if (list.Count == 0)
        {
            return 0;
        }

        int stock = (int)MathF.Round((float)list.Average(o => Math.Max(0, o.Stock)));
        return Math.Clamp(stock + 1 + pressure, 0, MostCrates);
    }

    /// <summary>Returns the pressure a stall shows: minus one when a good was bought up lately (scarce), plus one when what it asks for was sold in numbers (glut), else zero.</summary>
    public static int PressureOf(int day, IEnumerable<TradeOffer> offers, MarketMemory memory)
    {
        List<TradeOffer> list = [.. offers];
        if (list.Any(o => memory.Bought(o.Give.Item, day) >= 2))
        {
            return -1;
        }

        return list.Any(o => o.Ask.Any(a => memory.Sold(a.Item, day) >= 2)) ? 1 : 0;
    }

    /// <summary>Returns how many groups of tally marks a building front carries on a day: none before the first tally day, and only on about one front in three, growing with the days up to six.</summary>
    public static int TallyGroups(int seed, int building, int day)
    {
        if (day < FirstTallyDay || Mix(seed, building, 11) % 3 != 0)
        {
            return 0;
        }

        return Math.Clamp((day / FirstTallyDay) - (Mix(seed, building, 12) % 2), 1, 6);
    }

    /// <summary>Returns whether a building front has a poster pasted on it, and whether it hangs torn: the streets fill with posters over the first weeks and the oldest tear.</summary>
    public static (bool Posted, bool Torn) PosterOf(int seed, int building, int day)
    {
        if (day < 3)
        {
            return (false, false);
        }

        int chance = Math.Min(45, 8 + (day * 2));
        bool posted = Mix(seed, building, 21) % 100 < chance;
        bool torn = posted && day >= 14 && Mix(seed, building, 22) % 100 < Math.Min(80, (day - 10) * 4);
        return (posted, torn);
    }

    /// <summary>Returns the number of the look of boards nailed across a window of a building front, or minus one for none: from the second escalation tier a growing share of fronts is boarded.</summary>
    public static int BoardsOf(int seed, int building, int tier)
    {
        if (tier < 1)
        {
            return -1;
        }

        int chance = Math.Min(50, tier * 12);
        return Mix(seed, building, 31) % 100 < chance ? Mix(seed, building, 32) % 3 : -1;
    }

    /// <summary>Returns the number of the soot smear above a window, or minus one for none: from the third escalation tier.</summary>
    public static int SootOf(int seed, int building, int tier)
    {
        if (tier < 3)
        {
            return -1;
        }

        int chance = Math.Min(40, (tier - 2) * 15);
        return Mix(seed, building, 41) % 100 < chance ? Mix(seed, building, 42) % 3 : -1;
    }

    /// <summary>Returns the look of a camp tent for a district.</summary>
    public static int TentLook(District district, int building)
        => Math.Abs(((int)district * 7) + building) % 3;

    /// <summary>Returns the faction a camp flies: every hostile camp is Ashen.</summary>
    public static int CampFaction()
        => (int)Faction.Ashen;

    private static int Mix(int seed, int building, int salt)
        => (int)(((uint)unchecked((seed * 73856093) ^ (building * 19349663) ^ (salt * 83492791)) >> 3) % 100000);
}
