namespace Markwardt.ZombieSurvival;

/// <summary>What has happened at one encounter: a set of flags that live as keys in the searched set of the world (so they are saved, sent to joiners and need no format of their own), plus host timers that are never saved.</summary>
public sealed class EncounterState(EncounterPlan plan, HashSet<string> keys)
{
    private readonly Dictionary<string, float> timers = [];

    /// <summary>Gets the plan this is the state of.</summary>
    public EncounterPlan Plan { get; } = plan;

    /// <summary>Gets whether the encounter is finished.</summary>
    public bool Done => Has("done");

    /// <summary>Gets a number that changes whenever a flag is set, so a view knows to draw again.</summary>
    public int Version { get; private set; }

    private readonly Dictionary<string, double> flagged = [];

    /// <summary>Notes the moment a flag arrived on this machine while playing; flags read from a save or a welcome have none, so their one time motions are not replayed.</summary>
    public void Stamp(string flag, double at)
        => flagged.TryAdd(flag, at);

    /// <summary>Returns when a flag arrived on this machine, or a negative number when it was already there.</summary>
    public double FlaggedAt(string flag)
        => flagged.GetValueOrDefault(flag, -1d);

    /// <summary>Returns whether a flag is set.</summary>
    public bool Has(string flag)
        => keys.Contains(EncounterKeys.Flag(Plan.Key, flag));

    /// <summary>Sets a flag; returns false when it was set already.</summary>
    public bool Set(string flag)
    {
        bool added = keys.Add(EncounterKeys.Flag(Plan.Key, flag));
        if (added)
        {
            Version++;
        }

        return added;
    }

    /// <summary>Marks the state as changed from outside, as when a key arrived over the network or from a save.</summary>
    public void Touch()
        => Version++;

    /// <summary>Returns the seconds left on a host timer, or a negative number when it is not running.</summary>
    public float Timer(string name)
        => timers.GetValueOrDefault(name, -1f);

    /// <summary>Starts a host timer.</summary>
    public void StartTimer(string name, float seconds)
        => timers[name] = seconds;

    /// <summary>Counts every host timer down and returns the names of those that ran out; they are removed.</summary>
    public List<string> Advance(float dt)
    {
        List<string> expired = [];
        foreach (string name in timers.Keys.ToList())
        {
            timers[name] -= dt;
            if (timers[name] <= 0f)
            {
                expired.Add(name);
                timers.Remove(name);
            }
        }

        return expired;
    }

    /// <summary>Returns the keys of every flag that is set, for saving or sending.</summary>
    public IEnumerable<string> Keys()
        => keys.Where(k => EncounterKeys.TryParse(k, out string encounter, out _) && encounter == Plan.Key);
}
