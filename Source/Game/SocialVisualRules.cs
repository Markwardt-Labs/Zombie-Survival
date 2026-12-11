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

/// <summary>The pure rules of the small signs of people and days in the world: which cue a hiding place gives, how far a survivor speaks up about a request, the armband of a role, the dressing of a trader stall, the marks the days leave on building fronts and how a contract site is marked. Everything is cosmetic and seeded, so every machine draws the same.</summary>
public static class SocialVisualRules
{
    /// <summary>Returns the faction ranks a machine draws: the host counts its own, a client takes the ones the host sent, since the deals and inspections they come from are counted on the host only.</summary>
    public static (int Traders, int Wardens, int Ashen) Ranks(bool host, (int Traders, int Wardens, int Ashen) own, WorldStatus sent)
        => host ? own : (sent.Traders, sent.Wardens, sent.Ashen);

    /// <summary>The distance in pixels within which a survivor speaks up about a request, so nobody is nagged from across the base.</summary>
    public static readonly float BubbleRange = 200f;

    /// <summary>The most crates a stall shows.</summary>
    public static readonly int MostCrates = 5;

    /// <summary>The first day that leaves tally marks on the walls.</summary>
    public static readonly int FirstTallyDay = 5;

    /// <summary>Returns the cue a hiding place gives, by the id of its prop.</summary>
    public static HideCue CueOf(string propId)
        => propId switch
        {
            "bed" or "bunk_bed" or "hospital_bed" or "ward_bed" or "barracks_bunk" or "cell_bunk" or "tent" or "tent_dome" or "field_tent_small" or "army_tent_big" => HideCue.Bed,
            "big_crate" or "dumpster" or "shipping_container" or "container_stack" or "casket_stand" => HideCue.Lid,
            "car" or "car_wreck" or "car_van" or "truck" or "car_sedan" or "burned_car" or "taxi" or "police_car" or "police_cruiser_suv" or "paramedic_suv" or "scout_car" or "limo_wreck" or "overturned_car" or "armored_carrier"
                or "delivery_van" or "police_van" or "ambulance" or "ambulance_boxy" or "ambulance_wreck" or "mail_truck" or "ice_cream_truck" or "box_truck" or "fire_engine" or "school_bus" or "city_bus" or "crashed_bus" or "army_truck" or "rv_camper" or "burned_food_truck"
                or "boxcar" or "subway_car" or "subway_car_open" or "tram_car" or "lifeboat" or "sailboat_dry" or "tarped_boat" or "boat_hull" or "trawler_hull" => HideCue.Vehicle,
            _ => HideCue.Door,
        };

    /// <summary>Returns the armband look of a role: idle, guard, crafter, medic, farmer, engineer, outpost keeper and party member each get their own colour.</summary>
    public static int BandOf(SurvivorRole role)
        => Math.Clamp((int)role, 0, SocialArt.BandColors.Length - 1);

    /// <summary>The seconds a survivor waits before saying a request out loud again.</summary>
    public static readonly float RequestRepeat = 45f;

    // The last word of a name that takes no article: stuff that is poured, scooped or cut rather than counted.
    private static readonly HashSet<string> uncounted =
    [
        "ale", "antiseptic", "armor", "bacon", "bread", "broth", "butter", "candy", "charcoal", "chili", "chowder", "cider", "cloth", "cocoa", "coffee", "compote", "corn", "cornbread", "crayfish",
        "fish", "flour", "fluid", "fruit", "game", "gauze", "gel", "glue", "gunpowder", "hardtack", "honey", "honeycomb", "ibuprofen", "jerky", "kerosene", "metal", "mix", "moonshine", "oil",
        "pemmican", "pork", "porridge", "powder", "root", "rope", "rubber", "salve", "soda", "soup", "stew", "sweetcorn", "syrup", "tape", "tea", "tonic", "tubing", "tuna", "water", "wire",
    ];

    // "Jar of Jam" is counted by its jar.
    private static string HeadOf(string name)
    {
        int of = name.IndexOf(" of ", StringComparison.OrdinalIgnoreCase);
        return of < 0 ? name : name[..of];
    }

    /// <summary>Returns the name of a good as someone asks for it aloud: a bandage, an energy bar, some water, some beans.</summary>
    public static string AskedFor(string name)
    {
        string head = HeadOf(name);
        string last = head[(head.LastIndexOf(' ') + 1)..];
        if (last.EndsWith('s') || uncounted.Contains(last))
        {
            return $"some {name}";
        }

        return "aeiou".Contains(name[0]) ? $"an {name}" : $"a {name}";
    }

    /// <summary>Returns the name of a good after a number: 2 bandages, 3 canned beans, 2 clean water.</summary>
    public static string Counted(string name, int count)
    {
        string head = HeadOf(name);
        string last = head[(head.LastIndexOf(' ') + 1)..];
        // The one item whose name is already the plural.
        if (count == 1 && last.Equals("batteries", StringComparison.OrdinalIgnoreCase))
        {
            return name[..(head.Length - 3)] + "y" + name[head.Length..];
        }

        if (count == 1 || last.EndsWith('s') || uncounted.Contains(last.ToLowerInvariant()))
        {
            return name;
        }

        string plural = last.EndsWith("ch", StringComparison.Ordinal) || last.EndsWith("sh", StringComparison.Ordinal) || last.EndsWith('x') ? $"{head}es" : $"{head}s";
        return plural + name[head.Length..];
    }

    /// <summary>Returns the short line a survivor says out loud for a request: the good they ask for, or what they want cleared, scouted or held.</summary>
    public static string RequestLine(SurvivorRequest request)
    {
        string good = ItemCatalog.Exists(request.Item) ? ItemCatalog.Get(request.Item).Name.ToLowerInvariant() : "something";
        string asked = ItemCatalog.Exists(request.Item) ? AskedFor(good) : good;
        return request.Kind switch
        {
            RequestKind.Fetch => $"I could really use {asked}. Can you spare it?",
            RequestKind.Medicine => $"I need {asked}, and soon. Can you help?",
            RequestKind.Recover => $"I left something behind. Could you fetch my {good}?",
            RequestKind.Clear => "Somebody has to clear that place out. Could you?",
            RequestKind.Scout => "I wonder what is out there. Someone should scout it.",
            RequestKind.Defend => "We need someone to hold the base. Will you?",
            RequestKind.Burial => $"{request.Subject} is still lying out there. Would you bury them?",
            RequestKind.Notices => $"Have you seen {request.Subject}? Help me put the word up.",
            RequestKind.Lantern => $"Would you hang a light out for {request.Subject}?",
            RequestKind.Pump => "There is a hand pump out there. Can you get it working?",
            _ => "Could you do something for me?",
        };
    }

    /// <summary>Returns whether a survivor speaks up about a request: it is open, its goal is not reached yet and the player stands close.</summary>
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

    /// <summary>Returns which way the day's prices lean for the goods a stall offers, shown on the chalkboard of the stall: the mean wobble of the goods, with a dead zone so a quiet day reads level.</summary>
    public static StallTrend TrendOf(int seed, int day, IEnumerable<TradeOffer> offers)
        => Lean(TradeMarket.DayMood(seed, day, offers.Where(o => !o.Special).Select(o => o.Give.Item)));

    /// <summary>Returns the lean of a day's price wobble: up when goods are at least 4 percent dearer than the base price, down when at least 4 percent cheaper, else level.</summary>
    public static StallTrend Lean(float wobble)
        => wobble >= 0.04f ? StallTrend.Up : wobble <= -0.04f ? StallTrend.Down : StallTrend.Level;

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
