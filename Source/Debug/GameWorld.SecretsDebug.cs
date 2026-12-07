namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    /// <summary>Removes every zombie of a zone, for automated runs.</summary>
    public void DebugClearZone(int zone)
    {
        foreach (ZombieActor zombie in Zombies.Values.Where(z => z.Zone == zone).ToList())
        {
            RemoveZombie(zombie);
        }
    }
}
