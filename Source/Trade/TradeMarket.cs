namespace Markwardt.ZombieSurvival;

/// <summary>What the players have bought and sold lately: the market remembers it for a few days, so a thing everyone buys gets dearer and a thing everyone sells gets cheaper.</summary>
public sealed class MarketMemory
{
    private readonly Dictionary<string, (int Bought, int Sold, int Day)> entries = [];

    /// <summary>Notes units bought from or sold to a trader on a day.</summary>
    public void Note(string item, int bought, int sold, int day)
    {
        (int b, int s, _) = Aged(item, day);
        entries[item] = (b + bought, s + sold, day);
    }

    /// <summary>Returns the units of an item bought lately, fewer the older they are.</summary>
    public int Bought(string item, int day)
        => Aged(item, day).Bought;

    /// <summary>Returns the units of an item sold lately.</summary>
    public int Sold(string item, int day)
        => Aged(item, day).Sold;

    /// <summary>Returns the saved form: item, bought, sold, day.</summary>
    public List<string[]> ToData()
        => entries.Select(e => new[] { e.Key, e.Value.Bought.ToString(System.Globalization.CultureInfo.InvariantCulture), e.Value.Sold.ToString(System.Globalization.CultureInfo.InvariantCulture), e.Value.Day.ToString(System.Globalization.CultureInfo.InvariantCulture) }).ToList();

    /// <summary>Takes over saved entries and ignores malformed ones.</summary>
    public void Load(IEnumerable<string[]>? data)
    {
        entries.Clear();
        foreach (string[] row in data ?? [])
        {
            if (row.Length >= 4 && ItemCatalog.Exists(row[0]) && int.TryParse(row[1], out int bought) && int.TryParse(row[2], out int sold) && int.TryParse(row[3], out int day))
            {
                entries[row[0]] = (Math.Max(0, bought), Math.Max(0, sold), day);
            }
        }
    }

    private (int Bought, int Sold, int Day) Aged(string item, int day)
    {
        if (!entries.TryGetValue(item, out (int Bought, int Sold, int Day) entry))
        {
            return (0, 0, day);
        }

        int fade = Math.Max(0, day - entry.Day);
        return (Math.Max(0, entry.Bought - fade), Math.Max(0, entry.Sold - fade), day);
    }
}

/// <summary>The pure rules of the moving prices of traders: a daily wobble, scarcity and glut, a bulk discount, the standing of the players and the stock that rotates every day. A trader never sells below the value of the goods, and the base deals of <see cref="TradePlan"/> keep their margin.</summary>
public static class TradeMarket
{
    /// <summary>The most the daily wobble moves a price either way.</summary>
    public static readonly float WobbleCap = 0.10f;

    /// <summary>The most scarcity adds to a price and glut takes off the asked goods.</summary>
    public static readonly float PressureCap = 0.10f;

    /// <summary>The price change for each recent unit.</summary>
    public static readonly float PressureStep = 0.02f;

    /// <summary>The share off a deal of three goods or more.</summary>
    public static readonly float BulkDiscount = 0.05f;

    /// <summary>Returns the wobble of an item on a day, from minus to plus the cap, fixed by the world.</summary>
    public static float Wobble(int seed, int day, string item)
        => (SeededRandom.From(seed, 730, day, StableHash(item)).Float() * 2f - 1f) * WobbleCap;

    /// <summary>Returns how the prices of a trader's goods stand on a day: the average wobble of the goods, minus to plus the cap, so a stall can show an arrow up or down.</summary>
    public static float DayMood(int seed, int day, IEnumerable<string> goods)
    {
        List<string> list = [.. goods];
        return list.Count == 0 ? 0f : list.Average(item => Wobble(seed, day, item));
    }

    /// <summary>Returns the price pressure of recent units: scarcity for bought goods raises, glut for sold goods lowers (negative).</summary>
    public static float Pressure(int bought, int sold)
        => Math.Clamp(bought * PressureStep, 0f, PressureCap) - Math.Clamp(sold * PressureStep, 0f, PressureCap);

    /// <summary>Returns the discount of a deal for a number of goods: three or more get a share off.</summary>
    public static float Bulk(int goods)
        => goods >= 3 ? BulkDiscount : 0f;

    /// <summary>Returns the factor on what a deal asks: one plus the wobble and the pressure of the goods and the glut of what is asked, less the bulk discount and the cut of the standing.</summary>
    public static float Factor(int seed, int day, TradeOffer offer, MarketMemory memory, Standing standing)
    {
        float goods = Wobble(seed, day, offer.Give.Item) + Pressure(memory.Bought(offer.Give.Item, day), 0);
        float asked = offer.Ask.Count == 0 ? 0f : offer.Ask.Average(a => Pressure(0, memory.Sold(a.Item, day)));
        return Math.Clamp(1f + goods + asked - Bulk(offer.Give.Count), 0.8f, 1.25f) * (1f - standing.PriceCut);
    }

    /// <summary>Returns how much the stock of a deal moves with the day: minus one, nothing or plus one, never below one in the end.</summary>
    public static int StockShift(int seed, int day, string item)
        => SeededRandom.From(seed, 731, day, StableHash(item)).Int(-1, 2);

    /// <summary>Returns the offers of a trader with the stock rotated for the day and every ask repriced; the value asked never falls under the value of the goods.</summary>
    public static List<TradeOffer> Reprice(IEnumerable<TradeOffer> offers, int seed, int day, MarketMemory memory, Standing standing)
    {
        List<TradeOffer> result = [];
        foreach (TradeOffer offer in offers)
        {
            float factor = Factor(seed, day, offer, memory, standing);
            int given = ItemValues.Of(offer.Give.Item) * offer.Give.Count;
            int total = offer.Ask.Sum(a => ItemValues.Of(a.Item) * a.Count);
            int target = Math.Max(given, (int)MathF.Round(total * factor));
            List<TradeStack> ask = offer.Ask.ToList();
            ask = Fit(ask, total, target);
            int stock = offer.Special ? offer.Stock : Math.Clamp(offer.Stock + StockShift(seed, day, offer.Give.Item), 1, 4);
            result.Add(offer with { Ask = ask, Stock = stock });
        }

        return result;
    }

    private static List<TradeStack> Fit(List<TradeStack> ask, int total, int target)
    {
        bool changed = true;
        while (changed)
        {
            changed = false;
            if (total > target)
            {
                foreach (int i in Enumerable.Range(0, ask.Count).OrderByDescending(i => ItemValues.Of(ask[i].Item)))
                {
                    int value = ItemValues.Of(ask[i].Item);
                    if (ask[i].Count > 1 && total - value >= target)
                    {
                        ask[i] = ask[i] with { Count = ask[i].Count - 1 };
                        total -= value;
                        changed = true;
                        break;
                    }
                }
            }
            else if (total < target)
            {
                int cheapest = Enumerable.Range(0, ask.Count).OrderBy(i => ItemValues.Of(ask[i].Item)).First();
                ItemDef def = ItemCatalog.Get(ask[cheapest].Item);
                if (ask[cheapest].Count < Math.Max(def.MaxStack, 6))
                {
                    ask[cheapest] = ask[cheapest] with { Count = ask[cheapest].Count + 1 };
                    total += ItemValues.Of(ask[cheapest].Item);
                    changed = true;
                }
            }
        }

        return ask;
    }

    private static int StableHash(string text)
    {
        int hash = 17;
        foreach (char c in text)
        {
            hash = (hash * 31) + c;
        }

        return hash;
    }
}
