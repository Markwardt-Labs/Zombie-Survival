namespace Markwardt.ZombieSurvival;

/// <summary>One deal the player made: what they got and what they paid, on a day.</summary>
/// <param name="Day">The day of the deal.</param>
/// <param name="With">Who it was made with: a trader's name or a place.</param>
/// <param name="Got">The item received.</param>
/// <param name="GotCount">How many.</param>
/// <param name="Paid">What was paid, as item and count.</param>
public sealed record BarterEntry(int Day, string With, string Got, int GotCount, List<TradeStack> Paid);

/// <summary>The deals the player has made, kept for the journal: only what the player handled themselves, so it tells nothing of what a trader might have had.</summary>
public sealed class BarterLog
{
    /// <summary>The most deals kept.</summary>
    public static readonly int Limit = 60;

    private readonly List<BarterEntry> entries = [];

    /// <summary>Gets the deals, oldest first.</summary>
    public IReadOnlyList<BarterEntry> Entries => entries;

    /// <summary>Gets how many deals were ever made, which does not fall when old ones are dropped.</summary>
    public int Total { get; private set; }

    /// <summary>Adds a deal, dropping the oldest past the limit.</summary>
    public void Add(BarterEntry entry)
    {
        entries.Add(entry);
        Total++;
        while (entries.Count > Limit)
        {
            entries.RemoveAt(0);
        }
    }

    /// <summary>Returns the lines of the journal, newest first.</summary>
    public IEnumerable<string> Lines()
        => entries.AsEnumerable().Reverse().Select(Line);

    /// <summary>Returns the line of one deal.</summary>
    public static string Line(BarterEntry entry)
    {
        string paid = string.Join(" and ", entry.Paid.Select(p => $"{p.Count} {ItemCatalog.Get(p.Item).Name}"));
        return $"Day {entry.Day}: got {entry.GotCount} {ItemCatalog.Get(entry.Got).Name} from {entry.With} for {paid}.";
    }

    /// <summary>Returns the saved form.</summary>
    public BarterData ToData()
        => new() { Total = Total, Entries = entries.ToList() };

    /// <summary>Takes over a saved log, ignoring deals of items that no longer exist.</summary>
    public void Load(BarterData? data)
    {
        entries.Clear();
        Total = 0;
        if (data == null)
        {
            return;
        }

        entries.AddRange(data.Entries.Where(e => ItemCatalog.Exists(e.Got) && e.Paid.All(p => ItemCatalog.Exists(p.Item))).TakeLast(Limit));
        Total = Math.Max(data.Total, entries.Count);
    }
}

/// <summary>The saved form of <see cref="BarterLog"/>.</summary>
public sealed record BarterData
{
    /// <summary>Gets how many deals were ever made.</summary>
    public int Total { get; init; }

    /// <summary>Gets the latest deals.</summary>
    public List<BarterEntry> Entries { get; init; } = [];
}
