namespace Markwardt.ZombieSurvival;

/// <summary>The shared campaign: where the sources are, the one base, the claimed outposts and which sources are connected to the network.</summary>
public sealed class CampaignState
{
    /// <summary>The farthest a base can reach to another base or outpost, or to a source.</summary>
    public static readonly float BaseRange = 1700f;

    /// <summary>The farthest an outpost can reach.</summary>
    public static readonly float OutpostRange = 1150f;

    /// <summary>The distance between two stacked streets, for working out distances between buildings on different streets.</summary>
    public static readonly float StreetGap = 500f;

    private readonly IReadOnlyDictionary<SourceKind, int> sites;

    private readonly Func<int, Vector2> position;

    private readonly HashSet<int> outposts = [];

    private readonly HashSet<string> projects = [];

    private readonly HashSet<string> done = [];

    private Dictionary<ObjectiveStat, int> stats = [];

    /// <summary>Creates the state for a city: the building of every placed source and a way to find where a building is.</summary>
    public CampaignState(IReadOnlyDictionary<SourceKind, int> sites, Func<int, Vector2> position)
    {
        this.sites = sites;
        this.position = position;
    }

    /// <summary>Gets the building of the base, or minus one.</summary>
    public int Base { get; private set; } = -1;

    public IReadOnlyCollection<int> Outposts => outposts;

    /// <summary>Gets the ids of the projects built at the base. They stay with the player when the base is moved.</summary>
    public IReadOnlyCollection<string> Projects => projects;

    /// <summary>Gets the ids of the objectives finished.</summary>
    public IReadOnlySet<string> Done => done;

    /// <summary>Gets the zombies put down so far, counted by the host.</summary>
    public int Kills { get; set; }

    /// <summary>Gets the things made at the base so far.</summary>
    public int Crafted { get; set; }

    /// <summary>Gets the counters as the host last worked them out.</summary>
    public IReadOnlyDictionary<ObjectiveStat, int> Stats => stats;

    /// <summary>Replaces the counters.</summary>
    public void SetStats(Dictionary<ObjectiveStat, int> value)
        => stats = value;

    /// <summary>Marks an objective finished; returns false if it was already.</summary>
    public bool Finish(string id)
        => Objectives.All.Any(o => o.Id == id) && done.Add(id);

    /// <summary>Returns whether a project is built.</summary>
    public bool HasProject(string id)
        => projects.Contains(id);

    /// <summary>Returns why a project cannot be built now, or null when it can: not known, source not connected, already built or not paid for.</summary>
    public string? ProjectBlocker(BaseProject project, IReadOnlyDictionary<string, int> storage)
    {
        if (projects.Contains(project.Id))
        {
            return "Already built";
        }

        if (Base < 0)
        {
            return "Pick a base first";
        }

        if (!IsConnected(project.Requires))
        {
            return $"Connect the {SourceCatalog.Of(project.Requires).Name} source first";
        }

        return project.Cost.All(c => storage.GetValueOrDefault(c.Key) >= c.Value) ? null : "Not enough in the storage";
    }

    /// <summary>Marks a project built.</summary>
    public bool AddProject(string id)
        => BaseProjects.Find(id) != null && projects.Add(id);

    /// <summary>Returns the raid strength rating of the base: its threat, which grows with every project and outpost.</summary>
    public int Threat()
        => BaseProjects.Threat(projects) + outposts.Count;

    /// <summary>Returns the defense rating from projects.</summary>
    public int Defense()
        => BaseProjects.Defense(projects);

    public IReadOnlyDictionary<SourceKind, int> Sites => sites;

    /// <summary>Returns the point of a building on the city-wide plane, where streets are stacked with the first at the top.</summary>
    public static Vector2 Plane(int street, float x)
        => new(x, street * StreetGap);

    /// <summary>Returns the source held by a building, if any.</summary>
    public SourceKind? SourceAt(int building)
    {
        foreach (KeyValuePair<SourceKind, int> site in sites)
        {
            if (site.Value == building)
            {
                return site.Key;
            }
        }

        return null;
    }

    /// <summary>Returns whether a building is the base or an outpost.</summary>
    public bool IsNode(int building)
        => building == Base || outposts.Contains(building);

    /// <summary>Makes a building the single base, moving it from wherever it was; a building that was an outpost stops being one.</summary>
    public void SetBase(int building)
    {
        outposts.Remove(building);
        Base = building;
    }

    /// <summary>Claims a building as an outpost; the base cannot also be one.</summary>
    public bool AddOutpost(int building)
        => building != Base && outposts.Add(building);

    /// <summary>Gives up an outpost.</summary>
    public bool RemoveOutpost(int building)
        => outposts.Remove(building);

    /// <summary>Returns the buildings linked to the base through a chain of claimed buildings, the base included. A link needs both ends in reach of each other.</summary>
    public HashSet<int> Network()
    {
        HashSet<int> reached = [];
        if (Base < 0)
        {
            return reached;
        }

        Queue<int> open = new();
        reached.Add(Base);
        open.Enqueue(Base);
        while (open.Count > 0)
        {
            int from = open.Dequeue();
            foreach (int next in outposts)
            {
                if (!reached.Contains(next) && Linked(from, next))
                {
                    reached.Add(next);
                    open.Enqueue(next);
                }
            }
        }

        return reached;
    }

    /// <summary>Returns whether a source is connected: its building is in reach of a base or outpost that is linked to the base.</summary>
    public bool IsConnected(SourceKind kind)
    {
        if (!sites.TryGetValue(kind, out int building))
        {
            return false;
        }

        foreach (int node in Network())
        {
            if (position(node).DistanceTo(position(building)) <= Range(node))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Returns whether every placed source of a group is connected. A group with no placed source is never complete, so nothing past it is revealed.</summary>
    public bool IsComplete(int group)
    {
        List<SourceDef> defs = SourceCatalog.InGroup(group).Where(d => sites.ContainsKey(d.Kind)).ToList();
        if (defs.Count == 0)
        {
            return false;
        }

        HashSet<int> network = Network();
        return defs.All(d => IsConnectedIn(network, d.Kind));
    }

    /// <summary>Returns the group the player knows about up to: group one from the start, and the next once the one before is complete.</summary>
    public int RevealedGroups()
    {
        int groups = 1;
        while (groups < SourceCatalog.GroupCount && IsComplete(groups))
        {
            groups++;
        }

        return groups;
    }

    /// <summary>Returns the placed sources the player knows the location of.</summary>
    public IEnumerable<SourceDef> Known()
    {
        int groups = RevealedGroups();
        return SourceCatalog.All.Where(d => d.Group <= groups && sites.ContainsKey(d.Kind));
    }

    /// <summary>Returns the direction from a point to a source as an angle in radians on the city plane (zero is right, a quarter turn is down), or null when the source is not placed.</summary>
    public float? Bearing(Vector2 from, SourceKind kind)
    {
        if (!sites.TryGetValue(kind, out int building))
        {
            return null;
        }

        Vector2 delta = position(building) - from;
        return delta.LengthSquared() < 1f ? 0f : delta.Angle();
    }

    /// <summary>Returns the saved form.</summary>
    public CampaignData ToData()
        => new() { Base = Base, Outposts = outposts.Order().ToList(), Projects = projects.Order().ToList(), Done = done.Order().ToList(), Kills = Kills, Crafted = Crafted, Stats = stats.ToDictionary(s => s.Key.ToString(), s => s.Value) };

    /// <summary>Replaces the state with a saved one, ignoring buildings that do not exist.</summary>
    public void Load(CampaignData data, int buildingCount)
    {
        outposts.Clear();
        projects.Clear();
        done.Clear();
        foreach (string id in data.Done.Where(id => Objectives.All.Any(o => o.Id == id)))
        {
            done.Add(id);
        }

        Kills = data.Kills;
        Crafted = data.Crafted;
        stats = [];
        foreach (KeyValuePair<string, int> pair in data.Stats)
        {
            if (Enum.TryParse(pair.Key, out ObjectiveStat stat))
            {
                stats[stat] = pair.Value;
            }
        }

        foreach (string project in data.Projects.Where(id => BaseProjects.Find(id) != null))
        {
            projects.Add(project);
        }

        Base = data.Base >= 0 && data.Base < buildingCount ? data.Base : -1;
        foreach (int building in data.Outposts)
        {
            if (building >= 0 && building < buildingCount && building != Base)
            {
                outposts.Add(building);
            }
        }
    }

    private bool IsConnectedIn(HashSet<int> network, SourceKind kind)
    {
        int building = sites[kind];
        return network.Any(node => position(node).DistanceTo(position(building)) <= Range(node));
    }

    private float Range(int node)
        => node == Base ? BaseRange : OutpostRange;

    private bool Linked(int a, int b)
        => position(a).DistanceTo(position(b)) <= Math.Min(Range(a), Range(b));
}
