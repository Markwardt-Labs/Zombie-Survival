namespace Markwardt.ZombieSurvival;

/// <summary>The pure numbers and words of the outpost works.</summary>
public static class OutpostWorkRules
{
    /// <summary>The seconds of dry weather one bottle of water takes to gather.</summary>
    public static readonly float DripSeconds = 160f;

    /// <summary>The seconds of rain one bottle of water takes to gather.</summary>
    public static readonly float RainSeconds = 40f;

    /// <summary>The seconds one find takes to turn up on the salvage bench.</summary>
    public static readonly float SortSeconds = 170f;

    /// <summary>How much faster a cistern or bench fills with a keeper to look after it.</summary>
    public static readonly float KeeperFactor = 1.6f;

    /// <summary>The most bottles a cistern holds.</summary>
    public static readonly int CisternHolds = 6;

    /// <summary>The most finds a bench holds.</summary>
    public static readonly int BenchHolds = 8;

    /// <summary>The seconds one plank keeps a watch fire burning.</summary>
    public static readonly float PlankSeconds = 360f;

    /// <summary>The most seconds a watch fire can be stoked to.</summary>
    public static readonly float FireHolds = 1080f;

    /// <summary>What a burning watch fire adds to the watch of its outpost when route risk is rated.</summary>
    public static readonly int FireWatch = 2;

    /// <summary>The seconds of hammering it takes to put a work up or pull it down.</summary>
    public static readonly float BuildSeconds = 3f;

    /// <summary>The first respawn marker of a field cot; the outpost is added to it. Buildings and the bedroll are numbered far below.</summary>
    public static readonly int RespawnBase = 1_000_000;

    private static readonly string[] finds = ["scrap", "nails", "planks", "scrap", "nails", "planks", "cloth", "rope"];

    private static readonly string[] rare = ["gears", "springs", "wire", "tape"];

    /// <summary>Gets every kind, in the order they are offered.</summary>
    public static IReadOnlyList<OutpostWorkKind> Kinds { get; } = [OutpostWorkKind.Cistern, OutpostWorkKind.Bench, OutpostWorkKind.WatchFire, OutpostWorkKind.Cot];

    /// <summary>Returns the respawn marker of the cot at an outpost.</summary>
    public static int RespawnMarker(int outpost)
        => RespawnBase + outpost;

    /// <summary>Returns the outpost a respawn marker names, or minus one when it is no cot.</summary>
    public static int RespawnOutpost(int marker)
        => marker >= RespawnBase ? marker - RespawnBase : -1;

    /// <summary>Returns the name of a kind.</summary>
    public static string Name(OutpostWorkKind kind)
        => kind switch
        {
            OutpostWorkKind.Cistern => "rain cistern",
            OutpostWorkKind.Bench => "salvage bench",
            OutpostWorkKind.WatchFire => "watch fire",
            _ => "field cot",
        };

    /// <summary>Returns what a kind is good for.</summary>
    public static string About(OutpostWorkKind kind)
        => kind switch
        {
            OutpostWorkKind.Cistern => "Catches clean water, far faster in rain. Draw it off when the barrel shows it.",
            OutpostWorkKind.Bench => "Odds and ends worth keeping pile up here. Clear the bench when it has some.",
            OutpostWorkKind.WatchFire => "Feed it planks. While it burns the road to this outpost is better watched.",
            _ => "Rest to heal, and come back here if you fall.",
        };

    /// <summary>Returns the materials a kind is built from.</summary>
    public static IReadOnlyList<(string Id, int Count)> Cost(OutpostWorkKind kind)
        => kind switch
        {
            OutpostWorkKind.Cistern => [("planks", 3), ("scrap", 2), ("nails", 2)],
            OutpostWorkKind.Bench => [("planks", 3), ("nails", 3)],
            OutpostWorkKind.WatchFire => [("scrap", 3), ("planks", 2)],
            _ => [("planks", 2), ("cloth", 3)],
        };

    /// <summary>Returns what comes back when a work is pulled down: half of each material, rounded down.</summary>
    public static List<(string Id, int Count)> Refund(OutpostWorkKind kind)
        => Cost(kind).Where(c => c.Count / 2 > 0).Select(c => (c.Id, c.Count / 2)).ToList();

    /// <summary>Returns how many things a kind can hold.</summary>
    public static int Holds(OutpostWorkKind kind)
        => kind switch
        {
            OutpostWorkKind.Cistern => CisternHolds,
            OutpostWorkKind.Bench => BenchHolds,
            _ => 0,
        };

    /// <summary>Returns what an emptied work hands over: water from a cistern, mixed materials from a bench with now and then something better.</summary>
    public static List<(string Id, int Count)> Take(SeededRandom random, OutpostWorkKind kind, int stock)
    {
        if (stock <= 0)
        {
            return [];
        }

        if (kind == OutpostWorkKind.Cistern)
        {
            return [("cleanwater", stock)];
        }

        Dictionary<string, int> found = [];
        for (int i = 0; i < stock; i++)
        {
            string id = random.Int(0, 7) == 0 ? rare[random.Int(0, rare.Length - 1)] : finds[random.Int(0, finds.Length - 1)];
            found[id] = found.GetValueOrDefault(id) + 1;
        }

        return found.Select(f => (f.Key, f.Value)).ToList();
    }
}
