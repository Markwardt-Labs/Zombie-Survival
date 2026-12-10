namespace Markwardt.ZombieSurvival;

/// <summary>The saved and synced form of what happened to the wild dog packs.</summary>
public sealed record FeralData
{
    /// <summary>Gets the ids of the dogs that were killed.</summary>
    public List<int> Dead { get; init; } = [];

    /// <summary>Gets the streets whose den has been searched.</summary>
    public List<int> Searched { get; init; } = [];

    /// <summary>Gets the streets whose pack has been broken once.</summary>
    public List<int> Routed { get; init; } = [];

    /// <summary>Gets the seconds each broken pack still stays away, by street. Only a save holds it.</summary>
    public Dictionary<int, float> Broken { get; init; } = [];
}

/// <summary>Which wild dogs are dead and which dens are empty. The host changes it and every machine mirrors it.</summary>
public sealed class FeralRoster
{
    private readonly HashSet<int> dead = [];

    private readonly HashSet<int> searched = [];

    private readonly HashSet<int> routed = [];

    /// <summary>Returns whether a dog was killed.</summary>
    public bool IsDead(int dog)
        => dead.Contains(dog);

    /// <summary>Returns whether the den of a street has been emptied.</summary>
    public bool Searched(int zone)
        => searched.Contains(zone);

    /// <summary>Returns whether the pack of a street has been broken before.</summary>
    public bool Routed(int zone)
        => routed.Contains(zone);

    /// <summary>Notes that a pack was broken.</summary>
    public void Rout(int zone)
        => routed.Add(zone);

    /// <summary>Notes that a dog was killed.</summary>
    public void Kill(int dog)
        => dead.Add(dog);

    /// <summary>Notes that a den was emptied.</summary>
    public void Search(int zone)
        => searched.Add(zone);

    /// <summary>Returns the form that is saved and sent to a joining player.</summary>
    public FeralData ToData()
        => new() { Dead = dead.Order().ToList(), Searched = searched.Order().ToList(), Routed = routed.Order().ToList() };

    /// <summary>Replaces everything with a saved or sent form.</summary>
    public void Load(FeralData? data)
    {
        dead.Clear();
        searched.Clear();
        routed.Clear();
        if (data != null)
        {
            dead.UnionWith(data.Dead);
            searched.UnionWith(data.Searched);
            routed.UnionWith(data.Routed);
        }
    }
}
