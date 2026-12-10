namespace Markwardt.ZombieSurvival;

/// <summary>Every encounter of a city with its state, backed by the searched set of the world.</summary>
public sealed class EncounterBook
{
    private readonly Dictionary<string, EncounterState> states = [];

    private readonly Dictionary<int, List<EncounterPlan>> byZone = [];

    private readonly List<EncounterPlan> daily = [];

    private readonly Dictionary<string, EncounterState> dailyStates = [];

    private readonly HashSet<string> keys;

    public EncounterBook(IReadOnlyList<EncounterPlan> plans, HashSet<string> keys)
    {
        this.keys = keys;
        Plans = plans;
        foreach (EncounterPlan plan in plans)
        {
            states[plan.Key] = new EncounterState(plan, keys);
            if (!byZone.TryGetValue(plan.Zone, out List<EncounterPlan>? list))
            {
                list = [];
                byZone[plan.Zone] = list;
            }

            list.Add(plan);
        }
    }

    /// <summary>Gets every plan of the city.</summary>
    public IReadOnlyList<EncounterPlan> Plans { get; }

    /// <summary>Returns the plans of a street.</summary>
    public IReadOnlyList<EncounterPlan> InZone(int zone)
        => byZone.TryGetValue(zone, out List<EncounterPlan>? list) ? list : [];

    /// <summary>Gets the day whose happenings are set out, or 0 before the first.</summary>
    public int Day { get; private set; }

    /// <summary>Gets the happenings of the day.</summary>
    public IReadOnlyList<EncounterPlan> Daily => daily;

    /// <summary>Replaces the happenings with those of a day. Their flags live in the same set as every encounter's, so what was done on that day stays done.</summary>
    public void SetDay(int day, IReadOnlyList<EncounterPlan> plans)
    {
        Day = day;
        daily.Clear();
        daily.AddRange(plans);
        dailyStates.Clear();
        foreach (EncounterPlan plan in plans)
        {
            dailyStates[plan.Key] = new EncounterState(plan, keys);
        }
    }

    /// <summary>Returns the lasting encounters of a street and then the happenings of the day in it.</summary>
    public IEnumerable<EncounterPlan> LiveIn(int zone)
        => InZone(zone).Concat(daily.Where(p => p.Zone == zone));

    /// <summary>Returns the state of an encounter. A happening whose day has just ended still answers, with what the set holds for it.</summary>
    public EncounterState State(EncounterPlan plan)
        => states.GetValueOrDefault(plan.Key) ?? dailyStates.GetValueOrDefault(plan.Key) ?? new EncounterState(plan, keys);

    /// <summary>Returns the state of the encounter with a key, or null.</summary>
    public EncounterState? Find(string key)
        => states.GetValueOrDefault(key) ?? dailyStates.GetValueOrDefault(key);

    /// <summary>Returns how many encounters are finished.</summary>
    public int DoneCount()
        => states.Values.Count(s => s.Done);

    /// <summary>Adds a plan that was not planned from the seed, for the debug scenarios that stage an encounter where they want it.</summary>
    public void AddDebug(EncounterPlan plan, HashSet<string> keys)
    {
        states[plan.Key] = new EncounterState(plan, keys);
        if (!byZone.TryGetValue(plan.Zone, out List<EncounterPlan>? list))
        {
            list = [];
            byZone[plan.Zone] = list;
        }

        list.Add(plan);
    }
}
