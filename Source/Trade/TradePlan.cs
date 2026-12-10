namespace Markwardt.ZombieSurvival;

/// <summary>Works out, from the seed, what a trader offers on a visit. Every deal asks a quarter more than the item values, so the trader always profits.</summary>
public static class TradePlan
{
    /// <summary>The share the trader keeps: what is asked is worth at least this much more than what is given.</summary>
    public static readonly float Margin = 0.25f;

    /// <summary>The fewest deals a trader has.</summary>
    public static readonly int MinOffers = 6;

    /// <summary>The most deals a trader has.</summary>
    public static readonly int MaxOffers = 8;

    private static readonly int maxStackAsked = 6;

    private static readonly string[] surfaceGive =
    [
        "beans", "water", "bar", "soda", "soup", "jerky", "fruit", "tea", "bandage", "painkillers", "antiseptic", "splint",
        "planks", "nails", "cloth", "tape", "rope", "battery", "wire", "glue", "bottle", "alcohol", "campfire_kit",
    ];

    private static readonly string[] downtownGive = ["radiopart", "battery", "flashlight", "electronics", "wire", "campfire_kit", "adrenaline", "tape"];

    private static readonly string[] heavyGive = ["bodyarmor", "riotgear", "steelplate", "generatorpart", "turretkit", "railoil"];

    private static readonly Dictionary<District, string[]> researchParts = new()
    {
        [District.Suburbs] = ["radiopart", "electronics"],
        [District.Midtown] = ["radiopart", "electronics"],
        [District.Downtown] = ["radiopart", "circuitboard"],
        [District.Medical] = ["labsample", "syringekit"],
        [District.Military] = ["fieldradio", "radiopart"],
        [District.Industrial] = ["circuitboard", "generatorpart"],
        [District.Waterfront] = ["waterfilter", "turretkit"],
        [District.OldTown] = ["parchmentmap", "oillantern"],
    };

    private static readonly string[] surfaceWeapons = ["sledge", "katana", "spikedbat", "riotshield", "hatchet"];

    private static readonly string[] downtownWeapons = ["katana", "sledge", "riotshield", "wrench"];

    private static readonly string[] greetings =
    [
        "Nothing here is money, and every deal asks a quarter more than it is worth.",
        "Goods for goods. I keep a quarter on top, for my feet.",
        "Look first. Everything costs a bit more than it ought to.",
        "No coins, no credit. Show me what is in the bag.",
        "Today's cart, while it lasts. I round in my own favour, by a quarter.",
        "Take your time. The dead will not, but you may.",
    ];

    /// <summary>Returns what the trader says over the day's deals, one line for a visit so every player reads the same. At the stall, with the swaps beside it, the line opens by calling the buyer up.</summary>
    public static string Greeting(int visit, bool stall)
    {
        string line = greetings[(int)((uint)(visit - 1) % (uint)greetings.Length)];
        return stall ? $"Step up. {line}" : line;
    }

    /// <summary>Returns the items a trader of a district hands over in ordinary deals.</summary>
    public static IReadOnlyList<string> GivePool(District district)
        => district switch
        {
            District.Suburbs or District.Midtown => surfaceGive,
            District.Downtown => [.. downtownGive, .. heavyGive],
            _ => [.. ItemCatalogDistricts.Of(district).Where(id => !ItemCatalog.Get(id).IsWeapon), .. heavyGive, "campfire_kit", "bandage"],
        };

    /// <summary>Returns the items a trader of a district takes in payment: materials for the later districts, and food and medicine too on the surface.</summary>
    public static IReadOnlyList<string> AskPool(District district)
    {
        HashSet<string> own = [.. GivePool(district)];
        IEnumerable<ItemDef> items = ItemCatalog.All.Where(i => i.Kind == ItemKind.Material || (district <= District.Midtown && i.Kind is ItemKind.Food or ItemKind.Medicine));
        return items.Where(i => i.Id != "medkit" && !own.Contains(i.Id) && !ItemCatalogDistricts.All.Any(d => d.Id == i.Id) && !ItemCatalogHeavy.All.Any(h => h.Id == i.Id)).Select(i => i.Id).Order(StringComparer.Ordinal).ToList();
    }

    /// <summary>Returns what a trader of a district keeps for the one rare deal: a weapon of the district, medkits or a research part.</summary>
    public static IReadOnlyList<TradeStack> SpecialPool(District district)
    {
        string[] weapons = district switch
        {
            District.Suburbs or District.Midtown => surfaceWeapons,
            District.Downtown => downtownWeapons,
            _ => [.. ItemCatalogDistricts.Of(district).Where(id => ItemCatalog.Get(id).IsWeapon)],
        };
        List<TradeStack> pool = [.. weapons.Select(id => new TradeStack(id, 1)), new TradeStack("medkit", 2)];
        pool.AddRange(researchParts[district].Select(id => new TradeStack(id, 1)));
        return pool;
    }

    /// <summary>Returns the offers of a visit: six to eight deals, one of them the rare one, and with a day above zero now and then one more from the region of the trader. The same seed, visit, district and day always give the same list.</summary>
    public static List<TradeOffer> Offers(int seed, int visit, District district, int day = 0, float specialChance = 0f)
    {
        SeededRandom random = SeededRandom.From(seed, 720, visit, (int)district);
        TradeStack special = random.Pick(SpecialPool(district));
        List<string> gives = [.. GivePool(district).Where(id => id != special.Item)];
        random.Shuffle(gives);
        int count = random.Int(MinOffers, MaxOffers + 1);
        IReadOnlyList<string> asks = AskPool(district);
        List<TradeOffer> offers = [];
        foreach (string item in gives.Take(count - 1))
        {
            offers.Add(Regular(random, item, asks));
        }

        if (TraderStock.Pick(seed, visit, district, day, specialChance) is { } regionalItem && offers.All(o => o.Give.Item != regionalItem) && special.Item != regionalItem)
        {
            offers.Add(Regular(SeededRandom.From(seed, 7213, visit, (int)district, day), regionalItem, asks));
        }

        offers.Add(new TradeOffer { Give = special, Ask = Bundle(random, ItemValues.Of(special.Item) * special.Count, asks, special.Item, true), Stock = 1, Special = true });
        return offers;
    }

    /// <summary>Returns the lowest value that a payment for a given value must reach.</summary>
    public static int Needed(int givenValue)
        => (int)MathF.Ceiling(givenValue * (1f + Margin));

    private static TradeOffer Regular(SeededRandom random, string item, IReadOnlyList<string> asks)
    {
        ItemDef def = ItemCatalog.Get(item);
        int value = ItemValues.Of(item);
        int most = Math.Max(1, Math.Min(def.MaxStack, value <= 3 ? 4 : value <= 8 ? 2 : 1));
        int amount = random.Int(1, most + 1);
        return new TradeOffer { Give = new TradeStack(item, amount), Ask = Bundle(random, value * amount, asks, item, false), Stock = random.Int(1, 4) };
    }

    private static List<TradeStack> Bundle(SeededRandom random, int givenValue, IReadOnlyList<string> pool, string give, bool rare)
    {
        int need = Needed(givenValue);
        List<string> candidates = pool.Where(id => id != give).ToList();
        random.Shuffle(candidates);
        if (!rare)
        {
            foreach (string id in candidates)
            {
                int each = ItemValues.Of(id);
                int count = (int)MathF.Ceiling(need / (float)each);
                if (count <= maxStackAsked)
                {
                    return [new TradeStack(id, count)];
                }
            }
        }

        // A rare deal, or one nothing common pays for alone, takes a bundle of up to three kinds.
        List<TradeStack> bundle = [];
        int remaining = need;
        foreach (string id in candidates.OrderByDescending(ItemValues.Of).ThenBy(id => id, StringComparer.Ordinal).Take(12).OrderBy(_ => random.Float()))
        {
            if ((remaining <= 0 && (!rare || bundle.Count >= 2)) || bundle.Count == 3)
            {
                break;
            }

            int each = ItemValues.Of(id);
            int count = Math.Clamp((int)MathF.Ceiling(remaining / (float)each), 1, bundle.Count == 2 ? 12 : random.Int(2, maxStackAsked + 1));
            bundle.Add(new TradeStack(id, count));
            remaining -= count * each;
        }

        if (remaining > 0 && bundle.Count > 0)
        {
            TradeStack last = bundle[^1];
            bundle[^1] = last with { Count = last.Count + (int)MathF.Ceiling(remaining / (float)ItemValues.Of(last.Item)) };
        }

        return bundle;
    }
}
