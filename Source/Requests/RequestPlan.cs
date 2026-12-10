namespace Markwardt.ZombieSurvival;

/// <summary>The pure rules of making a request: when one comes, what it is and what it pays.</summary>
public static class RequestPlan
{
    /// <summary>The most requests open at once.</summary>
    public static readonly int MaxActive = 3;

    /// <summary>The shortest wait for the next request, in seconds.</summary>
    public static readonly float MinDelay = 480f;

    /// <summary>The longest wait for the next request, in seconds.</summary>
    public static readonly float MaxDelay = 900f;

    /// <summary>The shortest time given to a request, in seconds.</summary>
    public static readonly float MinDeadline = 900f;

    /// <summary>The longest time given to a request, in seconds.</summary>
    public static readonly float MaxDeadline = 1500f;

    private static readonly (string Item, int Min, int Max)[][] fetch =
    [
        [("beans", 3, 6), ("water", 3, 5), ("bandage", 2, 4), ("planks", 5, 10), ("scrap", 5, 10), ("nails", 8, 15), ("cloth", 4, 8), ("battery", 2, 3), ("apple", 3, 5), ("onion", 3, 6), ("fish", 2, 4)],
        [("wire", 3, 6), ("gears", 2, 4), ("tape", 2, 4), ("rope", 2, 3), ("fuel", 1, 2), ("electronics", 2, 3), ("cleanwater", 3, 5), ("splint", 1, 2), ("jerky", 3, 5)],
        [("chemicals", 2, 4), ("sheet", 3, 5), ("purified", 2, 4), ("adrenaline", 1, 2), ("sandbags", 3, 5), ("fittings", 3, 5), ("springs", 3, 5)],
    ];

    private static readonly (string Item, int Count)[][] rewards =
    [
        [("beans", 3), ("bandage", 2), ("scrap", 5), ("planks", 5), ("battery", 2), ("nails", 8)],
        [("medkit", 1), ("battery", 3), ("wire", 4), ("rope", 3), ("bandage", 3), ("adrenaline", 1)],
        [("medkit", 2), ("adrenaline", 2), ("electronics", 3), ("sheet", 4), ("purified", 3)],
    ];

    /// <summary>Returns the seconds until the next request, from 8 to 15 minutes.</summary>
    public static float NextDelay(SeededRandom random)
        => random.Range(MinDelay, MaxDelay);

    /// <summary>Returns the seconds a request is given, from 15 to 25 minutes.</summary>
    public static float Deadline(SeededRandom random)
        => random.Range(MinDeadline, MaxDeadline);

    /// <summary>Returns the tier of the asked for items for a number of revealed groups: 0 for groups 1 and 2, 1 for 3 and 4, 2 beyond.</summary>
    public static int Tier(int group)
        => group <= 2 ? 0 : group <= 4 ? 1 : 2;

    /// <summary>Returns the items a fetch request of a tier can ask for.</summary>
    public static IReadOnlyList<string> FetchItems(int tier)
        => fetch[Math.Clamp(tier, 0, fetch.Length - 1)].Select(f => f.Item).ToList();

    /// <summary>Returns the kinds a context allows, each with its weight.</summary>
    public static IReadOnlyList<(RequestKind Kind, float Weight)> Weights(RequestContext context)
    {
        List<(RequestKind Kind, float Weight)> weights =
        [
            (RequestKind.Fetch, 3f),
            (RequestKind.Medicine, 1.5f),
            (RequestKind.Clear, context.Clear.Count > 0 ? 2f : 0f),
            (RequestKind.Scout, context.Scout.Count > 0 ? 2f : 0f),
            (RequestKind.Defend, context.CanDefend ? 1f : 0f),
            (RequestKind.Recover, context.Recover.Count > 0 ? 1.5f : 0f),
        ];

        // The errands come after the older kinds and only when the streets have room for them.
        foreach (RequestKind kind in ErrandRules.Kinds)
        {
            if (context.Spots.Count >= ErrandRules.SpotCount(kind) && (kind != RequestKind.Pump || context.CanMendPump))
            {
                weights.Add((kind, ErrandRules.Weight(kind)));
            }
        }

        return weights;
    }

    /// <summary>Picks a kind of request, only from those the context allows.</summary>
    public static RequestKind Pick(SeededRandom random, RequestContext context)
    {
        IReadOnlyList<(RequestKind Kind, float Weight)> weights = Weights(context);
        return weights[random.Weighted(weights.Select(w => w.Weight).ToList())].Kind;
    }

    /// <summary>Makes a request of a survivor, the same for the same random source and context.</summary>
    public static SurvivorRequest Create(SeededRandom random, int id, int member, string name, RequestContext context)
    {
        RequestKind kind = Pick(random, context);
        int tier = Tier(context.Group);
        SurvivorRequest request = new() { Id = id, Member = member, Name = name, Kind = kind, Total = Deadline(random) };
        request.Left = request.Total;
        switch (kind)
        {
            case RequestKind.Fetch:
                (string item, int min, int max) = random.Pick(fetch[tier]);
                request.Item = item;
                request.Count = random.Int(min, max + 1);
                break;
            case RequestKind.Medicine:
                request.Item = tier == 0 || random.Chance(0.5f) ? "antiseptic" : "medkit";
                request.Count = tier == 2 ? random.Int(1, 3) : 1;
                break;
            case RequestKind.Clear:
                request.Building = random.Pick(context.Clear);
                break;
            case RequestKind.Scout:
                request.Building = random.Pick(context.Scout);
                break;
            case RequestKind.Recover:
                RecoverSpot spot = random.Pick(context.Recover);
                request.Building = spot.Building;
                request.Zone = spot.Zone;
                request.Container = spot.Container;
                request.Item = ItemCatalogNotes.Keepsake;
                request.Count = 1;
                break;
            default:
                if (ErrandRules.IsErrand(kind))
                {
                    request.Spots = ErrandRules.Choose(random, context.Spots, ErrandRules.SpotCount(kind));
                    request.Subject = ErrandRules.Subject(random);
                    request.Count = request.Spots.Count;
                    request.Total *= ErrandRules.TimeFactor;
                    request.Left = request.Total;
                }

                break;
        }

        request.Reward = Reward(random, kind, tier, request.Item);
        return request;
    }

    /// <summary>Returns the payment for a request: two kinds of items, three for the harder kinds, never the item that was asked for.</summary>
    public static Dictionary<string, int> Reward(SeededRandom random, RequestKind kind, int tier, string asked)
    {
        List<(string Item, int Count)> pool = rewards[Math.Clamp(tier, 0, rewards.Length - 1)].Where(r => r.Item != asked).ToList();
        int entries = kind is RequestKind.Clear or RequestKind.Defend or RequestKind.Recover || ErrandRules.IsErrand(kind) ? 3 : 2;
        Dictionary<string, int> reward = [];
        for (int i = 0; i < entries && pool.Count > 0; i++)
        {
            int at = random.Int(0, pool.Count);
            reward[pool[at].Item] = pool[at].Count;
            pool.RemoveAt(at);
        }

        return reward;
    }
}
