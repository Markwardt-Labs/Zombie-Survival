namespace Markwardt.ZombieSurvival;

/// <summary>Which districts the enemy survivors hold and which camp members are dead. A district is held while any of its camp members lives, so killing them all frees it.</summary>
public sealed class HostileRoster(IReadOnlyList<HostileSpawn> camps)
{
    private readonly HashSet<int> killed = [];

    /// <summary>Gets every planned camp member.</summary>
    public IReadOnlyList<HostileSpawn> Camps => camps;

    /// <summary>Gets the ids of the killed camp members.</summary>
    public IReadOnlySet<int> Killed => killed;

    /// <summary>Gets or sets how many outposts were lost to the enemy so far.</summary>
    public int Lost { get; set; }

    /// <summary>Returns whether a camp member was killed.</summary>
    public bool IsKilled(int campId)
        => killed.Contains(campId);

    /// <summary>Returns the camp members of a district that are still alive.</summary>
    public IEnumerable<HostileSpawn> Living(District district)
        => camps.Where(c => c.District == district && !killed.Contains(c.CampId));

    /// <summary>Returns how strongly the enemy holds a district: the number of camp members alive.</summary>
    public int Strength(District district)
        => Living(district).Count();

    /// <summary>Returns whether the enemy holds a district, so that its sources cannot be connected.</summary>
    public bool Control(District district)
        => Strength(district) > 0;

    /// <summary>Returns whether a district had a camp that is now wiped out.</summary>
    public bool IsFreed(District district)
        => camps.Any(c => c.District == district) && !Control(district);

    /// <summary>Marks a camp member killed; returns true when that freed its district.</summary>
    public bool Kill(int campId)
    {
        HostileSpawn? member = camps.FirstOrDefault(c => c.CampId == campId);
        if (member == null || !killed.Add(campId))
        {
            return false;
        }

        return !Control(member.District);
    }

    /// <summary>Returns the saved form.</summary>
    public HostileData ToData()
        => new() { Killed = killed.Order().ToList(), Lost = Lost };

    /// <summary>Replaces the state with a saved one, ignoring members that are not planned.</summary>
    public void Load(HostileData data)
    {
        killed.Clear();
        foreach (int id in data.Killed.Where(id => camps.Any(c => c.CampId == id)))
        {
            killed.Add(id);
        }

        Lost = Math.Max(0, data.Lost);
    }
}
