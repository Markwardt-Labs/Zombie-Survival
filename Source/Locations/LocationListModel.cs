namespace Markwardt.ZombieSurvival;

/// <summary>One titled group of rows of the Locations list.</summary>
/// <param name="Title">The heading of the group.</param>
/// <param name="Rows">The locations in it, in the order they are listed.</param>
public sealed record LocationSection(string Title, IReadOnlyList<LocationInfo> Rows);

/// <summary>Pure rules of the Locations list: which locations can be archived, how the known ones split into the active sections and the archive, in what order they are listed and where the selection moves with the arrow keys.</summary>
public static class LocationListModel
{
    /// <summary>The title of the group of the base, the outposts and the stations.</summary>
    public static readonly string PostsTitle = "Base and outposts";

    /// <summary>The stand-in id of the heading of the archive in <see cref="KeyOrder"/>, so the arrow keys can reach it and open it. No location has it.</summary>
    public static readonly LocationId HeaderId = new(LocationKind.Node, int.MinValue);

    /// <summary>Returns whether a location can be archived: only the ones that have to be found. The base, outposts and stations come and go with the campaign, so they stay in the list.</summary>
    public static bool CanArchive(LocationId id)
        => id.Kind is LocationKind.Source or LocationKind.Specialist or LocationKind.Place or LocationKind.Survivor;

    /// <summary>Returns the heading of the archive: "Archived (3)".</summary>
    public static string ArchiveTitle(int count)
        => $"Archived ({count})";

    /// <summary>Returns the heading of the group a kind of location is listed under.</summary>
    public static string SectionTitle(LocationKind kind)
        => kind switch
        {
            LocationKind.Source => "Sources",
            LocationKind.Specialist => "Specialists",
            LocationKind.Place => "Places",
            LocationKind.Survivor => "Survivors in hiding",
            _ => PostsTitle,
        };

    /// <summary>Returns the active sections: every known location that is not archived, grouped by kind in the order of the list (sources by their source group), with no empty group.</summary>
    public static IReadOnlyList<LocationSection> Sections(IEnumerable<LocationInfo> known, Func<LocationId, bool> archived)
        => Group(known.Where(i => !archived(i.Id)));

    /// <summary>Returns the archived locations in the order of the list.</summary>
    public static IReadOnlyList<LocationInfo> Archived(IEnumerable<LocationInfo> known, Func<LocationId, bool> archived)
        => Group(known.Where(i => archived(i.Id))).SelectMany(s => s.Rows).ToList();

    /// <summary>Returns the ids the arrow keys walk through, top to bottom: the active rows, the heading of the archive (<see cref="HeaderId"/>) when there is an archive, then the archived rows when it is open.</summary>
    public static IReadOnlyList<LocationId> KeyOrder(IReadOnlyList<LocationSection> sections, IReadOnlyList<LocationInfo> archived, bool archiveOpen)
    {
        List<LocationId> order = sections.SelectMany(s => s.Rows).Select(i => i.Id).ToList();
        if (archived.Count > 0)
        {
            order.Add(HeaderId);
            if (archiveOpen)
            {
                order.AddRange(archived.Select(i => i.Id));
            }
        }

        return order;
    }

    /// <summary>Returns the row a number of steps from the selected one, stopping at both ends. With nothing selected, or a selection that is gone, it gives the first row going down and the last going up; an empty list gives null.</summary>
    public static LocationId? Neighbour(IReadOnlyList<LocationId> order, LocationId? selected, int step)
    {
        if (order.Count == 0)
        {
            return null;
        }

        int index = selected is { } id ? order.ToList().IndexOf(id) : -1;
        if (index < 0)
        {
            return step >= 0 ? order[0] : order[^1];
        }

        return order[Math.Clamp(index + step, 0, order.Count - 1)];
    }

    /// <summary>Returns the row the selection moves to when its row leaves the list (it was archived or restored): the next row, or the one before when it was last, or null when none is left.</summary>
    public static LocationId? AfterRemoval(IReadOnlyList<LocationId> before, IReadOnlyList<LocationId> after, LocationId removed)
    {
        int index = before.ToList().IndexOf(removed);
        if (index < 0 || after.Count == 0)
        {
            return after.Count == 0 ? null : after[0];
        }

        HashSet<LocationId> left = after.ToHashSet();
        return before.Skip(index + 1).Concat(before.Take(index).Reverse()).Cast<LocationId?>().FirstOrDefault(i => left.Contains(i!.Value));
    }

    private static List<LocationSection> Group(IEnumerable<LocationInfo> rows)
    {
        List<LocationSection> sections = [];
        foreach (IGrouping<string, LocationInfo> group in rows.Select((info, order) => (info, order)).OrderBy(r => Rank(r.info.Id.Kind)).ThenBy(r => r.info.Id.Kind == LocationKind.Source ? r.info.Group : 0).ThenBy(r => r.order).Select(r => r.info).GroupBy(i => SectionTitle(i.Id.Kind)))
        {
            sections.Add(new LocationSection(group.Key, group.ToList()));
        }

        return sections;
    }

    private static int Rank(LocationKind kind)
        => kind switch
        {
            LocationKind.Source => 0,
            LocationKind.Specialist => 1,
            LocationKind.Place => 2,
            LocationKind.Survivor => 3,
            _ => 4,
        };
}
