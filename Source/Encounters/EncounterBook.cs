namespace Markwardt.ZombieSurvival;

/// <summary>Every encounter of a city with its state, backed by the searched set of the world.</summary>
public sealed class EncounterBook
{
    private readonly Dictionary<string, EncounterState> states = [];

    private readonly Dictionary<int, List<EncounterPlan>> byZone = [];

    public EncounterBook(IReadOnlyList<EncounterPlan> plans, HashSet<string> keys)
    {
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

    /// <summary>Returns the state of an encounter.</summary>
    public EncounterState State(EncounterPlan plan)
        => states[plan.Key];

    /// <summary>Returns the state of the encounter with a key, or null.</summary>
    public EncounterState? Find(string key)
        => states.GetValueOrDefault(key);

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
