namespace Markwardt.ZombieSurvival;

/// <summary>What the whole campaign asks of one item and what the world holds of it.</summary>
/// <param name="Item">The item id.</param>
/// <param name="Demand">The count every purchase asks for.</param>
/// <param name="Containers">The count a looter finds in the containers of the whole city, opening only the share they do.</param>
/// <param name="Events">The count of the supply crates and caches found over the sampled game.</param>
/// <param name="Objectives">The count the objectives pay.</param>
/// <param name="Crafted">The part of the demand a player makes at the base from scrap and nails instead, for planks and wire.</param>
/// <param name="Extra">The demand added by crafting planks and wire, for scrap and nails.</param>
public sealed record ItemCoverage(string Item, int Demand, float Containers, float Events, float Objectives, float Crafted, float Extra)
{
    /// <summary>Gets the count that has to be found as it is, after crafting.</summary>
    public float Needed => Demand - Crafted + Extra;

    /// <summary>Gets everything of the item the world gives.</summary>
    public float Supply => Containers + Events + Objectives;

    /// <summary>Gets the demand as a share of what the containers alone hold, with nothing left for other uses.</summary>
    public float ContainerLoad => Containers <= 0f ? float.PositiveInfinity : Needed / Containers;

    /// <summary>Gets the demand as a share of everything the world gives after the share that goes into other uses.</summary>
    public float Load => Supply <= 0f ? float.PositiveInfinity : Needed / (Supply * (1f - EconomyModel.Leakage));
}

/// <summary>Checks that every item the campaign asks for exists in the world in a quantity a player can reach, and finds loot nothing uses.</summary>
public static class SupplyCheck
{
    /// <summary>The minutes of play whose supply crates are counted.</summary>
    public static readonly int Minutes = 720;

    /// <summary>The items that only guns use up.</summary>
    public static readonly string[] Ammunition = ["ammo_9mm", "ammo_rifle", "ammo_shell", "bolt"];

    /// <summary>The highest load an item may have for the campaign to be reachable without hunting for every last one.</summary>
    public static readonly float MaxLoad = 0.85f;

    /// <summary>Returns how much of every demanded item the world gives, the most loaded first.</summary>
    public static IReadOnlyList<ItemCoverage> Coverage(LootSurvey survey)
    {
        List<DistrictSupply> districts = survey.Districts.Values.ToList();
        float searchable = districts.Sum(RouteModel.Searchable);
        Dictionary<string, float> objectives = [];
        foreach (Objective objective in Objectives.All)
        {
            float share = objective.Tier >= 7 ? EconomyModel.LateTierShare : 1f;
            foreach ((string item, int count) in EconomyPlan.Expand(objective.Reward))
            {
                objectives[item] = objectives.GetValueOrDefault(item) + (count * share);
            }
        }

        Dictionary<string, float> containers = [];
        Dictionary<string, float> events = [];
        List<string> items = EconomyPlan.Purchases.SelectMany(p => p.Cost.Keys).Concat(["planks", "wire", "scrap", "nails"]).Distinct().ToList();
        foreach (string item in items)
        {
            containers[item] = survey.CityTotal(item) * RouteModel.Thoroughness;
            float mean = districts.Sum(d => d.EventPerRoll.GetValueOrDefault(item) * RouteModel.Searchable(d)) / Math.Max(1f, searchable);
            events[item] = mean * EconomyModel.EventRolls * EconomyModel.EventLootPerMinute * Minutes;
        }

        float Usable(string item)
            => (containers[item] + events[item] + objectives.GetValueOrDefault(item)) * (1f - EconomyModel.Leakage);

        float planksCrafted = Math.Max(0f, EconomyPlan.Demand("planks") - Usable("planks"));
        float wireCrafted = Math.Max(0f, EconomyPlan.Demand("wire") - Usable("wire"));
        List<ItemCoverage> rows = [];
        foreach (string item in items.Where(i => EconomyPlan.Demand(i) > 0))
        {
            float crafted = item == "planks" ? planksCrafted : item == "wire" ? wireCrafted : 0f;
            float extra = item switch { "scrap" => planksCrafted + wireCrafted, "nails" => planksCrafted, _ => 0f };
            rows.Add(new ItemCoverage(item, EconomyPlan.Demand(item), containers[item], events[item], objectives.GetValueOrDefault(item), crafted, extra));
        }

        return rows.OrderByDescending(r => r.Load).ThenBy(r => r.Item, StringComparer.Ordinal).ToList();
    }

    /// <summary>Returns the items some purchase asks for that nothing in the world gives.</summary>
    public static IReadOnlyList<string> Unobtainable(LootSurvey survey)
        => Coverage(survey).Where(c => c.Supply <= 0f).Select(c => c.Item).ToList();

    /// <summary>Returns the items that are in the loot and are materials, but that no project, recipe, research or outpost uses. They are only worth something in barter.</summary>
    public static IReadOnlyList<string> Unused(LootSurvey survey)
    {
        HashSet<string> used = [];
        foreach (BaseProject project in BaseProjects.All)
        {
            used.UnionWith(project.Cost.Keys);
        }

        foreach (Recipe recipe in Recipes.All)
        {
            used.UnionWith(recipe.Inputs.Keys);
        }

        foreach (ZombiePowerDef power in ZombiePowers.All)
        {
            used.UnionWith(power.Cost.Keys);
        }

        used.UnionWith(["planks", "nails", "scrap", "sandbags"]);
        used.UnionWith(Ammunition);
        IEnumerable<string> looted = survey.LootedItems.Concat(Enum.GetValues<District>().SelectMany(d => survey.Districts.TryGetValue(d, out DistrictSupply? s) ? s.EventPerRoll.Keys : []));
        return looted.Distinct().Where(i => !NoteCatalog.IsNote(i) && ItemCatalog.Get(i).Kind == ItemKind.Material && !used.Contains(i)).Order(StringComparer.Ordinal).ToList();
    }

    /// <summary>The dedicated minutes of searching above which an item is too hard to find for what asks for it.</summary>
    public static readonly float MaxDedicatedMinutes = 180f;

    /// <summary>Returns how many of an item a player brings in per minute of nothing but searching the best district for it, containers and supply crates together.</summary>
    public static float BestIncome(LootSurvey survey, string item)
        => survey.Districts.Values.Select(d => RouteModel.IncomePerMinute(d, item, 1f) + (EconomyModel.EventLootPerMinute * EconomyModel.EventRolls * d.EventPerRoll.GetValueOrDefault(item))).DefaultIfEmpty(0f).Max();

    /// <summary>Returns whether an item can be had some way other than looting: crafted at the base, foraged, paid by an objective or given by a trader.</summary>
    public static bool HasOtherSource(string item)
        => Recipes.All.Any(r => r.Output == item)
            || ForageRules.IsForaged(item)
            || Objectives.All.Any(o => o.Reward.ContainsKey(item))
            || Enum.GetValues<District>().Any(d => TradePlan.GivePool(d).Contains(item) || TradePlan.SpecialPool(d).Any(s => s.Item == item));

    /// <summary>Returns, for everything a purchase or a recipe asks for, the item, the count asked for at once, the dedicated minutes the best district would take to turn it up (infinite when nothing does) and whether another source exists, the hardest first.</summary>
    public static IReadOnlyList<(string Item, int Count, float Minutes, bool Other)> Hardest(LootSurvey survey)
    {
        Dictionary<string, int> asked = [];
        foreach (Purchase purchase in EconomyPlan.Purchases)
        {
            foreach ((string item, int count) in purchase.Cost)
            {
                asked[item] = Math.Max(asked.GetValueOrDefault(item), count);
            }
        }

        foreach (Recipe recipe in Recipes.All)
        {
            foreach ((string item, int count) in recipe.Inputs)
            {
                asked[item] = Math.Max(asked.GetValueOrDefault(item), count);
            }
        }

        List<(string, int, float, bool)> rows = [];
        foreach ((string item, int count) in asked)
        {
            float income = BestIncome(survey, item);
            rows.Add((item, count, income <= 0f ? float.PositiveInfinity : count / income, HasOtherSource(item)));
        }

        return rows.OrderByDescending(r => r.Item3).ThenBy(r => r.Item1, StringComparer.Ordinal).ToList();
    }

    /// <summary>Returns the items asked for that nothing gives: not found in any container or crate, not crafted, not paid and not traded.</summary>
    public static IReadOnlyList<string> NeverObtainable(LootSurvey survey)
        => Hardest(survey).Where(r => float.IsPositiveInfinity(r.Minutes) && !r.Other).Select(r => r.Item).ToList();

    /// <summary>Returns the items asked for that only a very long search turns up, over the dedicated minutes allowed, and that nothing else gives.</summary>
    public static IReadOnlyList<(string Item, float Minutes)> TooRare(LootSurvey survey)
        => Hardest(survey).Where(r => !float.IsPositiveInfinity(r.Minutes) && r.Minutes > MaxDedicatedMinutes && !r.Other).Select(r => (r.Item, r.Minutes)).ToList();
}
