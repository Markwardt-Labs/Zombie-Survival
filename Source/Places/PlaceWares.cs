namespace Markwardt.ZombieSurvival;

/// <summary>Which goods stand out on the counter of a special location, read off its deals so the counter never shows what the place does not trade.</summary>
public static class PlaceWares
{
    /// <summary>Gets how many kinds of goods a counter shows.</summary>
    public static readonly int Shown = 3;

    /// <summary>Returns the items on the counter of a place: what it sells, then what it barters for, then its welcome gift; empty for a place that trades in none.</summary>
    public static IReadOnlyList<string> ItemsOf(SpecialService service)
        => [.. PlaceOffers.Stock(service).Select(o => o.Give)
            .Concat(PlaceOffers.Buys(service).Select(o => o.Pay))
            .Append(PlaceOffers.Gift(service).Item)
            .Where(i => i.Length > 0)
            .Distinct()
            .Take(Shown)];

    /// <summary>Returns a bit for each good on the counter that every deal selling it is used up for the day, from how often each deal key was made today.</summary>
    public static int SoldOut(SpecialService service, Func<string, int> usedToday)
    {
        IReadOnlyList<string> goods = ItemsOf(service);
        int mask = 0;
        for (int i = 0; i < goods.Count; i++)
        {
            List<PlaceOffer> deals = PlaceOffers.Stock(service).Where(o => o.Give == goods[i]).ToList();
            if (deals.Count > 0 && deals.All(o => usedToday(o.Key) >= o.Cap))
            {
                mask |= 1 << i;
            }
        }

        return mask;
    }
}
