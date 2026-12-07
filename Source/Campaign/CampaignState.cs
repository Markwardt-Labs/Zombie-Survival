namespace Markwardt.ZombieSurvival;

/// <summary>The shared campaign: where the sources are, the one base, the claimed outposts and which sources are connected to the network.</summary>
public sealed partial class CampaignState
{
    /// <summary>The farthest a base can reach to another base or outpost, or to a source.</summary>
    public static readonly float BaseRange = 1700f;

    /// <summary>The farthest an outpost can reach.</summary>
    public static readonly float OutpostRange = 1150f;

    /// <summary>The distance between two stacked streets, for working out distances between buildings on different streets.</summary>
    public static readonly float StreetGap = 500f;

    /// <summary>The distance between the rows of the planned districts, wide enough that an outpost reaches the next district but not the one after.</summary>
    public static readonly float DistrictGap = 700f;

    /// <summary>How far the streets of the planned districts are shifted along the plane.</summary>
    public static readonly float DistrictOffset = 1200f;

    private readonly IReadOnlyDictionary<SourceKind, int> sites;

    private readonly Func<int, Vector2> position;

    private readonly HashSet<int> outposts = [];

    private readonly HashSet<int> lost = [];

    private readonly HashSet<string> projects = [];

    private readonly HashSet<ZombiePower> powers = [];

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

    /// <summary>Gets or sets how the network knows whether an outpost has a keeper. A route only runs through outposts that are manned; with no check set every outpost counts as manned.</summary>
    public Func<int, bool> IsManned { get; set; } = _ => true;

    /// <summary>Gets the outposts the enemy took. They are no longer outposts until retaken.</summary>
    public IReadOnlySet<int> Lost => lost;

    /// <summary>Gets or sets where the alarm beacon and the final raid stand.</summary>
    public BeaconPhase Beacon { get; set; }

    /// <summary>Gets or sets how many lost outposts were retaken.</summary>
    public int Retaken { get; set; }

    /// <summary>Gets the zombie powers researched. They apply to every player.</summary>
    public IReadOnlySet<ZombiePower> Powers => powers;

    /// <summary>Gets the power being researched, or null.</summary>
    public ZombiePower? Researching { get; private set; }

    /// <summary>Gets or sets the seconds of lab work done on the power being researched.</summary>
    public float ResearchProgress { get; set; }

    /// <summary>Gets the factor on maximum health from zombie powers.</summary>
    public float HealthMultiplier => ZombiePowers.Health(powers);

    /// <summary>Gets the factor on stamina recovery from zombie powers.</summary>
    public float StaminaMultiplier => ZombiePowers.Stamina(powers);

    /// <summary>Gets the factor on the noise of walking and running from zombie powers.</summary>
    public float NoiseMultiplier => ZombiePowers.Noise(powers);

    /// <summary>Gets the factor on melee damage from zombie powers.</summary>
    public float DamageMultiplier => ZombiePowers.Damage(powers);

    /// <summary>Gets the factor on the distance at which zombies notice players from zombie powers.</summary>
    public float DetectMultiplier => ZombiePowers.Detect(powers);

    /// <summary>Gets the factor on search time from zombie powers.</summary>
    public float SearchMultiplier => ZombiePowers.Search(powers);

    /// <summary>Gets the factor on healing from food and medicine from zombie powers.</summary>
    public float HealMultiplier => ZombiePowers.Heal(powers);

    /// <summary>Gets the extra melee reach in pixels from zombie powers.</summary>
    public float ReachBonus => ZombiePowers.Reach(powers);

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

    /// <summary>Returns why a project cannot be built now, or null when it can, with no specialist recruited.</summary>
    public string? ProjectBlocker(BaseProject project, IReadOnlyDictionary<string, int> storage)
        => ProjectBlocker(project, storage, _ => false);

    /// <summary>Returns why a project cannot be built now, or null when it can: already built, no base, source not connected, specialist or project missing, or not paid for.</summary>
    public string? ProjectBlocker(BaseProject project, IReadOnlyDictionary<string, int> storage, Func<Specialist, bool> hasSpecialist)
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

        if (project.NeedsSpecialist is { } specialist && !hasSpecialist(specialist))
        {
            return SpecialistCatalog.Needs(specialist);
        }

        if (project.NeedsProject != null && !projects.Contains(project.NeedsProject))
        {
            return $"Build the {BaseProjects.Find(project.NeedsProject)?.Name ?? project.NeedsProject} first";
        }

        if (project.AlsoNeedsProject != null && !projects.Contains(project.AlsoNeedsProject))
        {
            return $"Build the {BaseProjects.Find(project.AlsoNeedsProject)?.Name ?? project.AlsoNeedsProject} first";
        }

        return project.Cost.All(c => storage.GetValueOrDefault(c.Key) >= c.Value) ? null : "Not enough in the storage";
    }

    /// <summary>Marks a project built.</summary>
    public bool AddProject(string id)
        => BaseProjects.Find(id) != null && projects.Add(id);

    /// <summary>Returns why a zombie power cannot be researched now, or null when it can.</summary>
    public string? ResearchBlocker(ZombiePower power, IReadOnlyDictionary<string, int> storage, Func<Specialist, bool> hasSpecialist)
    {
        if (powers.Contains(power))
        {
            return "Already researched";
        }

        if (Base < 0)
        {
            return "Pick a base first";
        }

        if (!projects.Contains(BaseProjects.Laboratory))
        {
            return "Build the Laboratory first";
        }

        if (!hasSpecialist(Specialist.Scientist))
        {
            return SpecialistCatalog.Needs(Specialist.Scientist);
        }

        if (Researching is { } current)
        {
            return $"Already researching {ZombiePowers.Of(current).Name}";
        }

        return ZombiePowers.Of(power).Cost.All(c => storage.GetValueOrDefault(c.Key) >= c.Value) ? null : "Not enough in the storage";
    }

    /// <summary>Starts researching a power, with no progress yet. Returns false when one is already under way or it is known.</summary>
    public bool StartResearch(ZombiePower power)
    {
        if (Researching != null || powers.Contains(power))
        {
            return false;
        }

        Researching = power;
        ResearchProgress = 0f;
        return true;
    }

    /// <summary>Finishes the research under way, giving the power. Returns it, or null when none was under way.</summary>
    public ZombiePower? FinishResearch()
    {
        if (Researching is not { } power)
        {
            return null;
        }

        powers.Add(power);
        Researching = null;
        ResearchProgress = 0f;
        return power;
    }

    /// <summary>Returns whether specialists can be found: the Communications source must be connected to the network.</summary>
    public bool SpecialistsKnown()
        => IsConnected(SourceKind.Communications);

    /// <summary>Returns the claimed outposts that have no keeper.</summary>
    public IEnumerable<int> Unmanned()
        => outposts.Order().Where(o => !IsManned(o));

    /// <summary>Returns the raid strength rating of the base: its threat, which grows with every project and outpost.</summary>
    public int Threat()
        => BaseProjects.Threat(projects) + outposts.Count;

    /// <summary>Returns the defense rating from projects.</summary>
    public int Defense()
        => BaseProjects.Defense(projects);

    public IReadOnlyDictionary<SourceKind, int> Sites => sites;

    /// <summary>Returns the point of a building on the city-wide plane, where streets are stacked with the first at the top. The streets of the planned districts continue upward above the first, one row each, shifted sideways so they stand over the gates that lead to them.</summary>
    public static Vector2 Plane(int street, float x)
        => street < CityMap.StreetCount ? new Vector2(x, street * StreetGap) : new Vector2(x + DistrictOffset, -(street - CityMap.StreetCount + 1) * DistrictGap);

    /// <summary>Returns the point of a tunnel on the plane, halfway between the street it leaves from and the district it leads into.</summary>
    public static Vector2 AccessPlane(District district, float x)
        => new(x + DistrictOffset, -(((int)district) - 1.5f) * DistrictGap);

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
        lost.Remove(building);
        blocked.Remove(building);
        Base = building;
    }

    /// <summary>Claims a building as an outpost; the base cannot also be one and a lost outpost has to be retaken.</summary>
    public bool AddOutpost(int building)
        => building != Base && !lost.Contains(building) && outposts.Add(building);

    /// <summary>Marks an outpost as taken by the enemy: it stops being an outpost and can be retaken. Returns false when it was not one.</summary>
    public bool LoseOutpost(int building)
    {
        if (!outposts.Remove(building))
        {
            return false;
        }

        blocked.Remove(building);
        lost.Add(building);
        return true;
    }

    /// <summary>Claims a lost outpost again. Returns false when it was not lost.</summary>
    public bool RetakeOutpost(int building)
    {
        if (building == Base || !lost.Remove(building))
        {
            return false;
        }

        outposts.Add(building);
        Retaken++;
        return true;
    }

    /// <summary>Gives up an outpost.</summary>
    public bool RemoveOutpost(int building)
    {
        blocked.Remove(building);
        return outposts.Remove(building);
    }

    /// <summary>Returns the buildings linked to the base through a chain of claimed and manned outposts, the base included. A link needs both ends in reach of each other, and without a base there is no network.</summary>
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
                if (!reached.Contains(next) && !blocked.Contains(next) && IsManned(next) && Linked(from, next))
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
        if (!sites.TryGetValue(kind, out int building) || HeldByHostiles(SourceCatalog.Of(kind).District) || GuardedByElite(kind))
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
        => new() { Base = Base, Beacon = (int)Beacon, Outposts = outposts.Order().ToList(), Lost = lost.Order().ToList(), Blocked = blocked.Order().ToList(), Retaken = Retaken, Projects = projects.Order().ToList(), Powers = powers.Order().Select(p => p.ToString()).ToList(), Researching = Researching?.ToString(), ResearchProgress = ResearchProgress, Done = done.Order().ToList(), Kills = Kills, Crafted = Crafted, Stats = stats.ToDictionary(s => s.Key.ToString(), s => s.Value) };

    /// <summary>Replaces the state with a saved one, ignoring buildings that do not exist.</summary>
    public void Load(CampaignData data, int buildingCount)
    {
        Beacon = Enum.IsDefined((BeaconPhase)data.Beacon) ? (BeaconPhase)data.Beacon : BeaconPhase.Idle;
        outposts.Clear();
        lost.Clear();
        blocked.Clear();
        projects.Clear();
        powers.Clear();
        done.Clear();
        foreach (string id in data.Done.Where(id => Objectives.All.Any(o => o.Id == id)))
        {
            done.Add(id);
        }

        Kills = data.Kills;
        Crafted = data.Crafted;
        Retaken = data.Retaken;
        foreach (string name in data.Powers)
        {
            if (Enum.TryParse(name, out ZombiePower power))
            {
                powers.Add(power);
            }
        }

        Researching = Enum.TryParse(data.Researching, out ZombiePower researching) && !powers.Contains(researching) ? researching : null;
        ResearchProgress = Researching == null ? 0f : Math.Max(0f, data.ResearchProgress);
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
            if (ValidId(building, buildingCount) && building != Base)
            {
                outposts.Add(building);
            }
        }

        foreach (int building in data.Lost)
        {
            if (ValidId(building, buildingCount) && building != Base && !outposts.Contains(building))
            {
                lost.Add(building);
            }
        }

        foreach (int node in data.Blocked.Where(outposts.Contains))
        {
            blocked.Add(node);
        }
    }

    private bool IsConnectedIn(HashSet<int> network, SourceKind kind)
    {
        int building = sites[kind];
        return !HeldByHostiles(SourceCatalog.Of(kind).District) && !GuardedByElite(kind) && network.Any(node => position(node).DistanceTo(position(building)) <= Range(node));
    }

    /// <summary>Gets or sets whether the enemy survivors hold a district. A source in a held district cannot be connected.</summary>
    public Func<District, bool> HeldByHostiles { get; set; } = _ => false;

    /// <summary>Gets or sets whether a source still has a living elite guardian. A guarded source cannot be connected.</summary>
    public Func<SourceKind, bool> GuardedByElite { get; set; } = _ => false;

    private float Range(int node)
        => node == Base ? BaseRange : OutpostRange;

    private bool Linked(int a, int b)
        => position(a).DistanceTo(position(b)) <= Math.Min(Range(a), Range(b));
}
