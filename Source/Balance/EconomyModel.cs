namespace Markwardt.ZombieSurvival;

/// <summary>When a purchase was made in a simulated game.</summary>
/// <param name="Purchase">The purchase.</param>
/// <param name="Minute">The minute of play it was paid, or null when it never was.</param>
/// <param name="Open">The minute of play from which it could have been bought if the storage had paid for it.</param>
/// <param name="Limit">The item whose shortage held it back longest at the end, or null when it was paid as soon as it opened.</param>
public sealed record PurchaseResult(Purchase Purchase, float? Minute, float? Open, string? Limit)
{
    /// <summary>Gets the minutes between the purchase opening and being paid, which is how long the economy held it back.</summary>
    public float? Lag => Minute - Open;
}

/// <summary>When a milestone was reached in a simulated game.</summary>
/// <param name="Milestone">The milestone.</param>
/// <param name="Minute">The minute of play every purchase of it was done, or null when it never was.</param>
public sealed record MilestoneResult(Milestone Milestone, float? Minute)
{
    /// <summary>Gets whether it was reached within the time the milestone allows.</summary>
    public bool OnTime => Minute is { } minute && minute <= Milestone.LatestMinutes;

    /// <summary>Gets whether it was reached before the earliest time the milestone allows.</summary>
    public bool TooQuick => Minute is { } minute && minute < Milestone.EarliestMinutes;
}

/// <summary>What the simulated game came to.</summary>
public sealed class EconomyResult
{
    /// <summary>Gets when every purchase was made.</summary>
    public required IReadOnlyList<PurchaseResult> Purchases { get; init; }

    /// <summary>Gets when every milestone was reached.</summary>
    public required IReadOnlyList<MilestoneResult> Milestones { get; init; }

    /// <summary>Gets the items left in storage at the end.</summary>
    public required IReadOnlyDictionary<string, float> Stock { get; init; }

    /// <summary>Gets the minute at which the looter had opened every container of a district they will open, by district.</summary>
    public required IReadOnlyDictionary<District, float?> ExhaustedAt { get; init; }

    /// <summary>Gets the minutes simulated.</summary>
    public required int Minutes { get; init; }
}

/// <summary>A simulated game of the economy: a looter searches the open districts, events, raids and objectives add to the storage, and the base buys what the campaign asks for as soon as it can pay.</summary>
public static class EconomyModel
{
    /// <summary>The supply crates and caches a player finds and opens in a minute of play: a loot event comes every few minutes and not every one is reached.</summary>
    public static readonly float EventLootPerMinute = 0.06f;

    /// <summary>The rolls of one supply crate.</summary>
    public static readonly int EventRolls = 9;

    /// <summary>The share of the materials found that goes into things other than the campaign: barricading doors, crafting weapons and gear, trading and repairs.</summary>
    public static readonly float Leakage = 0.2f;

    /// <summary>The share of raids the base repels, which pay scrap.</summary>
    public static readonly float RepelledShare = 0.8f;

    /// <summary>The minute of play at which a player has done three quarters of each tier of objectives, from tier 1.</summary>
    public static readonly float[] TierMinutes = [30f, 70f, 120f, 190f, 270f, 370f, 500f, 650f, 800f];

    /// <summary>The share of the objectives of the last tiers a player finishes, since some ask for thousands of kills or fifty kilometres.</summary>
    public static readonly float LateTierShare = 0.5f;

    /// <summary>The longest game simulated, in minutes.</summary>
    public static readonly int MaxMinutes = 2400;

    /// <summary>Returns the group reached at a minute: the groups whose predecessor is connected.</summary>
    public static int GroupAt(float minute)
        => 1 + EconomyPlan.ConnectedAt.Take(SourceCatalog.GroupCount - 1).Count(t => t <= minute);

    /// <summary>Plays the campaign from an empty storage and reports when everything was bought.</summary>
    public static EconomyResult Run(LootSurvey survey, float? focus = null)
    {
        IReadOnlyList<Purchase> plan = EconomyPlan.Purchases;
        Dictionary<string, float> stock = [];
        Dictionary<string, float?> boughtAt = plan.ToDictionary(p => p.Id, _ => (float?)null);
        Dictionary<string, float?> openedAt = plan.ToDictionary(p => p.Id, _ => (float?)null);
        Dictionary<string, string?> limit = plan.ToDictionary(p => p.Id, _ => (string?)null);
        Dictionary<District, float> opened = survey.Districts.Keys.ToDictionary(d => d, _ => 0f);
        Dictionary<District, float?> exhausted = survey.Districts.Keys.ToDictionary(d => d, _ => (float?)null);
        float raidTimer = 0f;
        int tierDone = 0;
        int minutes = MaxMinutes;
        for (int minute = 0; minute < MaxMinutes; minute++)
        {
            int group = GroupAt(minute);
            List<Purchase> available = plan.Where(p => boughtAt[p.Id] == null && EconomyPlan.ConnectedAt[p.Group - 1] <= minute && p.Needs.All(n => boughtAt[n] != null)).ToList();
            List<Purchase> wanted = plan.Where(p => boughtAt[p.Id] == null && EconomyPlan.ConnectedAt[p.Group - 1] <= minute).ToList();
            if (wanted.Count == 0)
            {
                wanted = plan.Where(p => boughtAt[p.Id] == null && p.Group <= group + 1).ToList();
            }

            Dictionary<string, float> deficit = Deficit(wanted, stock);
            Loot(survey, group, minute, deficit, stock, opened, exhausted, focus);
            if (tierDone < TierMinutes.Length && minute >= TierMinutes[tierDone])
            {
                tierDone++;
                Reward(stock, tierDone);
            }

            int threat = BaseProjects.Threat(plan.Where(p => boughtAt[p.Id] != null).Select(p => p.Id)) + plan.Where(p => p.Id.StartsWith("outposts", StringComparison.Ordinal) && boughtAt[p.Id] != null).Sum(p => EconomyPlan.OutpostsPerGroup[p.Group - 1]);
            if (threat > 0)
            {
                raidTimer += 60f;
                float interval = RaidPlan.Interval(threat);
                while (raidTimer >= interval)
                {
                    raidTimer -= interval;
                    stock["scrap"] = stock.GetValueOrDefault("scrap") + (RepelledShare * Math.Max(1, RaidPlan.Count(threat, group) / 3));
                }
            }

            foreach (Purchase purchase in available)
            {
                openedAt[purchase.Id] ??= minute;
                if (TryPay(purchase.Cost, stock))
                {
                    boughtAt[purchase.Id] = minute;
                }
                else if (purchase.Cost.Where(c => stock.GetValueOrDefault(c.Key) < c.Value).OrderByDescending(c => c.Value - stock.GetValueOrDefault(c.Key)).FirstOrDefault() is { Key: not null } worst)
                {
                    limit[purchase.Id] = worst.Key;
                }
            }

            if (boughtAt.Values.All(v => v != null))
            {
                minutes = minute + 1;
                break;
            }
        }

        return new EconomyResult
        {
            Purchases = plan.Select(p => new PurchaseResult(p, boughtAt[p.Id], openedAt[p.Id], boughtAt[p.Id] - openedAt[p.Id] > 0f ? limit[p.Id] : null)).ToList(),
            Milestones = EconomyPlan.Milestones.Select(m => new MilestoneResult(m, Latest(m, boughtAt))).ToList(),
            Stock = stock,
            ExhaustedAt = exhausted,
            Minutes = minutes,
        };
    }

    /// <summary>Returns what an item pool of one district gives per search of a looter who wants some items more than others: the score a district has for the looter.</summary>
    private static float Score(DistrictSupply supply, IReadOnlyDictionary<string, float> weights, float? focus)
        => supply.PerSearch.Sum(p => weights.GetValueOrDefault(p.Key) * p.Value) * RouteModel.SearchesPerMinute(supply, focus);

    private static float? Latest(Milestone milestone, Dictionary<string, float?> boughtAt)
    {
        float latest = 0f;
        foreach (string id in milestone.Purchases)
        {
            if (boughtAt[id] is not { } minute)
            {
                return null;
            }

            latest = Math.Max(latest, minute);
        }

        return latest;
    }

    private static Dictionary<string, float> Deficit(List<Purchase> wanted, Dictionary<string, float> stock)
    {
        Dictionary<string, float> need = [];
        foreach (Purchase purchase in wanted)
        {
            foreach ((string item, int count) in purchase.Cost)
            {
                need[item] = need.GetValueOrDefault(item) + count;
            }
        }

        Dictionary<string, float> deficit = need.ToDictionary(n => n.Key, n => Math.Max(0f, n.Value - stock.GetValueOrDefault(n.Key)));
        float planks = deficit.GetValueOrDefault("planks") / 2f;
        float wire = deficit.GetValueOrDefault("wire") / 2f;
        if (planks > 0f || wire > 0f)
        {
            deficit["planks"] = planks;
            deficit["wire"] = wire;
            deficit["scrap"] = deficit.GetValueOrDefault("scrap") + planks + wire;
            deficit["nails"] = deficit.GetValueOrDefault("nails") + planks;
        }

        return deficit;
    }

    /// <summary>Pays a cost from the storage, crafting planks from scrap and nails and wire from scrap when the storage is short of them, as a player does. Returns whether it could pay.</summary>
    public static bool TryPay(IReadOnlyDictionary<string, int> cost, Dictionary<string, float> stock)
    {
        Dictionary<string, float> need = cost.ToDictionary(c => c.Key, c => (float)c.Value);
        float planksShort = Math.Max(0f, need.GetValueOrDefault("planks") - stock.GetValueOrDefault("planks"));
        if (planksShort > 0f)
        {
            float crafts = MathF.Ceiling(planksShort / 2f);
            need["planks"] -= crafts * 2f;
            need["scrap"] = need.GetValueOrDefault("scrap") + (crafts * 2f);
            need["nails"] = need.GetValueOrDefault("nails") + (crafts * 2f);
        }

        float wireShort = Math.Max(0f, need.GetValueOrDefault("wire") - stock.GetValueOrDefault("wire"));
        if (wireShort > 0f)
        {
            float crafts = MathF.Ceiling(wireShort / 2f);
            need["wire"] -= crafts * 2f;
            need["scrap"] = need.GetValueOrDefault("scrap") + (crafts * 2f);
        }

        if (need.Any(n => n.Value > 0f && stock.GetValueOrDefault(n.Key) < n.Value))
        {
            return false;
        }

        foreach ((string item, float count) in need.Where(n => n.Value > 0f))
        {
            stock[item] = stock.GetValueOrDefault(item) - count;
        }

        return true;
    }

    private static void Loot(LootSurvey survey, int group, int minute, Dictionary<string, float> deficit, Dictionary<string, float> stock, Dictionary<District, float> opened, Dictionary<District, float?> exhausted, float? focus)
    {
        List<DistrictSupply> open = survey.Districts.Values.Where(d => RouteModel.GroupOf(d.District) <= group && opened[d.District] < RouteModel.Searchable(d)).ToList();
        Dictionary<string, float> weights = [];
        foreach ((string item, float missing) in deficit)
        {
            float left = open.Sum(d => d.PerSearch.GetValueOrDefault(item) * (RouteModel.Searchable(d) - opened[d.District]));
            weights[item] = missing / (left + 1f);
        }

        float remaining = 1f;
        DistrictSupply? main = null;
        while (remaining > 0.0001f)
        {
            DistrictSupply? best = open.Where(d => opened[d.District] < RouteModel.Searchable(d) - 0.001f).OrderByDescending(d => Score(d, weights, focus)).ThenBy(d => d.District).FirstOrDefault();
            if (best == null)
            {
                break;
            }

            main ??= best;
            float rate = RouteModel.SearchesPerMinute(best, focus);
            float searches = Math.Min(rate * remaining, RouteModel.Searchable(best) - opened[best.District]);
            opened[best.District] += searches;
            remaining -= searches / rate;
            foreach ((string item, float each) in best.PerSearch)
            {
                stock[item] = stock.GetValueOrDefault(item) + (searches * each * (1f - Leakage));
            }

            if (opened[best.District] >= RouteModel.Searchable(best) - 0.001f && exhausted[best.District] == null)
            {
                exhausted[best.District] = minute + 1f - remaining;
            }
        }

        if (main != null && main.EventPerRoll.Count > 0)
        {
            foreach ((string item, float each) in main.EventPerRoll)
            {
                stock[item] = stock.GetValueOrDefault(item) + (EventLootPerMinute * EventRolls * each * (1f - Leakage));
            }
        }
    }

    private static void Reward(Dictionary<string, float> stock, int tier)
    {
        float share = tier >= 7 ? LateTierShare : 1f;
        foreach (Objective objective in Objectives.All.Where(o => o.Tier == tier))
        {
            foreach ((string item, int count) in EconomyPlan.Expand(objective.Reward))
            {
                stock[item] = stock.GetValueOrDefault(item) + (count * share);
            }
        }
    }
}
