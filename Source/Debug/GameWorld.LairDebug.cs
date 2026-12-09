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
}
