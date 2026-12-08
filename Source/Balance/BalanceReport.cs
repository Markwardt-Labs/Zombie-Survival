namespace Markwardt.ZombieSurvival;

/// <summary>Writes the whole balance audit as plain text: supply, route income, the pacing of the campaign, shortages, food, raids and the final raid. The same survey always gives the same text.</summary>
public static class BalanceReport
{
    /// <summary>The city seeds of the default survey.</summary>
    public static readonly int[] Seeds = [12345, 7, 99];

    /// <summary>The searches rolled over all container kinds of the default survey.</summary>
    public static readonly int Rolls = 14000;

    private static readonly string[] keyItems = ["planks", "scrap", "nails", "wire", "fuel", "fittings", "gears", "springs", "sheet", "bricks", "electronics", "chemicals", "battery", "cloth"];

    private static readonly System.Globalization.CultureInfo culture = System.Globalization.CultureInfo.InvariantCulture;

    private static LootSurvey? shared;

    /// <summary>Gets the survey of the default seeds, built once and shared.</summary>
    public static LootSurvey Survey => shared ??= LootSurvey.Build(Seeds, Rolls);

    /// <summary>Builds the report for a survey.</summary>
    public static string Build(LootSurvey survey)
    {
        System.Text.StringBuilder text = new();
        text.AppendLine($"BALANCE REPORT ({survey.Cities} sample cities)");
        Supply(text, survey);
        Income(text, survey);
        Pacing(text, survey);
        Coverage(text, survey);
        Upkeep(text, survey);
        Raids(text);
        return text.ToString();
    }

    private static void Supply(System.Text.StringBuilder text, LootSurvey survey)
    {
        text.AppendLine();
        text.AppendLine("SUPPLY PER DISTRICT (one city): containers (street ones), buildings, containers per building and per street, items per search, notes per search");
        foreach (DistrictSupply d in survey.Districts.Values.OrderBy(d => d.District))
        {
            text.AppendLine(F($"{d.District,-10} containers {d.Containers:0} ({d.StreetContainers:0} street)  buildings {d.Buildings:0}  per building {d.ContainersPerBuilding:0.0}  per street {d.ContainersPerStreet:0}  items/search {d.ItemsPerSearch:0.00}  notes/search {d.NotesPerSearch:0.00}"));
        }

        text.AppendLine("Expected items in the containers of the whole district a looter opens (80 percent of them):");
        text.AppendLine("item          " + string.Join(" ", survey.Districts.Values.OrderBy(d => d.District).Select(d => d.District.ToString()[..4].PadLeft(6))));
        foreach (string item in keyItems)
        {
            text.AppendLine(F($"{item,-13} ") + string.Join(" ", survey.Districts.Values.OrderBy(d => d.District).Select(d => (d.Total.GetValueOrDefault(item) * RouteModel.Thoroughness).ToString("0.0", culture).PadLeft(6))));
        }
    }

    private static void Income(System.Text.StringBuilder text, LootSurvey survey)
    {
        text.AppendLine();
        text.AppendLine(F($"ROUTE MODEL: search {RouteModel.SearchSeconds:0.00} s, walk {RouteModel.WalkPixelsPerSecond:0} px/s, door {RouteModel.DoorSeconds:0} s twice per building, {RouteModel.SecondsPerZombie:0.0} s per zombie, focus {RouteModel.Focus:0.00}, thoroughness {RouteModel.Thoroughness:0.00}"));
        text.AppendLine("INCOME PER MINUTE OF PLAY: seconds per search, searches per minute, minutes to open every container a looter opens, then items per minute of the key materials");
        foreach (DistrictSupply d in survey.Districts.Values.OrderBy(d => d.District))
        {
            string items = string.Join(" ", new[] { "planks", "scrap", "nails", "wire", "gears", "sheet", "bricks", "electronics", "fittings" }.Select(i => F($"{i}={RouteModel.IncomePerMinute(d, i):0.00}")));
            text.AppendLine(F($"{d.District,-10} {RouteModel.SecondsPerSearch(d):0.0} s  {RouteModel.SearchesPerMinute(d):0.00}/min  empties in {RouteModel.MinutesToExhaust(d):0} min  {items}"));
        }
    }

    private static void Pacing(System.Text.StringBuilder text, LootSurvey survey)
    {
        text.AppendLine();
        text.AppendLine("COST OF EACH GROUP: projects, research and outpost barricades, with crafted parts broken down into what they are made of");
        foreach (int group in Enumerable.Range(1, SourceCatalog.GroupCount))
        {
            Dictionary<string, int> total = [];
            foreach (Purchase purchase in EconomyPlan.Purchases.Where(p => p.Group == group))
            {
                foreach ((string item, int count) in purchase.Cost)
                {
                    total[item] = total.GetValueOrDefault(item) + count;
                }
            }

            text.AppendLine(F($"  Group {group}: {total.Values.Sum()} items  ") + string.Join(", ", total.OrderByDescending(t => t.Value).ThenBy(t => t.Key, StringComparer.Ordinal).Take(7).Select(t => $"{t.Key} {t.Value}")));
        }

        text.AppendLine();
        text.AppendLine($"PACING: groups connected at minutes {string.Join(", ", EconomyPlan.ConnectedAt.Select(m => m.ToString("0", culture)))} (assumed), leakage {EconomyModel.Leakage:0.00}, supply crates {EconomyModel.EventLootPerMinute:0.00} per minute");
        foreach (float focus in new[] { 0.3f, RouteModel.Focus, 0.5f })
        {
            EconomyResult result = EconomyModel.Run(survey, focus);
            text.AppendLine(F($"Focus {focus:0.00}:"));
            foreach (MilestoneResult m in result.Milestones)
            {
                string at = m.Minute is { } minute ? minute.ToString("0", culture) : "never";
                string verdict = m.OnTime ? (m.TooQuick ? "too quick" : "on time") : "late";
                text.AppendLine(F($"  {m.Milestone.Name,-48} minute {at,5}  target {m.Milestone.EarliestMinutes:0} to {m.Milestone.LatestMinutes:0}  {verdict}"));
            }
        }

        EconomyResult typical = EconomyModel.Run(survey);
        text.AppendLine(F($"Purchases at focus {RouteModel.Focus:0.00} (opened, paid, held back by):"));
        foreach (PurchaseResult p in typical.Purchases)
        {
            string at = p.Minute is { } minute ? minute.ToString("0", culture) : "never";
            string held = p.Limit == null ? string.Empty : $"  held by {p.Limit}";
            text.AppendLine(F($"  {p.Purchase.Name,-30} group {p.Purchase.Group}  {p.Open:0} -> {at}{held}"));
        }

        text.AppendLine("Minute at which each district is emptied: " + string.Join(", ", typical.ExhaustedAt.OrderBy(e => e.Key).Select(e => $"{e.Key} {(e.Value is { } v ? v.ToString("0", culture) : "not in the game")}")));
    }

    private static void Coverage(System.Text.StringBuilder text, LootSurvey survey)
    {
        text.AppendLine();
        text.AppendLine($"COVERAGE: what the campaign asks of each item against what the world holds (load is need over supply after {EconomyModel.Leakage:0.00} leakage, limit {SupplyCheck.MaxLoad:0.00})");
        foreach (ItemCoverage c in SupplyCheck.Coverage(survey).Take(16))
        {
            text.AppendLine(F($"  {c.Item,-13} asked {c.Demand,4}  containers {c.Containers,6:0.0}  crates {c.Events,6:0.0}  crafted {c.Crafted,4:0}  load {c.Load:0.00}"));
        }

        text.AppendLine("Never obtainable: " + Listed(SupplyCheck.NeverObtainable(survey)));
        text.AppendLine("Over three dedicated hours of searching and nothing else gives it: " + Listed(SupplyCheck.TooRare(survey).Select(r => $"{r.Item} ({r.Minutes:0} min)")));
        text.AppendLine("Hardest asked-for items by dedicated minutes: " + string.Join(", ", SupplyCheck.Hardest(survey).Where(r => !float.IsPositiveInfinity(r.Minutes)).Take(6).Select(r => F($"{r.Item} x{r.Count} {r.Minutes:0} min"))));
        text.AppendLine("Loot that no project, recipe, research or outpost uses: " + Listed(SupplyCheck.Unused(survey)));
    }

    private static void Upkeep(System.Text.StringBuilder text, LootSurvey survey)
    {
        text.AppendLine();
        float loot = UpkeepModel.LootFoodPerMinute(survey, 0.25f);
        text.AppendLine(F($"UPKEEP: one food item per two survivors every {SurvivorRoster.MealInterval:0} s, a farmer brings {1f:0} bean per {SurvivorRoster.FarmInterval:0} s (double with a matching trade), garden {SurvivorRoster.GardenBeans:0.0} per harvest, loot food at a quarter of the search time {loot:0.00} per minute"));
        foreach ((int regular, int specialists) in new[] { (5, 0), (8, 0), (11, 4) })
        {
            int members = regular + specialists;
            int third = (int)MathF.Ceiling(regular / 3f);
            UpkeepOutcome farmed = UpkeepModel.SimulateWorst(regular, specialists, third, true, 0f, 360f);
            UpkeepOutcome unfarmed = UpkeepModel.SimulateWorst(regular, specialists, 0, true, loot, 360f);
            text.AppendLine(F($"  Roster {members}: eats {UpkeepModel.UpkeepPerMinute(members):0.00} per minute, needs {UpkeepModel.FarmersNeeded(members, true)} farmers with the garden ({UpkeepModel.FarmersNeeded(members, false)} without). With a third farming ({third}): left {farmed.Left}, stash after six hours {farmed.Stash:0}. With no farmer and loot food: left {unfarmed.Left}, first hunger at minute {(unfarmed.FirstMissedMinute is { } m ? m.ToString("0", culture) : "never")}"));
        }
    }

    private static void Raids(System.Text.StringBuilder text)
    {
        text.AppendLine();
        text.AppendLine("RAIDS: reasonable build (guards on half the survivors, half the projects) against a bare build, raiders left alive when the raid ends");
        foreach (int group in Enumerable.Range(1, SourceCatalog.GroupCount))
        {
            foreach (BaseBuild build in new[] { RaidModel.Reasonable(group), RaidModel.Bare(group) })
            {
                RaidOutcome away = RaidModel.Raid(build, false);
                RaidOutcome here = RaidModel.Raid(build, true);
                text.AppendLine(F($"  {build.Name,-22} survivors {build.Survivors,2} guards {build.Guards,2} defense {build.Defense,2} threat {build.Threat,2}: {away.Total} raiders, left {away.Left} with nobody there, {here.Left} with players there"));
            }
        }

        text.AppendLine("RAID TYPES: the reasonable build against each type, spare seconds of the 100 s raid with nobody there (players there in brackets), minus one when it does not hold");
        foreach (RaidType type in RaidTypeRules.Special)
        {
            IEnumerable<string> cells = Enumerable.Range(1, SourceCatalog.GroupCount).Where(g => RaidTypeRules.Eligible(type, g, RaidTypeRules.NightStart, true)).Select(g => F($"g{g} {RaidModel.Spare(RaidModel.Reasonable(g), false, type):0} ({RaidModel.Spare(RaidModel.Reasonable(g), true, type):0})"));
            text.AppendLine(F($"  {type,-14} load {RaidTypeRules.Load(type):0.00}: {string.Join(", ", cells)}"));
        }

        text.AppendLine("FINAL RAID: waves of the whole city against the defense of sources, outposts, guards and projects");
        foreach (BaseBuild build in new[] { RaidModel.Full(), RaidModel.BareBeacon() })
        {
            RaidOutcome away = RaidModel.FinalRaid(build, false);
            RaidOutcome here = RaidModel.FinalRaid(build, true);
            text.AppendLine(F($"  {build.Name,-26} defense {build.FinalDefense,2}: {away.Total} zombies, {(away.Held ? $"won at {away.Seconds:0} s" : $"lost with {away.Left} left")} with nobody there, {(here.Held ? $"won at {here.Seconds:0} s" : $"lost with {here.Left} left")} with players there (limit {BeaconPlan.TimeLimit:0} s)"));
        }
    }

    private static string Listed(IEnumerable<string> items)
    {
        List<string> list = items.ToList();
        return list.Count == 0 ? "none" : string.Join(", ", list);
    }

    private static string F(FormattableString text)
        => text.ToString(culture);
}
