namespace Markwardt.ZombieSurvival;

/// <summary>The pure rules of the errands: the requests that are done by hand at a spot in a street and leave something standing there.</summary>
public static class ErrandRules
{
    /// <summary>The seconds of play after which a drawn pump gives water again: one day.</summary>
    public static readonly double PumpRefill = 720;

    /// <summary>The water a mended pump gives at one draw.</summary>
    public static readonly (string Item, int Count) PumpWater = ("cleanwater", 2);

    /// <summary>The factor on the time given to an errand, since the way there is part of it.</summary>
    public static readonly float TimeFactor = 1.4f;

    /// <summary>How close along the street a player must stand to work at a spot.</summary>
    public static readonly float ReachX = 30f;

    /// <summary>How close into the street a player must stand to work at a spot.</summary>
    public static readonly float ReachY = 22f;

    private static readonly string[] subjects =
    [
        "Jonah", "Mirela", "Old Teddy", "Priya", "Ruben", "Aunt Dot", "Tomas", "Lise", "Marcus", "Noor", "Sunny", "Abel",
        "Greta", "Yusuf", "Hollis", "Ines", "Walter", "Kit", "Dara", "Emmett",
    ];

    /// <summary>Gets the kinds of requests that are errands.</summary>
    public static IReadOnlyList<RequestKind> Kinds { get; } = [RequestKind.Burial, RequestKind.Notices, RequestKind.Lantern, RequestKind.Pump];

    /// <summary>Returns whether a kind of request is an errand.</summary>
    public static bool IsErrand(RequestKind kind)
        => kind is RequestKind.Burial or RequestKind.Notices or RequestKind.Lantern or RequestKind.Pump;

    /// <summary>Returns how many spots an errand visits.</summary>
    public static int SpotCount(RequestKind kind)
        => kind == RequestKind.Notices ? 3 : 1;

    /// <summary>Returns how often an errand is asked for beside the other requests.</summary>
    public static float Weight(RequestKind kind)
        => kind is RequestKind.Burial or RequestKind.Notices ? 1.5f : 1.2f;

    /// <summary>Returns the most works of a kind that stand in the city; the oldest comes down first.</summary>
    public static int Limit(RequestKind kind)
        => kind switch
        {
            RequestKind.Notices => 18,
            RequestKind.Burial => 12,
            RequestKind.Lantern => 8,
            _ => 4,
        };

    /// <summary>Returns the items one spot of an errand takes from the bag.</summary>
    public static IReadOnlyList<(string Item, int Count)> Cost(RequestKind kind)
        => kind switch
        {
            RequestKind.Burial => [("planks", 2)],
            RequestKind.Notices => [("nails", 2)],
            RequestKind.Lantern => [("battery", 1), ("scrap", 2)],
            RequestKind.Pump => [("scrap", 3), ("nails", 4)],
            _ => [],
        };

    /// <summary>Returns the cost of one spot in words, such as 1 battery and 2 scrap metal.</summary>
    public static string CostText(RequestKind kind)
        => string.Join(" and ", Cost(kind).Select(c => $"{c.Count} {SocialVisualRules.Counted(ItemCatalog.Get(c.Item).Name.ToLowerInvariant(), c.Count)}"));

    /// <summary>Returns the seconds a player holds still to do one spot.</summary>
    public static float Seconds(RequestKind kind)
        => kind switch
        {
            RequestKind.Burial => 7f,
            RequestKind.Notices => 2.5f,
            RequestKind.Lantern => 3.5f,
            _ => 8f,
        };

    /// <summary>Returns what the action marker says at a waiting spot.</summary>
    public static string Prompt(RequestKind kind, string subject)
        => kind switch
        {
            RequestKind.Burial => $"E  Hold to bury {subject}",
            RequestKind.Notices => $"E  Hold to nail up the notice about {subject}",
            RequestKind.Lantern => $"E  Hold to hang a lantern for {subject}",
            _ => "E  Hold to mend the hand pump",
        };

    /// <summary>Returns a name for the person an errand is about.</summary>
    public static string Subject(SeededRandom random)
        => random.Pick(subjects);

    /// <summary>Picks the spots of an errand from the free places of the streets, all in the street of the first where it has enough, so one trip does them.</summary>
    public static List<ContractSpot> Choose(SeededRandom random, IReadOnlyList<ContractSpot> free, int count)
    {
        List<ContractSpot> pool = [.. free];
        random.Shuffle(pool);
        List<ContractSpot> picked = pool.GroupBy(s => s.Zone).FirstOrDefault(g => g.Count() >= count)?.Take(count).ToList() ?? pool.Take(count).ToList();
        return picked.Select(s => s.Copy()).OrderBy(s => s.X).ToList();
    }

    /// <summary>Returns the open spot with the least distance, or null when every spot is done.</summary>
    public static ContractSpot? Nearest(IReadOnlyList<ContractSpot> spots, Func<ContractSpot, float> distance)
        => spots.Where(s => !s.Done).OrderBy(distance).FirstOrDefault();

    /// <summary>Returns the name shown under the compass for a tracked errand.</summary>
    public static string CompassName(RequestKind kind, string subject)
        => kind switch
        {
            RequestKind.Burial => $"Grave for {subject}",
            RequestKind.Notices => $"Notice post",
            RequestKind.Lantern => $"Lantern for {subject}",
            _ => "Hand pump",
        };

    /// <summary>Returns where along a street a spot lies, in words.</summary>
    public static string Whereabouts(float x, float width)
        => x < width / 3f ? "the west end" : x < width * 2f / 3f ? "the middle" : "the east end";
}
