namespace Markwardt.ZombieSurvival;

/// <summary>One deal of a shop as shown: the goods, what they cost, how many are left and whether the player can take it.</summary>
/// <param name="Index">The index of the deal in its source: the offer of the stall or the entry of the board.</param>
/// <param name="FromStall">Whether the deal is an offer of the wandering trader, which is bought through the trade path, rather than a row of the board.</param>
/// <param name="Goods">The goods handed over.</param>
/// <param name="Price">What is paid.</param>
/// <param name="Note">The small line under the goods: the stock or the uses left today.</param>
/// <param name="Rare">Whether it is the rare deal of the visit.</param>
/// <param name="Enabled">Whether it can be taken now.</param>
/// <param name="Reason">Why not, or null.</param>
/// <param name="Button">The words of the button: Buy, Rare or Sell.</param>
public sealed record ShopRow(int Index, bool FromStall, ItemAmount Goods, IReadOnlyList<ItemAmount> Price, string Note, bool Rare, bool Enabled, string? Reason, string Button);

/// <summary>A titled list of deals with the line the speaker says about it.</summary>
/// <param name="Title">The title, or empty for a list that needs none.</param>
/// <param name="Quote">What the speaker says about it.</param>
/// <param name="Rows">The deals.</param>
public sealed record ShopSection(string Title, string Quote, IReadOnlyList<ShopRow> Rows);

/// <summary>One kind of item in the bag with what it is worth, for the column beside the goods.</summary>
/// <param name="Item">The item id.</param>
/// <param name="Count">How many are held.</param>
/// <param name="Value">What one is worth in barter.</param>
/// <param name="Wanted">Whether a listed deal asks for it.</param>
public sealed record BagRow(string Item, int Count, int Value, bool Wanted);

/// <summary>Pure rows of the shop panel, made from the offers of the stall or the rows of a board.</summary>
public static class ShopModel
{
    /// <summary>Returns the deals of the wandering trader as rows. <paramref name="blocker"/> says why an offer cannot be bought now, or null.</summary>
    public static IReadOnlyList<ShopRow> Deals(IReadOnlyList<TradeOffer> offers, Func<TradeOffer, string?> blocker)
        => [.. offers.Select((o, i) => new ShopRow(i, true, new ItemAmount(o.Give.Item, o.Give.Count), [.. o.Ask.Select(a => new ItemAmount(a.Item, a.Count))], o.Special && o.Stock > 0 ? $"Rare find, {PanelText.Stock(o.Stock)}" : PanelText.Stock(o.Stock), o.Special, blocker(o) == null, blocker(o), o.Special ? "Rare" : "Buy"))];

    /// <summary>Returns the sections of a board of deals: each section with its rows, where a row is a deal of the counter (a take and a give), shown with its uses left today.</summary>
    public static IReadOnlyList<ShopSection> Counter(ServiceBoard board)
        => [.. board.Sections.Select(s => new ShopSection(s.Title, s.Quote, [.. s.Entries.Select(Row)]))];

    /// <summary>Returns the bag as rows: the deals' wanted items first, then the dearest.</summary>
    public static IReadOnlyList<BagRow> Bag(IReadOnlyDictionary<string, int> bag, IEnumerable<ShopRow> rows)
    {
        HashSet<string> wanted = [.. rows.SelectMany(r => r.Price.Select(p => p.Item))];
        return [.. bag.Where(b => b.Value > 0).Select(b => new BagRow(b.Key, b.Value, ItemValues.Of(b.Key), wanted.Contains(b.Key))).OrderByDescending(b => b.Wanted).ThenByDescending(b => b.Value).ThenBy(b => b.Item, StringComparer.Ordinal)];
    }

    /// <summary>Returns the barter worth of the whole bag.</summary>
    public static int BagWorth(IReadOnlyList<BagRow> bag)
        => bag.Sum(b => b.Value * b.Count);

    private static ShopRow Row(ServiceEntry entry)
    {
        ItemAmount goods = entry.Gains.FirstOrDefault() ?? new ItemAmount("scrap", 1);
        string note = PanelText.Uses(entry.Left, entry.PerDay);
        return new ShopRow(entry.Index, false, goods, entry.Costs, note, false, entry.Enabled, entry.Reason, entry.Title.StartsWith("Sell", StringComparison.Ordinal) ? "Sell" : "Buy");
    }
}
