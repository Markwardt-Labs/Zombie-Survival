namespace Markwardt.ZombieSurvival;

/// <summary>One thing the base pays for from its storage: a project, a research or the barricades of the outposts of a group.</summary>
/// <param name="Id">A stable id.</param>
/// <param name="Name">The name for reports.</param>
/// <param name="Group">The group of sources that must be connected before it can be bought, from 1.</param>
/// <param name="Cost">The raw items it takes, with crafted parts already broken down into what they are made of.</param>
/// <param name="Needs">The ids of the purchases that must be done before this one can be.</param>
public sealed record Purchase(string Id, string Name, int Group, IReadOnlyDictionary<string, int> Cost, IReadOnlyList<string> Needs);

/// <summary>A point of the campaign with the time a player should reach it by.</summary>
/// <param name="Name">The name for reports.</param>
/// <param name="Purchases">The ids of the purchases that must all be done.</param>
/// <param name="EarliestMinutes">The minutes of play before which finishing is too quick, or zero for no limit.</param>
/// <param name="LatestMinutes">The minutes of play after which finishing is too slow.</param>
public sealed record Milestone(string Name, IReadOnlyList<string> Purchases, float EarliestMinutes, float LatestMinutes);

/// <summary>What the campaign asks the economy to pay for, in the order a player buys it, and when it should be done.</summary>
public static class EconomyPlan
{
    /// <summary>The minute of play at which each group of sources is connected, from group 1. The next group's district opens then. These are assumptions about clearing the source buildings, their guardians and the outposts, not results of the loot model.</summary>
    public static readonly float[] ConnectedAt = [45f, 95f, 165f, 255f, 540f];

    /// <summary>The outposts a player claims on the way to each group, from group 1, and so the barricades that are paid for.</summary>
    public static readonly int[] OutpostsPerGroup = [1, 2, 2, 2, 2];

    private static readonly string[] groupOne = [BaseProjects.Kitchen, BaseProjects.Garden, BaseProjects.FuelStore, BaseProjects.Windows, BaseProjects.Palisade, BaseProjects.WatchPost, BaseProjects.VehicleBay];

    private static readonly string[] craftedOnly = ["generatorpart", "turretkit", "railoil"];

    private static IReadOnlyList<Purchase>? purchases;

    /// <summary>Gets everything the base buys, in the order a player buys it.</summary>
    public static IReadOnlyList<Purchase> Purchases => purchases ??= Build();

    /// <summary>Gets the points of the campaign and when they should be reached.</summary>
    public static IReadOnlyList<Milestone> Milestones { get; } =
    [
        new("Group 1 connected and the first three projects", [BaseProjects.Kitchen, BaseProjects.Garden, BaseProjects.FuelStore], 45f, 75f),
        new("Every group 1 project", [.. groupOne], 0f, 105f),
        new("Group 2 projects", GroupIds(2), 0f, 150f),
        new("Group 3 projects", GroupIds(3), 0f, 240f),
        new("Group 4 projects and research", GroupIds(4), 0f, 360f),
        new("The three beacon parts", [BaseProjects.BeaconTower, BaseProjects.SirenArray, BaseProjects.BeaconLink], 540f, 720f),
    ];

    /// <summary>Returns the group a project can first be bought in: the group of its source, later when it needs a specialist (found once communications are connected) or another project.</summary>
    public static int GroupOf(BaseProject project)
    {
        int group = SourceCatalog.Of(project.Requires).Group;
        if (project.NeedsSpecialist != null)
        {
            group = Math.Max(group, SourceCatalog.Of(SourceKind.Communications).Group);
        }

        foreach (string? needed in new[] { project.NeedsProject, project.AlsoNeedsProject })
        {
            if (needed != null && BaseProjects.Find(needed) is { } other)
            {
                group = Math.Max(group, GroupOf(other));
            }
        }

        return group;
    }

    /// <summary>Returns a cost with every part that can only be crafted replaced by what it is crafted from.</summary>
    public static Dictionary<string, int> Expand(IReadOnlyDictionary<string, int> cost)
    {
        Dictionary<string, int> raw = [];
        foreach ((string item, int count) in cost)
        {
            Add(raw, item, count);
        }

        return raw;
    }

    /// <summary>Returns the ids of the purchases of a group, in the buying order.</summary>
    public static IReadOnlyList<string> GroupIds(int group)
        => Build().Where(p => p.Group == group && !p.Id.StartsWith("outpost", StringComparison.Ordinal)).Select(p => p.Id).ToList();

    /// <summary>Returns the total of an item over every purchase.</summary>
    public static int Demand(string item)
        => Purchases.Sum(p => p.Cost.GetValueOrDefault(item));

    private static void Add(Dictionary<string, int> raw, string item, int count)
    {
        if (Array.IndexOf(craftedOnly, item) < 0)
        {
            raw[item] = raw.GetValueOrDefault(item) + count;
            return;
        }

        Recipe recipe = Recipes.Find(item)!;
        int crafts = (int)MathF.Ceiling(count / (float)recipe.Count);
        foreach ((string input, int each) in recipe.Inputs)
        {
            Add(raw, input, each * crafts);
        }
    }

    private static List<Purchase> Build()
    {
        List<Purchase> list = [];
        List<BaseProject> projects = [.. BaseProjects.All];
        foreach (int group in Enumerable.Range(1, SourceCatalog.GroupCount))
        {
            if (group > 1)
            {
                Dictionary<string, int> barricade = new() { ["planks"] = RoutePlan.ClaimPlanks, ["nails"] = RoutePlan.ClaimNails, ["scrap"] = RoutePlan.ClaimFill };
                int outposts = OutpostsPerGroup[group - 1];
                list.Add(new Purchase($"outposts{group}", $"Outposts for group {group}", group, barricade.ToDictionary(p => p.Key, p => p.Value * outposts), []));
            }

            IEnumerable<BaseProject> inGroup = projects.Where(p => !p.Optional && GroupOf(p) == group);
            IEnumerable<BaseProject> ordered = group == 1 ? inGroup.OrderBy(p => Array.IndexOf(groupOne, p.Id)) : inGroup;
            foreach (BaseProject project in ordered)
            {
                list.Add(new Purchase(project.Id, project.Name, group, Expand(project.Cost), new[] { project.NeedsProject, project.AlsoNeedsProject }.OfType<string>().ToList()));
            }

            if (group == SourceCatalog.Of(SourceKind.Labs).Group)
            {
                foreach (ZombiePowerDef power in ZombiePowers.All)
                {
                    list.Add(new Purchase($"research{power.Power}", $"Research {power.Name}", group, Expand(power.Cost), [BaseProjects.Laboratory]));
                }
            }
        }

        return list;
    }
}
