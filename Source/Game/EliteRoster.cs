namespace Markwardt.ZombieSurvival;

/// <summary>The elite zombies of the city and which of them are dead. A source stays guarded while its elite lives.</summary>
public sealed class EliteRoster(IReadOnlyList<EliteSpawn> plan)
{
    private readonly HashSet<SourceKind> killed = [];

    /// <summary>Gets every planned elite.</summary>
    public IReadOnlyList<EliteSpawn> Plan => plan;

    /// <summary>Gets the sources whose elite is dead.</summary>
    public IReadOnlySet<SourceKind> Killed => killed;

    /// <summary>Returns the elite of a source, or null when it has none.</summary>
    public EliteSpawn? Of(SourceKind source)
        => plan.FirstOrDefault(e => e.Source == source);

    /// <summary>Returns the elite that waits in a building, or null.</summary>
    public EliteSpawn? In(int building)
        => plan.FirstOrDefault(e => e.Building == building);

    /// <summary>Returns whether the elite of a source is dead.</summary>
    public bool IsKilled(SourceKind source)
        => killed.Contains(source);

    /// <summary>Returns whether a source still has a living elite, so that it cannot be connected.</summary>
    public bool Guarded(SourceKind source)
        => Of(source) != null && !killed.Contains(source);

    /// <summary>Marks the elite of a source dead; returns false when it has none or was already dead.</summary>
    public bool Kill(SourceKind source)
        => Of(source) != null && killed.Add(source);

    /// <summary>Returns the saved form.</summary>
    public EliteData ToData()
        => new() { Killed = killed.Order().Select(k => k.ToString()).ToList() };

    /// <summary>Replaces the state with a saved one, ignoring sources that have no elite.</summary>
    public void Load(EliteData data)
    {
        killed.Clear();
        foreach (string name in data.Killed)
        {
            if (Enum.TryParse(name, out SourceKind source) && Of(source) != null)
            {
                killed.Add(source);
            }
        }
    }
}
