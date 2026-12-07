namespace Markwardt.ZombieSurvival;

public sealed partial class CampaignState
{
    /// <summary>The first id of an outpost node that is not a building. Buildings have lower ids.</summary>
    public static readonly int NodeBase = 50000;

    private readonly HashSet<int> blocked = [];

    /// <summary>Gets or sets how many outpost nodes the city has, so that saved ids that do not exist are ignored.</summary>
    public int NodeCount { get; set; }

    /// <summary>Gets the outposts whose link to the base is blocked: the network skips them until a player clears the way.</summary>
    public IReadOnlySet<int> Blocked => blocked;

    /// <summary>Returns whether an outpost id is a node (a station, the checkpoint or a junction) rather than a building.</summary>
    public static bool IsRouteNode(int id)
        => id >= NodeBase;

    /// <summary>Blocks the way to an outpost. Returns false when it is no outpost or already blocked.</summary>
    public bool Block(int outpost)
        => outposts.Contains(outpost) && blocked.Add(outpost);

    /// <summary>Clears the blockage at an outpost. Returns false when it was not blocked.</summary>
    public bool Unblock(int outpost)
        => blocked.Remove(outpost);

    /// <summary>Returns the links of the routes, each outpost hanging on the node nearer the base that reached it first. The network only has manned outposts that are not blocked; with all set every claimed outpost is included, so a survey can rate the ones that are cut off too.</summary>
    public List<RouteLink> Links(bool all = false)
    {
        List<RouteLink> links = [];
        if (Base < 0)
        {
            return links;
        }

        HashSet<int> reached = [Base];
        Queue<int> open = new();
        open.Enqueue(Base);
        List<int> candidates = outposts.Order().ToList();
        while (open.Count > 0)
        {
            int from = open.Dequeue();
            foreach (int next in candidates)
            {
                if (!reached.Contains(next) && (all || (!blocked.Contains(next) && IsManned(next))) && Linked(from, next))
                {
                    reached.Add(next);
                    open.Enqueue(next);
                    links.Add(new RouteLink(from, next));
                }
            }
        }

        return links;
    }

    /// <summary>Returns the chain from the base to the outpost farthest along the network (the most links), the base first. It is empty without a base and only the base when no outpost is linked.</summary>
    public List<int> LongestRoute()
    {
        List<RouteLink> links = Links();
        if (Base < 0)
        {
            return [];
        }

        Dictionary<int, int> parent = links.ToDictionary(l => l.To, l => l.From);
        int best = Base;
        int bestDepth = 0;
        foreach (RouteLink link in links)
        {
            int depth = 0;
            for (int at = link.To; at != Base; at = parent[at])
            {
                depth++;
            }

            if (depth > bestDepth)
            {
                best = link.To;
                bestDepth = depth;
            }
        }

        List<int> route = [best];
        while (route[0] != Base)
        {
            route.Insert(0, parent[route[0]]);
        }

        return route;
    }

    private bool ValidId(int id, int buildingCount)
        => id >= 0 && (id < buildingCount || (id >= NodeBase && id - NodeBase < NodeCount));
}
