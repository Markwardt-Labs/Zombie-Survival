namespace Markwardt.ZombieSurvival;

/// <summary>Which alarms ring or are spent, which spills burn or have burned and which cans are empty. The host changes it and every machine mirrors it.</summary>
public sealed class StreetHazardState
{
    private readonly HashSet<int> spent = [];

    private readonly HashSet<int> burnt = [];

    private readonly HashSet<int> drained = [];

    private readonly Dictionary<int, float> ringing = [];

    private readonly Dictionary<int, float> burning = [];

    /// <summary>Gets the cars wailing now with the seconds each has left.</summary>
    public IReadOnlyDictionary<int, float> Ringing => ringing;

    /// <summary>Gets the spills on fire now with the seconds each has left.</summary>
    public IReadOnlyDictionary<int, float> Burning => burning;

    /// <summary>Returns whether a car can still go off.</summary>
    public bool Armed(int car)
        => !spent.Contains(car) && !ringing.ContainsKey(car);

    /// <summary>Returns whether a car's battery is flat.</summary>
    public bool Spent(int car)
        => spent.Contains(car);

    /// <summary>Returns whether a spill still holds fuel that has not caught.</summary>
    public bool Wet(int spill)
        => !burnt.Contains(spill);

    /// <summary>Returns whether the can of a spill has been emptied.</summary>
    public bool Drained(int spill)
        => drained.Contains(spill);

    /// <summary>Sets an alarm going, or with no seconds left ends it with a flat battery.</summary>
    public void Ring(int car, float left)
    {
        if (left > 0f)
        {
            ringing[car] = left;
            spent.Remove(car);
        }
        else
        {
            ringing.Remove(car);
            spent.Add(car);
        }
    }

    /// <summary>Sets a spill burning, or with no seconds left puts it out for good.</summary>
    public void Burn(int spill, float left)
    {
        burnt.Add(spill);
        if (left > 0f)
        {
            burning[spill] = left;
        }
        else
        {
            burning.Remove(spill);
        }
    }

    public void Drain(int spill)
        => drained.Add(spill);

    /// <summary>Counts the alarms and fires down, which every machine does for itself between the host's words.</summary>
    public void Advance(float dt)
    {
        foreach (int car in ringing.Keys.ToList())
        {
            Ring(car, ringing[car] - dt);
        }

        foreach (int spill in burning.Keys.ToList())
        {
            Burn(spill, burning[spill] - dt);
        }
    }

    /// <summary>Returns what the save keeps: a ringing alarm counts as spent and a burning spill as burnt.</summary>
    public StreetHazardData ToSave()
        => new()
        {
            Spent = [.. spent.Concat(ringing.Keys).Distinct().Order()],
            Burnt = [.. burnt.Order()],
            Drained = [.. drained.Order()],
        };

    /// <summary>Returns what a joining player is told, with the time left of what is going on.</summary>
    public StreetHazardData ToSync()
        => new()
        {
            Spent = [.. spent.Order()],
            Burnt = [.. burnt.Order()],
            Drained = [.. drained.Order()],
            Ringing = new Dictionary<int, float>(ringing),
            Burning = new Dictionary<int, float>(burning),
        };

    public void Load(StreetHazardData data)
    {
        spent.Clear();
        burnt.Clear();
        drained.Clear();
        ringing.Clear();
        burning.Clear();
        spent.UnionWith(data.Spent);
        burnt.UnionWith(data.Burnt);
        drained.UnionWith(data.Drained);
        foreach ((int car, float left) in data.Ringing)
        {
            Ring(car, left);
        }

        foreach ((int spill, float left) in data.Burning)
        {
            Burn(spill, left);
        }
    }
}
