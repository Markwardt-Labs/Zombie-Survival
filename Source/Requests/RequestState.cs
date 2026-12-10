namespace Markwardt.ZombieSurvival;

/// <summary>The open requests of the survivors and how loyal each has become. The host decides, every machine mirrors.</summary>
public sealed class RequestState
{
    private readonly List<SurvivorRequest> active = [];

    private readonly Dictionary<int, int> done = [];

    private readonly Dictionary<int, string> delivered = [];

    private readonly List<ErrandWork> works = [];

    /// <summary>Gets what finished errands have left standing in the streets: graves, notices, lanterns and pumps.</summary>
    public IReadOnlyList<ErrandWork> Works => works;

    /// <summary>Leaves a work standing, taking down the oldest of its kind when there are too many.</summary>
    public void Build(ErrandWork work)
    {
        works.Add(work);
        while (works.Count(w => w.Kind == work.Kind) > ErrandRules.Limit(work.Kind))
        {
            works.Remove(works.First(w => w.Kind == work.Kind));
        }
    }

    /// <summary>Gets the open requests.</summary>
    public IReadOnlyList<SurvivorRequest> Active => active;

    /// <summary>Gets the id the next request gets.</summary>
    public int NextId { get; private set; } = 1;

    /// <summary>Gets or sets the seconds until the next request comes.</summary>
    public float Next { get; set; } = 600f;

    /// <summary>Gets how many requests were finished in all.</summary>
    public int Completed { get; private set; }

    /// <summary>Gets how many ran out of time.</summary>
    public int Failed { get; private set; }

    /// <summary>Gets whether no more requests may be added.</summary>
    public bool Full => active.Count >= RequestPlan.MaxActive;

    /// <summary>Returns how many requests a survivor has seen finished.</summary>
    public int Loyalty(int member)
        => done.GetValueOrDefault(member);

    /// <summary>Returns the item of the last request a survivor saw finished, empty for one that asked for no item, or null when they have finished none.</summary>
    public string? Delivered(int member)
        => delivered.GetValueOrDefault(member);

    /// <summary>Returns the share of extra work a survivor does for their loyalty.</summary>
    public float Bonus(int member)
        => RequestRules.LoyaltyBonus(Loyalty(member));

    /// <summary>Returns the open request with an id.</summary>
    public SurvivorRequest? Find(int id)
        => active.FirstOrDefault(r => r.Id == id);

    /// <summary>Takes an id for a new request.</summary>
    public int TakeId()
        => NextId++;

    /// <summary>Opens a request.</summary>
    public void Add(SurvivorRequest request)
        => active.Add(request);

    /// <summary>Finishes a request, adding to the loyalty of the survivor. Returns the number they have finished now.</summary>
    public int Complete(SurvivorRequest request)
    {
        active.Remove(request);
        Completed++;
        done[request.Member] = Loyalty(request.Member) + 1;
        delivered[request.Member] = RequestRules.Delivery(request)?.Item ?? string.Empty;
        return done[request.Member];
    }

    /// <summary>Lets a request run out. Nothing is lost.</summary>
    public void Fail(SurvivorRequest request)
    {
        active.Remove(request);
        Failed++;
    }

    /// <summary>Drops a request with no outcome, as when its survivor is gone.</summary>
    public void Drop(SurvivorRequest request)
        => active.Remove(request);

    /// <summary>Counts the time down on every open request.</summary>
    public void Tick(float dt)
    {
        foreach (SurvivorRequest request in active)
        {
            request.Left = Math.Max(0f, request.Left - dt);
        }
    }

    /// <summary>Returns the saved form.</summary>
    public RequestData ToData()
        => new() { Active = active.Select(r => r.Copy()).ToList(), Done = new Dictionary<int, int>(done), NextId = NextId, Next = Next, Completed = Completed, Failed = Failed, Delivered = new Dictionary<int, string>(delivered), Works = works.Select(w => w.Copy()).ToList() };

    /// <summary>Replaces everything with a saved state.</summary>
    public void Load(RequestData data)
    {
        active.Clear();
        done.Clear();
        active.AddRange(data.Active.Select(r => r.Copy()));
        foreach (KeyValuePair<int, int> pair in data.Done)
        {
            done[pair.Key] = pair.Value;
        }

        delivered.Clear();
        foreach (KeyValuePair<int, string> pair in data.Delivered)
        {
            delivered[pair.Key] = pair.Value;
        }

        works.Clear();
        works.AddRange(data.Works.Select(w => w.Copy()));
        NextId = Math.Max(data.NextId, active.Select(r => r.Id + 1).DefaultIfEmpty(1).Max());
        Next = data.Next;
        Completed = data.Completed;
        Failed = data.Failed;
    }
}
