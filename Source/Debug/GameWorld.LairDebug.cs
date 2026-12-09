namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    /// <summary>Gets or sets a campaign group that replaces the real one, for automated runs; null uses the campaign.</summary>
    public int? DebugGroup { get; set; }

    /// <summary>Returns the zombies that stand in lairs now, for automated runs.</summary>
    public List<ZombieActor> DebugLairGuards()
        => [.. lairOccupants.Values.Where(Zombies.ContainsKey).Select(id => Zombies[id])];

    /// <summary>Runs the occupation of the lairs near players at once, for automated runs.</summary>
    public void DebugTickLairSites()
        => HostTickLairSites();

    /// <summary>Forgets what happened at the lairs of a street and empties it, so the next look fills them again even when somebody walked into one earlier in a run (host only).</summary>
    public void DebugResetLairSites(int zone)
    {
        DebugClearZone(zone);
        foreach ((int Zone, int Index) key in lairOccupants.Keys.Where(k => k.Zone == zone).ToList())
        {
            lairOccupants.Remove(key);
        }

        lairSpent.RemoveWhere(k => k.Zone == zone);
    }

    /// <summary>Makes a pitcher throw a harmless brick at a spot at once, for automated runs (host only).</summary>
    public void DebugThrowBrick(ZombieActor pitcher, Vector2 target)
        => HostThrowBrick(pitcher, target, 1f);
}
